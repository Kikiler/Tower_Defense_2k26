using CommunityToolkit.Mvvm.ComponentModel;
using Tower_Defense.Models.Scores;

namespace Tower_Defense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial ViewModelBase CurrentPage { get; set; }

    private readonly IScoreStore _scores;

    public MainViewModel() : this(new JsonScoreStore(JsonScoreStore.DefaultPath))
    {
    }

    public MainViewModel(IScoreStore scores)
    {
        _scores = scores;
        CurrentPage = new MenuViewModel(_scores.Load(), ShowGame);   // the game opens on the menu
    }

    private void ShowGame() => CurrentPage = new GameViewModel(ShowGameOver, ShowGame);

    private void ShowMenu() => CurrentPage = new MenuViewModel(_scores.Load(), ShowGame);

    private void ShowGameOver(ScoreEntry entry)
    {
        _scores.Add(entry);
        CurrentPage = new GameOverViewModel(entry.Result, entry.Score, ShowGame, ShowMenu);
    }
}
