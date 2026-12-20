using System;
using System.IO;
using System.Text.Json;

namespace Tower_Defense.Models.World;

/// <summary>
///     reads the waves of the game from a JSON file
/// </summary>
public static class WaveLoader
{
    /// <summary>config/waves.json, next to the program (linux makes a difference between Config and config)</summary>
    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "config", "waves.json");

    // JSON keys are in camelCase ("mobType"), C# properties in PascalCase ("MobType")
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static WaveConfig Load(string path)
    {
        var json = File.ReadAllText(path);
        var config = JsonSerializer.Deserialize<WaveConfig>(json, Options)
                     ?? throw new InvalidDataException($"{path} is empty");

        if (config.Waves.Count == 0)
            throw new InvalidDataException($"{path} : no wave");

        for (var i = 0; i < config.Waves.Count; i++)
        {
            var wave = config.Waves[i];
            if (wave.Groups.Count == 0)
                throw new InvalidDataException($"{path} : wave {i + 1} has no group");

            foreach (var group in wave.Groups)
                if (group.Count <= 0 || group.IntervalMs <= 0)
                    throw new InvalidDataException(
                        $"{path} : wave {i + 1}, count and intervalMs must be positive");
        }

        return config;
    }
}