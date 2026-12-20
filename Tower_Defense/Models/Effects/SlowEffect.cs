namespace Tower_Defense.Models.Effects;

/// <summary>
///     the mob is slower, a factor of 0.5 = half of its normal speed
/// </summary>
public class SlowEffect(int durationMs, double factor) : Effect(durationMs)
{
    public override double SpeedFactor => factor;
}
