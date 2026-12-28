using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Tests.Coach.Analysis;

public class TrainingAnalyzerTests
{
    private static readonly DateTimeOffset AsOf = new(2026, 12, 28, 0, 0, 0, TimeSpan.FromHours(-3));
    private static readonly AnalysisLimits Limits = new();

    /// <summary>Weeks 0-3 are the previous period, 4-7 the current one.</summary>
    private static readonly int[] AllWeeks = [0, 1, 2, 3, 4, 5, 6, 7];

    // --- Not enough data ---

    // Input: No workouts.
    // Expected: NotEnoughData, GainPercent null, both flags false.
    [Fact]
    public void Analyze_WithNoWorkouts_ReturnsNotEnoughData()
    {
        var history = History();

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.NotEnoughData, result.Status);
        Assert.Null(result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Input: 3 sessions (the minimum is 4), in weeks 0, 1 and 4.
    // Expected: NotEnoughData, GainPercent null, both flags false.
    [Fact]
    public void Analyze_WithFewerSessionsThanMinimum_ReturnsNotEnoughData()
    {
        var history = TrainingInWeeks([0, 1, 4]);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.NotEnoughData, result.Status);
        Assert.Null(result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Input: 1 workout in each of the 8 weeks, but only warm-up sets and failed sets (0 reps).
    // Expected: NotEnoughData, GainPercent null, both flags false.
    [Fact]
    public void Analyze_WithNoWorkingSets_ReturnsNotEnoughData()
    {
        var history = History(AllWeeks
            .SelectMany(week => new[] { WorkoutInWeek(week, isWarmup: true), WorkoutInWeek(week, reps: 0) })
            .ToArray());

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.NotEnoughData, result.Status);
        Assert.Null(result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Input: 1 workout in each of the 8 weeks, all working sets with 15 reps (the 1RM limit is 12).
    // Expected: NotEnoughData, GainPercent null, both flags false.
    [Fact]
    public void Analyze_WithAllSetsAboveMaxReps_ReturnsNotEnoughData()
    {
        var history = RegularTraining(reps: 15);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.NotEnoughData, result.Status);
        Assert.Null(result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Input: 4 sessions, all in the previous period (weeks 0-3) or all in the current one (weeks 4-7).
    // Expected: NotEnoughData, GainPercent null, both flags false.
    [Theory]
    [InlineData(new[] { 0, 1, 2, 3 })]
    [InlineData(new[] { 4, 5, 6, 7 })]
    public void Analyze_WithDataInOnlyOnePeriod_ReturnsNotEnoughData(int[] weeks)
    {
        var history = TrainingInWeeks(weeks);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.NotEnoughData, result.Status);
        Assert.Null(result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
        
    }

    // Input: 4 sessions (exactly the minimum), in weeks 0, 1, 4 and 5, 100 kg -> 110 kg.
    // Expected: Progressing, GainPercent 10, IsIrregular true (4 empty weeks), IsLowVolume false.
    [Fact]
    public void Analyze_WithExactlyMinimumSessions_ReturnsProgressing()
    {
        var history = TrainingInWeeks([0, 1, 4, 5], previousKg: 100m, currentKg: 110m);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Progressing, result.Status);
        Assert.Equal(10m, result.GainPercent);
        Assert.True(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // --- Regular training, normal volume ---

    // Current weight in kg (the previous one is 100), expected gain in percent.
    public static TheoryData<decimal, decimal> ProgressCases => new()
    {
        { 110m, 10m },
        { 102m, 2m } // Exactly the limit
    };

    // Input: All 8 weeks, 6 sets each, a gain of 2% or more.
    // Expected: Progressing, GainPercent from the data, both flags false.
    [Theory]
    [MemberData(nameof(ProgressCases))]
    public void Analyze_WithProgress_ReturnsProgressing(decimal currentKg, decimal expectedGain)
    {
        var history = RegularTraining(previousKg: 100m, currentKg: currentKg);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Progressing, result.Status);
        Assert.Equal(expectedGain, result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Current weight in kg (the previous one is 100), expected gain in percent.
    public static TheoryData<decimal, decimal> PlateauCases => new()
    {
        { 101.9m, 1.9m }, // Just below the limit
        { 101m, 1m },
        { 95m, -5m } // Got weaker
    };

    // Input: All 8 weeks, 6 sets each, a gain below 2%.
    // Expected: Plateau, GainPercent from the data, both flags false.
    [Theory]
    [MemberData(nameof(PlateauCases))]
    public void Analyze_WithoutProgress_ReturnsPlateau(decimal currentKg, decimal expectedGain)
    {
        var history = RegularTraining(previousKg: 100m, currentKg: currentKg);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Plateau, result.Status);
        Assert.Equal(expectedGain, result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // --- Irregular training, normal volume ---

    // Input: No workouts in weeks 0, 4 and 5 (3 empty weeks), 6 sets each, 100 kg -> 110 kg.
    // Expected: Progressing, GainPercent 10, IsIrregular true, IsLowVolume false.
    [Fact]
    public void Analyze_WithProgressAndIrregularTraining_ReturnsProgressingAndIrregular()
    {
        var history = IrregularTraining(previousKg: 100m, currentKg: 110m);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Progressing, result.Status);
        Assert.Equal(10m, result.GainPercent);
        Assert.True(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Input: No workouts in weeks 0, 4 and 5 (3 empty weeks), 6 sets each, 100 kg -> 101 kg.
    // Expected: Plateau, GainPercent 1, IsIrregular true, IsLowVolume false.
    [Fact]
    public void Analyze_WithoutProgressAndIrregularTraining_ReturnsPlateauAndIrregular()
    {
        var history = IrregularTraining(previousKg: 100m, currentKg: 101m);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Plateau, result.Status);
        Assert.Equal(1m, result.GainPercent);
        Assert.True(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // Input: No workouts in weeks 0 and 4 (2 empty weeks, just below the limit of 3).
    // Expected: IsIrregular false.
    [Fact]
    public void Analyze_WithTwoEmptyWeeks_IsNotIrregular()
    {
        var history = TrainingInWeeks([1, 2, 3, 5, 6, 7], previousKg: 100m, currentKg: 110m);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Progressing, result.Status);
        Assert.Equal(10m, result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.False(result.IsLowVolume);
    }

    // --- Regular training, low volume ---

    // Input: All 8 weeks, 4 or 5 sets each (5 is exactly the limit), 100 kg -> 110 kg.
    // Expected: Progressing, GainPercent 10, IsIrregular false, IsLowVolume true.
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void Analyze_WithProgressAndLowVolume_ReturnsProgressingAndLowVolume(int sets)
    {
        var history = RegularTraining(previousKg: 100m, currentKg: 110m, sets: sets);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Progressing, result.Status);
        Assert.Equal(10m, result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.True(result.IsLowVolume);
    }

    // Input: All 8 weeks, 4 or 5 sets each (5 is exactly the limit), 100 kg -> 101 kg.
    // Expected: Plateau, GainPercent 1, IsIrregular false, IsLowVolume true.
    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void Analyze_WithoutProgressAndLowVolume_ReturnsPlateauAndLowVolume(int sets)
    {
        var history = RegularTraining(previousKg: 100m, currentKg: 101m, sets: sets);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Plateau, result.Status);
        Assert.Equal(1m, result.GainPercent);
        Assert.False(result.IsIrregular);
        Assert.True(result.IsLowVolume);
    }

    // Input: 4 sets in each of the weeks 0-3, 6 sets in each of the weeks 4-7.
    // Expected: IsLowVolume false.
    [Fact]
    public void Analyze_WithLowVolumeOnlyInPreviousPeriod_IsNotLowVolume()
    {
        var history = History(AllWeeks
            .SelectMany(week => new[] { WorkoutInWeek(week, sets: week < 4 ? 4 : 6) })
            .ToArray());
        
        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.False(result.IsLowVolume);
    }

    // --- Irregular training, low volume ---

    // Input: No workouts in weeks 0, 4 and 5 (3 empty weeks), 4 sets each, 100 kg -> 110 kg.
    // Expected: Progressing, GainPercent 10, both flags true.
    [Fact]
    public void Analyze_WithProgressIrregularTrainingAndLowVolume_ReturnsProgressingAndBothFlags()
    {
        var history = IrregularTraining(previousKg: 100m, currentKg: 110m, sets: 4);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Progressing, result.Status);
        Assert.Equal(10m, result.GainPercent);
        Assert.True(result.IsIrregular);
        Assert.True(result.IsLowVolume);
    }

    // Input: No workouts in weeks 0, 4 and 5 (3 empty weeks), 4 sets each, 100 kg -> 101 kg.
    // Expected: Plateau, GainPercent 1, both flags true.
    [Fact]
    public void Analyze_WithoutProgressIrregularTrainingAndLowVolume_ReturnsPlateauAndBothFlags()
    {
        var history = IrregularTraining(previousKg: 100m, currentKg: 101m, sets: 4);

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(AnalysisStatus.Plateau, result.Status);
        Assert.Equal(1m, result.GainPercent);
        Assert.True(result.IsIrregular);
        Assert.True(result.IsLowVolume);
    }

    // --- Period boundaries ---

    // Input: 4 workouts, at AsOf -56 days, -28 days, -1 day and at AsOf itself.
    // Expected: PreviousPeriod has 1 session, CurrentPeriod has 2. The workout at AsOf is not counted.
    [Fact]
    public void Analyze_WithWorkoutsOnTheBoundaries_AssignsThemToTheRightPeriod()
    {
        var history = History(
            WorkoutAt(AsOf.AddDays(-56)),
            WorkoutAt(AsOf.AddDays(-28)),
            WorkoutAt(AsOf.AddDays(-1)),
            WorkoutAt(AsOf)
        );

        var result = TrainingAnalyzer.Analyze(history, Limits);

        Assert.Equal(1, result.PreviousPeriod.Sessions);
        Assert.Equal(2, result.CurrentPeriod.Sessions);
    }

    /// <summary>One workout in each of the 8 weeks.</summary>
    private static ExerciseHistory RegularTraining(
        decimal previousKg = 100m, decimal currentKg = 100m, int sets = 6, int reps = 1) =>
        TrainingInWeeks(AllWeeks, previousKg, currentKg, sets, reps);

    /// <summary>No workouts in weeks 0, 4 and 5: 3 empty weeks, split between both periods.</summary>
    private static ExerciseHistory IrregularTraining(
        decimal previousKg = 100m, decimal currentKg = 100m, int sets = 6, int reps = 1) =>
        TrainingInWeeks([1, 2, 3, 6, 7], previousKg, currentKg, sets, reps);

    /// <summary>One workout in each given week, with one weight for each period.</summary>
    private static ExerciseHistory TrainingInWeeks(
        int[] weeks, decimal previousKg = 100m, decimal currentKg = 100m, int sets = 6, int reps = 1) =>
        History(weeks
            .Select(week => WorkoutInWeek(week, week < 4 ? previousKg : currentKg, sets, reps))
            .ToArray());

    private static ExerciseHistory History(params WorkoutEntry[] workouts) =>
        new() { Exercise = "Bench Press", AsOf = AsOf, Workouts = workouts };

    /// <summary>Creates a workout in the given week: 0-3 are the previous period, 4-7 the current one.</summary>
    private static WorkoutEntry WorkoutInWeek(
        int week, decimal weightKg = 100m, int sets = 6, int reps = 1, bool isWarmup = false) =>
        WorkoutAt(AsOf.AddDays(-56 + week * 7 + 1), weightKg, sets, reps, isWarmup);

    /// <summary>Creates a workout with identical sets. With 1 rep, the 1RM is the weight itself.</summary>
    private static WorkoutEntry WorkoutAt(
        DateTimeOffset startedAt, decimal weightKg = 100m, int sets = 6, int reps = 1, bool isWarmup = false) =>
        new()
        {
            StartedAt = startedAt,
            Sets = Enumerable.Range(0, sets)
                .Select(_ => new SetEntry { Reps = reps, WeightKg = weightKg, IsWarmup = isWarmup })
                .ToList()
        };
}
