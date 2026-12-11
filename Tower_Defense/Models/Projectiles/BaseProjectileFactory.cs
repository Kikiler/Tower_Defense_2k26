using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;


public class BaseProjectileFactory : ProjectileFactory
{
    public override Projectile Create(Position start, Position target)
        => new BaseProjectile(start, Vector.Towards(start, target));
}
