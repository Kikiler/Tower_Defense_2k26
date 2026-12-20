using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public sealed class AoeProjectile(Position pos, Vector v, int damage) : BaseProjectile(pos, v, damage)
{
    public override double SplashRadius => 1;
}