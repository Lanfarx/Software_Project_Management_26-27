using TouristItineraries.Application.Common;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;

namespace TouristItineraries.Application.Experiences;

public sealed class ManageProposalHandler(IProposalStore proposals, ICurrentUser currentUser, TimeProvider timeProvider)
{
    public async Task<Result<ProposalResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var owned = await FindOwnedAsync(id, cancellationToken);
        return owned.IsSuccess
            ? Result.Success(ProposalResponse.FromDomain(owned.Value))
            : Result.Failure<ProposalResponse>(owned.Errors);
    }

    public async Task<Result<ProposalResponse>> ChangePriceAsync(
        Guid id, ChangeProposalPriceRequest request, CancellationToken cancellationToken)
    {
        var owned = await FindOwnedAsync(id, cancellationToken);
        if (owned.IsFailure)
        {
            return Result.Failure<ProposalResponse>(owned.Errors);
        }

        var changed = owned.Value.ChangePrice(
            SubmitProposalHandler.ParsePricing(request.Pricing), request.PriceEur, timeProvider.GetUtcNow());
        if (changed.IsFailure)
        {
            return Result.Failure<ProposalResponse>(changed.Errors);
        }

        if (changed.Value)
        {
            var saved = await proposals.SavePriceAsync(cancellationToken);
            if (saved.IsFailure)
            {
                return Result.Failure<ProposalResponse>(saved.Errors);
            }
        }

        return Result.Success(ProposalResponse.FromDomain(owned.Value));
    }

    private async Task<Result<ExperienceProposal>> FindOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var caller = currentUser.RequireOperator();
        if (caller.IsFailure)
        {
            return Result.Failure<ExperienceProposal>(caller.Errors);
        }

        var proposal = await proposals.FindAsync(id, cancellationToken);
        if (proposal is null)
        {
            return Result.Failure<ExperienceProposal>(new DomainError("proposal.not_found",
                $"Proposal '{id}' was not found.", ErrorType.NotFound));
        }

        return string.Equals(proposal.OperatorId, caller.Value, StringComparison.Ordinal)
            ? Result.Success(proposal)
            : Result.Failure<ExperienceProposal>(new DomainError("proposal.forbidden",
                "Only the owning operator can access this proposal.", ErrorType.Forbidden));
    }
}
