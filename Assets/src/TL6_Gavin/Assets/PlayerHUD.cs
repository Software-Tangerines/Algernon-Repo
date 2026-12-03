using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PlayerHUD : MonoBehaviour, IHud
{
    public PlayerManager player;
    public TMP_Text healthText;
    public TMP_Text cheeseText;
    public TMP_Text clock;

    [Header("Level UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Image pauseOverlay;
    [SerializeField, Range(0f, 1f)] private float pauseOverlayOpacity = 0.25f;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject lostPanel;
    [SerializeField] private Image deathOverlay;
    [SerializeField, Range(0f, 1f)] private float deathOverlayOpacity = 0.2f;

    [Header("Cheese Audio")]
    public AudioClip cheeseSqueak;

    public event Action OnStartPressed;
    public event Action OnRetryPressed;
    public event Action OnQuitPressed;

    private GameCoordinator coordinator;
    private int cheeseCount = 0;

    private HashSet<SpriteRenderer> collectedCheeses =
        new HashSet<SpriteRenderer>();

    private bool wasAlive = true;

    private void Start()
    {
        if (clock == null)
            Debug.LogError("PlayerHUD: assign the Clock TMP_Text field in the Inspector.", this);

        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (optionsPanel != null)
            optionsPanel.SetActive(false);
        if (pauseOverlay != null)
        {
            pauseOverlay.color = new Color(0.5f, 0.5f, 0.5f, pauseOverlayOpacity);
            pauseOverlay.raycastTarget = false;
            pauseOverlay.gameObject.SetActive(false);
        }
        if (lostPanel != null)
            lostPanel.SetActive(false);
        if (deathOverlay != null)
        {
            deathOverlay.color = new Color(1f, 0f, 0f, deathOverlayOpacity);
            deathOverlay.raycastTarget = false;
            deathOverlay.gameObject.SetActive(false);
        }

        coordinator = GameCoordinator.Instance;
        if (coordinator == null)
        {
            Debug.LogError("PlayerHUD: GameCoordinator was not found.", this);
            return;
        }

        coordinator.OnLevelEnded += HandleLevelEnded;
    }

    private void OnDestroy()
    {
        if (coordinator != null)
            coordinator.OnLevelEnded -= HandleLevelEnded;
    }

    public void SetTimer(float secondsRemaining)
    {
        if (clock == null)
            return;

        int seconds = Mathf.CeilToInt(secondsRemaining);
        clock.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    public void ShowPause(bool paused)
    {
        if (pausePanel != null)
            pausePanel.SetActive(paused);
        if (pauseOverlay != null)
            pauseOverlay.gameObject.SetActive(paused);
        if (!paused && optionsPanel != null)
            optionsPanel.SetActive(false);
    }

    public void ResumeFromPause()
    {
        if (coordinator == null)
        {
            Debug.LogError("PlayerHUD: cannot resume because GameCoordinator was not found.", this);
            return;
        }

        coordinator.Pause(false);
    }

    public void OpenPauseOptions()
    {
        if (optionsPanel == null)
        {
            Debug.LogError("PlayerHUD: assign the Options Panel in the Inspector.", this);
            return;
        }

        if (pausePanel != null)
            pausePanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void BackToPauseMenu()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        if (coordinator == null)
        {
            Debug.LogError("PlayerHUD: cannot return to the main menu because GameCoordinator was not found.", this);
            return;
        }

        coordinator.AbortRun();
    }

    public void StartButtonPressed() => OnStartPressed?.Invoke();
    public void RetryButtonPressed() => OnRetryPressed?.Invoke();
    public void QuitButtonPressed() => OnQuitPressed?.Invoke();

    private void HandleLevelEnded()
    {
        if (coordinator == null)
            return;

        bool lost = coordinator.State == SessionState.Lost;
        if (lostPanel != null)
            lostPanel.SetActive(lost);
        if (deathOverlay != null)
            deathOverlay.gameObject.SetActive(lost);
    }

    private void Update()
    {
        if (player == null)
            return;

        // Update health display
        if (healthText != null)
        {
            healthText.text =
                "Health: " + player.data.health +
                " / " + player.data.maxHealth;
        }

        // Reset cheese when the player dies
        if (wasAlive && !player.IsAlive)
        {
            cheeseCount = 0;
            collectedCheeses.Clear();
            UpdateCheeseText();
        }

        wasAlive = player.IsAlive;

        // Find cheese sprites
        SpriteRenderer[] sprites =
            UnityEngine.Object.FindObjectsByType<SpriteRenderer>();

        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite.gameObject.name != "Cheese")
                continue;

            // Cheese is collected when its renderer is disabled
            if (!sprite.enabled && collectedCheeses.Add(sprite))
            {
                cheeseCount++;
                UpdateCheeseText();

                // Play squeak independently of the walking AudioSource
                if (cheeseSqueak != null)
                {
                    AudioSource.PlayClipAtPoint(
                        cheeseSqueak,
                        player.transform.position,
                        1f
                    );
                }
            }
        }
    }

    private void UpdateCheeseText()
    {
        if (cheeseText != null)
        {
            cheeseText.text = "Cheese: " + cheeseCount + " / 5";
        }
    }
}