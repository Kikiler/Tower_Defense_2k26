using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tower_Defense.Models.Scores;

/// <summary>
///     keeps the scores in a JSON file, so they are still there after the game is closed
/// </summary>
public class JsonScoreStore(string path) : IScoreStore
{
    /// <summary>scores.json, in the folder of the project (ignored by git)</summary>
    public static string DefaultPath => Path.Combine(ProjectFolder(), "scores.json");

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }   // "Won" instead of 0
    };

    public IReadOnlyList<ScoreEntry> Load() => Read();

    public void Add(ScoreEntry entry)
    {
        var scores = Read();
        scores.Add(entry);

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(scores, Options));
    }

    /// <summary>
    ///     the folder of Tower_Defense.sln, found by going up from the program (bin/Debug/net10.0)
    ///     without a project around it, the folder of the program itself
    /// </summary>
    private static string ProjectFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
            if (File.Exists(Path.Combine(folder.FullName, "Tower_Defense.sln")))
                return folder.FullName;

        return AppContext.BaseDirectory;
    }

    private List<ScoreEntry> Read()
    {
        if (!File.Exists(path)) return [];   // no game finished yet

        try
        {
            return JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(path), Options) ?? [];
        }
        catch (JsonException)
        {
            return [];   // damaged file : start again with no score instead of crashing
        }
    }
}
