// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Utils;

[TestFixture]
internal class VectorTest
{
    [Test]
    public void BaseBehaviour()
    {
        var v1 = new Vector(1, 1);
        var v2 = v1.Copy();
        Assert.That(v1.Norm(), Is.EqualTo(Math.Sqrt(2)));
        Assert.That(v2 != v1);
    }

    [Test]
    public void towardsIsAUnitVector()
    {
        var v = Vector.Towards(new Position(0, 0), new Position(3, 4));
        Assert.That(v.X, Is.EqualTo(0.6).Within(1e-9));
        Assert.That(v.Y, Is.EqualTo(0.8).Within(1e-9));
    }

    [Test]
    public void towardsTheSamePositionIsZero()
    {
        var v = Vector.Towards(new Position(2, 2), new Position(2, 2));
        Assert.That(v.Norm(), Is.Zero);
    }
}
