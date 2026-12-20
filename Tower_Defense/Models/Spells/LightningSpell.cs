using Tower_Defense.Models.Mobs;

namespace Tower_Defense.Models.Spells;

/// <summary>
///     damages every mob of the map
/// </summary>
public class LightningSpell : Spell
{
    public const int Damage = 50;

    public override string Name => "Éclair";
    public override int CooldownMs => 20000;

    protected override void Affect(Mob mob)
    {
        mob.TakeDamage(Damage);
    }
}
