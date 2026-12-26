# Catching the Falling Objects

A Unity 2022.3 3D arcade game. Move the white disk with WASD, the arrows or the left stick. Catch a ball for one point. The eighth miss ends the round. Use Escape or the pause button to pause and resume. The × returns to the start screen.

## First run

Open this directory in Unity Hub with the built-in renderer. Accept the Input System restart and select Input System Package or Both under Player → Active Input Handling. Import TMP Essential Resources in Window → TextMeshPro. From a fresh checkout run **Arena → Create playable scenes** once. The editor builds the star field, UI sprite, ball prefab, floor and catcher, and registers Start and Game in Build Settings. Press Play in Start.

The playable scenes are generated locally. The reference screenshot informed the layout. Exact materials, movement speed and object sizes are reconstructed. Use a landscape game view.

Run `dotnet run --project Checks` for scoring, pause and loss-state checks without Unity. In Play mode also verify edge collisions, resume, restart and menu navigation.
