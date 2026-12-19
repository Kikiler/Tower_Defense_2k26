using System;

namespace Tower_Defense.Models.Scores;

/// <summary>
///     one finished game : its score, how it ended, the last wave reached and when it was played
/// </summary>
public record ScoreEntry(int Score, GameResult Result, int Wave, DateTime Date);
