namespace EStore.Common.Security;

public interface ICurrentUserContext
{
    UserContext CurrentUser { get; }
}

public sealed record UserContext(
    bool IsAuthenticated,
    string? UserId = null,
    string? UserName = null,
    string? Email = null,
    string? DisplayName = null,
    string? ProfileImageUri = null)
{
    public static UserContext AnonymousUser { get; } = new(IsAuthenticated: false);
}
