using UnityEngine;

/// <summary>
/// Stand-in for the puzzle system (F3) when none is in the scene.
/// Reports all objectives complete, so the exit is always open.
/// </summary>
public class NullPuzzles : IPuzzleSystem
{
    /// <inheritdoc/>
    public void NotifyPlayerCell(Vector2Int cell) { }

    /// <inheritdoc/>
    public bool AllObjectivesComplete => true;

    /// <inheritdoc/>
    public void ResetPuzzles() { }
}
