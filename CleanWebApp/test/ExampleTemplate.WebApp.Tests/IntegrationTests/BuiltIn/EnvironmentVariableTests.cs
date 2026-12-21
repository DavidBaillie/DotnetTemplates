using ExampleTemplate.WebApp.Tests.Setup;
using Shouldly;

namespace ExampleTemplate.WebApp.Tests.IntegrationTests.BuiltIn;

/// <summary>
/// Validates environment variables supplied by the integration test run settings.
/// </summary>
public sealed class EnvironmentVariableTests
    : IntegrationTestBase
{
    /// <summary>
    /// Verifies that an environment variable from the integration run settings is available to tests.
    /// </summary>
    /// <param name="name">The environment variable name.</param>
    /// <param name="expectedValue">The expected environment variable value.</param>
    [TestCase("Database__Provider", "sqlite")]
#if includeAuth
    [TestCase("Authentication__WellKnownEndpoint", "https://something.ca")]
    [TestCase("Authentication__Issuer", "someone")]
#endif
#if requireApiKey
    [TestCase("ApiKey", "test-api-key-12345")]
#endif
    [TestCase("RateLimits__0__PolicyName", "global")]
    [TestCase("RateLimits__0__Enabled", "false")]
    [TestCase("RateLimits__0__PermitLimit", "100")]
    [TestCase("RateLimits__0__WindowSeconds", "1")]
    [TestCase("RateLimits__0__QueueLimit", "0")]
    public void GetEnvironmentVariable_RunSettingsVariable_ReturnsConfiguredValue(
        string name,
        string expectedValue)
    {
        // Act
        var actualValue = Environment.GetEnvironmentVariable(name);

        // Assert
        actualValue.ShouldBe(expectedValue, $"Environment variable '{name}' should be loaded from integration.runsettings.");
    }
}