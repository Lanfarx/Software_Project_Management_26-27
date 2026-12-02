using Microsoft.EntityFrameworkCore;
using Npgsql;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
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
            .Include(x => x.Stops)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Itinerary?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Itineraries
            .Include(x => x.Stops)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Result> SaveStopChangesAsync(Itinerary itinerary, CancellationToken cancellationToken)
    {
        // Check the aggregate's row version even when the clock returns the previous timestamp.
        dbContext.Entry(itinerary).Property(x => x.UpdatedAtUtc).IsModified = true;
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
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
                "The itinerary changed while saving the stop. Reload the itinerary and retry.",
                ErrorType.Conflict));
        }
    }

    public async Task<IReadOnlyList<Itinerary>> ListPublishedAsync(CancellationToken cancellationToken) =>
        await dbContext.Itineraries
            .AsNoTracking()
            .Where(x => x.Status == ItineraryStatus.Published)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
}
