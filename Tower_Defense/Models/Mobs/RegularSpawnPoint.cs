using System;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class RegularSpawnPoint(Position pos) : SpawnPoint(pos)
{
    public override int SpawnRate { get; } = 15;
    public override int TimeBeforeWaveEnds { get; } = 45;

    public override Mob Spawn()
    {
        return Factories[Random.Shared.Next(Factories.Count)].Spawn();
    }

    public override void Initialize()
    {
        Factories.Add(new BaseMobFactory(Position));
    }
}