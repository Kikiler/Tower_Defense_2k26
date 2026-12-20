using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public abstract class TargetStategy(Position pos)
{
    protected Position _from = pos;

    /// <summary>name shown to the player</summary>
    public abstract string Name { get; }

    public abstract List<Mob?> Targeting(List<Entity> ents);
}