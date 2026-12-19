using System;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Scores;

namespace Tower_Defense.ViewModels;

/// <summary>
///     what the game over page shows : the result, the score and buttons to play again or go to the menu
/// </summary>
public partial class GameOverViewModel(GameResult result, int score, Action onReplay, Action onMenu) : ViewModelBase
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

    [RelayCommand]
    private void OpenMenu() => onMenu();
}
