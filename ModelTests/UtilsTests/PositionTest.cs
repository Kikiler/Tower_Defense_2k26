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
        Assert.That(p1, Is.EqualTo(p2));
        Assert.That(p1.Distance(p2), Is.Zero);
    }
}