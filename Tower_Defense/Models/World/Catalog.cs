using System;
using System.Collections.Generic;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

/// <summary>
///     every type the game can use, in one place
///     a new type = its own classes + one line here, the rest of the game does not change
/// </summary>
public static class Catalog
{
    /// <summary>"mobType" in waves.json -> the factory of these mobs, for the position of the spawn</summary>
    public static IReadOnlyDictionary<string, Func<Position, MobFactory>> Mobs { get; } =
        new Dictionary<string, Func<Position, MobFactory>>
        {
            ["base"] = spawn => new BaseMobFactory(spawn),
            ["tough"] = spawn => new ToughMobFactory(spawn),
            ["fast"] = spawn => new FastMobFactory(spawn)
        };
}
