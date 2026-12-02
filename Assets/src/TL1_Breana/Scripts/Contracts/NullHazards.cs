using System;
using UnityEngine;

/// <summary>
/// Stand-in for the hazard system (F4). Does nothing and never raises <see cref="IHazardSystem.OnPlayerCaught"/>.
/// </summary>
public class NullHazards : IHazardSystem
{
    /// <inheritdoc/>
    public void Tick(float deltaTime, Vector2Int playerCell) { }

    /// <inheritdoc/>
    public void SetActive(bool active) { }

    /// <inheritdoc/>
    public void ResetHazards() { }

    /// <inheritdoc/>
    public event Action<DeathCause> OnPlayerCaught { add { } remove { } }   // never fires
}
