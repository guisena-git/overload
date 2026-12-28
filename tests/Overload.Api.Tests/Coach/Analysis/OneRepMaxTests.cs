using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Tests.Coach.Analysis;

public class OneRepMaxTests
{
    [Fact]
    public void Estimate_WithOneRep_ReturnsTheWeight()
    {
        var weight = 100m;
        var reps = 1;

        var result = OneRepMax.Estimate(weight, reps);

        Assert.Equal(weight, result);
    }

    [Fact]
    public void Estimate_WithSixReps_UsesEpley()
    {
        var weight = 100m;
        var reps = 6;

        var result = OneRepMax.Estimate(weight, reps);

        Assert.Equal(120m, result);
    }

    [Fact]
    public void Estimate_WithTwelveReps_UsesEpley()
    {
        var weight = 100m;
        var reps = 12;

        var result = OneRepMax.Estimate(weight, reps);

        Assert.Equal(140m, result);
    }

    [Fact]
    public void Estimate_WithZeroReps_Throws()
    {
        var weight = 100m;
        var reps = 0;

        Assert.Throws<ArgumentOutOfRangeException>(() => OneRepMax.Estimate(weight, reps));
    }

    [Fact]
    public void BestEstimate_WithValidSets_ReturnsBestEstimate()
    {
        var sets = new List<SetEntry>
        {
            new() { Reps = 5, WeightKg = 100, IsWarmup = false },
            new() { Reps = 10, WeightKg = 90, IsWarmup = false },
            new() { Reps = 15, WeightKg = 120, IsWarmup = false }, // This one should be ignored due to MaxRepsForOneRepMaxEstimate
            new() { Reps = 5, WeightKg = 200, IsWarmup = true } // This one should be ignored because it's a warmup
        };
        var limits = new AnalysisLimits { MaxRepsForOneRepMaxEstimate = 12 };

        var result = OneRepMax.BestEstimate(sets, limits);

        Assert.Equal(120m, result);
    }

    [Fact]
    public void BestEstimate_WithAllWarmupSets_ReturnsNull()
    {
        var sets = new List<SetEntry>
        {
            new() { Reps = 5, WeightKg = 100, IsWarmup = true },
            new() { Reps = 10, WeightKg = 80, IsWarmup = true }
        };
        var limits = new AnalysisLimits { MaxRepsForOneRepMaxEstimate = 12 };

        var result = OneRepMax.BestEstimate(sets, limits);

        Assert.Null(result);
    }

    [Fact]
    public void BestEstimate_WithAllSetsAboveMaxReps_ReturnsNull()
    {
        var sets = new List<SetEntry>
        {
            new() { Reps = 15, WeightKg = 100, IsWarmup = false },
            new() { Reps = 20, WeightKg = 80, IsWarmup = false }
        };
        var limits = new AnalysisLimits { MaxRepsForOneRepMaxEstimate = 12 };

        var result = OneRepMax.BestEstimate(sets, limits);

        Assert.Null(result);
    }

    [Fact]
    public void BestEstimate_WithFailedSet_ReturnsBestEstimate()
    {
        var sets = new List<SetEntry>
        {
            new() { Reps = 5, WeightKg = 100, IsWarmup = false },
            new() { Reps = 10, WeightKg = 90, IsWarmup = false },
            new() { Reps = 0, WeightKg = 120, IsWarmup = false } // This one should be ignored because it's a failed set
        };
        var limits = new AnalysisLimits { MaxRepsForOneRepMaxEstimate = 12 };

        var result = OneRepMax.BestEstimate(sets, limits);

        Assert.Equal(120m, result);
    }

    [Fact]
    public void BestEstimate_OnExactLimit_ReturnsBestEstimate()
    {
        var sets = new List<SetEntry>
        {
            new() { Reps = 12, WeightKg = 100, IsWarmup = false },
            new() { Reps = 10, WeightKg = 90, IsWarmup = false }
        };
        var limits = new AnalysisLimits { MaxRepsForOneRepMaxEstimate = 12 };

        var result = OneRepMax.BestEstimate(sets, limits);

        Assert.Equal(140m, result);
    }
}
