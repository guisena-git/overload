namespace Overload.Api.Coach.Insights;

/// <summary>A checked insight, ready for the response.</summary>
public record Insight
{
    public required InsightFlag Flag { get; init; }
    public required string Explanation { get; init; }
    public required string Suggestion { get; init; }
    public required CitedStudy Study { get; init; }
}
