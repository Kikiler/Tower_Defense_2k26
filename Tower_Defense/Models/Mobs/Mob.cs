using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public abstract class Mob(Position position) : Entity(position), IDamageable, IAttacking, IValuable
{
    public abstract int HpBar { get; protected set; }

    public abstract void TakeDamage(int damage);

    public abstract int GoldValue();

    public abstract void Attack();

    public abstract void TargetAmong(List<Entity> entities);
}