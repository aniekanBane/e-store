using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.ApiService.Domain.Shared.ValueObjects;
using EStore.ApiService.Persistence.Conventions;
using EStore.ApiService.Persistence.Converters;

using Microsoft.EntityFrameworkCore;

namespace EStore.ApiService.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public const string Schema = "app";

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.RegisterAllInVogenEfCoreConverter();

        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(32);
        configurationBuilder.Properties<Currency>().HaveMaxLength(3).AreFixedLength();
        configurationBuilder.ComplexProperties<MonetaryAmount>();
        configurationBuilder.ComplexProperties<SeoMetadata>();

        configurationBuilder.Conventions.Add(_ => new MonetaryAmountPropertyConvention());
        configurationBuilder.Conventions.Add(_ => new CurrencyPropertyConvention());
        configurationBuilder.Conventions.Add(_ => new AuditableEntityConvention());
        configurationBuilder.Conventions.Add(_ => new SeoMetadataPropertyConvention());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasCollation(
            schema: "public",
            name: DbConstants.IcuIgnoreCaseAccentCollationName,
            locale: "und-u-ks-level1",
            provider: "icu",
            deterministic: false
        );
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
