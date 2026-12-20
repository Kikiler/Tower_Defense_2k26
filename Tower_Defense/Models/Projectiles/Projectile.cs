using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public abstract class Projectile(Position pos, Vector v, int damage) : Entity(pos), IMovable
{
    protected int Damage = damage;
    protected bool HasCollided;

    public Vector Direction { get; set; } = new(v.X, v.Y); // unit vector, the speed is in World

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
}