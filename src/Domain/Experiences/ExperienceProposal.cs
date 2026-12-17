using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Domain.Experiences;

public enum ProposalStatus { PendingApproval, Approved, Rejected, Withdrawn }

public enum ExperiencePricing { Free, Paid }

public sealed record WeeklyTimeSlot(DayOfWeek Day, TimeOnly StartsAt, TimeOnly EndsAt);

public sealed record ExperienceDetails(
    string? Title, string? Description, string? LocationLabel, double? Latitude, double? Longitude,
    ExperiencePricing? Pricing, decimal? PriceEur, int? DurationMinutes, IReadOnlyList<WeeklyTimeSlot> Schedule);

public sealed class ExperienceProposal
{
    public const int OperatorIdMaxLength = 100;
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int LocationLabelMaxLength = 200;

    private readonly List<WeeklyTimeSlot> _schedule = [];

    private ExperienceProposal() { }

    public Guid Id { get; private set; }
    public Guid ItineraryId { get; private set; }
    public Guid FromStopId { get; private set; }
    public Guid ToStopId { get; private set; }
    public string OperatorId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? LocationLabel { get; private set; }
    public Coordinates Coordinates { get; private set; } = null!;
    public ExperiencePricing Pricing { get; private set; }
    public decimal PriceEur { get; private set; }
    public int? DurationMinutes { get; private set; }
    public ProposalStatus Status { get; private set; }
    public Guid? SourceProposalId { get; private set; }
    public DateTimeOffset? CopiedAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public IReadOnlyList<WeeklyTimeSlot> Schedule => _schedule.AsReadOnly();

    public Result EnsureOwnedBy(string operatorId) =>
        string.Equals(OperatorId, operatorId, StringComparison.Ordinal)
            ? Result.Success()
            : Result.Failure(new DomainError("proposal.forbidden",
                "Only the owning operator can access this proposal.", ErrorType.Forbidden));

    public static Result<ExperienceProposal> Create(
        Itinerary itinerary, Guid fromStopId, Guid toStopId, string operatorId,
        ExperienceDetails details, DateTimeOffset now)
    {
        var access = itinerary.EnsureOpenForProposals();
        if (access.IsFailure)
        {
            return Result.Failure<ExperienceProposal>(access.Errors);
        }

        return CreateValidated(
            itinerary, fromStopId, toStopId, operatorId, details, now.ToUniversalTime(),
            sourceProposalId: null, copiedAtUtc: null);
    }

    /// <summary>
    /// Creates an independent PendingApproval copy of this proposal targeting another segment on an open itinerary.
    /// </summary>
    public Result<ExperienceProposal> CopyTo(
        Itinerary targetItinerary, Guid fromStopId, Guid toStopId, string operatorId,
        ExperienceDetails details, DateTimeOffset now)
    {
        var targetValidation = ValidateCopyTarget(targetItinerary, fromStopId, toStopId, operatorId);
        if (targetValidation.IsFailure)
        {
            return Result.Failure<ExperienceProposal>(targetValidation.Errors);
        }

        var timestamp = now.ToUniversalTime();
        return CreateValidated(
            targetItinerary, fromStopId, toStopId, operatorId, details, timestamp,
            sourceProposalId: Id, copiedAtUtc: timestamp);
    }

    public Result ValidateCopyTarget(Itinerary targetItinerary, Guid fromStopId, Guid toStopId, string operatorId)
    {
        var ownership = EnsureOwnedBy(operatorId);
        if (ownership.IsFailure)
        {
            return ownership;
        }

        var access = targetItinerary.EnsureOpenForProposals();
        if (access.IsFailure)
        {
            return access;
        }

        if (targetItinerary.Id == ItineraryId && fromStopId == FromStopId && toStopId == ToStopId)
        {
            return Result.Failure(new DomainError(
                "proposal.copy.same_segment",
                "Cannot copy a proposal to the same segment as the source proposal. Choose a different segment.",
                ErrorType.Conflict));
        }

        return Result.Success();
    }

    private static Result<ExperienceProposal> CreateValidated(
        Itinerary itinerary, Guid fromStopId, Guid toStopId, string operatorId,
        ExperienceDetails details, DateTimeOffset timestamp, Guid? sourceProposalId, DateTimeOffset? copiedAtUtc)
    {
        var errors = new List<DomainError>();
        if (!itinerary.HasSegment(fromStopId, toStopId))
        {
            errors.Add(Invalid("segment", "Use the IDs of two consecutive stops in itinerary order."));
        }

        var title = Itinerary.ValidateRequired(details.Title, "title", "Title", TitleMaxLength, errors, "proposal");
        var description = Itinerary.ValidateRequired(
            details.Description, "description", "Description", DescriptionMaxLength, errors, "proposal");
        var location = details.LocationLabel is null ? null : Itinerary.ValidateRequired(
            details.LocationLabel, "locationLabel", "Location label", LocationLabelMaxLength, errors, "proposal");
        var coordinates = Coordinates.Create(details.Latitude, details.Longitude, "proposal");
        errors.AddRange(coordinates.Errors);
        var price = ValidatePrice(details.Pricing, details.PriceEur);
        errors.AddRange(price.Errors);

        if (details.DurationMinutes is <= 0)
        {
            errors.Add(Invalid("durationMinutes", "Duration must be a positive number of minutes."));
        }

        var schedule = details.Schedule
            .Select(slot => slot with { })
            .OrderBy(slot => slot.Day)
            .ThenBy(slot => slot.StartsAt)
            .ToArray();
        ValidateSchedule(schedule, errors);
        if (errors.Count > 0)
        {
            return Result.Failure<ExperienceProposal>(errors);
        }

        var proposal = new ExperienceProposal
        {
            Id = Guid.NewGuid(),
            ItineraryId = itinerary.Id,
            FromStopId = fromStopId,
            ToStopId = toStopId,
            OperatorId = operatorId,
            Title = title,
            Description = description,
            LocationLabel = location,
            Coordinates = coordinates.Value,
            Pricing = details.Pricing!.Value,
            PriceEur = price.Value,
            DurationMinutes = details.DurationMinutes,
            Status = ProposalStatus.PendingApproval,
            SourceProposalId = sourceProposalId,
            CopiedAtUtc = copiedAtUtc,
            CreatedAtUtc = timestamp,
            UpdatedAtUtc = timestamp
        };
        proposal._schedule.AddRange(schedule);
        return Result.Success(proposal);
    }

    public Result<bool> ChangePrice(ExperiencePricing? pricing, decimal? priceEur, DateTimeOffset now)
    {
        var price = ValidatePrice(pricing, priceEur);
        if (price.IsFailure)
        {
            return Result.Failure<bool>(price.Errors);
        }

        if (Status is not (ProposalStatus.PendingApproval or ProposalStatus.Approved))
        {
            return Result.Failure<bool>(new DomainError("proposal.price_change_not_allowed",
                "Only pending or approved proposals can have their price changed.", ErrorType.Conflict));
        }

        if (Pricing == pricing && PriceEur == price.Value)
        {
            return Result.Success(false);
        }

        Pricing = pricing!.Value;
        PriceEur = price.Value;
        Status = ProposalStatus.PendingApproval;
        UpdatedAtUtc = now.ToUniversalTime();
        return Result.Success(true);
    }

    private static Result<decimal> ValidatePrice(ExperiencePricing? pricing, decimal? priceEur) =>
        (pricing, priceEur) switch
        {
            (ExperiencePricing.Free, null or 0) => Result.Success(0m),
            (ExperiencePricing.Free, _) => Result.Failure<decimal>(
                Invalid("priceEur", "A Free experience must have a price of zero euros per person.")),
            (ExperiencePricing.Paid, > 0) => Result.Success(priceEur.Value),
            (ExperiencePricing.Paid, _) => Result.Failure<decimal>(
                Invalid("priceEur", "A Paid experience requires a price greater than zero euros per person.")),
            _ => Result.Failure<decimal>(Invalid("pricing", "Pricing must be Free or Paid."))
        };

    private static void ValidateSchedule(WeeklyTimeSlot[] schedule, List<DomainError> errors)
    {
        if (schedule.Any(slot => !Enum.IsDefined(slot.Day) || slot.StartsAt >= slot.EndsAt))
        {
            errors.Add(Invalid("schedule", "Each time slot needs a weekday and a start time before its end time."));
            return;
        }

        for (var index = 1; index < schedule.Length; index++)
        {
            var previous = schedule[index - 1];
            var current = schedule[index];
            if (previous.Day == current.Day && previous.EndsAt > current.StartsAt)
            {
                errors.Add(Invalid("schedule", $"Time slots overlap on {current.Day}."));
                return;
            }
        }
    }

    private static DomainError Invalid(string field, string message) =>
        new($"proposal.{field}.invalid", message, ErrorType.Validation);
}
