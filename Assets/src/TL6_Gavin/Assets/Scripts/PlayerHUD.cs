using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

public class PlayerHUD : MonoBehaviour, IHud
{
    public PlayerManager player;
    public TMP_Text healthText;
    public TMP_Text cheeseText;
    public TMP_Text clock;
    public float RemainingTimeSeconds { get; private set; } = float.PositiveInfinity;

    [Header("Level UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Image pauseOverlay;
    [SerializeField, Range(0f, 1f)] private float pauseOverlayOpacity = 0.25f;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject lostPanel;
    [SerializeField] private Image deathOverlay;
    [SerializeField, Range(0f, 1f)] private float deathOverlayOpacity = 0.2f;
    [SerializeField] private GameObject nextLevelPanel;
    [SerializeField] private GameObject winPanel;

    [Header("Cheese Audio")]
    public AudioClip cheeseSqueak;

    public event Action OnStartPressed;
    public event Action OnRetryPressed;
    public event Action OnQuitPressed;

    private GameCoordinator coordinator;
    private AudioManager audioManager;
    private PlayerMovement playerMovement;
    private RectTransform[] inversionTargets;
    private Quaternion[] normalInversionRotations;
    private bool showStaticBindingState;
    private int cheeseCount = 0;

    private HashSet<SpriteRenderer> collectedCheeses =
        new HashSet<SpriteRenderer>();

    private bool wasAlive = true;

    private void Start()
    {
        if (player != null)
        {
            audioManager = player.GetComponentInChildren<AudioManager>();
            playerMovement = player.GetComponent<PlayerMovement>();
        }

        if (clock == null)
            Debug.LogError("PlayerHUD: assign the Clock TMP_Text field in the Inspector.", this);

        InitializeInversionTargets();
        if (playerMovement == null)
        {
            Debug.LogError("PlayerHUD: PlayerMovement was not found on the assigned Player.", this);
        }
        else
        {
            showStaticBindingState = !playerMovement.InvertedDispatchWorks;
            playerMovement.InversionChanged += HandleInversionChanged;
            HandleInversionChanged(playerMovement.IsInverted);
        }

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
        if (nextLevelPanel != null)
            nextLevelPanel.SetActive(false);
        if (winPanel != null)
            winPanel.SetActive(false);
        if (nextLevelPanel == null || winPanel == null)
            Debug.LogError("PlayerHUD: assign the Next Level and Win panel references in the Inspector.", this);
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
        if (playerMovement != null)
            playerMovement.InversionChanged -= HandleInversionChanged;

        if (coordinator != null)
            coordinator.OnLevelEnded -= HandleLevelEnded;
    }

    private void InitializeInversionTargets()
    {
        List<RectTransform> targets = new List<RectTransform>();

        if (player != null && player.healthUI != null &&
            player.healthUI.healthImage != null)
        {
            targets.Add(player.healthUI.healthImage.rectTransform);
        }

        if (healthText != null)
            targets.Add(healthText.rectTransform);
        if (clock != null)
            targets.Add(clock.rectTransform);
        if (cheeseText != null)
            targets.Add(cheeseText.rectTransform);

        inversionTargets = targets.ToArray();
        normalInversionRotations = new Quaternion[inversionTargets.Length];

        for (int i = 0; i < inversionTargets.Length; i++)
        {
            RectTransform target = inversionTargets[i];
            SetPivotKeepingPosition(target, new Vector2(0.5f, 0.5f));
            normalInversionRotations[i] = target.localRotation;
        }
    }

    private static void SetPivotKeepingPosition(RectTransform target, Vector2 pivot)
    {
        Vector3 positionOffset = target.pivot - pivot;
        positionOffset.Scale(target.rect.size);
        target.position -= target.TransformVector(positionOffset);
        target.pivot = pivot;
    }

    private void HandleInversionChanged(bool inverted)
    {
        bool flipHud = inverted || showStaticBindingState;
        Quaternion flip = Quaternion.Euler(0f, 0f, 180f);
        for (int i = 0; i < inversionTargets.Length; i++)
        {
            if (inversionTargets[i] != null)
            {
                inversionTargets[i].localRotation = flipHud
                    ? normalInversionRotations[i] * flip
                    : normalInversionRotations[i];
            }
        }
    }

    public void SetTimer(float secondsRemaining)
    {
        RemainingTimeSeconds = secondsRemaining;

        if (audioManager != null)
            audioManager.UpdateClock(secondsRemaining);

        if (clock == null)
            return;

        int seconds = Mathf.CeilToInt(secondsRemaining);
        clock.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }

    public void ShowPause(bool paused)
    {
        if (audioManager != null)
            audioManager.SetClockPaused(paused);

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
        bool won = coordinator.State == SessionState.Won;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (optionsPanel != null)
            optionsPanel.SetActive(false);
        if (pauseOverlay != null)
            pauseOverlay.gameObject.SetActive(false);
        if (lostPanel != null)
            lostPanel.SetActive(lost);
        if (deathOverlay != null)
            deathOverlay.gameObject.SetActive(lost);
        bool finalLevel = coordinator.CurrentLevelIndex == coordinator.LevelCount - 1;
        if (nextLevelPanel != null)
            nextLevelPanel.SetActive(won && !finalLevel);
        if (winPanel != null)
            winPanel.SetActive(won && finalLevel);
    }

#if UNITY_EDITOR
    private void HandleCompletionPanelPreview()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.f8Key.wasPressedThisFrame)
            ShowCompletionPanelPreview(nextLevelPanel, winPanel);
        else if (keyboard.f9Key.wasPressedThisFrame)
            ShowCompletionPanelPreview(winPanel, nextLevelPanel);
    }

    private static void ShowCompletionPanelPreview(GameObject panelToShow, GameObject panelToHide)
    {
        if (panelToHide != null)
            panelToHide.SetActive(false);
        if (panelToShow != null)
            panelToShow.SetActive(true);
    }
#endif

    private void Update()
    {
#if UNITY_EDITOR
        HandleCompletionPanelPreview();
#endif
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
                    if (audioManager != null)
                        audioManager.PlayCheeseSound(cheeseSqueak);
                    else
                        Debug.LogError("PlayerHUD: AudioManager was not found for the cheese sound.", this);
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