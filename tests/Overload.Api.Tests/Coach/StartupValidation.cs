using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Overload.Api.Coach;

namespace Overload.Api.Tests.Coach;

/// <summary>Runs the validation of the coach settings that .NET runs at startup, without starting the app.</summary>
/// <remarks>
/// When startup fails, WebApplicationFactory can throw ObjectDisposedException instead of the validation error.
/// </remarks>
internal static class StartupValidation
{
    /// <summary>Registers the coach with one setting and validates all its options.</summary>
    public static void Run(string settingName, string value)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [settingName] = value })
            .Build();

        using var provider = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddCoach()
            .BuildServiceProvider();

        provider.GetRequiredService<IStartupValidator>().Validate();
    }
}
