namespace Overload.Api.Coach.Analysis;

/// <summary>The status, the flags and the numbers behind them.</summary>
public record AnalysisResult
{
    public required AnalysisStatus Status { get; init; }
    public required bool IsIrregular { get; init; }
    public required bool IsLowVolume { get; init; }
    public required PeriodStats PreviousPeriod { get; init; }
    public required PeriodStats CurrentPeriod { get; init; }
    public required decimal? GainPercent { get; init; }
}
