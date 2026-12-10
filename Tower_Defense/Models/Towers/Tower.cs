using System.Collections.Generic;
using Tower_Defense.Models.Balls;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.Mobs;

namespace Tower_Defense.Models.Towers;

public abstract class Tower(Position pos) : Entity(pos), IDamageable, IValuable, IAttacking
{
    public int Level { get; private set; } = 1;
    public bool CanUpgrade => Level < 3;
    protected int Invested = price; 
    public abstract int UpgradeCost { get; }
    public void Upgrade()
    {
        Invested += UpgradeCost;
        Level++;
        OnUpgrade();                              // chaque tour décide ce qui s'améliore
    }
    protected abstract void OnUpgrade();

    public int GoldValue() => Invested / 2;  
    

    public abstract int Range { get;}
    public abstract int HpBar { get; set; }        

    public abstract void TakeDamage(int damage);

    public abstract Ball? Shoot();

    public abstract int GoldValue();

    public abstract void Attack();

    public override bool IsAlive() => 0 < HpBar;
    
    protected bool IsInRange(Entity otherEntity) => otherEntity.Position.Distance(Position) < Range;

    protected Mob? Target;

    public virtual void TargetAmong(List<Entity> entities)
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