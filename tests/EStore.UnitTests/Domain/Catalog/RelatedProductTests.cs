using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Exceptions;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class RelatedProductTests
{
    [Theory]
    [InlineData(ProductRelationshipType.Similar)]
    [InlineData(ProductRelationshipType.Bundle)]
    [InlineData(ProductRelationshipType.Accessory)]
    [InlineData(ProductRelationshipType.Replacement)]
    public void Constructor_SetsProperties(ProductRelationshipType relationshipType)
    {
        // Arrange
        var sourceProductId = ProductId.New();
        var targetProductId = ProductId.New();

        // Act
        var relatedProduct = new RelatedProduct(sourceProductId, targetProductId, relationshipType);

        // Assert
        Assert.Equal(sourceProductId, relatedProduct.SourceProductId);
        Assert.Equal(targetProductId, relatedProduct.TargetProductId);
        Assert.Equal(relationshipType, relatedProduct.RelationshipType);
    }

    [Fact]
    public void Constructor_ThrowsWhenSourceAndTargetAreSameProduct()
    {
        // Arrange
        var productId = ProductId.New();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new RelatedProduct(productId, productId, ProductRelationshipType.Similar));

        Assert.Equal(ProductErrorCodes.RelatedProductSelfReference, exception.ErrorCode);
    }

    [Theory]
    [InlineData((ProductRelationshipType)0, Label = "Below minimum enum value")]
    [InlineData((ProductRelationshipType)999, Label = "Above maximum enum value")]
    public void Constructor_ThrowsWhenRelationshipTypeIsOutOfRange(
        ProductRelationshipType relationshipType)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new RelatedProduct(ProductId.New(), ProductId.New(), relationshipType));

        Assert.Equal(
            ProductErrorCodes.InvalidRelatedProductRelationshipType,
            exception.ErrorCode);
    }

    [Fact]
    public void Equals_ReturnsTrueForSameInstance()
    {
        // Arrange
        var relatedProduct = new RelatedProduct(
            ProductId.New(),
            ProductId.New(),
            ProductRelationshipType.Similar);

        // Act & Assert
        Assert.True(relatedProduct.Equals(relatedProduct));
        Assert.True(relatedProduct.Equals((object)relatedProduct));
    }

    [Fact]
    public void Equals_ReturnsTrueAndMatchingHashCodeWhenIdsMatchEvenIfRelationshipTypeDiffers()
    {
        // Arrange
        var sourceProductId = ProductId.New();
        var targetProductId = ProductId.New();
        var first = new RelatedProduct(
            sourceProductId,
            targetProductId,
            ProductRelationshipType.Similar);
        var second = new RelatedProduct(
            sourceProductId,
            targetProductId,
            ProductRelationshipType.Accessory);

        // Act & Assert
        Assert.True(first.Equals(second));
        Assert.True(first.Equals((object)second));
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_ReturnsFalseWhenSourceProductIdDiffers()
    {
        // Arrange
        var targetProductId = ProductId.New();
        var first = new RelatedProduct(
            ProductId.New(),
            targetProductId,
            ProductRelationshipType.Similar);
        var second = new RelatedProduct(
            ProductId.New(),
            targetProductId,
            ProductRelationshipType.Similar);

        // Act & Assert
        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseWhenTargetProductIdDiffers()
    {
        // Arrange
        var sourceProductId = ProductId.New();
        var first = new RelatedProduct(
            sourceProductId,
            ProductId.New(),
            ProductRelationshipType.Similar);
        var second = new RelatedProduct(
            sourceProductId,
            ProductId.New(),
            ProductRelationshipType.Similar);

        // Act & Assert
        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseForNullOrDifferentType()
    {
        // Arrange
        var relatedProduct = new RelatedProduct(
            ProductId.New(),
            ProductId.New(),
            ProductRelationshipType.Bundle);

        // Act & Assert
        Assert.False(relatedProduct.Equals(null));
        Assert.False(relatedProduct.Equals((object?)null));
        Assert.False(relatedProduct.Equals("not a related product"));
    }
}
