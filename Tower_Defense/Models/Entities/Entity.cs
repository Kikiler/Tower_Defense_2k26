namespace Tower_Defense.Models.Entities;
using Utils;

public abstract class Entity
{
    public Position Position
    {
        get;
        protected set;
    }

    protected bool Alive;
    

    protected Entity(Position position)
    {
        Position = new Position(position.X, position.Y);
    }

    public abstract bool IsAlive();






}