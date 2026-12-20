using System;

namespace EStore.TestHelpers;

/// <summary>
/// Provides information about the test environment,
/// such as whether the tests are running in a Continuous Integration (CI) environment or locally.
/// </summary>
public static class TestEnvironment
{
    private const string CI = "CI";
    private const string EnvVar = "TEST_ENVIRONMENT";

    public static bool IsCI => Environment.GetEnvironmentVariable(EnvVar)
        ?.Equals(CI, StringComparison.OrdinalIgnoreCase) ?? false;
}
