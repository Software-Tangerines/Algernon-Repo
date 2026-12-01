# Contracts — how to connect your feature to the coordinator

These interfaces are the agreement between the coordinator (F1) and every other feature.
The coordinator only knows the interfaces, never your classes: implement the one for your feature,
put it in the gameplay scene, and it is found automatically at each level start.

## Interfaces
| Interface | Feature | Implemented by | Status |
|---|---|---|---|
| `IMazeQuery` | F2 Maze | — | `NullMaze` in use |
| `IPlayerCharacter` | F7 Player | `PlayerManager` (TL6) | ✅ connected |
| `IPuzzleSystem` | F3 Puzzles / cheese | `PuzzleTestLevel` (TL2) | ✅ connected |
| `IHazardSystem` | F4 Hazards | — | `NullHazards` in use |
| `IViewDirector` | F5 Camera | `ViewDirector` (TL4) | ✅ connected |
| `IHud` | F6 HUD & menus | — (branch `f6-hud-menus-audio`) | `NullHud` in use |

Every member is documented with `///` comments; hover over it in your editor to read them.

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
