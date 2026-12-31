using EStore.ApiService.Domain.Shared;

using NodaTime;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents the visibility of a <see cref="Product"/>.
/// </summary>
public sealed record class ProductVisibility
{
    public ProductVisibility(ProductVisibilityStatus status, Instant? publishAt) : this()
    {
        Status = ValidateStatus(status);
        PublishAt = ValidatePublishAt(publishAt, status);
    }

    private ProductVisibility() { } // ORM constructor

    public ProductVisibilityStatus Status { get; private init; }

    public Instant? PublishAt { get; private init; }

    private static ProductVisibilityStatus ValidateStatus(ProductVisibilityStatus status)
    {
        DomainAssert.Range(status, ProductErrorCodes.InvalidVisibilityStatus);
        return status;
    }

    private static Instant? ValidatePublishAt(Instant? publishAt, ProductVisibilityStatus status)
    {
        if (status == ProductVisibilityStatus.Scheduled)
        {
            DomainAssert.True(
                publishAt.HasValue && publishAt.Value != default,
                ProductErrorCodes.InvalidVisibilityPublishDate,
                "Publish date must be specified when status is Scheduled."
            );
        }
        else
        {
            publishAt = null;
        }

        return publishAt;
    }
}
