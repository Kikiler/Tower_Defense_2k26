using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Entities;

public class Structure(Position position)
{
    public Position Position { get; protected set; } = new(position.X, position.Y);
}