using UnityEngine;

/*
F5 DistortionTrap: a hazard tile the mouse can step on.

When the mouse touches it, the camera view is distorted for a few seconds (mirrored by default)
and the screen shakes. Then the view goes back to normal and the trap re-arms.
It only changes the PICTURE. It never hurts the mouse and never changes the controls.

How it runs, from call to effect:
  1. Unity calls OnTriggerEnter2D when something enters the trap's trigger collider.
  2. If that something is the player, the trap asks ViewDirector for ApplyDistortion + Shake.
  3. Update() watches the clock. When the time is up it calls ViewDirector.RemoveDistortion.

What the player sees: an armed trap spins and is fully visible. A spent trap stops and fades,
then spins up again when it is ready. That is how the level tells them which ones are live.

Prefab: Assets/prefabs/TL4_Xavier/DistortionTrap.prefab   (readme next to it)
*/
[RequireComponent(typeof(Collider2D))]
public class DistortionTrap : MonoBehaviour
{
    [Tooltip("Which distortion the trap causes. Don't pick one the level's schedule also uses (see readme).")]
    public DistortionID distortion = DistortionID.Mirror;

    [Tooltip("How strong, 0..1. Mirror and Blackout switch on at 0.5 or more.")]
    [Range(0f, 1f)] public float intensity = 1f;

    [Tooltip("Seconds the distortion lasts.")]
    public float seconds = 4f;

    [Tooltip("Screen shake when it triggers: size in world units, and how long.")]
    public float shakeMagnitude = 0.3f;
    public float shakeSeconds = 0.5f;

    [Tooltip("Seconds after the distortion ends before the trap can trigger again.")]
    public float rearmSeconds = 2f;

    [Tooltip("How fast the armed trap spins, in degrees per second.")]
    public float spinSpeed = 90f;

    private ViewDirector view;       // F5's facade; found the first time the trap triggers
    private SpriteRenderer sprite;
    private float endsAt = -1f;      // Time.time when the distortion should stop. -1 = not running
    private float armedAt;           // Time.time from which the trap may trigger again

    // True while the trap is ready to trigger.
    public bool IsArmed => endsAt < 0f && Time.time >= armedAt;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;   // the mouse walks THROUGH a trap, it doesn't bump into it
        sprite = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsArmed) return;                                                // already running, or cooling down
        if (other.GetComponentInParent<IPlayerCharacter>() == null) return;  // only the mouse sets it off

        if (view == null) view = FindAnyObjectByType<ViewDirector>();
        if (view == null)
        {
            Debug.LogWarning("[F5] DistortionTrap: no ViewDirector in the scene, so the trap does nothing.");
            return;
        }

        view.ApplyDistortion(distortion, intensity);
        view.Shake(shakeMagnitude, shakeSeconds);
        endsAt = Time.time + seconds;
    }

    void Update()
    {
        // Time's up: put the view back and start the cooldown.
        if (endsAt >= 0f && Time.time >= endsAt)
        {
            view.RemoveDistortion(distortion);
            endsAt = -1f;
            armedAt = Time.time + rearmSeconds;
        }

        // Show the player whether the trap is live: armed = spinning and solid, spent = still and faded.
        if (IsArmed) transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        if (sprite != null)
        {
            Color c = sprite.color;
            c.a = IsArmed ? 1f : 0.35f;
            sprite.color = c;
        }
    }

    // If the trap is switched off or removed mid-effect, don't leave the view distorted.
    void OnDisable()
    {
        if (endsAt >= 0f && view != null) view.RemoveDistortion(distortion);
        endsAt = -1f;
    }
}
