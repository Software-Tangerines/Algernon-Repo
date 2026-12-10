using System;
using System.Collections.Generic;
using Algernon.Maze;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = System.Random;

public class GeneratedMaze : MonoBehaviour, IGeneratedMaze
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Sprite[] sprites = new Sprite[16];

    private MazeData mazeData;
    private readonly List<MazeGate> gates = new List<MazeGate>();
    private readonly HashSet<MazeGate> openGates = new HashSet<MazeGate>();
    private readonly MazeRenderer mazeRenderer = new MazeRenderer();

    public bool IsGenerated => mazeData != null;

    public Vector2Int SpawnCell => mazeData == null
        ? Vector2Int.zero
        : mazeData.spawnCell;

    public Vector2Int ExitCell => mazeData == null
        ? new Vector2Int(7, 2)
        : mazeData.exitCell;

    public bool IsWalkable(Vector2Int cell)
    {
        if (mazeData == null)
            return cell.x >= 0 && cell.x < 5 && cell.y >= 0 && cell.y < 5;

        return cell.x >= 0 && cell.x < mazeData.Width &&
            cell.y >= 0 && cell.y < mazeData.Height;
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        if (mazeData == null)
            return new Vector3(cell.x, cell.y, 0f);

        return tilemap.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));
    }

    public void Generate(LevelConfig level, int difficulty, int seed)
    {
        if (tilemap == null)
            throw new InvalidOperationException("GeneratedMaze requires a Tilemap reference.");

        MazeConfig config = new MazeConfig(
            seed,
            level.MazeWidth,
            level.MazeHeight,
            difficulty);

        mazeData = new MazeGenerator().Generate(config, tilemap, sprites);
        gates.Clear();
        openGates.Clear();
    }

    public List<MazeGate> CreateGates(
        int count,
        int minimumRegionCellCount,
        int minimumAccessibleCellCount,
        int seed)
    {
        if (mazeData == null)
            throw new InvalidOperationException("Generate the maze before creating gates.");
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));
        if (minimumRegionCellCount < 1)
            throw new ArgumentOutOfRangeException(nameof(minimumRegionCellCount));
        if (minimumAccessibleCellCount < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumAccessibleCellCount));
        if (gates.Count > 0)
            throw new InvalidOperationException("Gates have already been created for this maze.");

        Random random = new Random(seed);
        List<MazeGateCut> cuts = mazeData.CutPassagesForGates(
            count,
            minimumRegionCellCount,
            minimumAccessibleCellCount,
            seed);
        foreach (MazeGateCut cut in cuts)
        {
            List<Vector2Int> cheeseCandidates = new List<Vector2Int>();
            int shortestCheesePathLength = int.MaxValue;
            foreach (Vector2Int regionCell in cut.BlockedRegionCells)
            {
                int pathLength =
                    mazeData.FindPath(cut.BlockedCell, regionCell).Count;
                if (pathLength < 3)
                    continue;

                if (pathLength < shortestCheesePathLength)
                {
                    cheeseCandidates.Clear();
                    shortestCheesePathLength = pathLength;
                }
                if (pathLength == shortestCheesePathLength)
                    cheeseCandidates.Add(regionCell);
            }

            if (cheeseCandidates.Count == 0)
                throw new InvalidOperationException(
                    "A generated gate has no reachable cheese location.");

            Vector2Int cheeseCell =
                cheeseCandidates[random.Next(cheeseCandidates.Count)];
            List<Vector2Int> path =
                mazeData.FindPath(cut.BlockedCell, cheeseCell);
            Vector2Int spikeCell = path[random.Next(1, path.Count - 1)];

            gates.Add(new MazeGate(
                cut.AccessibleCell,
                cut.BlockedCell,
                new List<Vector2Int>(cut.BlockedRegionCells),
                cheeseCell,
                spikeCell));
        }

        mazeRenderer.Build(mazeData, tilemap, sprites);
        return new List<MazeGate>(gates);
    }

    public List<Vector2Int> FindPath(Vector2Int from, Vector2Int to)
    {
        if (mazeData == null)
            throw new InvalidOperationException("Generate the maze before finding a path.");

        return mazeData.FindPath(from, to);
    }

    public void SetGateOpen(MazeGate gate, bool isOpen)
    {
        if (mazeData == null)
            throw new InvalidOperationException("Generate the maze before changing a gate.");
        if (gate == null || !gates.Contains(gate))
            throw new ArgumentException("The gate does not belong to this maze.", nameof(gate));

        bool wasOpen = openGates.Contains(gate);
        if (wasOpen == isOpen)
            return;

        if (isOpen)
        {
            mazeData.removeWall(gate.AccessibleCell, gate.BlockedCell);
            openGates.Add(gate);
        }
        else
        {
            mazeData.AddWall(gate.AccessibleCell, gate.BlockedCell);
            openGates.Remove(gate);
        }

        mazeRenderer.Build(mazeData, tilemap, sprites);
    }

}
