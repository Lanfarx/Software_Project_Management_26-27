using TouristItineraries.Application.Experiences;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public interface IItineraryStore
{
    Task AddAsync(Itinerary itinerary, CancellationToken cancellationToken);
    Task<Itinerary?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Itinerary?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken);
    Task<Result> SaveChangesAsync(Itinerary itinerary, CancellationToken cancellationToken);
    Task<IReadOnlyList<PublishedItinerarySummary>> ListPublishedAsync(CancellationToken cancellationToken);
    Task<Itinerary?> FindPublishedByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<PublishedItinerarySummary>> ListOpenAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ExperienceResponse>> ListApprovedExperiencesAsync(Guid id, CancellationToken cancellationToken);
}
