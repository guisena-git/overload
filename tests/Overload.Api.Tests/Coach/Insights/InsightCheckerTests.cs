using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using static Overload.Api.Tests.Coach.CoachTestData;

namespace Overload.Api.Tests.Coach.Insights;

public class InsightCheckerTests
{
    // Input: one active flag, one insight for it, citing the last of three retrieved studies.
    // Expected: the same flag, explanation and suggestion, with the id, title and URL of the cited study.
    [Fact]
    public void Check_WithValidInsight_AddsTheCorrectStudy()
    {
        var result = CreateResult(
            AnalysisStatus.Plateau,
            isLowVolume: true,
            isIrregular: false
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = new []
        {
            CreateDraft(
                InsightFlag.LowVolume,
                "weekly-sets",
                explanation: "First-explanation", 
                suggestion: "First-suggestion"
            ),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Single(insights);
        Assert.Equal("weekly-sets", insights[0].Study.Id);
        Assert.Equal(CreateStudy("weekly-sets").Title, insights[0].Study.Title);
        Assert.Equal(CreateStudy("weekly-sets").Url, insights[0].Study.Url);
        Assert.Equal(InsightFlag.LowVolume, insights[0].InsightFlag);
        Assert.Equal("First-explanation", insights[0].Explanation);
        Assert.Equal("First-suggestion", insights[0].Suggestion);
    }

    // Input: both flags active, one valid insight for each.
    // Expected: both insights, each with its own study.
    [Fact]
    public void Check_WithBothFlagsActive_ReturnsBothInsights()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: true
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets", "training-frequency");
        
        var drafts = new []
        {
            CreateDraft(
                InsightFlag.LowVolume,
                "weekly-sets",
                explanation: "First-explanation", 
                suggestion: "First-suggestion"
            ),
            CreateDraft(
                InsightFlag.IrregularTraining,
                "training-frequency",
                explanation: "second-explanation", 
                suggestion: "second-suggestion"
            ),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Equal(2, insights.Count);
        
        Assert.Equal("weekly-sets", insights[0].Study.Id);
        Assert.Equal(CreateStudy("weekly-sets").Title, insights[0].Study.Title);
        Assert.Equal(CreateStudy("weekly-sets").Url, insights[0].Study.Url);
        Assert.Equal(InsightFlag.LowVolume, insights[0].InsightFlag);
        Assert.Equal("First-explanation", insights[0].Explanation);
        Assert.Equal("First-suggestion", insights[0].Suggestion);

        Assert.Equal("training-frequency", insights[1].Study.Id);
        Assert.Equal(CreateStudy("training-frequency").Title, insights[1].Study.Title);
        Assert.Equal(CreateStudy("training-frequency").Url, insights[1].Study.Url);
        Assert.Equal(InsightFlag.IrregularTraining, insights[1].InsightFlag);
        Assert.Equal("second-explanation", insights[1].Explanation);
        Assert.Equal("second-suggestion", insights[1].Suggestion);
    }

    // Input: one active flag, an empty list from Claude.
    // Expected: an empty list, no exception.
    [Fact]
    public void Check_WithNoInsights_ReturnsEmpty()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: false
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = Array.Empty<InsightDraft>();
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Empty(insights);
        
    }

    // Input: one active flag, one insight citing a study that is not in the search results.
    // Expected: an empty list.
    [Fact]
    public void Check_WithStudyThatWasNotRetrieved_ReturnsEmpty()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: false
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = new []
        {
            CreateDraft(InsightFlag.LowVolume, "random-study"),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Empty(insights);
    }

    // Input: both flags active, two insights, only one citing a retrieved study.
    // Expected: only the insight with the retrieved study.
    [Fact]
    public void Check_WithSupportForOnlyOneFlag_ReturnsOnlyThatInsight()
    {
        var result = CreateResult(
            AnalysisStatus.Plateau,
            isLowVolume: true,
            isIrregular: true
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = new []
        {
            CreateDraft(
                InsightFlag.LowVolume,
                "weekly-sets",
                explanation: "First-explanation", 
                suggestion: "First-suggestion"
            ),
            CreateDraft(
                InsightFlag.IrregularTraining,
                "random-study",
                explanation: "Second-explanation", 
                suggestion: "Second-suggestion"
            ),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Single(insights);
        Assert.Equal("weekly-sets", insights[0].Study.Id);
        Assert.Equal(CreateStudy("weekly-sets").Title, insights[0].Study.Title);
        Assert.Equal(CreateStudy("weekly-sets").Url, insights[0].Study.Url);
        Assert.Equal(InsightFlag.LowVolume, insights[0].InsightFlag);
        Assert.Equal("First-explanation", insights[0].Explanation);
        Assert.Equal("First-suggestion", insights[0].Suggestion);
    }

    // Input: low volume active, one insight for irregular training, citing a retrieved study.
    // Expected: an empty list.
    [Fact]
    public void Check_WithFlagThatIsNotActive_ReturnsEmpty()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: false
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = new []
        {
            CreateDraft(InsightFlag.IrregularTraining, "weekly-sets"),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Empty(insights);
    }

    // Input: one active flag, two valid insights for it, with different explanations.
    // Expected: only the first insight.
    [Fact]
    public void Check_WithRepeatedFlag_ReturnsOnlyTheFirst()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: false
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = new []
        {
            CreateDraft(
                InsightFlag.LowVolume,
                "weekly-sets",
                explanation: "First-explanation", 
                suggestion: "First-suggestion"
            ),
            CreateDraft(
                InsightFlag.LowVolume,
                "weekly-sets",
                explanation: "second-explanation", 
                suggestion: "second-suggestion"
            ),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Single(insights);
        Assert.Equal("weekly-sets", insights[0].Study.Id);
        Assert.Equal(CreateStudy("weekly-sets").Title, insights[0].Study.Title);
        Assert.Equal(CreateStudy("weekly-sets").Url, insights[0].Study.Url);
        Assert.Equal(InsightFlag.LowVolume, insights[0].InsightFlag);
        Assert.Equal("First-explanation", insights[0].Explanation);
        Assert.Equal("First-suggestion", insights[0].Suggestion);
    }

    // Input: one active flag, two insights for it: the first cites an unknown study, the second a retrieved one.
    // Expected: only the second insight.
    [Fact]
    public void Check_WithRepeatedFlagAndFirstStudyUnknown_ReturnsTheSecond()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: false
        );
        var matches = CreateMatches("rest", "sleep", "weekly-sets");
        
        var drafts = new []
        {
            CreateDraft(
                InsightFlag.LowVolume,
                "random-study",
                explanation: "First-explanation", 
                suggestion: "First-suggestion"
            ),
            CreateDraft(
                InsightFlag.LowVolume,
                "weekly-sets",
                explanation: "Second-explanation", 
                suggestion: "Second-suggestion"
            ),
        };
        
        var insights = InsightChecker.Check(drafts, result, matches);

        Assert.Single(insights);
        Assert.Equal("weekly-sets", insights[0].Study.Id);
        Assert.Equal(CreateStudy("weekly-sets").Title, insights[0].Study.Title);
        Assert.Equal(CreateStudy("weekly-sets").Url, insights[0].Study.Url);
        Assert.Equal(InsightFlag.LowVolume, insights[0].InsightFlag);
        Assert.Equal("Second-explanation", insights[0].Explanation);
        Assert.Equal("Second-suggestion", insights[0].Suggestion);
    }
}
