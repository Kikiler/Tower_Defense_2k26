using System.Collections.Generic;
using Tower_Defense.Models.Balls;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;

public abstract class Tower(Position pos) : Entity(pos), IDamageable, IValuable, IAttacking, IBuyable
{

    public abstract int Range { get;}
    public abstract int HpBar { get; set; }
    
    

    public abstract void TakeDamage(int damage);

    public abstract Ball? Shoot();

    public abstract int GoldValue();

    public abstract int Price {get;}
    public abstract string Name {get;}


    public abstract void Attack();

    public abstract void TargetAmong(List<Entity> entities);

    public override bool IsAlive() => 0 < HpBar;
    
    protected bool IsInRange(Entity otherEntity) => otherEntity.GetPosition().Distance(Position) < Range;
}