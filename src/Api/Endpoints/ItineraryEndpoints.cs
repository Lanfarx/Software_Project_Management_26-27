using TouristItineraries.Api.Http;
using TouristItineraries.Application.Itineraries;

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
