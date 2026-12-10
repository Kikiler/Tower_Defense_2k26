using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public sealed class BaseMobFactory(Position pos) : AbstractMobFactory(pos)
{
    
    public override Mob Spawn()
    {
        return new BaseMob(Position);
    }
}