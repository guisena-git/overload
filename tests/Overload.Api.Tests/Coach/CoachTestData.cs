using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach;

/// <summary>Builds the analysis results, studies and insights shared by the coach tests.</summary>
internal static class CoachTestData
{
    /// <summary>Creates a result whose numbers match its flags: 2.5 weekly sets when volume is low, 4 empty weeks when irregular.</summary>
    public static AnalysisResult CreateResult(
        AnalysisStatus status, bool isLowVolume = false, bool isIrregular = false)
    {
        var period = new PeriodStats
        {
            BestOneRepMaxKg = 100,
            Sessions = 4,
            EmptyWeeks = isIrregular ? 2 : 0,
            WorkingSetsPerTrainedWeek = isLowVolume ? 2.5m : 10m
        };

        return new AnalysisResult
        {
            Status = status,
            IsLowVolume = isLowVolume,
            IsIrregular = isIrregular,
            PreviousPeriod = period with { WorkingSetsPerTrainedWeek = 10 },
            CurrentPeriod = status == AnalysisStatus.Progressing ? period with { BestOneRepMaxKg = 108 } : period,
            GainPercent = status switch
            {
                AnalysisStatus.Plateau => 0,
                AnalysisStatus.Progressing => 8,
                _ => null
            }
        };
    }

    /// <summary>Creates a study whose title, summary and URL all contain the id, so two studies are never confused.</summary>
    public static Study CreateStudy(string id) => new()
    {
        Id = id,
        Title = $"Title of {id}",
        Authors = "Test authors",
        Journal = "Test journal",
        Year = 2020,
        Url = $"https://example.com/{id}",
        License = "CC BY 4.0",
        LicenseUrl = "https://creativecommons.org/licenses/by/4.0/",
        Status = "verified",
        Summary = $"Summary of {id}"
    };

    /// <summary>Creates search results for the given study ids, best match first.</summary>
    public static IReadOnlyList<StudyMatch> CreateMatches(params string[] studyIds) =>
        studyIds.Select((id, index) => new StudyMatch(CreateStudy(id), 0.6 - index * 0.01)).ToList();

    /// <summary>Creates an insight as Claude would return it. Set the explanation to tell two drafts of the same flag apart.</summary>
    public static InsightDraft CreateDraft(
        InsightFlag flag,
        string studyId,
        string explanation = "Test explanation",
        string suggestion = "Test suggestion") => new()
    {
        Flag = flag,
        Explanation = explanation,
        Suggestion = suggestion,
        StudyId = studyId
    };

    /// <summary>Creates one checked insight for each flag, citing the study that fits it. Without flags, the list is empty.</summary>
    public static IReadOnlyList<Insight> CreateInsights(params InsightFlag[] flags) =>
        flags.Select(CreateInsight).ToList();

    private static Insight CreateInsight(InsightFlag flag)
    {
        var study = CreateStudy(flag switch
        {
            InsightFlag.LowVolume => "weekly-sets",
            InsightFlag.IrregularTraining => "training-frequency",
            _ => throw new ArgumentOutOfRangeException(nameof(flag), flag, "Unknown flag.")
        });

        return new Insight
        {
            Flag = flag,
            Explanation = "Test explanation",
            Suggestion = "Test suggestion",
            Study = new CitedStudy { Id = study.Id, Title = study.Title, Url = study.Url }
        };
    }
}
