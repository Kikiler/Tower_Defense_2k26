// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Effects;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Projectiles;
using Tower_Defense.Models.Utils;

[TestFixture]
internal class MobEffectTest
{
    private static Mob NewMob() => new BaseMob(new Position(0, 0));

    [Test]
    public void aSlowingEffectStopsAfterItsTime()
    {
        var mob = NewMob();
        mob.AddEffect(new SlowEffect(1000, 0.5));
        Assert.That(mob.CurrentSpeed, Is.EqualTo(mob.Speed / 2));

        mob.UpdateEffects(999);
        Assert.That(mob.CurrentSpeed, Is.EqualTo(mob.Speed / 2));

        mob.UpdateEffects(1);
        Assert.That(mob.CurrentSpeed, Is.EqualTo(mob.Speed));
    }

    [Test]
    public void twoSlowingEffectsDoNotAddUp()
    {
        var mob = NewMob();
        mob.AddEffect(new SlowEffect(1000, 0.5));
        mob.UpdateEffects(600);
        mob.AddEffect(new SlowEffect(1000, 0.5));   // the time starts again

        mob.UpdateEffects(600);

        Assert.That(mob.CurrentSpeed, Is.EqualTo(mob.Speed / 2));
    }

    [Test]
    public void onlyTheSlowingProjectileGivesAnEffect()
    {
        var slowed = NewMob();
        var normal = NewMob();

        new SlowingProjectile(new Position(0, 0), new Vector(1, 0), 10).Hit(slowed);
        new BaseProjectile(new Position(0, 0), new Vector(1, 0), 10).Hit(normal);

        Assert.That(slowed.CurrentSpeed, Is.LessThan(slowed.Speed));
        Assert.That(normal.CurrentSpeed, Is.EqualTo(normal.Speed));
        Assert.That(slowed.HpBar, Is.EqualTo(normal.HpBar));   // same damage
    }
}
