using System;
using System.Collections.Generic;
using UnityEngine;

public static class RandomizedPuzzleCellPlacement
{
    public static List<Vector2Int> Choose(
        IMazeQuery maze,
        int width,
        int height,
        int count,
        int seed)
    {
        if (maze == null)
            throw new ArgumentNullException(nameof(maze));
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (cell != maze.SpawnCell &&
                    cell != maze.ExitCell &&
                    maze.IsWalkable(cell))
                {
                    candidates.Add(cell);
                }
            }
        }

        if (count > candidates.Count)
        {
            throw new InvalidOperationException(
                $"Cannot place {count} puzzle elements in {candidates.Count} available cells.");
        }

        System.Random random = new System.Random(seed);
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int swapIndex = random.Next(i + 1);
            Vector2Int cell = candidates[i];
            candidates[i] = candidates[swapIndex];
            candidates[swapIndex] = cell;
        }

        if (candidates.Count > count)
            candidates.RemoveRange(count, candidates.Count - count);

        return candidates;
    }
}
