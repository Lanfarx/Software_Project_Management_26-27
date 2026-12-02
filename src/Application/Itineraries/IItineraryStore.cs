using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public interface IItineraryStore
{
    Task AddAsync(Itinerary itinerary, CancellationToken cancellationToken);
    Task<Itinerary?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Itinerary?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken);
    Task<Result> SaveStopChangesAsync(Itinerary itinerary, CancellationToken cancellationToken);
    Task<IReadOnlyList<Itinerary>> ListPublishedAsync(CancellationToken cancellationToken);
}
