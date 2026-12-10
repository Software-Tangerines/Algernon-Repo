using UnityEngine;

/// <summary>
/// Stand-in for the maze (F2) when no <see cref="IMazeQuery"/> exists in the scene.
/// Spawn is (0, 0). ExitCell is (7, 2) to match the level-one test layout.
/// </summary>
public class NullMaze : IMazeQuery
{
    private const int Size = 5;

    /// <inheritdoc/>
    public bool IsWalkable(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Size && cell.y >= 0 && cell.y < Size;
    }

    /// <inheritdoc/>
    public Vector2Int SpawnCell => new Vector2Int(0, 0);

    // Keep the level-one test exit until the static layout is replaced.
    /// <inheritdoc/>
    public Vector2Int ExitCell => new Vector2Int(7, 2);

    /// <inheritdoc/>
    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x, cell.y, 0f);
    }
}
