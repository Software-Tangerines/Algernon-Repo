using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Animator animator;
    public AudioManager audioManager;

    [Header("Mobile")]
    public VirtualJoystick joystick; // optional, assign for touch controls

    private Rigidbody2D rb;
    private PlayerManager playerManager;
    private Vector2 movement;
    private bool controlsInverted;
    private bool invertedDispatchWorks;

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

        // Keyboard
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed) movement.y += 1;
            if (keyboard.sKey.isPressed) movement.y -= 1;
            if (keyboard.aKey.isPressed) movement.x -= 1;
            if (keyboard.dKey.isPressed) movement.x += 1;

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
        controlsInverted = !controlsInverted;
        currentTransformer = controlsInverted
            ? new InvertedInputTransformer()
            : new NormalInputTransformer();

        Debug.Log(controlsInverted ? "Movement Inverted" : "Normal Movement");
        InversionChanged?.Invoke(controlsInverted);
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