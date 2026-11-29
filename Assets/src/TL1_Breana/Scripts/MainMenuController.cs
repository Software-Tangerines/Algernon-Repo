using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private IntroCutscene intro;
    public void OnPlayButtonPressed()
    {
        if (intro != null)
        {
            intro.Play();
        }
        else
        {
            GameCoordinator.Instance.StartRun(0);
        }
    }
}
