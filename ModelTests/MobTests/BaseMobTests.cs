// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

[TestFixture]
internal class Test
{
    [Test]
    public void Test1()
    {
        Mob mob1 = new BaseMob(new Position(0, 0));
        mob1.TakeDamage(250);
        Assert.That(!mob1.IsAlive());
        
    }
}