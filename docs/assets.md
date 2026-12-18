# Asset register

The row is added in the same change as the file itself. An asset without a licence does not go into the project.

| Asset | Path | Source or tool | Licence | What we changed | Suitable for other projects |
|---|---|---|---|---|---|
| Dash of the knife trail | `Assets/_Project/Materials/Dash.png` | Made by a script: a white 64×4 strip, 60% opaque | Our own | — | no |
| Twin, the first customer | `Assets/_Project/ClayTwins/SM_Twin.fbx` | Modelled from code in Blender: `ClayTwins/Source~/sculpt_twin.py` | Our own | — | not decided |
| Parts for the motion test: the twin's torso, hands, mouths and eyelids, the Sir's gloves, knife, clay scale | `Assets/_Project/TwinsMotion/SM_TwinsMotion.fbx` | Modelled from code in Blender: `TwinsMotion/Source~/sculpt_motion.py` | Our own | — | not decided |
| Shop, goods, town square and stand-ins of the reference frame | `Assets/_Project/ReferenceFrame/Meshes/` | Modelled from code in the editor: `ReferenceFrame/Source~/ReferenceFrame.cs` | Our own | — | not decided |
| Customers of orders 2–10, their gifts, the kitchen scale: first drafts | `Assets/_Project/Stage/Meshes/` | Modelled from code in the editor: `Stage/Source~/Models.cs`, recoloured twin parts: `Stage/Source~/Game.cs` | Our own | — | not decided |

There are no third-party assets yet: the cheese and the scale are built from code and Unity primitives.

## Shared library

Assets for different projects are in `C:\Dev\asset_library`; the catalogue and rules are in its `README.md`. Copy what is needed into the game and add a row here: the project must open without the library. If the last column says "yes", add the asset to the library too once it has been checked in the game.
