using TouristItineraries.Application.Common;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;

namespace TouristItineraries.Application.Experiences;

/// <summary>
/// Handles copying an operator's proposal to another segment on an open itinerary.
/// </summary>
public sealed class CopyProposalHandler(
    IItineraryStore itineraries,
    IProposalStore proposals,
    ICurrentUser currentUser,
    TimeProvider timeProvider)
{
    public async Task<Result<ProposalResponse>> HandleAsync(
        Guid proposalId, CopyProposalRequest request, CancellationToken cancellationToken)
    {
        var caller = currentUser.RequireOperator();
        if (caller.IsFailure)
        {
            return Result.Failure<ProposalResponse>(caller.Errors);
        }

        var source = await proposals.FindAsync(proposalId, cancellationToken);
        if (source is null)
        {
            return Result.Failure<ProposalResponse>(new DomainError(
                "proposal.not_found", $"Proposal '{proposalId}' was not found.", ErrorType.NotFound));
        }

        var ownership = source.EnsureOwnedBy(caller.Value);
        if (ownership.IsFailure)
        {
            return Result.Failure<ProposalResponse>(ownership.Errors);
        }

        var targetItineraryId = request.TargetItineraryId ?? source.ItineraryId;
        var targetItinerary = await itineraries.FindByIdAsync(targetItineraryId, cancellationToken);
        if (targetItinerary is null)
        {
            return Result.Failure<ProposalResponse>(new DomainError(
                "itinerary.not_found", $"Itinerary '{targetItineraryId}' was not found.", ErrorType.NotFound));
        }

        var targetValidation = source.ValidateCopyTarget(
            targetItinerary, request.FromStopId, request.ToStopId, caller.Value);
        if (targetValidation.IsFailure)
        {
            return Result.Failure<ProposalResponse>(targetValidation.Errors);
        }

        var schedule = source.Schedule;
        if (request.Schedule is not null)
        {
            var parsedSchedule = SubmitProposalHandler.ParseSchedule(request.Schedule);
            if (parsedSchedule.IsFailure)
            {
                return Result.Failure<ProposalResponse>(parsedSchedule.Errors);
            }

            schedule = parsedSchedule.Value;
        }

        var pricing = request.Pricing is not null
            ? SubmitProposalHandler.ParsePricing(request.Pricing)
            : source.Pricing;
        var priceEur = ResolveEffectivePrice(request.PriceEur, pricing, source.PriceEur);

        var details = new ExperienceDetails(
            request.Title ?? source.Title,
            request.Description ?? source.Description,
            request.ClearLocationLabel ? null : (request.LocationLabel ?? source.LocationLabel),
            request.Latitude ?? source.Coordinates.Latitude,
            request.Longitude ?? source.Coordinates.Longitude,
            pricing,
            priceEur,
            request.ClearDurationMinutes ? null : (request.DurationMinutes ?? source.DurationMinutes),
            schedule);

        var copy = source.CopyTo(
            targetItinerary,
            request.FromStopId,
            request.ToStopId,
            caller.Value,
            details,
            timeProvider.GetUtcNow());
        if (copy.IsFailure)
        {
            return Result.Failure<ProposalResponse>(copy.Errors);
        }

        var saved = await proposals.AddWhileParticipationOpenAsync(copy.Value, cancellationToken);
        return saved.IsSuccess
            ? Result.Success(ProposalResponse.FromDomain(copy.Value))
            : Result.Failure<ProposalResponse>(saved.Errors);
    }

    private static decimal? ResolveEffectivePrice(
        decimal? requestedPrice,
        ExperiencePricing? effectivePricing,
        decimal sourcePrice)
    {
        if (requestedPrice is not null)
        {
            return requestedPrice;
        }

        // Switching from Paid to Free without specifying priceEur clears the inherited paid amount to Free (0).
        return effectivePricing == ExperiencePricing.Free ? null : sourcePrice;
    }
}
