// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Spells;
using Tower_Defense.Models.Utils;

[TestFixture]
internal class LightningSpellTest
{
    private static Mob NewMob() => new ToughMob(new Position(0, 0));

    [Test]
    public void hitsEveryMob()
    {
        Mob[] mobs = [NewMob(), NewMob(), NewMob()];
        var hp = mobs[0].HpBar;

        Assert.That(new LightningSpell().Cast(mobs));
        Assert.That(mobs.Select(mob => mob.HpBar), Is.All.EqualTo(hp - LightningSpell.Damage));
    }

    [Test]
    public void mustRechargeBeforeTheNextCast()
    {
        var spell = new LightningSpell();
        var mob = NewMob();
        spell.Cast([mob]);
        var hp = mob.HpBar;

        spell.Recharge(spell.CooldownMs - 1);
        Assert.That(spell.Cast([mob]), Is.False);
        Assert.That(mob.HpBar, Is.EqualTo(hp));

        spell.Recharge(1);
        Assert.That(spell.IsReady);
        Assert.That(spell.Cast([mob]));
        Assert.That(mob.HpBar, Is.EqualTo(hp - LightningSpell.Damage));
    }
}
