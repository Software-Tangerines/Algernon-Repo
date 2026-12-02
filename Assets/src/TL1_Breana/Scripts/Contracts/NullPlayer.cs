using UnityEngine;

/// <summary>
/// Stand-in for the player (F7) when no <see cref="IPlayerCharacter"/> is in the scene.
/// Always alive, never moves; logs when spawned or killed.
/// </summary>
public class NullPlayer : IPlayerCharacter
{
    /// <inheritdoc/>
    public bool IsAlive => true;

    /// <inheritdoc/>
    public Vector2Int CurrentCell { get; private set; }

    /// <inheritdoc/>
    public void SpawnAt(Vector3 worldPosition)
    {
        CurrentCell = new Vector2Int(Mathf.FloorToInt(worldPosition.x), Mathf.FloorToInt(worldPosition.y));
        Debug.Log($"NullPlayer: spawned at {CurrentCell}");
    }

    /// <inheritdoc/>
    public void Kill(DeathCause cause) => Debug.Log($"NullPlayer: killed by {cause}");

    /// <inheritdoc/>
    public void EnableInput(bool enabled) { }
}
