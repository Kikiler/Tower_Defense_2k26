// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

[TestFixture]
internal class MobColorTest
{
    [Test]
    public void eachMobTypeHasItsOwnColor()
    {
        var pos = new Position(0, 0);
        Mob[] mobs = [new BaseMob(pos), new FastMob(pos), new ToughMob(pos)];
        Assert.That(mobs.Select(mob => mob.Color), Is.Unique);
    }
}
