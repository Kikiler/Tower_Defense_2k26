namespace Tower_Defense.Models.Entities;
using Utils;

public abstract class Entity
{
    protected Position Position;

    protected bool Alive;
    

    protected Entity(Position position)
    {
        Position = new Position(position.X, position.Y);
    }

    public Position GetPosition()
    {
        return new Position(Position.X, Position.Y);
    }

    public abstract bool IsAlive();






}