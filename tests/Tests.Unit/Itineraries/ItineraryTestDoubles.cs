using TouristItineraries.Application.Common;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Tests.Unit.Itineraries;

internal sealed class FakeCurrentUser(string? editorId, string? role) : ICurrentUser
{
    public string? EditorId => editorId;
    public string? OperatorId => null;
    public string? Role => role;
    public bool IsAuthenticatedEditor =>
        !string.IsNullOrWhiteSpace(EditorId) &&
        string.Equals(Role?.Trim(), "Editor", StringComparison.OrdinalIgnoreCase);
}

internal sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}

internal sealed class FakeItineraryStore : IItineraryStore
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

    public Task<Result> SaveChangesAsync(Itinerary itinerary, CancellationToken cancellationToken)
    {
        SaveCalls++;
        return Task.FromResult(Result.Success());
    }

    public Task<IReadOnlyList<PublishedItinerarySummary>> ListPublishedAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PublishedItinerarySummary>>(
            Items.AsQueryable()
                .Where(x => x.Status == ItineraryStatus.Published)
                .OrderByDescending(x => x.PublishedAtUtc)
                .ThenByDescending(x => x.CreatedAtUtc)
                .ThenBy(x => x.Id)
                .Select(PublishedItinerarySummary.Projection)
                .ToArray());

    public Task<Itinerary?> FindPublishedByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Items.SingleOrDefault(x => x.Id == id && x.Status == ItineraryStatus.Published));

    public async Task<IReadOnlyList<PublishedItinerarySummary>> ListOpenAsync(CancellationToken cancellationToken)
    {
        var openIds = Items.Where(item => item.ParticipationStatus == ParticipationStatus.Open).Select(item => item.Id).ToHashSet();
        return (await ListPublishedAsync(cancellationToken)).Where(item => openIds.Contains(item.Id)).ToArray();
    }

    public Task<IReadOnlyList<ExperienceResponse>> ListApprovedExperiencesAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ExperienceResponse>>([]);
}
