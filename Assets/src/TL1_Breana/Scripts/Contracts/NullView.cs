using UnityEngine;

/// <summary>
/// Stand-in for the camera director (F5) when none is in the scene. The camera stays where it is; logs ignored follow targets.
/// </summary>
public class NullView : IViewDirector
{
    /// <inheritdoc/>
    public void BindFollowTarget(Transform target) => Debug.Log("NullView: follow target ignored");

    /// <inheritdoc/>
    public void FrameMaze(Bounds mazeBounds) { }

    /// <inheritdoc/>
    public void InitializeMazeFog(Bounds mazeBounds) { }

    /// <inheritdoc/>
    public void ClearDistortions() { }

    /// <inheritdoc/>
    public void LoadSchedule(int levelIndex) { }

    /// <inheritdoc/>
    public void SetPaused(bool paused) { }
}
