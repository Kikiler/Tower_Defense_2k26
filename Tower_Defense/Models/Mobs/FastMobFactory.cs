using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class FastMobFactory(Position pos) : MobFactory(pos)
{
    public override Mob Spawn()
    {
        return new FastMob(Position);
    }
}