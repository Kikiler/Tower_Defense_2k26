using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public class SlowingProjectileFactory : ProjectileFactory
{
    public override Projectile Create(Position start, Position target, int damage)
    {
        return new SlowingProjectile(start, Vector.Towards(start, target), damage);
    }
}