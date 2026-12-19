using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public abstract class SpawnPoint(Position pos) : Entity(pos)
{
    protected List<AbstractMobFactory> Factories;

    public abstract int SpawnRate
    {
        get;
    }

    public abstract int TimeBeforeWaveEnds
    {
        get;
    }
    
    
    public override bool IsAlive() => 0 < TimeBeforeWaveEnds;

    public abstract void Initialize();

    public abstract Mob Spawn();


}