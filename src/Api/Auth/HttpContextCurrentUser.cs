using TouristItineraries.Application.Common;

namespace TouristItineraries.Api.Auth;

public sealed class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public const string EditorIdHeader = "X-Editor-Id";
    public const string OperatorIdHeader = "X-Operator-Id";
    public const string UserRoleHeader = "X-User-Role";

    public string? EditorId => ReadHeader(EditorIdHeader);
    public string? OperatorId => ReadHeader(OperatorIdHeader);
    public string? Role => ReadHeader(UserRoleHeader);

    public bool IsAuthenticatedEditor =>
        !string.IsNullOrWhiteSpace(EditorId) &&
        string.Equals(Role, "Editor", StringComparison.OrdinalIgnoreCase);

    private string? ReadHeader(string headerName)
    {
        var raw = httpContextAccessor.HttpContext?.Request.Headers[headerName].FirstOrDefault();
        return string.IsNullOrWhiteSpace(raw) ? null : raw.Trim();
    }
}
