using System.Collections.Generic;
using System.Linq;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

public class Nexus(Position pos) : Entity(pos), IDamageable
{
    public int HpBar
    {
        get;
        protected set;
    } = 500;

    public override bool IsAlive() => 0 < HpBar;


    public void TakeDamage(int damage)
    {
        HpBar -= damage;
    }

    /// <summary>true if this position is the tile of the base</summary>
    public bool IsReachedBy(Position pos) => pos == Position;

}