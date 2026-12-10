using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RandomizedPuzzleCellPlacementTests
{
    [Test]
    public void Choose_ReturnsUniqueWalkableCellsAwayFromSpawnAndExit()
    {
        var maze = new TestMaze();

        List<Vector2Int> cells = RandomizedPuzzleCellPlacement.Choose(
            maze,
            4,
            4,
            6,
            1234);

        Assert.AreEqual(6, cells.Count);
        Assert.AreEqual(cells.Count, new HashSet<Vector2Int>(cells).Count);
        foreach (Vector2Int cell in cells)
        {
            Assert.IsTrue(maze.IsWalkable(cell));
            Assert.AreNotEqual(maze.SpawnCell, cell);
            Assert.AreNotEqual(maze.ExitCell, cell);
        }
    }

    [Test]
    public void Choose_ThrowsWhenThereAreNotEnoughValidCells()
    {
        var maze = new TestMaze();

        Assert.Throws<InvalidOperationException>(() =>
            RandomizedPuzzleCellPlacement.Choose(maze, 4, 4, 20, 1234));
    }

    private sealed class TestMaze : IMazeQuery
    {
        public Vector2Int SpawnCell => Vector2Int.zero;
        public Vector2Int ExitCell => new Vector2Int(3, 3);

        public bool IsWalkable(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < 4 &&
                cell.y >= 0 && cell.y < 4 &&
                cell != new Vector2Int(1, 1);
        }

        public Vector3 CellToWorld(Vector2Int cell)
        {
            return new Vector3(cell.x, cell.y, 0f);
        }
    }
}
