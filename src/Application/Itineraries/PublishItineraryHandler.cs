using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;

namespace TouristItineraries.Application.Itineraries;

public sealed class PublishItineraryHandler(
    IItineraryStore store,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
{
    public async Task<Result<ItineraryResponse>> HandleAsync(
        Guid itineraryId,
        CancellationToken cancellationToken)
    {
        var itineraryResult = await ItineraryAccess.LoadOwnedForUpdateAsync(
            store, currentUser, itineraryId, cancellationToken);
        if (itineraryResult.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(itineraryResult.Errors);
        }

        var itinerary = itineraryResult.Value;
        var published = itinerary.Publish(timeProvider.GetUtcNow());
        if (published.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(published.Errors);
        }

        var saved = await store.SaveChangesAsync(itinerary, cancellationToken);
        return saved.IsSuccess
            ? Result.Success(ItineraryResponse.FromDomain(itinerary))
            : Result.Failure<ItineraryResponse>(saved.Errors);
    }
}
