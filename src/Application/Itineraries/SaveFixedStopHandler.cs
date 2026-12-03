using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;

namespace TouristItineraries.Application.Itineraries;

public sealed class SaveFixedStopHandler(
    IItineraryStore store,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
{
    public async Task<Result<FixedStopResponse>> HandleAsync(
        Guid itineraryId,
        Guid? stopId,
        FixedStopRequest request,
        CancellationToken cancellationToken)
    {
        var itineraryResult = await ItineraryAccess.LoadOwnedForUpdateAsync(
            store, currentUser, itineraryId, cancellationToken);
        if (itineraryResult.IsFailure)
        {
            return Result.Failure<FixedStopResponse>(itineraryResult.Errors);
        }

        var itinerary = itineraryResult.Value;
        var now = timeProvider.GetUtcNow();
        var stop = stopId is Guid id
            ? itinerary.EditStop(id, request.Name, request.Description, request.Latitude, request.Longitude, now)
            : itinerary.AddStop(request.Name, request.Description, request.Latitude, request.Longitude, now);
        if (stop.IsFailure)
        {
            return Result.Failure<FixedStopResponse>(stop.Errors);
        }

        var saved = await store.SaveStopChangesAsync(itinerary, cancellationToken);
        return saved.IsSuccess
            ? Result.Success(FixedStopResponse.FromDomain(stop.Value))
            : Result.Failure<FixedStopResponse>(saved.Errors);
    }
}
