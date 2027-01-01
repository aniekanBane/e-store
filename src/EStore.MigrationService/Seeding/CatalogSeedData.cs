using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Enums;

using NodaTime;

namespace EStore.MigrationService.Seeding;

internal static class CatalogSeedData
{
    public const Currency DefaultCurrency = Currency.USD;

    public sealed record CategorySeed(
        string Name,
        string? Description,
        bool Visible,
        bool Enabled,
        SeoMetadata SeoMetadata,
        string? ParentSlug = null,
        CategoryBannerImage? BannerImage = null
    );

    public sealed record ProductImageSeed(
        string Location,
        string? AltText,
        bool IsFeatured = false
    );

    public sealed record ProductSeed(
        string Sku,
        string Name,
        string? Description,
        SeoMetadata SeoMetadata,
        ProductPricing Pricing,
        int? StockQuantity,
        ProductVisibilityStatus VisibilityStatus,
        Duration? PublishOffset,
        bool Enabled,
        bool Featured,
        bool RelatedProductsEnabled,
        IReadOnlyList<string> CategorySlugs,
        IReadOnlyList<ProductImageSeed> Images
    );

    public sealed record RelatedProductSeed(
        string SourceSku,
        string TargetSku,
        ProductRelationshipType RelationshipType
    );

    public static readonly IReadOnlyList<CategorySeed> Categories =
    [
        // Root categories
        new(
            Name: "Electronics",
            Description: "Personal audio, charging gear, and everyday tech essentials.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "electronics",
                "Electronics | EStore",
                "Shop personal audio, charging gear, and everyday tech essentials.",
                "/images/catalog/categories/electronics-social.jpg"
            ),
            BannerImage: new CategoryBannerImage(
                "/images/catalog/categories/electronics-banner.jpg",
                "/images/catalog/categories/electronics-banner-mobile.jpg",
                "Modern headphones and desk electronics on a minimal surface"
            )
        ),
        new(
            Name: "Home & Living",
            Description: "Thoughtfully designed lighting and workspace accessories for modern homes.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "home-living",
                "Home & Living | EStore",
                "Discover lighting and workspace accessories designed for comfort and focus.",
                null
            ),
            BannerImage: new CategoryBannerImage(
                "/images/catalog/categories/home-living-banner.jpg",
                null,
                "Minimalist desk lamp and wooden monitor stand in warm lighting"
            )
        ),
        new(
            Name: "Apparel",
            Description: "Weather-ready outerwear and everyday footwear built to last.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "apparel",
                "Apparel | EStore",
                "Browse weather-ready outerwear and durable everyday footwear.",
                null
            ),
            BannerImage: new CategoryBannerImage(
                "/images/catalog/categories/apparel-banner.jpg",
                "/images/catalog/categories/apparel-banner-mobile.jpg",
                "Outdoor shell jacket and commuter layers"
            )
        ),
        new(
            Name: "Seasonal Clearance",
            Description: "Archived seasonal promotions kept disabled for catalog filtering tests.",
            Visible: false,
            Enabled: false,
            SeoMetadata: new SeoMetadata(
                "seasonal-clearance",
                "Seasonal Clearance | EStore",
                "Past seasonal clearance items.",
                null
            )
        ),

        // Subcategories
        new(
            Name: "Audio",
            Description: "Headphones, earbuds, microphones, and portable speakers.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "electronics/audio",
                "Audio Gear | EStore",
                "Headphones, earbuds, microphones, and portable speakers for every listener.",
                null
            ),
            ParentSlug: "electronics",
            BannerImage: new CategoryBannerImage(
                "/images/catalog/categories/audio-banner.jpg",
                null,
                "Wireless over-ear headphones on a matte stand"
            )
        ),
        new(
            Name: "Tech Accessories",
            Description: "Cables, fast chargers, travel cases, and care plans.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "electronics/accessories",
                "Tech Accessories | EStore",
                "Reliable cables, chargers, protective cases, and care plans.",
                null
            ),
            ParentSlug: "electronics"
        ),
        new(
            Name: "Lighting",
            Description: "Task lamps, monitor bars, ambient floor lamps, and warm LED bulbs.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "home-living/lighting",
                "Lighting | EStore",
                "Task lighting, monitor light bars, and ambient LED solutions.",
                null
            ),
            ParentSlug: "home-living",
            BannerImage: new CategoryBannerImage(
                "/images/catalog/categories/lighting-banner.jpg",
                null,
                "Warm LED task lamp illuminating a workspace"
            )
        ),
        new(
            Name: "Desk Setup",
            Description: "Ergonomic rests, risers, mats, and stands for a cleaner desk.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "home-living/desk-setup",
                "Desk Setup | EStore",
                "Ergonomic stands, mats, and wrist rests to upgrade your workspace.",
                null
            ),
            ParentSlug: "home-living"
        ),
        new(
            Name: "Outerwear",
            Description: "Breathable shells, fleece layers, and insulated coats.",
            Visible: true,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "apparel/outerwear",
                "Outerwear | EStore",
                "Waterproof shells, fleece pullovers, and insulated commuter coats.",
                null
            ),
            ParentSlug: "apparel",
            BannerImage: new CategoryBannerImage(
                "/images/catalog/categories/outerwear-banner.jpg",
                null,
                "Weatherproof shell jacket hanging in soft daylight"
            )
        ),
        new(
            Name: "Footwear",
            Description: "Upcoming footwear collection currently hidden from the storefront.",
            Visible: false,
            Enabled: true,
            SeoMetadata: new SeoMetadata(
                "apparel/footwear",
                "Footwear | EStore",
                "Upcoming everyday and all-weather footwear.",
                null
            ),
            ParentSlug: "apparel"
        ),
    ];

    public static readonly IReadOnlyList<ProductSeed> Products =
    [
        // Electronics / Audio
        new(
            Sku: "ELC-AUD-0001",
            Name: "Wireless ANC Headphones",
            Description: "Over-ear Bluetooth headphones with adaptive active noise cancellation and 40-hour battery life.",
            SeoMetadata: new SeoMetadata(
                "wireless-anc-headphones",
                "Wireless ANC Headphones | EStore",
                "Adaptive noise cancellation, balanced sound, and 40-hour battery life.",
                "/images/catalog/products/wireless-anc-headphones-social.jpg"
            ),
            Pricing: new ProductPricing(DefaultCurrency, 299.99m, 249.99m),
            StockQuantity: 42,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: true,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics", "electronics/audio"],
            Images:
            [
                new("/images/catalog/products/wireless-anc-headphones-side.jpg", "Side profile of matte black wireless ANC headphones"),
                new("/images/catalog/products/wireless-anc-headphones-front.jpg", "Front view showing plush memory foam earcups", IsFeatured: true),
                new("/images/catalog/products/wireless-anc-headphones-folded.jpg", "Folded headphones inside compact travel case"),
            ]
        ),
        new(
            Sku: "ELC-AUD-0002",
            Name: "Studio Reference Earbuds",
            Description: "Balanced armature in-ear monitors engineered for accurate studio playback and commuting.",
            SeoMetadata: new SeoMetadata(
                "studio-reference-earbuds",
                "Studio Reference Earbuds | EStore",
                "Precision in-ear monitors with neutral tuning and passive isolation.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 179.00m, null),
            StockQuantity: 0, // Out of stock test case
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics/audio"],
            Images:
            [
                new("/images/catalog/products/studio-reference-earbuds-1.jpg", "Studio reference earbuds in charging case"),
                new("/images/catalog/products/studio-reference-earbuds-2.jpg", "Close-up of interchangeable silicone ear tips"),
            ]
        ),
        new(
            Sku: "ELC-AUD-0003",
            Name: "Portable Bluetooth Speaker Gen 2",
            Description: "IP67 water-resistant compact speaker with 360-degree sound and stereo pairing.",
            SeoMetadata: new SeoMetadata(
                "portable-bluetooth-speaker-gen-2",
                "Portable Bluetooth Speaker Gen 2 | EStore",
                "Rugged IP67 portable speaker with crisp 360-degree audio.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 129.00m, null),
            StockQuantity: 60,
            VisibilityStatus: ProductVisibilityStatus.Scheduled,
            PublishOffset: Duration.FromDays(7),
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics", "electronics/audio"],
            Images:
            [
                new("/images/catalog/products/portable-speaker-gen2-1.jpg", "Compact slate gray Bluetooth speaker"),
            ]
        ),
        new(
            Sku: "ELC-AUD-0004",
            Name: "USB Condenser Microphone",
            Description: "Cardioid desk microphone with hardware mute button and zero-latency headphone monitoring.",
            SeoMetadata: new SeoMetadata(
                "usb-condenser-microphone",
                "USB Condenser Microphone | EStore",
                "Broadcast-ready cardioid USB microphone for calls, streaming, and podcasts.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 139.00m, 119.00m),
            StockQuantity: 28,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: true,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics/audio", "home-living/desk-setup"],
            Images:
            [
                new("/images/catalog/products/usb-condenser-mic-1.jpg", "USB condenser microphone mounted on desktop stand"),
                new("/images/catalog/products/usb-condenser-mic-2.jpg", "Microphone mute dial and USB-C port detail"),
            ]
        ),
        new(
            Sku: "ELC-AUD-0005",
            Name: "Replacement Ear Cushions",
            Description: "Memory foam protein-leather earpad pair compatible with Wireless ANC Headphones.",
            SeoMetadata: new SeoMetadata(
                "replacement-ear-cushions",
                "Replacement Ear Cushions | EStore",
                "Soft memory foam replacement earpads for extended listening comfort.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 34.99m, null),
            StockQuantity: 95,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics/audio", "electronics/accessories"],
            Images:
            [
                new("/images/catalog/products/replacement-ear-cushions-1.jpg", "Pair of black memory foam replacement ear cushions"),
            ]
        ),

        // Electronics / Accessories
        new(
            Sku: "ELC-ACC-0001",
            Name: "Extended Care Plan (2 Years)",
            Description: "Two-year accidental damage and battery replacement protection for eligible audio hardware.",
            SeoMetadata: new SeoMetadata(
                "extended-care-plan-2-years",
                "Extended Care Plan (2 Years) | EStore",
                "Two years of accidental damage coverage and rapid replacement support.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 49.00m, null),
            StockQuantity: null, // Unlimited stock test case
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: false,
            CategorySlugs: ["electronics/accessories"],
            Images:
            [
                new("/images/catalog/products/extended-care-plan-1.jpg", "Extended care protection badge illustration"),
            ]
        ),
        new(
            Sku: "ELC-ACC-0002",
            Name: "Braided USB-C Cable 2m",
            Description: "Nylon-braided 100W PD charging and data cable with reinforced aluminum connectors.",
            SeoMetadata: new SeoMetadata(
                "braided-usb-c-cable-2m",
                "Braided USB-C Cable 2m | EStore",
                "Durable 2-meter braided USB-C cable supporting 100W fast charging.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 19.99m, null),
            StockQuantity: 210,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics/accessories"],
            Images:
            [
                new("/images/catalog/products/braided-usbc-cable-1.jpg", "Coiled 2-meter charcoal braided USB-C cable"),
            ]
        ),
        new(
            Sku: "ELC-ACC-0003",
            Name: "GaN 65W Wall Charger",
            Description: "Compact dual USB-C and USB-A gallium nitride charger with foldable prongs.",
            SeoMetadata: new SeoMetadata(
                "gan-65w-wall-charger",
                "GaN 65W Wall Charger | EStore",
                "Pocket-sized 65W GaN fast charger for laptops, tablets, and phones.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 54.00m, 44.00m),
            StockQuantity: 85,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: true,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics", "electronics/accessories"],
            Images:
            [
                new("/images/catalog/products/gan-65w-charger-1.jpg", "Compact matte white 65W GaN wall charger"),
            ]
        ),
        new(
            Sku: "ELC-ACC-0004",
            Name: "Hard-Shell Travel Case",
            Description: "Water-resistant EVA shell case with mesh pockets for cables, earbuds, and chargers.",
            SeoMetadata: new SeoMetadata(
                "hard-shell-travel-case",
                "Hard-Shell Travel Case | EStore",
                "Protective organizer case for headphones, earbuds, and charging accessories.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 29.00m, null),
            StockQuantity: 64,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["electronics/accessories"],
            Images:
            [
                new("/images/catalog/products/hard-shell-travel-case-1.jpg", "Open EVA travel case showing mesh compartments"),
            ]
        ),
        new(
            Sku: "ELC-ACC-0009",
            Name: "Legacy Micro-USB Cable",
            Description: "Discontinued Micro-USB charging cable retained to exercise disabled product filtering.",
            SeoMetadata: new SeoMetadata(
                "legacy-micro-usb-cable",
                "Legacy Micro-USB Cable | EStore",
                "Discontinued Micro-USB cable.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 9.99m, null),
            StockQuantity: 0,
            VisibilityStatus: ProductVisibilityStatus.Hidden,
            PublishOffset: null,
            Enabled: false,
            Featured: false,
            RelatedProductsEnabled: false,
            CategorySlugs: ["electronics/accessories", "seasonal-clearance"],
            Images: []
        ),

        // Home & Living / Lighting
        new(
            Sku: "HOM-LGT-0001",
            Name: "Warm LED Desk Lamp",
            Description: "Articulating anodized aluminum lamp with stepless dimming and 2700K–5000K color tuning.",
            SeoMetadata: new SeoMetadata(
                "warm-led-desk-lamp",
                "Warm LED Desk Lamp | EStore",
                "Adjustable LED desk lamp with stepless dimming and warm-to-cool tuning.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 89.00m, 74.00m),
            StockQuantity: 36,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: true,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living", "home-living/lighting", "home-living/desk-setup"],
            Images:
            [
                new("/images/catalog/products/warm-led-desk-lamp-1.jpg", "Aluminum LED desk lamp angled over a notebook"),
                new("/images/catalog/products/warm-led-desk-lamp-2.jpg", "Touch dimming dial on lamp base"),
            ]
        ),
        new(
            Sku: "HOM-LGT-0002",
            Name: "Smart Ambient Floor Lamp",
            Description: "Minimalist corner floor lamp with app-free rotary dimmer and indirect warm wash lighting.",
            SeoMetadata: new SeoMetadata(
                "smart-ambient-floor-lamp",
                "Smart Ambient Floor Lamp | EStore",
                "Indirect warm wash floor lamp for living rooms and reading corners.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 159.00m, null),
            StockQuantity: 19,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living", "home-living/lighting"],
            Images:
            [
                new("/images/catalog/products/smart-ambient-floor-lamp-1.jpg", "Slim floor lamp casting warm light against a wall"),
            ]
        ),
        new(
            Sku: "HOM-LGT-0003",
            Name: "Monitor Light Bar",
            Description: "Asymmetric optics screen bar that illuminates your desk without creating display glare.",
            SeoMetadata: new SeoMetadata(
                "monitor-light-bar",
                "Monitor Light Bar | EStore",
                "Glare-free LED monitor light bar with wireless desktop puck controller.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 109.00m, null),
            StockQuantity: 44,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living/lighting", "home-living/desk-setup"],
            Images:
            [
                new("/images/catalog/products/monitor-light-bar-1.jpg", "LED light bar mounted atop an ultrawide monitor"),
            ]
        ),
        new(
            Sku: "HOM-LGT-0004",
            Name: "Edison LED Bulb Pack",
            Description: "Four-pack of dimmable warm filament LED bulbs (2700K, E26 base, 800 lumens).",
            SeoMetadata: new SeoMetadata(
                "edison-led-bulb-pack",
                "Edison LED Bulb Pack (4-Pack) | EStore",
                "Warm dimmable filament LED bulbs with classic Edison glass styling.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 24.99m, null),
            StockQuantity: 120,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: false,
            CategorySlugs: ["home-living/lighting"],
            Images:
            [
                new("/images/catalog/products/edison-led-bulb-pack-1.jpg", "Set of four warm filament Edison LED bulbs"),
            ]
        ),

        // Home & Living / Desk Setup
        new(
            Sku: "HOM-DSK-0001",
            Name: "Ergonomic Wrist Rest",
            Description: "High-density memory foam keyboard wrist rest wrapped in breathable knitted fabric.",
            SeoMetadata: new SeoMetadata(
                "ergonomic-wrist-rest",
                "Ergonomic Wrist Rest | EStore",
                "Breathable memory foam wrist rest for all-day typing comfort.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 28.00m, null),
            StockQuantity: null,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living/desk-setup"],
            Images:
            [
                new("/images/catalog/products/ergonomic-wrist-rest-1.jpg", "Charcoal ergonomic wrist rest next to a mechanical keyboard"),
            ]
        ),
        new(
            Sku: "HOM-DSK-0002",
            Name: "Walnut Monitor Stand",
            Description: "Solid American walnut shelf riser with brushed steel legs and hidden cable pass-through.",
            SeoMetadata: new SeoMetadata(
                "walnut-monitor-stand",
                "Walnut Monitor Stand | EStore",
                "Solid walnut monitor riser to improve posture and declutter your desk.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 149.00m, 129.00m),
            StockQuantity: 22,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: true,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living", "home-living/desk-setup"],
            Images:
            [
                new("/images/catalog/products/walnut-monitor-stand-1.jpg", "Walnut monitor stand with keyboard tucked underneath"),
                new("/images/catalog/products/walnut-monitor-stand-2.jpg", "Close-up of natural walnut grain and chamfered edge"),
            ]
        ),
        new(
            Sku: "HOM-DSK-0003",
            Name: "Wool Felt Desk Mat",
            Description: "Merino wool blend desk pad (900x400mm) with natural cork anti-slip backing.",
            SeoMetadata: new SeoMetadata(
                "wool-felt-desk-mat",
                "Wool Felt Desk Mat | EStore",
                "Soft merino wool blend desk mat with anti-slip cork backing.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 59.00m, null),
            StockQuantity: 53,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living/desk-setup"],
            Images:
            [
                new("/images/catalog/products/wool-felt-desk-mat-1.jpg", "Heather gray wool felt desk mat on a light oak desk"),
            ]
        ),
        new(
            Sku: "HOM-DSK-0004",
            Name: "Aluminum Laptop Riser",
            Description: "Ventilated single-piece aluminum laptop stand compatible with 13 to 16 inch laptops.",
            SeoMetadata: new SeoMetadata(
                "aluminum-laptop-riser",
                "Aluminum Laptop Riser | EStore",
                "Elevated aluminum laptop stand for ergonomic viewing height and cooling.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 64.00m, null),
            StockQuantity: 48,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["home-living/desk-setup", "electronics/accessories"],
            Images:
            [
                new("/images/catalog/products/aluminum-laptop-riser-1.jpg", "Anodized silver aluminum laptop riser side view"),
            ]
        ),

        // Apparel / Outerwear
        new(
            Sku: "APP-OUT-0001",
            Name: "Weatherproof Shell Jacket",
            Description: "3-layer breathable waterproof shell with taped seams and adjustable storm hood.",
            SeoMetadata: new SeoMetadata(
                "weatherproof-shell-jacket",
                "Weatherproof Shell Jacket | EStore",
                "Lightweight 3-layer waterproof shell engineered for rain and wind.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 240.00m, 199.00m),
            StockQuantity: 31,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: true,
            RelatedProductsEnabled: true,
            CategorySlugs: ["apparel", "apparel/outerwear"],
            Images:
            [
                new("/images/catalog/products/weatherproof-shell-jacket-1.jpg", "Deep olive weatherproof shell jacket front view"),
                new("/images/catalog/products/weatherproof-shell-jacket-2.jpg", "Taped waterproof zipper and hood adjustment detail"),
            ]
        ),
        new(
            Sku: "APP-OUT-0002",
            Name: "Merino Fleece Pullover",
            Description: "Midweight recycled fleece and merino wool blend quarter-zip built for layering.",
            SeoMetadata: new SeoMetadata(
                "merino-fleece-pullover",
                "Merino Fleece Pullover | EStore",
                "Warm breathable merino-blend fleece pullover for cool mornings.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 135.00m, null),
            StockQuantity: 47,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["apparel/outerwear"],
            Images:
            [
                new("/images/catalog/products/merino-fleece-pullover-1.jpg", "Navy merino fleece pullover folded neatly"),
            ]
        ),
        new(
            Sku: "APP-OUT-0003",
            Name: "Insulated Commuter Parka",
            Description: "Windproof knee-length parka with recycled synthetic insulation and magnetic storm flap.",
            SeoMetadata: new SeoMetadata(
                "insulated-commuter-parka",
                "Insulated Commuter Parka | EStore",
                "Cold-weather commuter parka with lightweight synthetic insulation.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 310.00m, null),
            StockQuantity: 15,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["apparel", "apparel/outerwear"],
            Images:
            [
                new("/images/catalog/products/insulated-commuter-parka-1.jpg", "Charcoal insulated commuter parka full view"),
            ]
        ),
        new(
            Sku: "APP-OUT-0004",
            Name: "Packable Windbreaker",
            Description: "Ultralight wind-resistant jacket that packs into its own zippered chest pocket.",
            SeoMetadata: new SeoMetadata(
                "packable-windbreaker",
                "Packable Windbreaker | EStore",
                "Pocket-sized windbreaker built for unpredictable weather and travel.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 95.00m, 79.00m),
            StockQuantity: 62,
            VisibilityStatus: ProductVisibilityStatus.Published,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["apparel/outerwear"],
            Images:
            [
                new("/images/catalog/products/packable-windbreaker-1.jpg", "Sand-colored packable windbreaker"),
            ]
        ),

        // Apparel / Footwear (non-published test cases)
        new(
            Sku: "APP-FTW-0001",
            Name: "Canvas Low-Top Sneakers",
            Description: "Heavyweight organic cotton canvas sneakers with vulcanized rubber sole.",
            SeoMetadata: new SeoMetadata(
                "canvas-low-top-sneakers",
                "Canvas Low-Top Sneakers | EStore",
                "Everyday organic canvas low-top sneakers.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 85.00m, null),
            StockQuantity: 40,
            VisibilityStatus: ProductVisibilityStatus.Hidden,
            PublishOffset: null,
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["apparel/footwear"],
            Images:
            [
                new("/images/catalog/products/canvas-low-top-sneakers-1.jpg", "Off-white canvas low-top sneakers side profile"),
            ]
        ),
        new(
            Sku: "APP-FTW-0002",
            Name: "All-Weather Chelsea Boots",
            Description: "Seam-sealed matte rubber Chelsea boots with cushioned wool-lined footbed.",
            SeoMetadata: new SeoMetadata(
                "all-weather-chelsea-boots",
                "All-Weather Chelsea Boots | EStore",
                "Waterproof Chelsea boots designed for rainy city commutes.",
                null
            ),
            Pricing: new ProductPricing(DefaultCurrency, 145.00m, null),
            StockQuantity: 25,
            VisibilityStatus: ProductVisibilityStatus.Scheduled,
            PublishOffset: Duration.FromDays(14),
            Enabled: true,
            Featured: false,
            RelatedProductsEnabled: true,
            CategorySlugs: ["apparel", "apparel/footwear"],
            Images:
            [
                new("/images/catalog/products/chelsea-boots-1.jpg", "Matte black waterproof Chelsea boots"),
            ]
        ),
    ];

    public static readonly IReadOnlyList<RelatedProductSeed> RelatedProducts =
    [
        // Headphones ecosystem
        new("ELC-AUD-0001", "ELC-AUD-0002", ProductRelationshipType.Similar),
        new("ELC-AUD-0001", "ELC-AUD-0005", ProductRelationshipType.Replacement),
        new("ELC-AUD-0001", "ELC-ACC-0004", ProductRelationshipType.Accessory),
        new("ELC-AUD-0001", "ELC-ACC-0001", ProductRelationshipType.Bundle),

        // Charging & audio accessories
        new("ELC-ACC-0003", "ELC-ACC-0002", ProductRelationshipType.Bundle),
        new("ELC-AUD-0004", "ELC-ACC-0002", ProductRelationshipType.Accessory),

        // Desk setup & lighting ecosystem
        new("HOM-DSK-0002", "HOM-DSK-0003", ProductRelationshipType.Bundle),
        new("HOM-DSK-0002", "HOM-DSK-0001", ProductRelationshipType.Accessory),
        new("HOM-DSK-0002", "HOM-DSK-0004", ProductRelationshipType.Similar),
        new("HOM-LGT-0001", "HOM-LGT-0003", ProductRelationshipType.Similar),
        new("HOM-LGT-0001", "HOM-LGT-0004", ProductRelationshipType.Replacement),

        // Apparel layering & footwear
        new("APP-OUT-0001", "APP-OUT-0002", ProductRelationshipType.Bundle),
        new("APP-OUT-0001", "APP-OUT-0004", ProductRelationshipType.Similar),
        new("APP-OUT-0001", "APP-OUT-0003", ProductRelationshipType.Similar),
        new("APP-OUT-0001", "APP-FTW-0002", ProductRelationshipType.Accessory),
    ];
}
