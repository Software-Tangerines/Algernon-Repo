using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.TestTools;
using System;

namespace Algernon.Maze {

public class algosTest {

    // true if mazes is same, false if mazes are diff
    public static bool mazesEq(MazeData maze, MazeData maze2) {
        if (maze.Width != maze2.Width || maze.Height != maze2.Height)
            return false;

        for (int x = 0; x < maze.Width; x++) {
            for (int y = 0; y < maze.Height; y++) {
                if (maze.Grid[x, y].Walls != maze2.Grid[x, y].Walls)
                    return false;
            }
        }

        return true;
    }

    [Test]
    public void dynamicBinding(){

        MazeConfig config = new MazeConfig(1234, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new BraidedAlgo();
        algo.Carve(maze, seed);
        algo.PostProcess(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new RBTalgo();
        algo2.Carve(maze2, seed2);
        algo2.PostProcess(maze2, seed2);

        // make sure mazes ARENT equal, since braided messed with dead ends
        Assert.IsFalse(mazesEq(maze, maze2));
    }

    [Test]
    public void diffSeeds(){

        MazeConfig config = new MazeConfig(453453, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new RBTalgo();
        algo.Carve(maze, seed);
        algo.PostProcess(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new RBTalgo();
        algo2.Carve(maze2, seed2);
        algo2.PostProcess(maze2, seed2);

        Assert.IsFalse(mazesEq(maze, maze2));
    }

    [Test]
    public void sameSeeds(){

        MazeConfig config = new MazeConfig(1234, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new RBTalgo();
        algo.Carve(maze, seed);
        algo.PostProcess(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new RBTalgo();
        algo2.Carve(maze2, seed2);
        algo2.PostProcess(maze2, seed2);

        Assert.IsTrue(mazesEq(maze, maze2));
    }

    [Test]
    public void postProcRBT(){

        MazeConfig config = new MazeConfig(1234, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new RBTalgo();
        algo.Carve(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new RBTalgo();
        algo2.Carve(maze2, seed2);
        algo2.PostProcess(maze2, seed2);

        Assert.IsTrue(mazesEq(maze, maze2));
    }

    [Test]
    public void postProcPrims(){

        MazeConfig config = new MazeConfig(1234, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new PrimsAlgo();
        algo.Carve(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new PrimsAlgo();
        algo2.Carve(maze2, seed2);
        algo2.PostProcess(maze2, seed2);

        Assert.IsTrue(mazesEq(maze, maze2));
    }

    [Test]
    public void carveWorks(){

        MazeConfig config = new MazeConfig(1234, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new RBTalgo();
        algo.Carve(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new RBTalgo();
        algo.Carve(maze2, seed2);

        Assert.IsTrue(mazesEq(maze, maze2));
    }

    [Test]
    public void braidedInherit(){

        MazeConfig config = new MazeConfig(1234, 20, 20, 1);
        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = new RBTalgo();
        algo.Carve(maze, seed);

        MazeConfig config2 = new MazeConfig(1234, 20, 20, 1);
        System.Random seed2 = new System.Random(config2.Seed);
        MazeData maze2 = new MazeData(config2);
        AlgoSelect algo2 = new BraidedAlgo();
        algo2.Carve(maze2, seed2);

        Assert.IsTrue(mazesEq(maze, maze2));
    }    

    [TestCase(2, 16, 16)]
    [TestCase(3, 20, 20)]
    public void generatedMazeCellsAreAllReachable(int difficulty, int width, int height) {
        MazeConfig config = new MazeConfig(4321, width, height, difficulty);
        MazeData maze = new MazeData(config);
        AlgoSelect algo = difficulty == 2
            ? (AlgoSelect)new PrimsAlgo()
            : new RBTalgo();
        System.Random random = new System.Random(config.Seed);
        algo.Carve(maze, random);
        algo.PostProcess(maze, random);
        if (difficulty == 3)
            Assert.AreEqual(12, maze.OpenRandomPassages(12, random));

        HashSet<Vector2Int> reachable = maze.ReachableCellsFrom(Vector2Int.zero);
        MazeData.placeSpawnExit(maze, random);

        Assert.AreEqual(width * height, reachable.Count);
        Assert.IsTrue(MazeData.solvable(maze, maze.spawnCell, maze.exitCell));
    }

    [TestCase(2, 16, 16)]
    [TestCase(3, 20, 20)]
    public void generatedGatesKeepControlsReachableAndCheeseRegionsSeparated(
        int difficulty,
        int width,
        int height) {
        for (int seed = 0; seed < 8; seed++) {
            MazeConfig config = new MazeConfig(seed, width, height, difficulty);
            MazeData maze = new MazeData(config);
            AlgoSelect algo = difficulty == 2
                ? (AlgoSelect)new PrimsAlgo()
                : new RBTalgo();
            System.Random random = new System.Random(seed);
            algo.Carve(maze, random);
            algo.PostProcess(maze, random);
            if (difficulty == 3)
                Assert.AreEqual(12, maze.OpenRandomPassages(12, random));
            MazeData.placeSpawnExit(maze, random);

            HashSet<string> openPassages = new HashSet<string>();
            for (int x = 0; x < width; x++) {
                for (int y = 0; y < height; y++) {
                    Vector2Int cell = new Vector2Int(x, y);
                    Vector2Int east = cell + Vector2Int.right;
                    Vector2Int north = cell + Vector2Int.up;
                    if (maze.IsPassageOpen(cell, east))
                        openPassages.Add(PassageKey(cell, east));
                    if (maze.IsPassageOpen(cell, north))
                        openPassages.Add(PassageKey(cell, north));
                }
            }

            List<MazeGateCut> gates = maze.CutPassagesForGates(
                3,
                minimumRegionCellCount: 4,
                minimumAccessibleCellCount: 11,
                seed: seed);
            HashSet<Vector2Int> gatedCells = new HashSet<Vector2Int>();

            Assert.AreEqual(3, gates.Count);
            foreach (MazeGateCut gate in gates) {
                Assert.IsTrue(openPassages.Contains(
                    PassageKey(gate.AccessibleCell, gate.BlockedCell)),
                    "A gate must replace an existing maze passage.");
                HashSet<Vector2Int> region =
                    new HashSet<Vector2Int>(gate.BlockedRegionCells);
                Assert.IsFalse(maze.IsPassageOpen(
                    gate.AccessibleCell,
                    gate.BlockedCell));
                Assert.IsTrue(maze.ReachableCellsFrom(maze.spawnCell)
                    .Contains(gate.AccessibleCell));
                Assert.IsFalse(maze.ReachableCellsFrom(maze.spawnCell)
                    .Contains(gate.BlockedCell));
                Assert.IsFalse(region.Contains(maze.exitCell));

                foreach (Vector2Int cell in region) {
                    Assert.IsTrue(gatedCells.Add(cell),
                        "Gate regions must not overlap.");
                }

                Assert.IsTrue(region.Contains(gate.BlockedCell));
                bool cheeseReachableAfterOpening = false;
                foreach (Vector2Int cell in region) {
                    if (maze.FindPath(gate.BlockedCell, cell).Count >= 3) {
                        cheeseReachableAfterOpening = true;
                        break;
                    }
                }
                Assert.IsTrue(cheeseReachableAfterOpening);
            }

            Assert.IsTrue(maze.ReachableCellsFrom(maze.spawnCell)
                .Contains(maze.exitCell));
            foreach (MazeGateCut gate in gates) {
                maze.removeWall(gate.AccessibleCell, gate.BlockedCell);
                Assert.IsTrue(maze.IsPassageOpen(
                    gate.AccessibleCell, gate.BlockedCell),
                    "Opening a gate must reopen its maze passage.");
            }
            Assert.AreEqual(width * height,
                maze.ReachableCellsFrom(maze.spawnCell).Count);
        }
    }

    private static string PassageKey(Vector2Int a, Vector2Int b) {
        if (a.x > b.x || (a.x == b.x && a.y > b.y)) {
            Vector2Int swap = a;
            a = b;
            b = swap;
        }
        return $"{a.x},{a.y}:{b.x},{b.y}";
    }


}
}

