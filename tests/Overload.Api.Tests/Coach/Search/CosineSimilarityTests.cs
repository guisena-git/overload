using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach.Search;

public class CosineSimilarityTests
{
    // Inputs: [1, 2] and [2, 4], [1 , 2, 3] and [2, 4, 6].
    // Expected: 1.
    [Theory]
    [InlineData(new float[] { 1, 2 }, new float[] { 2, 4 })]
    [InlineData(new float[] { 1, 2, 3 }, new float[] { 2, 4, 6 })]
    public void Calculate_WithSameDirection_ReturnsOne(float[] first, float[] second)
    {
        var result = CosineSimilarity.Calculate(first, second);
        Assert.Equal(1, result, 0.0001);
    }

    // Input: [1, 0] and [0, 1] and [1, 0, 0] and [0, 0, 1].
    // Expected: 0.
    [Theory]
    [InlineData(new float[] { 1, 0 }, new float[] { 0, 1 })]
    [InlineData(new float[] { 1, 0, 0 }, new float[] { 0, 0, 1 })]
    public void Calculate_WithPerpendicularVectors_ReturnsZero(float[] first, float[] second)
    {
        var result = CosineSimilarity.Calculate(first, second);
        Assert.Equal(0, result, 0.0001);
    }

    // Input: [1, 0] and [-1, 0] and [1, 0, 1] and [-1, 0, 1].
    // Expected: -1.
    [Theory]
    [InlineData(new float[] { 1, 0 }, new float[] { -1, 0 })]
    [InlineData(new float[] { 0, 0, -1 }, new float[] { 0, 0, 1 })]
    public void Calculate_WithOppositeDirections_ReturnsMinusOne(float[] first, float[] second)
    {
        var result = CosineSimilarity.Calculate(first, second);
        Assert.Equal(-1, result, 0.0001);
    }

    // Input: [1, 0] and [1, 1] and [1, 0, 0] and [1, 0, 1].
    // Expected: about 0.707.
    [Theory]
    [InlineData(new float[] { 1, 0 }, new float[] { 1, 1 })]
    [InlineData(new float[] { 1, 0, 0 }, new float[] { 1, 0, 1 })]
    public void Calculate_WithDirectionsInBetween_ReturnsValueInBetween(float[] first, float[] second)
    {
        var result = CosineSimilarity.Calculate(first, second);
        Assert.Equal(0.707f, result, 0.001f);
    }

    // Input: [0, 0] and [1, 2].
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithZeroFirstVector_Throws()
    {
        var first = new float[] { 0, 0 };
        var second = new float[] { 1, 2 };
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }

    // Input: [1, 2] and [0, 0].
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithZeroSecondVector_Throws()
    {
        var first = new float[] { 1, 2 };
        var second = new float[] { 0, 0 };
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }

    // Input: [1, 0] and [1, 0, 0].
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithDifferentLengths_Throws()
    {
        var first = new float[] { 1, 0 };
        var second = new float[] { 1, 0, 0 };
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }

    // Input: Empty array and [1, 2].
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithEmptyFirstVector_Throws()
    {
        var first = Array.Empty<float>();
        var second = new float[] { 1, 2};
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }

    // Input: [1, 2] and Empty array
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithEmptySecondVector_Throws()
    {
        var first = new float[] { 1, 2 };
        var second = Array.Empty<float>();
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }

    // Input: null array and [1, 2] . (Note: In C#, a ReadOnlySpan cannot be null, but for the sake of this test, we are simulating a null input.)
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithNullFirstVector_Throws()
    {
        float[]? first = null;
        var second = new float[] { 1, 2 };
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }

    // Input: [1, 2] and null array. (Note: In C#, a ReadOnlySpan cannot be null, but for the sake of this test, we are simulating a null input.)
    // Expected: ArgumentException.
    [Fact]
    public void Calculate_WithNullSecondVector_Throws()
    {
        var first = new float[] { 1, 2 };
        float[]? second = null;
        Assert.Throws<ArgumentException>(
            () => CosineSimilarity.Calculate(first, second)
        );
    }
}
