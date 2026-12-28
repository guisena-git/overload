namespace Overload.Api.Coach.Analysis;

/// <summary>The minimum data needed to analyze one exercise: its workouts up to the date of the analysis. Not a database entity.</summary>
public record ExerciseHistory
{
    public required string Exercise { get; init; }
    /// <summary>The date of the analysis. It is the exclusive end of the current period.</summary>
    public required DateTimeOffset AsOf { get; init; }
    public required IReadOnlyList<WorkoutEntry> Workouts { get; init; }
}
