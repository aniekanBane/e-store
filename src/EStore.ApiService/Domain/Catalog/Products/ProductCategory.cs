using EStore.ApiService.Domain.Catalog.Categories;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents an association between a <see cref="Product"/> and a <see cref="Category"/>.
/// </summary>
public sealed class ProductCategory : IEquatable<ProductCategory>
{
    public ProductCategory(ProductId productId, CategoryId categoryId) : this() =>
        (ProductId, CategoryId) = (productId, categoryId);

    private ProductCategory() { } // ORM constructor

    public ProductId ProductId { get; private set; }

    public CategoryId CategoryId { get; private set; }

    public bool Equals(ProductCategory? other)
    {
        return ReferenceEquals(this, other)
            || (
                other is not null
                && ProductId == other.ProductId
                && CategoryId == other.CategoryId
            );
    }

    public override bool Equals(object? obj) => Equals(obj as ProductCategory);

    public override int GetHashCode() => HashCode.Combine(ProductId, CategoryId);
}
