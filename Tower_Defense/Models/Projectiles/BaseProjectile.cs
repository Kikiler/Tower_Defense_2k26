using System;
using System.Collections.Generic;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public class BaseProjectile(Position pos, Vector v, int damage) : Projectile(pos, v, damage)
{
    public override void Move(Position position)
    {
        Position = position.Copy();
    }
}