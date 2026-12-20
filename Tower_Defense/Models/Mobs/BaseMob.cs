using System.Collections.Generic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public class BaseMob(Position position) : Mob(position)
{
    public override string Color => "Purple";

    public override int HpBar
    {
        get;
        protected set => field = 0 <= value ? value : 0;


    } = 200;

    protected Tower?  Target;

    public override bool IsAlive()
    {
        return 0 < HpBar;
    }

    public override int GoldValue() => 25;

    public override void TakeDamage(int damage)
    {
        HpBar -= damage;
    }

    public override int Attack() => 25;
}