using Microsoft.Extensions.Options;
using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using Overload.Api.Coach.Search;

namespace Overload.Api.Coach;

/// <summary>Answers why an exercise stopped progressing: analyzes it, finds studies, asks the model and checks its answer.</summary>
public class CoachService(StudySearch search, ICoachModel model, IOptions<AnalysisLimits> limits)
{
    private readonly StudySearch _search = search;
    private readonly ICoachModel _model = model;
    private readonly AnalysisLimits _limits = limits.Value;

    /// <summary>Returns the full answer. The search and the model are used only when there is a flag to explain.</summary>
    /// <exception cref="CoachUnavailableException">The search or the model failed, so there is no usable answer.</exception>
    public async Task<CoachAnswer> ExplainAsync(ExerciseHistory history, CancellationToken cancellationToken = default)
    {
        var analyzedResult = TrainingAnalyzer.Analyze(history, _limits);
        var shouldCallModel = analyzedResult.IsIrregular || analyzedResult.IsLowVolume;
        
        IReadOnlyList<Insight> insights = shouldCallModel 
            ? await GetInsightsAsync(analyzedResult, cancellationToken) 
            : [];

        var answerText = AnswerText.Build(analyzedResult, insights);
        
        return new CoachAnswer
        {
            AnalysisResult = analyzedResult,
            AnswerText = answerText,
            Insights = insights
        };
    }

    private async Task<IReadOnlyList<Insight>> GetInsightsAsync(
        AnalysisResult result, CancellationToken cancellationToken
    )
    {
        IReadOnlyList<StudyMatch> studies;
        IReadOnlyList<InsightDraft> insightDrafts;

        try
        {
            studies = await _search.FindAsync(result, cancellationToken);
            insightDrafts = await _model.AskModelAsync(result, studies, cancellationToken);
        } catch (HttpRequestException e)
        {
            throw new CoachUnavailableException("The study search or the AI model could not be reached.", e);
        }
        
        return InsightChecker.Check(insightDrafts, result, studies);
    }
}