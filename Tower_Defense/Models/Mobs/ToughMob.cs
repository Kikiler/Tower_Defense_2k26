using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class ToughMob(Position position) : BaseMob(position)
{
    public override string Color => "Black";

    public override double Speed => 0.75;

    public override int HpBar
    {
        get;
        protected set => field = 0 <= value ? value : 0;


    } = 800;

    public override int GoldValue() => 300;

    public override int Attack() => 50;
}