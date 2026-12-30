using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Search;

namespace Overload.Api.Coach.Insights;

/// <summary>Keeps only the insights that the analysis and the retrieved studies support.</summary>
public static class InsightChecker
{
    /// <summary>Returns at most one insight for each active flag, with the details of its study.</summary>
    /// <param name="drafts">The insights as Claude returned them.</param>
    /// <param name="result">The analysis, which says what flags are active.</param>
    /// <param name="matches">The studies retrieved for this analysis, the only ones Claude can cite.</param>
    public static IReadOnlyList<Insight> Check(
        IReadOnlyList<InsightDraft> drafts,
        AnalysisResult result,
        IReadOnlyList<StudyMatch> matches)
    {
        List<Insight> finalInsights = [];
        foreach(var flag in Enum.GetValues<InsightFlag>())
        {
            if(!IsFlagActive(flag, result))
                continue;

            var firstValidInsight = drafts.FirstOrDefault(
                draft => 
                    draft.InsightFlag == flag &&
                    matches.Any(match => match.Study.Id == draft.StudyId)
                );
        
            if (firstValidInsight is not null)
            {
                    var study = matches.First(match => match.Study.Id == firstValidInsight.StudyId).Study;
                    finalInsights.Add(new Insight
                    {
                        InsightFlag = firstValidInsight.InsightFlag,
                        Explanation = firstValidInsight.Explanation,
                        Suggestion = firstValidInsight.Suggestion,
                        Study = new CitedStudy
                        {
                            Id = study.Id,
                            Title = study.Title,
                            Url = study.Url
                        }
                    });
            }
        }
        
        return finalInsights;
    }

    private static bool IsFlagActive(InsightFlag flag, AnalysisResult result)
    {
        var isActive = flag switch
        {
            InsightFlag.IrregularTraining => result.IsIrregular,
            InsightFlag.LowVolume => result.IsLowVolume,
            _ => throw new ArgumentOutOfRangeException(nameof(flag), flag, "Unknown flag.")
        };
        return isActive;
    }
}
