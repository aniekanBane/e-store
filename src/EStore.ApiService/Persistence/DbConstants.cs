namespace EStore.ApiService.Persistence;

/// <summary>
/// Contains constants related to the database configuration and usage.
/// </summary>
public static class DbConstants
{
    /// <summary>
    /// The name of the database connection string in the configuration.
    /// </summary>
    public const string ConnectionName = "db";

    /// <summary>
    /// The name of the ICU collation that is case-insensitive and accent-insensitive.
    /// </summary>
    public const string IcuIgnoreCaseAccentCollationName = "icu_ignore_case_accent_v1";

    /// <summary>
    /// The name of the table used by Entity Framework Core to track applied migrations.
    /// </summary>
    public const string MigrationHistoryTableName = "__ef_migrations_history__";
}
