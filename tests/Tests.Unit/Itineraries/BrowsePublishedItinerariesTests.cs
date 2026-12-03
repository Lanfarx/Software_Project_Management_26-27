using FluentAssertions;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

[Trait("Story", "US05")]
public sealed class BrowsePublishedItinerariesTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US05_AC01_PublicHandlers_RequireNoAuthenticationContextAndReturnPublishedData()
    {
        var store = new FakeItineraryStore();
        var published = CreateItinerary("Public Coastal Walk", "Nature", "Scenic walk along Conero cliffs.");
        published.Publish(FixedNow.AddMinutes(5)).IsSuccess.Should().BeTrue();
        await store.AddAsync(published, CancellationToken.None);

        typeof(ListPublishedItinerariesHandler).GetConstructors().Single().GetParameters()
            .Select(p => p.ParameterType).Should().Equal(typeof(IItineraryStore));
        typeof(GetPublishedItineraryHandler).GetConstructors().Single().GetParameters()
            .Select(p => p.ParameterType).Should().Equal(typeof(IItineraryStore));

        var listHandler = new ListPublishedItinerariesHandler(store);
        var detailHandler = new GetPublishedItineraryHandler(store);

        var catalog = await listHandler.HandleAsync(CancellationToken.None);
        var detail = await detailHandler.HandleAsync(published.Id, CancellationToken.None);

        catalog.Items.Should().ContainSingle(item => item.Id == published.Id);
        detail.IsSuccess.Should().BeTrue();
        detail.Value.Id.Should().Be(published.Id);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US05_AC02_ListPublishedHandler_ReturnsOrderedSummariesWithShortDescriptionAndOmitsDrafts()
    {
        var store = new FakeItineraryStore();
        var draft = CreateItinerary("Unpublished Draft", "History", "Should stay hidden.");
        var older = CreateItinerary("Older Route", "Art", new string('B', PublishedItinerarySummary.ShortDescriptionMaxLength));
        var newer = CreateItinerary("Newer Route", "Food", new string('A', PublishedItinerarySummary.ShortDescriptionMaxLength + 25));

        older.Publish(FixedNow.AddMinutes(1)).IsSuccess.Should().BeTrue();
        newer.Publish(FixedNow.AddMinutes(10)).IsSuccess.Should().BeTrue();
        await store.AddAsync(draft, CancellationToken.None);
        await store.AddAsync(older, CancellationToken.None);
        await store.AddAsync(newer, CancellationToken.None);

        var handler = new ListPublishedItinerariesHandler(store);
        var catalog = await handler.HandleAsync(CancellationToken.None);

        catalog.Message.Should().BeNull();
        catalog.Items.Select(item => item.Id).Should().Equal(newer.Id, older.Id);
        catalog.Items[0].Title.Should().Be("Newer Route");
        catalog.Items[0].Theme.Should().Be("Food");
        catalog.Items[0].ShortDescription.Should().HaveLength(PublishedItinerarySummary.ShortDescriptionMaxLength);
        catalog.Items[0].ShortDescription.Should().EndWith("...");
        catalog.Items[1].ShortDescription.Should().Be(new string('B', PublishedItinerarySummary.ShortDescriptionMaxLength));
        catalog.Items[1].ShortDescription.Should().NotEndWith("...");
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US05_AC02_ListPublishedHandler_TieBreaksEqualTimestampsDeterministicallyById()
    {
        var store = new FakeItineraryStore();
        var first = CreateItinerary("First Tie", "Culture", "First route.");
        var second = CreateItinerary("Second Tie", "Nature", "Second route.");
        first.Publish(FixedNow.AddMinutes(5)).IsSuccess.Should().BeTrue();
        second.Publish(FixedNow.AddMinutes(5)).IsSuccess.Should().BeTrue();
        await store.AddAsync(second, CancellationToken.None);
        await store.AddAsync(first, CancellationToken.None);

        var handler = new ListPublishedItinerariesHandler(store);
        var catalog = await handler.HandleAsync(CancellationToken.None);

        var expectedOrder = new[] { first.Id, second.Id }.OrderBy(id => id).ToArray();
        catalog.Items.Select(item => item.Id).Should().Equal(expectedOrder);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US05_AC03_GetPublishedHandler_ReturnsFullDescriptionOrderedStopsAndMapSegments()
    {
        var store = new FakeItineraryStore();
        var longDescription = new string('D', 240);
        var itinerary = CreateItinerary("Ordered Abbeys", "Heritage", longDescription, stopCount: 3);
        var stopA = itinerary.Stops[0];
        var stopB = itinerary.Stops[1];
        var stopC = itinerary.Stops[2];

        itinerary.ReorderStops([stopC.Id, stopA.Id, stopB.Id], FixedNow.AddMinutes(1)).IsSuccess.Should().BeTrue();
        itinerary.Publish(FixedNow.AddMinutes(2)).IsSuccess.Should().BeTrue();
        await store.AddAsync(itinerary, CancellationToken.None);

        var handler = new GetPublishedItineraryHandler(store);
        var result = await handler.HandleAsync(itinerary.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Description.Should().Be(longDescription);
        result.Value.Stops.Select(stop => (stop.Id, stop.Position, stop.Latitude, stop.Longitude)).Should().Equal(
            (stopC.Id, 1, stopC.Coordinates.Latitude, stopC.Coordinates.Longitude),
            (stopA.Id, 2, stopA.Coordinates.Latitude, stopA.Coordinates.Longitude),
            (stopB.Id, 3, stopB.Coordinates.Latitude, stopB.Coordinates.Longitude));
        result.Value.Segments.Should().Equal(
            new RouteSegmentResponse(stopC.Id, stopA.Id),
            new RouteSegmentResponse(stopA.Id, stopB.Id));
        result.Value.MapSegments.Should().Equal(
            new MapSegmentResponse(
                1,
                stopC.Id,
                stopA.Id,
                stopC.Coordinates.Latitude,
                stopC.Coordinates.Longitude,
                stopA.Coordinates.Latitude,
                stopA.Coordinates.Longitude),
            new MapSegmentResponse(
                2,
                stopA.Id,
                stopB.Id,
                stopA.Coordinates.Latitude,
                stopA.Coordinates.Longitude,
                stopB.Coordinates.Latitude,
                stopB.Coordinates.Longitude));
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US05_AC04_PublicHandlers_ExcludeDraftsAndReturnNotFoundForDraftOrUnknownId()
    {
        var store = new FakeItineraryStore();
        var draft = CreateItinerary("Draft Only", "Art", "Hidden from tourists.");
        var published = CreateItinerary("Visible", "Nature", "Published route.");
        published.Publish(FixedNow.AddMinutes(3)).IsSuccess.Should().BeTrue();
        await store.AddAsync(draft, CancellationToken.None);
        await store.AddAsync(published, CancellationToken.None);

        var listHandler = new ListPublishedItinerariesHandler(store);
        var detailHandler = new GetPublishedItineraryHandler(store);

        var catalog = await listHandler.HandleAsync(CancellationToken.None);
        catalog.Items.Should().ContainSingle(item => item.Id == published.Id);
        catalog.Items.Should().NotContain(item => item.Id == draft.Id);

        var draftDetail = await detailHandler.HandleAsync(draft.Id, CancellationToken.None);
        draftDetail.IsFailure.Should().BeTrue();
        draftDetail.Errors.Should().ContainSingle(e => e.Type == ErrorType.NotFound && e.Code == "itinerary.not_found");

        var unknownDetail = await detailHandler.HandleAsync(Guid.NewGuid(), CancellationToken.None);
        unknownDetail.IsFailure.Should().BeTrue();
        unknownDetail.Errors.Should().ContainSingle(e => e.Type == ErrorType.NotFound && e.Code == "itinerary.not_found");
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US05_AC05_ListPublishedHandler_WhenEmptyOrOnlyDrafts_ReturnsEmptyListWithUnderstandableMessage()
    {
        var store = new FakeItineraryStore();
        var handler = new ListPublishedItinerariesHandler(store);

        var emptyResult = await handler.HandleAsync(CancellationToken.None);
        emptyResult.Items.Should().BeEmpty();
        emptyResult.Message.Should().Be("No published itineraries are currently available.");

        var draft = CreateItinerary("Still Draft", "History", "Not ready yet.");
        await store.AddAsync(draft, CancellationToken.None);

        var draftOnlyResult = await handler.HandleAsync(CancellationToken.None);
        draftOnlyResult.Items.Should().BeEmpty();
        draftOnlyResult.Message.Should().Be("No published itineraries are currently available.");
    }

    private static Itinerary CreateItinerary(
        string title,
        string theme,
        string description,
        int stopCount = 2)
    {
        var itinerary = Itinerary.Create(
            "editor-1",
            title,
            theme,
            description,
            "Marche",
            "Walking",
            "2 hours",
            FixedNow).Value;

        for (var i = 1; i <= stopCount; i++)
        {
            itinerary.AddStop($"Stop {i}", $"Description {i}", 43.5 + i * 0.1, 13.1 + i * 0.1, FixedNow)
                .IsSuccess.Should().BeTrue();
        }

        return itinerary;
    }
}
