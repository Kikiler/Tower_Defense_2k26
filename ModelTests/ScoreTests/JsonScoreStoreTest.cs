// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Scores;

[TestFixture]
internal class JsonScoreStoreTest
{
    private static readonly ScoreEntry First = new(300, GameResult.Lost, 2, new DateTime(2026, 12, 18, 10, 0, 0));
    private static readonly ScoreEntry Second = new(2575, GameResult.Won, 3, new DateTime(2026, 12, 19, 15, 30, 0));

    private string _folder = "";
    private string _path = "";

    [SetUp]
    public void SetUp()
    {
        _folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        _path = Path.Combine(_folder, "scores.json");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
    }

    [Test]
    public void noFileMeansNoScore()
    {
        Assert.That(new JsonScoreStore(_path).Load(), Is.Empty);
    }

    [Test]
    public void scoresAreStillThereAfterRestart()
    {
        new JsonScoreStore(_path).Add(First);
        new JsonScoreStore(_path).Add(Second);

        // a new store on the same file = the game was closed and opened again
        Assert.That(new JsonScoreStore(_path).Load(), Is.EqualTo(new[] { First, Second }));
    }

    [Test]
    public void defaultFileIsInTheProjectFolder()
    {
        var folder = Path.GetDirectoryName(JsonScoreStore.DefaultPath)!;
        Assert.That(File.Exists(Path.Combine(folder, "Tower_Defense.sln")));
    }

    [Test]
    public void damagedFileDoesNotCrash()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(_path, "[{ not json");
        var store = new JsonScoreStore(_path);

        Assert.That(store.Load(), Is.Empty);
        store.Add(First);
        Assert.That(store.Load(), Is.EqualTo(new[] { First }));
    }
}
