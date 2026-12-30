namespace Overload.Api.Coach.Search;

/// <summary>Our summary of one published study, with the details needed to cite it.</summary>
public record Study
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Authors { get; init; }
    public required string Journal { get; init; }
    public required int Year { get; init; }
    public required string Url { get; init; }
    public required string License { get; init; }
    public required string LicenseUrl { get; init; }
    public required string Status { get; init; }
    public required string Summary { get; init; }
}