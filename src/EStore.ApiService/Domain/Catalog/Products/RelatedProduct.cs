using EStore.ApiService.Domain.Shared;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents a relationship between two <see cref="Product"/>s.
/// </summary>
public sealed class RelatedProduct : IEquatable<RelatedProduct>
{
    public RelatedProduct(
        ProductId sourceProductId,
        ProductId targetProductId,
        ProductRelationshipType relationshipType) : this()
    {
        SourceProductId = sourceProductId;
        TargetProductId = targetProductId;
        RelationshipType = ValidateRelationshipType(relationshipType);

        ValidateSelfReference();
    }

    private RelatedProduct() { } // ORM constructor

    public ProductId SourceProductId { get; private set; }

    public ProductId TargetProductId { get; private set; }

    public ProductRelationshipType RelationshipType { get; private set; }

    public static bool operator ==(RelatedProduct? left, RelatedProduct? right) =>
        left?.Equals(right) ?? right is null;

    public static bool operator !=(RelatedProduct? left, RelatedProduct? right) =>
        !(left == right);

    public bool Equals(RelatedProduct? other)
    {
        return ReferenceEquals(this, other)
            || (
                other is not null
                && SourceProductId == other.SourceProductId
                && TargetProductId == other.TargetProductId
            );
    }

    public override bool Equals(object? obj) => Equals(obj as RelatedProduct);

    public override int GetHashCode() => HashCode.Combine(SourceProductId, TargetProductId);

    private static ProductRelationshipType ValidateRelationshipType(
        ProductRelationshipType relationshipType)
    {
        DomainAssert.Range(
            relationshipType,
            ProductErrorCodes.InvalidRelatedProductRelationshipType
        );

        return relationshipType;
    }

    private void ValidateSelfReference()
    {
        DomainAssert.True(
            SourceProductId != TargetProductId,
            ProductErrorCodes.RelatedProductSelfReference,
            "A product cannot be related to itself."
        );
    }
}
