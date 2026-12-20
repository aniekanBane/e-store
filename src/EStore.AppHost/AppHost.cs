var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddDotnetProject("apiservice", "../EStore.ApiService/EStore.ApiService.csproj")
    .WithHttpHealthCheck("/health", endpointName: "http");

builder.AddDotnetProject("webfrontend", "../EStore.Web/EStore.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health", endpointName: "http")
    .WithReference(apiService)
    .WaitFor(apiService);

await builder.Build().RunAsync();
