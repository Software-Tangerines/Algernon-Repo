using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// What the coordinator (F1) needs from the maze (F2): spawn and exit cells, and grid-to-world conversion.
/// Implemented by the maze feature; <see cref="NullMaze"/> is used when the scene has no maze feature.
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

/// <summary>
/// Optional generation capability for maze implementations used by generated levels.
/// </summary>
public interface IGeneratedMaze : IMazeQuery
{
    void Generate(LevelConfig level, int difficulty, int seed);

    List<MazeGate> CreateGates(
        int count,
        int minimumRegionCellCount,
        int minimumAccessibleCellCount,
        int seed);

    List<Vector2Int> FindPath(Vector2Int from, Vector2Int to);

    void SetGateOpen(MazeGate gate, bool isOpen);
}

/// <summary>
/// A generated gate separates an accessible maze cell from a region behind its door.
/// </summary>
public sealed class MazeGate
{
    public Vector2Int AccessibleCell { get; }
    public Vector2Int BlockedCell { get; }
    public IReadOnlyList<Vector2Int> BlockedRegionCells { get; }
    public Vector2Int CheeseCell { get; }
    public Vector2Int SpikeCell { get; }

    public MazeGate(
        Vector2Int accessibleCell,
        Vector2Int blockedCell,
        IReadOnlyList<Vector2Int> blockedRegionCells,
        Vector2Int cheeseCell,
        Vector2Int spikeCell)
    {
        AccessibleCell = accessibleCell;
        BlockedCell = blockedCell;
        BlockedRegionCells = blockedRegionCells;
        CheeseCell = cheeseCell;
        SpikeCell = spikeCell;
    }
}

/// <summary>
/// Optional setup capability for puzzle systems that place content in generated mazes.
/// </summary>
public interface ILevelPuzzleSetup
{
    void ConfigureForLevel(LevelConfig level, IMazeQuery maze, int seed);
}
