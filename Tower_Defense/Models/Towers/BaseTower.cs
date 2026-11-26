using System.Collections.Generic;
using Tower_Defense.Models.Balls;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Towers;


public class BaseTower(Position pos, int attackDamage) : Tower(pos)
{
    private Entity? _target;

    public override int HpBar { get; set; } = 100;
    public override int Range { get; } = 5;
    public int RawAttackDamage { get; } = attackDamage;
    
    private readonly int _goldValue = 100;

    public override void TakeDamage(int damage)
    {
        HpBar -= damage;
    }

    public override int GoldValue() => _goldValue;

    public override Ball Shoot()
    {
        throw new System.NotImplementedException();
    }

    public void TargetAmong(List<Entity> entities)
    {
        if (_target is not null && IsInRange(_target))
        {
            return;
        }

        Entity? currentPotentialTarget = entities[0];
        foreach (var potentialTarget in entities)
        {
            if (IsInRange(potentialTarget) && potentialTarget.GetPosition().Distance(Position)
                < currentPotentialTarget.GetPosition().Distance(Position))
            {
                currentPotentialTarget = potentialTarget;
            }
        }

        _target = currentPotentialTarget;
    }
}