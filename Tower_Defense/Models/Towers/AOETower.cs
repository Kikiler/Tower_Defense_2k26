using System;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public sealed class AoeTower : BaseTower
{
    public override string Color => "DodgerBlue";

    public AoeTower(Position pos, int price) : base(pos, price)
    {
        Damage = 20;
        ProjectileFactory = new AoeProjectileFactory();
    }
}