using System.Reflection;
using FluentAssertions;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

[Trait("Story", "US04")]
public sealed class PublishItineraryTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("AC", "AC01")]
    public void US04_AC01_Publish_WithValidFieldsAndTwoStops_Succeeds()
    {
        var draft = CreateDraftWithStops(2);
        var publishedAt = FixedNow.AddMinutes(10);

        var result = draft.Publish(publishedAt);

        result.IsSuccess.Should().BeTrue();
        draft.Status.Should().Be(ItineraryStatus.Published);
        draft.PublishedAtUtc.Should().Be(publishedAt);
        draft.UpdatedAtUtc.Should().Be(publishedAt);
        draft.ParticipationStatus.Should().Be(ParticipationStatus.Closed);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [Trait("AC", "AC01")]
    public void US04_AC01_Publish_WithZeroOrOneStop_FailsWithoutMutation(int stopCount)
    {
        var draft = CreateDraftWithStops(stopCount);
        var originalUpdatedAt = draft.UpdatedAtUtc;

        var result = draft.Publish(FixedNow.AddMinutes(5));

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Validation && error.Code == "itinerary.publish.insufficient_stops");
        draft.Status.Should().Be(ItineraryStatus.Draft);
        draft.PublishedAtUtc.Should().BeNull();
        draft.UpdatedAtUtc.Should().Be(originalUpdatedAt);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public void US04_AC01_Publish_WithInvalidStopOrDuplicatePosition_FailsWithoutMutation()
    {
        var draftWithInvalidStop = CreateDraftWithStops(2);
        SetProperty(draftWithInvalidStop.Stops[1], nameof(FixedStop.Name), "   ");
        SetProperty(draftWithInvalidStop.Stops[1].Coordinates, nameof(Coordinates.Latitude), 95.0);

        var invalidStopResult = draftWithInvalidStop.Publish(FixedNow.AddMinutes(5));

        invalidStopResult.IsFailure.Should().BeTrue();
        invalidStopResult.Errors.Select(e => e.Code).Should().Contain([
            "stop.name.required",
            "stop.latitude.out_of_range",
            "itinerary.publish.insufficient_stops"
        ]);
        draftWithInvalidStop.Status.Should().Be(ItineraryStatus.Draft);

        var draftWithDuplicatePosition = CreateDraftWithStops(2);
        SetProperty(draftWithDuplicatePosition.Stops[1], nameof(FixedStop.Position), 1);

        var duplicatePositionResult = draftWithDuplicatePosition.Publish(FixedNow.AddMinutes(5));

        duplicatePositionResult.IsFailure.Should().BeTrue();
        duplicatePositionResult.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Validation && error.Code == "stops.position.duplicate");
        draftWithDuplicatePosition.Status.Should().Be(ItineraryStatus.Draft);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US04_AC02_PublishHandler_TransitionsDraftToPublishedAndSavesOnce()
    {
        var store = new FakeItineraryStore();
        var draft = CreateDraftWithStops(2);
        store.Items.Add(draft);
        var publishedAt = FixedNow.AddMinutes(15);
        var handler = new PublishItineraryHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(publishedAt));

        var result = await handler.HandleAsync(draft.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(nameof(ItineraryStatus.Published));
        result.Value.PublishedAtUtc.Should().Be(publishedAt);
        result.Value.ParticipationStatus.Should().Be(nameof(ParticipationStatus.Closed));
        result.Value.Stops.Select(s => s.Position).Should().Equal(1, 2);
        result.Value.Segments.Should().ContainSingle();
        store.SaveCalls.Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public void US04_AC02_Publish_WhenAlreadyPublished_ReturnsConflictWithoutMutation()
    {
        var draft = CreateDraftWithStops(2);
        var firstPublishedAt = FixedNow.AddMinutes(10);
        draft.Publish(firstPublishedAt).IsSuccess.Should().BeTrue();

        var secondAttempt = draft.Publish(FixedNow.AddMinutes(20));

        secondAttempt.IsFailure.Should().BeTrue();
        secondAttempt.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Conflict && error.Code == "itinerary.already_published");
        draft.PublishedAtUtc.Should().Be(firstPublishedAt);
        draft.UpdatedAtUtc.Should().Be(firstPublishedAt);
    }

    [Theory]
    [InlineData(null, "Editor", false, ErrorType.Unauthorized, "auth.unauthorized")]
    [InlineData("editor-1", null, false, ErrorType.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", "Operator", false, ErrorType.Forbidden, "auth.forbidden")]
    [InlineData("editor-2", "Editor", false, ErrorType.Forbidden, "itinerary.forbidden")]
    [InlineData("editor-1", "Editor", true, ErrorType.NotFound, "itinerary.not_found")]
    [Trait("AC", "AC02")]
    public async Task US04_AC02_PublishHandler_AuthOwnershipAndMissingId_FailsWithoutSaving(
        string? editorId,
        string? role,
        bool missingItinerary,
        ErrorType expectedType,
        string expectedCode)
    {
        var store = new FakeItineraryStore();
        var draft = CreateDraftWithStops(2);
        store.Items.Add(draft);
        var handler = new PublishItineraryHandler(
            store,
            new FakeCurrentUser(editorId, role),
            new FixedTimeProvider(FixedNow.AddMinutes(5)));

        var result = await handler.HandleAsync(
            missingItinerary ? Guid.NewGuid() : draft.Id,
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error => error.Type == expectedType && error.Code == expectedCode);
        store.SaveCalls.Should().Be(0);
        draft.Status.Should().Be(ItineraryStatus.Draft);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US04_AC03_GetPublishedHandler_ReturnsPublishedDetailAndHidesDraftsOrMissingIds()
    {
        var store = new FakeItineraryStore();
        var draft = CreateDraftWithStops(2);
        var published = CreateDraftWithStops(2);
        published.Publish(FixedNow.AddMinutes(5)).IsSuccess.Should().BeTrue();
        store.Items.AddRange([draft, published]);

        var handler = new GetPublishedItineraryHandler(store);

        var draftResult = await handler.HandleAsync(draft.Id, CancellationToken.None);
        draftResult.IsFailure.Should().BeTrue();
        draftResult.Errors.Should().ContainSingle(e => e.Type == ErrorType.NotFound && e.Code == "itinerary.not_found");

        var missingResult = await handler.HandleAsync(Guid.NewGuid(), CancellationToken.None);
        missingResult.IsFailure.Should().BeTrue();
        missingResult.Errors.Should().ContainSingle(e => e.Type == ErrorType.NotFound && e.Code == "itinerary.not_found");

        var publishedResult = await handler.HandleAsync(published.Id, CancellationToken.None);
        publishedResult.IsSuccess.Should().BeTrue();
        publishedResult.Value.Id.Should().Be(published.Id);
        publishedResult.Value.PublishedAtUtc.Should().Be(FixedNow.AddMinutes(5));
        publishedResult.Value.Stops.Select(s => s.Position).Should().Equal(1, 2);
        publishedResult.Value.Segments.Should().ContainSingle();
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US04_AC05_PublishHandler_WithMultipleMissingPrerequisites_AggregatesAllShortcomingsWithoutSaving()
    {
        var store = new FakeItineraryStore();
        var draft = CreateDraftWithStops(1);
        SetProperty(draft, nameof(Itinerary.Title), " ");
        SetProperty(draft, nameof(Itinerary.Theme), "");
        SetProperty(draft, nameof(Itinerary.Description), "   ");
        store.Items.Add(draft);

        var handler = new PublishItineraryHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(FixedNow.AddMinutes(5)));

        var result = await handler.HandleAsync(draft.Id, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Select(e => e.Code).Should().BeEquivalentTo([
            "itinerary.title.required",
            "itinerary.theme.required",
            "itinerary.description.required",
            "itinerary.publish.insufficient_stops"
        ]);
        store.SaveCalls.Should().Be(0);
        draft.Status.Should().Be(ItineraryStatus.Draft);
        draft.PublishedAtUtc.Should().BeNull();
    }

    [Fact]
    [Trait("AC", "AC06")]
    public void US04_AC06_Publish_KeepsParticipationStatusClosed()
    {
        var draft = CreateDraftWithStops(2);
        draft.ParticipationStatus.Should().Be(ParticipationStatus.Closed);

        var result = draft.Publish(FixedNow.AddMinutes(5));

        result.IsSuccess.Should().BeTrue();
        draft.ParticipationStatus.Should().Be(ParticipationStatus.Closed);
        ItineraryResponse.FromDomain(draft).ParticipationStatus.Should().Be(nameof(ParticipationStatus.Closed));
    }

    private static Itinerary CreateDraftWithStops(int stopCount)
    {
        var draft = Itinerary.Create(
            "editor-1",
            "Renaissance Walk",
            "Art",
            "Guided walk across historic squares.",
            "Florence",
            "Walking",
            "3 hours",
            FixedNow).Value;

        for (var i = 1; i <= stopCount; i++)
        {
            draft.AddStop($"Stop {i}", $"Description {i}", 43.76 + i * 0.01, 11.25 + i * 0.01, FixedNow).IsSuccess
                .Should().BeTrue();
        }

        return draft;
    }

    private static void SetProperty(object target, string propertyName, object? value)
    {
        var property = target.GetType().GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        property.Should().NotBeNull();
        property!.SetValue(target, value);
    }
}
