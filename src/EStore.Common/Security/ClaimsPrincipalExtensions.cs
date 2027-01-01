using System.Security.Claims;

namespace EStore.Common.Security;

public static class ClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal principal)
    {
        public bool IsAuthenticatedUser() => principal.Identity?.IsAuthenticated ?? false;

        public string? GetUserId() =>
            principal.FindFirstValue("sub") ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? GetUserName() => principal.FindFirstValue(ClaimTypes.Name);

        public string? GetEmail() => principal.FindFirstValue(ClaimTypes.Email);

        public string? GetDisplayName() =>
            principal.FindFirstValue(ApplicationClaimTypes.DisplayName);

        public string? GetProfileImageUri() =>
            principal.FindFirstValue(ApplicationClaimTypes.ProfileImageUri);

        public IEnumerable<string> GetRoles() =>
            principal.FindAll(ClaimTypes.Role).Select(c => c.Value);

        private string? FindFirstValue(string claimType)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(claimType);
            return principal.FindFirst(claimType)?.Value;
        }
    }
}
