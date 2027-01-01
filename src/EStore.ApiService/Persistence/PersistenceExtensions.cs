using EStore.ApiService.Persistence.Interceptors;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EStore.ApiService.Persistence;

public static class PersistenceExtensions
{
    extension(IHostApplicationBuilder builder)
    {
        /// <summary>
        /// Adds the persistence layer (database) configurations and 
        /// services to the application dependency injection container.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// if the database connection string is not found.
        /// </exception>
        public void AddPersistence()
        {
            string connectionString = builder.Configuration
                .GetConnectionString(DbConstants.ConnectionName) ??
                throw new InvalidOperationException(
                    $"Connection string '{DbConstants.ConnectionName}' not found."
                );

            builder.Services.AddAuditableSaveInterceptor();
            builder.AddApplicationDbContext(connectionString);
        }

        /// <summary>
        /// Adds the application database context to the dependency injection container.
        /// </summary>
        /// <param name="connectionString">The database connection string.</param>
        public void AddApplicationDbContext(string connectionString)
        {
            builder.Services.ConfigureDbContext<AppDbContext>((serviceProvider, options) =>
                options.AddInterceptors(
                    serviceProvider.GetRequiredService<AuditableEntitySaveInterceptor>()
                )
            );

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    connectionString,
                    npgsql => npgsql.MigrationsHistoryTable(DbConstants.MigrationHistoryTableName)
                        .SetPostgresVersion(18, 0)
                        .UseNodaTime()
                ).UseSnakeCaseNamingConvention()
            );

            builder.EnrichNpgsqlDbContext<AppDbContext>();
        }
    }

    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds the <see cref="AuditableEntitySaveInterceptor"/> to the dependency injection container.
        /// </summary>
        /// <returns></returns>
        public IServiceCollection AddAuditableSaveInterceptor()
        {
            services.TryAddSingleton(TimeProvider.System);
            services.TryAddScoped<AuditableEntitySaveInterceptor>();
            return services;
        }
    }
}
