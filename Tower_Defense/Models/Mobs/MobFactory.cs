using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public abstract class MobFactory(Position pos)
{
    public Position Position
    {
        get;
        protected set;
    } = pos;
    public abstract Mob Spawn();
}