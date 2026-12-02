using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;

namespace TouristItineraries.Application.Itineraries;

/// <summary>
/// Handles explicit reordering of fixed stops on a draft itinerary.
/// </summary>
public sealed class ReorderFixedStopsHandler(
    IItineraryStore store,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
{
    public async Task<Result<ItineraryResponse>> HandleAsync(
        Guid itineraryId,
        ReorderStopsRequest request,
        CancellationToken cancellationToken)
    {
        var itineraryResult = await ItineraryAccess.LoadOwnedForUpdateAsync(
            store, currentUser, itineraryId, cancellationToken);
        if (itineraryResult.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(itineraryResult.Errors);
        }

        var itinerary = itineraryResult.Value;
        var reordered = itinerary.ReorderStops(request.StopIds, timeProvider.GetUtcNow());
        if (reordered.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(reordered.Errors);
        }

        var saved = await store.SaveStopChangesAsync(itinerary, cancellationToken);
        return saved.IsSuccess
            ? Result.Success(ItineraryResponse.FromDomain(itinerary))
            : Result.Failure<ItineraryResponse>(saved.Errors);
    }
}
