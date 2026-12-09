# Player With Camera Prefab

## Asset

- Prefab: `Assets/src/TL6_Gavin/Assets/Prefabs/PlayerWithCamera.prefab`
- Base prefab: `Assets/prefabs/TL6_Gavin/Player.prefab`
- Example scenes: `Assets/Shared_Scenes/MVP.unity`, `Assets/src/TL6_Gavin/Assets/Scenes/PlayerCamera.unity`, and `Assets/src/TL6_Gavin/Assets/Scenes/PlayerStates&Spawning.unity`

`PlayerWithCamera` is a prefab variant of the TL6 player prefab. It combines the player sprite and movement setup with a child camera and an `AudioManager`. Use it as the controlled player character in a 2D level.

## What it contains

The base prefab provides:

- A `Rigidbody2D` with gravity disabled and rotation frozen.
- A non-trigger `BoxCollider2D` for collisions with level geometry.
- `PlayerMovement`, which reads keyboard input and moves the Rigidbody.
- A `MouseSprite` child with the visible sprite and Animator.
- A child `Main Camera` with an orthographic Camera, an AudioListener, and `CameraLockRotation`. Because the camera is parented to the player, it follows the player; `CameraLockRotation` keeps the view upright.

The `PlayerWithCamera` variant adds an `AudioManager` and walking `AudioSource`, and overrides some of the source prefab's sprite and scale settings. The AudioManager has audio fields for effects such as walking and UI feedback. Check the Inspector for the clip and source assignments used by the scene. The lever sound field is a placeholder; this prefab does not connect it to another teammate's lever logic.

## Setup and dependencies

1. Drag `PlayerWithCamera.prefab` into the gameplay scene and place its root at the intended player spawn.
2. Add a `PlayerManager` component to the same root GameObject and assign its Tilemap reference. The prefab does **not** contain `PlayerManager`; `PlayerMovement` requires one on the same GameObject and disables itself with an error if it cannot find one.
3. Keep the assigned Animator reference on `PlayerMovement`. Assign a `VirtualJoystick` to its optional `joystick` field only if the scene uses touch controls; the prefab's field is unassigned by default.
4. Make sure only one active scene camera has an AudioListener. This prefab already includes one on its child camera.
5. In the Inspector, verify the AudioManager's clips and sources for the scene. Do not rely on the lever placeholder as an active lever integration.

The controls implemented by `PlayerMovement` are WASD for movement and Space to toggle inverted movement. If a joystick is assigned, its direction is combined with keyboard input.

## How to verify it

- Enter Play mode and confirm the player moves, the camera follows, and the camera view stays upright as the player turns.
- Check that the player collides with walls instead of passing through them.
- Confirm the desired audio plays and that the Console has no missing-component or missing-reference errors.
- If movement is disabled, verify that `PlayerManager` is attached to the same root GameObject as `PlayerMovement`, and that its Tilemap reference is assigned.

## Placement and teaching the player

Place the character on a clear, walkable spawn tile with enough nearby space to try moving. A short corridor with a visible turn or wall can show that the character moves through the level and is blocked by its boundaries. The prefab itself has no on-screen control instructions, so add a separate visual cue or tutorial prompt for WASD and Space if players need to discover those controls.


## Related code

- `Assets/src/TL6_Gavin/Assets/Scripts/PlayerMovement.cs` — keyboard/joystick input and Rigidbody movement.
- `Assets/src/TL6_Gavin/Assets/Scripts/LockCamera.cs` — keeps the camera rotation upright.
- `Assets/src/TL6_Gavin/Assets/Scripts/AudioManager.cs` — player and UI audio behavior.
- `Assets/src/TL6_Gavin/Assets/Scripts/PlayerManager.cs` — player state and the Tilemap reference required by `PlayerMovement`.
