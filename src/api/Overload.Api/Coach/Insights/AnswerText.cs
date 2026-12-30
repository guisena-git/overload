using Overload.Api.Coach.Analysis;

namespace Overload.Api.Coach.Insights;

/// <summary>Writes the main text of the answer, from the analysis and the checked insights.</summary>
public static class AnswerText
{
    // Conclusion, always first.
    private const string NotEnoughData = "There isn't enough data to analyze this exercise yet.";
    private const string NoPlateau = "There is no plateau: your estimated strength is improving.";
    private const string Plateau = "You've reached a plateau: there is no clear progress in your recent data.";

    // Insights, by status and count.
    private const string NoExplanation = " No explanation found.";
    private const string OneProbableCause = " There is one probable cause.";
    private const string TwoProbableCauses = " There are two probable causes.";
    private const string OneWarning = " There is one warning.";
    private const string TwoWarnings = " There are two warnings.";

    // Active flags without an insight. They state only the fact, never what it may cause.
    private const string LowVolumeWithoutStudy =
        " Your weekly volume is low, but no study was found to explain its effect.";
    private const string IrregularTrainingWithoutStudy =
        " Your training is irregular, but no study was found to explain its effect.";

    /// <summary>Returns the conclusion, then names each active flag without an insight and says that no study was found to explain it.</summary>
    /// <param name="result">The analysis, which gives the status and the active flags.</param>
    /// <param name="insights">The insights that passed <see cref="InsightChecker"/>. Empty when Claude isn't called.</param>
    public static string Build(AnalysisResult result, IReadOnlyList<Insight> insights)
    {
        var finalText = result.Status switch
        {
            AnalysisStatus.Progressing => NoPlateau,
            AnalysisStatus.Plateau => Plateau,
            AnalysisStatus.NotEnoughData => NotEnoughData,
            _ => throw new ArgumentOutOfRangeException(
                nameof(result), 
                result.Status,
                "Unknown status"
            )
        };

        if(result.Status == AnalysisStatus.NotEnoughData)
            return finalText;

        if (insights.Count == 0 && result.Status == AnalysisStatus.Plateau)
        {
            finalText += NoExplanation;
        }

        if(insights.Count == 1)
        {
            finalText += result.Status == AnalysisStatus.Progressing ?
                OneWarning : OneProbableCause;
        }

        if(insights.Count == 2)
        {
            finalText += result.Status == AnalysisStatus.Progressing ?
                TwoWarnings : TwoProbableCauses;
        }

        foreach(var flag in Enum.GetValues<InsightFlag>())
        {
            if(!InsightChecker.IsFlagActive(flag, result))
                continue;

            if (insights.Any(insight => insight.Flag == flag)) 
                continue;
        
            var noStudyText = flag switch {
                InsightFlag.IrregularTraining => IrregularTrainingWithoutStudy,
                InsightFlag.LowVolume => LowVolumeWithoutStudy,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(flag), 
                    flag,
                    "Invalid flag status"
                ) 
            };
            finalText += noStudyText;
        }
          
        return finalText;
    }
}
