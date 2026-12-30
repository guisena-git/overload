namespace Overload.Api.Coach.Search;

/// <summary>Measures whether two vectors point in the same direction, ignoring their length.</summary>
public static class CosineSimilarity
{
    /// <summary>Returns a value from -1 (opposite directions) to 1 (same direction).</summary>
    /// <exception cref="ArgumentException">The vectors have different lengths, one of them only zeros or one of them is empty.</exception>
    public static double Calculate(ReadOnlySpan<float> first, ReadOnlySpan<float> second)
    {
        if (first.Length != second.Length)
            throw new ArgumentException("Vectors must have the same length.");

        if (first.Length == 0)
            throw new ArgumentException("Vectors cannot be empty.");

        double dotProduct = 0;
        double firstMagnitudeSquared = 0;
        double secondMagnitudeSquared = 0;

        for (int i = 0; i < first.Length; i++)
        {
            dotProduct += (double) first[i] * second[i];
            firstMagnitudeSquared += (double) first[i] * first[i];
            secondMagnitudeSquared += (double) second[i] * second[i];
        }

        if (firstMagnitudeSquared == 0 || secondMagnitudeSquared == 0)
            throw new ArgumentException("Vectors cannot contain only zeros.");

        return dotProduct / Math.Sqrt(firstMagnitudeSquared * secondMagnitudeSquared);
    }
}
