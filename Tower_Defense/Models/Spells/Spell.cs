using System;
using System.Collections.Generic;
using Tower_Defense.Models.Mobs;

namespace Tower_Defense.Models.Spells;

/// <summary>
///     a spell of the player : it acts on the mobs, then it must recharge before the next cast
///     a new spell only has to say what it does to one mob (Affect)
/// </summary>
public abstract class Spell
{
    /// <summary>name shown to the player</summary>
    public abstract string Name { get; }

    /// <summary>time to wait between two casts, in ms</summary>
    public abstract int CooldownMs { get; }

    /// <summary>time left before the next cast, in ms (0 = ready)</summary>
    public int RemainingMs { get; private set; }

    public bool IsReady => RemainingMs == 0;

    /// <summary>
    ///     casts the spell on these mobs
    ///     refused while it is recharging
    /// </summary>
    public bool Cast(IEnumerable<Mob> mobs)
    {
        if (!IsReady) return false;

        foreach (var mob in mobs) Affect(mob);
        RemainingMs = CooldownMs;
        return true;
    }

    public void Recharge(int elapsedMs)
    {
        RemainingMs = Math.Max(0, RemainingMs - elapsedMs);
    }

    /// <summary>what the spell does to one mob</summary>
    protected abstract void Affect(Mob mob);
}
