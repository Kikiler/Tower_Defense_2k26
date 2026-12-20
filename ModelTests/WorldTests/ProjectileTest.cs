// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class ProjectileTest
{
    private const int TickMs = 16;

    // straight route, from the bottom to the top of the map
    private static World NewWorld(int gold = 1000) => new(gold, new Map(16, 8, [new Position(8, 7), new Position(8, 0)]));

    private static void Run(World world, int ms)
    {
        for (var t = 0; t < ms; t += TickMs) world.Update(TickMs);
    }

    [Test]
    public void everyShotHitsAMovingMob()
    {
        var world = NewWorld();
        world.Build(new BaseTowerFactory(), 7, 4);
        var mob = new ToughMob(new Position(8, 7));
        var hp = mob.HpBar;
        world.AddMob(mob);

        Run(world, 3900);   // time for 4 shots of 25

        Assert.That(hp - mob.HpBar, Is.EqualTo(4 * 25));
    }

    [Test]
    public void aLostProjectileDisappears()
    {
        var world = NewWorld();
        world.Build(new BaseTowerFactory(), 7, 7);
        world.Build(new BaseTowerFactory(), 5, 7);
        var mob = new BaseMob(new Position(8, 7));
        mob.TakeDamage(mob.HpBar - 1);   // the first shot kills it, the second one has no target left
        world.AddMob(mob);

        Run(world, 3000);

        Assert.That(world.Entities, Is.Empty);
    }

    [Test]
    public void areaDamageHitsTheMobsAround()
    {
        var world = NewWorld();
        var far = new BaseMob(new Position(8, 7));
        world.AddMob(far);
        Run(world, 3000);   // "far" is now 3 tiles away from the spawn

        var first = new BaseMob(new Position(8, 7));
        var second = new BaseMob(new Position(8, 7));
        world.AddMob(first);
        world.AddMob(second);
        var hp = first.HpBar;
        world.Build(new AoeTowerFactory(), 7, 7);
        Run(world, 500);    // time for one shot

        Assert.That(first.HpBar, Is.LessThan(hp));
        Assert.That(second.HpBar, Is.EqualTo(first.HpBar));
        Assert.That(far.HpBar, Is.EqualTo(hp));
    }
}
