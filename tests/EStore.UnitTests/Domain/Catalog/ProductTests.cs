using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

using NodaTime;

namespace EStore.UnitTests.Domain.Catalog;

public sealed partial class ProductTests
{
    private static readonly Instant SamplePublishAt = Instant.FromUtc(2026, 1, 15, 12, 0);

    [Fact]
    public void Constructor_SetsPropertiesAndGeneratesId()
    {
        // Arrange
        var sku = new ProductSku("SKU-TEST-001");
        var pricing = new ProductPricing(Currency.USD, 25m, 20m);
        var visibility = new ProductVisibility(ProductVisibilityStatus.Published, null);
        var seo = SeoMetadataBuilder.Create().WithSlug("my-product").Build();

        // Act
        var product = ProductBuilder.Create()
            .WithName("  My Product  ")
            .WithDescription("  My description  ")
            .WithSku(sku)
            .WithStockQuantity(15)
            .WithPricing(pricing)
            .WithVisibility(visibility)
            .WithEnabled(true)
            .WithSeoMetadata(seo)
            .WithFeatured(true)
            .WithRelatedProductsEnabled(true)
            .Build();

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id.Value);
        Assert.Equal("My Product", product.Name);
        Assert.Equal("My description", product.Description);
        Assert.Null(product.FeaturedImageLocation);
        Assert.Equal(sku, product.Sku);
        Assert.Equal(15, product.StockQuantity);
        Assert.False(product.UnlimitedStock);
        Assert.Equal(pricing, product.Pricing);
        Assert.Equal(visibility, product.Visibility);
        Assert.True(product.Enabled);
        Assert.Equal(seo, product.SeoMetadata);
        Assert.True(product.Featured);
        Assert.True(product.RelatedProductsEnabled);
        Assert.Empty(product.Images);
        Assert.Empty(product.Categories);
        Assert.Empty(product.RelatedProducts);
    }

    [Fact]
    public void Constructor_SetsUnlimitedStockWhenStockQuantityIsNull()
    {
        // Act
        var product = ProductBuilder.Create().WithStockQuantity(null).Build();

        // Assert
        Assert.Null(product.StockQuantity);
        Assert.True(product.UnlimitedStock);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_ThrowsWhenNameIsBlank(string? name)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithName(name!).Build());

        Assert.Equal(ProductErrorCodes.InvalidName, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_AcceptsNameAtMaxLength()
    {
        // Arrange
        var name = new string('n', Product.NameMaxLength);

        // Act
        var product = ProductBuilder.Create().WithName(name).Build();

        // Assert
        Assert.Equal(name, product.Name);
    }

    [Fact]
    public void Constructor_ThrowsWhenNameExceedsMaxLength()
    {
        // Arrange
        var name = new string('n', Product.NameMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithName(name).Build());

        Assert.Equal(ProductErrorCodes.InvalidName, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_NormalizesBlankDescriptionToNull(string? description)
    {
        // Act
        var product = ProductBuilder.Create().WithDescription(description).Build();

        // Assert
        Assert.Null(product.Description);
    }

    [Fact]
    public void Constructor_ThrowsWhenDescriptionExceedsMaxLength()
    {
        // Arrange
        var description = new string('d', Product.DescriptionMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithDescription(description).Build());

        Assert.Equal(ProductErrorCodes.InvalidDescription, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_ThrowsWhenSkuIsNull()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithSku(null!).Build());

        Assert.Equal(ProductErrorCodes.InvalidSku, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_ThrowsWhenStockQuantityIsNegative()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithStockQuantity(-1).Build());

        Assert.Equal(ProductErrorCodes.InvalidStockQuantity, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_ThrowsWhenPricingIsNull()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithPricing(null!).Build());

        Assert.Equal(ProductErrorCodes.InvalidPricing, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_ThrowsWhenVisibilityIsNull()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create().WithVisibility(null!).Build());

        Assert.Equal(ProductErrorCodes.InvalidVisibility, exception.ErrorCode);
    }

    [Theory]
    [MemberData(nameof(NonHiddenVisibilities))]
    public void Constructor_ThrowsWhenDisabledAndVisibilityIsNotHidden(ProductVisibility visibility)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductBuilder.Create()
                .WithEnabled(false)
                .WithVisibility(visibility)
                .Build());

        Assert.Equal(ProductErrorCodes.InvalidVisibilityState, exception.ErrorCode);
    }

    [Fact]
    public void Rename_UpdatesAndTrimsName()
    {
        // Arrange
        var product = ProductBuilder.Create().WithName("Old Name").Build();

        // Act
        product.Rename("  New Name  ");

        // Assert
        Assert.Equal("New Name", product.Name);
    }

    [Fact]
    public void Rename_DoesNotChangeWhenOnlyCaseDiffers()
    {
        // Arrange
        var product = ProductBuilder.Create().WithName("Widget").Build();

        // Act
        product.Rename("WIDGET");

        // Assert
        Assert.Equal("Widget", product.Name);
    }

    [Fact]
    public void SetDescription_UpdatesTrimsAndNormalizesBlankToNull()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();

        // Act & Assert
        product.SetDescription("  Updated description  ");
        Assert.Equal("Updated description", product.Description);

        product.SetDescription("   ");
        Assert.Null(product.Description);
    }

    [Fact]
    public void SetSku_UpdatesValidSkuAndThrowsWhenNull()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var newSku = new ProductSku("SKU-NEW-0002");

        // Act
        product.SetSku(newSku);

        // Assert
        Assert.Equal(newSku, product.Sku);
        var exception = Assert.Throws<DomainException>(() => product.SetSku(null!));
        Assert.Equal(ProductErrorCodes.InvalidSku, exception.ErrorCode);
    }

    [Fact]
    public void SetStockQuantity_UpdatesValidValuesAndThrowsWhenNegative()
    {
        // Arrange
        var product = ProductBuilder.Create().WithStockQuantity(5).Build();

        // Act & Assert
        product.SetStockQuantity(0);
        Assert.Equal(0, product.StockQuantity);
        Assert.False(product.UnlimitedStock);

        product.SetStockQuantity(null);
        Assert.True(product.UnlimitedStock);

        var exception = Assert.Throws<DomainException>(() => product.SetStockQuantity(-5));
        Assert.Equal(ProductErrorCodes.InvalidStockQuantity, exception.ErrorCode);
    }

    [Fact]
    public void SetPricing_UpdatesValidPricingAndThrowsWhenNull()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var newPricing = new ProductPricing(Currency.EUR, 50m, 40m);

        // Act
        product.SetPricing(newPricing);

        // Assert
        Assert.Equal(newPricing, product.Pricing);
        var exception = Assert.Throws<DomainException>(() => product.SetPricing(null!));
        Assert.Equal(ProductErrorCodes.InvalidPricing, exception.ErrorCode);
    }

    [Fact]
    public void Publish_SetsPublishedVisibilityWhenEnabled()
    {
        // Arrange
        var product = ProductBuilder.Create()
            .WithEnabled(true)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Hidden, null))
            .Build();

        // Act
        product.Publish();

        // Assert
        Assert.Equal(ProductVisibilityStatus.Published, product.Visibility.Status);
        Assert.Null(product.Visibility.PublishAt);
    }

    [Fact]
    public void Publish_ThrowsWhenDisabled()
    {
        // Arrange
        var product = ProductBuilder.Create().WithEnabled(false).Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(product.Publish);
        Assert.Equal("Product.Disabled", exception.ErrorCode);
    }

    [Fact]
    public void SchedulePublish_SetsScheduledVisibilityWhenEnabled()
    {
        // Arrange
        var product = ProductBuilder.Create().WithEnabled(true).Build();

        // Act
        product.SchedulePublish(SamplePublishAt);

        // Assert
        Assert.Equal(ProductVisibilityStatus.Scheduled, product.Visibility.Status);
        Assert.Equal(SamplePublishAt, product.Visibility.PublishAt);
    }

    [Fact]
    public void SchedulePublish_ThrowsWhenDisabled()
    {
        // Arrange
        var product = ProductBuilder.Create().WithEnabled(false).Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.SchedulePublish(SamplePublishAt));

        Assert.Equal("Product.Disabled", exception.ErrorCode);
    }

    [Fact]
    public void Hide_SetsHiddenVisibilityAndClearsPublishAt()
    {
        // Arrange
        var product = ProductBuilder.Create()
            .WithEnabled(true)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Scheduled, SamplePublishAt))
            .Build();

        // Act
        product.Hide();

        // Assert
        Assert.Equal(ProductVisibilityStatus.Hidden, product.Visibility.Status);
        Assert.Null(product.Visibility.PublishAt);
    }

    [Fact]
    public void Disable_HidesProduct()
    {
        // Arrange
        var product = ProductBuilder.Create()
            .WithEnabled(true)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Published, null))
            .Build();

        // Act
        product.Disable();

        // Assert
        Assert.False(product.Enabled);
        Assert.Equal(ProductVisibilityStatus.Hidden, product.Visibility.Status);
        Assert.Null(product.Visibility.PublishAt);
    }

    [Fact]
    public void SetFeatured_UpdatesFlag()
    {
        // Arrange
        var product = ProductBuilder.Create().WithFeatured(false).Build();

        // Act & Assert
        product.SetFeatured(true);
        Assert.True(product.Featured);

        product.SetFeatured(false);
        Assert.False(product.Featured);
    }

    [Fact]
    public void SetRelatedProductsEnabled_UpdatesFlag()
    {
        // Arrange
        var product = ProductBuilder.Create().WithRelatedProductsEnabled(false).Build();

        // Act & Assert
        product.SetRelatedProductsEnabled(true);
        Assert.True(product.RelatedProductsEnabled);

        product.SetRelatedProductsEnabled(false);
        Assert.False(product.RelatedProductsEnabled);
    }

    public static TheoryData<ProductVisibility> NonHiddenVisibilities() =>
    [
        new ProductVisibility(ProductVisibilityStatus.Published, null),
        new ProductVisibility(ProductVisibilityStatus.Scheduled, SamplePublishAt)
    ];
}
