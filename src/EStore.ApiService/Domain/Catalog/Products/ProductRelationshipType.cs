namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents the type of relationship between <see cref="Product"/>s.
/// </summary>
public enum ProductRelationshipType
{
    /// <summary>
    /// The related product is similar to the main product.
    /// </summary>
    Similar = 1,

    /// <summary>
    /// The related product is part of a bundle with the main product.
    /// </summary>
    Bundle = 2,

    /// <summary>
    /// The related product is an accessory for the main product.
    /// </summary>
    Accessory = 3,

    /// <summary>
    /// The related product is a replacement for the main product.
    /// </summary>
    Replacement = 4,
}
