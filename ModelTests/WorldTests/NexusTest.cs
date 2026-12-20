// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class NexusTest
{
    private const int TickMs = 16;

    [Test]
    public void aMobDisappearsOnTheTileOfTheBase()
    {
        var world = new World(0, new Map(6, 1, [new Position(0, 0), new Position(5, 0)]));
        var mob = new BaseMob(new Position(0, 0));
        world.AddMob(mob);

        var last = 0.0;   // last place where the mob was seen
        for (var t = 0; t < 10000 && world.Entities.Contains(mob); t += TickMs)
        {
            last = world.MobPosition(mob).X;
            world.Update(TickMs);
        }

        Assert.That(world.Entities, Is.Empty);
        Assert.That(last, Is.EqualTo(5).Within(0.05));
        Assert.That(world.NexusHp, Is.EqualTo(500 - mob.Attack()));
    }

    [Test]
    public void aMobThatWalksNextToTheBaseDoesNotHitIt()
    {
        // the route goes above the base (2, 1) before it comes back to it
        var world = new World(0, new Map(5, 2,
            [new Position(0, 0), new Position(4, 0), new Position(4, 1), new Position(2, 1)]));
        var mob = new BaseMob(new Position(0, 0));
        world.AddMob(mob);

        for (var t = 0; t < 3000; t += TickMs) world.Update(TickMs);

        Assert.That(world.Entities, Does.Contain(mob));
        Assert.That(world.NexusHp, Is.EqualTo(500));
    }
}
