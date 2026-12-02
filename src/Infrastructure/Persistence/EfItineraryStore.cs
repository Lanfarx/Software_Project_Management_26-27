using Microsoft.EntityFrameworkCore;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Itineraries;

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
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Itinerary>> ListPublishedAsync(CancellationToken cancellationToken) =>
        await dbContext.Itineraries
            .AsNoTracking()
            .Where(x => x.Status == ItineraryStatus.Published)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
}
