using UnityEngine;

/// <summary>
/// What the coordinator (F1) needs from the maze (F2): spawn and exit cells, and grid-to-world conversion.
/// Implemented by the maze feature; <see cref="NullMaze"/> is used until it exists.
/// </summary>
public interface IMazeQuery
{
    /// <summary>Whether the player can stand on this cell (floor, not wall).</summary>
    /// <param name="cell">Grid cell to check.</param>
    /// <returns>True if the cell is walkable.</returns>
    bool IsWalkable(Vector2Int cell);

    /// <summary>Grid cell where the player starts each level.</summary>
    Vector2Int SpawnCell { get; }

    /// <summary>Grid cell of the exit. Passed to ReachExitRule at every level start.</summary>
    Vector2Int ExitCell { get; }

    /// <summary>Converts a grid cell to its world-space position.</summary>
    /// <param name="cell">Grid cell to convert.</param>
    /// <returns>World position of the cell's centre.</returns>
    Vector3 CellToWorld(Vector2Int cell);
}
