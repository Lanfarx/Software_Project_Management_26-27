using TouristItineraries.Application.Common;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;

namespace TouristItineraries.Application.Experiences;

public sealed class OperatorItineraryHandler(IItineraryStore store, ICurrentUser currentUser)
{
    public async Task<Result<IReadOnlyList<PublishedItinerarySummary>>> ListAsync(CancellationToken cancellationToken)
    {
        var caller = currentUser.RequireOperator();
        return caller.IsSuccess
            ? Result.Success(await store.ListOpenAsync(cancellationToken))
            : Result.Failure<IReadOnlyList<PublishedItinerarySummary>>(caller.Errors);
    }

    public async Task<Result<PublishedItineraryDetailResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var caller = currentUser.RequireOperator();
        if (caller.IsFailure)
        {
            return Result.Failure<PublishedItineraryDetailResponse>(caller.Errors);
        }

        var itinerary = await store.FindPublishedByIdAsync(id, cancellationToken);
        if (itinerary is null)
        {
            return Result.Failure<PublishedItineraryDetailResponse>(new DomainError("itinerary.not_found",
                $"Itinerary '{id}' was not found.", ErrorType.NotFound));
        }

        var participation = itinerary.EnsureOpenForProposals();
        return participation.IsSuccess
            ? Result.Success(PublishedItineraryDetailResponse.FromDomain(itinerary))
            : Result.Failure<PublishedItineraryDetailResponse>(participation.Errors);
    }
}
