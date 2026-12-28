namespace Overload.Api.Coach.Analysis;

/// <summary>Calculates the stats of one comparison period.</summary>
public static class PeriodCalculator
{
    /// <summary>Calculates the stats of the period that begins at <paramref name="start"/>.</summary>
    /// <remarks>
    /// The period lasts <see cref="AnalysisLimits.ComparisonWeeks"/> weeks.
    /// The start is inclusive and the end is exclusive.
    /// </remarks>
    public static PeriodStats Calculate(
        IEnumerable<WorkoutEntry> workouts,
        DateTimeOffset start,
        AnalysisLimits limits)
    {
        var end = start.AddDays(limits.ComparisonWeeks * 7);

        var periodWorkouts = workouts
            .Where(w => w.StartedAt >= start && w.StartedAt < end)
            .Where(w => w.Sets.Any(s => !s.IsWarmup && s.Reps > 0))
            .ToList();

        var workoutWeeks = workouts
            .Where(w => w.StartedAt >= start && w.StartedAt < end)
            .Where(w => w.Sets.Any(s => !s.IsWarmup && s.Reps > 0))
            .Select(w => (w.StartedAt - start).Days / 7)
            .Distinct()
            .Count();

        var emptyWeeks = limits.ComparisonWeeks - workoutWeeks;

        var workingSets = periodWorkouts.SelectMany(w => w.Sets).Where(s => !s.IsWarmup && s.Reps > 0).ToList();
        var workingSetsPerTrainedWeek = workoutWeeks > 0 ? (decimal) workingSets.Count / workoutWeeks : 0m;
        var bestOneRepMaxKg = OneRepMax.BestEstimate(workingSets, limits);

        return new PeriodStats
        {
            BestOneRepMaxKg = bestOneRepMaxKg,
            Sessions = periodWorkouts.Count,
            EmptyWeeks = emptyWeeks,
            WorkingSetsPerTrainedWeek = workingSetsPerTrainedWeek
        };
    }
}
