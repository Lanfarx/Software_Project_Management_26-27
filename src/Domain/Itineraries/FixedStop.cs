using TouristItineraries.Domain.Common;

namespace TouristItineraries.Domain.Itineraries;

public sealed class FixedStop
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    private FixedStop() { }

    public Guid Id { get; private init; }
    public Guid ItineraryId { get; private init; }
    public int Position { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public Coordinates Coordinates { get; private set; } = null!;

    internal static Result<FixedStop> Create(
        Guid itineraryId, int position, string? name, string? description, double? latitude, double? longitude)
    {
        var stop = new FixedStop { Id = Guid.NewGuid(), ItineraryId = itineraryId, Position = position };
        return stop.Edit(name, description, latitude, longitude);
    }

    internal void UpdatePosition(int position)
    {
        if (position <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(position), "Stop position must be positive.");
        }

        Position = position;
    }

    internal Result<FixedStop> Edit(string? name, string? description, double? latitude, double? longitude)
    {
        var errors = new List<DomainError>();
        var validName = Itinerary.ValidateRequired(name, "name", "Name", NameMaxLength, errors, "stop");
        var validDescription = Itinerary.ValidateRequired(
            description, "description", "Description", DescriptionMaxLength, errors, "stop");
        var coordinates = Coordinates.Create(latitude, longitude);
        errors.AddRange(coordinates.Errors);

        if (errors.Count > 0)
        {
            return Result.Failure<FixedStop>(errors);
        }

        Name = validName;
        Description = validDescription;
        Coordinates = coordinates.Value;
        return Result.Success(this);
    }
}
