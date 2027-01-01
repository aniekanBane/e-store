using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NodaTime;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EStore.ApiService.Persistence.Migrations.App
{
    /// <inheritdoc />
    public partial class CatalogSchemaInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "app");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:CollationDefinition:public.icu_ignore_case_accent_v1", "und-u-ks-level1,und-u-ks-level1,icu,False");

            migrationBuilder.CreateTable(
                name: "categories",
                schema: "app",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, collation: "icu_ignore_case_accent_v1"),
                    description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    visible = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    parent_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    banner_image_alt_text = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    banner_image_location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    banner_image_mobile_location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    seo_metadata_description = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    seo_metadata_slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seo_metadata_social_image_location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    seo_metadata_title = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    last_modified_at = table.Column<Instant>(type: "timestamp with time zone", nullable: false, comment: "The timestamp (UTC) when the entry was last modified."),
                    last_modified_by = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "The identifier of the user who last modified the entry."),
                    created_at = table.Column<Instant>(type: "timestamp with time zone", nullable: false, comment: "The timestamp (UTC) when the entry was created."),
                    created_by = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "The identifier of the user who created the entry."),
                    enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categories", x => x.id);
                    table.CheckConstraint("ck_categories_audit_order", "last_modified_at >= created_at");
                    table.CheckConstraint("ck_categories_banner_image", "banner_image_location IS NOT NULL OR (banner_image_mobile_location IS NULL AND banner_image_alt_text IS NULL)");
                    table.CheckConstraint("ck_categories_parent_category_self_reference", "parent_category_id <> id");
                    table.CheckConstraint("ck_categories_seo_metadata_slug_pattern", "seo_metadata_slug ~ '^[a-z0-9]+(?:[-/][a-z0-9]+)*$'");
                    table.CheckConstraint("ck_categories_visibility_state", "NOT visible OR enabled");
                    table.ForeignKey(
                        name: "fk_categories_categories_parent_category_id",
                        column: x => x.parent_category_id,
                        principalSchema: "app",
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "products",
                schema: "app",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false, collation: "icu_ignore_case_accent_v1"),
                    description = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    featured_image_location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    sku = table.Column<string>(type: "character(12)", fixedLength: true, maxLength: 12, nullable: false),
                    stock_quantity = table.Column<int>(type: "integer", nullable: true),
                    featured = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    related_products_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    sale_price_amount = table.Column<decimal>(type: "numeric(13,2)", precision: 13, scale: 2, nullable: true),
                    sale_price_currency = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: true),
                    unit_price_amount = table.Column<decimal>(type: "numeric(13,2)", precision: 13, scale: 2, nullable: false),
                    unit_price_currency = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    seo_metadata_description = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    seo_metadata_slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seo_metadata_social_image_location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    seo_metadata_title = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    visibility_publish_at = table.Column<Instant>(type: "timestamp with time zone", nullable: true),
                    visibility_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false, defaultValue: "Hidden"),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    last_modified_at = table.Column<Instant>(type: "timestamp with time zone", nullable: false, comment: "The timestamp (UTC) when the entry was last modified."),
                    last_modified_by = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "The identifier of the user who last modified the entry."),
                    created_at = table.Column<Instant>(type: "timestamp with time zone", nullable: false, comment: "The timestamp (UTC) when the entry was created."),
                    created_by = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "The identifier of the user who created the entry."),
                    enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                    table.CheckConstraint("ck_products_audit_order", "last_modified_at >= created_at");
                    table.CheckConstraint("ck_products_price_currency", "sale_price_currency IS NULL OR sale_price_currency = unit_price_currency");
                    table.CheckConstraint("ck_products_sale_price", "(sale_price_amount IS NULL) = (sale_price_currency IS NULL)");
                    table.CheckConstraint("ck_products_sale_price_amount", "sale_price_amount IS NULL OR (sale_price_amount > 0 AND sale_price_amount < unit_price_amount)");
                    table.CheckConstraint("ck_products_sale_price_currency", "sale_price_currency IN ('EUR', 'USD', 'GBP', 'NGN', 'CHF', 'JPY')");
                    table.CheckConstraint("ck_products_seo_metadata_slug_pattern", "seo_metadata_slug ~ '^[a-z0-9]+(?:[-/][a-z0-9]+)*$'");
                    table.CheckConstraint("ck_products_sku_pattern", "sku ~ '^[A-Z](?:(-|_)?[A-Z0-9]+)+$'");
                    table.CheckConstraint("ck_products_stock_quantity", "stock_quantity IS NULL OR stock_quantity >= 0");
                    table.CheckConstraint("ck_products_unit_price_amount", "unit_price_amount >= 0");
                    table.CheckConstraint("ck_products_unit_price_currency", "unit_price_currency IN ('EUR', 'USD', 'GBP', 'NGN', 'CHF', 'JPY')");
                    table.CheckConstraint("ck_products_visibility_state", "enabled OR visibility_status = 'Hidden'");
                    table.CheckConstraint("ck_products_visibility_status", "visibility_status IN ('Published', 'Hidden', 'Scheduled')");
                    table.CheckConstraint("ck_products_visibility_status_publish_at", "(visibility_status = 'Scheduled') = (visibility_publish_at IS NOT NULL)");
                });

            migrationBuilder.CreateTable(
                name: "product_categories",
                schema: "app",
                columns: table => new
                {
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_categories", x => new { x.category_id, x.product_id });
                    table.ForeignKey(
                        name: "fk_product_categories_categories_category_id",
                        column: x => x.category_id,
                        principalSchema: "app",
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_product_categories_product_product_id",
                        column: x => x.product_id,
                        principalSchema: "app",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_images",
                schema: "app",
                columns: table => new
                {
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    location = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    alt_text = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_images", x => new { x.product_id, x.id });
                    table.ForeignKey(
                        name: "fk_product_images_product_product_id",
                        column: x => x.product_id,
                        principalSchema: "app",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "related_products",
                schema: "app",
                columns: table => new
                {
                    source_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_related_products", x => new { x.source_product_id, x.target_product_id });
                    table.CheckConstraint("ck_related_products_relationship_type", "relationship_type IN ('Similar', 'Bundle', 'Accessory', 'Replacement')");
                    table.CheckConstraint("ck_related_products_source_target_self_reference", "source_product_id <> target_product_id");
                    table.ForeignKey(
                        name: "fk_related_products_products_source_product_id",
                        column: x => x.source_product_id,
                        principalSchema: "app",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_related_products_products_target_product_id",
                        column: x => x.target_product_id,
                        principalSchema: "app",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_categories_created_at",
                schema: "app",
                table: "categories",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_categories_name",
                schema: "app",
                table: "categories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_categories_parent_category_id",
                schema: "app",
                table: "categories",
                column: "parent_category_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_categories_product_id",
                schema: "app",
                table: "product_categories",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_images_product_id_location",
                schema: "app",
                table: "product_images",
                columns: new[] { "product_id", "location" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_products_created_at",
                schema: "app",
                table: "products",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_products_name",
                schema: "app",
                table: "products",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_products_sku",
                schema: "app",
                table: "products",
                column: "sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_related_products_target_product_id",
                schema: "app",
                table: "related_products",
                column: "target_product_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "product_categories",
                schema: "app");

            migrationBuilder.DropTable(
                name: "product_images",
                schema: "app");

            migrationBuilder.DropTable(
                name: "related_products",
                schema: "app");

            migrationBuilder.DropTable(
                name: "categories",
                schema: "app");

            migrationBuilder.DropTable(
                name: "products",
                schema: "app");
        }
    }
}
