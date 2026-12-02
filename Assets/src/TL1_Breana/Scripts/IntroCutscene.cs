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

        // 1. If there's no player or no clip: just start the run (placeholder-safe)
        if (videoPlayer == null || videoPlayer.clip == null)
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
        videoPlayer.Play();

        // 4. Mark it as playing
        isPlaying = true;
        startFrame = Time.frameCount;
    }

    private void Update()
    {
        // Only while playing: if a key was pressed this frame → Finish()
        if (!isPlaying || Time.frameCount == startFrame)
        {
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
        }
    }
}
