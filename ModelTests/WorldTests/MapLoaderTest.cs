// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Utils;
using Tower_Defense.Models.World;

[TestFixture]
internal class MapLoaderTest
{
    private string _path = "";

    [SetUp]
    public void SetUp() => _path = Path.GetTempFileName();

    [TearDown]
    public void TearDown() => File.Delete(_path);

    [Test]
    public void theMapOfTheGameIsValid()
    {
        var map = MapLoader.Load(MapLoader.DefaultPath);
        Assert.That(map.IsPath(map.Spawn.X, map.Spawn.Y));
        Assert.That(map.IsPath(map.NexusPosition.X, map.NexusPosition.Y));
    }

    [Test]
    public void anotherMapOnlyNeedsAnotherFile()
    {
        File.WriteAllText(_path, """{ "width": 5, "height": 4, "corners": [{ "x": 0, "y": 1 }, { "x": 3, "y": 1 }, { "x": 3, "y": 3 }] }""");

        var map = MapLoader.Load(_path);

        Assert.That(map.Width, Is.EqualTo(5));
        Assert.That(map.Height, Is.EqualTo(4));
        Assert.That(map.Spawn, Is.EqualTo(new Position(0, 1)));
        Assert.That(map.NexusPosition, Is.EqualTo(new Position(3, 3)));
        Assert.That(map.Path, Has.Count.EqualTo(6));
    }

    [TestCase("""{ "width": 5, "height": 4, "corners": [{ "x": 0, "y": 1 }, { "x": 9, "y": 1 }] }""")]   // outside the map
    [TestCase("""{ "width": 5, "height": 4, "corners": [{ "x": 0, "y": 1 }, { "x": 2, "y": 3 }] }""")]   // diagonal
    [TestCase("""{ "width": 5, "height": 4 }""")]                                                        // no route
    public void aWrongMapIsRefused(string json)
    {
        File.WriteAllText(_path, json);
        Assert.Throws<ArgumentException>(() => MapLoader.Load(_path));
    }
}
