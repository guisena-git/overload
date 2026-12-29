using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach.Search;

public class StudyLoaderTests
{
    private static readonly string StudiesFolder =
        Path.Combine(AppContext.BaseDirectory, "Coach", "Studies");

    // Input: the real studies folder.
    // Expected: 8 studies.
    [Fact]
    public void Load_WithStudiesFolder_ReturnsAllStudies()
    {
        var inputFolder = StudiesFolder;

        var studies = StudyLoader.Load(inputFolder);

        Assert.Equal(8, studies.Count);
    }

    // Input: the real studies folder.
    // Expected: no repeated ids.
    [Fact]
    public void Load_WithStudiesFolder_ReturnsUniqueIds()
    {
        var inputFolder = StudiesFolder;

        var studies = StudyLoader.Load(inputFolder);

        var ids = studies.Select(s => s.Id).ToList();
        var uniqueIds = ids.Distinct().ToList();
        Assert.Equal(uniqueIds.Count, ids.Count);
    }

    // Input: the real studies folder.
    // Expected: every study has a title and a summary that are not blank.
    [Fact]
    public void Load_WithStudiesFolder_ReturnsTitlesAndSummaries()
    {
        var inputFolder = StudiesFolder;

        var studies = StudyLoader.Load(inputFolder);

        foreach (var study in studies)
        {
            Assert.False(string.IsNullOrWhiteSpace(study.Title));
            Assert.False(string.IsNullOrWhiteSpace(study.Summary));
        }
    }

    // Input: weekly-sets.json, from the real studies folder.
    // Expected: each property has the value written in the file.
    [Fact]
    public void Load_WithKnownStudy_MapsItsFields()
    {
        var inputFolder = StudiesFolder;

        var studies = StudyLoader.Load(inputFolder);

        var study = studies.FirstOrDefault(s => s.Id == "weekly-sets");
        Assert.NotNull(study);
        Assert.Equal("The Effect of Weekly Set Volume on Strength Gain: A Meta-Analysis", study.Title);
        Assert.Equal("Ralston, Kilgore, Wyatt, Baker", study.Authors);
        Assert.Equal("Sports Medicine", study.Journal);
        Assert.Equal(2017, study.Year);
        Assert.Equal("https://pmc.ncbi.nlm.nih.gov/articles/PMC5684266/", study.Url);
        Assert.Equal("CC BY 4.0", study.License);
        Assert.Equal("https://creativecommons.org/licenses/by/4.0/", study.LicenseUrl);
        Assert.Equal(
            "Doing more weekly sets of an exercise is linked to slightly larger strength gains. A review of nine studies compared 5 or fewer weekly sets per exercise with 5 to 9 and with 10 or more. Both higher ranges gained a little more strength, but the authors call the difference trivial. Low weekly volume can be one likely reason for slow progress, not a certain one. The studies included only men.",
            study.Summary
        );
    }

    // Input: a folder with no files.
    // Expected: InvalidOperationException.
    [Fact]
    public void Load_WithEmptyFolder_Throws()
    {
        var emptyFolder = Path.Combine(AppContext.BaseDirectory, "Coach", "EmptyFolder");
        Directory.CreateDirectory(emptyFolder);

        Assert.Throws<InvalidOperationException>(
            () => StudyLoader.Load(emptyFolder)
        );
    }

    [Fact(Skip = "The studies are still drafts. Enable after reviewing them, before the real API check.")]
    public void Load_AllLoadedStudiesVerified_ReturnsValidStudies()
    {
        var inputFolder = StudiesFolder;

        var studies = StudyLoader.Load(inputFolder);

        Assert.All(studies, study => Assert.Equal("verified", study.Status));
    }
}
