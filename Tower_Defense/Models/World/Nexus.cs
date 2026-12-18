using System.Collections.Generic;
using System.Linq;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;
using System;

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

    public bool IsAround(Position pos)
    {
        var dx = Math.Abs(pos.X - Position.X);
        var dy = Math.Abs(pos.Y - Position.Y);
        return dx <= 1 && dy <= 1;
    }

}