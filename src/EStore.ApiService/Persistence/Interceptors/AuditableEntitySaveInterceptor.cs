using EStore.ApiService.Domain.Shared;
using EStore.Common.Security;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

using NodaTime;
using NodaTime.Extensions;

namespace EStore.ApiService.Persistence.Interceptors;

/// <summary>
/// An interceptor that automatically updates the audit fields of entities 
/// implementing <see cref="IAuditableEntity"/> during SaveChanges operations.
/// </summary>
/// <param name="userContext"></param>
/// <param name="timeProvider"></param>
public sealed class AuditableEntitySaveInterceptor(
    ICurrentUserContext userContext,
    TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } dbContext)
            UpdateAuditableEntities(dbContext);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateAuditableEntities(DbContext dbContext)
    {
        var now = timeProvider.GetCurrentInstant();
        var currentUserId = userContext.CurrentUser.UserId ?? "system";

        foreach (var entry in dbContext.ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(e => e.CreatedAt).CurrentValue = now;
                    entry.Property(e => e.CreatedBy).CurrentValue = currentUserId;
                    SetModifiedProperties(entry, now, currentUserId);
                    break;

                case EntityState.Modified:
                    SetModifiedProperties(entry, now, currentUserId);
                    break;

                case EntityState.Unchanged when HasChangedOwnedEntities(entry):
                    SetModifiedProperties(entry, now, currentUserId);
                    break;
            }
        }
    }

    private static void SetModifiedProperties(
        EntityEntry<IAuditableEntity> entry,
        Instant now,
        string currentUserId)
    {
        entry.Property(e => e.LastModifiedAt).CurrentValue = now;
        entry.Property(e => e.LastModifiedBy).CurrentValue = currentUserId;
    }

    private static bool HasChangedOwnedEntities(EntityEntry entry) =>
        entry.References.Any(r =>
            r.TargetEntry is not null &&
            r.TargetEntry.Metadata.IsOwned() &&
            r.TargetEntry.State is EntityState.Added or EntityState.Modified
        );
}
