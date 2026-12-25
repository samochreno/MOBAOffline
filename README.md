# MOBA (offline prototype)

A top-down arena prototype with MOBA controls: click to move, aim abilities and blink through the map.

![Aiming and casting Flash](docs/media/flash.webp)

**Unity 2021.1.7f1 · C# · August 2021** · [Download for Windows](../../releases/tag/windows-build) · Next step: [MOBA multiplayer prototype](https://github.com/samochreno/MOBAMultiplayer)

## About

This is the first of two prototypes made within a few days. The goal was to get the feel of a MOBA champion right: right-click movement over a navigation mesh, a camera that follows or pans at the screen edge, and one ability, Flash, that can be cast in different ways.

| | |
|---|---|
| ![Arrow aim](docs/media/offline-original-data-retail-q-aim.jpg) | ![Range aim](docs/media/offline-original-data-retail-w-ring.jpg) |
| **Q** aims Flash with an arrow | **W** aims it inside a range ring |

## Controls

| Key | Action |
|---|---|
| Right click | Move |
| <kbd>Q</kbd> / <kbd>W</kbd> + left click | Aim and cast Flash |
| <kbd>E</kbd> / <kbd>R</kbd> | Cast Flash instantly |
| <kbd>Space</kbd> | Switch between following and free camera |

## Videos

GitHub can't play larger videos in the browser. Open one and choose **View raw** to download it.

| Video | Length | What it shows |
|---|---|---|
| [Gameplay](docs/videos/01-offline-gameplay.mp4) | 1:30 | Movement, all four ability slots and the free camera |
| [Unity editor tour](docs/videos/02-offline-editor.mp4) | 1:56 | The arena, navigation, champion and HUD |
| [Code tour](docs/videos/05-code-tour.mp4) | 3:08 | How the offline and multiplayer versions compare |

The game has no audio, so the videos are silent.

## Inside Unity

| | |
|---|---|
| ![Arena](docs/media/offline-editor-arena-native.jpg) | ![Animation blend](docs/media/offline-editor-blend-native.jpg) |
| The arena | Blending between idle and walking |
| ![Map sketch](docs/media/concepts/map-sketch.jpg) | ![Ability icons](docs/media/concepts/ability-sprites.png) |
| An early map sketch | Ability icons |

## Code worth a look

- [`Flash.cs`](Project/Assets/Scripts/Abilities/Flash.cs#L7-L61): caps the range, checks for walls and decides whether to keep walking.
- [`Abilities.cs`](Project/Assets/Scripts/Core/Abilities.cs#L129-L197): aiming with an arrow or a circle.
- [`PlayerController.cs`](Project/Assets/Scripts/Core/PlayerController.cs#L17-L57): click to move.

<details>
<summary><b>How it fits together</b></summary>

```mermaid
flowchart LR
    subgraph Original["Offline original · DemoScene"]
        OPlayer["Serialized player"] --> OGlobal["Global player references"]
        OGlobal --> OCam["Camera follow"]
        OGlobal --> OHUD["Ability HUD"]
    end

    subgraph Offline["Offline recovered · Scene"]
        OA["Arena, HUD and cameras"]
        ON["MLAPI manager configured, never started"]
        OP["Player prefab with NavMesh and FirstChamp"]
        ON -. "no startup spawn" .-> OP
        OA --> OC["Follow camera expects player instance"]
        OP -. "references are missing at stock startup" .-> OC
        OP --> OT["Flash and aiming canvases"]
    end
```

</details>

## Known limits

- The download is the original 2021 build, which has the champion in the scene.
- The `Scene` in this repository is a little newer. It shows the arena and HUD, but no champion appears when you press Play.
- The D and F slots are empty and raise an error when pressed.

## Open the project

1. Clone with [Git LFS](https://git-lfs.com) installed.
2. Open the `Project` folder in Unity **2021.1.7f1**.
3. Open `Assets/Scenes/Scene.unity`.

**Third-party assets:** Fantasy Chess RPG Character "Arthur", Fantasy Environments, MLAPI, TextMesh Pro.

<sub>Restored from a dated 2021 backup. See [project history](docs/HISTORY.md).</sub>
