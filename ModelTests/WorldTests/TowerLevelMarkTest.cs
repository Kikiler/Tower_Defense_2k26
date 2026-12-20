// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Avalonia.Media;
using Tower_Defense.ViewModels;

[TestFixture]
internal class TowerLevelMarkTest
{
    private static TileViewModel TileWithLevel(int level) => new(Brushes.Green, 0, 0) { TowerLevel = level };

    [TestCase(0, false, false)]   // no tower
    [TestCase(1, false, false)]
    [TestCase(2, true, false)]
    [TestCase(3, true, true)]
    public void marksOfEachLevel(int level, bool goldenTip, bool blackBase)
    {
        var tile = TileWithLevel(level);
        Assert.That(tile.HasGoldenTip, Is.EqualTo(goldenTip));
        Assert.That(tile.HasBlackBase, Is.EqualTo(blackBase));
    }

    [Test]
    public void theViewIsToldWhenTheMarksChange()
    {
        var tile = TileWithLevel(1);
        var changed = new List<string?>();
        tile.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        tile.TowerLevel = 3;

        Assert.That(changed, Does.Contain(nameof(TileViewModel.HasGoldenTip)));
        Assert.That(changed, Does.Contain(nameof(TileViewModel.HasBlackBase)));
    }
}
