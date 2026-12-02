using FluentAssertions;
using TouristItineraries.Application.Common;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

public sealed class ItineraryHandlersTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 2, 10, 30, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(null, "Editor")]
    [InlineData("   ", "Editor")]
    [InlineData("editor-1", null)]
    [InlineData("editor-1", "   ")]
    [InlineData("editor\n1", "Editor")]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_CreateHandler_WithMissingOrMalformedAuth_ReturnsUnauthorizedAndDoesNotPersist(
        string? editorId,
        string? role)
    {
        var store = new FakeItineraryStore();
        var handler = new CreateDraftItineraryHandler(
            store,
            new FakeCurrentUser(editorId, role),
            new FixedTimeProvider(FixedNow));

        var result = await handler.HandleAsync(ValidRequest(), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(e => e.Type == ErrorType.Unauthorized);
        store.Items.Should().BeEmpty();
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_CreateHandler_WithNonEditorRole_ReturnsForbiddenAndDoesNotPersist()
    {
        var store = new FakeItineraryStore();
        var handler = new CreateDraftItineraryHandler(
            store,
            new FakeCurrentUser("operator-1", "Operator"),
            new FixedTimeProvider(FixedNow));

        var result = await handler.HandleAsync(ValidRequest(), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(e => e.Type == ErrorType.Forbidden);
        store.Items.Should().BeEmpty();
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_CreateHandler_WithCaseInsensitiveTrimmedRole_SucceedsAndPersists()
    {
        var store = new FakeItineraryStore();
        var handler = new CreateDraftItineraryHandler(
            store,
            new FakeCurrentUser("  editor-1  ", "  edITor  "),
            new FixedTimeProvider(FixedNow));

        var result = await handler.HandleAsync(ValidRequest(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.ResponsibleEditorId.Should().Be("editor-1");
        store.Items.Should().ContainSingle();
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public async Task US01_AC04_CreateHandler_WhenValidationFails_DoesNotPersistItinerary()
    {
        var store = new FakeItineraryStore();
        var handler = new CreateDraftItineraryHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(FixedNow));

        var result = await handler.HandleAsync(
            new CreateItineraryRequest("", "Theme", "Desc", "Area"),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(e => e.Type == ErrorType.Validation && e.Code == "itinerary.title.required");
        store.Items.Should().BeEmpty();
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC05")]
    public async Task US01_AC05_GetDraftHandler_ReturnsSavedDataForCreatorAndBlocksOtherEditorsOrMissingIds()
    {
        var store = new FakeItineraryStore();
        var creatorHandler = new CreateDraftItineraryHandler(
            store,
            new FakeCurrentUser("editor-1", "Editor"),
            new FixedTimeProvider(FixedNow));
        var created = (await creatorHandler.HandleAsync(ValidRequest(), CancellationToken.None)).Value;

        var getAsCreator = new GetDraftItineraryHandler(store, new FakeCurrentUser("editor-1", "Editor"));
        var ownResult = await getAsCreator.HandleAsync(created.Id, CancellationToken.None);

        ownResult.IsSuccess.Should().BeTrue();
        ownResult.Value.Should().BeEquivalentTo(created);

        var getAsOther = new GetDraftItineraryHandler(store, new FakeCurrentUser("editor-2", "Editor"));
        var otherResult = await getAsOther.HandleAsync(created.Id, CancellationToken.None);

        otherResult.IsFailure.Should().BeTrue();
        otherResult.Errors.Should().ContainSingle(e => e.Type == ErrorType.Forbidden);

        var missingResult = await getAsCreator.HandleAsync(Guid.NewGuid(), CancellationToken.None);
        missingResult.IsFailure.Should().BeTrue();
        missingResult.Errors.Should().ContainSingle(e => e.Type == ErrorType.NotFound);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC02")]
    public async Task US01_AC02_ListPublishedHandler_ExcludesDraftsAndExplainsWhenEmpty()
    {
        var store = new FakeItineraryStore();
        var draft = Itinerary.Create("editor-1", "Draft Route", "Art", "Only draft.", "Lazio", null, null, FixedNow).Value;
        await store.AddAsync(draft, CancellationToken.None);

        var catalogHandler = new ListPublishedItinerariesHandler(store);
        var catalog = await catalogHandler.HandleAsync(CancellationToken.None);

        catalog.Items.Should().BeEmpty();
        catalog.Message.Should().NotBeNullOrWhiteSpace();
    }

    private static CreateItineraryRequest ValidRequest() =>
        new("Renaissance Walk", "Art", "Explore Renaissance landmarks.", "Florence", "Walking", "4 hours");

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
        public Task<Itinerary?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<Result> SaveStopChangesAsync(
            Itinerary itinerary, CancellationToken cancellationToken) => throw new NotSupportedException();

        public List<Itinerary> Items { get; } = [];

        public Task AddAsync(Itinerary itinerary, CancellationToken cancellationToken)
        {
            Items.Add(itinerary);
            return Task.CompletedTask;
        }

        public Task<Itinerary?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(x => x.Id == id));

        public Task<IReadOnlyList<Itinerary>> ListPublishedAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Itinerary>>(
                Items.Where(x => x.Status == ItineraryStatus.Published).ToArray());
    }
}
