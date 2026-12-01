using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.TestTools;
using System;

namespace Algernon.Maze {

public class algosTest {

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

        Assert.AreNotEqual(maze2, maze);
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

        Assert.AreNotEqual(maze, maze2);
    }
}
}

