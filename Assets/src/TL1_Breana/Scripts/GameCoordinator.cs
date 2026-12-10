using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// The session and level coordinator (F1). Owns the session state machine, runs the per-frame level loop,
/// and connects the other features through the Contracts interfaces. One instance survives scene loads.
/// </summary>
public class GameCoordinator : MonoBehaviour
{
    /// <summary>The single surviving coordinator. Use this to call it from other scripts.</summary>
    public static GameCoordinator Instance { get; private set; }
    private const string GameplayScene = "MVP";
    private const string MenuScene = "Menu";

    //The coordinator owns the machine and its helpers (composition, per the class diagram)
    private readonly SessionMachine sessionMachine = new SessionMachine();
    private readonly LevelCatalogue catalogue = new LevelCatalogue();
    private readonly RunTimer timer = new RunTimer();
    private readonly List<LevelRule> activeRules = new List<LevelRule>();

    private int currentLevelIndex;
    private LevelConfig currentLevel;
    private RunStatistics statistics;

    /// <summary>Seconds to stay on the Won state before moving to the next level.</summary>
    [SerializeField] private float winDelaySeconds = 2f;
    /// <summary>Seconds to stay on the RunComplete state before returning to the menu.</summary>
    [SerializeField] private float runCompleteDelaySeconds = 4f;
    private Coroutine pendingAdvance;

    //Other features: Null stand-ins until a real implementation is found in the loaded scene
    private IMazeQuery maze = new NullMaze();
    private IPlayerCharacter player = new NullPlayer();
    private IPuzzleSystem puzzles = new NullPuzzles();
    private IHazardSystem hazards = new NullHazards();
    private IViewDirector view = new NullView();
    private IHud hud = new NullHud();

    // ---------- Outputs ----------

    /// <summary>The current session state, read from the session machine.</summary>
    public SessionState State => sessionMachine.State;

    /// <summary>Settings of the level being played (maze size, hazards, distortions, time limit, cheese).</summary>
    public LevelConfig CurrentLevel => currentLevel;

    /// <summary>Statistics for the current run: elapsed time, deaths and levels cleared. Reset by StartRun.</summary>
    public RunStatistics Statistics => statistics;

    /// <summary>0-based index of the level being played.</summary>
    public int CurrentLevelIndex => currentLevelIndex;

    /// <summary>Number of levels in the run.</summary>
    public int LevelCount => catalogue.Count;

    // ---------- Events ----------

    /// <summary>Fires exactly once per LevelLoading → Playing transition.</summary>
    public event Action OnLevelStarted;

    /// <summary>Fires exactly once per Playing → Won or Playing → Lost transition.</summary>
    public event Action OnLevelEnded;

    /// <summary>Fires exactly once when the run reaches RunComplete or is aborted with AbortRun.</summary>
    public event Action OnRunEnded;

    // ---------- Unity lifecycle ----------

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;
    private void OnDestroy() => UnhookHud();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        sessionMachine.TransitionTo(SessionState.Menu);
    }

    // Update is called once per frame
    private void Update()
    {
        HandlePauseKey();

        // 1. Only run while Playing (this is also what freezes everything while Paused)
        if (State != SessionState.Playing)
        {
            return;
        }
        // 2. Count the timer down by this frame's duration
        float deltaTime = Time.deltaTime;
        timer.Advance(deltaTime);
        hud.SetTimer(timer.RemainingSeconds);
        // 3. Add the same duration to the run's elapsed time
        statistics.ElapsedTime += deltaTime;
        // 4. Read the player's current cell into a local variable
        Vector2Int playerCell = player.CurrentCell;
        // 5. Push that cell to the cheese system and the hazard system
        puzzles.NotifyPlayerCell(playerCell);
        hazards.Tick(deltaTime, playerCell);
        // 6. Build this frame's SessionSnapshot
        SessionSnapshot snapshot = new SessionSnapshot(
            playerCell,
            timer.RemainingSeconds,
            puzzles.AllObjectivesComplete,
            !player.IsAlive   
        );
        // 7. Ask each rule in order; the first verdict that isn't InProgress ends the level
        foreach (LevelRule rule in activeRules)
        {
            RuleVerdict verdict = rule.Evaluate(snapshot);
            if (verdict != RuleVerdict.InProgress)
            {
                EndLevel(verdict);
                return;
            }
        }  
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Only the surviving coordinator reacts, and only when a level is waiting to load
        if (Instance == this && State == SessionState.LevelLoading)
        {
            BeginLevel();
        }
    }

    // ---------- Inputs ----------

    /// <summary>Starts a new run at the given level: resets statistics, moves to LevelLoading and loads the gameplay scene.</summary>
    /// <param name="startingLevelIndex">0-based level index; must be inside the level catalogue.</param>
    /// <remarks>An invalid index, or a state that can't move to LevelLoading, logs exactly one error and changes nothing.</remarks>
    public void StartRun(int startingLevelIndex)
    {
        if (!catalogue.IsValidIndex(startingLevelIndex))
        {
            Debug.LogError($"StartRun: level index {startingLevelIndex} is outside 0..{catalogue.Count - 1}");
            return;
        }
        if (!sessionMachine.TransitionTo(SessionState.LevelLoading))
        {
            Debug.LogError($"StartRun: a run can't start from {State}");
            return;
        }

        statistics = default;
        currentLevelIndex = startingLevelIndex;
        SceneManager.LoadScene(GameplayScene);
    }

    // Runs once the gameplay scene has loaded: find features, configure the level, then start playing.
    private void BeginLevel()
    {
        FindFeatures();

        currentLevel = catalogue.Resolve(currentLevelIndex);
        if (currentLevelIndex > 0)
        {
            int generationSeed = Guid.NewGuid().GetHashCode();
            IGeneratedMaze generatedMaze = maze as IGeneratedMaze;
            if (generatedMaze == null)
            {
                Debug.LogError("BeginLevel: generated maze feature is required for levels 2 and 3.");
                return;
            }

            generatedMaze.Generate(currentLevel, currentLevelIndex + 1, generationSeed);

            ILevelPuzzleSetup puzzleSetup = puzzles as ILevelPuzzleSetup;
            if (puzzleSetup == null)
            {
                Debug.LogError("BeginLevel: randomized puzzle setup is required for levels 2 and 3.");
                return;
            }

            puzzleSetup.ConfigureForLevel(currentLevel, maze, generationSeed);
        }

        Debug.Log($"Level {currentLevelIndex +1} of {catalogue.Count} started: " +
            $"{currentLevel.MazeWidth}x{currentLevel.MazeHeight} maze, " +
            $"{currentLevel.TimeLimitSeconds}s, {currentLevel.PuzzlesRequired} cheese");
        timer.Reset(currentLevel.TimeLimitSeconds);
        BuildRules();

        puzzles.ResetPuzzles();
        hazards.ResetHazards();
        hazards.SetActive(true);
        player.SpawnAt(maze.CellToWorld(maze.SpawnCell));
        player.EnableInput(true);

        view.LoadSchedule(currentLevelIndex);
        if(player is Component playerComponent)
        {
            view.BindFollowTarget(playerComponent.transform);
        }

        if (currentLevelIndex == 2)
            view.InitializeMazeFog(GetMazeBounds(maze, currentLevel));

        sessionMachine.TransitionTo(SessionState.Playing);
        OnLevelStarted?.Invoke();
    }

    private static Bounds GetMazeBounds(IMazeQuery maze, LevelConfig level)
    {
        Vector3 firstCellCenter = maze.CellToWorld(Vector2Int.zero);
        Vector3 cellStepX = maze.CellToWorld(Vector2Int.right) - firstCellCenter;
        Vector3 cellStepY = maze.CellToWorld(Vector2Int.up) - firstCellCenter;
        Vector3 halfCellX = cellStepX * 0.5f;
        Vector3 halfCellY = cellStepY * 0.5f;

        Bounds bounds = new Bounds(
            firstCellCenter - halfCellX - halfCellY,
            Vector3.zero);
        bounds.Encapsulate(
            firstCellCenter + cellStepX * (level.MazeWidth - 0.5f) - halfCellY);
        bounds.Encapsulate(
            firstCellCenter - halfCellX + cellStepY * (level.MazeHeight - 0.5f));
        bounds.Encapsulate(
            firstCellCenter + cellStepX * (level.MazeWidth - 0.5f) +
            cellStepY * (level.MazeHeight - 0.5f));
        return bounds;
    }

    /// <summary>Reloads the current level with a fresh timer, rules and features (→ LevelLoading → Playing).</summary>
    /// <remarks>Valid from Playing, Paused, Won or Lost. Otherwise logs a warning and changes nothing,
    /// so a second call in the same frame is ignored.</remarks>
    public void RestartLevel()
    {
        if (!sessionMachine.TransitionTo(SessionState.LevelLoading))
        {
            Debug.LogWarning($"RestartLevel: can't restart from {State}");
            return;
        }
        hazards.SetActive(false);
        player.EnableInput(false);
        SceneManager.LoadScene(GameplayScene);
    }

    /// <summary>Counts the level as cleared, then loads the next level, or ends the run (RunComplete) after the last one.</summary>
    /// <exception cref="InvalidOperationException">Thrown when State is not Won.</exception>
    public void AdvanceLevel()
    {
        //Check for errors / invalid indexes
        if(State != SessionState.Won)
        {
            throw new InvalidOperationException("Cannot advance if state is not won.");
        }
        statistics.LevelsCleared++;

        //Advancing the level
        if(currentLevelIndex < catalogue.Count - 1)
        {
            currentLevelIndex++;
            sessionMachine.TransitionTo(SessionState.LevelLoading);
            hazards.SetActive(false);
            player.EnableInput(false);
            SceneManager.LoadScene(GameplayScene);
            return;
            
        }
        //If last level
        sessionMachine.TransitionTo(SessionState.RunComplete);
        hazards.SetActive(false);
        player.EnableInput(false);
        OnRunEnded?.Invoke();
        Debug.Log($"Run complete: {statistics.LevelsCleared} levels cleared in {statistics.ElapsedTime:F1}s");
        StartCoroutine(ReturnToMenuAfterDelay());
    }

    // After the run is complete, wait, then go back to the menu. OnRunEnded already fired in AdvanceLevel.
    private IEnumerator ReturnToMenuAfterDelay()
    {
        yield return new WaitForSecondsRealtime(runCompleteDelaySeconds);
        if (State == SessionState.RunComplete && sessionMachine.TransitionTo(SessionState.Menu))
        {
            SceneManager.LoadScene(MenuScene);
        }
    }

     // Ends the level with the rules' verdict: change state, stop the level, tell listeners.
    private void EndLevel(RuleVerdict verdict)
    {
        // 1. Win -> Won, Lose -> Lost
        bool won = verdict == RuleVerdict.Win;
        // 2. Ask the session machine for that transition
        sessionMachine.TransitionTo(won ? SessionState.Won : SessionState.Lost);
        if (won)
        {
            // Every cheese had to be collected to open the exit
            statistics.PuzzlesSolved += currentLevel.PuzzlesRequired;
        }
        else if (!player.IsAlive)
        {
            // Only an actual death counts; running out of time is a loss but not a death
            statistics.Deaths++;
        }
        // 3. Stop hazards and the player's input
        hazards.SetActive(false);
        player.EnableInput(false);
        // 4. Fire OnLevelEnded with the matching LevelResult
        OnLevelEnded?.Invoke();
        // 5. On a win, move on to the next level after a short delay
        if (won)
        {
            if (pendingAdvance != null)
            {
                StopCoroutine(pendingAdvance);
            }
            pendingAdvance = StartCoroutine(AdvanceAfterDelay());
        }
    }

    // Waits on the Won state, then advances, unless the player already left Won (R, M or N pressed).
    private IEnumerator AdvanceAfterDelay()
    {
        yield return new WaitForSecondsRealtime(winDelaySeconds);
        pendingAdvance = null;
        if (State == SessionState.Won)
        {
            AdvanceLevel();
        }
    }

    /// <summary>Pauses or resumes the level: stops or restarts the timer, rules, hazards, player input and camera effects.</summary>
    /// <param name="paused">True: Playing → Paused. False: Paused → Playing.</param>
    /// <remarks>Calling it from any other state logs a warning and changes nothing.</remarks>
    public void Pause(bool paused)
    {
        if(paused)
        {
            if (!sessionMachine.TransitionTo(SessionState.Paused))
            {
                Debug.LogWarning($"Pause: can't pause from {State}");
                return;
            }
            hazards.SetActive(false);
            player.EnableInput(false);
            view.SetPaused(true);
            hud.ShowPause(paused);
        } 
        if(!paused)
        {
            if (!sessionMachine.TransitionTo(SessionState.Playing))
            {
                Debug.LogWarning($"Pause: can't resume from {State}");
                return;
            }
            hazards.SetActive(true);
            player.EnableInput(true);
            view.SetPaused(false);
            hud.ShowPause(paused);
        }
    }

    /// <summary>Ends the run, fires OnRunEnded and returns to the menu scene. Called during loading, the level never starts.</summary>
    /// <remarks>Logs a warning and does nothing from Boot or from a state that can't move to Menu.</remarks>
    public void AbortRun()
    {
        bool runAlreadyEnded = State == SessionState.RunComplete;   // OnRunEnded already fired in AdvanceLevel
        if (State == SessionState.Boot || (!sessionMachine.TransitionTo(SessionState.Menu)))
        {
            Debug.LogWarning($"AbortRun: nothing to abort from {State}");
            return;
        }
        hazards.SetActive(false);
        player.EnableInput(false);
        if (!runAlreadyEnded)
        {
            OnRunEnded?.Invoke();
        }
        SceneManager.LoadScene(MenuScene);
    }

    // ---------- Level setup ----------

    // Cheese levels: lose rules first so a loss wins a same-frame tie, then the exit.
    private void BuildRules()
    {
        activeRules.Clear();
        activeRules.Add(new NoDeathRule());
        activeRules.Add(new TimedSurvivalRule());
        activeRules.Add(new ReachExitRule(maze.ExitCell));
    }

    // Swap each Null stand-in for a real feature if one exists in the loaded scene.
    private void FindFeatures()
    {
        // A feature missing from this scene falls back to a fresh Null stand-in, never the last scene's destroyed object
        maze = FindFeature<IMazeQuery>(new NullMaze());
        player = FindFeature<IPlayerCharacter>(new NullPlayer());
        puzzles = FindFeature<IPuzzleSystem>(new NullPuzzles());
        hazards = FindFeature<IHazardSystem>(new NullHazards());
        view = FindFeature<IViewDirector>(new NullView());

        // The HUD is recreated with each scene, so move the button handlers from the old one to the new one
        UnhookHud();
        hud = FindFeature<IHud>(new NullHud());
        HookHud();
    }

    // Buttons on the HUD drive the same commands as the debug keys.
    private void HookHud()
    {
        hud.OnStartPressed += HandleStartPressed;
        hud.OnRetryPressed += RestartLevel;
        hud.OnQuitPressed += AbortRun;
    }

    private void UnhookHud()
    {
        hud.OnStartPressed -= HandleStartPressed;
        hud.OnRetryPressed -= RestartLevel;
        hud.OnQuitPressed -= AbortRun;
    }

    // Start needs a level index, so it can't subscribe StartRun directly.
    private void HandleStartPressed() => StartRun(0);

    private static T FindFeature<T>(T fallback) where T : class
    {
        foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>())
        {
            if (behaviour is T feature)
            {
                return feature;
            }
        }
        return fallback;
    }

    private void HandlePauseKey()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(State == SessionState.Playing)
            {
                Pause(true);
                return;
            }
            if(State == SessionState.Paused)
            {
                Pause(false);
            }
        }
    }

    
}
