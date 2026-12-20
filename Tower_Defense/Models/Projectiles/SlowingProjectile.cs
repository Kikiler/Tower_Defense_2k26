using Tower_Defense.Models.Effects;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public class SlowingProjectile(Position pos, Vector v, int damage) : BaseProjectile(pos, v, damage)
{
    private const int SlowMs = 1000;
    private const double SlowFactor = 0.5; // half of the normal speed

    public override void Hit(Mob target)
    {
        base.Hit(target);
        target.AddEffect(new SlowEffect(SlowMs, SlowFactor));
    }
}
