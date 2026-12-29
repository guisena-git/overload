using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach.Search;

public class SearchTextTests
{
    // Input: plateau, low volume.
    // Expected: mentions the few weekly sets, not the missed weeks.
    [Fact]
    public void Build_WithPlateauAndLowVolume_MentionsOnlyLowVolume()
    {
        var result = CreateResult(AnalysisStatus.Plateau, isLowVolume: true);

        var text = SearchText.Build(result);

        Assert.Contains("few weekly sets", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("missed weeks", text, StringComparison.OrdinalIgnoreCase);
    }

    // Input: plateau, irregular training.
    // Expected: mentions the missed weeks, not the few weekly sets.
    [Fact]
    public void Build_WithPlateauAndIrregularTraining_MentionsOnlyMissedWeeks()
    {
        var result = CreateResult(AnalysisStatus.Plateau, isIrregular: true);

        var text = SearchText.Build(result);

        Assert.DoesNotContain("few weekly sets", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("missed weeks", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("4 missed weeks", text, StringComparison.OrdinalIgnoreCase);
    }

    // Input: plateau, both flags.
    // Expected: mentions the few weekly sets and the missed weeks.
    [Fact]
    public void Build_WithPlateauAndBothFlags_MentionsBoth()
    {
        var result = CreateResult(AnalysisStatus.Plateau, isLowVolume: true, isIrregular: true);

        var text = SearchText.Build(result);

        Assert.Contains("few weekly sets", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("missed weeks", text, StringComparison.OrdinalIgnoreCase);
    }

    // Input: plateau, no flags.
    // Expected: says that strength stopped improving, and mentions no cause.
    [Fact]
    public void Build_WithPlateauAndNoFlags_MentionsOnlyThePlateau()
    {
        var result = CreateResult(AnalysisStatus.Plateau);

        var text = SearchText.Build(result);

        Assert.Contains("strength stopped improving", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("few weekly sets", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("missed weeks", text, StringComparison.OrdinalIgnoreCase);
    }

    // Input: progressing, low volume.
    // Expected: says that strength is improving, not that it stopped, and mentions the few weekly sets.
    [Fact]
    public void Build_WithProgressAndLowVolume_MentionsProgressAndLowVolume()
    {
        var result = CreateResult(AnalysisStatus.Progressing, isLowVolume: true);

        var text = SearchText.Build(result);

        Assert.Contains("strength is improving", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("strength stopped improving", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("few weekly sets", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Build_WithProgressAndIrregularTraining_MentionsProgressAndIrregularTraining()
    {
        var result = CreateResult(AnalysisStatus.Progressing, isIrregular: true);

        var text = SearchText.Build(result);

        Assert.Contains("strength is improving", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("strength stopped improving", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("missed weeks", text, StringComparison.OrdinalIgnoreCase);
    }


    // Input: progressing with no flags, or not enough data.
    // Expected: ArgumentException.
    [Theory]
    [InlineData(AnalysisStatus.Progressing)]
    [InlineData(AnalysisStatus.NotEnoughData)]
    public void Build_WithNothingToExplain_Throws(AnalysisStatus status)
    {
        var result = CreateResult(status);

        Assert.Throws<ArgumentException>(
            () => SearchText.Build(result)
        );
    }

    // Input: plateau, 2.5 weekly sets, on a computer set to pt-BR or en-US culture.
    // Expected: contains "2.5", not "2,5".
    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    public void Build_WithDifferentCultures_WritesNumbersWithADot(string cultureName)
    {
        var result = CreateResult(AnalysisStatus.Plateau, isLowVolume: true);

        var originalCulture = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(cultureName);

            var text = SearchText.Build(result);

            Assert.Contains("2.5", text);
            Assert.DoesNotContain("2,5", text);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = originalCulture;
        }
    }

    /// <summary>Creates a result whose numbers match its flags: 2.5 weekly sets when volume is low, 4 empty weeks when irregular.</summary>
    private static AnalysisResult CreateResult(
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
}
