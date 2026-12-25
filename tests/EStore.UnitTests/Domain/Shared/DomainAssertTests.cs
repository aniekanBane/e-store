using EStore.ApiService.Domain.Shared;
using EStore.ApiService.Domain.Shared.Exceptions;

namespace EStore.UnitTests.Domain.Shared;

public sealed class DomainAssertTests
{
    private const string ErrorCode = "Test.Error";

    public enum SampleStatus
    {
        Active = 1,
        Inactive = 2
    }

    [Fact]
    public void True_DoesNotThrowWhenConditionIsTrue()
    {
        // Act
        var exception = Record.Exception(() => DomainAssert.True(true, ErrorCode, "Should not throw."));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void True_ThrowsDomainExceptionWhenConditionIsFalse()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => DomainAssert.True(false, ErrorCode, "Condition failed."));

        Assert.Equal(ErrorCode, exception.ErrorCode);
        Assert.Equal("Condition failed.", exception.Message);
    }

    [Theory]
    [InlineData(SampleStatus.Active)]
    [InlineData(SampleStatus.Inactive)]
    public void RangeEnum_DoesNotThrowWhenValueIsDefined(SampleStatus status)
    {
        // Act
        var exception = Record.Exception(() => DomainAssert.Range(status, ErrorCode));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void RangeEnum_ThrowsWithDefaultMessageWhenValueIsUndefined()
    {
        // Arrange
        var invalidStatus = (SampleStatus)999;

        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => DomainAssert.Range(invalidStatus, ErrorCode));

        Assert.Equal(ErrorCode, exception.ErrorCode);
        Assert.Equal(
            "invalidStatus has an invalid value: 999 is not a valid SampleStatus value.",
            exception.Message);
    }

    [Fact]
    public void RangeEnum_ThrowsWithCustomMessageWhenProvided()
    {
        // Arrange
        var invalidStatus = (SampleStatus)0;

        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => DomainAssert.Range(invalidStatus, ErrorCode, "Unsupported status."));

        Assert.Equal(ErrorCode, exception.ErrorCode);
        Assert.Equal("Unsupported status.", exception.Message);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void RangeComparable_DoesNotThrowWhenValueIsWithinBounds(int value)
    {
        // Act
        var exception = Record.Exception(() => DomainAssert.Range(value, 1, 10, ErrorCode));

        // Assert
        Assert.Null(exception);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void RangeComparable_ThrowsWithDefaultMessageWhenValueIsOutsideBounds(int outOfRangeValue)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => DomainAssert.Range(outOfRangeValue, 1, 10, ErrorCode));

        Assert.Equal(ErrorCode, exception.ErrorCode);
        Assert.Equal(
            $"outOfRangeValue must be between 1 and 10; was: {outOfRangeValue}.",
            exception.Message);
    }

    [Fact]
    public void RangeComparable_ThrowsWithCustomMessageWhenProvided()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => DomainAssert.Range(15, 1, 10, ErrorCode, "Value out of range."));

        Assert.Equal(ErrorCode, exception.ErrorCode);
        Assert.Equal("Value out of range.", exception.Message);
    }
}
