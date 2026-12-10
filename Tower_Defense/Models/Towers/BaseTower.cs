using System.Collections.Generic;
using Tower_Defense.Models.Balls;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;


public class BaseTower(Position pos) : Tower(pos)
{
    protected Mob? Target;

    public override int HpBar { get; set; } = 100;
    public override int Range { get; } = 5;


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

    public override void Attack()
    {
        Target?.TakeDamage(25);
    }

    public override int GoldValue() => 20;

    

    public override void TargetAmong(List<Entity> entities)
    {
        if (Target is not null && Target.IsAlive() && IsInRange(Target))
        {
            return;
        }

        Mob? best = null;
        foreach (var e in entities)
        {
            if (e is Mob mob && IsInRange(mob) &&
                (best is null || mob.Position.Distance(Position) < best.Position.Distance(Position)))
            {
                best = mob;
            }
        }
        Target = best;
    }
}