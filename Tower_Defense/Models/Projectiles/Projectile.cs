using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public abstract class Projectile(Position pos, Vector v, int damage) : Entity(pos), IMovable
{
    protected int Damage = damage;
    protected bool HasCollided;

    public Vector Direction { get; set; } = new(v.X, v.Y); // unit vector, the speed is in World

    /// <summary>
    ///     the mobs at this distance of the impact are hit too, in tiles
    ///     0 = only the mob that was touched
    /// </summary>
    public virtual double SplashRadius => 0;

    public abstract void Move(Position position);

    public override bool IsAlive()
    {
        return !HasCollided;
    }

    /// <summary>
    ///     what this projectile does to the mob it hit, then the projectile is spent
    /// </summary>
    public virtual void Hit(Mob target)
    {
        target.TakeDamage(Damage);
        HasCollided = true;
    }
}