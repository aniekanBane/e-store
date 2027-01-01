using EStore.ApiService.Domain.Catalog.Categories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EStore.ApiService.Persistence.EntityConfigurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(Category.NameMaxLength)
               .UseCollation(DbConstants.IcuIgnoreCaseAccentCollationName);

        builder.HasIndex(c => c.Name).IsUnique();

        builder.Property(c => c.Description)
               .HasMaxLength(Category.DescriptionMaxLength);

        builder.Property(c => c.Visible)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(c => c.Enabled)
               .IsRequired()
               .HasDefaultValue(true);

        builder.ComplexProperty(c => c.BannerImage, b =>
        {
            b.Property(bi => bi.Location)
                .IsRequired()
                .HasMaxLength(CategoryBannerImage.LocationMaxLength);

            b.Property(bi => bi.MobileLocation)
                .HasMaxLength(CategoryBannerImage.LocationMaxLength);

            b.Property(bi => bi.AltText)
                .HasMaxLength(CategoryBannerImage.AltTextMaxLength);
        });

        builder.HasMany<Category>()
               .WithOne()
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("categories", b =>
        {
            b.HasCheckConstraint(
                "ck_categories_visibility_state",
                "NOT visible OR enabled"
            );

            b.HasCheckConstraint(
                "ck_categories_parent_category_self_reference",
                "parent_category_id <> id"
            );

            b.HasCheckConstraint(
                "ck_categories_banner_image",
                "banner_image_location IS NOT NULL OR " +
                    "(banner_image_mobile_location IS NULL AND banner_image_alt_text IS NULL)"
            );
        });

        builder.HasQueryFilter("ActiveCategories", c => c.Enabled);
        builder.HasQueryFilter("VisibleCategories", c => c.Visible);
    }
}
