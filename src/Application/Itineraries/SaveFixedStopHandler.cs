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
        var editor = currentUser.RequireEditor();
        if (editor.IsFailure)
        {
            return Result.Failure<FixedStopResponse>(editor.Errors);
        }

        var itinerary = await store.FindForUpdateAsync(itineraryId, cancellationToken);
        if (itinerary is null)
        {
            return Result.Failure<FixedStopResponse>(new DomainError(
                "itinerary.not_found", $"Itinerary '{itineraryId}' was not found.", ErrorType.NotFound));
        }

        var ownership = itinerary.EnsureOwnedBy(editor.Value);
        if (ownership.IsFailure)
        {
            return Result.Failure<FixedStopResponse>(ownership.Errors);
        }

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
