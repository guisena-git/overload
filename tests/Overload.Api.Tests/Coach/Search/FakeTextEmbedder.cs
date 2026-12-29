using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach.Search;

/// <summary>Returns vectors chosen by the test, so no API key is needed.</summary>
/// <param name="vectorsByPhrase">The vector for each text, found by a phrase that only that text contains.</param>
internal sealed class FakeTextEmbedder(IReadOnlyDictionary<string, float[]> vectorsByPhrase) : ITextEmbedder
{
    private readonly List<string> _embeddedTexts = [];

    /// <summary>Every text embedded so far, repeated if it was embedded more than once. Failed calls don't count.</summary>
    public IReadOnlyList<string> EmbeddedTexts => _embeddedTexts;

    /// <summary>When set, the first call with a text containing this phrase fails. Later calls work.</summary>
    public string? FailOnceOnPhrase { get; set; }

    public Task<IReadOnlyList<ReadOnlyMemory<float>>> EmbedAsync(
        IReadOnlyList<string> texts, CancellationToken cancellationToken = default)
    {
        if (FailOnceOnPhrase is { } phrase && texts.Any(text => text.Contains(phrase)))
        {
            FailOnceOnPhrase = null;
            return Task.FromException<IReadOnlyList<ReadOnlyMemory<float>>>(
                new HttpRequestException("Simulated network error."));
        }

        var vectors = texts.Select(FindVector).ToList();
        _embeddedTexts.AddRange(texts);

        return Task.FromResult<IReadOnlyList<ReadOnlyMemory<float>>>(vectors);
    }

    private ReadOnlyMemory<float> FindVector(string text)
    {
        var phrases = vectorsByPhrase.Keys.Where(text.Contains).ToList();

        return phrases.Count == 1
            ? vectorsByPhrase[phrases[0]]
            : throw new InvalidOperationException(
                $"Expected one phrase to match, but {phrases.Count} did, for the text: {text}");
    }
}
