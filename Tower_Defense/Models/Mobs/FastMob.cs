using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class FastMob(Position pos) : BaseMob(pos)
{
    public double SpeedingFactor { get; } = 1.01;
}