using System.Collections;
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


}
}

