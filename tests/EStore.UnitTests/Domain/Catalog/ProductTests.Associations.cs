using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed partial class ProductTests
{
    [Fact]
    public void AddToCategory_AddsAssociation()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var categoryId = CategoryId.New();

        // Act
        product.AddToCategory(categoryId);

        // Assert
        var association = Assert.Single(product.Categories);
        Assert.Equal(product.Id, association.ProductId);
        Assert.Equal(categoryId, association.CategoryId);
    }

    [Fact]
    public void AddToCategory_IgnoresDuplicateCategory()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var categoryId = CategoryId.New();

        // Act
        product.AddToCategory(categoryId);
        product.AddToCategory(categoryId);

        // Assert
        Assert.Single(product.Categories);
    }

    [Fact]
    public void AddToCategory_ThrowsWhenExceedingMaxCount()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        for (var i = 0; i < Product.CategoriesMaxCount; i++)
            product.AddToCategory(CategoryId.New());

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.AddToCategory(CategoryId.New()));

        Assert.Equal(ProductErrorCodes.TooManyCategories, exception.ErrorCode);
    }

    [Fact]
    public void RemoveFromCategory_RemovesExistingAndIgnoresMissing()
    {
        // Arrange
        var first = CategoryId.New();
        var second = CategoryId.New();
        var product = ProductBuilder.Create().WithCategoryIds(first, second).Build();

        // Act
        product.RemoveFromCategory(first);
        product.RemoveFromCategory(CategoryId.New());

        // Assert
        var remaining = Assert.Single(product.Categories);
        Assert.Equal(second, remaining.CategoryId);
    }

    [Fact]
    public void AddRelatedProduct_AddsRelationship()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var relatedId = ProductId.New();

        // Act
        product.AddRelatedProduct(relatedId, ProductRelationshipType.Bundle);

        // Assert
        var related = Assert.Single(product.RelatedProducts);
        Assert.Equal(product.Id, related.SourceProductId);
        Assert.Equal(relatedId, related.TargetProductId);
        Assert.Equal(ProductRelationshipType.Bundle, related.RelationshipType);
    }

    [Fact]
    public void AddRelatedProduct_IgnoresDuplicateTargetProduct()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();
        var relatedId = ProductId.New();

        // Act
        product.AddRelatedProduct(relatedId, ProductRelationshipType.Similar);
        product.AddRelatedProduct(relatedId, ProductRelationshipType.Accessory);

        // Assert
        var related = Assert.Single(product.RelatedProducts);
        Assert.Equal(ProductRelationshipType.Similar, related.RelationshipType);
    }

    [Fact]
    public void AddRelatedProduct_ThrowsWhenAddingSelf()
    {
        // Arrange
        var product = ProductBuilder.Create().Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            product.AddRelatedProduct(product.Id, ProductRelationshipType.Similar));

        Assert.Equal(ProductErrorCodes.RelatedProductSelfReference, exception.ErrorCode);
    }

    [Fact]
    public void RemoveRelatedProduct_RemovesExistingAndIgnoresMissing()
    {
        // Arrange
        var first = ProductId.New();
        var second = ProductId.New();
        var product = ProductBuilder.Create()
            .WithRelatedProduct(first, ProductRelationshipType.Similar)
            .WithRelatedProduct(second, ProductRelationshipType.Accessory)
            .Build();

        // Act
        product.RemoveRelatedProduct(first);
        product.RemoveRelatedProduct(ProductId.New());

        // Assert
        var remaining = Assert.Single(product.RelatedProducts);
        Assert.Equal(second, remaining.TargetProductId);
    }
}
