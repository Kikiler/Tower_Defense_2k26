using System.Collections.Generic;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;


public class BaseTower(Position pos, int price) : Tower(pos, price)
{

    public override int HpBar { get; set; } = 100;
    public override int Range { get; } = 5;
    private int damage = 25;
    private ProjectileFactory projectileFactory = new BaseProjectileFactory();   // le type de projectile de cette tour


    public override void TakeDamage(int damage)
    {
        HpBar -= damage;
    }
    
    public override Projectile? Shoot()
    {
        if (Target is not null)
            return projectileFactory.Create(Position, Target.Position, damage);
        return null;
    }

    public override int UpgradeCost => 20 * Level;
    protected override void OnUpgrade() => damage += 10;
    public override void Attack() { }   // les dégâts passent par les projectiles (Shoot)

    

}