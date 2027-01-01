using EStore.Common.Security;

namespace EStore.ApiService.Presentation.Security;

internal sealed class CurrentUserContext(IHttpContextAccessor httpContextAccessor) :
    ICurrentUserContext
{
    public UserContext CurrentUser => field ??= ResolveCurrentUser();

    private UserContext ResolveCurrentUser()
    {
        var user = httpContextAccessor.HttpContext?.User;
        return user is null || !user.IsAuthenticatedUser()
            ? UserContext.AnonymousUser
            : new UserContext(
                IsAuthenticated: true,
                UserId: user.GetUserId(),
                UserName: user.GetUserName(),
                Email: user.GetEmail(),
                DisplayName: user.GetDisplayName(),
                ProfileImageUri: user.GetProfileImageUri()
            );
    }
}
