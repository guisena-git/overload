using OpenAI.Embeddings;

namespace Overload.Api.Coach.Search;

/// <summary>Creates the vectors with OpenAI, using the model set in <see cref="CoachOptions.EmbeddingModel"/>.</summary>
public class OpenAITextEmbedder(EmbeddingClient client) : ITextEmbedder
{
    private readonly EmbeddingClient _client = client;

    public async Task<IReadOnlyList<ReadOnlyMemory<float>>> EmbedAsync(
        IReadOnlyList<string> texts, CancellationToken cancellationToken = default)
    {
        var response = await _client.GenerateEmbeddingsAsync(texts, cancellationToken: cancellationToken);

        return response.Value.Select(embbededTexts => embbededTexts.ToFloats()).ToList();
    }
}
