using System;
using System.IO;
using System.Text.Json;

namespace Tower_Defense.Models.World;

/// <summary>
///     reads the map of the game from a JSON file
/// </summary>
public static class MapLoader
{
    /// <summary>config/map.json, next to the program</summary>
    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "config", "map.json");

    // JSON keys are in camelCase ("corners"), C# properties in PascalCase ("Corners")
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>
    ///     throws if the map is not valid (see the constructor of Map)
    /// </summary>
    public static Map Load(string path)
    {
        var json = File.ReadAllText(path);
        var config = JsonSerializer.Deserialize<MapConfig>(json, Options)
                     ?? throw new InvalidDataException($"{path} is empty");

        return new Map(config.Width, config.Height, config.Corners);
    }
}
