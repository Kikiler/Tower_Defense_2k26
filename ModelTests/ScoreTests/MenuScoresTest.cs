// ReSharper disable all CheckNamespace
// Please ensure all the tests are contained within the same namespace

using Tower_Defense.Models.Scores;
using Tower_Defense.ViewModels;

[TestFixture]
internal class MenuScoresTest
{
    private static MenuViewModel MenuWith(params int[] scores)
    {
        var entries = scores.Select(s => new ScoreEntry(s, GameResult.Lost, 1, new DateTime(2026, 12, 19))).ToList();
        return new MenuViewModel(entries, () => { });
    }

    [Test]
    public void bestIsTheHighestAndLastIsTheLatest()
    {
        var menu = MenuWith(100, 900, 400);
        Assert.That(menu.BestScore, Is.EqualTo("900"));
        Assert.That(menu.LastScore, Is.EqualTo("400"));
    }

    [Test]
    public void topScoresKeepsTheFiveBestInOrder()
    {
        var menu = MenuWith(10, 60, 30, 50, 20, 40);
        Assert.That(menu.TopScores, Has.Count.EqualTo(5));
        Assert.That(menu.TopScores[0], Does.StartWith("1.  60 pts"));
        Assert.That(menu.TopScores[4], Does.StartWith("5.  20 pts"));
    }

    [Test]
    public void noGameYet()
    {
        var menu = MenuWith();
        Assert.That(menu.BestScore, Is.EqualTo("-"));
        Assert.That(menu.LastScore, Is.EqualTo("-"));
        Assert.That(menu.TopScores, Is.Empty);
    }
}
