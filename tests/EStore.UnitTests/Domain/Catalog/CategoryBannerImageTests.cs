using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class CategoryBannerImageTests
{
    [Fact]
    public void Constructor_SetsAndTrimsAllProperties()
    {
        // Act
        var image = new CategoryBannerImage(
            location: "  /images/banner.png  ",
            mobileLocation: "  /images/banner-mobile.png  ",
            altText: "  Category banner  "
        );

        // Assert
        Assert.Equal("/images/banner.png", image.Location);
        Assert.Equal("/images/banner-mobile.png", image.MobileLocation);
        Assert.Equal("Category banner", image.AltText);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_ThrowsWhenLocationIsBlank(string? location)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBannerImageBuilder.Create().WithLocation(location!).Build()
        );

        Assert.Equal(CategoryErrorCodes.InvalidBannerImageLocation, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_AcceptsLocationAtMaxLength()
    {
        // Arrange
        var location = new string('l', CategoryBannerImage.LocationMaxLength);

        // Act
        var image = CategoryBannerImageBuilder.Create().WithLocation(location).Build();

        // Assert
        Assert.Equal(location, image.Location);
    }

    [Fact]
    public void Constructor_ThrowsWhenLocationExceedsMaxLength()
    {
        // Arrange
        var location = new string('l', CategoryBannerImage.LocationMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBannerImageBuilder.Create().WithLocation(location).Build());

        Assert.Equal(CategoryErrorCodes.InvalidBannerImageLocation, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_NormalizesBlankMobileLocationToNull(string? mobileLocation)
    {
        // Act
        var image = CategoryBannerImageBuilder.Create()
            .WithMobileLocation(mobileLocation)
            .Build();

        // Assert
        Assert.Null(image.MobileLocation);
    }

    [Fact]
    public void Constructor_AcceptsMobileLocationAtMaxLength()
    {
        // Arrange
        var mobileLocation = new string('m', CategoryBannerImage.LocationMaxLength);

        // Act
        var image = CategoryBannerImageBuilder.Create()
            .WithMobileLocation(mobileLocation)
            .Build();

        // Assert
        Assert.Equal(mobileLocation, image.MobileLocation);
    }

    [Fact]
    public void Constructor_ThrowsWhenMobileLocationExceedsMaxLength()
    {
        // Arrange
        var mobileLocation = new string('m', CategoryBannerImage.LocationMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBannerImageBuilder.Create().WithMobileLocation(mobileLocation).Build());

        Assert.Equal(CategoryErrorCodes.InvalidBannerImageLocation, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_NormalizesBlankAltTextToNull(string? altText)
    {
        // Act
        var image = CategoryBannerImageBuilder.Create()
            .WithAltText(altText)
            .Build();

        // Assert
        Assert.Null(image.AltText);
    }

    [Fact]
    public void Constructor_AcceptsAltTextAtMaxLength()
    {
        // Arrange
        var altText = new string('a', CategoryBannerImage.AltTextMaxLength);

        // Act
        var image = CategoryBannerImageBuilder.Create()
            .WithAltText(altText)
            .Build();

        // Assert
        Assert.Equal(altText, image.AltText);
    }

    [Fact]
    public void Constructor_ThrowsWhenAltTextExceedsMaxLength()
    {
        // Arrange
        var altText = new string('a', CategoryBannerImage.AltTextMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBannerImageBuilder.Create().WithAltText(altText).Build());

        Assert.Equal(CategoryErrorCodes.InvalidBannerImageAltText, exception.ErrorCode);
    }

    [Fact]
    public void Equality_TreatsNormalizedValuesAsEqual()
    {
        // Arrange
        var left = new CategoryBannerImage("  /a.png  ", "  /b.png  ", "  Alt  ");
        var right = new CategoryBannerImage("/a.png", "/b.png", "Alt");

        // Assert
        Assert.Equal(left, right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }
}
