using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Balls;

public class BaseProjectile(Position pos, Vector v) : Ball(pos, v)
{
    public override void Move(Position position)
    {
        Position = position.Copy();
    }

    public override List<Position> AvailablePositions()
    {
        var res = new List<Position>();
        res.Add(new Position(Position.X + Direction.X, Position.Y + Direction.Y));
        return res;
    }

    public override bool CollidedWith(List<Entity> entities)
    {
        foreach (var entity in entities)
        {
            if (entity.GetPosition().Equals(Position))
            {
                HasCollided = true;
                return true;
            }
        }

        return false;
    }

    
    
}