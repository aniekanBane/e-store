using EStore.ApiService.Domain.Shared.Exceptions;

namespace EStore.UnitTests.Domain.Shared;

public sealed class DomainExceptionTests
{
    [Fact]
    public void Constructor_SetsErrorCodeAndMessage()
    {
        // Act
        var exception = new DomainException("Catalog.Disabled", "The catalog is disabled.");

        // Assert
        Assert.Equal("Catalog.Disabled", exception.ErrorCode);
        Assert.Equal("The catalog is disabled.", exception.Message);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public void ConstructorWithInnerException_SetsErrorCodeMessageAndInnerException()
    {
        // Arrange
        var innerException = new InvalidOperationException("Database unavailable.");

        // Act
        var exception = new DomainException(
            "Catalog.SaveFailed",
            "The catalog could not be saved.",
            innerException);

        // Assert
        Assert.Equal("Catalog.SaveFailed", exception.ErrorCode);
        Assert.Equal("The catalog could not be saved.", exception.Message);
        Assert.Same(innerException, exception.InnerException);
    }

    [Theory]
    [InlineData("", Label = "Empty string")]
    [InlineData(" ", Label = "Whitespace string")]
    [InlineData("\t", Label = "Tab character string")]
    public void Constructor_ThrowsWhenErrorCodeIsEmptyOrWhitespace(string errorCode)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => new DomainException(errorCode, "The operation failed.")
        );
    }

    [Fact]
    public void Constructor_ThrowsWhenErrorCodeIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new DomainException(null!, "The operation failed.")
        );
    }

    [Theory]
    [InlineData("", Label = "Empty string")]
    [InlineData(" ", Label = "Whitespace string")]
    [InlineData("\t", Label = "Tab character string")]
    public void ConstructorWithInnerException_ThrowsWhenErrorCodeIsEmptyOrWhitespace(string errorCode)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new DomainException(
                errorCode,
                "The operation failed.",
                new InvalidOperationException()
            )
        );
    }

    [Fact]
    public void ConstructorWithInnerException_ThrowsWhenErrorCodeIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new DomainException(
                null!,
                "The operation failed.",
                new InvalidOperationException()
            )
        );
    }
}
