using System.Collections.Generic;
using Tower_Defense.Models.Balls;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;


public class BaseTower(Position pos, int price) : Tower(pos, price)
{

    public override int HpBar { get; set; } = 100;
    public override int Range { get; } = 5;
    private int damage = 25;


    public override void TakeDamage(int damage)
    {
        HpBar -= damage;
    }
    
    public override Ball? Shoot()
    {
        if (Target is not null)
            return new BaseProjectile(Position, Vector.Towards(Position, Target.Position));
        return null;
    }

    public override int UpgradeCost => 20 * Level;
    protected override void OnUpgrade() => damage += 10;
    public override void Attack() => Target?.TakeDamage(damage);

    

}