using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Tests.Coach.Analysis;

public class SampleWorkoutsTests
{
    private static readonly AnalysisLimits Limits = new();

    // Input: each sample file.
    // Expected: the status and both flags of that file.
    [Theory]
    [InlineData("plateau-no-flags.json", AnalysisStatus.Plateau, false, false)]
    [InlineData("low-volume.json", AnalysisStatus.Plateau, false, true)]
    [InlineData("irregular-training.json", AnalysisStatus.Plateau, true, false)]
    [InlineData("low-volume-irregular-training.json", AnalysisStatus.Plateau, true, true)]
    [InlineData("progressing.json", AnalysisStatus.Progressing, false, false)]
    [InlineData("progressing-irregular-training-low-volume.json", AnalysisStatus.Progressing, true, true)]
    [InlineData("progressing-irregular-training.json", AnalysisStatus.Progressing, true, false)]
    [InlineData("progressing-low-volume.json", AnalysisStatus.Progressing, false, true)]
    [InlineData("little-data.json", AnalysisStatus.NotEnoughData, false, false)]
    public void Analyze_WithSampleWorkouts_ReturnsExpectedStatusAndFlags(string fileName, AnalysisStatus expectedStatus, bool isIrregular, bool isLowVolume)
    {
        var history = SampleWorkouts.Load(fileName);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(expectedStatus, result.Status);
        Assert.Equal(isIrregular, result.IsIrregular);
        Assert.Equal(isLowVolume, result.IsLowVolume);
    }

    // Input: progressing.json.
    // Expected: GainPercent equals 8.
    [Fact]
    public void Analyze_WithProgressingSample_ReturnsGainOfAboutEightPercent()
    {
        var history = SampleWorkouts.Load("progressing.json");

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(8m, result.GainPercent);
    }
}
