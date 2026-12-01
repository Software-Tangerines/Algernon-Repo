using UnityEngine;

/// <summary>
/// Stand-in for the maze (F2) until a real <see cref="IMazeQuery"/> exists.
/// Spawn is (0, 0). ExitCell is temporarily (7, 2) to match the puzzle level's exit; revert once F2 is connected.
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

    // Original: new Vector2Int(Size - 1, Size - 1). Temporarily changed to match Blake's exit cell.
    /// <inheritdoc/>
    public Vector2Int ExitCell => new Vector2Int(7, 2);

    /// <inheritdoc/>
    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x, cell.y, 0f);
    }
}
