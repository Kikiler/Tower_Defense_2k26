using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;


public abstract class ProjectileFactory
{
    
    public abstract Projectile Create(Position start, Position target, int damage);
}
