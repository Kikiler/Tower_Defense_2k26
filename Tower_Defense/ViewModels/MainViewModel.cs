using CommunityToolkit.Mvvm.ComponentModel;

namespace Tower_Defense.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial ViewModelBase CurrentPage { get; set; }

    public MainViewModel()
    {
        CurrentPage = new GameViewModel(ShowGameOver);
    }

    private void ShowGame() => CurrentPage = new GameViewModel(ShowGameOver);

    private void ShowGameOver(bool won, int score)
        => CurrentPage = new GameOverViewModel(won, score, ShowGame);
}
