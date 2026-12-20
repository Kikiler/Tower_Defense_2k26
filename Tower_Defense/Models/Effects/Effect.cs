using Tower_Defense.Models.Mobs;

namespace Tower_Defense.Models.Effects;

/// <summary>
///     something that happens to a mob for some time (slower, poisoned...)
///     a new effect only has to say what it changes : SpeedFactor, Act or both
/// </summary>
public abstract class Effect(int durationMs)
{
    /// <summary>time left before the end of the effect, in ms</summary>
    public int RemainingMs { get; private set; } = durationMs;

    public bool IsOver => RemainingMs <= 0;

    /// <summary>the speed of the mob is multiplied by this factor</summary>
    public virtual double SpeedFactor => 1;

    /// <summary>advances the effect by elapsedMs milliseconds</summary>
    public void Update(Mob mob, int elapsedMs)
    {
        Act(mob, elapsedMs);
        RemainingMs -= elapsedMs;
    }

    /// <summary>what the effect does to the mob at every tick, nothing by default</summary>
    protected virtual void Act(Mob mob, int elapsedMs)
    {
    }
}
