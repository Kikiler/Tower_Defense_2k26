using System;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public sealed class AoeTower : BaseTower
{
    public AoeTower(Position pos, int price) : base(pos, price)
    {
        Damage = 5;
        ProjectileFactory = new AoeProjectileFactory();
    }
}