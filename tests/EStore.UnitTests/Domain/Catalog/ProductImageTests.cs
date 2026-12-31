using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class ProductImageTests
{
    [Fact]
    public void Constructor_SetsAndTrimsAllProperties()
    {
        // Act
        var image = new ProductImage(
            location: "  /images/product.png  ",
            altText: "  Product image  "
        );

        // Assert
        Assert.Equal("/images/product.png", image.Location);
        Assert.Equal("Product image", image.AltText);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_ThrowsWhenLocationIsBlank(string? location)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductImageBuilder.Create().WithLocation(location!).Build()
        );

        Assert.Equal(ProductErrorCodes.InvalidImageLocation, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_AcceptsLocationAtMaxLength()
    {
        // Arrange
        var location = new string('l', ProductImage.LocationMaxLength);

        // Act
        var image = ProductImageBuilder.Create().WithLocation(location).Build();

        // Assert
        Assert.Equal(location, image.Location);
    }

    [Fact]
    public void Constructor_ThrowsWhenLocationExceedsMaxLength()
    {
        // Arrange
        var location = new string('l', ProductImage.LocationMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductImageBuilder.Create().WithLocation(location).Build()
        );

        Assert.Equal(ProductErrorCodes.InvalidImageLocation, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_NormalizesBlankAltTextToNull(string? altText)
    {
        // Act
        var image = ProductImageBuilder.Create().WithAltText(altText).Build();

        // Assert
        Assert.Null(image.AltText);
    }

    [Fact]
    public void Constructor_AcceptsAltTextAtMaxLength()
    {
        // Arrange
        var altText = new string('a', ProductImage.AltTextMaxLength);

        // Act
        var image = ProductImageBuilder.Create().WithAltText(altText).Build();

        // Assert
        Assert.Equal(altText, image.AltText);
    }

    [Fact]
    public void Constructor_ThrowsWhenAltTextExceedsMaxLength()
    {
        // Arrange
        var altText = new string('a', ProductImage.AltTextMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            ProductImageBuilder.Create().WithAltText(altText).Build()
        );

        Assert.Equal(ProductErrorCodes.InvalidImageAltText, exception.ErrorCode);
    }

    [Fact]
    public void Equality_ComparesByValue()
    {
        // Arrange
        var first = new ProductImage("/images/product.png", "Alt text");
        var second = new ProductImage("  /images/product.png  ", "  Alt text  ");
        var different = new ProductImage("/images/other.png", "Alt text");

        // Act & Assert
        Assert.Equal(first, second);
        Assert.NotEqual(first, different);
    }
}
