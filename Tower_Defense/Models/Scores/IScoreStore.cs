using System.Collections.Generic;

namespace Tower_Defense.Models.Scores;

/// <summary>
///     keeps the scores of the finished games
///     the rest of the game does not know where they are stored
/// </summary>
public interface IScoreStore
{
    /// <summary>every finished game, from the oldest to the latest</summary>
    IReadOnlyList<ScoreEntry> Load();

    void Add(ScoreEntry entry);
}
