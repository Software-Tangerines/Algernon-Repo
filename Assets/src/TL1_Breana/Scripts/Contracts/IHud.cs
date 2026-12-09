using System;

/// <summary>
/// What the coordinator (F1) needs from the HUD and menus (F6).
/// No implementation on main yet; <see cref="NullHud"/> is used.
/// </summary>
public interface IHud
{
    /// <summary>Shows the level's remaining time. Called every frame while Playing.</summary>
    /// <param name="secondsRemaining">Seconds left, never below 0.</param>
    void SetTimer(float secondsRemaining);

    /// <summary>Shows or hides the pause screen.</summary>
    /// <param name="paused">True to show it, false to hide it.</param>
    void ShowPause(bool paused);

    /// <summary>Raised when the player presses Start. To be connected to StartRun once the HUD is merged.</summary>
    event Action OnStartPressed;

    /// <summary>Raised when the player presses Retry. To be connected to RestartLevel once the HUD is merged.</summary>
    event Action OnRetryPressed;

    /// <summary>Raised when the player presses Quit. To be connected to AbortRun once the HUD is merged.</summary>
    event Action OnQuitPressed;
}
