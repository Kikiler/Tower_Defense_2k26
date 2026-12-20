// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.ViewModels;

[TestFixture]
internal class HealthBarTest
{
    private static MobViewModel WithHealth(double health) => new(0, 0, "Purple", health);

    [Test]
    public void aMobWithAllItsHealthHasAFullGreenBar()
    {
        var mob = WithHealth(1);
        Assert.That(mob.HealthWidth, Is.EqualTo(MobViewModel.BarWidth));
        Assert.That(mob.HealthColor, Is.EqualTo("LimeGreen"));
    }

    [TestCase(0.4, "Orange")]
    [TestCase(0.2, "Red")]
    public void theBarGetsShorterAndChangesColor(double health, string color)
    {
        var mob = WithHealth(health);
        Assert.That(mob.HealthWidth, Is.EqualTo(MobViewModel.BarWidth * health).Within(1e-9));
        Assert.That(mob.HealthColor, Is.EqualTo(color));
    }

    [Test]
    public void theBarNeverGoesOutside()
    {
        Assert.That(WithHealth(-0.5).HealthWidth, Is.Zero);
        Assert.That(WithHealth(3).HealthWidth, Is.EqualTo(MobViewModel.BarWidth));
    }
}
