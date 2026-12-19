using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public class BaseTower(Position pos, int price) : Tower(pos, price)
{
    protected ProjectileFactory
        ProjectileFactory = new BaseProjectileFactory(); // le type de projectile de cette tour

    protected int Damage = 25;

    public override string Color => "Red";

    public override int Range { get; } = 5;

    public override int UpgradeCost => 20 * Level;

    public override Projectile? Shoot()
    {
        if (Target is not null)
            return ProjectileFactory.Create(Position, Target.Position, Damage);
        return null;
    }

    protected override void OnUpgrade()
    {
        Damage += 10;
    }
}