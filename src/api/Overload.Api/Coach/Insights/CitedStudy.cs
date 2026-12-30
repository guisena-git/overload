namespace Overload.Api.Coach.Insights;

/// <summary>The study behind an insight, with what the app needs to link to it.</summary>
public record CitedStudy
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Url { get; init; }
}
