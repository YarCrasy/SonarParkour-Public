# SonarParkour-Public

Public demo repository for **Sonar Parkour**, a Unity prototype where navigation is driven by sonar pulses.

## Overview

This project is a first-person parkour/time-trial demo built with Unity 6 (URP + Input System).  
The core loop is simple:

1. Start a run.
2. Use movement + jumping to reach the goal.
3. Trigger sonar pulses to reveal the environment.
4. Finish as fast as possible and beat your best time.

## Tech Stack

- Unity `6000.3.10f1`
- Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.3.0`)
- Input System (`com.unity.inputsystem` `1.18.0`)
- TextMesh Pro / UGUI
- C#

## Included Scenes

- `Assets/Scenes/MainMenuScene.unity`
- `Assets/Scenes/LoadingScene.unity`
- `Assets/Scenes/GameScene.unity`
- `Assets/Scenes/GameOverScene.unity`

Current flow: **Main Menu -> Loading -> Game -> Game Over/Results**.

## Quick Start

1. Clone this repository.
2. Open it from Unity Hub with **Unity 6000.3.10f1**.
3. Open `Assets/Scenes/MainMenuScene.unity`.
4. Press Play in the editor.
5. Click **Start**.

## Controls

### Keyboard + Mouse

- Move: `WASD` / Arrow Keys
- Look: Mouse
- Jump: `Space`
- Sprint: `Left Shift`
- Sonar pulse (Interact): `E`

### Gamepad

- Move: Left Stick
- Look: Right Stick
- Jump: South Button (`A` on Xbox layout)
- Sprint: Left Stick Press (`L3`)
- Sonar pulse (Interact): North Button (`Y` on Xbox layout)

### Mapped but currently unused in gameplay logic

- Attack: Left Mouse / West Button
- Crouch: `C` / East Button
- Previous/Next: `1` and `2` / D-Pad Left and Right

## Key Systems In This Repo

- Player movement and camera look
  - `Assets/Scripts/Gameplay/Player/PlayerMovement.cs`
  - `Assets/Scripts/Gameplay/Player/PlayerView.cs`
- Sonar pulse manager + emitter + custom sonar shader
  - `Assets/Scripts/Gameplay/Sonar/SonarManager.cs`
  - `Assets/Scripts/Gameplay/Sonar/SonarEmitter.cs`
  - `Assets/Shaders&Materials/Sonar/SonarObject.shader`
- Run timer and best-time persistence
  - `Assets/Scripts/Gameplay/RunTimerService.cs`
- Scene loading flow
  - `Assets/Scripts/ScenesManager.cs`
  - `Assets/Scripts/LoadingView.cs`
- Menu/UI behavior
  - `Assets/Scripts/MainMenuScripts/ButtonsBehaviour.cs`
  - `Assets/Scripts/MainMenuScripts/MainMenuSonar.cs`

## Extra Prefab Systems (Not Wired In Current Scene Flow)

- Procedural maze generator and modules
  - `Assets/Scripts/Gameplay/Maze/*`
- Obstacle prefabs/scripts (spin + pendulum)
  - `Assets/Scripts/Gameplay/Obstacles/*`

## Known Limitations (Public Demo Snapshot)

- The **Settings** button in the main menu is currently wired to `ToggleCredits()`.
- No audio clips (`.wav/.mp3/.ogg`) are currently included in this public snapshot, so music/SFX may be silent by default.
- Loading text animation currently uses Spanish strings (`"Cargando..."`).

## License

This project is released under the [MIT License](LICENSE).
