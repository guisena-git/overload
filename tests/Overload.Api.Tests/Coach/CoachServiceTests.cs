using Microsoft.Extensions.Options;
using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using Overload.Api.Coach.Search;
using Overload.Api.Tests.Coach.Analysis;
using Overload.Api.Tests.Coach.Search;
using static Overload.Api.Tests.Coach.CoachTestData;

namespace Overload.Api.Tests.Coach;

public class CoachServiceTests
{
    private readonly FakeCoachModel _model = new();
    private static readonly AnalysisLimits Limits = new();
    private readonly FakeTextEmbedder _embedder = new(new Dictionary<string, float[]>
    {
        // Search texts, one phrase for each status that has something to explain.
        ["Strength stopped improving"] = [1, 0],
        ["Strength is improving"] = [1, 0],

        // Studies, from the closest to the farthest. Only the first three are found.
        ["weekly-sets"] = [1, 0],
        ["training-frequency"] = [2, 1],
        ["rest-days"] = [1, 1],
        ["sleep-hours"] = [0, 1]
    });

    // Input: a sample workout with at least one active flag.
    // Expected: the model is called once.
    [Theory]
    [InlineData("low-volume.json")]
    [InlineData("irregular-training.json")]
    [InlineData("low-volume-irregular-training.json")]
    [InlineData("progressing-low-volume.json")]
    [InlineData("progressing-irregular-training.json")]
    [InlineData("progressing-irregular-training-low-volume.json")]
    public async Task ExplainAsync_WithFlags_AsksTheModelOnce(string fileName)
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load(fileName);

        var _ = await service.ExplainAsync(sampleWorkout);
        
        Assert.Single(_model.Calls);
    }

    // Input: a sample workout with no active flags.
    // Expected: no text is embedded, the model is not called, and there are no insights.
    [Theory]
    [InlineData("little-data.json")]
    [InlineData("progressing.json")]
    [InlineData("plateau-no-flags.json")]
    public async Task ExplainAsync_WithoutFlags_CallsNoAi(string fileName)
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load(fileName);
        
        var coachAnswer = await service.ExplainAsync(sampleWorkout);
        
        Assert.Empty(_embedder.EmbeddedTexts);
        Assert.Empty(coachAnswer.Insights);
        Assert.Empty(_model.Calls);
    }

    // Input: low-volume.json, with four studies to search.
    // Expected: the model receives the analysis and the three closest studies, without "sleep-hours".
    [Fact]
    public async Task ExplainAsync_WithFlags_SendsTheAnalysisAndTheFoundStudiesToTheModel()
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load("low-volume.json");
        
        var _ = await service.ExplainAsync(sampleWorkout);
        var call = Assert.Single(_model.Calls);

        var calledStudiesIds = call.Matches.Select(match => match.Study.Id);
        Assert.Contains("rest-days", calledStudiesIds);
        Assert.Contains("training-frequency", calledStudiesIds);
        Assert.Contains("weekly-sets", calledStudiesIds);
        Assert.DoesNotContain("sleep-hours", calledStudiesIds);
    }

    // Input: low-volume.json, one valid insight from the model.
    // Expected: the same numbers as TrainingAnalyzer, the checked insight, and the text for one probable cause.
    [Fact]
    public async Task ExplainAsync_WithValidInsight_ReturnsTheFullAnswer()
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load("low-volume.json");
        
        _model.Drafts = [CreateDraft(InsightFlag.LowVolume, "weekly-sets")];
        var coachAnswer = await service.ExplainAsync(sampleWorkout);
        var call = Assert.Single(_model.Calls);

        var expectedResult = TrainingAnalyzer.Analyze(sampleWorkout, Limits);

        Assert.Equal(TrainingAnalyzer.Analyze(sampleWorkout, Limits), call.Result);
        Assert.Equal(expectedResult, coachAnswer.AnalysisResult);

        var insight = Assert.Single(coachAnswer.Insights);
        Assert.Equal(InsightFlag.LowVolume, insight.Flag);
        Assert.Equal("Test explanation", insight.Explanation);
        Assert.Equal("Test suggestion", insight.Suggestion);
        Assert.Equal("weekly-sets", insight.Study.Id);
        Assert.Equal(CreateStudy("weekly-sets").Title, insight.Study.Title);
        Assert.Equal(CreateStudy("weekly-sets").Url, insight.Study.Url);

        Assert.Equal(
            "You've reached a plateau: there is no clear progress in your recent data. " +
            "There is one probable cause.",
            coachAnswer.AnswerText);
    }

    // Input: low-volume.json, one insight citing a study that was not found.
    // Expected: no insights, and the text says that no study was found.
    [Fact]
    public async Task ExplainAsync_WithUnknownStudy_DropsTheInsight()
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load("low-volume.json");

        _model.Drafts = [CreateDraft(InsightFlag.LowVolume, "sleep-hours")];
        var coachAnswer = await service.ExplainAsync(sampleWorkout);
        
        Assert.Empty(coachAnswer.Insights);
        Assert.Contains("no study was found", coachAnswer.AnswerText);
    }

    // Input: low-volume.json, the model fails.
    // Expected: the CoachUnavailableException of the model, not an answer without insights.
    [Fact]
    public async Task ExplainAsync_WhenTheModelFails_Throws()
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load("low-volume.json");
        
        _model.Fails = true;
        var exception = await Assert.ThrowsAsync<CoachUnavailableException>(
            () => service.ExplainAsync(sampleWorkout)
        );

        Assert.Equal("Simulated model failure.", exception.Message);
    }

    // Input: low-volume.json, the embedder fails (see FailOnceOnPhrase).
    // Expected: CoachUnavailableException with the original error inside, and the model is not called.
    [Fact]
    public async Task ExplainAsync_WhenTheSearchFails_Throws()
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load("low-volume.json");
        
        _embedder.FailOnceOnPhrase = "weekly-sets";
        var exception = await Assert.ThrowsAsync<CoachUnavailableException>(
            () => service.ExplainAsync(sampleWorkout)
        );

        Assert.IsType<HttpRequestException>(exception.InnerException);
        Assert.Empty(_model.Calls);
    }

    // Input: low-volume.json, with a cancellation token.
    // Expected: the model receives the same token, so a cancelled request can stop the call.
    [Fact]
    public async Task ExplainAsync_WithCancellationToken_PassesItToTheModel()
    {
        var service = CreateService();
        var sampleWorkout = SampleWorkouts.Load("low-volume.json");
        using var cancellation = new CancellationTokenSource();

        await service.ExplainAsync(sampleWorkout, cancellation.Token);

        Assert.Equal(cancellation.Token, _model.LastCancellationToken);
    }

    /// <summary>Creates the service with the fakes of this test, four studies and the default settings.</summary>
    private CoachService CreateService()
    {
        IReadOnlyList<Study> studies =
        [
            CreateStudy("sleep-hours"),
            CreateStudy("rest-days"),
            CreateStudy("training-frequency"),
            CreateStudy("weekly-sets")
        ];

        return new CoachService(
            new StudySearch(_embedder, studies, Options.Create(new CoachOptions())),
            _model,
            Options.Create(new AnalysisLimits()));
    }
}
