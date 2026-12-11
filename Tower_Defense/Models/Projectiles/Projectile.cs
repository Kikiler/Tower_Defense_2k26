using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Projectiles;

public abstract class Projectile(Position pos, Vector v, int damage) : Entity(pos), IMovable
{
    protected bool HasCollided = false;
    protected int Damage = damage;

    public Vector Direction // unit vector in position per second
    {
        get => new Vector(field.X, field.Y);
        set => value = new Vector(field.X, field.Y);

    } = new Vector(v.X, v.Y);

    public override bool IsAlive()
    {
        return !HasCollided;
    }

    public abstract bool CollidedWith(List<Entity> entities);

    public abstract void Move(Position position);
    
    public abstract List<Position> AvailablePositions();

}