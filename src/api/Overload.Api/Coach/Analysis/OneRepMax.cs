namespace Overload.Api.Coach.Analysis;

/// <summary>Estimates the one-rep max (1RM): the most weight that could be lifted once.</summary>
public static class OneRepMax
{
    /// <summary>Estimates the 1RM, in kg, from one set.</summary>
    public static decimal Estimate(decimal weightKg, int reps)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(reps, 1);
        
        if (reps == 1)
        {
            return weightKg;
        }

        return weightKg * (1 + (decimal)reps / 30);
    }

    /// <summary>Estimates the best 1RM, in kg, from a collection of sets.</summary>
    /// <remarks>Ignores warmup sets, sets with reps above the limit and failed sets (reps = 0).</remarks>
    /// <remarks>Returns null if there are no valid sets.</remarks>
    public static decimal? BestEstimate(IEnumerable<SetEntry> sets, AnalysisLimits limits)
    {
        var best = sets
            .Where(set => !set.IsWarmup)
            .Where(set => set.Reps > 0)
            .Where(set => set.Reps <= limits.MaxRepsForOneRepMaxEstimate)
            .Select(set => Estimate(set.WeightKg, set.Reps))
            .DefaultIfEmpty()
            .Max();

        return best > 0 ? best : null;
    }
}
