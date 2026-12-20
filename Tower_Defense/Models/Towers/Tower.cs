using System.Collections.Generic;
using System.Linq;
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

    /// <summary>time the tower waits between two shots, in ms</summary>
    public virtual int FireDelayMs => 1000;

    public abstract Projectile? Shoot();
    
    protected bool IsInRange(Entity otherEntity) => otherEntity.Position.Distance(Position) < Range;

    public Mob? Target { get; protected set; }

    /// <summary>how this tower chooses its target, can be changed during the game</summary>
    public TargetStategy Strategy { get; set; } = new CloserFirst(pos);

    /// <summary>
    ///     chooses a target among the living mobs in the range of the tower (null if there is none)
    /// </summary>
    public virtual void TargetAmong(List<Entity> entities)
    {
        var inRange = entities.Where(e => e is Mob && e.IsAlive() && IsInRange(e)).ToList();
        Target = Strategy.Targeting(inRange)[0];
    }
}
