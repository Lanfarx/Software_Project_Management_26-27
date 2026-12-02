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
    public IReadOnlyList<FixedStopResponse> Stops { get; init; } = [];
    public IReadOnlyList<RouteSegmentResponse> Segments { get; init; } = [];

    public static ItineraryResponse FromDomain(Itinerary itinerary)
    {
        var stops = itinerary.Stops.OrderBy(stop => stop.Position).Select(FixedStopResponse.FromDomain).ToArray();
        var segments = stops.Zip(stops.Skip(1), (from, to) => new RouteSegmentResponse(from.Id, to.Id)).ToArray();
        return new(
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
            itinerary.UpdatedAtUtc)
        {
            Stops = stops,
            Segments = segments
        };
    }
}

public sealed record FixedStopRequest(string? Name, string? Description, double? Latitude, double? Longitude);

public sealed record ReorderStopsRequest(IReadOnlyList<Guid>? StopIds);

public sealed record FixedStopResponse(
    Guid Id, string Name, string Description, double Latitude, double Longitude, int Position)
{
    public static FixedStopResponse FromDomain(FixedStop stop) => new(
        stop.Id, stop.Name, stop.Description, stop.Coordinates.Latitude, stop.Coordinates.Longitude, stop.Position);
}

public sealed record RouteSegmentResponse(Guid FromStopId, Guid ToStopId);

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
