namespace Tower_Defense.Models.Entities;
using Utils;

public abstract class Entity(Position position)
{
    public Position Position
    {
        get;
        protected set;
    } = new Position(position.X, position.Y);

    protected bool Alive;
    

    public abstract bool IsAlive();






}