# Catching Falling Objects

Move the plate under falling balls. Each catch adds one point and removes one outstanding miss, down to zero. Eight outstanding misses end the round.

## Run in Unity

Open this directory through Unity Hub with Unity 6000.0.70f1. Allow Package Manager to restore the locked dependencies. Open `Assets/Scenes/SampleScene.unity` and press Play. The Player action map supplies movement. Pause and resume reload the gameplay scene and carry over the score. The exit button returns to the menu.

Keep the enabled build scenes in this order. The scripts use numeric indices.

| Index | Scene |
| --- | --- |
| 0 | SampleScene |
| 1 | menu |
| 2 | resumescene |
| 3 | gameOver |

## Verification

Run `dotnet run --project Checks` with .NET 8 for isolated scoring, missed-ball and navigation tests. These use substitutes for Unity events. In Play Mode, check that one player remains, that the first catch registers once, and that the next balls still spawn after five seconds. Check movement, sound, UI scaling, pause and resume, then miss eight balls and restart.

## Source notes

The source uses the original scenes, packages and project settings. The game-over sound and its scene object were recovered from the Windows build. The duplicate score manager on the player was removed. The spawn template stays inactive and spawned colliders are enabled. The falling force script file now matches its class name. Unity cloud identifiers and unused tutorial and TMP example content were omitted. Check redistribution rights for bundled media before publishing.
