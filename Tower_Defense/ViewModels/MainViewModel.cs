using CommunityToolkit.Mvvm.ComponentModel;
using Tower_Defense.Models.Scores;

namespace Tower_Defense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial ViewModelBase CurrentPage { get; set; }

    public MainViewModel()
    {
        CurrentPage = new GameViewModel(ShowGameOver, ShowGame);
    }

    private void ShowGame() => CurrentPage = new GameViewModel(ShowGameOver, ShowGame);

    private void ShowMenu() => CurrentPage = new MenuViewModel(ShowGame);

    private void ShowGameOver(GameResult result, int score)
        => CurrentPage = new GameOverViewModel(result, score, ShowGame, ShowMenu);
}
