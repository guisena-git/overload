using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Tests.Coach.Analysis;

public class PeriodCalculatorTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 30, 0, 0, 0, TimeSpan.FromHours(-3));
    private static readonly AnalysisLimits Limits = new();

    [Fact]
    public void Calculate_WithNoWorkouts_ReturnsEmptyStats()
    {
        var workouts = new List<WorkoutEntry>();

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Null(result.BestOneRepMaxKg);
        Assert.Equal(0, result.Sessions);
        Assert.Equal(4, result.EmptyWeeks);
        Assert.Equal(0m, result.WorkingSetsPerTrainedWeek);
    }

    [Fact]
    public void Calculate_WithWorkoutsOnTheBoundaries_IncludesStartAndExcludesEnd()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WorkingSet()), // Start
            WorkoutOnDay(Limits.ComparisonWeeks * 7 - 1, WorkingSet()), // Last day of the period
            WorkoutOnDay(Limits.ComparisonWeeks * 7, WorkingSet()) // First day outside the period
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(2, result.Sessions);
    }

    [Fact]
    public void Calculate_WithTwoWorkoutsInTheSameWeek_CountsOneTrainedWeek()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WorkingSet()),
            WorkoutOnDay(1, WorkingSet())
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(3, result.EmptyWeeks);
        Assert.Equal(2m, result.WorkingSetsPerTrainedWeek);
    }

    [Fact]
    public void Calculate_WithDifferentSetsPerWeek_ReturnsDecimalAverage()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WorkingSet(), WorkingSet()),
            WorkoutOnDay(7, WorkingSet(), WorkingSet())
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(2, result.EmptyWeeks);
        Assert.Equal(2m, result.WorkingSetsPerTrainedWeek);
    }

    [Fact]
    public void Calculate_WithOnlyWarmupAndFailedSets_DoesNotCountTheWorkout()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WarmupSet(), FailedSet()),
            WorkoutOnDay(7, WarmupSet(), FailedSet())
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(4, result.EmptyWeeks);
        Assert.Equal(0m, result.WorkingSetsPerTrainedWeek);
        Assert.Equal(0, result.Sessions);
    }

    [Fact]
    public void Calculate_WithSetsAboveMaxReps_CountsSetsWithoutOneRepMax()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WorkingSet(reps: 15), WorkingSet(reps: 20)),
            WorkoutOnDay(7, WorkingSet(reps: 25), WorkingSet(reps: 30))
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(2, result.EmptyWeeks);
        Assert.Equal(2m, result.WorkingSetsPerTrainedWeek);
        Assert.Null(result.BestOneRepMaxKg);
    }

    [Fact]
    public void Calculate_DifferentSetsPerWeek_ReturnsDecimalAverage()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WorkingSet(), WorkingSet(), WorkingSet()),
            WorkoutOnDay(7, WorkingSet(), WorkingSet())
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(2, result.EmptyWeeks);
        Assert.Equal(2.5m, result.WorkingSetsPerTrainedWeek);
    }

    [Fact]
    public void Calculate_TwoWorkoutsInTheSameWeek_CountsOneTrainedWeekWithTwoSessions()
    {
        var workouts = new List<WorkoutEntry>
        {
            WorkoutOnDay(0, WorkingSet()),
            WorkoutOnDay(1, WorkingSet())
        };

        var result = PeriodCalculator.Calculate(workouts, Start, Limits);

        Assert.Equal(3, result.EmptyWeeks);
        Assert.Equal(2m, result.WorkingSetsPerTrainedWeek);
        Assert.Equal(2, result.Sessions);
    }
    /// <summary>Creates a workout that starts the given number of days after <see cref="Start"/>.</summary>
    private static WorkoutEntry WorkoutOnDay(int day, params SetEntry[] sets) =>
        new() { StartedAt = Start.AddDays(day), Sets = sets };

    private static SetEntry WorkingSet(int reps = 6, decimal weightKg = 100m) =>
        new() { Reps = reps, WeightKg = weightKg, IsWarmup = false };

    private static SetEntry FailedSet(int reps = 0, decimal weightKg = 100m) =>
        new() { Reps = reps, WeightKg = weightKg, IsWarmup = false };

    private static SetEntry WarmupSet() =>
        new() { Reps = 10, WeightKg = 40m, IsWarmup = true };
}
