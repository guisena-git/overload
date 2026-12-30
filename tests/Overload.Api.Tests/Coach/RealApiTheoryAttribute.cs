namespace Overload.Api.Tests.Coach;

/// <summary>A theory that calls the real AI APIs. It is skipped unless OVERLOAD_REAL_API is set to 1.</summary>
/// <remarks>
/// It also needs the "OpenAI:ApiKey" setting, and "Anthropic:ApiKey" if the test calls Claude (see README.md).
/// A missing key fails the test with a message that names the setting.
/// </remarks>
public sealed class RealApiTheoryAttribute : TheoryAttribute
{
    private const string VariableName = "OVERLOAD_REAL_API";

    public RealApiTheoryAttribute()
    {
        if (Environment.GetEnvironmentVariable(VariableName) != "1")
        {
            Skip = $"Calls the real AI APIs. Set {VariableName}=1 to run it.";
        }
    }
}
