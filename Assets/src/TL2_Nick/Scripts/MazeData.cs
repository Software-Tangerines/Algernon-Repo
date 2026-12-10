using System;
using UnityEngine;
using Random = System.Random;
using System.Collections.Generic;

// maze info and nitty gritty details
// PLUS ALL THE HELPER FUNCTIONS

namespace Algernon.Maze {

public sealed class MazeGateCut {
    public Vector2Int AccessibleCell { get; }
    public Vector2Int BlockedCell { get; }
    public IReadOnlyCollection<Vector2Int> BlockedRegionCells { get; }

    public MazeGateCut(
        Vector2Int accessibleCell,
        Vector2Int blockedCell,
        IReadOnlyCollection<Vector2Int> blockedRegionCells) {
        AccessibleCell = accessibleCell;
        BlockedCell = blockedCell;
        BlockedRegionCells = blockedRegionCells;
    }
}

public class MazeData {
    //public MazeConfig Config;
    public int Width;
    public int Height;

    // 2d array with type class Cell for maze itself
    public Cell[,] Grid;

    // both spawn and exit for the maze
    public Vector2Int spawnCell;
    public Vector2Int exitCell;

    // constructor
    public MazeData(MazeConfig config) {
        //Config = config;
        Width = config.Width;
        Height = config.Height;
        Grid = new Cell[Width, Height];

        // cycles through the new 2d array, and makes a new cell with a x and y value for each
        for (int x = 0; x < config.Width; x++)
            for (int y = 0; y < config.Height; y++)
                Grid[x, y] = new Cell(new Vector2Int(x, y));
    }

    // gets cells in grid by REFERENCE NOT VALUE
    public Cell cellAt(Vector2Int cell) {
        // if (cell.x < 0 || cell.x >= Width || cell.y < 0  || cell.y >= Height)
        //     throw new System.ArgumentOutOfRangeException(nameof(cell), cell, "Cell outside grid bounds.");
        return Grid[cell.x, cell.y];
    }

    // takes 2 walls and removes the wall between them
    public void removeWall(Vector2Int a, Vector2Int b){
        WallFlags side = dirBetween(a, b);
        // logical AND operator with complement operator to remove only the side necessary and leave the rest alone
        cellAt(a).Walls &= ~side;
        // get other wall from other cell and remove that
        side = dirBetween(b, a);
        cellAt(b).Walls &= ~side;
    }

    public void AddWall(Vector2Int a, Vector2Int b) {
        cellAt(a).Walls |= dirBetween(a, b);
        cellAt(b).Walls |= dirBetween(b, a);
    }

    public bool IsPassageOpen(Vector2Int a, Vector2Int b) {
        if (!IsInside(a) || !IsInside(b))
            return false;

        Vector2Int direction = b - a;
        if (direction != Vector2Int.up &&
            direction != Vector2Int.down &&
            direction != Vector2Int.left &&
            direction != Vector2Int.right)
            return false;

        return (cellAt(a).Walls & dirBetween(a, b)) == 0;
    }

    public int OpenRandomPassages(int count, Random random) {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));
        if (random == null)
            throw new ArgumentNullException(nameof(random));

        List<MazePassage> closedPassages = new List<MazePassage>();
        for (int x = 0; x < Width; x++) {
            for (int y = 0; y < Height; y++) {
                Vector2Int cell = new Vector2Int(x, y);
                Vector2Int east = cell + Vector2Int.right;
                Vector2Int north = cell + Vector2Int.up;
                if (IsInside(east) && !IsPassageOpen(cell, east))
                    closedPassages.Add(new MazePassage(cell, east));
                if (IsInside(north) && !IsPassageOpen(cell, north))
                    closedPassages.Add(new MazePassage(cell, north));
            }
        }

        int opened = Math.Min(count, closedPassages.Count);
        for (int i = 0; i < opened; i++) {
            int passageIndex = random.Next(closedPassages.Count);
            MazePassage passage = closedPassages[passageIndex];
            removeWall(passage.CellA, passage.CellB);
            closedPassages.RemoveAt(passageIndex);
        }

        return opened;
    }
    
    // takes 2 cells and finds the wall between them
    public static WallFlags dirBetween(Vector2Int from, Vector2Int to){
        // vector math
        Vector2Int dir = to - from;
        if (dir == Vector2Int.up) 
            return WallFlags.North;
        if (dir == Vector2Int.down) 
            return WallFlags.South;
        if (dir == Vector2Int.right) 
            return WallFlags.East;
        if (dir == Vector2Int.left) 
            return WallFlags.West;
        else 
            return WallFlags.North; // FIX LATER
    }

    // places spawn at origin, places exit at furthest possible loc
    public static void placeSpawnExit(MazeData maze, System.Random rng) {
        Vector2Int spawn = new Vector2Int(0, 0);
        maze.spawnCell = spawn;
        // exit cell is farthest from spawn, so mazes aren't easy
        maze.exitCell = furthestCell(maze, spawn);
    }

    // 2 cells, finds furthest cell from first
    // BFS WITH EXTRA STEPS
    public static Vector2Int furthestCell(MazeData maze, Vector2Int from) {

            // dictionary for cell and dist
            Dictionary<Vector2Int, int> visited = new Dictionary<Vector2Int, int>();
            visited.Add(from, 0);

            // queue for holding cells
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            queue.Enqueue(from);
 
            // initial vars
            Vector2Int furthest = from;
            int furthestDist = 0;
            int dist = 0;
 
            while (queue.Count > 0) {
                // take new cell for consideration
                Vector2Int current = queue.Dequeue();
                dist = visited[current];
 
                // if dist is greatest, set it and furthesetdist
                if (dist > furthestDist) {
                    furthestDist = dist;
                    furthest = current;
                }
 
                foreach (Vector2Int next in maze.neighbors(current)) {
                    // skip over if dict contains next cell
                    if (visited.ContainsKey(next)) 
                        continue;
                    // enqueue next cells and increment dist
                    visited[next] = dist + 1;
                    queue.Enqueue(next);
                }
            }
 
            return furthest;
        }

    // takes a cell and gets the neighbors in the form of a list, depending on the walls
    public List<Vector2Int> neighbors(Vector2Int cell){
        List<Vector2Int> neighbors = new List<Vector2Int>();
        Cell curr = cellAt(cell);
        //Debug.Log("not here in neighbors");
        if ((curr.Walls & WallFlags.North) == 0)
            neighbors.Add(cell + Vector2Int.up);
        if ((curr.Walls & WallFlags.South) == 0)
            neighbors.Add(cell + Vector2Int.down);
        if ((curr.Walls & WallFlags.East) == 0)
            neighbors.Add(cell + Vector2Int.right);
        if ((curr.Walls & WallFlags.West) == 0)
            neighbors.Add(cell + Vector2Int.left);
        return neighbors;
    }

    public HashSet<Vector2Int> ReachableCellsFrom(Vector2Int from) {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        visited.Add(from);
        queue.Enqueue(from);

        while (queue.Count > 0) {
            Vector2Int current = queue.Dequeue();
            foreach (Vector2Int next in neighbors(current)) {
                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return visited;
    }

    public HashSet<Vector2Int> ReachableCellsFromExcludingEdge(
        Vector2Int from,
        Vector2Int edgeA,
        Vector2Int edgeB) {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        visited.Add(from);
        queue.Enqueue(from);

        while (queue.Count > 0) {
            Vector2Int current = queue.Dequeue();
            foreach (Vector2Int next in neighbors(current)) {
                bool isExcludedEdge =
                    (current == edgeA && next == edgeB) ||
                    (current == edgeB && next == edgeA);
                if (!isExcludedEdge && visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return visited;
    }

    public List<MazeGateCut> CutPassagesForGates(
        int count,
        int minimumRegionCellCount,
        int minimumAccessibleCellCount,
        int seed) {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));
        if (minimumRegionCellCount < 1)
            throw new ArgumentOutOfRangeException(nameof(minimumRegionCellCount));
        if (minimumAccessibleCellCount < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumAccessibleCellCount));

        Random random = new Random(seed);
        HashSet<Vector2Int> currentCore = ReachableCellsFrom(spawnCell);
        List<MazeGateCut> cuts = new List<MazeGateCut>();
        List<Vector2Int> requiredAccessibleCells = new List<Vector2Int>();

        for (int gateIndex = 0; gateIndex < count; gateIndex++) {
            List<GateCutCandidate> candidates = FindGateCutCandidates(
                currentCore,
                minimumRegionCellCount,
                minimumAccessibleCellCount,
                requiredAccessibleCells);
            if (candidates.Count == 0) {
                throw new InvalidOperationException(
                    $"Could not place gate {gateIndex + 1} of {count} without blocking the exit or puzzle controls.");
            }

            GateCutCandidate candidate = candidates[random.Next(candidates.Count)];
            AddWall(candidate.AccessibleCell, candidate.BlockedCell);
            cuts.Add(new MazeGateCut(
                candidate.AccessibleCell,
                candidate.BlockedCell,
                candidate.BlockedRegionCells));
            requiredAccessibleCells.Add(candidate.AccessibleCell);
            currentCore = candidate.AccessibleCells;
        }

        return cuts;
    }

    public List<Vector2Int> FindPath(Vector2Int from, Vector2Int to) {
        Dictionary<Vector2Int, Vector2Int> previous =
            new Dictionary<Vector2Int, Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        previous.Add(from, from);
        queue.Enqueue(from);

        while (queue.Count > 0 && !previous.ContainsKey(to)) {
            Vector2Int current = queue.Dequeue();
            foreach (Vector2Int next in neighbors(current)) {
                if (previous.ContainsKey(next))
                    continue;

                previous.Add(next, current);
                queue.Enqueue(next);
            }
        }

        if (!previous.ContainsKey(to))
            return new List<Vector2Int>();

        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int cell = to;
        while (cell != from) {
            path.Add(cell);
            cell = previous[cell];
        }
        path.Add(from);
        path.Reverse();
        return path;
    }

    private bool IsInside(Vector2Int cell) {
        return cell.x >= 0 && cell.x < Width &&
            cell.y >= 0 && cell.y < Height;
    }

    private List<GateCutCandidate> FindGateCutCandidates(
        HashSet<Vector2Int> currentCore,
        int minimumRegionCellCount,
        int minimumAccessibleCellCount,
        IReadOnlyCollection<Vector2Int> requiredAccessibleCells) {
        List<GateCutCandidate> candidates = new List<GateCutCandidate>();
        foreach (Vector2Int cell in currentCore) {
            TryAddGateCutCandidate(
                cell,
                cell + Vector2Int.right,
                currentCore,
                minimumRegionCellCount,
                minimumAccessibleCellCount,
                requiredAccessibleCells,
                candidates);
            TryAddGateCutCandidate(
                cell,
                cell + Vector2Int.up,
                currentCore,
                minimumRegionCellCount,
                minimumAccessibleCellCount,
                requiredAccessibleCells,
                candidates);
        }

        return candidates;
    }

    private void TryAddGateCutCandidate(
        Vector2Int cellA,
        Vector2Int cellB,
        HashSet<Vector2Int> currentCore,
        int minimumRegionCellCount,
        int minimumAccessibleCellCount,
        IReadOnlyCollection<Vector2Int> requiredAccessibleCells,
        List<GateCutCandidate> candidates) {
        if (!currentCore.Contains(cellB) || !IsPassageOpen(cellA, cellB))
            return;

        HashSet<Vector2Int> accessibleCells =
            ReachableCellsFromExcludingEdge(spawnCell, cellA, cellB);
        HashSet<Vector2Int> blockedRegionCells =
            new HashSet<Vector2Int>(currentCore);
        blockedRegionCells.ExceptWith(accessibleCells);

        if (blockedRegionCells.Count < minimumRegionCellCount ||
            blockedRegionCells.Contains(exitCell))
            return;

        int accessiblePlacementCount = accessibleCells.Count - 1;
        if (accessibleCells.Contains(exitCell))
            accessiblePlacementCount--;
        if (accessiblePlacementCount < minimumAccessibleCellCount)
            return;

        foreach (Vector2Int requiredCell in requiredAccessibleCells) {
            if (!accessibleCells.Contains(requiredCell))
                return;
        }

        Vector2Int accessibleCell =
            accessibleCells.Contains(cellA) ? cellA : cellB;
        Vector2Int blockedCell =
            blockedRegionCells.Contains(cellA) ? cellA : cellB;

        bool hasCheesePath = false;
        foreach (Vector2Int regionCell in blockedRegionCells) {
            if (FindPath(blockedCell, regionCell).Count >= 3) {
                hasCheesePath = true;
                break;
            }
        }
        if (!hasCheesePath)
            return;

        candidates.Add(new GateCutCandidate(
            accessibleCell,
            blockedCell,
            accessibleCells,
            blockedRegionCells));
    }

    private sealed class GateCutCandidate {
        public Vector2Int AccessibleCell { get; }
        public Vector2Int BlockedCell { get; }
        public HashSet<Vector2Int> AccessibleCells { get; }
        public HashSet<Vector2Int> BlockedRegionCells { get; }

        public GateCutCandidate(
            Vector2Int accessibleCell,
            Vector2Int blockedCell,
            HashSet<Vector2Int> accessibleCells,
            HashSet<Vector2Int> blockedRegionCells) {
            AccessibleCell = accessibleCell;
            BlockedCell = blockedCell;
            AccessibleCells = accessibleCells;
            BlockedRegionCells = blockedRegionCells;
        }
    }

    private struct MazePassage {
        public Vector2Int CellA { get; }
        public Vector2Int CellB { get; }

        public MazePassage(Vector2Int cellA, Vector2Int cellB) {
            CellA = cellA;
            CellB = cellB;
        }
    }

    // DETERMINES IF PATH BETWEEN 2 CELLS, LITERALLY JUST BFS
    public static bool solvable(MazeData maze, Vector2Int from, Vector2Int to) {
        return maze.ReachableCellsFrom(from).Contains(to);
    }


}


}