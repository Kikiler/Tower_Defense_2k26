using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Tower_Defense.Models.Scores;

namespace Tower_Defense.ViewModels;

/// <summary>
///     main menu of the game, with the last score and the best ones
/// </summary>
/// <param name="scores">every finished game, from the oldest to the latest</param>
/// <param name="onStart">called when the player starts a game</param>
public partial class MenuViewModel(IReadOnlyList<ScoreEntry> scores, Action onStart) : ViewModelBase
{
    private const int TopCount = 5;
    private const string NoScore = "-";

    public string BestScore { get; } = scores.Count == 0 ? NoScore : $"{scores.Max(entry => entry.Score)}";
    public string LastScore { get; } = scores.Count == 0 ? NoScore : $"{scores[^1].Score}";

    /// <summary>the best games, one line of text for each</summary>
    public List<string> TopScores { get; } = scores
        .OrderByDescending(entry => entry.Score)
        .Take(TopCount)
        .Select((entry, i) => $"{i + 1}.  {entry.Score} pts  -  vague {entry.Wave}  -  {entry.Date:dd/MM/yyyy HH:mm}")
        .ToList();

    [RelayCommand]
    private void StartGame() => onStart();
}
