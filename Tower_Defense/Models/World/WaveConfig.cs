using System.Collections.Generic;

namespace Tower_Defense.Models.World;

/// <summary>
///     content of waves.json : all the waves of the game, in order
/// </summary>
public class WaveConfig
{
    public int DelayBetweenWavesMs { get; set; }
    public List<Wave> Waves { get; set; } = [];
}

/// <summary>
///     one wave : groups of mobs that come one group after the other
/// </summary>
public class Wave
{
    public List<MobGroup> Groups { get; set; } = [];
}

/// <summary>
///     "Count" mobs of the same type, one every "IntervalMs" milliseconds
/// </summary>
public class MobGroup
{
    public string MobType { get; set; } = "";
    public int Count { get; set; }
    public int IntervalMs { get; set; }
}