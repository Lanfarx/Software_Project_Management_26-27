using FluentAssertions;
using TouristItineraries.Application.Common;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

[Trait("Story", "US03")]
public sealed class ReorderFixedStopsTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 2, 14, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("AC", "AC01")]
    public void US03_AC01_ReorderStops_ValidExplicitSequence_UpdatesPositionsAndTimestamp()
    {
        var (draft, first, second, third) = CreateDraftWithThreeStops();
        var reorderedAt = FixedNow.AddMinutes(5);

        var result = draft.ReorderStops([third.Id, first.Id, second.Id], reorderedAt);

        result.IsSuccess.Should().BeTrue();
        draft.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (third.Id, 1),
            (first.Id, 2),
            (second.Id, 3));
        draft.UpdatedAtUtc.Should().Be(reorderedAt);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public void US03_AC01_ReorderStops_SingleStop_SucceedsWithPositionOne()
    {
        var draft = CreateDraft();
        var only = draft.AddStop("Abbey", "Entrance", 43.1, 13.4, FixedNow).Value;
        var reorderedAt = FixedNow.AddMinutes(2);

        var result = draft.ReorderStops([only.Id], reorderedAt);

        result.IsSuccess.Should().BeTrue();
        draft.Stops.Should().ContainSingle().Which.Position.Should().Be(1);
        draft.UpdatedAtUtc.Should().Be(reorderedAt);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_ReorderHandler_EmptyItinerary_ReturnsValidationErrorWithoutSaving()
    {
        var store = new FakeItineraryStore();
        var draft = CreateDraft();
        store.Items.Add(draft);
        var handler = new ReorderFixedStopsHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(FixedNow.AddMinutes(1)));

        var result = await handler.HandleAsync(draft.Id, new ReorderStopsRequest([]), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Validation && error.Code == "stops.order.empty");
        store.SaveCalls.Should().Be(0);
    }

    [Theory]
    [InlineData(null, "Editor", false, ErrorType.Unauthorized, "auth.unauthorized")]
    [InlineData("editor-1", null, false, ErrorType.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", "Operator", false, ErrorType.Forbidden, "auth.forbidden")]
    [InlineData("editor-2", "Editor", false, ErrorType.Forbidden, "itinerary.forbidden")]
    [InlineData("editor-1", "Editor", true, ErrorType.NotFound, "itinerary.not_found")]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_ReorderHandler_UnauthorizedForbiddenOrMissingItinerary_FailsWithoutSaving(
        string? editorId,
        string? role,
        bool missingItinerary,
        ErrorType expectedType,
        string expectedCode)
    {
        var store = new FakeItineraryStore();
        var (draft, first, second, third) = CreateDraftWithThreeStops();
        store.Items.Add(draft);
        var handler = new ReorderFixedStopsHandler(
            store,
            new FakeCurrentUser(editorId, role),
            new FixedTimeProvider(FixedNow.AddMinutes(1)));
        var targetId = missingItinerary ? Guid.NewGuid() : draft.Id;

        var result = await handler.HandleAsync(
            targetId,
            new ReorderStopsRequest([third.Id, first.Id, second.Id]),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error => error.Type == expectedType && error.Code == expectedCode);
        store.SaveCalls.Should().Be(0);
        draft.Stops.Select(stop => stop.Id).Should().Equal(first.Id, second.Id, third.Id);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US03_AC02_ReorderHandler_ConsecutiveReorders_ReturnsUpdatedSequenceAndPersists()
    {
        var store = new FakeItineraryStore();
        var (draft, first, second, third) = CreateDraftWithThreeStops();
        store.Items.Add(draft);
        var handler = new ReorderFixedStopsHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(FixedNow.AddMinutes(3)));

        var firstReorder = await handler.HandleAsync(
            draft.Id,
            new ReorderStopsRequest([second.Id, third.Id, first.Id]),
            CancellationToken.None);
        var secondReorder = await handler.HandleAsync(
            draft.Id,
            new ReorderStopsRequest([third.Id, second.Id, first.Id]),
            CancellationToken.None);

        firstReorder.IsSuccess.Should().BeTrue();
        firstReorder.Value.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (second.Id, 1),
            (third.Id, 2),
            (first.Id, 3));

        secondReorder.IsSuccess.Should().BeTrue();
        secondReorder.Value.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (third.Id, 1),
            (second.Id, 2),
            (first.Id, 3));
        store.SaveCalls.Should().Be(2);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public void US03_AC03_ReorderStops_NullSequence_FailsWithoutMutation()
    {
        var (draft, first, second, third) = CreateDraftWithThreeStops();

        var result = draft.ReorderStops(null, FixedNow.AddMinutes(5));

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Validation && error.Code == "stops.order.required");
        draft.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (first.Id, 1),
            (second.Id, 2),
            (third.Id, 3));
        draft.UpdatedAtUtc.Should().Be(FixedNow);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public void US03_AC03_ReorderStops_DuplicateStopIds_FailsWithoutMutation()
    {
        var (draft, first, second, third) = CreateDraftWithThreeStops();

        var result = draft.ReorderStops([first.Id, first.Id, second.Id, third.Id], FixedNow.AddMinutes(5));

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Validation && error.Code == "stops.order.duplicate");
        draft.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (first.Id, 1),
            (second.Id, 2),
            (third.Id, 3));
        draft.UpdatedAtUtc.Should().Be(FixedNow);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public void US03_AC03_ReorderStops_UnknownOrForeignStopAndOmittedStop_FailsWithAllErrorsWithoutMutation()
    {
        var (draft, first, second, third) = CreateDraftWithThreeStops();
        var otherDraft = CreateDraft();
        var foreignStop = otherDraft.AddStop("Foreign", "Other route", 44.0, 12.0, FixedNow).Value;

        var foreignAndOmitted = draft.ReorderStops([first.Id, foreignStop.Id, third.Id], FixedNow.AddMinutes(5));
        var omittedOnly = draft.ReorderStops([first.Id, third.Id], FixedNow.AddMinutes(5));
        var emptyWhenNonEmpty = draft.ReorderStops([], FixedNow.AddMinutes(5));

        foreignAndOmitted.IsFailure.Should().BeTrue();
        foreignAndOmitted.Errors.Select(error => error.Code).Should().BeEquivalentTo(
            ["stops.order.unknown_stop", "stops.order.missing_stops"]);
        omittedOnly.Errors.Should().ContainSingle(error => error.Code == "stops.order.missing_stops");
        emptyWhenNonEmpty.Errors.Should().ContainSingle(error => error.Code == "stops.order.missing_stops");
        draft.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (first.Id, 1),
            (second.Id, 2),
            (third.Id, 3));
        draft.UpdatedAtUtc.Should().Be(FixedNow);
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US03_AC04_ReorderHandler_ValidSequence_RecalculatesConsecutiveSegments()
    {
        var store = new FakeItineraryStore();
        var (draft, first, second, third) = CreateDraftWithThreeStops();
        store.Items.Add(draft);
        var handler = new ReorderFixedStopsHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(FixedNow.AddMinutes(2)));

        var initialSegments = ItineraryResponse.FromDomain(draft).Segments;
        initialSegments.Should().Equal(
            new RouteSegmentResponse(first.Id, second.Id),
            new RouteSegmentResponse(second.Id, third.Id));

        var reordered = await handler.HandleAsync(
            draft.Id,
            new ReorderStopsRequest([third.Id, first.Id, second.Id]),
            CancellationToken.None);

        reordered.IsSuccess.Should().BeTrue();
        reordered.Value.Segments.Should().Equal(
            new RouteSegmentResponse(third.Id, first.Id),
            new RouteSegmentResponse(first.Id, second.Id));
    }

    [Fact]
    [Trait("AC", "AC05")]
    public void US03_AC05_ReorderStops_ValidSequence_DoesNotAlterDescriptiveOrGeographicData()
    {
        var (draft, first, second, third) = CreateDraftWithThreeStops();
        var snapshot = draft.Stops
            .Select(stop => (stop.Id, stop.ItineraryId, stop.Name, stop.Description, stop.Coordinates))
            .ToDictionary(item => item.Id);

        var result = draft.ReorderStops([third.Id, second.Id, first.Id], FixedNow.AddMinutes(4));

        result.IsSuccess.Should().BeTrue();
        foreach (var stop in draft.Stops)
        {
            var original = snapshot[stop.Id];
            stop.ItineraryId.Should().Be(original.ItineraryId);
            stop.Name.Should().Be(original.Name);
            stop.Description.Should().Be(original.Description);
            stop.Coordinates.Should().Be(original.Coordinates);
        }
    }

    private static Itinerary CreateDraft() =>
        Itinerary.Create("editor-1", "Abbeys", "Heritage", "Walking route", "Marche", null, null, FixedNow).Value;

    private static (Itinerary Draft, FixedStop First, FixedStop Second, FixedStop Third) CreateDraftWithThreeStops()
    {
        var draft = CreateDraft();
        var first = draft.AddStop("Abbey of Chiaravalle", "Romanesque abbey", 43.6011, 13.3144, FixedNow).Value;
        var second = draft.AddStop("Jesi Piazza", "Historic square", 43.5227, 13.2439, FixedNow).Value;
        var third = draft.AddStop("Fabriano Cathedral", "Cathedral entrance", 43.3358, 12.9056, FixedNow).Value;
        return (draft, first, second, third);
    }

    private sealed class FakeCurrentUser(string? editorId, string? role) : ICurrentUser
    {
        public string? EditorId => editorId;
        public string? Role => role;
        public bool IsAuthenticatedEditor =>
            !string.IsNullOrWhiteSpace(EditorId) &&
            string.Equals(Role?.Trim(), "Editor", StringComparison.OrdinalIgnoreCase);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class FakeItineraryStore : IItineraryStore
    {
        public List<Itinerary> Items { get; } = [];
        public int SaveCalls { get; private set; }

        public Task AddAsync(Itinerary itinerary, CancellationToken cancellationToken)
        {
            Items.Add(itinerary);
            return Task.CompletedTask;
        }

        public Task<Itinerary?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(x => x.Id == id));

        public Task<Itinerary?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(x => x.Id == id));

        public Task<Result> SaveStopChangesAsync(Itinerary itinerary, CancellationToken cancellationToken)
        {
            SaveCalls++;
            return Task.FromResult(Result.Success());
        }

        public Task<IReadOnlyList<Itinerary>> ListPublishedAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Itinerary>>(
                Items.Where(x => x.Status == ItineraryStatus.Published).ToArray());
    }
}
