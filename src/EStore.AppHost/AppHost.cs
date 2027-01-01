var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddConnectionString("db");

var migrationService = builder
    .AddDotnetProject("migrationservice", "../EStore.MigrationService/EStore.MigrationService.csproj")
    .WithReference(db)
    .WaitFor(db);

var apiService = builder
    .AddDotnetProject("apiservice", "../EStore.ApiService/EStore.ApiService.csproj")
    .WithHttpHealthCheck("/health", endpointName: "http")
    .WithReference(db)
    .WaitForCompletion(migrationService);

builder.AddDotnetProject("webfrontend", "../EStore.Web/EStore.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health", endpointName: "http")
    .WithReference(apiService)
    .WaitFor(apiService);

await builder.Build().RunAsync();
