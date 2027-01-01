using EStore.Common.Security;

namespace EStore.MigrationService;

internal sealed class MigrationUserContext : ICurrentUserContext
{
    public UserContext CurrentUser =>
        new(
            IsAuthenticated: false,
            UserId: "migrator",
            UserName: "migrator",
            DisplayName: "Migration Service"
        );
}
