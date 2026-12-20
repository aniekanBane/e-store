using Aspire.Hosting;

using EStore.TestHelpers;

using Microsoft.Extensions.Logging;

namespace EStore.E2ETests;

/// <summary>
/// Represents a test fixture for end-to-end testing of the EStore application.
/// </summary>
public class AspireTestFixture : IAsyncLifetime
{
    private static readonly TimeSpan DefaultTimeout = TestEnvironment.IsCI
        ? TimeSpan.FromMinutes(5)
        : TimeSpan.FromSeconds(60);

    private DistributedApplication _app = null!;

    public HttpClient ApiClient { get; private set; } = null!;
    public HttpClient WebClient { get; private set; } = null!;

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return _app.DisposeAsync();
    }

    public async ValueTask InitializeAsync()
    {
        var cts = new CancellationTokenSource(DefaultTimeout);
        try
        {
            var appHost = await DistributedApplicationTestingBuilder
                .CreateAsync<Projects.EStore_AppHost>(cts.Token);

            appHost.Services.AddLogging(logging =>
            {
                logging.SetMinimumLevel(LogLevel.Debug);
                logging.AddFilter(appHost.Environment.ApplicationName, LogLevel.Debug);
                logging.AddFilter("Aspire.", LogLevel.Debug);
            });
            appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
            {
                clientBuilder.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = static (request, _, _, errors) =>
                        errors == System.Net.Security.SslPolicyErrors.None
                        || request.RequestUri?.IsLoopback == true,
                });
                clientBuilder.AddStandardResilienceHandler();
            });

            _app = await appHost.BuildAsync(cts.Token).WaitAsync(cts.Token);
            await _app.StartAsync(cts.Token).WaitAsync(cts.Token);

            ApiClient = _app.CreateHttpClient("apiservice");
            await _app.ResourceNotifications.WaitForResourceHealthyAsync("apiservice", cts.Token)
                .WaitAsync(cts.Token);

            WebClient = _app.CreateHttpClient("webfrontend");
            await _app.ResourceNotifications.WaitForResourceHealthyAsync("webfrontend", cts.Token)
                .WaitAsync(cts.Token);
        }
        finally
        {
            cts.Dispose();
        }
    }
}
