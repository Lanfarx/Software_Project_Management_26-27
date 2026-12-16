using System.Linq.Expressions;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Itineraries;

public sealed record SetParticipationStatusRequest(string? ParticipationStatus);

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
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? PublishedAtUtc = null)
{
    public IReadOnlyList<FixedStopResponse> Stops { get; init; } = [];
    public IReadOnlyList<RouteSegmentResponse> Segments { get; init; } = [];

    public static ItineraryResponse FromDomain(Itinerary itinerary)
    {
        var (stops, segments, _) = ItineraryRouteMapper.Map(itinerary);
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
            itinerary.UpdatedAtUtc,
            itinerary.PublishedAtUtc)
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

public sealed record MapSegmentResponse(
    int Order,
    Guid FromStopId,
    Guid ToStopId,
    double FromLatitude,
    double FromLongitude,
    double ToLatitude,
    double ToLongitude);

public sealed record PublishedItinerarySummary(
    Guid Id,
    string Title,
    string Theme,
    string ShortDescription,
    string GeographicArea)
{
    public const int ShortDescriptionMaxLength = 200;

    public static Expression<Func<Itinerary, PublishedItinerarySummary>> Projection { get; } =
        itinerary => new PublishedItinerarySummary(
            itinerary.Id,
            itinerary.Title,
            itinerary.Theme,
            itinerary.Description.Length <= ShortDescriptionMaxLength
                ? itinerary.Description
                : itinerary.Description.Substring(0, ShortDescriptionMaxLength - 3) + "...",
            itinerary.GeographicArea);
}

public sealed record PublishedItineraryDetailResponse(
    Guid Id,
    string Title,
    string Theme,
    string Description,
    string GeographicArea,
    string? TravelMode,
    string? EstimatedDuration,
    DateTimeOffset? PublishedAtUtc)
{
    public IReadOnlyList<FixedStopResponse> Stops { get; init; } = [];
    public IReadOnlyList<RouteSegmentResponse> Segments { get; init; } = [];
    public IReadOnlyList<MapSegmentResponse> MapSegments { get; init; } = [];
    public IReadOnlyList<ExperienceResponse> Experiences { get; init; } = [];

    public static PublishedItineraryDetailResponse FromDomain(Itinerary itinerary)
    {
        var (stops, segments, mapSegments) = ItineraryRouteMapper.Map(itinerary);
        return new(
            itinerary.Id,
            itinerary.Title,
            itinerary.Theme,
            itinerary.Description,
            itinerary.GeographicArea,
            itinerary.TravelMode,
            itinerary.EstimatedDuration,
            itinerary.PublishedAtUtc)
        {
            Stops = stops,
            Segments = segments,
            MapSegments = mapSegments
        };
    }
}

public sealed record PublicCatalogResponse(
    IReadOnlyList<PublishedItinerarySummary> Items,
    string? Message);

internal static class ItineraryRouteMapper
{
    internal static (
        FixedStopResponse[] Stops,
        RouteSegmentResponse[] Segments,
        MapSegmentResponse[] MapSegments) Map(Itinerary itinerary)
    {
        var stops = itinerary.Stops.OrderBy(stop => stop.Position).Select(FixedStopResponse.FromDomain).ToArray();
        var segments = stops.Zip(stops.Skip(1), (from, to) => new RouteSegmentResponse(from.Id, to.Id)).ToArray();
        var mapSegments = stops
            .Zip(stops.Skip(1))
            .Select((pair, index) => new MapSegmentResponse(
                index + 1,
                pair.First.Id,
                pair.Second.Id,
                pair.First.Latitude,
                pair.First.Longitude,
                pair.Second.Latitude,
                pair.Second.Longitude))
            .ToArray();
        return (stops, segments, mapSegments);
    }
}
