using System;
using CommunityToolkit.Mvvm.Input;

namespace Tower_Defense.ViewModels;

/// <summary>
///     what the game over page shows : the result, the score and a button to play again
/// </summary>
public partial class GameOverViewModel(GameResult result, int score, Action onReplay) : ViewModelBase
{
    public string Title { get; } = result switch
    {
        GameResult.Won => "Gagné !",
        GameResult.Lost => "Perdu...",
        _ => "Partie arrêtée"
    };
    public int Score { get; } = score;

    [RelayCommand]
    private void Replay() => onReplay();
}
