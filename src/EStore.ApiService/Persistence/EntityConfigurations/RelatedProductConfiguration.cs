using EStore.ApiService.Domain.Catalog.Products;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EStore.ApiService.Persistence.EntityConfigurations;

internal sealed class RelatedProductConfiguration : IEntityTypeConfiguration<RelatedProduct>
{
    public void Configure(EntityTypeBuilder<RelatedProduct> builder)
    {
        builder.HasKey(rp => new { rp.SourceProductId, rp.TargetProductId });

        builder.HasOne<Product>()
               .WithMany(p => p.RelatedProducts)
               .HasForeignKey(rp => rp.SourceProductId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Product>()
               .WithMany()
               .HasForeignKey(rp => rp.TargetProductId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("related_products", b =>
        {
            b.HasCheckConstraint(
                "ck_related_products_source_target_self_reference",
                "source_product_id <> target_product_id"
            );

            var productRelationshipTypeValuesSql =
                Enum.GetNames<ProductRelationshipType>().Select(name => $"'{name}'");
            b.HasCheckConstraint(
                "ck_related_products_relationship_type",
                $"relationship_type IN ({string.Join(", ", productRelationshipTypeValuesSql)})"
            );
        });
    }
}
