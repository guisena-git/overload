using Overload.Api.Coach;
using Overload.Api.Coach.Analysis;
using Overload.Api.Coach.Insights;
using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach;

/// <summary>Returns insights chosen by the test, so no API key is needed.</summary>
internal sealed class FakeCoachModel : ICoachModel
{
    private readonly List<(AnalysisResult Result, IReadOnlyList<StudyMatch> Matches)> _calls = [];

    /// <summary>What the model received in each call, including the calls that failed.</summary>
    public IReadOnlyList<(AnalysisResult Result, IReadOnlyList<StudyMatch> Matches)> Calls => _calls;

    /// <summary>The token received in the last call.</summary>
    public CancellationToken LastCancellationToken { get; private set; }

    /// <summary>The insights returned by every call. Empty by default.</summary>
    public IReadOnlyList<InsightDraft> Drafts { get; set; } = [];

    /// <summary>When true, every call throws <see cref="CoachUnavailableException"/>.</summary>
    public bool Fails { get; set; }

    public Task<IReadOnlyList<InsightDraft>> AskModelAsync(
        AnalysisResult result, IReadOnlyList<StudyMatch> matches, CancellationToken cancellationToken = default)
    {
        _calls.Add((result, matches));
        LastCancellationToken = cancellationToken;

        return Fails
            ? Task.FromException<IReadOnlyList<InsightDraft>>(
                new CoachUnavailableException("Simulated model failure."))
            : Task.FromResult(Drafts);
    }
}
