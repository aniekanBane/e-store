using EStore.ApiService.Domain.Shared.Enums;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EStore.ApiService.Persistence.Conventions;

/// <summary>
/// Adds a convention for mapping <see cref="Currency"/> properties.
/// </summary>
internal sealed class CurrencyPropertyConvention : IModelFinalizingConvention
{
    private const int CurrencyCodeMaxLength = 3;

    private static readonly Type CurrencyType = typeof(Currency);

    private static readonly string ValidCurrencyValuesSql =
        string.Join(", ", Enum.GetNames<Currency>().Select(name => $"'{name}'"));

    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            var tableId = StoreObjectIdentifier.Create(entityType, StoreObjectType.Table);
            if (!tableId.HasValue) continue;

            foreach (var property in GetCurrencyPropertiesRecursively(entityType))
            {
                property.Builder.HasMaxLength(CurrencyCodeMaxLength);
                property.Builder.IsFixedLength(true);

                var columnName = property.GetColumnName(tableId.Value);
                if (string.IsNullOrEmpty(columnName)) continue;

                entityType.Builder.HasCheckConstraint(
                    $"ck_{tableId.Value.Name}_{columnName}",
                    $"{columnName} IN ({ValidCurrencyValuesSql})");
            }
        }
    }

    private static IEnumerable<IConventionProperty> GetCurrencyPropertiesRecursively(
        IConventionTypeBase typeBase)
    {
        foreach (var property in typeBase.GetProperties())
        {
            var clrType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
            if (clrType == CurrencyType)
                yield return property;
        }

        foreach (var complexProperty in typeBase.GetComplexProperties())
        {
            foreach (var nested in GetCurrencyPropertiesRecursively(complexProperty.ComplexType))
                yield return nested;
        }
    }
}
