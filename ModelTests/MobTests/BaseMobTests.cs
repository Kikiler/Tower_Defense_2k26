// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Utils;

[TestFixture]
internal class BaseMobTest
{
    [Test]
    public void canDie()
    {
        Mob mob1 = new BaseMob(new Position(0, 0));
        mob1.TakeDamage(250);
        Assert.That(!mob1.IsAlive());
    }
    
    [Test]
    public void takeAccurateDamage()
    {
        Mob mob1 = new BaseMob(new Position(0, 0));
        int hp = mob1.HpBar;
        int dmg = 75;
        mob1.TakeDamage(dmg);
        Assert.That(mob1.HpBar, Is.EqualTo(hp - dmg));
        mob1.TakeDamage(hp);   // more than what is left : the health stops at 0
        Assert.That(mob1.HpBar,Is.EqualTo( 0));
    }
}