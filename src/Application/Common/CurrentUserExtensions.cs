using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Application.Common;

public static class CurrentUserExtensions
{
    public static Result<string> RequireEditor(this ICurrentUser currentUser)
    {
        var editorId = currentUser.EditorId?.Trim();
        var role = currentUser.Role?.Trim();

        if (string.IsNullOrWhiteSpace(editorId) ||
            string.IsNullOrWhiteSpace(role) ||
            editorId.Length > Itinerary.EditorIdMaxLength ||
            editorId.Any(char.IsControl))
        {
            return Result.Failure<string>(new DomainError(
                "auth.unauthorized",
                "Valid X-Editor-Id and X-User-Role headers are required.",
                ErrorType.Unauthorized));
        }

        if (!string.Equals(role, "Editor", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<string>(new DomainError(
                "auth.forbidden",
                "Only users with the Editor role can perform this action.",
                ErrorType.Forbidden));
        }

        return Result.Success(editorId);
    }
}
