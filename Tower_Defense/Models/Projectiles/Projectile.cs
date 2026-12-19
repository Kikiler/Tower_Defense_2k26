using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public abstract class Projectile(Position pos, Vector v, int damage) : Entity(pos), IMovable
{
    protected int Damage = damage;
    protected bool HasCollided;

    public Vector Direction // unit vector in position per second
    {
        get => new(field.X, field.Y);
        set => value = new Vector(field.X, field.Y);
    } = new(v.X, v.Y);

    public abstract void Move(Position position);

    public override bool IsAlive()
    {
        return !HasCollided;
    }

    /// <summary>
    ///     applies the damage of this projectile to what it hit, then the projectile is spent
    /// </summary>
    public virtual void Hit(IDamageable target)
    {
        target.TakeDamage(Damage);
        HasCollided = true;
    }

    public abstract List<Position> AvailablePositions();
}