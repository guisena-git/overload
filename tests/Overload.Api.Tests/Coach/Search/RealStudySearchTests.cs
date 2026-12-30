using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Search;
using Overload.Api.Tests.Coach.Analysis;
using Xunit.Abstractions;   

namespace Overload.Api.Tests.Coach.Search;

/// <summary>Checks the study search with real vectors from OpenAI.</summary>
public class RealStudySearchTests(WebApplicationFactory<Program> factory, ITestOutputHelper output)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly AnalysisLimits Limits = new();

    // Input: a sample workout file, analyzed with the default limits.
    // Expected: the study about its problem is one of the top 2.
    [RealApiTheory]
    [InlineData("low-volume.json", "weekly-sets")]
    [InlineData("irregular-training.json", "training-frequency")]
    public async Task FindAsync_WithSampleWorkout_ReturnsTheExpectedStudy(string fileName, string expectedStudyId)
    {
        var sampleWorkouts = SampleWorkouts.Load(fileName);
        var result = TrainingAnalyzer.Analyze(sampleWorkouts, Limits);

        var matches = await GetSearch().FindAsync(result);

        foreach (var match in matches)
        {
            output.WriteLine($"{match.Score:F3} {match.Study.Id}");
        }

        Assert.Contains(matches.Take(2), match => match.Study.Id == expectedStudyId);
    }


    // Input: a sample workout file, analyzed with the default limits.
    // Expected: both studies about its problem are on the top 3.
    [RealApiTheory]
    [InlineData("progressing-irregular-training-low-volume.json", new[] {"weekly-sets", "training-frequency"})]
    [InlineData("low-volume-irregular-training.json", new[] {"weekly-sets", "training-frequency"})]
    public async Task FindAsync_WithSampleWorkout_ReturnsBothExpectedStudis(string fileName, IReadOnlyList<string> expectedStudiesId)
    {
        var sampleWorkouts = SampleWorkouts.Load(fileName);
        var result = TrainingAnalyzer.Analyze(sampleWorkouts, Limits);

        var matches = await GetSearch().FindAsync(result);

        foreach (var match in matches)
        {
            output.WriteLine($"{match.Score:F3} {match.Study.Id}");
        }

        foreach(string expectedStudyId in expectedStudiesId)
        {
            Assert.Contains(matches.Take(3), match => match.Study.Id == expectedStudyId);
        }
    }
    /// <summary>Returns the same search the app uses, connected to OpenAI.</summary>
    private StudySearch GetSearch() => factory.Services.GetRequiredService<StudySearch>();
}
