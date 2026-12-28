namespace Overload.Api.Coach.Analysis;

/// <summary>The minimum data the analysis needs from one workout: only the sets of the analyzed exercise. Not a database entity.</summary>
public record WorkoutEntry
{
    public required DateTimeOffset StartedAt { get; init; }
    public required IReadOnlyList<SetEntry> Sets { get; init; }
}
