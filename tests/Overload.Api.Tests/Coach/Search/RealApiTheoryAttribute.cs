namespace Overload.Api.Tests.Coach.Search;

/// <summary>A theory that calls the real OpenAI API. It is skipped unless OVERLOAD_REAL_API is set to 1.</summary>
/// <remarks>It also needs the "OpenAI:ApiKey" setting (see README.md).</remarks>
public sealed class RealApiTheoryAttribute : TheoryAttribute
{
    private const string VariableName = "OVERLOAD_REAL_API";

    public RealApiTheoryAttribute()
    {
        if (Environment.GetEnvironmentVariable(VariableName) != "1")
        {
            Skip = $"Calls the real OpenAI API. Set {VariableName}=1 to run it.";
        }
    }
}
