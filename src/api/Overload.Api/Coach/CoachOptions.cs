using System.ComponentModel.DataAnnotations;

namespace Overload.Api.Coach;

/// <summary>
/// Settings for the AI coach, bound to the "Coach" section and validated at startup.
/// The analysis limits are product choices, not values taken from research
/// (see docs/ai-coach-decisions.md).
/// </summary>
public class CoachOptions
{
    public const string SectionName = "Coach";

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

    /// <summary>How many study summaries the search returns.</summary>
    [Range(1, 20)]
    public int RetrievedStudies { get; set; } = 3;

    [Required]
    public string ChatModel { get; set; } = "claude-opus-5-6";

    [Required]
    public string EmbeddingModel { get; set; } = "text-embedding-3-small";
}
