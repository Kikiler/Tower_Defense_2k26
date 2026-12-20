// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Effects;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

/// <summary>
///     new types, written only here : the game accepts them without any change (see rapport.md, part 8)
/// </summary>
[TestFixture]
internal class ExtensionTest
{
    private class CannonTower : BaseTower
    {
        public override string Color => "Gray";
        public override int FireDelayMs => 3000;

        public CannonTower(Position pos, int price) : base(pos, price)
        {
            Damage = 90;
        }
    }

    private class CannonTowerFactory : TowerFactory
    {
        public override string Name => "Cannon";
        public override int Price => 120;
        public override Tower Create(Position pos) => new CannonTower(pos, Price);
    }

    private class BossMob(Position pos) : BaseMob(pos)
    {
        public override string Color => "DarkRed";
        public override double Speed => 0.5;
        public override int HpBar { get; protected set => field = Math.Max(0, value); } = 2000;
        public override int GoldValue() => 500;
        public override int Attack() => 200;
    }

    private class PoisonEffect() : Effect(3000)
    {
        private int _elapsedMs;

        protected override void Act(Mob mob, int elapsedMs)
        {
            _elapsedMs += elapsedMs;
            if (_elapsedMs < 1000) return;

            _elapsedMs -= 1000;
            mob.TakeDamage(10); // every second
        }
    }

    private const int TickMs = 16;

    private static World NewWorld() => new(200, new Map(6, 2, [new Position(0, 0), new Position(5, 0)]));

    private static void Run(World world, int ms)
    {
        for (var t = 0; t < ms; t += TickMs) world.Update(TickMs);
    }

    [Test]
    public void aNewTowerShootsWithItsOwnDamageAndDelay()
    {
        var world = NewWorld();
        var boss = new BossMob(new Position(0, 0));
        world.AddMob(boss);

        Assert.That(world.Build(new CannonTowerFactory(), 2, 1));
        Run(world, 5000);   // shoots at 0 s and at 3 s

        Assert.That(world.Budget, Is.EqualTo(80));
        Assert.That(world.Score, Is.EqualTo(2 * 90));
    }

    [Test]
    public void aNewMobWalksToTheBaseAndHitsIt()
    {
        var world = NewWorld();
        world.AddMob(new BossMob(new Position(0, 0)));

        Run(world, 9000);   // 5 tiles, 0.5 tile per second
        Assert.That(world.NexusHp, Is.EqualTo(500));

        Run(world, 1100);
        Assert.That(world.NexusHp, Is.EqualTo(300));
        Assert.That(world.Entities, Is.Empty);
    }

    [Test]
    public void aNewEffectActsOnTheMobAndCountsInTheScore()
    {
        var world = NewWorld();
        var mob = new BossMob(new Position(0, 0));
        world.AddMob(mob);
        mob.AddEffect(new PoisonEffect());

        Run(world, 5000);   // poisoned during 3 seconds

        Assert.That(mob.HpBar, Is.EqualTo(2000 - 3 * 10));
        Assert.That(world.Score, Is.EqualTo(3 * 10));
    }

    [Test]
    public void aNewMobKnowsItsMaximumHealthToo()
    {
        Assert.That(new BossMob(new Position(0, 0)).MaxHp, Is.EqualTo(2000));
    }
}
