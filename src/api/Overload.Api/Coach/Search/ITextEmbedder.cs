namespace Overload.Api.Coach.Search;

/// <summary>Turns texts into vectors, so that texts with a similar meaning get similar vectors.</summary>
public interface ITextEmbedder
{
    /// <summary>Returns one vector for each text, in the same order.</summary>
    Task<IReadOnlyList<ReadOnlyMemory<float>>> EmbedAsync(
        IReadOnlyList<string> texts, CancellationToken cancellationToken = default);
}
