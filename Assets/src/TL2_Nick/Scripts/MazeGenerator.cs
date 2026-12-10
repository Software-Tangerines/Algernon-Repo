using UnityEngine;
using UnityEngine.Tilemaps;
using System;

// the 'brains' of the operation, high level instructions

namespace Algernon.Maze {

public class MazeGenerator {

    private const int LevelThreeExtraPassages = 12;

    public MazeData Generate(MazeConfig config, Tilemap tilemap, Sprite[] sprites) {
        if (config == null)
            throw new ArgumentNullException(nameof(config));
        if (config.Width <= 0 || config.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(config), "Maze dimensions must be positive.");
        if (tilemap == null)
            throw new ArgumentNullException(nameof(tilemap));
        if (sprites == null || sprites.Length < 16)
            throw new ArgumentException("Sixteen wall-mask sprites are required.", nameof(sprites));
        for (int i = 0; i < 16; i++) {
            if (sprites[i] == null)
                throw new ArgumentException($"Wall-mask sprite {i} is not assigned.", nameof(sprites));
        }

        System.Random seed = new System.Random(config.Seed);
        MazeData maze = new MazeData(config);

        AlgoSelect algo;

        if (config.Diff == 1)
            algo = new BraidedAlgo();
        else if (config.Diff == 2)
            algo = new PrimsAlgo();
        else if (config.Diff == 3)
            algo = new RBTalgo();
        else
            throw new ArgumentOutOfRangeException(nameof(config.Diff), config.Diff, "Difficulty must be from 1 to 3.");

        algo.Carve(maze, seed);
        algo.PostProcess(maze, seed);

        if (config.Diff == 3)
            maze.OpenRandomPassages(LevelThreeExtraPassages, seed);

        if (maze.ReachableCellsFrom(Vector2Int.zero).Count != maze.Width * maze.Height)
            throw new InvalidOperationException("Generated maze contains unreachable cells.");

        MazeData.placeSpawnExit(maze, seed);

        if (MazeData.solvable(maze, maze.spawnCell, maze.exitCell))
            Debug.Log("Maze generated with a reachable exit.");
        else
            throw new InvalidOperationException("Generated maze has no path from spawn to exit.");

        MazeRenderer rend = new MazeRenderer();
        rend.Build(maze, tilemap, sprites);

        return maze;
    }



}

}