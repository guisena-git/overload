using Microsoft.Extensions.Options;
using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach.Search;

public class StudySearchTests
{
    // Input: three studies, listed in a different order from the expected ranking.
    // Expected: best match first, then the next best, each with its score.
    [Fact]
    public async Task FindAsync_WithSeveralStudies_ReturnsBestMatchFirst()
    {
        var fakeEmbedder = new FakeTextEmbedder(
            new Dictionary<string, float[]>
            {
                { "few weekly sets", new float[] { 1, 0 } },
                { "sleep", new float[] { 0, 1 } },
                { "stress", new float[] { 1, 1 } },
                { "Strength stopped improving", new float[] { 1, 0 } }
            })
        ;

        var studies = new List<Study>
        {
            CreateStudy("sleep"),
            CreateStudy("stress"),
            CreateStudy("few weekly sets")
        };
        var search = CreateSearch(fakeEmbedder, studies);
        var result = CreatePlateau();

        var foundStudies = await search.FindAsync(result);

        Assert.Equal(3, foundStudies.Count);
        Assert.Equal("few weekly sets", foundStudies[0].Study.Id);
        Assert.Equal(1f, foundStudies[0].Score, 0.001f);
        Assert.Equal("stress", foundStudies[1].Study.Id);
        Assert.Equal(0.707f, foundStudies[1].Score, 0.001f);
        Assert.Equal("sleep", foundStudies[2].Study.Id);
        Assert.Equal(0.0f, foundStudies[2].Score, 0.001f);
    }

    // Input: three studies, RetrievedStudies set to 1 and to 2.
    // Expected: that number of studies.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task FindAsync_WithRetrievedStudies_ReturnsThatManyStudies(int retrievedStudies)
    {
        var fakeEmbedder = new FakeTextEmbedder(
            new Dictionary<string, float[]>
            {
                { "few weekly sets", new float[] { 1, 0 } },
                { "sleep", new float[] { 0, 1 } },
                { "stress", new float[] { 1, 1 } },
                { "Strength stopped improving", new float[] { 1, 0 } }
            })
        ;

        var studies = new List<Study>
        {
            CreateStudy("few weekly sets"),
            CreateStudy("sleep"),
            CreateStudy("stress")
        };
        var search = CreateSearch(fakeEmbedder, studies, retrievedStudies);
        var result = CreatePlateau();

        var foundStudies = await search.FindAsync(result);

        Assert.Equal(retrievedStudies, foundStudies.Count);
    }

    // Input: one study.
    // Expected: the embedded text contains its title and its summary.
    [Fact]
    public async Task FindAsync_WithStudy_EmbedsTitleAndSummary()
    {
        var fakeEmbedder = new FakeTextEmbedder(
            new Dictionary<string, float[]>
            {
                { "few weekly sets", new float[] { 1, 0 } },
                { "Strength stopped improving", new float[] { 1, 0 } }
            })
        ;

        var study = CreateStudy("few weekly sets");
        var studies = new List<Study> { study };
        var search = CreateSearch(fakeEmbedder, studies);
        var result = CreatePlateau();

        await search.FindAsync(result);

        Assert.Contains(fakeEmbedder.EmbeddedTexts, text => text.Contains(study.Title) && text.Contains(study.Summary));
    }

    // Input: two searches with the same StudySearch.
    // Expected: each study is embedded once.
    [Fact]
    public async Task FindAsync_CalledTwice_EmbedsStudiesOnce()
    {
        var fakeEmbedder = new FakeTextEmbedder(
            new Dictionary<string, float[]>
            {
                { "few weekly sets", new float[] { 1, 0 } },
                { "Strength stopped improving", new float[] { 1, 0 } }
            })
        ;

        var study = CreateStudy("few weekly sets");
        var studies = new List<Study> { study };
        var search = CreateSearch(fakeEmbedder, studies);
        var result = CreatePlateau();

        await search.FindAsync(result);
        await search.FindAsync(result);

        Assert.Equal(3, fakeEmbedder.EmbeddedTexts.Count);
    }

    // Input: embedding the studies fails in the first search.
    // Expected: the first search throws HttpRequestException, the second returns the studies.
    [Fact]
    public async Task FindAsync_AfterFailedEmbedding_TriesAgain()
    {
        var fakeEmbedder = new FakeTextEmbedder(
            new Dictionary<string, float[]>
            {
                { "few weekly sets", new float[] { 1, 0 } },
                { "Strength stopped improving", new float[] { 1, 0 } }
            })
        {
            FailOnceOnPhrase = "few weekly sets"
        };

        var study = CreateStudy("few weekly sets");
        var studies = new List<Study> { study };
        var search = CreateSearch(fakeEmbedder, studies);
        var result = CreatePlateau();

        await Assert.ThrowsAsync<HttpRequestException>(
            () => search.FindAsync(result)
        );

        var foundStudies = await search.FindAsync(result);

        Assert.Single(foundStudies);
    }

    private static StudySearch CreateSearch(
        FakeTextEmbedder embedder, IReadOnlyList<Study> studies, int retrievedStudies = 3) =>
        new(embedder, studies, Options.Create(new CoachOptions { RetrievedStudies = retrievedStudies }));

    /// <summary>Creates a study whose title and summary both contain the id.</summary>
    private static Study CreateStudy(string id) => new()
    {
        Id = id,
        Title = $"Title of {id}",
        Authors = "Test authors",
        Journal = "Test journal",
        Year = 2020,
        Url = "https://example.com",
        License = "CC BY 4.0",
        LicenseUrl = "https://creativecommons.org/licenses/by/4.0/",
        Status = "verified",
        Summary = $"Summary of {id}"
    };

    /// <summary>Creates a plateau without flags. Its search text contains "Strength stopped improving".</summary>
    private static AnalysisResult CreatePlateau()
    {
        var period = new PeriodStats
        {
            BestOneRepMaxKg = 100,
            Sessions = 4,
            EmptyWeeks = 0,
            WorkingSetsPerTrainedWeek = 10
        };

        return new AnalysisResult
        {
            Status = AnalysisStatus.Plateau,
            IsLowVolume = false,
            IsIrregular = false,
            PreviousPeriod = period,
            CurrentPeriod = period,
            GainPercent = 0
        };
    }
}
