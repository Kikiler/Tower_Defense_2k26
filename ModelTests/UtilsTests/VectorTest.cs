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
        Assert.That(v2, !Is.EqualTo(v1));
    }
}