// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Spells;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class CastSpellTest
{
    private const int TickMs = 16;

    // straight route, from the bottom to the top of the map
    private static World NewWorld(int gold = 1000) => new(gold, new Map(16, 8, [new Position(8, 7), new Position(8, 0)]));

    private static void Run(World world, int ms)
    {
        for (var t = 0; t < ms; t += TickMs) world.Update(TickMs);
    }

    [Test]
    public void theDamageCountsInTheScore()
    {
        var world = NewWorld();
        world.AddMob(new BaseMob(new Position(8, 7)));
        world.AddMob(new ToughMob(new Position(8, 7)));

        Assert.That(world.CastSpell());
        Assert.That(world.Score, Is.EqualTo(2 * LightningSpell.Damage));
    }

    [Test]
    public void aMobKilledByTheSpellGivesItsGold()
    {
        var world = NewWorld();
        var mob = new FastMob(new Position(8, 7));
        mob.TakeDamage(mob.HpBar - LightningSpell.Damage);   // the spell will finish it
        world.AddMob(mob);
        var budget = world.Budget;

        world.CastSpell();
        world.Update(TickMs);

        Assert.That(world.Entities, Is.Empty);
        Assert.That(world.Budget, Is.EqualTo(budget + mob.GoldValue()));
    }

    [Test]
    public void theSpellIsNotWastedWithoutMob()
    {
        var world = NewWorld();

        Assert.That(world.CastSpell(), Is.False);
        Assert.That(world.Spell.IsReady);
    }

    [Test]
    public void theSpellRechargesDuringTheGame()
    {
        var world = NewWorld();
        world.AddMob(new ToughMob(new Position(8, 7)));
        world.CastSpell();

        Run(world, world.Spell.CooldownMs / 2);
        Assert.That(world.Spell.IsReady, Is.False);

        Run(world, world.Spell.CooldownMs / 2);
        Assert.That(world.Spell.IsReady);
    }
}
