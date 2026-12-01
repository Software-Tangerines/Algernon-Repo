using UnityEngine;

/// <summary>
/// What the coordinator (F1) needs from the player character (F7).
/// Implemented by PlayerManager; <see cref="NullPlayer"/> is used until one is found in the scene.
/// </summary>
public interface IPlayerCharacter
{
    /// <summary>Places the player at the start of a level.</summary>
    /// <param name="worldPosition">World position of the maze's spawn cell.</param>
    void SpawnAt(Vector3 worldPosition);

    /// <summary>Grid cell the player is on this frame. Read every frame while Playing.</summary>
    Vector2Int CurrentCell { get; }

    /// <summary>False once the player has died. Read every frame; false ends the level as Lost (NoDeathRule).</summary>
    bool IsAlive { get; }

    /// <summary>Kills the player for the given reason. Not currently called by F1; deaths are read through <see cref="IsAlive"/>.</summary>
    /// <param name="cause">Why the player died.</param>
    void Kill(DeathCause cause);

    /// <summary>Turns player controls on or off. Off while paused, after a level ends, and while loading.</summary>
    /// <param name="enabled">True to allow movement, false to freeze the player.</param>
    void EnableInput(bool enabled);
}
