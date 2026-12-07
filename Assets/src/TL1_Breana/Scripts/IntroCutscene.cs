using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

// Plays the intro video after Play is pressed, then starts the run. Skippable with any key.
public class IntroCutscene : MonoBehaviour
{
    // Inspector slots: the VideoPlayer, the CutsceneScreen object, and the menu object to hide
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject cutsceneScreen;
    [SerializeField] private GameObject menuToHide;

    // Path inside Assets/StreamingAssets/. Loaded by URL so it also works in WebGL builds.
    [SerializeField] private string videoFile = "TL1_Breana/intro_cs.mp4";

    // If no video frame has played after this many seconds, skip the cutscene (e.g. the video file is missing)
    [SerializeField] private float startTimeoutSeconds = 3f;
    private float playStartedAt;

    // Two bools: is it playing right now? has it already finished?
    private bool isPlaying;
    private bool hasFinished;

    // The frame Play() was called on, so the key press that clicked Play can't also skip
    private int startFrame;

    public void Play()
    {
        // Ignore extra Play presses once the cutscene has started
        if (isPlaying || hasFinished)
        {
            return;
        }

        // 1. If there's no player or no video file set: just start the run (placeholder-safe)
        if (videoPlayer == null || string.IsNullOrEmpty(videoFile))
        {
            Debug.LogWarning("IntroCutscene: no video assigned, starting the run directly");
            Finish();
            return;
        }

        // 2. Hide the menu, show the screen
        if (menuToHide != null)
        {
            menuToHide.SetActive(false);
        }
        if (cutsceneScreen != null)
        {
            cutsceneScreen.SetActive(true);
        }

        // 3. Subscribe to the "video ended" event, then start the video
        videoPlayer.loopPointReached += OnVideoEnded;
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = Application.streamingAssetsPath + "/" + videoFile;
        videoPlayer.Play();

        // 4. Mark it as playing
        isPlaying = true;
        startFrame = Time.frameCount;
        playStartedAt = Time.unscaledTime;
    }

    private void Update()
    {
        // Only while playing: if a key was pressed this frame → Finish()
        if (!isPlaying || Time.frameCount == startFrame)
        {
            return;
        }
        // Video never showed a frame (missing or undecodable file): don't leave the player on a black screen
        if (videoPlayer.frame <= 0 && Time.unscaledTime - playStartedAt > startTimeoutSeconds)
        {
            Debug.LogWarning("IntroCutscene: video never started, starting the run directly");
            Finish();
            return;
        }
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            Finish();
        }
    }

    private void OnVideoEnded(VideoPlayer source)
    {
        // → Finish()
        Finish();
    }

    // The video couldn't be opened or decoded: skip straight to the game
    private void OnVideoError(VideoPlayer source, string message)
    {
        Debug.LogWarning($"IntroCutscene: video failed ({message}), starting the run directly");
        Finish();
    }

    private void Finish()
    {
        // 1. Already finished? return   ← the guard against a double StartRun
        if (hasFinished)
        {
            return;
        }

        // 2. Mark finished, stop the video, unsubscribe the event
        hasFinished = true;
        isPlaying = false;
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoEnded;
            videoPlayer.errorReceived -= OnVideoError;
            videoPlayer.Stop();
        }

        // 3. GameCoordinator.Instance.StartRun(0);
        GameCoordinator.Instance.StartRun(0);
    }

    // If the menu is unloaded mid-video, don't leave the event subscribed
    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoEnded;
            videoPlayer.errorReceived -= OnVideoError;
        }
    }
}
