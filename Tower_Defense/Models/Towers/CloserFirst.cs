using System;
using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public class CloserFirst(Position pos) : TargetStategy(pos)
{
    public override string Name => "le plus proche";

    public override List<Mob?> Targeting(List<Entity> ents)
    {
        List<Mob?> res = new();
        Mob? best = null;
        foreach (var e in ents)
        {
            if (e is Mob mob &&
                (best is null || mob.Position.Distance(_from) < best.Position.Distance(_from)))
            {
                best = mob;
            }
        }
        res.Add(best);
        return res;
    }
}