using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public sealed class AoeProjectile(Position pos, Vector v, int damage) : BaseProjectile(pos, v, damage)
{
    private readonly int _range = 1;
}