using System.Collections.Generic;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.Mobs;

namespace Tower_Defense.Models.Towers;

public abstract class Tower(Position pos, int price) : Structure(pos), IValuable
{
    /// <summary>color name of the tower, plain text so the model does not depend on the interface</summary>
    public abstract string Color { get; }

    public int Level { get; private set; } = 1;
    public bool CanUpgrade => Level < 3;
    protected int Invested = price; 
    public abstract int UpgradeCost { get; }
    public void Upgrade()
    {
        if (!CanUpgrade) return;                  // already at the maximum level

        Invested += UpgradeCost;
        Level++;
        OnUpgrade();                              // chaque tour décide ce qui s'améliore
    }
    protected abstract void OnUpgrade();

    public int GoldValue() => Invested / 2;  
    

    public abstract int Range { get;}

    public abstract Projectile? Shoot();
    
    protected bool IsInRange(Entity otherEntity) => otherEntity.Position.Distance(Position) < Range;

    public Mob? Target { get; protected set; }

    public virtual void TargetAmong(List<Entity> entities, TargetStategy? strategy)
    {
        if (strategy is null)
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
        else
        {
            Target = strategy.Targeting(entities)[0];
        }
    }
}