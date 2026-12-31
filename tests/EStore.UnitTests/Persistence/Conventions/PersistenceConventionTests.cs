using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Shared;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.ApiService.Domain.Shared.ValueObjects;
using EStore.ApiService.Persistence.Conventions;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

using NodaTime;

namespace EStore.UnitTests.Persistence.Conventions;

public sealed class PersistenceConventionTests
{
    private const string ConnectionString =
        "Host=localhost;Database=estore_model_tests;Username=unused;Password=unused";

    [Fact]
    public void CurrencyConvention_ConfiguresDirectNullableAndNestedCurrencyProperties()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<CurrencyConventionEntity>(context);
        var table = StoreObjectIdentifier.Table(entityType.GetTableName()!, entityType.GetSchema());
        var currencyProperties = new[]
        {
            entityType.GetProperty(nameof(CurrencyConventionEntity.Currency)),
            entityType.GetProperty(nameof(CurrencyConventionEntity.OptionalCurrency)),
            entityType.FindComplexProperty(nameof(CurrencyConventionEntity.Price))!
                .ComplexType.GetProperty(nameof(MonetaryAmount.Currency)),
        };

        foreach (var property in currencyProperties)
        {
            Assert.Equal(3, property.GetMaxLength());
            Assert.True(property.IsFixedLength());

            var columnName = property.GetColumnName(table)!;
            var constraint = Assert.Single(
                entityType.GetCheckConstraints(),
                check => check.Name == $"ck_{table.Name}_{columnName}");

            Assert.Equal(
                $"{columnName} IN ('EUR', 'USD', 'GBP', 'NGN', 'CHF', 'JPY')",
                constraint.Sql);
        }

        Assert.True(currencyProperties[1].IsNullable);
        Assert.Null(entityType.GetProperty(nameof(CurrencyConventionEntity.Name)).GetMaxLength());
    }

    [Fact]
    public void CurrencyConvention_RecursesThroughNestedComplexProperties()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<NestedConventionEntity>(context);
        var nestedCurrency = entityType
            .FindComplexProperty(nameof(NestedConventionEntity.Details))!
            .ComplexType
            .FindComplexProperty(nameof(NestedConventionDetails.Price))!
            .ComplexType
            .GetProperty(nameof(MonetaryAmount.Currency));
        var table = StoreObjectIdentifier.Table(entityType.GetTableName()!, entityType.GetSchema());
        var columnName = nestedCurrency.GetColumnName(table)!;
        var constraint = Assert.Single(
            entityType.GetCheckConstraints(),
            check => check.Name == $"ck_{table.Name}_{columnName}");

        Assert.Equal(3, nestedCurrency.GetMaxLength());
        Assert.True(nestedCurrency.IsFixedLength());
        Assert.Equal(
            $"{columnName} IN ('EUR', 'USD', 'GBP', 'NGN', 'CHF', 'JPY')",
            constraint.Sql);
    }

    [Fact]
    public void CurrencyPreConvention_OverridesGenericEnumMaxLength()
    {
        using var context = new CurrencyPreConventionTestDbContext(
            new DbContextOptionsBuilder<CurrencyPreConventionTestDbContext>()
                .UseNpgsql(ConnectionString)
                .Options);
        var entityType = GetDesignTimeEntityType<CurrencyPreConventionTestEntity>(context);
        var currency = entityType.GetProperty(nameof(CurrencyPreConventionTestEntity.Currency));

        Assert.Equal(3, currency.GetMaxLength());
        Assert.True(currency.IsFixedLength());
    }

    [Fact]
    public void MonetaryAmountConvention_ConfiguresPrecisionAndScale()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<MonetaryAmountConventionEntity>(context);
        var amountProperty = entityType
            .FindComplexProperty(nameof(MonetaryAmountConventionEntity.Price))!
            .ComplexType.GetProperty(nameof(MonetaryAmount.Amount));

        Assert.Equal(MonetaryAmount.Precision, amountProperty.GetPrecision());
        Assert.Equal(MonetaryAmount.Scale, amountProperty.GetScale());
    }

    [Fact]
    public void MonetaryAmountConvention_RecursesThroughNestedComplexProperties()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<NestedConventionEntity>(context);
        var amountProperty = entityType
            .FindComplexProperty(nameof(NestedConventionEntity.Details))!
            .ComplexType
            .FindComplexProperty(nameof(NestedConventionDetails.Price))!
            .ComplexType
            .GetProperty(nameof(MonetaryAmount.Amount));

        Assert.Equal(MonetaryAmount.Precision, amountProperty.GetPrecision());
        Assert.Equal(MonetaryAmount.Scale, amountProperty.GetScale());
    }

    [Fact]
    public void SeoMetadataConvention_ConfiguresLengthsRequiredSlugAndPatternConstraint()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<SeoMetadataConventionEntity>(context);
        var seoMetadata = entityType
            .FindComplexProperty(nameof(SeoMetadataConventionEntity.SeoMetadata))!
            .ComplexType;
        var slug = seoMetadata.GetProperty(nameof(SeoMetadata.Slug));
        var table = StoreObjectIdentifier.Table(entityType.GetTableName()!, entityType.GetSchema());
        var slugColumn = slug.GetColumnName(table)!;
        var constraint = Assert.Single(
            entityType.GetCheckConstraints(),
            check => check.Name == $"ck_{table.Name}_{slugColumn}_pattern");

        Assert.False(slug.IsNullable);
        Assert.Equal(SeoMetadata.SlugMaxLength, slug.GetMaxLength());
        Assert.Equal(SeoMetadata.TitleMaxLength,
            seoMetadata.GetProperty(nameof(SeoMetadata.Title)).GetMaxLength());
        Assert.Equal(SeoMetadata.DescriptionMaxLength,
            seoMetadata.GetProperty(nameof(SeoMetadata.Description)).GetMaxLength());
        Assert.Equal(SeoMetadata.SocialImageLocationMaxLength,
            seoMetadata.GetProperty(nameof(SeoMetadata.SocialImageLocation)).GetMaxLength());
        Assert.Equal($"{slugColumn} ~ '{SeoMetadata.SlugRegexPattern}'", constraint.Sql);
    }

    [Fact]
    public void SeoMetadataConvention_RecursesThroughNestedComplexProperties()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<NestedConventionEntity>(context);
        var seoMetadata = entityType
            .FindComplexProperty(nameof(NestedConventionEntity.Details))!
            .ComplexType
            .FindComplexProperty(nameof(NestedConventionDetails.SeoMetadata))!
            .ComplexType;
        var slug = seoMetadata.GetProperty(nameof(SeoMetadata.Slug));
        var table = StoreObjectIdentifier.Table(entityType.GetTableName()!, entityType.GetSchema());
        var slugColumn = slug.GetColumnName(table)!;
        var constraint = Assert.Single(
            entityType.GetCheckConstraints(),
            check => check.Name == $"ck_{table.Name}_{slugColumn}_pattern");

        Assert.False(slug.IsNullable);
        Assert.Equal(SeoMetadata.SlugMaxLength, slug.GetMaxLength());
        Assert.Equal($"{slugColumn} ~ '{SeoMetadata.SlugRegexPattern}'", constraint.Sql);
    }

    [Fact]
    public void AuditableEntityConvention_ConfiguresPropertiesIndexAndOrderingConstraint()
    {
        using var context = CreateConventionTestContext();
        var entityType = GetDesignTimeEntityType<AuditableConventionEntity>(context);
        var createdAt = entityType.GetProperty(nameof(IAuditableEntity.CreatedAt));
        var createdBy = entityType.GetProperty(nameof(IAuditableEntity.CreatedBy));
        var lastModifiedAt = entityType.GetProperty(nameof(IAuditableEntity.LastModifiedAt));
        var lastModifiedBy = entityType.GetProperty(nameof(IAuditableEntity.LastModifiedBy));
        var table = StoreObjectIdentifier.Table(entityType.GetTableName()!, entityType.GetSchema());
        var createdAtColumn = createdAt.GetColumnName(table)!;
        var lastModifiedAtColumn = lastModifiedAt.GetColumnName(table)!;
        var constraint = Assert.Single(
            entityType.GetCheckConstraints(),
            check => check.Name ==
                $"ck_{table.Name}_audit_order");

        Assert.False(createdAt.IsNullable);
        Assert.Equal("The timestamp (UTC) when the entry was created.", createdAt.GetComment());
        Assert.False(lastModifiedAt.IsNullable);
        Assert.Equal(
            "The timestamp (UTC) when the entry was last modified.",
            lastModifiedAt.GetComment());
        Assert.False(createdBy.IsNullable);
        Assert.Equal(256, createdBy.GetMaxLength());
        Assert.Equal("The identifier of the user who created the entry.", createdBy.GetComment());
        Assert.False(lastModifiedBy.IsNullable);
        Assert.Equal(256, lastModifiedBy.GetMaxLength());
        Assert.Equal(
            "The identifier of the user who last modified the entry.",
            lastModifiedBy.GetComment());
        Assert.Contains(
            entityType.GetIndexes(),
            index => index.Properties.SequenceEqual([createdAt]));
        Assert.Equal($"{lastModifiedAtColumn} >= {createdAtColumn}", constraint.Sql);

        var nonAuditableEntity = GetDesignTimeEntityType<NonAuditableEntity>(context);
        Assert.Empty(nonAuditableEntity.GetCheckConstraints());
        Assert.Empty(nonAuditableEntity.GetIndexes());
    }

    private static ConventionTestDbContext CreateConventionTestContext() =>
        new(new DbContextOptionsBuilder<ConventionTestDbContext>()
            .UseNpgsql(ConnectionString, options => options.UseNodaTime())
            .Options);

    private static IEntityType GetDesignTimeEntityType<TEntity>(DbContext context) =>
        context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(TEntity))!;
}

public sealed class ConventionTestDbContext(
    DbContextOptions<ConventionTestDbContext> options) : DbContext(options)
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<Enum>().HaveConversion<string>();
        configurationBuilder.ComplexProperties<MonetaryAmount>();
        configurationBuilder.ComplexProperties<SeoMetadata>();
        configurationBuilder.ComplexProperties<NestedConventionDetails>();

        configurationBuilder.Conventions.Add(_ => new MonetaryAmountPropertyConvention());
        configurationBuilder.Conventions.Add(_ => new SeoMetadataPropertyConvention());
        configurationBuilder.Conventions.Add(_ => new AuditableEntityConvention());
        configurationBuilder.Conventions.Add(_ => new CurrencyPropertyConvention());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyConventionEntity>().ToTable("currency_convention_entity");
        modelBuilder.Entity<MonetaryAmountConventionEntity>()
            .ToTable("monetary_amount_convention_entity");
        modelBuilder.Entity<SeoMetadataConventionEntity>()
            .ToTable("seo_metadata_convention_entity");
        modelBuilder.Entity<AuditableConventionEntity>().ToTable("auditable_convention_entity");
        modelBuilder.Entity<NonAuditableEntity>().ToTable("non_auditable_entity");
        modelBuilder.Entity<NestedConventionEntity>().ToTable("nested_convention_entity");
    }
}

public sealed class CurrencyPreConventionTestDbContext(
    DbContextOptions<CurrencyPreConventionTestDbContext> options) : DbContext(options)
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<Currency>().HaveMaxLength(3).AreFixedLength();
        configurationBuilder.Conventions.Add(_ => new CurrencyPropertyConvention());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<CurrencyPreConventionTestEntity>().ToTable("currency_preconvention");
}

public sealed class CurrencyPreConventionTestEntity
{
    public Guid Id { get; set; }

    public Currency Currency { get; set; }
}

public sealed class CurrencyConventionEntity
{
    public Guid Id { get; set; }

    public Currency Currency { get; set; }

    public Currency? OptionalCurrency { get; set; }

    public MonetaryAmount Price { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
}

public sealed class MonetaryAmountConventionEntity
{
    public Guid Id { get; set; }

    public MonetaryAmount Price { get; set; } = null!;
}

public sealed class SeoMetadataConventionEntity
{
    public Guid Id { get; set; }

    public SeoMetadata SeoMetadata { get; set; } = null!;
}

public sealed class AuditableConventionEntity : IAuditableEntity
{
    public Guid Id { get; set; }

    public uint Version { get; set; }

    public Instant LastModifiedAt { get; set; }

    public string LastModifiedBy { get; set; } = string.Empty;

    public Instant CreatedAt { get; set; }

    public string CreatedBy { get; set; } = string.Empty;
}

public sealed class NonAuditableEntity
{
    public Guid Id { get; set; }
}

public sealed class NestedConventionEntity
{
    public Guid Id { get; set; }

    public NestedConventionDetails Details { get; set; } = null!;
}

public sealed class NestedConventionDetails
{
    public MonetaryAmount Price { get; set; } = null!;

    public SeoMetadata SeoMetadata { get; set; } = null!;
}
