using EStore.ApiService.Persistence;
using EStore.Common.Security;
using EStore.MigrationService;
using EStore.MigrationService.Seeding;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services
    .AddHostedService<Worker>()
    .AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(Worker.ActivitySourceName));

builder.AddPersistence();

if (!builder.Environment.IsProduction())
{
    builder.Services.AddScoped<IDbContextSeeder, CatalogDataSeeder>();
}

builder.Services.AddSingleton<ICurrentUserContext, MigrationUserContext>();

var host = builder.Build();

host.Run();
