# Contracts — how to connect your feature to the coordinator

These interfaces are the agreement between the coordinator (F1) and every other feature.
The coordinator only knows the interfaces, never your classes: implement the one for your feature,
put it in the gameplay scene, and it is found automatically at each level start.

## Interfaces
| Interface | Feature | Implemented by | Status |
|---|---|---|---|
| `IMazeQuery` | F2 Maze | `GeneratedMaze` (generated levels 2–3; level-one fallback coordinates) | `NullMaze` when the scene has no maze |
| `IPlayerCharacter` | F7 Player | `PlayerManager` (TL6) | ✅ connected |
| `IPuzzleSystem` | F3 Puzzles / cheese | `PuzzleTestLevel` (TL2) | ✅ connected |
| `IHazardSystem` | F4 Hazards | — | `NullHazards` in use |
| `IViewDirector` | F5 Camera | `ViewDirector` (TL4) | ✅ connected |
| `IHud` | F6 HUD & menus | — (branch `f6-hud-menus-audio`) | `NullHud` in use |

Every member is documented with `///` comments; hover over it in your editor to read them.

Generated levels use the optional `IGeneratedMaze` and `ILevelPuzzleSetup` capabilities to initialize the maze and place puzzle elements before play begins. Levels 2–3 keep gate levers and pressure plates reachable from spawn; levers open a maze passage, pressure plates clear spikes, and collecting all cheese alone unlocks the exit.

Level 3 passes its generated maze bounds to `IViewDirector.InitializeMazeFog`, which initializes TL4's fog grid without reframing the camera. Its level schedule enables fog of war, revealing cells around the player as they explore.

## Connecting your feature (3 steps)
1. **Reference the assembly** — if your folder has an Assembly Definition: select it →
   Inspector → *Assembly Definition References* → **+** → `TL1_Assembly` → Apply.
2. **Implement the interface** on a MonoBehaviour:
   ```csharp
   public class PlayerManager : MonoBehaviour, IPlayerCharacter { /* every member */ }
   ```
3. **Place it in the MVP scene.** `GameCoordinator` finds it when the level loads — no Inspector dragging.

## Null stand-ins
Each interface has a `Null…` class (`NullMaze`, `NullPlayer`, …) that returns safe default values.
The coordinator starts with these and keeps them whenever a feature isn't in the scene,
so the game runs while features are still being built. **They stay even after the real feature exists**:
they're used before the gameplay scene loads (menu, loading, tests).

## Rules
- **Don't change an interface without telling TL1** — every class that implements it stops compiling.
- References go one way: your assembly references `TL1_Assembly`, never the reverse.
- `DeathCause` (Unknown, Hazard, Predator) is a placeholder list; ask TL1 to add values.

---
*AI assistance: the interfaces, Null stand-ins and this guide were drafted with Claude (Anthropic) and reviewed by me (TL1).*
