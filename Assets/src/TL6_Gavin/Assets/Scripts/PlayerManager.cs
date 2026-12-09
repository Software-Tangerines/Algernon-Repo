using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour, IPlayerCharacter
{

    [Header("Grid Reference")]
    [SerializeField] private Tilemap tilemap;
    private bool controlsEnabled = true;

    public Vector2Int CurrentCell
    {
        get
        {
            Vector3Int cell = tilemap.WorldToCell(transform.position);
            return new Vector2Int(cell.x, cell.y);
        }
    }

    public PlayerData data = new PlayerData();

    public bool IsAlive => data.currentState != PlayerState.Dead;
    public bool CanMove => controlsEnabled && data.currentState == PlayerState.Alive;
    private AudioManager audioManager;
    /*
    previous implementation of the players current cell.
    public Vector2Int CurrentCell => Vector2Int.RoundToInt(transform.position);
    */
    public void SpawnAt(Vector3 worldPosition) => transform.position = worldPosition;
    public void Kill(DeathCause cause)
    {
        if (data.currentState == PlayerState.Dead)
            return;

        data.currentState = PlayerState.Dead;
        if (audioManager != null)
            audioManager.PlayDeathSound();
    }
    public void EnableInput(bool enabled)
    {
        controlsEnabled = enabled;
        SetFrozen(!enabled);
    }

    private PlayerMemento savedState;

    [Header("Health UI")]
    public HealthUI healthUI;

    

private void Update()
{
    if (Keyboard.current == null || !controlsEnabled || data.currentState == PlayerState.Dead)
        return;

    if (Keyboard.current.pKey.wasPressedThisFrame)
        SaveState();

    if (Keyboard.current.oKey.wasPressedThisFrame)
        LoadState();

    if (Keyboard.current.hKey.wasPressedThisFrame)
        TakeDamage(10);

    if (Keyboard.current.fKey.wasPressedThisFrame)
        SetFrozen(data.currentState != PlayerState.Frozen);

    if (Keyboard.current.jKey.wasPressedThisFrame)
        Heal(10);
}



    private void Awake()
{
    data.position = transform.position;
        audioManager = GetComponentInChildren<AudioManager>();

    if (healthUI != null)
        healthUI.UpdateHealth(data.health);
}

    public void SaveState()
    {
        data.position = transform.position;

        savedState = new PlayerMemento(data);

        if (healthUI != null)
        healthUI.UpdateHealth(data.health);

        Debug.Log("Player state saved!");
    }

    public void LoadState()
{
    if (savedState == null)
    {
        Debug.LogWarning("No saved state exists!");
        return;
    }

    data = savedState.GetSavedData();

    transform.position = data.position;

    // Restore health display
    if (healthUI != null)
        healthUI.UpdateHealth(data.health);

    // Restore player state
    Debug.Log("Player state restored!");
    Debug.Log("Health: " + data.health);
    Debug.Log("State: " + data.currentState);
}

 
public void TakeDamage(int amount)
{
    if (data.currentState != PlayerState.Alive)
        return;

    if (amount <= 0)
        return;

    if (audioManager != null)
        audioManager.PlayHurtSound();

    data.health = Mathf.Max(0, data.health - amount);

    if (healthUI != null)
        healthUI.UpdateHealth(data.health);

    Debug.Log("Player health: " + data.health);

    if (data.health == 0)
    {
        data.currentState = PlayerState.Dead;
        if (audioManager != null)
            audioManager.PlayDeathSound();
        Debug.Log("Player died!");
        // RestartScene();
    }
}

public void Heal(int amount)
{
    if (data.currentState != PlayerState.Alive)
        return;

    if (amount <= 0)
        return;

    data.health = Mathf.Min(data.maxHealth, data.health + amount);

    if (healthUI != null)
        healthUI.UpdateHealth(data.health);

    Debug.Log("Player healed. Health: " + data.health);
}


    public void SetFrozen(bool frozen)
    {
        if (data.currentState == PlayerState.Dead)
            return;

        data.currentState = frozen
            ? PlayerState.Frozen
            : PlayerState.Alive;
    }

    private void RestartScene()
{
    SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex
    );
}
}
