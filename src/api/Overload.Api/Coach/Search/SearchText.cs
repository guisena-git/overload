using System.Globalization;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Coach.Search;

/// <summary>Describes an analysis in words, so it can be compared with the study summaries.</summary>
public static class SearchText
{
    /// <summary>Returns one sentence for the status and one for each flag.</summary>
    /// <exception cref="ArgumentException">There is nothing to explain: not enough data, or progress without flags.</exception>
    public static string Build(AnalysisResult result)
    {
        var sentences = new List<string>();

        var noFlags = !result.IsLowVolume && !result.IsIrregular;

        if(result.Status == AnalysisStatus.NotEnoughData ||(result.Status == AnalysisStatus.Progressing && noFlags))
        {
            throw new ArgumentException("There is nothing to explain: not enough data or progressing without flags.");
        }

        // Status sentence
        switch (result.Status)
        {
            case AnalysisStatus.Progressing:
                sentences.Add("Strength is improving, with gains in the last weeks compared to the previous period.");
                break;
            case AnalysisStatus.Plateau:
                sentences.Add("Strength stopped improving in the last period compared to the previous one.");
                break;
            default:
                throw new ArgumentException($"Unexpected status: {result.Status}");
        }

        // Flag sentences
        if (result.IsLowVolume)
        {
            sentences.Add(string.Create(CultureInfo.InvariantCulture,
                $"The athlete performed only a few weekly sets on average ({result.CurrentPeriod.WorkingSetsPerTrainedWeek:F1} sets/week)."));
        }
        if (result.IsIrregular)
        {
            sentences.Add($"The athlete missed several training weeks ({result.CurrentPeriod.EmptyWeeks + result.PreviousPeriod.EmptyWeeks} missed weeks).");
        }

        return string.Join(" ", sentences);
    }
}
