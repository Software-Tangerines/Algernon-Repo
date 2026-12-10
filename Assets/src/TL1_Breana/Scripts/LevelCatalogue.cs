using System;
using System.Collections.Generic;

// Resolves a level index to its LevelConfig. Plain C# class, owned by GameCoordinator.
public class LevelCatalogue
{
    private readonly List<LevelConfig> levels;

    // Level 2 and 3 dimensions include the three-cell growth for generated mazes.
    public LevelCatalogue() : this(new[]
    {
        //              width height hazards  distortions                                      time  cheese
        new LevelConfig(9,    9,     0.1f,    null,                                            120f, 3),
        new LevelConfig(16,   16,    0.2f,    null,                                            150f, 6),
        new LevelConfig(20,   20,    0.3f,    new[] { DistortionType.MirroredControls },       210f, 7),
    })
    {
    }

    // Custom level set, so tests can build a catalogue of any size.
    public LevelCatalogue(IEnumerable<LevelConfig> levels)
    {
        this.levels = new List<LevelConfig>(levels);
    }

    public int Count => levels.Count;

    public bool IsValidIndex(int index)
    {
        return index >= 0 && index < levels.Count;
    }

    // Throws for an invalid index; callers check IsValidIndex first (GameCoordinator logs the error).
    public LevelConfig Resolve(int index)
    {
        if (!IsValidIndex(index))
        {
            throw new ArgumentOutOfRangeException(nameof(index), $"Level index {index} is outside 0..{levels.Count - 1}");
        }
        return levels[index];
    }
}
