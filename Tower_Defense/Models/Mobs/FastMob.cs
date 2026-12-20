using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class FastMob(Position pos) : BaseMob(pos)
{
    public override string Color => "Cyan";

    public override double Speed => 1.5;

    public override int HpBar
    {
        get;
        protected set => field = 0 <= value ? value : 0;
    } = 35;

    public override int Attack() => 5;

}