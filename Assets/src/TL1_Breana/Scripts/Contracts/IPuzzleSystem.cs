using UnityEngine;

/// <summary>
/// What the coordinator (F1) needs from the puzzle and cheese system (F3).
/// Implemented by PuzzleTestLevel; <see cref="NullPuzzles"/> is used until one is found in the scene.
/// </summary>
public interface IPuzzleSystem
{
    /// <summary>Tells the puzzle system where the player is. Called every frame while Playing.</summary>
    /// <param name="cell">The player's current grid cell.</param>
    void NotifyPlayerCell(Vector2Int cell);

    /// <summary>True once every objective (all cheese) is collected, which opens the exit.</summary>
    bool AllObjectivesComplete { get; }

    /// <summary>Restores all objectives for a new attempt. Called at every level start.</summary>
    void ResetPuzzles();
}
