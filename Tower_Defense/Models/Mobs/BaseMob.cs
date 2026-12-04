using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class BaseMob(Position position) : Mob(position), IMovable
{
    public override int HpBar
    {
        get;
        protected set => field = 0 <= value ? value : 0;


    } = 100;

    protected Tower?  Target;

    public override bool IsAlive()
    {
        return 0 < HpBar;
    }

    public override int GoldValue() => 25;

    public override void TakeDamage(int damage)
    {
        HpBar -= damage;
    }

    public void Move(Position position)
    {
        Position = position;
    }

    public List<Position> AvailablePositions()
    {
        var res = new List<Position>();
        res.Add(new Position(Position.X + 1, Position.Y));
        res.Add(new Position(Position.X, Position.Y + 1));
        res.Add(new Position(Position.X - 1, Position.Y));
        res.Add(new Position(Position.X + 1, Position.Y + 1));
        res.Add(new Position(Position.X - 1, Position.Y + 1));
        return res;
    }

    public override void Attack()
    {
            Target?.TakeDamage(25);
    }

    public override void TargetAmong(List<Entity> entities)
    {
        foreach (var entity in entities)
        {
            if (entity is Tower t)
            {
                if (Target is null)
                {
                    Target = t;
                }
                else
                {
                    Target = Position.Distance(t.GetPosition()) < Position.Distance(Target.GetPosition()) 
                        ? t : Target;
                }
            }
        }
    }
}