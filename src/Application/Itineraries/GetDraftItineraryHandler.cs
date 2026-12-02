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
        var itineraryResult = await ItineraryAccess.LoadOwnedForReadAsync(
            store, currentUser, id, cancellationToken);
        return itineraryResult.IsSuccess
            ? Result.Success(ItineraryResponse.FromDomain(itineraryResult.Value))
            : Result.Failure<ItineraryResponse>(itineraryResult.Errors);
    }
}
