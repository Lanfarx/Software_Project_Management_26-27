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

        editorGroup.MapPost("/{id:guid}/publish", async (
            Guid id,
            PublishItineraryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result.ToHttpResult(Results.Ok);
        })
            .WithSummary("Publish a draft itinerary")
            .Produces<ItineraryResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        editorGroup.MapPut("/{id:guid}/participation", async (
            Guid id,
            SetParticipationStatusRequest request,
            SetParticipationStatusHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, request, cancellationToken);
            return result.ToHttpResult(Results.Ok);
        })
            .WithSummary("Open or close participation on a published itinerary")
            .Produces<ItineraryResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        var publicGroup = endpoints
            .MapGroup("/api/itineraries")
            .WithTags("Public Itineraries");

        publicGroup.MapGet("/", async (
            ListPublishedItinerariesHandler handler,
            CancellationToken cancellationToken) =>
        {
            var catalog = await handler.HandleAsync(cancellationToken);
            return Results.Ok(catalog);
        })
            .WithSummary("Browse published thematic itineraries")
            .Produces<PublicCatalogResponse>(StatusCodes.Status200OK);

        publicGroup.MapGet("/{id:guid}", async (
            Guid id,
            GetPublishedItineraryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(id, cancellationToken);
            return result.ToHttpResult(Results.Ok);
        })
            .WithSummary("Get a published itinerary with its description, ordered fixed stops, and map route segments")
            .Produces<PublishedItineraryDetailResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }
}
