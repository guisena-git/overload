using System.ComponentModel.DataAnnotations;

namespace Overload.Api.Coach;

/// <summary>
/// Settings for the AI coach, bound to the "Analysis" section and validated at startup.
/// The analysis limits are product choices, not values taken from research
/// (see docs/ai-coach-decisions.md).
/// </summary>
public class AnalysisLimits
{
    public const string SectionName = "Analysis";

    /// <summary>Length of each of the two periods compared: the most recent one and the one before it.</summary>
    [Range(1, 26)]
    public int ComparisonWeeks { get; set; } = 4;

    /// <summary>A gain in estimated 1RM below this percentage counts as a plateau.</summary>
    [Range(0, 100)]
    public decimal PlateauThresholdPercent { get; set; } = 2;

    /// <summary>With fewer sessions than this across both periods, there is not enough data.</summary>
    [Range(1, int.MaxValue)]
    public int MinimumSessions { get; set; } = 4;

    /// <summary>With at least this many weeks without a session across both periods, training is irregular.</summary>
    [Range(1, 52)]
    public int IrregularEmptyWeeks { get; set; } = 3;

    /// <summary>At or below this many working sets per trained week, volume is low.</summary>
    [Range(1, 30)]
    public int LowVolumeWeeklySets { get; set; } = 5;

    /// <summary>Above this number of reps the sets are ignored for 1RM estimations.</summary>
    [Range(1, 30)]
    public int MaxRepsForOneRepMaxEstimate { get; set; } = 12;
}
