namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents the visibility status of a <see cref="Product"/>.
/// </summary>
public enum ProductVisibilityStatus
{
    /// <summary>
    /// The product is visible to customers.
    /// </summary>
    Published = 1,

    /// <summary>
    /// The product is hidden from customers.
    /// </summary>
    Hidden = 2,

    /// <summary>
    /// The product is scheduled to be published.
    /// </summary>
    Scheduled = 3
}
