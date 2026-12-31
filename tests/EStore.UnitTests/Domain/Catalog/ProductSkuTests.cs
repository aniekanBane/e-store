using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Exceptions;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class ProductSkuTests
{
    [Theory]
    [InlineData("SKU-TEST-001", "SKU-TEST-001", Label = "Already normalized with hyphens")]
    [InlineData("  sku_test_001  ", "SKU_TEST_001", Label = "Lowercase trimmed with underscores")]
    [InlineData("AbCdEf123456", "ABCDEF123456", Label = "Mixed case without separators")]
    public void Constructor_NormalizesAndSetsValidSku(string input, string expected)
    {
        // Act
        var sku = new ProductSku(input);

        // Assert
        Assert.Equal(expected, sku.Value);
    }

    [Theory]
    [InlineData(null, Label = "Null value")]
    [InlineData("", Label = "Empty string")]
    [InlineData("   ", Label = "Whitespace string")]
    public void Constructor_ThrowsWhenValueIsBlank(string? input)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new ProductSku(input!));

        Assert.Equal(ProductErrorCodes.InvalidSku, exception.ErrorCode);
    }

    [Theory]
    [InlineData("SKU-TEST-01", Label = "Shorter than required length")]
    [InlineData("SKU-TEST-0001", Label = "Longer than required length")]
    public void Constructor_ThrowsWhenLengthIsNotExact(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new ProductSku(input));

        Assert.Equal(ProductErrorCodes.InvalidSku, exception.ErrorCode);
    }

    [Theory]
    [InlineData("1KU-TEST-001", Label = "Starts with digit")]
    [InlineData("-KU-TEST-001", Label = "Starts with hyphen")]
    [InlineData("SKU-TEST-00-", Label = "Ends with hyphen")]
    [InlineData("SKU-TEST-00_", Label = "Ends with underscore")]
    [InlineData("SKU--EST-001", Label = "Consecutive hyphens")]
    [InlineData("SKU-_EST-001", Label = "Adjacent separators")]
    [InlineData("SKU-TEST@001", Label = "Contains invalid symbol")]
    public void Constructor_ThrowsWhenFormatIsInvalid(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new ProductSku(input));

        Assert.Equal(ProductErrorCodes.InvalidSku, exception.ErrorCode);
    }

    [Fact]
    public void ToStringAndExplicitOperator_ReturnValue()
    {
        // Arrange
        var sku = new ProductSku("sku-test-001");

        // Act & Assert
        Assert.Equal("SKU-TEST-001", sku.ToString());
        Assert.Equal("SKU-TEST-001", (string)sku);
    }

    [Fact]
    public void Equality_ComparesByNormalizedValue()
    {
        // Arrange
        var first = new ProductSku("sku-test-001");
        var second = new ProductSku("  SKU-TEST-001  ");
        var different = new ProductSku("SKU-TEST-002");

        // Act & Assert
        Assert.Equal(first, second);
        Assert.NotEqual(first, different);
    }
}
