using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public abstract class Mob(Position position) : Entity(position), IDamageable, IValuable, IMovable
{
    /// <summary>color name of the mob, plain text so the model does not depend on the interface</summary>
    public abstract string Color { get; }

    public abstract int HpBar { get; protected set; }

    public abstract void TakeDamage(int damage);

    public abstract int GoldValue();

    public void Move(Position position)
    {
        Position = position;
    }

    public abstract int Attack();

    /// <summary>normal speed of the mob, in tiles per second</summary>
    public virtual double Speed => 1.0;
}