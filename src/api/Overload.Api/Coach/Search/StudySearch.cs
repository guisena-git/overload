using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using Overload.Api.Coach.Analysis;

namespace Overload.Api.Coach.Search;

/// <summary>Finds the studies closest to an analysis. The study vectors are created on first use and kept in memory.</summary>
public class StudySearch(ITextEmbedder embedder, IReadOnlyList<Study> studies, IOptions<CoachOptions> options)
{
    private readonly ITextEmbedder _embedder = embedder;
    private readonly IReadOnlyList<Study> _studies = studies;
    private IReadOnlyList<ReadOnlyMemory<float>>? _studyVectors;
    private readonly CoachOptions _options = options.Value;

    /// <summary>Returns the closest studies, best match first, up to <see cref="CoachOptions.RetrievedStudies"/>.</summary>
    /// <exception cref="ArgumentException">The analysis has nothing to explain (see <see cref="SearchText"/>).</exception>
    public async Task<IReadOnlyList<StudyMatch>> FindAsync(
        AnalysisResult result, CancellationToken cancellationToken = default)
    {
        var searchText = SearchText.Build(result); 
        _studyVectors ??= await GetStudyVectorsAsync(cancellationToken);
        var searchTextList = new List<string> { searchText };
        var searchVector = await _embedder.EmbedAsync(searchTextList, cancellationToken);
        var studyMatches = new List<StudyMatch>();
        for(int i = 0; i < _studies.Count; i++)
        {
            var studyVector = _studyVectors[i];
            var score = CosineSimilarity.Calculate(searchVector[0].Span, studyVector.Span);
            studyMatches.Add(new StudyMatch(_studies[i], score));
        }
        
        return studyMatches
            .OrderByDescending(match => match.Score)
            .Take(_options.RetrievedStudies)
            .ToList();
    }

    private Task<IReadOnlyList<ReadOnlyMemory<float>>> GetStudyVectorsAsync(CancellationToken cancellationToken)
    {
        var studyTexts = _studies.Select(s => s.Title + " " + s.Summary).ToList();
        return _embedder.EmbedAsync(studyTexts, cancellationToken);
    }
}
