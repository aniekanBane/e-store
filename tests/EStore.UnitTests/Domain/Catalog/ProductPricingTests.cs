using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.ApiService.Domain.Shared.ValueObjects;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class ProductPricingTests
{
    [Fact]
    public void Constructor_SetsUnitPriceAndSalePrice()
    {
        // Act
        var pricing = new ProductPricing(
            new MonetaryAmount(10m, Currency.USD),
            new MonetaryAmount(8m, Currency.USD));

        // Assert
        Assert.Equal(10m, pricing.UnitPrice.Amount);
        Assert.Equal(8m, pricing.SalePrice!.Amount);
        Assert.True(pricing.OnSale);
    }

    [Fact]
    public void Constructor_AllowsMissingSalePrice()
    {
        // Act
        var pricing = new ProductPricing(new MonetaryAmount(10m, Currency.USD), null);

        // Assert
        Assert.Null(pricing.SalePrice);
        Assert.False(pricing.OnSale);
    }

    [Fact]
    public void Constructor_ThrowsWhenUnitPriceIsNull()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new ProductPricing(null!, null));

        Assert.Equal(ProductErrorCodes.InvalidUnitPrice, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_ThrowsWhenPricesUseDifferentCurrencies()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new ProductPricing(
                new MonetaryAmount(10m, Currency.USD),
                new MonetaryAmount(8m, Currency.EUR)));

        Assert.Equal(ProductErrorCodes.PricingCurrencyConflict, exception.ErrorCode);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(12)]
    public void Constructor_ThrowsWhenSalePriceIsNotLower(decimal salePrice)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new ProductPricing(
                new MonetaryAmount(10m, Currency.USD),
                new MonetaryAmount(salePrice, Currency.USD)));

        Assert.Equal(ProductErrorCodes.InvalidSalePrice, exception.ErrorCode);
    }
}
