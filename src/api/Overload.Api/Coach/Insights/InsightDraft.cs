namespace Overload.Api.Coach.Insights;

/// <summary>An insight as Claude returned it. Not checked yet, so it must never reach the response.</summary>
public record InsightDraft
{
    public required InsightFlag InsightFlag { get; init; }
    public required string Explanation { get; init; }
    public required string Suggestion { get; init; }
    public required string StudyId { get; init; }
}
