using System.ComponentModel.DataAnnotations;

namespace Overload.Api.Coach;

/// <summary>
/// Settings for the AI coach, bound to the "Coach" section and validated at startup
/// (see docs/ai-coach-decisions.md).
/// </summary>
public class CoachOptions
{
    public const string SectionName = "Coach";

    /// <summary>How many study summaries the search returns.</summary>
    [Range(1, 20)]
    public int RetrievedStudies { get; set; } = 3;

    [Required]
    public string ChatModel { get; set; } = "claude-opus-5-6";

    [Required]
    public string EmbeddingModel { get; set; } = "text-embedding-3-small";
}
