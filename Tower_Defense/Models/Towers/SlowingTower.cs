using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public class SlowingTower : BaseTower
{
    public override string Color => "White";

    public SlowingTower(Position pos, int price) : base(pos, price)
    {
        Damage = 15;
        ProjectileFactory = new SlowingProjectileFactory();
    }
}