using System;
using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public class BaseProjectile(Position pos, Vector v) : Projectile(pos, v)
{
    public override void Move(Position position)
    {
        Position = position.Copy();
    }

    public override List<Position> AvailablePositions()
    {
        var res = new List<Position>();
        for (int i = 0; i < 10; i++)
        {
            res.Add(new Position(Position.X + Convert.ToInt32(i*Direction.X), Position.Y + Convert.ToInt32(Direction.Y)));
        }
        return res;
    }

    public override bool CollidedWith(List<Entity> entities)
    {
        foreach (var entity in entities)
        {
            if (entity.Position.Equals(Position))
            {
                if (entity is IDamageable e)
                {
                    e.TakeDamage(10);
                }
                HasCollided = true;
                return true;
            }
        }

        return false;
    }

    
    
}