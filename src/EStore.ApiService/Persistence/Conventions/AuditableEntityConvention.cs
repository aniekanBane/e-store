using EStore.ApiService.Domain.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EStore.ApiService.Persistence.Conventions;

/// <summary>
/// Adds a convention for mapping entities implementing <see cref="IAuditableEntity"/>.
/// </summary>
internal sealed class AuditableEntityConvention : IModelFinalizingConvention
{
    private const int UserIdMaxLength = 256;
    private static readonly Type AuditableEntityType = typeof(IAuditableEntity);

    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        var entityTypes = modelBuilder.Metadata
            .GetEntityTypes()
            .Where(t => AuditableEntityType.IsAssignableFrom(t.ClrType));

        foreach (var entityType in entityTypes)
            ConfigureAuditableEntityProperties(entityType);
    }

    private static void ConfigureAuditableEntityProperties(IConventionEntityType entityType)
    {
        var lastModifiedAtProp = entityType.GetProperty(nameof(IAuditableEntity.LastModifiedAt));
        lastModifiedAtProp.Builder.IsRequired(true);
        lastModifiedAtProp.Builder
            .HasComment("The timestamp (UTC) when the entry was last modified.");

        var lastModifiedByProp = entityType.GetProperty(nameof(IAuditableEntity.LastModifiedBy));
        lastModifiedByProp.Builder.IsRequired(true);
        lastModifiedByProp.Builder.HasMaxLength(UserIdMaxLength);
        lastModifiedByProp.Builder
            .HasComment("The identifier of the user who last modified the entry.");

        var createdAtProp = entityType.GetProperty(nameof(IAuditableEntity.CreatedAt));
        createdAtProp.Builder.IsRequired(true);
        createdAtProp.Builder.HasComment("The timestamp (UTC) when the entry was created.");

        var createdByProp = entityType.GetProperty(nameof(IAuditableEntity.CreatedBy));
        createdByProp.Builder.IsRequired(true);
        createdByProp.Builder.HasMaxLength(UserIdMaxLength);
        createdByProp.Builder.HasComment("The identifier of the user who created the entry.");

        entityType.Builder.HasIndex([createdAtProp]);

        var tableId = StoreObjectIdentifier.Create(entityType, StoreObjectType.Table);
        if (!tableId.HasValue) return;

        var tableName = tableId.Value.Name;
        var createdAtColumnName = createdAtProp.GetColumnName(tableId.Value);
        var lastModifiedAtColumnName = lastModifiedAtProp.GetColumnName(tableId.Value);

        if (string.IsNullOrEmpty(createdAtColumnName) ||
            string.IsNullOrEmpty(lastModifiedAtColumnName))
        {
            return;
        }

        entityType.Builder.HasCheckConstraint(
            $"ck_{tableName}_audit_order",
            $"{lastModifiedAtColumnName} >= {createdAtColumnName}"
        );
    }
}
