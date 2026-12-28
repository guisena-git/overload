using System.Text.Json;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Tests.Coach.Analysis;

/// <summary>Reads the fictional workouts of the AI coach (see docs/ai-coach-decisions.md).</summary>
internal static class SampleWorkouts
{
    /// <summary>Loads one file by name. Fields the analysis does not use are ignored.</summary>
    public static ExerciseHistory Load(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Coach", "SampleWorkouts", fileName);

        return JsonSerializer.Deserialize<ExerciseHistory>(File.ReadAllText(path), JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException($"The sample file '{fileName}' is empty.");
    }
}
