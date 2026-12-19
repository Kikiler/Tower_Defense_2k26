// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class ScoreTest
{
    private const int TickMs = 16;

    // straight route, from the bottom to the top of the map
    private static World NewWorld() => new(100, new Map(16, 8, [new Position(8, 7), new Position(8, 0)]));

    [Test]
    public void scoreIsTheDamageDealt()
    {
        var world = NewWorld();
        world.Build(new BaseTowerFactory(), 7, 6);
        var mob = new BaseMob(new Position(8, 7));
        var hp = mob.HpBar;
        world.AddMob(mob);

        for (var t = 0; t < 500; t += TickMs) world.Update(TickMs);

        Assert.That(mob.HpBar, Is.LessThan(hp));
        Assert.That(world.Score, Is.EqualTo(hp - mob.HpBar));
    }

    [Test]
    public void damageAboveTheHealthDoesNotCount()
    {
        var world = NewWorld();
        world.Build(new BaseTowerFactory(), 7, 6);
        var mob = new BaseMob(new Position(8, 7));
        mob.TakeDamage(mob.HpBar - 10);   // only 10 hp left
        world.AddMob(mob);

        for (var t = 0; t < 500; t += TickMs) world.Update(TickMs);

        Assert.That(!mob.IsAlive());
        Assert.That(world.Score, Is.EqualTo(10));
    }

    [Test]
    public void noScoreWhenTheMobReachesTheNexus()
    {
        var world = NewWorld();
        world.AddMob(new BaseMob(new Position(8, 7)));

        for (var t = 0; t < 10000; t += TickMs) world.Update(TickMs);

        Assert.That(world.Entities, Is.Empty);
        Assert.That(world.Score, Is.Zero);
    }
}
