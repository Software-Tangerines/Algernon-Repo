using System;
using UnityEngine;

/// <summary>
/// Stand-in for the HUD (F6). Logs pause changes instead of drawing them, ignores the timer, and its button events never fire.
/// </summary>
public class NullHud : IHud
{
    /// <inheritdoc/>
    public void SetTimer(float secondsRemaining) { }   // called every frame, so no log

    /// <inheritdoc/>
    public void ShowPause(bool paused) => Debug.Log($"NullHud: pause screen {(paused ? "shown" : "hidden")}");

    /// <inheritdoc/>
    public event Action OnStartPressed { add { } remove { } }

    /// <inheritdoc/>
    public event Action OnRetryPressed { add { } remove { } }

    /// <inheritdoc/>
    public event Action OnQuitPressed { add { } remove { } }
}
