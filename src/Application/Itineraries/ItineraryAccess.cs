using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

internal static class ItineraryAccess
{
    internal static Task<Result<Itinerary>> LoadOwnedForReadAsync(
        IItineraryStore store,
        ICurrentUser currentUser,
        Guid itineraryId,
        CancellationToken cancellationToken) =>
        LoadOwnedAsync(currentUser, itineraryId, ct => store.FindByIdAsync(itineraryId, ct), cancellationToken);

    internal static Task<Result<Itinerary>> LoadOwnedForUpdateAsync(
        IItineraryStore store,
        ICurrentUser currentUser,
        Guid itineraryId,
        CancellationToken cancellationToken) =>
        LoadOwnedAsync(currentUser, itineraryId, ct => store.FindForUpdateAsync(itineraryId, ct), cancellationToken);

    private static async Task<Result<Itinerary>> LoadOwnedAsync(
        ICurrentUser currentUser,
        Guid itineraryId,
        Func<CancellationToken, Task<Itinerary?>> findAsync,
        CancellationToken cancellationToken)
    {
        var editor = currentUser.RequireEditor();
        if (editor.IsFailure)
        {
            return Result.Failure<Itinerary>(editor.Errors);
        }

        var itinerary = await findAsync(cancellationToken);
        if (itinerary is null)
        {
            return Result.Failure<Itinerary>(new DomainError(
                "itinerary.not_found", $"Itinerary '{itineraryId}' was not found.", ErrorType.NotFound));
        }

        var ownership = itinerary.EnsureOwnedBy(editor.Value);
        return ownership.IsSuccess
            ? Result.Success(itinerary)
            : Result.Failure<Itinerary>(ownership.Errors);
    }
}
