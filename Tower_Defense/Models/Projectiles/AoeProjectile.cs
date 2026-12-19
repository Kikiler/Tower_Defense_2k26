using System;
using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public sealed class AoeProjectile(Position pos, Vector v, int damage) : BaseProjectile(pos, v, damage)
{
    private readonly int _range = 1;

    public override bool CollidedWith(List<Entity> entities)
    {
        foreach (var entity in entities)
            if (entity is Mob mob && mob.Position.Equals(Position))
            {
                mob.TakeDamage(Damage);
                foreach (var ent in entities)
                {
                    if (IsInRange(ent) && ent != mob && ent is Mob m)
                    {
                        m.TakeDamage(Damage);
                    }
                }
                HasCollided = true;
                return true;
            }

        return false;
    }
    
    private bool IsInRange(Entity ent)
    {
        var dx = Math.Abs(ent.Position.X - Position.X);
        var dy = Math.Abs(ent.Position.Y - Position.Y);
        return dx <= _range || dy <= _range;
    }
}