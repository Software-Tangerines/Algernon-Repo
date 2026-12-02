# Distortion Trap

A hazard tile for feature F5 (Perception, Camera & Visual Distortion), owned by TL4 (Xavier).

When the mouse steps on the trap, the camera view is distorted for a few seconds and the screen
shakes. Then the view returns to normal and the trap re-arms. It only changes the picture: it does
no damage and does not change the controls.

| | |
|---|---|
| Prefab | `Assets/prefabs/TL4_Xavier/DistortionTrap.prefab` |
| Script | `Assets/src/TL4_Xavier/scripts/DistortionTrap.cs` |
| Sprite | `Assets/prefabs/TL4_Xavier/DistortionTrap.png` (1 cell wide) |

## What the player sees

- **Armed:** the purple swirl spins and is fully visible.
- **Triggered:** the screen shakes and the view flips left-to-right (mirror) for 4 seconds.
- **Spent:** the swirl stops and fades. After 2 more seconds it spins up again.

## How to use it

1. Drag `DistortionTrap.prefab` into the gameplay scene and place it on a floor cell.
2. That is all. The trap finds what it needs by itself when it is first triggered.

It needs two things in the scene, and both are already in MVP:

- **A `ViewDirector` on the gameplay camera.** Without one the trap logs a warning and does nothing.
- **The player:** an object with a `Rigidbody2D`, a `Collider2D`, and a component that implements
  `IPlayerCharacter` (Gavin's `PlayerManager`). Nothing else can set the trap off.

## Settings (Inspector)

| Setting | Default | Meaning |
|---|---|---|
| Distortion | Mirror | Which distortion to cause: Mirror, Rotation, Fog, Desaturation or Blackout. Blur is not implemented and is ignored. |
| Intensity | 1 | Strength from 0 to 1. Mirror and Blackout only switch on at 0.5 or more. Rotation turns 360° × intensity. |
| Seconds | 4 | How long the distortion lasts. |
| Shake Magnitude | 0.3 | Size of the screen shake in world units (ViewDirector caps it at 2). |
| Shake Seconds | 0.5 | How long the shake lasts. |
| Rearm Seconds | 2 | Wait after the distortion ends before the trap can trigger again. |
| Spin Speed | 90 | Degrees per second the armed trap spins. |

## How it works

1. Unity calls `OnTriggerEnter2D` when a collider enters the trap's trigger box.
2. The trap ignores it unless it is armed and the collider belongs to the player.
3. It calls `ViewDirector.ApplyDistortion(distortion, intensity)` and `ViewDirector.Shake(...)`.
   ViewDirector fades the distortion in over its own ramp time (1 second by default).
4. `Update` checks the clock every frame. When the time is up it calls
   `ViewDirector.RemoveDistortion(distortion)`, which fades it back out, and starts the re-arm wait.

The trap talks only to `ViewDirector`, the one public class of F5. It does not touch the camera,
the effect chain, or the player.

## Things to know before you place one

- **Do not use a distortion the level's schedule also uses.** The trap removes its distortion when
  it ends, and that would also remove the scheduled one. Levels 2 and 3 schedule Rotation,
  Desaturation and Blackout, so Mirror is the safe default.
- **Mirror cancels mirrored controls.** A mirrored view plus F7's mirrored controls feels normal to
  the player. On a level with mirrored controls, pick a different distortion.
- **The timer keeps running while the game is paused.** F1's pause freezes the camera but not the
  trap's own clock, so a distortion can run out during a pause.
- **Two traps with the same distortion share it.** The first one to finish removes it for both.
- **Fog needs a fog grid.** A Fog trap shows nothing until F1 calls `ViewDirector.FrameMaze`.

## Where to place it so the level teaches the player

The trap has no text, so placement has to explain it:

- **First trap:** put it in a straight, empty corridor near the spawn that the player must walk
  through, with no hazards and no time pressure nearby. They learn what the swirl does at no cost.
- **Second trap:** put it where the player can see it and walk around it. They learn it is optional.
- **Later traps:** put them next to spikes, or on the short route to a cheese. Now avoiding the
  swirl is a real choice, and the player already knows what it does.

Keep the swirl for this trap only, so the player can trust what the shape means.

## Check it by hand

1. Play from the Menu scene and walk onto the trap.
2. The screen shakes and the view mirrors for about 4 seconds.
3. The swirl is faded and still during that time and for 2 seconds after, then it spins again.
4. Walking onto a faded trap does nothing.

The Editor test `DistortionTrapPrefabTests` checks that the prefab still has its sprite, its
script and a trigger collider.
