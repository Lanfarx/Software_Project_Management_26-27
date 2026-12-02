using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public interface IItineraryStore
{
    Task AddAsync(Itinerary itinerary, CancellationToken cancellationToken);
    Task<Itinerary?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Itinerary>> ListPublishedAsync(CancellationToken cancellationToken);
}
