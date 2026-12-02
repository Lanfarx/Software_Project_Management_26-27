using TouristItineraries.Domain.Common;

namespace TouristItineraries.Domain.Itineraries;

public sealed record Coordinates
{
    private Coordinates() { }

    private Coordinates(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public double Latitude { get; private init; }
    public double Longitude { get; private init; }

    public static Result<Coordinates> Create(double? latitude, double? longitude)
    {
        var errors = new List<DomainError>();
        Validate(latitude, "latitude", 90, errors);
        Validate(longitude, "longitude", 180, errors);

        return errors.Count == 0
            ? Result.Success(new Coordinates(latitude!.Value, longitude!.Value))
            : Result.Failure<Coordinates>(errors);
    }

    private static void Validate(double? value, string field, int limit, List<DomainError> errors)
    {
        if (value is null)
        {
            errors.Add(new DomainError($"stop.{field}.required", $"The {field} is required.", ErrorType.Validation));
        }
        else if (!double.IsFinite(value.Value) || Math.Abs(value.Value) > limit)
        {
            errors.Add(new DomainError(
                $"stop.{field}.out_of_range",
                $"The {field} must be a finite number between {-limit} and {limit}.",
                ErrorType.Validation));
        }
    }
}
