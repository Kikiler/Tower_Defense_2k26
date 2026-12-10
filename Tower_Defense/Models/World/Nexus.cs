using System.Collections.Generic;
using System.Linq;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

public class Nexus(Position pos) : Entity(pos)
{
    public int HpBar
    {
        get;
        protected set;
    } = 500;

    public override bool IsAlive() => 0 < HpBar;

    public bool IsAround(Position pos) => pos == new Position(Position.X + 1, Position.Y) ||
                                                pos == new Position(Position.X + 1, Position.Y - 1)
                                                || pos == new Position(Position.X - 1, Position.Y) ||
                                                pos == new Position(Position.X - 1, Position.Y - 1) ||
                                                pos == new Position(Position.X, Position.Y - 1);

}