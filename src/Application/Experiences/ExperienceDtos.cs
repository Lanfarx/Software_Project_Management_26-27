using System.Text.Json.Serialization;
using TouristItineraries.Domain.Experiences;

namespace TouristItineraries.Application.Experiences;

public sealed record WeeklyTimeSlotRequest(string? Day, TimeOnly? StartsAt, TimeOnly? EndsAt);

public sealed record SubmitProposalRequest(
    Guid FromStopId, Guid ToStopId, string? Title, string? Description,
    string? LocationLabel, double? Latitude, double? Longitude, string? Pricing,
    [property: JsonNumberHandling(JsonNumberHandling.Strict)] decimal? PriceEur,
    [property: JsonNumberHandling(JsonNumberHandling.Strict)] int? DurationMinutes = null,
    IReadOnlyList<WeeklyTimeSlotRequest?>? Schedule = null);

public sealed record ChangeProposalPriceRequest(
    string? Pricing, [property: JsonNumberHandling(JsonNumberHandling.Strict)] decimal? PriceEur);

public sealed record WeeklyTimeSlotResponse(string Day, TimeOnly StartsAt, TimeOnly EndsAt);

public sealed record ExperienceResponse(
    Guid Id, Guid FromStopId, Guid ToStopId, string Title, string Description, string? LocationLabel,
    double Latitude, double Longitude, string Pricing, decimal PriceEur,
    int? DurationMinutes, IReadOnlyList<WeeklyTimeSlotResponse> Schedule)
{
    public static ExperienceResponse FromDomain(ExperienceProposal proposal) => new(
        proposal.Id, proposal.FromStopId, proposal.ToStopId, proposal.Title, proposal.Description,
        proposal.LocationLabel, proposal.Coordinates.Latitude, proposal.Coordinates.Longitude,
        proposal.Pricing.ToString(), proposal.PriceEur, proposal.DurationMinutes,
        proposal.Schedule.OrderBy(slot => slot.Day).ThenBy(slot => slot.StartsAt)
            .Select(slot => new WeeklyTimeSlotResponse(slot.Day.ToString(), slot.StartsAt, slot.EndsAt)).ToArray());
}

public sealed record ProposalResponse(
    Guid ItineraryId, string OperatorId, string Status, DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc, ExperienceResponse Experience)
{
    public static ProposalResponse FromDomain(ExperienceProposal proposal) => new(
        proposal.ItineraryId, proposal.OperatorId, proposal.Status.ToString(),
        proposal.CreatedAtUtc, proposal.UpdatedAtUtc, ExperienceResponse.FromDomain(proposal));
}
