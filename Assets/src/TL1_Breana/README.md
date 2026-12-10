# F1 — Game Session & Level Coordinator (TL1, Breana)

Runs the game session: menu → level → win/lose → next level → run complete.
It owns the session state machine, the level timer and the win/lose rules, and connects every
other feature (maze, player, puzzles, hazards, camera, HUD) through the interfaces in `Scripts/Contracts/`.

## Quick start
1. Place `Assets/prefabs/TL1_Breana/SessionManager.prefab` in the **Menu** scene (one is enough; it survives scene loads).
2. Make sure scenes named **Menu** and **MVP** are in the build list (File → Build Profiles → Scene List).
3. Start a run from any script or button:

```csharp
GameCoordinator.Instance.StartRun(0);   // level index 0 = first level
```

## Public API (`GameCoordinator`)
| Member | What it does |
|---|---|
| `StartRun(int index)` | Starts a run at that level (Menu, Won or Lost) |
| `RestartLevel()` | Reloads the current level (Playing, Paused, Won or Lost) |
| `AdvanceLevel()` | Next level, or RunComplete after the last one (only from Won; throws otherwise) |
| `Pause(bool paused)` | Playing ↔ Paused; freezes timer, rules, hazards, input and camera effects |
| `AbortRun()` | Ends the run and returns to the Menu scene |
| `State`, `CurrentLevel`, `Statistics` | Read-only session state, level settings, run statistics |
| `OnLevelStarted`, `OnLevelEnded`, `OnRunEnded` | Events other features can subscribe to |

## Session states
`Boot → Menu → LevelLoading → Playing ⇄ Paused → Won / Lost → (next level) … → RunComplete → Menu`.
Illegal transitions are refused by `SessionMachine` and logged; the state never becomes invalid.

## Files
| File | Purpose |
|---|---|
| `GameCoordinator.cs` | The coordinator (MonoBehaviour, singleton). Per-frame loop, run commands, feature lookup |
| `SessionMachine.cs`, `SessionState.cs` | The 8 states and the table of legal transitions |
| `LevelCatalogue.cs`, `LevelConfig.cs` | The 3 levels (9×9/90s, 16×16/120s, 20×20/150s) and their settings |
| `RunTimer.cs`, `RunStatistics.cs` | Level countdown; elapsed time, deaths, levels cleared |
| `LevelRule.cs` + `NoDeathRule`, `TimedSurvivalRule`, `ReachExitRule`, `PuzzleCompletionRule` | Win/lose rules (dynamic binding via `virtual Evaluate`) |
| `SessionSnapshot.cs`, `RuleVerdict.cs`, `DistortionType.cs` | Per-frame data passed to the rules, and shared enums |
| `IntroCutscene.cs`, `MainMenuController.cs` | Skippable intro video, then `StartRun(0)` |
| `Contracts/` | Interfaces other features implement, plus Null stand-ins — see its README |

## Win / lose (current levels)
Collect all cheese → the exit opens → walk onto it to **win**. On generated levels, pressure plates clear spikes and levers open maze gates; they are not direct win objectives, though a gate or spike can block cheese.
Timer reaches 0 or the player dies → **lose**.

## Temporary (to be removed)
- Debug keys in `GameCoordinator.HandleDebugKeys`: **R** restart, **M** menu, **N** next level, **Esc** pause — stand-ins until the F6 HUD buttons are connected.
- Levels 2 and 3 generate a new maze and randomized puzzle layout each time; level 1 retains the existing test layout.

## Requirements
Unity 6 (6000.5.9f1) or later, Input System package.
Tests: `Assets/tst/TL1_Breana/`. Docs: `docs/TL1_Breana/`.

---
*AI assistance: developed with help from Claude (Anthropic) in VS Code. Claude gave guidance and code reviews throughout,
and generated some files after my review and approval (e.g. the early SessionMachine, Contracts, rules, LevelCatalogue,
RunTimer, IntroCutscene and the XML comments). This README was drafted by Claude and reviewed by me.
Details are in the AI log in `docs/TL1_Breana/`.*
