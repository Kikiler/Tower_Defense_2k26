using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public class SlowingProjectile(Position pos, Vector v, int damage) : BaseProjectile(pos, v, damage)
{
    public double slowFactor = 0.5; // half of the normal speed
    public int SlowingTimerInSec { get; } = 1;
}