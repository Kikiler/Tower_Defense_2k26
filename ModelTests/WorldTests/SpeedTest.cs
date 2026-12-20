// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class SpeedTest
{
    private const int TickMs = 16;

    // straight route, from the bottom to the top of the map
    private static World NewWorld(int gold = 1000) => new(gold, new Map(16, 8, [new Position(8, 7), new Position(8, 0)]));

    private static void Run(World world, int ms)
    {
        for (var t = 0; t < ms; t += TickMs) world.Update(TickMs);
    }

    // distance made by the mob, in tiles, during this time
    private static double DistanceDuring(World world, Mob mob, int ms)
    {
        var before = world.MobPosition(mob).Y;
        Run(world, ms);
        return before - world.MobPosition(mob).Y;   // the route goes up
    }

    [Test]
    public void aSlowedMobGetsItsSpeedBack()
    {
        var world = NewWorld();
        world.Build(new SlowingTowerFactory(), 7, 7);
        var tower = world.Structures.OfType<Tower>().Single();
        var mob = new BaseMob(new Position(8, 7));
        var hp = mob.HpBar;
        world.AddMob(mob);

        while (mob.HpBar == hp) world.Update(TickMs);   // until the first hit
        world.Sell(tower);

        var slowed = DistanceDuring(world, mob, 480);
        Run(world, 1000);   // the effect is over
        var normal = DistanceDuring(world, mob, 480);

        Assert.That(slowed, Is.LessThan(normal - 0.01));
        Assert.That(normal, Is.EqualTo(0.48).Within(0.001));
    }

    [Test]
    public void aFastMobIsFasterThanABaseMob()
    {
        var world = NewWorld();
        var fast = new FastMob(new Position(8, 7));
        var slow = new BaseMob(new Position(8, 7));
        world.AddMob(fast);
        world.AddMob(slow);

        Run(world, 2000);

        Assert.That(world.MobPosition(fast).Y, Is.LessThan(world.MobPosition(slow).Y));
    }
}
