using Docker.DotNet;

using EStore.TestHelpers;

namespace EStore.IntegrationTests;

public sealed class DockerTests
{
    [Fact(Skip = "Not need during CI workflow",
        SkipWhen = nameof(TestEnvironment.IsCI),
        SkipType = typeof(TestEnvironment))]
    public async Task DockerShouldBeRunning()
    {
        // Arrange
        using var dockerClient = new DockerClientBuilder().Build();

        // Act & Assert
        await dockerClient.System.PingAsync(TestContext.Current.CancellationToken);
    }
}
