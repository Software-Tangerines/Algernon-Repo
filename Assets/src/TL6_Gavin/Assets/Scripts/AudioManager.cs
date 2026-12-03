
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class AudioManager : MonoBehaviour
{
    private const float ClockWarningSeconds = 30f;

    public AudioSource walkingAudioSource;
    public AudioClip walkingSound;

    [Header("Sound Effects")]
    public AudioClip cheeseSqueak;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    public AudioClip loseSound;
    public AudioClip winSound;

    [Header("Sound Effect Sources")]
    [SerializeField] private AudioSource cheeseAudioSource;
    [SerializeField] private AudioSource hurtAudioSource;
    [SerializeField] private AudioSource deathAudioSource;
    [SerializeField] private AudioSource loseAudioSource;
    [SerializeField] private AudioSource winAudioSource;

    [Header("UI Audio")]
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioSource buttonClickAudioSource;
    [SerializeField] private AudioClip buttonHoverSound;
    [SerializeField] private AudioSource buttonHoverAudioSource;
    private readonly List<Button> hookedButtons = new List<Button>();
    private readonly List<EventTrigger.Entry> hookedHoverEntries =
        new List<EventTrigger.Entry>();

    [Header("Lever Audio Placeholder")]
    [SerializeField] private AudioClip leverSound;
    [SerializeField] private AudioSource leverAudioSource;

    [Header("Background Audio")]
    public AudioClip backgroundMusic;
    [SerializeField] private AudioSource backgroundMusicSource;
    public AudioClip clockWarningSound;
    [SerializeField] private AudioSource clockAudioSource;

    private GameCoordinator coordinator;
    private bool clockPaused;
    private bool cutsceneWasPlaying;
    private VideoPlayer[] videoPlayers;

    private void Awake()
    {
        ValidateSourceAssignments();
        DisableAutoplay(cheeseAudioSource);
        DisableAutoplay(hurtAudioSource);
        DisableAutoplay(deathAudioSource);
        DisableAutoplay(loseAudioSource);
        DisableAutoplay(winAudioSource);
        DisableAutoplay(buttonClickAudioSource);
        DisableAutoplay(buttonHoverAudioSource);
        DisableAutoplay(leverAudioSource);
        DisableAutoplay(backgroundMusicSource);
        DisableAutoplay(clockAudioSource);
    }

    private void Start()
    {
        if (walkingAudioSource != null && walkingSound != null)
        {
            walkingAudioSource.clip = walkingSound;
            walkingAudioSource.loop = true;
            walkingAudioSource.playOnAwake = false;
        }

        coordinator = GameCoordinator.Instance;
        if (coordinator != null)
        {
            coordinator.OnLevelStarted += HandleLevelStarted;
            coordinator.OnLevelEnded += HandleLevelEnded;
            coordinator.OnRunEnded += HandleRunEnded;
        }

        videoPlayers = FindObjectsByType<VideoPlayer>(FindObjectsInactive.Include);
        HookButtonClickSounds();
        PlayBackgroundMusic();
    }

    private void OnDestroy()
    {
        foreach (Button button in hookedButtons)
        {
            if (button != null)
                button.onClick.RemoveListener(PlayButtonClickSound);
        }

        foreach (EventTrigger.Entry hoverEntry in hookedHoverEntries)
        {
            if (hoverEntry != null)
                hoverEntry.callback.RemoveListener(HandleButtonPointerEnter);
        }

        if (coordinator != null)
        {
            coordinator.OnLevelStarted -= HandleLevelStarted;
            coordinator.OnLevelEnded -= HandleLevelEnded;
            coordinator.OnRunEnded -= HandleRunEnded;
        }
    }

    private void Update()
    {
        bool videoIsPlaying = false;
        if (videoPlayers != null)
        {
            foreach (VideoPlayer videoPlayer in videoPlayers)
            {
                if (videoPlayer != null && videoPlayer.isPlaying)
                {
                    videoIsPlaying = true;
                    break;
                }
            }
        }

        if (videoIsPlaying == cutsceneWasPlaying)
            return;

        cutsceneWasPlaying = videoIsPlaying;
        if (videoIsPlaying)
        {
            if (backgroundMusicSource != null && backgroundMusicSource.isPlaying)
                backgroundMusicSource.Pause();
        }
        else
        {
            PlayBackgroundMusic();
        }
    }

    public void PlayWalkingSound(Vector2 movement)
    {
        if (walkingAudioSource == null || walkingSound == null)
            return;

        if (movement.magnitude > 0.1f)
        {
            if (!walkingAudioSource.isPlaying)
                walkingAudioSource.Play();
        }
        else
        {
            if (walkingAudioSource.isPlaying)
                walkingAudioSource.Stop();
        }
    }

    public void PlayCheeseSound()
    {
        PlaySound(cheeseSqueak, ref cheeseAudioSource);
    }

    public void PlayCheeseSound(AudioClip clip) => PlaySound(clip, ref cheeseAudioSource);

    public void PlayHurtSound() => PlaySound(hurtSound, ref hurtAudioSource);
    public void PlayDeathSound() => PlaySound(deathSound, ref deathAudioSource);
    public void PlayLoseSound() => PlaySound(loseSound, ref loseAudioSource);
    public void PlayWinSound() => PlaySound(winSound, ref winAudioSource);
    public void PlayButtonClickSound() => PlaySound(buttonClickSound, ref buttonClickAudioSource);
    public void PlayButtonHoverSound() => PlaySound(buttonHoverSound, ref buttonHoverAudioSource);
    public void PlayLeverSound() => PlaySound(leverSound, ref leverAudioSource);

    public void UpdateClock(float secondsRemaining)
    {
        if (clockWarningSound == null)
            return;

        if (secondsRemaining > ClockWarningSeconds || secondsRemaining <= 0f)
        {
            StopClockSound();
            return;
        }

        if (clockPaused)
            return;

        clockAudioSource = PrepareAudioSource(clockAudioSource);
        if (clockAudioSource.clip != clockWarningSound)
            clockAudioSource.clip = clockWarningSound;
        clockAudioSource.loop = true;

        if (!clockAudioSource.isPlaying)
        {
            if (clockAudioSource.time > 0f)
                clockAudioSource.UnPause();
            else
                clockAudioSource.Play();
        }
    }

    public void SetClockPaused(bool paused)
    {
        clockPaused = paused;
        if (clockAudioSource == null)
            return;

        if (paused && clockAudioSource.isPlaying)
            clockAudioSource.Pause();
        else if (!paused && clockAudioSource.time > 0f)
            clockAudioSource.UnPause();
    }

    private void PlaySound(AudioClip clip, ref AudioSource source)
    {
        if (clip == null)
            return;

        source = PrepareAudioSource(source);
        source.PlayOneShot(clip);
    }

    private AudioSource PrepareAudioSource(AudioSource source)
    {
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.spatialBlend = 0f;
        return source;
    }

    private void HookButtonClickSounds()
    {
        if (buttonClickSound == null && buttonHoverSound == null)
            return;

        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include);

        foreach (Button button in buttons)
        {
            if (buttonClickSound != null)
            {
                button.onClick.AddListener(PlayButtonClickSound);
                hookedButtons.Add(button);
            }

            if (buttonHoverSound != null)
            {
                EventTrigger trigger = button.GetComponent<EventTrigger>();
                if (trigger == null)
                    trigger = button.gameObject.AddComponent<EventTrigger>();
                if (trigger.triggers == null)
                    trigger.triggers = new List<EventTrigger.Entry>();

                EventTrigger.Entry hoverEntry =
                    trigger.triggers.Find(entry =>
                        entry.eventID == EventTriggerType.PointerEnter);
                if (hoverEntry == null)
                {
                    hoverEntry = new EventTrigger.Entry
                    {
                        eventID = EventTriggerType.PointerEnter
                    };
                    trigger.triggers.Add(hoverEntry);
                }

                hoverEntry.callback.AddListener(HandleButtonPointerEnter);
                hookedHoverEntries.Add(hoverEntry);
            }
        }
    }

    private void HandleButtonPointerEnter(BaseEventData eventData)
    {
        PlayButtonHoverSound();
    }

    private void DisableAutoplay(AudioSource source)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.Stop();
    }

    private void ValidateSourceAssignments()
    {
        HashSet<AudioSource> assignedSources = new HashSet<AudioSource>();
        walkingAudioSource = KeepUniqueSource(walkingAudioSource, "Walking", assignedSources);
        cheeseAudioSource = KeepUniqueSource(cheeseAudioSource, "Cheese", assignedSources);
        hurtAudioSource = KeepUniqueSource(hurtAudioSource, "Hurt", assignedSources);
        deathAudioSource = KeepUniqueSource(deathAudioSource, "Death", assignedSources);
        loseAudioSource = KeepUniqueSource(loseAudioSource, "Lose", assignedSources);
        winAudioSource = KeepUniqueSource(winAudioSource, "Win", assignedSources);
        buttonClickAudioSource = KeepUniqueSource(buttonClickAudioSource, "Button Click", assignedSources);
        buttonHoverAudioSource = KeepUniqueSource(buttonHoverAudioSource, "Button Hover", assignedSources);
        leverAudioSource = KeepUniqueSource(leverAudioSource, "Lever", assignedSources);
        backgroundMusicSource = KeepUniqueSource(backgroundMusicSource, "Background Music", assignedSources);
        clockAudioSource = KeepUniqueSource(clockAudioSource, "Clock", assignedSources);
    }

    private AudioSource KeepUniqueSource(AudioSource source, string channel, HashSet<AudioSource> assignedSources)
    {
        if (source == null || assignedSources.Add(source))
            return source;

        Debug.LogError($"AudioManager: {channel} needs a separate AudioSource component.", this);
        return null;
    }

    private void HandleLevelStarted()
    {
        PlayBackgroundMusic();
    }

    private void PlayBackgroundMusic()
    {
        if (backgroundMusic == null)
            return;

        backgroundMusicSource = PrepareAudioSource(backgroundMusicSource);
        if (backgroundMusicSource.clip != backgroundMusic)
            backgroundMusicSource.clip = backgroundMusic;
        backgroundMusicSource.loop = true;

        if (!backgroundMusicSource.isPlaying)
        {
            if (backgroundMusicSource.time > 0f)
                backgroundMusicSource.UnPause();
            else
                backgroundMusicSource.Play();
        }
    }

    private void HandleRunEnded()
    {
        if (backgroundMusicSource != null)
            backgroundMusicSource.Stop();
    }

    private void StopClockSound()
    {
        if (clockAudioSource != null)
            clockAudioSource.Stop();
    }

    private void HandleLevelEnded()
    {
        StopClockSound();

        if (coordinator.State == SessionState.Won)
            PlayWinSound();
        else if (coordinator.State == SessionState.Lost)
            PlayLoseSound();
    }
}
