using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public sealed record CreateItineraryRequest(
    string? Title,
    string? Theme,
    string? Description,
    string? GeographicArea,
    string? TravelMode = null,
    string? EstimatedDuration = null);

public sealed record ItineraryResponse(
    Guid Id,
    string Title,
    string Theme,
    string Description,
    string GeographicArea,
    string? TravelMode,
    string? EstimatedDuration,
    string Status,
    string ParticipationStatus,
    string ResponsibleEditorId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc)
{
    public static ItineraryResponse FromDomain(Itinerary itinerary) => new(
        itinerary.Id,
        itinerary.Title,
        itinerary.Theme,
        itinerary.Description,
        itinerary.GeographicArea,
        itinerary.TravelMode,
        itinerary.EstimatedDuration,
        itinerary.Status.ToString(),
        itinerary.ParticipationStatus.ToString(),
        itinerary.ResponsibleEditorId,
        itinerary.CreatedAtUtc,
        itinerary.UpdatedAtUtc);
}

public sealed record PublishedItinerarySummary(
    Guid Id,
    string Title,
    string Theme,
    string ShortDescription,
    string GeographicArea)
{
    private const int ShortDescriptionMaxLength = 200;

    public static PublishedItinerarySummary FromDomain(Itinerary itinerary)
    {
        var shortDescription = itinerary.Description.Length <= ShortDescriptionMaxLength
            ? itinerary.Description
            : string.Concat(itinerary.Description.AsSpan(0, ShortDescriptionMaxLength - 3), "...");

        return new(
            itinerary.Id,
            itinerary.Title,
            itinerary.Theme,
            shortDescription,
            itinerary.GeographicArea);
    }
}

public sealed record PublicCatalogResponse(
    IReadOnlyList<PublishedItinerarySummary> Items,
    string? Message);
