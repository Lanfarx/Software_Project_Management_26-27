using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public sealed class SetParticipationStatusHandler(
    IItineraryStore store,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
{
    public async Task<Result<ItineraryResponse>> HandleAsync(
        Guid itineraryId, SetParticipationStatusRequest request, CancellationToken cancellationToken)
    {
        var owned = await ItineraryAccess.LoadOwnedForUpdateAsync(
            store, currentUser, itineraryId, cancellationToken);
        if (owned.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(owned.Errors);
        }

        var nextStatus = request.ParticipationStatus switch
        {
            nameof(ParticipationStatus.Open) => ParticipationStatus.Open,
            nameof(ParticipationStatus.Closed) => ParticipationStatus.Closed,
            _ => (ParticipationStatus?)null
        };
        if (nextStatus is null)
        {
            return Result.Failure<ItineraryResponse>(new DomainError("participation.status.invalid",
                "Participation status must be Open or Closed.", ErrorType.Validation));
        }

        var itinerary = owned.Value;
        var change = itinerary.SetParticipationStatus(nextStatus.Value, timeProvider.GetUtcNow());
        if (change.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(change.Errors);
        }

        if (change.Value)
        {
            var saved = await store.SaveChangesAsync(itinerary, cancellationToken);
            if (saved.IsFailure)
            {
                return Result.Failure<ItineraryResponse>(saved.Errors);
            }
        }

        return Result.Success(ItineraryResponse.FromDomain(itinerary));
    }
}
