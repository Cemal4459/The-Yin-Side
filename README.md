# The Yin-Side

**3rd place at YıldızJam 2026** · Four teammates · 48 hours · Unity 6000.3.10f1 · C#

[Play on Windows](https://cemalyldz.itch.io/theyin-side)

Two spirits move independently. To cross a narrow tunnel, bring them together and roll through as a single ball. The challenge is finding enough room to split again.

![Light and shadow on separate platforms](docs/gameplay.jpg)

## My contribution

I helped design the game, built the Unity project and programmed the two characters and their Fusion mechanic.

## How Fusion works

1. [FusionManager](Assets/Cemal/Scripts/FusionManager.cs) checks the distance between the spirits. If they are close enough, it places the ball halfway between them and disables both characters.
2. [FusionBallController](Assets/Cemal/Scripts/FusionBallController.cs) reads horizontal input in `Update` and applies velocity in `FixedUpdate`, preserving vertical motion.
3. Before restoring the characters, `DeFuse` checks the space above the ball with `Physics2D.OverlapBox`. A low ceiling keeps the spirits fused.

## Controls

| Input | Action |
| --- | --- |
| WASD / Arrow keys | Move the two spirits independently |
| Q, E, F | Interact as the white spirit |
| Numpad 1, 2, 3 | Interact as the black spirit |
| Yin-yang icon | Merge or separate after unlocking Fusion in level 3 |

## Run the Unity project

1. Clone this repository and open the folder containing `Assets`, `Packages` and `ProjectSettings` in Unity Hub.
2. Use **Unity 6000.3.10f1** and wait for the packages to load.
3. Open [MainMenu](Assets/Cemal/Scenes/MainMenu.unity) and press Play.

Open [MainScene](Assets/Cemal/Scenes/MainScene.unity) to inspect the puzzles and Fusion setup.
