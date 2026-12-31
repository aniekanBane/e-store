using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed partial class ProductTests
{
    [Fact]
    public void AddImage_AddsImageAndSetsFirstAsFeatured()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();

        // Act
        product.AddImage(first);
        product.AddImage(second);

        // Assert
        Assert.Equal([first, second], product.Images);
        Assert.Equal(first.Location, product.FeaturedImageLocation);
    }

    [Fact]
    public void AddImage_IgnoresDuplicateLocation()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var image = ProductImageBuilder.Create().UseSeed(1).Build();
        var duplicate = ProductImageBuilder.Create()
            .WithLocation(image.Location)
            .WithAltText("Different alt text")
            .Build();

        // Act
        product.AddImage(image);
        product.AddImage(duplicate);

        // Assert
        Assert.Single(product.Images);
        Assert.Equal(image.AltText, product.Images.Single().AltText);
    }

    [Fact]
    public void AddImage_ThrowsWhenImageIsNull()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => product.AddImage(null!));
        Assert.Equal(ProductErrorCodes.InvalidImage, exception.ErrorCode);
    }

    [Fact]
    public void AddImage_ThrowsWhenExceedingMaxCount()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        for (var i = 0; i < Product.ImagesMaxCount; i++)
            product.AddImage(ProductImageBuilder.Create().UseSeed(i).Build());

        var extra = ProductImageBuilder.Create().UseSeed(Product.ImagesMaxCount + 1).Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => product.AddImage(extra));
        Assert.Equal(ProductErrorCodes.TooManyImages, exception.ErrorCode);
    }

    [Fact]
    public void SetFeaturedImageLocation_UpdatesWhenImageExists()
    {
        // Arrange
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();
        var product = ProductBuilder.Create().WithImages(first, second).Build();

        // Act
        product.SetFeaturedImageLocation(second.Location);

        // Assert
        Assert.Equal(second.Location, product.FeaturedImageLocation);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void SetFeaturedImageLocation_ThrowsWhenBlank(string? location)
    {
        // Arrange
        var product = ProductBuilder.Create().Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.SetFeaturedImageLocation(location!));

        Assert.Equal(ProductErrorCodes.InvalidImageLocation, exception.ErrorCode);
    }

    [Fact]
    public void SetFeaturedImageLocation_ThrowsWhenExceedingMaxLength()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var location = new string('l', Product.FeaturedImageLocationMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.SetFeaturedImageLocation(location));

        Assert.Equal(ProductErrorCodes.InvalidImageLocation, exception.ErrorCode);
    }

    [Fact]
    public void SetFeaturedImageLocation_ThrowsWhenImageDoesNotExist()
    {
        // Arrange
        var product = ProductBuilder.Create()
            .WithImage(ProductImageBuilder.Create().UseSeed(1).Build())
            .Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.SetFeaturedImageLocation("images/missing.jpg"));

        Assert.Equal(ProductErrorCodes.ImageNotFound, exception.ErrorCode);
    }

    [Fact]
    public void ReorderImages_ReordersMatchingLocations()
    {
        // Arrange
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();
        var third = ProductImageBuilder.Create().UseSeed(3).Build();
        var product = ProductBuilder.Create().WithImages(first, second, third).Build();

        // Act
        product.ReorderImages([third.Location, first.Location, second.Location]);

        // Assert
        Assert.Equal([third, first, second], product.Images);
    }

    [Fact]
    public void ReorderImages_ThrowsWhenInputIsNullOrCountDiffers()
    {
        // Arrange
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();
        var product = ProductBuilder.Create().WithImages(first, second).Build();

        // Act & Assert
        var nullEx = Assert.Throws<DomainException>(() => product.ReorderImages(null!));
        Assert.Equal(ProductErrorCodes.ImagesConflict, nullEx.ErrorCode);

        var countEx = Assert.Throws<DomainException>(() => product.ReorderImages([first.Location]));
        Assert.Equal(ProductErrorCodes.ImagesConflict, countEx.ErrorCode);
    }

    [Fact]
    public void ReorderImages_ThrowsWhenDuplicateLocationProvided()
    {
        // Arrange
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();
        var product = ProductBuilder.Create().WithImages(first, second).Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.ReorderImages([first.Location, first.Location]));

        Assert.Equal(ProductErrorCodes.ImagesConflict, exception.ErrorCode);
    }

    [Fact]
    public void ReorderImages_ThrowsWhenUnknownLocationProvided()
    {
        // Arrange
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();
        var product = ProductBuilder.Create().WithImages(first, second).Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.ReorderImages([first.Location, "images/missing.jpg"]));

        Assert.Equal(ProductErrorCodes.ImagesConflict, exception.ErrorCode);
    }

    [Fact]
    public void RemoveImage_RemovesImageAndUpdatesFeaturedToNext()
    {
        // Arrange
        var first = ProductImageBuilder.Create().UseSeed(1).Build();
        var second = ProductImageBuilder.Create().UseSeed(2).Build();
        var product = ProductBuilder.Create().WithImages(first, second).Build();

        // Act
        product.RemoveImage(first.Location);

        // Assert
        Assert.Equal([second], product.Images);
        Assert.Equal(second.Location, product.FeaturedImageLocation);
    }

    [Fact]
    public void RemoveImage_ClearsFeaturedWhenLastImageRemoved()
    {
        // Arrange
        var image = ProductImageBuilder.Create().UseSeed(1).Build();
        var product = ProductBuilder.Create().WithImage(image).Build();

        // Act
        product.RemoveImage(image.Location);

        // Assert
        Assert.Empty(product.Images);
        Assert.Null(product.FeaturedImageLocation);
    }

    [Fact]
    public void RemoveImage_DoesNothingWhenImageNotFound()
    {
        // Arrange
        var image = ProductImageBuilder.Create().UseSeed(1).Build();
        var product = ProductBuilder.Create().WithImage(image).Build();

        // Act
        product.RemoveImage("images/missing.jpg");

        // Assert
        Assert.Equal([image], product.Images);
        Assert.Equal(image.Location, product.FeaturedImageLocation);
    }
}
