namespace Overload.Api.Coach.Analysis;

/// <summary>The numbers calculated for one comparison period.</summary>
public record PeriodStats
{
    public required decimal? BestOneRepMaxKg { get; init; }
    public required int Sessions { get; init; }
    public required int EmptyWeeks { get; init; }
    public required decimal WorkingSetsPerTrainedWeek { get; init; }
}
