using EStore.ApiService.Domain.Shared.ValueObjects;
using EStore.ApiService.Persistence.Extensions;

using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EStore.ApiService.Persistence.Conventions;

/// <summary>
/// Adds a convention for mapping <see cref="MonetaryAmount"/> properties.
/// </summary>
internal sealed class MonetaryAmountPropertyConvention : IModelFinalizingConvention
{
    private static readonly Type MonetaryAmountType = typeof(MonetaryAmount);

    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            foreach (var monetaryAmountProperty in entityType.GetComplexPropertiesRecursively(MonetaryAmountType))
            {
                ConfigureProperties(monetaryAmountProperty.ComplexType);
            }
        }
    }

    private static void ConfigureProperties(IConventionComplexType complexType)
    {
        complexType.GetProperty(nameof(MonetaryAmount.Amount))
            .Builder
            .HasPrecision(MonetaryAmount.Precision)
            ?.HasScale(MonetaryAmount.Scale);
    }
}
