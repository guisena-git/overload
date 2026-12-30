using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using static Overload.Api.Tests.Coach.CoachTestData;

namespace Overload.Api.Tests.Coach.Insights;

public class AnswerTextTests
{
    // Input: not enough data, no flags, no insights.
    // Expected: says that there isn't enough data.
    [Fact]
    public void Build_WithNotEnoughData_SaysThereIsNotEnoughData()
    {
        var result = CreateResult(AnalysisStatus.NotEnoughData);
        var insights = CreateInsights();
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal("There isn't enough data to analyze this exercise yet.", answerText);
    }

    // Input: progressing, no flags, no insights.
    // Expected: says that there is no plateau, with no warning.
    [Fact]
    public void Build_WithProgressAndNoFlags_SaysThereIsNoPlateau()
    {
        var result = CreateResult(AnalysisStatus.Progressing, isLowVolume: false, isIrregular: false);
        var insights = CreateInsights();
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal("There is no plateau: your estimated strength is improving.", answerText);
    }

    // Input: plateau, no flags, no insights.
    // Expected: says that no explanation was found.
    [Fact]
    public void Build_WithPlateauAndNoFlags_SaysNoExplanationFound()
    {
        var result = CreateResult(AnalysisStatus.Plateau, isLowVolume: false, isIrregular: false);
        var insights = CreateInsights();
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "You've reached a plateau: there is no clear progress in your recent data. " +
            "No explanation found.",
            answerText);
    }

    // Input: progressing, one active flag, one insight for it.
    // Expected: says that there is no plateau, with one warning.
    [Fact]
    public void Build_WithProgressAndOneInsight_MentionsOneWarning()
    {
        var result = CreateResult(AnalysisStatus.Progressing, isLowVolume: true, isIrregular: false);
        var insights = CreateInsights(InsightFlag.LowVolume);
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "There is no plateau: your estimated strength is improving. " +
            "There is one warning.",
            answerText);
    }

    // Input: progressing, both flags active, one insight for each.
    // Expected: says that there is no plateau, with two warnings.
    [Fact]
    public void Build_WithProgressAndTwoInsights_MentionsTwoWarnings()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: true
        );
        var insights = CreateInsights([InsightFlag.LowVolume, InsightFlag.IrregularTraining]);
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "There is no plateau: your estimated strength is improving. " +
            "There are two warnings.",
            answerText);
    }

    // Input: plateau, one active flag, one insight for it.
    // Expected: mentions one probable cause, and no flag without a study.
    [Fact]
    public void Build_WithPlateauAndOneInsight_MentionsOneProbableCause()
    {
        var result = CreateResult(
            AnalysisStatus.Plateau,
            isLowVolume: true,
            isIrregular: false
        );
        var insights = CreateInsights([InsightFlag.LowVolume]);
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "You've reached a plateau: there is no clear progress in your recent data. " +
            "There is one probable cause.",
            answerText);
    }

    // Input: plateau, both flags active, one insight for each.
    // Expected: mentions two probable causes, and no flag without a study.
    [Fact]
    public void Build_WithPlateauAndTwoInsights_MentionsTwoProbableCauses()
    {
        var result = CreateResult(
            AnalysisStatus.Plateau,
            isLowVolume: true,
            isIrregular: true
        );
        var insights = CreateInsights([InsightFlag.LowVolume, InsightFlag.IrregularTraining]);
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "You've reached a plateau: there is no clear progress in your recent data. " +
            "There are two probable causes.",
            answerText);
    }

    // Input: plateau, both flags active, one insight, for low volume.
    // Expected: mentions one probable cause, and says that no study was found for irregular training.
    [Fact]
    public void Build_WithSupportForOnlyOneFlag_SaysNoStudyWasFoundForTheOther()
    {
        var result = CreateResult(
            AnalysisStatus.Plateau,
            isLowVolume: true,
            isIrregular: true
        );
        var insights = CreateInsights([InsightFlag.LowVolume]);
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "You've reached a plateau: there is no clear progress in your recent data. " +
            "There is one probable cause. " +
            "Your training is irregular, but no study was found to explain its effect.",
            answerText);
    }

    // Input: plateau, one active flag, no insights.
    // Expected: says that no explanation was found, names the flag, and says that no study was found to explain it.
    [Fact]
    public void Build_WithPlateauAndUnsupportedFlag_NamesTheFlagWithoutAStudy()
    {
        var result = CreateResult(
            AnalysisStatus.Plateau,
            isLowVolume: true,
            isIrregular: false
        );
        var insights = CreateInsights();
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "You've reached a plateau: there is no clear progress in your recent data. " +
            "No explanation found. " +
            "Your weekly volume is low, but no study was found to explain its effect.",
            answerText);
    }

    // Input: progressing, one active flag, no insights.
    // Expected: says that there is no plateau, names the flag, and says that no study was found to explain it.
    [Fact]
    public void Build_WithProgressAndUnsupportedFlag_NamesTheFlagWithoutAStudy()
    {
        var result = CreateResult(
            AnalysisStatus.Progressing,
            isLowVolume: true,
            isIrregular: false
        );
        var insights = CreateInsights();
        
        var answerText = AnswerText.Build(result, insights);

        Assert.Equal(
            "There is no plateau: your estimated strength is improving. " +
            "Your weekly volume is low, but no study was found to explain its effect.",
            answerText);
    }
}
