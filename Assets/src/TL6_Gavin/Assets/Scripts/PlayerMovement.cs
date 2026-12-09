using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private const float ControlEffectCycleSeconds = 30f;
    private const float ControlEffectWindowStartSeconds = 10f;
    private const float InversionRecoveryRollIntervalSeconds = 3f;
    private const float InversionRecoveryChance = 0.15f;
    private const float RandomControlsChance = 0.4f;
    private const float RandomControlsRecoveryRollIntervalSeconds = 3f;
    private const float RandomControlsRecoveryChance = 0.1f;
    private const float RandomControlsMaxDurationSeconds = 10f;
    private const float RapidRandomRollIntervalSeconds = 10f;
    private const float RapidRandomChance = 0.05f;
    private const float RapidRandomDurationSeconds = 10f;
    private const float RapidRandomShuffleIntervalSeconds = 1f;

    private static readonly Vector2[] DefaultWASDDirections =
    {
        Vector2.up,
        Vector2.left,
        Vector2.down,
        Vector2.right
    };

    public float moveSpeed = 5f;
    public Animator animator;
    public AudioManager audioManager;

    [Header("Mobile")]
    public VirtualJoystick joystick; // optional, assign for touch controls

    private Rigidbody2D rb;
    private PlayerManager playerManager;
    private PlayerHUD playerHUD;
    private Vector2 movement;
    private bool controlsInverted;
    private bool invertedDispatchWorks;
    private bool controlEffectEndedEarly;
    private int controlEffectCycle = -1;
    private float controlEffectRecoveryTimer;
    private bool randomWASDActive;
    private float randomControlsStartedAt;
    private float levelElapsedSeconds;
    private Vector2[] wasdDirections = (Vector2[])DefaultWASDDirections.Clone();
    private Vector2[] cycleWASDDirections = (Vector2[])DefaultWASDDirections.Clone();
    private Vector2[] previousRandomDirections;
    private int rapidRandomRollWindow;
    private float rapidRandomEndsAt = -1f;
    private float nextRapidRandomShuffleAt;
    private InputTransformer currentTransformer = new NormalInputTransformer();

    public bool IsInverted => controlsInverted;
    public bool InvertedDispatchWorks => invertedDispatchWorks;
    public event Action<bool> InversionChanged;

    void Awake()
    {
        InputTransformer probe = new InvertedInputTransformer();
        invertedDispatchWorks =
            probe.TransformMovement(Vector2.right) == Vector2.left;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerManager = GetComponent<PlayerManager>();
        playerHUD = FindAnyObjectByType<PlayerHUD>();

        if (rb == null || playerManager == null)
        {
            Debug.LogError("PlayerMovement requires a Rigidbody2D and PlayerManager on the same GameObject.", this);
            enabled = false;
            return;
        }

        // Find AudioManager on this player if it wasn't assigned in Inspector
        if (audioManager == null)
            audioManager = GetComponent<AudioManager>();
    }

    void Update()
    {
        movement = Vector2.zero;
        if (!playerManager.CanMove)
        {
            if (audioManager != null)
                audioManager.PlayWalkingSound(movement);

            animator.SetFloat("Speed", 0f);
            return;
        }

        UpdateTimedControlEffects(Time.deltaTime);

        // Keyboard
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed) movement += wasdDirections[0];
            if (keyboard.aKey.isPressed) movement += wasdDirections[1];
            if (keyboard.sKey.isPressed) movement += wasdDirections[2];
            if (keyboard.dKey.isPressed) movement += wasdDirections[3];

            if (keyboard.spaceKey.wasPressedThisFrame)
                ToggleControls();
        }

        // Touch joystick
        if (joystick != null)
            movement += joystick.Direction;

        // Apply current input transformer
        movement = currentTransformer.TransformMovement(movement);

        // Keep diagonal movement capped
        movement = Vector2.ClampMagnitude(movement, 1f);

        // Update walking sound using the final movement value
        if (audioManager != null)
            audioManager.PlayWalkingSound(movement);

        animator.SetFloat("Speed", movement.magnitude);

        if (movement != Vector2.zero)
        {
            float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    public void ToggleControls()
    {
        SetControlsInverted(!controlsInverted);
    }

    private void SetControlsInverted(bool inverted)
    {
        if (controlsInverted == inverted)
            return;

        controlsInverted = inverted;
        currentTransformer = controlsInverted
            ? new InvertedInputTransformer()
            : new NormalInputTransformer();

        Debug.Log(controlsInverted ? "Movement Inverted" : "Normal Movement");
        InversionChanged?.Invoke(controlsInverted);
    }

    private void UpdateTimedControlEffects(float deltaTime)
    {
        levelElapsedSeconds += deltaTime;
        UpdateControlEffectCycle(deltaTime);
        UpdateRapidRandomWASD();
    }

    private void UpdateControlEffectCycle(float deltaTime)
    {
        int cycle = Mathf.FloorToInt(levelElapsedSeconds / ControlEffectCycleSeconds);
        float cycleTime = levelElapsedSeconds - cycle * ControlEffectCycleSeconds;
        if (cycleTime < ControlEffectWindowStartSeconds)
        {
            if (controlEffectCycle >= 0)
            {
                controlEffectCycle = -1;
                controlEffectEndedEarly = false;
                controlEffectRecoveryTimer = 0f;
                SetControlsInverted(false);
                SetRandomWASD(false);
            }
            return;
        }

        if (controlEffectCycle != cycle)
        {
            controlEffectCycle = cycle;
            controlEffectEndedEarly = false;
            controlEffectRecoveryTimer = 0f;
            if (CanRandomizeControls() &&
                UnityEngine.Random.value < RandomControlsChance)
            {
                SetControlsInverted(false);
                randomControlsStartedAt = levelElapsedSeconds;
                SetRandomWASD(true);
            }
            else
            {
                SetRandomWASD(false);
                SetControlsInverted(true);
            }
        }

        if (controlEffectEndedEarly)
            return;

        if (randomWASDActive &&
            levelElapsedSeconds - randomControlsStartedAt >= RandomControlsMaxDurationSeconds)
        {
            controlEffectEndedEarly = true;
            SetControlsInverted(false);
            SetRandomWASD(false);
            return;
        }

        controlEffectRecoveryTimer += deltaTime;
        float recoveryRollInterval = randomWASDActive
            ? RandomControlsRecoveryRollIntervalSeconds
            : InversionRecoveryRollIntervalSeconds;
        while (controlEffectRecoveryTimer >= recoveryRollInterval)
        {
            controlEffectRecoveryTimer -= recoveryRollInterval;
            float recoveryChance = randomWASDActive
                ? RandomControlsRecoveryChance
                : InversionRecoveryChance;
            if (UnityEngine.Random.value < recoveryChance)
            {
                controlEffectEndedEarly = true;
                SetControlsInverted(false);
                SetRandomWASD(false);
                break;
            }
        }
    }

    private bool CanRandomizeControls()
    {
        GameCoordinator coordinator = GameCoordinator.Instance;
        if (coordinator == null)
            return false;

        if (coordinator.CurrentLevelIndex == 2)
            return true;

        return coordinator.CurrentLevelIndex == 1 &&
            playerHUD != null &&
            playerHUD.RemainingTimeSeconds <= 60f;
    }

    private void SetRandomWASD(bool active)
    {
        if (randomWASDActive == active)
            return;

        randomWASDActive = active;
        if (!active)
        {
            Array.Copy(DefaultWASDDirections, cycleWASDDirections, cycleWASDDirections.Length);
            if (rapidRandomEndsAt < 0f)
                Array.Copy(cycleWASDDirections, wasdDirections, wasdDirections.Length);
            Debug.Log("WASD controls restored");
            return;
        }

        ApplyRandomWASDDirections(cycleWASDDirections);
        if (rapidRandomEndsAt < 0f)
            Array.Copy(cycleWASDDirections, wasdDirections, wasdDirections.Length);
        Debug.Log("WASD controls randomized");
    }

    private void UpdateRapidRandomWASD()
    {
        int rollWindow = Mathf.FloorToInt(levelElapsedSeconds / RapidRandomRollIntervalSeconds);
        if (rollWindow > rapidRandomRollWindow)
        {
            rapidRandomRollWindow = rollWindow;
            GameCoordinator coordinator = GameCoordinator.Instance;
            if (coordinator != null && coordinator.CurrentLevelIndex == 2 &&
                UnityEngine.Random.value < RapidRandomChance)
            {
                rapidRandomEndsAt = levelElapsedSeconds + RapidRandomDurationSeconds;
                nextRapidRandomShuffleAt = levelElapsedSeconds + RapidRandomShuffleIntervalSeconds;
                ApplyRandomWASDDirections(wasdDirections);
            }
        }

        if (rapidRandomEndsAt < 0f)
            return;

        if (levelElapsedSeconds >= rapidRandomEndsAt)
        {
            rapidRandomEndsAt = -1f;
            Array.Copy(cycleWASDDirections, wasdDirections, wasdDirections.Length);
            return;
        }

        while (levelElapsedSeconds >= nextRapidRandomShuffleAt &&
            nextRapidRandomShuffleAt < rapidRandomEndsAt)
        {
            nextRapidRandomShuffleAt += RapidRandomShuffleIntervalSeconds;
            ApplyRandomWASDDirections(wasdDirections);
        }
    }

    private void ApplyRandomWASDDirections(Vector2[] targetDirections)
    {
        Vector2[] shuffledDirections = (Vector2[])DefaultWASDDirections.Clone();
        for (int i = shuffledDirections.Length - 1; i > 0; i--)
        {
            int swapIndex = UnityEngine.Random.Range(0, i + 1);
            Vector2 direction = shuffledDirections[i];
            shuffledDirections[i] = shuffledDirections[swapIndex];
            shuffledDirections[swapIndex] = direction;
        }

        if (previousRandomDirections != null &&
            AreDirectionsEqual(shuffledDirections, previousRandomDirections))
        {
            Vector2 direction = shuffledDirections[0];
            shuffledDirections[0] = shuffledDirections[1];
            shuffledDirections[1] = direction;
        }

        Array.Copy(shuffledDirections, targetDirections, targetDirections.Length);
        previousRandomDirections = (Vector2[])shuffledDirections.Clone();
    }

    private static bool AreDirectionsEqual(Vector2[] first, Vector2[] second)
    {
        for (int i = 0; i < first.Length; i++)
        {
            if (first[i] != second[i])
                return false;
        }
        return true;
    }

    void FixedUpdate()
    {
        if (!playerManager.CanMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}

public class InputTransformer
{
    public virtual Vector2 TransformMovement(Vector2 movement)
    {
        return movement;
    }
}

public class NormalInputTransformer : InputTransformer
{
    public override Vector2 TransformMovement(Vector2 movement)
    {
        return movement;
    }
}

public class InvertedInputTransformer : InputTransformer
{
    public override Vector2 TransformMovement(Vector2 movement)
    {
        return -movement;
    }
}