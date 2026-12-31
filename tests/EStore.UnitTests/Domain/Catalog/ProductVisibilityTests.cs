using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Exceptions;

using NodaTime;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class ProductVisibilityTests
{
    private static readonly Instant SamplePublishAt = Instant.FromUtc(2026, 1, 15, 12, 0);

    [Theory]
    [InlineData(ProductVisibilityStatus.Published)]
    [InlineData(ProductVisibilityStatus.Hidden)]
    public void Constructor_SetsStatusWithNullPublishAtForNonScheduledStatuses(
        ProductVisibilityStatus status)
    {
        // Act
        var visibility = new ProductVisibility(status, null);

        // Assert
        Assert.Equal(status, visibility.Status);
        Assert.Null(visibility.PublishAt);
    }

    [Theory]
    [InlineData(ProductVisibilityStatus.Published)]
    [InlineData(ProductVisibilityStatus.Hidden)]
    public void Constructor_ClearsPublishAtForNonScheduledStatuses(
        ProductVisibilityStatus status)
    {
        // Act
        var visibility = new ProductVisibility(status, SamplePublishAt);

        // Assert
        Assert.Equal(status, visibility.Status);
        Assert.Null(visibility.PublishAt);
    }

    [Fact]
    public void Constructor_SetsStatusAndPublishAtWhenScheduled()
    {
        // Act
        var visibility = new ProductVisibility(ProductVisibilityStatus.Scheduled, SamplePublishAt);

        // Assert
        Assert.Equal(ProductVisibilityStatus.Scheduled, visibility.Status);
        Assert.Equal(SamplePublishAt, visibility.PublishAt);
    }

    [Theory]
    [MemberData(nameof(InvalidScheduledPublishDates))]
    public void Constructor_ThrowsWhenScheduledWithoutValidPublishAt(Instant? publishAt)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new ProductVisibility(ProductVisibilityStatus.Scheduled, publishAt));

        Assert.Equal(ProductErrorCodes.InvalidVisibilityPublishDate, exception.ErrorCode);
    }

    [Theory]
    [InlineData((ProductVisibilityStatus)0, Label = "Below minimum enum value")]
    [InlineData((ProductVisibilityStatus)999, Label = "Above maximum enum value")]
    public void Constructor_ThrowsWhenStatusIsOutOfRange(ProductVisibilityStatus status)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new ProductVisibility(status, null));

        Assert.Equal(ProductErrorCodes.InvalidVisibilityStatus, exception.ErrorCode);
    }

    [Fact]
    public void Equality_ComparesByValue()
    {
        // Arrange
        var first = new ProductVisibility(ProductVisibilityStatus.Scheduled, SamplePublishAt);
        var second = new ProductVisibility(ProductVisibilityStatus.Scheduled, SamplePublishAt);
        var different = new ProductVisibility(ProductVisibilityStatus.Hidden, null);

        // Act & Assert
        Assert.Equal(first, second);
        Assert.NotEqual(first, different);
    }

    public static TheoryData<Instant?> InvalidScheduledPublishDates() =>
    [
        (Instant?)null,
        default(Instant)
    ];
}
