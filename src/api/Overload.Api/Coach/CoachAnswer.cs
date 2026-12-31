using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;

namespace Overload.Api.Coach;

/// <summary>The full answer of the coach for one exercise, as the API returns it.</summary>
public record CoachAnswer
{
    public required AnalysisResult AnalysisResult { get; init; }
    public required string AnswerText { get; init; }
    public required IReadOnlyList<Insight> Insights { get; init; }
}
