using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Overload.Api.Coach;
using Overload.Api.Coach.Search;
using Overload.Api.Tests.Coach.Search;

namespace Overload.Api.Tests.Coach;

/// <summary>Runs the whole API with a fake embedder, a fake model and the real studies, so no API key is needed.</summary>
/// <remarks>
/// The search always returns "weekly-sets" and "training-frequency" before the other studies.
/// The keys are blank, so a service that was not replaced by a fake fails instead of making a paid call.
/// </remarks>
public sealed class CoachApiFactory : WebApplicationFactory<Program>
{
    private static readonly float[] Close = [1, 0];
    private static readonly float[] Far = [0, 1];

    /// <summary>Records every text the app embeds. Tests that share this factory also share the record.</summary>
    internal FakeTextEmbedder Embedder { get; } = new(new Dictionary<string, float[]>
    {
        // Search texts, one phrase for each status that has something to explain.
        ["Strength stopped improving"] = Close,
        ["Strength is improving"] = Close,

        // Studies, found by a phrase of their title.
        ["The Effect of Weekly Set Volume"] = Close,
        ["Weekly Training Frequency Effects"] = Close,
        ["one-week deload period"] = Far,
        ["Progressive overload without progressing load"] = Far,
        ["Reliability of the One-Repetition Maximum"] = Far
    });

    /// <summary>Records every call to the model. Set its insights or make it fail before sending a request.</summary>
    internal FakeCoachModel Model { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("OpenAI:ApiKey", "");
        builder.UseSetting("Anthropic:ApiKey", "");

        builder.ConfigureTestServices(services =>
        {
            services.Replace(ServiceDescriptor.Singleton<ITextEmbedder>(Embedder));
            services.Replace(ServiceDescriptor.Singleton<ICoachModel>(Model));
        });
    }
}
