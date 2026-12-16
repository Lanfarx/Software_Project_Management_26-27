using Microsoft.EntityFrameworkCore;
using Npgsql;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;
using TouristItineraries.Domain.Itineraries;
using TouristItineraries.Infrastructure.Persistence.Configurations;

namespace TouristItineraries.Infrastructure.Persistence;

public sealed class EfItineraryStore(AppDbContext dbContext) : IItineraryStore
{
    public async Task AddAsync(Itinerary itinerary, CancellationToken cancellationToken)
    {
        dbContext.Itineraries.Add(itinerary);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Itinerary?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Itineraries
            .AsNoTracking()
            .Include(x => x.Stops.OrderBy(stop => stop.Position))
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Itinerary?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Itineraries
            .Include(x => x.Stops.OrderBy(stop => stop.Position))
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Result> SaveChangesAsync(Itinerary itinerary, CancellationToken cancellationToken)
    {
        dbContext.ChangeTracker.DetectChanges();

        var reorderedStops = itinerary.Stops
            .Select(stop => dbContext.Entry(stop).Property(x => x.Position))
            .Where(entry => entry.IsModified)
            .Select(entry => (Entry: entry, TargetPosition: entry.CurrentValue))
            .ToArray();

        // Check the aggregate's row version even when the clock returns the previous timestamp.
        dbContext.Entry(itinerary).Property(x => x.UpdatedAtUtc).IsModified = true;
        try
        {
            if (reorderedStops.Length == 0)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }

            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            // Two-phase positive shift avoids transient unique index collisions on (itinerary_id, position).
            var temporaryPositionBase = itinerary.Stops
                .Select(stop =>
                {
                    var property = dbContext.Entry(stop).Property(x => x.Position);
                    return Math.Max(property.OriginalValue, property.CurrentValue);
                })
                .DefaultIfEmpty(0)
                .Max();

            for (var i = 0; i < reorderedStops.Length; i++)
            {
                reorderedStops[i].Entry.CurrentValue = temporaryPositionBase + 1 + i;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            foreach (var (entry, targetPosition) in reorderedStops)
            {
                entry.CurrentValue = targetPosition;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException exception) when (exception is DbUpdateConcurrencyException ||
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: FixedStopConfiguration.PositionIndex
            })
        {
            return Result.Failure(new DomainError(
                "itinerary.concurrent_change",
                "The itinerary changed concurrently. Reload the itinerary and retry.",
                ErrorType.Conflict));
        }
    }

    public Task<IReadOnlyList<PublishedItinerarySummary>> ListPublishedAsync(CancellationToken cancellationToken) =>
        ListSummariesAsync(PublishedItineraries(), cancellationToken);

    public Task<IReadOnlyList<PublishedItinerarySummary>> ListOpenAsync(CancellationToken cancellationToken) =>
        ListSummariesAsync(PublishedItineraries().Where(x => x.ParticipationStatus == ParticipationStatus.Open),
            cancellationToken);

    public async Task<IReadOnlyList<ExperienceResponse>> ListApprovedExperiencesAsync(Guid id, CancellationToken cancellationToken)
    {
        var proposals = await dbContext.Set<ExperienceProposal>().AsNoTracking()
            .Where(proposal => proposal.ItineraryId == id && proposal.Status == ProposalStatus.Approved)
            .OrderBy(proposal => proposal.CreatedAtUtc).ThenBy(proposal => proposal.Id)
            .ToListAsync(cancellationToken);
        return proposals.Select(ExperienceResponse.FromDomain).ToArray();
    }

    private IQueryable<Itinerary> PublishedItineraries() =>
        dbContext.Itineraries.AsNoTracking().Where(x => x.Status == ItineraryStatus.Published);

    private static async Task<IReadOnlyList<PublishedItinerarySummary>> ListSummariesAsync(
        IQueryable<Itinerary> itineraries, CancellationToken cancellationToken) =>
        await itineraries
            .OrderByDescending(x => x.PublishedAtUtc)
            .ThenByDescending(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .Select(PublishedItinerarySummary.Projection)
            .ToListAsync(cancellationToken);

    public Task<Itinerary?> FindPublishedByIdAsync(Guid id, CancellationToken cancellationToken) =>
        PublishedItineraries()
            .Include(x => x.Stops.OrderBy(stop => stop.Position))
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
