namespace TouristItineraries.Application.Common;

public interface ICurrentUser
{
    string? EditorId { get; }
    string? Role { get; }
    bool IsAuthenticatedEditor { get; }
}
