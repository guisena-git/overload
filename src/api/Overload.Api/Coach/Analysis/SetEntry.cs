namespace Overload.Api.Coach.Analysis;

/// <summary>The minimum data the analysis needs from one set. Not a database entity.</summary>
public record SetEntry
{
    public required int Reps { get; init; }
    public required decimal WeightKg { get; init; }
    public required bool IsWarmup { get; init; }
}
