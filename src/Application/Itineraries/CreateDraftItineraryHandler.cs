using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public sealed class CreateDraftItineraryHandler(
    IItineraryStore store,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
{
    public async Task<Result<ItineraryResponse>> HandleAsync(
        CreateItineraryRequest request,
        CancellationToken cancellationToken)
    {
        var editorResult = currentUser.RequireEditor();
        if (editorResult.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(editorResult.Errors);
        }

        var itineraryResult = Itinerary.Create(
            editorResult.Value,
            request.Title,
            request.Theme,
            request.Description,
            request.GeographicArea,
            request.TravelMode,
            request.EstimatedDuration,
            timeProvider.GetUtcNow());

        if (itineraryResult.IsFailure)
        {
            return Result.Failure<ItineraryResponse>(itineraryResult.Errors);
        }

        await store.AddAsync(itineraryResult.Value, cancellationToken);
        return Result.Success(ItineraryResponse.FromDomain(itineraryResult.Value));
    }
}
