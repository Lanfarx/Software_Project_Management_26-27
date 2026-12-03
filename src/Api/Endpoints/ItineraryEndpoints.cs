using TouristItineraries.Api.Http;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;

namespace TouristItineraries.Api.Endpoints;

public static class ItineraryEndpoints
{
    public static IEndpointRouteBuilder MapItineraryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var editorGroup = endpoints
            .MapGroup("/api/editor/itineraries")
            .WithTags("Editor Itineraries");

        editorGroup.MapPost("/", async (
            CreateItineraryRequest request,
            CreateDraftItineraryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.ToHttpResult(created =>
                Results.Created($"/api/editor/itineraries/{created.Id}", created));
        });

        editorGroup.MapGet("/{id:guid}", async (
            Guid id,
            GetDraftItineraryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result.ToHttpResult(Results.Ok);
        });

        editorGroup.MapPost("/{id:guid}/stops", async (
            Guid id,
            FixedStopRequest request,
            SaveFixedStopHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, null, request, cancellationToken);
            return result.ToHttpResult(created =>
                Results.Created($"/api/editor/itineraries/{id}/stops/{created.Id}", created));
        });

        editorGroup.MapGet("/{id:guid}/stops/{stopId:guid}", async (
            Guid id,
            Guid stopId,
            GetDraftItineraryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result.ToHttpResult(itinerary =>
            {
                var stop = itinerary.Stops.SingleOrDefault(stop => stop.Id == stopId);
                return stop is not null
                    ? Results.Ok(stop)
                    : Result.Failure(new DomainError(
                        "stop.not_found", $"Stop '{stopId}' was not found in this itinerary.", ErrorType.NotFound))
                        .ToHttpResult();
            });
        });

        editorGroup.MapPut("/{id:guid}/stops/{stopId:guid}", async (
            Guid id,
            Guid stopId,
            FixedStopRequest request,
            SaveFixedStopHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, stopId, request, cancellationToken);
            return result.ToHttpResult(Results.Ok);
        });

        editorGroup.MapPut("/{id:guid}/stops/order", async (
            Guid id,
            ReorderStopsRequest request,
            ReorderFixedStopsHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, request, cancellationToken);
            return result.ToHttpResult(Results.Ok);
        });

        endpoints.MapGet("/api/itineraries", async (
            ListPublishedItinerariesHandler handler,
            CancellationToken cancellationToken) =>
        {
            var catalog = await handler.HandleAsync(cancellationToken);
            return Results.Ok(catalog);
        }).WithTags("Public Itineraries");

        return endpoints;
    }
}
