using EStore.ApiService.Domain.Catalog.Products;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace EStore.IntegrationTests.Persistence.Catalog;

[Collection(DatabaseCollection.Name)]
public sealed class CatalogConstraintTests(DatabaseTestFixture fixture) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await fixture.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    #region Category Check Constraints

    [Fact]
    public async Task Category_VisibleWhenDisabled_ViolatesVisibilityStateCheck()
    {
        var id = Guid.CreateVersion7();
        var ex = await AssertCheckViolationAsync(
            "ck_categories_visibility_state",
            $"""
            INSERT INTO app.categories (
                id, name, visible, enabled, seo_metadata_slug,
                created_at, created_by, last_modified_at, last_modified_by
            ) VALUES (
                {id}, {"Disabled Visible"}, {true}, {false}, {"disabled-visible"},
                now(), {"test"}, now(), {"test"}
            )
            """
        );
        Assert.Equal("ck_categories_visibility_state", ex.ConstraintName);
    }

    [Fact]
    public async Task Category_SelfParent_ViolatesSelfReferenceCheck()
    {
        var id = Guid.CreateVersion7();
        var ex = await AssertCheckViolationAsync(
            "ck_categories_parent_category_self_reference",
            $"""
            INSERT INTO app.categories (
                id, name, visible, enabled, parent_category_id, seo_metadata_slug,
                created_at, created_by, last_modified_at, last_modified_by
            ) VALUES (
                {id}, {"Self Parent"}, {true}, {true}, {id}, {"self-parent"},
                now(), {"test"}, now(), {"test"}
            )
            """
        );
        Assert.Equal("ck_categories_parent_category_self_reference", ex.ConstraintName);
    }

    [Theory]
    [InlineData("/images/mobile-only.jpg", null)]
    [InlineData(null, "Orphan alt text")]
    public async Task Category_BannerMetadataWithoutLocation_ViolatesBannerImageCheck(
        string? mobileLocation,
        string? altText)
    {
        var id = Guid.CreateVersion7();
        var ex = await AssertCheckViolationAsync(
            "ck_categories_banner_image",
            $"""
            INSERT INTO app.categories (
                id, name, visible, enabled, seo_metadata_slug,
                banner_image_location, banner_image_mobile_location, banner_image_alt_text,
                created_at, created_by, last_modified_at, last_modified_by
            ) VALUES (
                {id}, {"Bad Banner"}, {true}, {true}, {"bad-banner"},
                {null}, {mobileLocation}, {altText},
                now(), {"test"}, now(), {"test"}
            )
            """
        );
        Assert.Equal("ck_categories_banner_image", ex.ConstraintName);
    }

    #endregion

    #region Product Check Constraints

    [Fact]
    public async Task Product_InvalidSkuPattern_ViolatesSkuPatternCheck()
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_sku_pattern",
            sku: "123-BAD-0001"
        );
        Assert.Equal("ck_products_sku_pattern", ex.ConstraintName);
    }

    [Fact]
    public async Task Product_NegativeStock_ViolatesStockQuantityCheck()
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_stock_quantity",
            stockQuantity: -1
        );
        Assert.Equal("ck_products_stock_quantity", ex.ConstraintName);
    }

    [Fact]
    public async Task Product_NegativeUnitPrice_ViolatesUnitPriceCheck()
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_unit_price_amount",
            unitPriceAmount: -1m
        );
        Assert.Equal("ck_products_unit_price_amount", ex.ConstraintName);
    }

    [Theory]
    [InlineData(5.00, null)]
    [InlineData(null, "USD")]
    public async Task Product_MismatchedSalePriceNullability_ViolatesSalePriceCheck(
        double? salePriceAmount,
        string? salePriceCurrency)
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_sale_price",
            salePriceAmount: salePriceAmount is null ? null : (decimal)salePriceAmount.Value,
            salePriceCurrency: salePriceCurrency
        );
        Assert.Equal("ck_products_sale_price", ex.ConstraintName);
    }

    [Theory]
    [InlineData(0.00)]
    [InlineData(10.00)]
    [InlineData(15.00)]
    public async Task Product_InvalidSalePriceAmount_ViolatesSalePriceAmountCheck(double salePriceAmount)
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_sale_price_amount",
            unitPriceAmount: 10.00m,
            salePriceAmount: (decimal)salePriceAmount,
            salePriceCurrency: "USD"
        );
        Assert.Equal("ck_products_sale_price_amount", ex.ConstraintName);
    }

    [Fact]
    public async Task Product_DifferentSalePriceCurrency_ViolatesPriceCurrencyCheck()
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_price_currency",
            unitPriceAmount: 20.00m,
            unitPriceCurrency: "USD",
            salePriceAmount: 15.00m,
            salePriceCurrency: "EUR"
        );
        Assert.Equal("ck_products_price_currency", ex.ConstraintName);
    }

    [Fact]
    public async Task Product_InvalidVisibilityStatus_ViolatesVisibilityStatusCheck()
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_visibility_status",
            visibilityStatus: "Invalid"
        );
        Assert.Equal("ck_products_visibility_status", ex.ConstraintName);
    }

    [Theory]
    [InlineData("Scheduled", false)]
    [InlineData("Published", true)]
    public async Task Product_InvalidVisibilityPublishAt_ViolatesPublishAtCheck(
        string status,
        bool hasPublishAt)
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_visibility_status_publish_at",
            visibilityStatus: status,
            publishAt: hasPublishAt ? new DateTimeOffset(2100, 1, 1, 0, 0, 0, TimeSpan.Zero) : null
        );
        Assert.Equal("ck_products_visibility_status_publish_at", ex.ConstraintName);
    }

    [Fact]
    public async Task Product_DisabledWithPublishedStatus_ViolatesVisibilityStateCheck()
    {
        var ex = await InsertRawProductExpectingCheckViolationAsync(
            "ck_products_visibility_state",
            enabled: false,
            visibilityStatus: "Published"
        );
        Assert.Equal("ck_products_visibility_state", ex.ConstraintName);
    }

    #endregion

    #region RelatedProduct Check Constraints

    [Fact]
    public async Task RelatedProduct_SelfReference_ViolatesSelfReferenceCheck()
    {
        var ct = TestContext.Current.CancellationToken;
        var product = ProductBuilder.Create().UseSeed(1).Build();

        await using (var setupDb = fixture.CreateDbContext())
        {
            setupDb.Set<Product>().Add(product);
            await setupDb.SaveChangesAsync(ct);
        }

        var ex = await AssertCheckViolationAsync(
            "ck_related_products_source_target_self_reference",
            $"""
            INSERT INTO app.related_products (source_product_id, target_product_id, relationship_type)
            VALUES ({product.Id.Value}, {product.Id.Value}, {"Similar"})
            """
        );
        Assert.Equal("ck_related_products_source_target_self_reference", ex.ConstraintName);
    }

    [Fact]
    public async Task RelatedProduct_InvalidRelationshipType_ViolatesRelationshipTypeCheck()
    {
        var ct = TestContext.Current.CancellationToken;
        var source = ProductBuilder.Create().UseSeed(1).Build();
        var target = ProductBuilder.Create().UseSeed(2).Build();

        await using (var setupDb = fixture.CreateDbContext())
        {
            setupDb.Set<Product>().AddRange(source, target);
            await setupDb.SaveChangesAsync(ct);
        }

        var ex = await AssertCheckViolationAsync(
            "ck_related_products_relationship_type",
            $"""
            INSERT INTO app.related_products (source_product_id, target_product_id, relationship_type)
            VALUES ({source.Id.Value}, {target.Id.Value}, {"Invalid"})
            """
        );
        Assert.Equal("ck_related_products_relationship_type", ex.ConstraintName);
    }

    #endregion

    private async Task<PostgresException> InsertRawProductExpectingCheckViolationAsync(
        string expectedConstraint,
        string sku = "CHK-PRD-0001",
        int? stockQuantity = 10,
        decimal unitPriceAmount = 10.00m,
        string unitPriceCurrency = "USD",
        decimal? salePriceAmount = null,
        string? salePriceCurrency = null,
        string visibilityStatus = "Hidden",
        DateTimeOffset? publishAt = null,
        bool enabled = true)
    {
        var id = Guid.CreateVersion7();
        return await AssertCheckViolationAsync(
            expectedConstraint,
            $"""
            INSERT INTO app.products (
                id, name, sku, stock_quantity,
                unit_price_amount, unit_price_currency,
                sale_price_amount, sale_price_currency,
                visibility_status, visibility_publish_at,
                enabled, featured, related_products_enabled,
                seo_metadata_slug,
                created_at, created_by, last_modified_at, last_modified_by
            ) VALUES (
                {id}, {"Constraint Test Product"}, {sku}, {stockQuantity},
                {unitPriceAmount}, {unitPriceCurrency},
                {salePriceAmount}, {salePriceCurrency},
                {visibilityStatus}, {publishAt},
                {enabled}, {false}, {true},
                {"constraint-test-product"},
                now(), {"test"}, now(), {"test"}
            )
            """
        );
    }

    private async Task<PostgresException> AssertCheckViolationAsync(
        string expectedConstraint,
        FormattableString sql)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.CreateDbContext();

        var ex = await Assert.ThrowsAsync<PostgresException>(
            () => db.Database.ExecuteSqlInterpolatedAsync(sql, ct)
        );
        Assert.Equal(PostgresErrorCodes.CheckViolation, ex.SqlState);
        Assert.Equal(expectedConstraint, ex.ConstraintName);
        return ex;
    }
}
