// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Utils;

[TestFixture]
internal class PositionTest
{
    [Test]
    public void posTest()
    {
        var p1 = new Position(0, 0);
        var p2 = p1.Copy();
        Assert.Throws<Exception>(() => p1.X = -3);
        Assert.Throws<Exception>(() => p1.Y = -3);
        Assert.That(p1 != p2);
        Assert.That(p1.Distance(p2), Is.Zero);
    }
}