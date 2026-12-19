using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public enum Status
{
    Normal,
    Slowed
}

public abstract class Mob(Position position) : Entity(position), IDamageable, IValuable
{
    public abstract int HpBar { get; protected set; }

    public Status Status { get; set; } = Status.Normal;

    public abstract void TakeDamage(int damage);

    public abstract int GoldValue();

    public abstract int Attack();
}