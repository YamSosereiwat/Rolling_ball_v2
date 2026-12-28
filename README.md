# Rolling Ball — CADT Final Project

Rolling Ball is a Unity 6 physics game. Guide a ball through a hazard course, use checkpoints, and reach the finish. The project includes English and Khmer menu and gameplay UI.

## Run the project

1. Open the repository in Unity Hub with **Unity 6000.3.8f1**.
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**. Select Play in the menu to load `Assets/Scenes/Map.unity`.
3. To create a player build, use Unity Build Profiles. `MainMenu` and `Map` are enabled in the build scene list.

## Controls

| Input | Action |
| --- | --- |
| W / Up Arrow | Move forward |
| S / Down Arrow | Move backward |
| A / Left Arrow | Turn left |
| D / Right Arrow | Turn right |
| Left Shift | Boost while moving |
| Space | Jump while grounded |
| Mouse | Use menu and in-game UI buttons |

## Architecture highlights

- **GameManager** tracks game state, lives, and time, and manages pause, results, and replay. Replay resets the player at runtime without editing a prefab or reloading the gameplay scene.
- **RespawnManager** handles hazards, checkpoints, and respawns. The runtime death-particle effect cleans itself up after playback.
- **GameUiOverlay** creates the gameplay HUD, pause panel, and result panel at runtime.
- **MainMenuLocalization** switches between English and Khmer, using Khmer sprite fallbacks and forced canvas/layout rebuilds where needed.

## Project layout

Main project folders currently include:

```text
Assets/
  Editor/
  Element/
    Dungeon Pack/
  Fonts/
  Resources/
  Scenes/
    MainMenu.unity
    Map.unity
  Scripts/
  Settings/
  Sound/
  TextMesh Pro/
  TutorialInfo/
  _Recovery/
```

The Dungeon Pack is located at `Assets/Element/Dungeon Pack/`. During asset moves, its `.meta` files retained their original GUIDs. Unity uses `.meta` GUIDs to keep serialized asset references intact, so use the Unity Editor to move assets and keep each `.meta` file with its asset. Khmer UI assets are loaded from `Assets/Resources/KhmerMenu/GameUiLabels/` and `Assets/Resources/KhmerOSbattambang SDF`; keep those resource paths intact unless updating their runtime references.

## Build and demo

The root `.gitignore` excludes Unity-generated folders, including `Library/`, `Temp/`, `Obj/`, `Logs/`, and `Builds/`. Keep build binaries out of Git and publish versioned builds on the [GitHub Releases page](https://github.com/YamSosereiwat/Rolling_ball_v2/releases).

- **Demo video:** [Watch the Rolling Ball demo](https://drive.google.com/file/d/1flV7vlXpUIi5adFZZ6yupG03_TQxATVA/view?usp=sharing)
- **Builds:** [GitHub Releases](https://github.com/YamSosereiwat/Rolling_ball_v2/releases)

## Team

- **Yam Sosereiwat** — UI and physics
- **Rith Vichet** — GameManager and logic
- **Ou Tharatheb** — Map and audio
