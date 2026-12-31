using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class ProductCategoryTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        // Arrange
        var productId = ProductId.New();
        var categoryId = CategoryId.New();

        // Act
        var productCategory = new ProductCategory(productId, categoryId);

        // Assert
        Assert.Equal(productId, productCategory.ProductId);
        Assert.Equal(categoryId, productCategory.CategoryId);
    }

    [Fact]
    public void Equals_ReturnsTrueForSameInstance()
    {
        // Arrange
        var productCategory = new ProductCategory(ProductId.New(), CategoryId.New());

        // Act & Assert
        Assert.True(productCategory.Equals(productCategory));
        Assert.True(productCategory.Equals((object)productCategory));
    }

    [Fact]
    public void Equals_ReturnsTrueAndMatchingHashCodeWhenIdsMatch()
    {
        // Arrange
        var productId = ProductId.New();
        var categoryId = CategoryId.New();
        var first = new ProductCategory(productId, categoryId);
        var second = new ProductCategory(productId, categoryId);

        // Act & Assert
        Assert.True(first.Equals(second));
        Assert.True(first.Equals((object)second));
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_ReturnsFalseWhenProductIdDiffers()
    {
        // Arrange
        var categoryId = CategoryId.New();
        var first = new ProductCategory(ProductId.New(), categoryId);
        var second = new ProductCategory(ProductId.New(), categoryId);

        // Act & Assert
        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseWhenCategoryIdDiffers()
    {
        // Arrange
        var productId = ProductId.New();
        var first = new ProductCategory(productId, CategoryId.New());
        var second = new ProductCategory(productId, CategoryId.New());

        // Act & Assert
        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));
    }

    [Fact]
    public void Equals_ReturnsFalseForNullOrDifferentType()
    {
        // Arrange
        var productCategory = new ProductCategory(ProductId.New(), CategoryId.New());

        // Act & Assert
        Assert.False(productCategory.Equals(null));
        Assert.False(productCategory.Equals((object?)null));
        Assert.False(productCategory.Equals("not a product category"));
    }
}
