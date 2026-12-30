using System.Text.Json;

namespace Overload.Api.Coach.Search;

/// <summary>Reads the study summaries of the AI coach (see docs/ai-coach-decisions.md).</summary>
public static class StudyLoader
{
    /// <summary>Loads every study in the folder, sorted by file name.</summary>
    /// <exception cref="InvalidOperationException">The folder has no studies.</exception>
    public static IReadOnlyList<Study> Load(string folderPath)
    {
        var studyFiles = Directory.GetFiles(folderPath, "*.json").OrderBy(f => f, StringComparer.Ordinal).ToList();

        if (studyFiles.Count == 0)
        {
            throw new InvalidOperationException("The folder has no studies.");
        }

        var studies = new List<Study>();
        foreach (var filePath in studyFiles)
        {
            var json = File.ReadAllText(filePath);
            var study = JsonSerializer.Deserialize<Study>(json, JsonSerializerOptions.Web) 
                ?? throw new InvalidOperationException($"Failed to deserialize study from file: {filePath}");
            studies.Add(study);
        }

        return studies;
    }
}
