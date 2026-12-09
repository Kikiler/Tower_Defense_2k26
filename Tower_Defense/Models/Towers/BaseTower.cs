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
    public override int Price {get; }= 100; 
    public override string Name {get; }= "Base"; 


    public override void TakeDamage(int damage)
    {
        HpBar -= damage;
    }
    
    public override Ball? Shoot()
    {
        if (Target is not null)
            return new BaseProjectile(Position, Vector.Towards(Position, Target.GetPosition()));
        return null;
    }

    public override void Attack()
    {
        Target?.TakeDamage(25);
    }

    public override int GoldValue() => 20;

    

    public override void TargetAmong(List<Entity> entities)
    {
        if (Target is not null && IsInRange(Target))
        {
            return;
        }

        Entity? currentPotentialTarget = entities[0];
        foreach (var potentialTarget in entities)
        {
            if (IsInRange(potentialTarget) && potentialTarget.GetPosition().Distance(Position)
                < currentPotentialTarget.GetPosition().Distance(Position) && potentialTarget is Mob mob)
            {
                Target = mob;
                currentPotentialTarget = mob;
            }
        }
    }
}