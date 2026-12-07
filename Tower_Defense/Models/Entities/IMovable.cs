using System.Collections.Generic;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Entities;

public interface IMovable
{
    public void Move(Position position);
    public List<Position> AvailablePositions();
}