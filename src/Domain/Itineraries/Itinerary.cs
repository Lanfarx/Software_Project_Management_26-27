using TouristItineraries.Domain.Common;

namespace TouristItineraries.Domain.Itineraries;

public sealed class Itinerary
{
    public const int TitleMaxLength = 200;
    public const int ThemeMaxLength = 100;
    public const int DescriptionMaxLength = 2000;
    public const int GeographicAreaMaxLength = 200;
    public const int TravelModeMaxLength = 100;
    public const int EstimatedDurationMaxLength = 100;
    public const int EditorIdMaxLength = 100;
    public const int MinimumStopsForPublication = 2;

    private readonly List<FixedStop> _stops = [];
    private readonly List<ParticipationChange> _participationChanges = [];

    private Itinerary() { }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Theme { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string GeographicArea { get; private set; } = string.Empty;
    public string? TravelMode { get; private set; }
    public string? EstimatedDuration { get; private set; }
    public ItineraryStatus Status { get; private set; }
    public ParticipationStatus ParticipationStatus { get; private set; }
    public string ResponsibleEditorId { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public DateTimeOffset? PublishedAtUtc { get; private set; }
    public IReadOnlyList<FixedStop> Stops => _stops.AsReadOnly();

    public static Result<Itinerary> Create(
        string responsibleEditorId,
        string? title,
        string? theme,
        string? description,
        string? geographicArea,
        string? travelMode,
        string? estimatedDuration,
        DateTimeOffset utcNow)
    {
        var errors = new List<DomainError>();

        var validEditorId = ValidateRequired(responsibleEditorId, "responsibleEditorId", "Responsible editor ID", EditorIdMaxLength, errors);
        var validTitle = ValidateRequired(title, "title", "Title", TitleMaxLength, errors);
        var validTheme = ValidateRequired(theme, "theme", "Theme", ThemeMaxLength, errors);
        var validDescription = ValidateRequired(description, "description", "Description", DescriptionMaxLength, errors);
        var validGeographicArea = ValidateRequired(geographicArea, "geographicArea", "Geographic area", GeographicAreaMaxLength, errors);
        var validTravelMode = ValidateOptional(travelMode, "travelMode", "Travel mode", TravelModeMaxLength, errors);
        var validEstimatedDuration = ValidateOptional(estimatedDuration, "estimatedDuration", "Estimated duration", EstimatedDurationMaxLength, errors);

        if (errors.Count > 0)
        {
            return Result.Failure<Itinerary>(errors);
        }

        return Result.Success(new Itinerary
        {
            Id = Guid.NewGuid(),
            Title = validTitle,
            Theme = validTheme,
            Description = validDescription,
            GeographicArea = validGeographicArea,
            TravelMode = validTravelMode,
            EstimatedDuration = validEstimatedDuration,
            Status = ItineraryStatus.Draft,
            ParticipationStatus = ParticipationStatus.Closed,
            ResponsibleEditorId = validEditorId,
            CreatedAtUtc = utcNow,
            UpdatedAtUtc = utcNow
        });
    }

    public Result EnsureOwnedBy(string editorId)
    {
        if (!string.Equals(ResponsibleEditorId, editorId, StringComparison.Ordinal))
        {
            return Result.Failure(new DomainError(
                "itinerary.forbidden",
                "Only the responsible editor can access this itinerary.",
                ErrorType.Forbidden));
        }

        return Result.Success();
    }

    public Result<FixedStop> AddStop(
        string? name, string? description, double? latitude, double? longitude, DateTimeOffset utcNow)
    {
        if (Status != ItineraryStatus.Draft)
        {
            return Result.Failure<FixedStop>(StopsRequireDraftError());
        }

        var position = _stops.Count == 0 ? 1 : _stops.Max(stop => stop.Position) + 1;
        var result = FixedStop.Create(Id, position, name, description, latitude, longitude);
        if (result.IsSuccess)
        {
            _stops.Add(result.Value);
            UpdatedAtUtc = utcNow;
        }

        return result;
    }

    public Result<FixedStop> EditStop(
        Guid stopId, string? name, string? description, double? latitude, double? longitude, DateTimeOffset utcNow)
    {
        if (Status != ItineraryStatus.Draft)
        {
            return Result.Failure<FixedStop>(StopsRequireDraftError());
        }

        var stop = _stops.Find(stop => stop.Id == stopId);
        if (stop is null)
        {
            return Result.Failure<FixedStop>(new DomainError(
                "stop.not_found", $"Stop '{stopId}' was not found in this itinerary.", ErrorType.NotFound));
        }

        var result = stop.Edit(name, description, latitude, longitude);
        if (result.IsSuccess)
        {
            UpdatedAtUtc = utcNow;
        }

        return result;
    }

    /// <summary>
    /// Applies an explicit 1-based stop sequence to a draft itinerary without altering stop details.
    /// </summary>
    public Result ReorderStops(IReadOnlyList<Guid>? stopIds, DateTimeOffset utcNow)
    {
        if (Status != ItineraryStatus.Draft)
        {
            return Result.Failure(StopsRequireDraftError());
        }

        if (stopIds is null)
        {
            return Result.Failure(new DomainError(
                "stops.order.required",
                "Stop order sequence is required.",
                ErrorType.Validation));
        }

        if (_stops.Count == 0 && stopIds.Count == 0)
        {
            return Result.Failure(new DomainError(
                "stops.order.empty",
                "Cannot define stop order for an itinerary with no fixed stops.",
                ErrorType.Validation));
        }

        var errors = new List<DomainError>();
        var stopsById = _stops.ToDictionary(stop => stop.Id);
        var seen = new HashSet<Guid>();
        var duplicates = new List<Guid>();
        var unknown = new List<Guid>();

        foreach (var stopId in stopIds)
        {
            if (!seen.Add(stopId))
            {
                if (!duplicates.Contains(stopId))
                {
                    duplicates.Add(stopId);
                }

                continue;
            }

            if (!stopsById.ContainsKey(stopId))
            {
                unknown.Add(stopId);
            }
        }

        if (duplicates.Count > 0)
        {
            errors.Add(new DomainError(
                "stops.order.duplicate",
                $"The stop sequence contains duplicate stop IDs: {string.Join(", ", duplicates)}.",
                ErrorType.Validation));
        }

        if (unknown.Count > 0)
        {
            errors.Add(new DomainError(
                "stops.order.unknown_stop",
                $"The stop sequence references stops that do not belong to this itinerary: {string.Join(", ", unknown)}.",
                ErrorType.Validation));
        }

        var missing = _stops
            .Where(stop => !seen.Contains(stop.Id))
            .Select(stop => stop.Id)
            .ToArray();
        if (missing.Length > 0)
        {
            errors.Add(new DomainError(
                "stops.order.missing_stops",
                $"The stop sequence must include all stops of the itinerary. Missing stop IDs: {string.Join(", ", missing)}.",
                ErrorType.Validation));
        }

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        for (var i = 0; i < stopIds.Count; i++)
        {
            stopsById[stopIds[i]].UpdatePosition(i + 1);
        }

        _stops.Sort((left, right) => left.Position.CompareTo(right.Position));
        UpdatedAtUtc = utcNow;
        return Result.Success();
    }

    public static DomainError ParticipationClosedError { get; } = new("itinerary.participation_closed",
        "Participation is closed. New proposals require a published itinerary with open participation.", ErrorType.Conflict);

    public Result EnsureOpenForProposals() =>
        Status == ItineraryStatus.Published && ParticipationStatus == ParticipationStatus.Open
            ? Result.Success()
            : Result.Failure(ParticipationClosedError);

    public bool HasSegment(Guid fromStopId, Guid toStopId)
    {
        var from = _stops.Find(stop => stop.Id == fromStopId);
        return from is not null && _stops.Exists(stop => stop.Id == toStopId && stop.Position - 1 == from.Position);
    }

    public Result<bool> SetParticipationStatus(ParticipationStatus nextStatus, DateTimeOffset changedAt)
    {
        if (nextStatus is not (ParticipationStatus.Open or ParticipationStatus.Closed))
        {
            return Result.Failure<bool>(new DomainError("participation.status.invalid",
                "Participation status must be Open or Closed.", ErrorType.Validation));
        }

        if (Status != ItineraryStatus.Published)
        {
            return Result.Failure<bool>(new DomainError("itinerary.not_published",
                "Participation can only be changed on a published itinerary.", ErrorType.Conflict));
        }

        if (ParticipationStatus == nextStatus)
        {
            return Result.Success(false);
        }

        var changedAtUtc = changedAt.ToUniversalTime();
        _participationChanges.Add(
            new ParticipationChange(Id, ResponsibleEditorId, ParticipationStatus, nextStatus, changedAtUtc));
        ParticipationStatus = nextStatus;
        UpdatedAtUtc = changedAtUtc;
        return Result.Success(true);
    }

    public Result Publish(DateTimeOffset utcNow)
    {
        if (Status != ItineraryStatus.Draft)
        {
            return Result.Failure(Status == ItineraryStatus.Published
                ? new DomainError("itinerary.already_published", "This itinerary is already published.", ErrorType.Conflict)
                : new DomainError("itinerary.not_draft", "Only draft itineraries can be published.", ErrorType.Conflict));
        }

        var errors = new List<DomainError>();
        ValidateRequired(Title, "title", "Title", TitleMaxLength, errors);
        ValidateRequired(Theme, "theme", "Theme", ThemeMaxLength, errors);
        ValidateRequired(Description, "description", "Description", DescriptionMaxLength, errors);

        var validStopCount = 0;
        var seenPositions = new HashSet<int>();
        var hasDuplicatePositions = false;
        foreach (var stop in _stops)
        {
            var errorCountBefore = errors.Count;
            stop.ValidateForPublish(errors);
            if (stop.Position > 0 && !seenPositions.Add(stop.Position))
            {
                hasDuplicatePositions = true;
            }

            if (errors.Count == errorCountBefore)
            {
                validStopCount++;
            }
        }

        if (hasDuplicatePositions)
        {
            errors.Add(new DomainError(
                "stops.position.duplicate",
                "Fixed stops must have unique positive positions.",
                ErrorType.Validation));
        }

        if (validStopCount < MinimumStopsForPublication)
        {
            errors.Add(new DomainError(
                "itinerary.publish.insufficient_stops",
                "An itinerary must have at least two valid fixed stops to be published.",
                ErrorType.Validation));
        }

        if (errors.Count > 0)
        {
            return Result.Failure(errors);
        }

        Status = ItineraryStatus.Published;
        PublishedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
        return Result.Success();
    }

    private static DomainError StopsRequireDraftError() => new(
        "itinerary.not_draft", "Stops can only be changed on a draft itinerary.", ErrorType.Conflict);

    internal static string ValidateRequired(
        string? value,
        string fieldKey,
        string label,
        int maxLength,
        List<DomainError> errors,
        string resource = "itinerary")
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new DomainError(
                $"{resource}.{fieldKey}.required",
                $"{label} is required.",
                ErrorType.Validation));
            return string.Empty;
        }

        var trimmed = value.Trim();
        if (trimmed.Contains('\0'))
        {
            errors.Add(new DomainError(
                $"{resource}.{fieldKey}.invalid", $"{label} cannot contain a null character.", ErrorType.Validation));
        }
        else if (trimmed.Length > maxLength)
        {
            errors.Add(new DomainError(
                $"{resource}.{fieldKey}.too_long",
                $"{label} must not exceed {maxLength} characters.",
                ErrorType.Validation));
        }

        return trimmed;
    }

    private static string? ValidateOptional(
        string? value,
        string fieldKey,
        string label,
        int maxLength,
        List<DomainError> errors)
    {
        if (value is null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new DomainError(
                $"itinerary.{fieldKey}.invalid",
                $"{label} cannot be blank when provided.",
                ErrorType.Validation));
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            errors.Add(new DomainError(
                $"itinerary.{fieldKey}.too_long",
                $"{label} must not exceed {maxLength} characters.",
                ErrorType.Validation));
        }

        return trimmed;
    }
}
