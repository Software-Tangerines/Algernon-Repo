using UnityEngine;

/// <summary>
/// What the coordinator (F1) needs from the camera and visual effects (F5).
/// Implemented by ViewDirector; <see cref="NullView"/> is used until one is found in the scene.
/// </summary>
public interface IViewDirector
{
    /// <summary>Makes the camera follow the given object. Called at every level start with the player.</summary>
    /// <param name="target">Transform to follow.</param>
    void BindFollowTarget(Transform target);

    /// <summary>Fits the maze in view and initializes its world-space fog grid.</summary>
    /// <param name="mazeBounds">World-space bounds of the maze.</param>
    void FrameMaze(Bounds mazeBounds);

    /// <summary>Initializes the world-space fog grid without changing the camera framing.</summary>
    /// <param name="mazeBounds">World-space bounds of the maze.</param>
    void InitializeMazeFog(Bounds mazeBounds);

    /// <summary>Removes every active visual distortion.</summary>
    void ClearDistortions();

    /// <summary>Clears old distortions and starts this level's distortion schedule from 0 seconds.</summary>
    /// <param name="levelIndex">0-based index of the level being started.</param>
    void LoadSchedule(int levelIndex);

    /// <summary>Freezes or resumes the distortion clock.</summary>
    /// <param name="paused">True while the game is paused.</param>
    void SetPaused(bool paused);
}
