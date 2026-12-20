// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

[TestFixture]
internal class MobHealthTest
{
    private static readonly Mob[] Mobs =
        [new BaseMob(new Position(0, 0)), new FastMob(new Position(0, 0)), new ToughMob(new Position(0, 0))];

    // the score counts the health lost : a negative health would give too many points
    [TestCaseSource(nameof(Mobs))]
    public void healthNeverGoesUnderZero(Mob mob)
    {
        mob.TakeDamage(10000);
        Assert.That(mob.HpBar, Is.Zero);
        Assert.That(!mob.IsAlive());
    }

    [TestCase(0, 200)]
    [TestCase(1, 35)]
    [TestCase(2, 400)]
    public void maximumHealthIsTheHealthAtTheBeginning(int type, int expected)
    {
        var mob = Mobs[type] is FastMob ? new FastMob(new Position(0, 0))
            : Mobs[type] is ToughMob ? (Mob)new ToughMob(new Position(0, 0)) : new BaseMob(new Position(0, 0));

        mob.TakeDamage(20);

        Assert.That(mob.MaxHp, Is.EqualTo(expected));
        Assert.That(mob.HpBar, Is.EqualTo(expected - 20));
    }
}
