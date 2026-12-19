using System;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public sealed class AoeProjectileFactory : ProjectileFactory
{
    public override Projectile Create(Position start, Position target, int damage)
    {
        throw new NotImplementedException();
    }
}