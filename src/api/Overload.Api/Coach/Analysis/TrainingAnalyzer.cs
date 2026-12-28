namespace Overload.Api.Coach.Analysis;

/// <summary>Compares the two most recent periods of one exercise.</summary>
public static class TrainingAnalyzer
{
    /// <summary>Returns the status, the flags and the gain for the given history.</summary>
    public static AnalysisResult Analyze(ExerciseHistory history, AnalysisLimits limits)
    {
        var previousPeriodStart = history.AsOf.AddDays(-limits.ComparisonWeeks*7*2);
        var currentPeriodStart = history.AsOf.AddDays(-limits.ComparisonWeeks*7);

        var previousPeriod = PeriodCalculator.Calculate(history.Workouts, previousPeriodStart, limits);
        var currentPeriod = PeriodCalculator.Calculate(history.Workouts, currentPeriodStart, limits);

        var hasMinimumTotalSessions = previousPeriod.Sessions + currentPeriod.Sessions >= limits.MinimumSessions;

        decimal? gainPercent = null;
        if (
            previousPeriod.BestOneRepMaxKg.HasValue 
            && currentPeriod.BestOneRepMaxKg.HasValue 
            && hasMinimumTotalSessions
        )
        {
            gainPercent = (currentPeriod.BestOneRepMaxKg.Value - previousPeriod.BestOneRepMaxKg.Value) / previousPeriod.BestOneRepMaxKg.Value * 100;
        }

        var status = gainPercent.HasValue
            ? (gainPercent.Value >= limits.PlateauThresholdPercent) 
                ? AnalysisStatus.Progressing 
                : AnalysisStatus.Plateau
            : AnalysisStatus.NotEnoughData;

        var isIrregular = 
            previousPeriod.EmptyWeeks + currentPeriod.EmptyWeeks >= limits.IrregularEmptyWeeks;
        
        var isLowVolume = currentPeriod.WorkingSetsPerTrainedWeek <= limits.LowVolumeWeeklySets;

        return new AnalysisResult
        {
            Status = status,
            IsIrregular =
                status != AnalysisStatus.NotEnoughData && isIrregular,
            IsLowVolume =
                status != AnalysisStatus.NotEnoughData && isLowVolume,
            PreviousPeriod = previousPeriod,
            CurrentPeriod = currentPeriod,
            GainPercent = gainPercent
        };
    }
}
