using TouristItineraries.Api.Http;
using TouristItineraries.Application.Experiences;

namespace TouristItineraries.Api.Endpoints;

public static class OperatorProposalEndpoints
{
    public static IEndpointRouteBuilder MapOperatorProposalEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/operator").WithTags("Operator Proposals");

        group.MapGet("/itineraries", async (OperatorItineraryHandler handler, CancellationToken cancellationToken) =>
            (await handler.ListAsync(cancellationToken)).ToHttpResult(Results.Ok));

        group.MapGet("/itineraries/{itineraryId:guid}", async (
            Guid itineraryId, OperatorItineraryHandler handler, CancellationToken cancellationToken) =>
            (await handler.GetAsync(itineraryId, cancellationToken)).ToHttpResult(Results.Ok));

        group.MapPost("/itineraries/{itineraryId:guid}/proposals", async (
            Guid itineraryId, SubmitProposalRequest request, SubmitProposalHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(itineraryId, request, cancellationToken);
            return result.ToHttpResult(created =>
                Results.Created($"/api/operator/proposals/{created.Experience.Id}", created));
        }).Produces<ProposalResponse>(StatusCodes.Status201Created);

        group.MapGet("/proposals/{proposalId:guid}", async (
            Guid proposalId, ManageProposalHandler handler, CancellationToken cancellationToken) =>
            (await handler.GetAsync(proposalId, cancellationToken)).ToHttpResult(Results.Ok));

        group.MapPut("/proposals/{proposalId:guid}/price", async (
            Guid proposalId, ChangeProposalPriceRequest request, ManageProposalHandler handler,
            CancellationToken cancellationToken) =>
            (await handler.ChangePriceAsync(proposalId, request, cancellationToken)).ToHttpResult(Results.Ok));

        group.MapPost("/proposals/{proposalId:guid}/copy", async (
            Guid proposalId, CopyProposalRequest request, CopyProposalHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(proposalId, request, cancellationToken);
            return result.ToHttpResult(created =>
                Results.Created($"/api/operator/proposals/{created.Experience.Id}", created));
        })
            .WithSummary("Copy an operator proposal to another segment")
            .Produces<ProposalResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return endpoints;
    }
}
