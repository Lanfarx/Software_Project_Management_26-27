using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;

namespace TouristItineraries.Application.Experiences;

public interface IProposalStore
{
    Task<Result> AddWhileParticipationOpenAsync(ExperienceProposal proposal, CancellationToken cancellationToken);
    Task<ExperienceProposal?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<Result> SavePriceAsync(CancellationToken cancellationToken);
}
