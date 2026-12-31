using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Persistence.Extensions;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EStore.ApiService.Persistence.Conventions;

/// <summary>
/// Adds a convention for mapping <see cref="SeoMetadata"/> properties.
/// </summary>
internal sealed class SeoMetadataPropertyConvention : IModelFinalizingConvention
{
    private static readonly Type SeoMetadataType = typeof(SeoMetadata);

    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            foreach (var seoMetadataProperty in entityType
                .GetComplexPropertiesRecursively(SeoMetadataType))
            {
                ConfigureProperties(entityType, seoMetadataProperty.ComplexType);
            }
        }
    }

    private static void ConfigureProperties(
        IConventionEntityType entityType,
        IConventionComplexType complexType)
    {
        var slugProp = complexType.GetProperty(nameof(SeoMetadata.Slug));
        slugProp.Builder.IsRequired(true);
        slugProp.Builder.HasMaxLength(SeoMetadata.SlugMaxLength);

        complexType.GetProperty(nameof(SeoMetadata.Title))
            .Builder
            .HasMaxLength(SeoMetadata.TitleMaxLength);

        complexType.GetProperty(nameof(SeoMetadata.Description))
            .Builder
            .HasMaxLength(SeoMetadata.DescriptionMaxLength);

        complexType.GetProperty(nameof(SeoMetadata.SocialImageLocation))
            .Builder
            .HasMaxLength(SeoMetadata.SocialImageLocationMaxLength);

        var tableId = StoreObjectIdentifier.Create(entityType, StoreObjectType.Table);
        if (!tableId.HasValue) return;

        var tableName = tableId.Value.Name;
        var slugColumnName = slugProp.GetColumnName(tableId.Value);
        if (string.IsNullOrEmpty(slugColumnName)) return;

        var slugConstraintName = $"ck_{tableName}_{slugColumnName}_pattern";
        var slugConstraintSql = $"{slugColumnName} ~ '{SeoMetadata.SlugRegexPattern}'";

        entityType.Builder.HasCheckConstraint(slugConstraintName, slugConstraintSql);
    }
}
