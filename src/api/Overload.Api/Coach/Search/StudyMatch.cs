namespace Overload.Api.Coach.Search;

/// <summary>A study found by the search, with its cosine similarity to the analysis.</summary>
public record StudyMatch(Study Study, double Score);
