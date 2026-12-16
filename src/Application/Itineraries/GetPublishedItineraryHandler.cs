using TouristItineraries.Domain.Common;

namespace TouristItineraries.Application.Itineraries;

public sealed class GetPublishedItineraryHandler(IItineraryStore store)
{
    public async Task<Result<PublishedItineraryDetailResponse>> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var itinerary = await store.FindPublishedByIdAsync(id, cancellationToken);
        if (itinerary is null)
        {
            return Result.Failure<PublishedItineraryDetailResponse>(new DomainError(
                "itinerary.not_found",
                $"Itinerary '{id}' was not found.",
                ErrorType.NotFound));
        }

        var experiences = await store.ListApprovedExperiencesAsync(id, cancellationToken);
        return Result.Success(PublishedItineraryDetailResponse.FromDomain(itinerary) with { Experiences = experiences });
    }
}
