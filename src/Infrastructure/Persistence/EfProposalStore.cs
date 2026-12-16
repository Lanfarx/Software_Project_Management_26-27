using Microsoft.EntityFrameworkCore;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Infrastructure.Persistence;

public sealed class EfProposalStore(AppDbContext dbContext) : IProposalStore
{
    public async Task<Result> AddWhileParticipationOpenAsync(
        ExperienceProposal proposal, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        // A shared row lock permits simultaneous submissions and serializes them against closing participation.
        var eligible = await dbContext.Database.SqlQuery<int>($"""
            SELECT 1 FROM itineraries
            WHERE id = {proposal.ItineraryId}
              AND status = {nameof(ItineraryStatus.Published)}
              AND participation_status = {nameof(ParticipationStatus.Open)}
            FOR SHARE
            """).ToListAsync(cancellationToken);
        if (eligible.Count == 0)
        {
            return Result.Failure(Itinerary.ParticipationClosedError);
        }

        dbContext.Set<ExperienceProposal>().Add(proposal);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result.Success();
    }

    public Task<ExperienceProposal?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Set<ExperienceProposal>().SingleOrDefaultAsync(proposal => proposal.Id == id, cancellationToken);

    public async Task<Result> SavePriceAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(new DomainError("proposal.concurrent_change",
                "The proposal changed concurrently. Reload it and retry.", ErrorType.Conflict));
        }
    }
}
