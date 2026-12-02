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

    private readonly List<FixedStop> _stops = [];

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
            return StopsRequireDraft();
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
            return StopsRequireDraft();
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

    private static Result<FixedStop> StopsRequireDraft() => Result.Failure<FixedStop>(new DomainError(
        "itinerary.not_draft", "Stops can only be changed on a draft itinerary.", ErrorType.Conflict));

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
