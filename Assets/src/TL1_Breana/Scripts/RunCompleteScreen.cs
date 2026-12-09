using TMPro;
using UnityEngine;

// Shows the run's statistics while the coordinator waits on RunComplete before returning to the menu.
// Optional: if it isn't in the scene, or its slots are empty, the game runs exactly as before.
public class RunCompleteScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;        // hidden by default
    [SerializeField] private TMP_Text summaryText;

    private void Start()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
        if (GameCoordinator.Instance != null)
        {
            GameCoordinator.Instance.OnRunEnded += HandleRunEnded;
        }
    }

    private void OnDestroy()
    {
        if (GameCoordinator.Instance != null)
        {
            GameCoordinator.Instance.OnRunEnded -= HandleRunEnded;
        }
    }

    private void HandleRunEnded()
    {
        // OnRunEnded also fires on AbortRun; only show the summary when the run was actually finished
        GameCoordinator coordinator = GameCoordinator.Instance;
        if (coordinator == null || coordinator.State != SessionState.RunComplete || panel == null)
        {
            return;
        }
        RunStatistics stats = coordinator.Statistics;
        if (summaryText != null)
        {
            summaryText.text =
                $"Run complete!\n" +
                $"Levels cleared: {stats.LevelsCleared}\n" +
                $"Cheese collected: {stats.PuzzlesSolved}\n" +
                $"Time: {stats.ElapsedTime:F1}s\n" +
                $"Deaths: {stats.Deaths}";
        }
        panel.SetActive(true);
    }
}
