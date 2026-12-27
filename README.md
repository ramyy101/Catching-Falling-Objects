# Catching the Falling Objects

A Unity 2022.3 3D arcade game. Move the white disk with WASD, the arrows or the left stick. Catch a ball for one point. The eighth miss ends the round. Use Escape or the pause button to pause and resume. The × returns to the start screen.

## Preview

Original gameplay footage. Visuals in the reconstructed project may differ.

<img src="docs/media/03-Score.png" width="860" alt="Score">

[Watch the demo](docs/media/Unity.mp4) · [Start](docs/media/01-Start.png) · [Catch](docs/media/02-Catch.png) · [GameOver](docs/media/04-GameOver.png)

## Project versions

The main branch builds a reconstructed arena in Unity 2022.3. For the recovered scenes and assets, use [recovery/unity-6](https://github.com/ramyy101/Catching-Falling-Objects/tree/recovery/unity-6) with Unity 6000.0.70f1. Follow the setup instructions on that branch. The automated checks exercise the C# logic for both versions. Scene rendering and physics still require Play mode.

## First run

Open this directory in Unity Hub with the built-in renderer. Accept the Input System restart and select Input System Package or Both under Player → Active Input Handling. On a clean interactive first open with an unsaved, unmodified empty project, the editor script imports the installed TMP Essentials package and generates the arena. If automatic setup is skipped, import TMP Essential Resources from Window → TextMeshPro and run **Arena → Create playable scenes**. The generator stops if Assets/Generated already exists. The editor builds the star field, UI sprite, ball prefab, floor and catcher, and registers Start and Game in Build Settings. Press Play in Start.

The playable scenes are generated locally. The reference screenshot informed the layout. Exact materials, movement speed and object sizes are reconstructed. Use a landscape game view.

Run `dotnet run --project Checks` for scoring, pause and loss-state checks without Unity. In Play mode also verify edge collisions, resume, restart and menu navigation.
