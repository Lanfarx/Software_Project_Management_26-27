using TouristItineraries.Application.Common;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Experiences;

namespace TouristItineraries.Application.Experiences;

public sealed class SubmitProposalHandler(
    IItineraryStore itineraries, IProposalStore proposals, ICurrentUser currentUser, TimeProvider timeProvider)
{
    public async Task<Result<ProposalResponse>> HandleAsync(
        Guid itineraryId, SubmitProposalRequest request, CancellationToken cancellationToken)
    {
        var caller = currentUser.RequireOperator();
        if (caller.IsFailure)
        {
            return Result.Failure<ProposalResponse>(caller.Errors);
        }

        var itinerary = await itineraries.FindByIdAsync(itineraryId, cancellationToken);
        if (itinerary is null)
        {
            return Result.Failure<ProposalResponse>(new DomainError("itinerary.not_found",
                $"Itinerary '{itineraryId}' was not found.", ErrorType.NotFound));
        }

        var participation = itinerary.EnsureOpenForProposals();
        if (participation.IsFailure)
        {
            return Result.Failure<ProposalResponse>(participation.Errors);
        }

        var schedule = ParseSchedule(request.Schedule);
        if (schedule.IsFailure)
        {
            return Result.Failure<ProposalResponse>(schedule.Errors);
        }

        var details = new ExperienceDetails(request.Title, request.Description, request.LocationLabel,
            request.Latitude, request.Longitude, ParsePricing(request.Pricing), request.PriceEur, request.DurationMinutes, schedule.Value);
        var proposal = ExperienceProposal.Create(
            itinerary, request.FromStopId, request.ToStopId, caller.Value, details, timeProvider.GetUtcNow());
        if (proposal.IsFailure)
        {
            return Result.Failure<ProposalResponse>(proposal.Errors);
        }

        var saved = await proposals.AddWhileParticipationOpenAsync(proposal.Value, cancellationToken);
        return saved.IsSuccess
            ? Result.Success(ProposalResponse.FromDomain(proposal.Value))
            : Result.Failure<ProposalResponse>(saved.Errors);
    }

    internal static Result<IReadOnlyList<WeeklyTimeSlot>> ParseSchedule(IReadOnlyList<WeeklyTimeSlotRequest?>? slots)
    {
        var schedule = new List<WeeklyTimeSlot>();
        foreach (var slot in slots ?? [])
        {
            if (slot?.Day is not string dayName || !Enum.TryParse<DayOfWeek>(dayName, out var day) ||
                day.ToString() != dayName || slot.StartsAt is not TimeOnly startsAt || slot.EndsAt is not TimeOnly endsAt)
            {
                return Result.Failure<IReadOnlyList<WeeklyTimeSlot>>(new DomainError("proposal.schedule.invalid",
                    "Each time slot requires a weekday, startsAt and endsAt.", ErrorType.Validation));
            }

            schedule.Add(new WeeklyTimeSlot(day, startsAt, endsAt));
        }

        return Result.Success<IReadOnlyList<WeeklyTimeSlot>>(schedule);
    }

    internal static ExperiencePricing? ParsePricing(string? pricing) => pricing switch
    {
        nameof(ExperiencePricing.Free) => ExperiencePricing.Free,
        nameof(ExperiencePricing.Paid) => ExperiencePricing.Paid,
        _ => null
    };
}
