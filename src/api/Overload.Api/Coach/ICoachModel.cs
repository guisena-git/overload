using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using Overload.Api.Coach.Search;

namespace Overload.Api.Coach;

/// <summary>Asks an AI model to explain the active flags of an analysis, using only the retrieved studies.</summary>
public interface ICoachModel
{
    /// <exception cref="CoachUnavailableException"> Thrown when there's no usable answer. Empty list only means Claude found no support. </exception>
    Task<IReadOnlyList<InsightDraft>> AskModelAsync(
        AnalysisResult result, IReadOnlyList<StudyMatch> studies, CancellationToken cancellationToken = default);
}
