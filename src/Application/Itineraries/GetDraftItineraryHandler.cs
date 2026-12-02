using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;

namespace TouristItineraries.Application.Itineraries;

public sealed class GetDraftItineraryHandler(
    IItineraryStore store,
    ICurrentUser currentUser)
{
    public async Task<Result<ItineraryResponse>> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var editorResult = currentUser.RequireEditor();
        if (editorResult.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(editorResult.Errors);
        }

        var itinerary = await store.FindByIdAsync(id, cancellationToken);
        if (itinerary is null)
        {
            return Result.Failure<ItineraryResponse>(new DomainError(
                "itinerary.not_found",
                $"Itinerary '{id}' was not found.",
                ErrorType.NotFound));
        }

        var ownershipResult = itinerary.EnsureOwnedBy(editorResult.Value);
        if (ownershipResult.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(ownershipResult.Errors);
        }

        return Result.Success(ItineraryResponse.FromDomain(itinerary));
    }
}
