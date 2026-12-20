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

    // speed of the mob after this time on a long straight route, in tiles per second
    private static double SpeedAfter(Mob mob, int waitMs)
    {
        var world = new World(0, new Map(40, 1, [new Position(0, 0), new Position(39, 0)]));
        world.AddMob(mob);
        Run(world, waitMs);

        var before = world.MobPosition(mob).X;
        Run(world, 800);
        return (world.MobPosition(mob).X - before) / 0.8;
    }

    [Test]
    public void eachMobTypeHasItsOwnSpeed()
    {
        var fast = SpeedAfter(new FastMob(new Position(0, 0)), 0);
        var normal = SpeedAfter(new BaseMob(new Position(0, 0)), 0);
        var tough = SpeedAfter(new ToughMob(new Position(0, 0)), 0);

        Assert.That(fast, Is.GreaterThan(normal));
        Assert.That(tough, Is.LessThan(normal));
    }

    [Test]
    public void aFastMobStaysFast()
    {
        var atTheBeginning = SpeedAfter(new FastMob(new Position(0, 0)), 0);
        var later = SpeedAfter(new FastMob(new Position(0, 0)), 12000);

        Assert.That(later, Is.EqualTo(atTheBeginning).Within(0.001));
    }

    [Test]
    public void aSlowedFastMobIsFastAgainAfterTheEffect()
    {
        var world = NewWorld();
        world.Build(new SlowingTowerFactory(), 7, 7);
        var tower = world.Structures.OfType<Tower>().Single();
        var mob = new FastMob(new Position(8, 7));
        var hp = mob.HpBar;
        world.AddMob(mob);

        while (mob.HpBar == hp) world.Update(TickMs);   // until the first hit
        world.Sell(tower);
        Run(world, 1008);   // the effect is over

        var expected = SpeedAfter(new FastMob(new Position(0, 0)), 0);
        Assert.That(DistanceDuring(world, mob, 800) / 0.8, Is.EqualTo(expected).Within(0.001));
    }
}
