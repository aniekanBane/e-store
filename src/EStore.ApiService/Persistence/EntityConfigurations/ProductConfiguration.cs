using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EStore.ApiService.Persistence.EntityConfigurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(Product.NameMaxLength)
               .UseCollation(DbConstants.IcuIgnoreCaseAccentCollationName);

        builder.HasIndex(p => p.Name).IsUnique();

        builder.Property(p => p.Description)
               .HasMaxLength(Product.DescriptionMaxLength);

        builder.Property(p => p.FeaturedImageLocation)
               .HasMaxLength(Product.FeaturedImageLocationMaxLength);

        builder.OwnsMany(p => p.Images, b =>
        {
            b.WithOwner();

            b.Property(pi => pi.Location)
             .IsRequired()
             .HasMaxLength(ProductImage.LocationMaxLength);

            b.Property(pi => pi.AltText)
             .HasMaxLength(ProductImage.AltTextMaxLength);

            b.HasIndex("ProductId", nameof(ProductImage.Location)).IsUnique();

            b.ToTable("product_images");
        });

        builder.Property(p => p.Sku)
               .IsRequired()
               .HasConversion(sku => sku.Value, value => new ProductSku(value))
               .HasMaxLength(ProductSku.Length)
               .IsFixedLength();

        builder.HasIndex(p => p.Sku).IsUnique();

        builder.ComplexProperty(p => p.Pricing, b =>
        {
            b.ComplexProperty(pp => pp.UnitPrice, unitPrice =>
            {
                unitPrice.Property(up => up.Amount).HasColumnName("unit_price_amount");
                unitPrice.Property(up => up.Currency).HasColumnName("unit_price_currency");
            });

            b.ComplexProperty(pp => pp.SalePrice, salePrice =>
            {
                salePrice.Property(sp => sp.Amount).HasColumnName("sale_price_amount");
                salePrice.Property(sp => sp.Currency).HasColumnName("sale_price_currency");
            });
        });

        builder.ComplexProperty(
            p => p.Visibility,
            b => b.Property(v => v.Status).HasDefaultValue(ProductVisibilityStatus.Hidden)
        );

        builder.Property(p => p.Enabled)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(p => p.Featured)
               .IsRequired()
               .HasDefaultValue(false);

        builder.Property(p => p.RelatedProductsEnabled)
               .IsRequired()
               .HasDefaultValue(true);

        builder.HasMany<Category>()
               .WithMany()
               .UsingEntity<ProductCategory>(b => b.ToTable("product_categories"));

        builder.ToTable(
            "products",
            b =>
            {
                b.HasCheckConstraint("ck_products_sku_pattern", $"sku ~ '{ProductSku.Pattern}'");
                b.HasCheckConstraint(
                    "ck_products_stock_quantity",
                    "stock_quantity IS NULL OR stock_quantity >= 0"
                );
                b.HasCheckConstraint("ck_products_unit_price_amount", "unit_price_amount >= 0");
                b.HasCheckConstraint(
                    "ck_products_sale_price",
                    "(sale_price_amount IS NULL) = (sale_price_currency IS NULL)"
                );
                b.HasCheckConstraint(
                    "ck_products_sale_price_amount",
                    "sale_price_amount IS NULL OR " +
                        "(sale_price_amount > 0 AND sale_price_amount < unit_price_amount)"
                );
                b.HasCheckConstraint(
                    "ck_products_price_currency",
                    "sale_price_currency IS NULL OR sale_price_currency = unit_price_currency"
                );

                var visibilityStatusValuesSql =
                    string.Join(", ", Enum.GetNames<ProductVisibilityStatus>()
                        .Select(name => $"'{name}'"));

                b.HasCheckConstraint(
                    "ck_products_visibility_status",
                    $"visibility_status IN ({visibilityStatusValuesSql})"
                );
                b.HasCheckConstraint(
                    "ck_products_visibility_status_publish_at",
                    $"(visibility_status = '{ProductVisibilityStatus.Scheduled}') = " +
                        "(visibility_publish_at IS NOT NULL)"
                );
                b.HasCheckConstraint(
                    "ck_products_visibility_state",
                    $"enabled OR visibility_status = '{ProductVisibilityStatus.Hidden}'"
                );
            }
        );

        builder.HasQueryFilter("ActiveProducts", p => p.Enabled);
        builder.HasQueryFilter(
            "VisibleProducts",
            p => p.Visibility.Status == ProductVisibilityStatus.Published
        );
    }
}
