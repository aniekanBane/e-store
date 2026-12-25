using EStore.ApiService.Domain.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EStore.ApiService.Persistence.Conventions;

/// <summary>
/// Add a conventions for mapping entities implementing <see cref="IAuditableEntity"/>.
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
        lastModifiedAtProp.Builder
            .IsRequired(true)
            ?.HasComment("The timestamp (UTC) when the entry was last modified.");

        entityType.GetProperty(nameof(IAuditableEntity.LastModifiedBy))
            .Builder
            .IsRequired(true)
            ?.HasMaxLength(UserIdMaxLength)
            ?.HasComment("The identifier of the user who last modified the entry.");

        var createdAtProp = entityType.GetProperty(nameof(IAuditableEntity.CreatedAt));
        createdAtProp.Builder
            .IsRequired(true)
            ?.HasComment("The timestamp (UTC) when the entry was created.");

        entityType.GetProperty(nameof(IAuditableEntity.CreatedBy))
            .Builder
            .IsRequired(true)
            ?.HasMaxLength(UserIdMaxLength)
            ?.HasComment("The identifier of the user who created the entry.");

        entityType.Builder.HasIndex([createdAtProp]);

        var tableId = StoreObjectIdentifier.Create(entityType, StoreObjectType.Table);
        if (!tableId.HasValue) return;

        var tableName = tableId.Value.Name;
        var createdAtColumnName = createdAtProp.GetColumnName(tableId.Value);
        var lastModifiedAtColumnName = lastModifiedAtProp.GetColumnName(tableId.Value);

        string lastModifiedAtCheckConstraintName =
            $"ck_{tableName}_{lastModifiedAtColumnName}_{createdAtColumnName}";
        string lastModifiedAtCheckConstraintSql =
            $"{lastModifiedAtColumnName} >= {createdAtColumnName}";

        entityType.Builder.HasCheckConstraint(
            lastModifiedAtCheckConstraintName,
            lastModifiedAtCheckConstraintSql
        );
    }
}
