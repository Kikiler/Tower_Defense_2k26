using System.Collections.Generic;
using System.Linq;
using Tower_Defense.Models.Effects;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.Mobs;

public abstract class Mob : Entity, IDamageable, IValuable, IMovable
{
    private readonly List<Effect> _effects = [];

    protected Mob(Position position) : base(position)
    {
        // the health of the type of mob (100, 35, 400...) is already set here :
        // the fields of a derived class get their value before the constructor of its base
        MaxHp = HpBar;
    }

    /// <summary>health of the mob when it appears</summary>
    public int MaxHp { get; }

    /// <summary>color name of the mob, plain text so the model does not depend on the interface</summary>
    public abstract string Color { get; }

    public abstract int HpBar { get; protected set; }

    public abstract void TakeDamage(int damage);

    public abstract int GoldValue();

    public void Move(Position position)
    {
        Position = position;
    }

    public abstract int Attack();

    /// <summary>normal speed of the mob, in tiles per second</summary>
    public virtual double Speed => 1.0;

    /// <summary>speed of the mob with its effects, in tiles per second</summary>
    public double CurrentSpeed => _effects.Aggregate(Speed, (speed, effect) => speed * effect.SpeedFactor);

    /// <summary>
    ///     gives an effect to the mob
    ///     it replaces the effect of the same type : two slowing effects do not add up
    /// </summary>
    public void AddEffect(Effect effect)
    {
        _effects.RemoveAll(other => other.GetType() == effect.GetType());
        _effects.Add(effect);
    }

    /// <summary>advances the effects of the mob and removes the ones that are over</summary>
    public void UpdateEffects(int elapsedMs)
    {
        foreach (var effect in _effects.ToList()) effect.Update(this, elapsedMs);
        _effects.RemoveAll(effect => effect.IsOver);
    }
}