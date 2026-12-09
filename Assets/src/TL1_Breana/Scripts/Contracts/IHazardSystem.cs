using System;
using UnityEngine;

/// <summary>
/// What the coordinator (F1) needs from the hazard system (F4).
/// No implementation yet; <see cref="NullHazards"/> is used.
/// </summary>
public interface IHazardSystem
{
    /// <summary>Advances hazards by one frame. Called every frame while Playing.</summary>
    /// <param name="deltaTime">Seconds since the last frame.</param>
    /// <param name="playerCell">The player's current grid cell.</param>
    void Tick(float deltaTime, Vector2Int playerCell);

    /// <summary>Starts or stops all hazards. False while paused, after a level ends, and while loading.</summary>
    /// <param name="active">True to run hazards, false to freeze them.</param>
    void SetActive(bool active);

    /// <summary>Returns all hazards to their starting state. Called at every level start.</summary>
    void ResetHazards();

    /// <summary>Raised when a hazard catches the player. Not currently subscribed by F1; deaths are read through IPlayerCharacter.IsAlive.</summary>
    event Action<DeathCause> OnPlayerCaught;
}
