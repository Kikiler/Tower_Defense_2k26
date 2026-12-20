// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class TowerTest
{
    private const int TickMs = 16;

    // straight route, from the bottom to the top of the map
    private static World NewWorld(int gold = 1000) => new(gold, new Map(16, 8, [new Position(8, 7), new Position(8, 0)]));

    private static void Run(World world, int ms)
    {
        for (var t = 0; t < ms; t += TickMs) world.Update(TickMs);
    }

    private static Tower BuildTower(World world, int x, int y)
    {
        world.Build(new BaseTowerFactory(), x, y);
        return world.TowerAt(new Position(x, y))!;
    }

    [Test]
    public void anUpgradeCostsGold()
    {
        var world = NewWorld();
        var tower = BuildTower(world, 7, 4);
        var budget = world.Budget;
        var cost = tower.UpgradeCost;

        Assert.That(world.Upgrade(tower));
        Assert.That(tower.Level, Is.EqualTo(2));
        Assert.That(world.Budget, Is.EqualTo(budget - cost));
    }

    [Test]
    public void noUpgradeWithoutEnoughGold()
    {
        var world = NewWorld(new BaseTowerFactory().Price);
        var tower = BuildTower(world, 7, 4);

        Assert.That(world.Upgrade(tower), Is.False);
        Assert.That(tower.Level, Is.EqualTo(1));
        Assert.That(world.Budget, Is.Zero);
    }

    [Test]
    public void noUpgradeAboveTheMaximumLevel()
    {
        var world = NewWorld();
        var tower = BuildTower(world, 7, 4);
        while (world.Upgrade(tower)) { }
        var budget = world.Budget;

        Assert.That(tower.Level, Is.EqualTo(3));
        Assert.That(world.Upgrade(tower), Is.False);
        Assert.That(world.Budget, Is.EqualTo(budget));
    }

    [Test]
    public void aTowerIsSoldOnlyOnce()
    {
        var world = NewWorld();
        var tower = BuildTower(world, 7, 4);
        var budget = world.Budget;

        world.Sell(tower);
        world.Sell(tower);

        Assert.That(!world.HasTowerAt(new Position(7, 4)));
        Assert.That(world.Budget, Is.EqualTo(budget + tower.GoldValue()));
    }

    // a healthy mob next to the tower and a weak one further, but still in the range
    private static (Mob Close, Mob Weak) AddTwoMobs(World world)
    {
        var weak = new BaseMob(new Position(8, 7));
        weak.TakeDamage(60);
        world.AddMob(weak);
        Run(world, 2000);

        var close = new BaseMob(new Position(8, 7));
        world.AddMob(close);
        return (close, weak);
    }

    [Test]
    public void theClosestMobIsTheDefaultTarget()
    {
        var world = NewWorld();
        var (close, _) = AddTwoMobs(world);
        var tower = BuildTower(world, 7, 7);

        tower.TargetAmong(world.Entities);
        Assert.That(tower.Target, Is.SameAs(close));
    }

    [Test]
    public void theStrategyCanBeChanged()
    {
        var world = NewWorld();
        var (_, weak) = AddTwoMobs(world);
        var tower = BuildTower(world, 7, 7);

        tower.Strategy = new WeakerFirst(tower.Position);
        tower.TargetAmong(world.Entities);
        Assert.That(tower.Target, Is.SameAs(weak));
    }

    [Test]
    public void aMobOutOfRangeIsNeverTheTarget()
    {
        var world = NewWorld();
        AddTwoMobs(world);
        var tower = BuildTower(world, 0, 0);

        tower.Strategy = new WeakerFirst(tower.Position);
        tower.TargetAmong(world.Entities);
        Assert.That(tower.Target, Is.Null);
    }
}
