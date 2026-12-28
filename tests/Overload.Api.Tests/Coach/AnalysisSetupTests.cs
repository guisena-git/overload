using Microsoft.Extensions.Options;
using Overload.Api.Coach;

namespace Overload.Api.Tests.Coach;

public class AnalysisSetupTests
{
    [Theory]
    [InlineData("Analysis:ComparisonWeeks", "0", nameof(AnalysisLimits.ComparisonWeeks))]
    [InlineData("Analysis:ComparisonWeeks", "27", nameof(AnalysisLimits.ComparisonWeeks))]
    [InlineData("Analysis:PlateauThresholdPercent", "-1", nameof(AnalysisLimits.PlateauThresholdPercent))]
    [InlineData("Analysis:PlateauThresholdPercent", "101", nameof(AnalysisLimits.PlateauThresholdPercent))]
    [InlineData("Analysis:MinimumSessions", "0", nameof(AnalysisLimits.MinimumSessions))]
    [InlineData("Analysis:IrregularEmptyWeeks", "0", nameof(AnalysisLimits.IrregularEmptyWeeks))]
    [InlineData("Analysis:IrregularEmptyWeeks", "53", nameof(AnalysisLimits.IrregularEmptyWeeks))]
    [InlineData("Analysis:LowVolumeWeeklySets", "0", nameof(AnalysisLimits.LowVolumeWeeklySets))]
    [InlineData("Analysis:LowVolumeWeeklySets", "31", nameof(AnalysisLimits.LowVolumeWeeklySets))]
    [InlineData("Analysis:MaxRepsForOneRepMaxEstimate", "0", nameof(AnalysisLimits.MaxRepsForOneRepMaxEstimate))]
    [InlineData("Analysis:MaxRepsForOneRepMaxEstimate", "31", nameof(AnalysisLimits.MaxRepsForOneRepMaxEstimate))]
    public void Startup_WithInvalidSetting_Fails(string settingName, string value, string propertyName)
    {
        var exception = Assert.Throws<OptionsValidationException>(
            () => StartupValidation.Run(settingName, value));

        Assert.Contains(propertyName, exception.Message);
    }
}
