# Architecture

## Folders

```
Assets/_Project/
  Scripts/Core/    geometry and scoring: no scene, input or UI
  Scripts/Game/    scene, input, scale, UI
  Tests/EditMode/  tests for Core
  UI/              Hud and Progression: .uxml is the layout, .uss the look; HudPanel, Theme
  Scenes/          Prototype.unity (one cut), Progression.unity (the whole game)
  Materials/       grey prototype materials
  Prefabs/          KitchenScale, built from primitives
  Cheese/          the cheese shader and its two materials, used by every scene
  Audio/           the music and the downloaded sounds; Cut/ is what the game plays, made by Source~/Sounds.cs; what plays where: art/sound.md
  TwinsMotion/     a test of the agreed motion: TwinsMotion.unity and its own assembly, see below
  ReferenceFrame/  the base of the reference frame: a still scene, its meshes and the recipe, see below
  Stage/           the whole game in the agreed look: Game.unity, its own assembly, UI, meshes and recipes, see below
  Stage/Editor/    ClaySculptor: models things from lumps of clay for the recipes in Source~, editor only
Assets/Settings/   URP settings from the Unity template
docs/              the wiki
```

`Game` depends on `Core`, never the other way round. The `.asmdef` files enforce this.

## Core

| File | Responsible for |
|---|---|
| `Solid` | A closed solid with shared vertices: volume, centre of mass, splitting into connected parts |
| `SolidSlicer` | Cutting along the view by a line, closing the cut, the list of pieces |
| `CutSurface`, `CapRefiner` | The curved surface of the cut and the points inside it |
| `Viewpoint` | The player's eye: conversion between the solid and the view plane |
| `Silhouette` | A fast check of whether a view point falls on the solid |
| `KnifeStroke` | The knife trail: tail, smoothing, the moment of the cut |
| `PolygonTriangulator` | Filling the cut: several outlines, holes |
| `CheeseGenerator`, `CheeseShape` | Shape by number: the same number always gives the same cheese |
| `CheeseBody` | The formula of one cheese: wheel, sliced sides, eyes. All its pieces keep it, so any point of a cut knows how deep under the rind it lies |
| `IRind` | What the rind asks of a body: how deep a point lies. `CheeseBody` and the letters of the title have it |
| `TitleWord`, `TitleGlyphs` | The title of the game as letters of cheese: a solid of several loose parts, and a box round it for the knife. The outlines of the letters are data, made from Rubik Black by a script |
| `Carving` | One item and all its pieces in the same coordinates: one line cuts them all. Counts the pieces without crumbs |
| `ItemKind`, `ItemGenerator` | Everything that is cut, by kind and number |
| `RoundOne` | The customer of order 7 as one lump, which parts of him are next to a point, for the colours, and where his eyes and the holes of his buttons are |
| `ImplicitMesher` | A closed mesh from a formula of the shape (marching tetrahedra) |
| `FairShare` | Who gets which piece, the error, using the formula from the brief, and the accuracy the player sees. `SortEqualShares`: people owed the same get their pieces from left to right |
| `Points` | The points for an error, see [leaderboard.md](art/leaderboard.md#points) |
| `BestGames` | The five best games with their dates, and how they are written into one line of text |
| `ErrorStep` | Which step of the [customers' lines](art/verdicts.md) an error belongs to |
| `Dial` | The angle of the needle on a kitchen scale |

Pieces stay closed solids, so they can be cut again.

## Game

| Component | Responsible for |
|---|---|
| `CuttingBoard` | The item in front of the player: rotation, the knife, several cuts, the seams, whether the cutting is over. Used by both scenes |
| `CuttingRound` | `Prototype` only: one attempt, the scale, the result, a new shape |
| `Progression` | `Progression` only: the orders in a row, weighing, the epilogue, the list of errors, the number keys |
| `Order` | The table of orders: who, what, shares, planned cuts, initial tilt |
| `Carry`, `Tween` | Moving a piece to its place |
| `KnifeInput` | Mouse: the right button rotates, the left one moves the knife. After a cut it waits for the button to be released. Takes every event of the mouse in order, not only where it is in each frame: at 30 frames per second a quick swipe is already inside the cheese in the frame after the press, and did not cut; `InputSystem_Actions` is left over from the template and is not used |
| `CutLine` | The dashed knife trail: a `LineRenderer` with the `Dash.png` texture |
| `CheesePiece` | The mesh of a piece: rind and flesh are two materials. For cheese it also gives the shader the point inside the whole cheese, the depth under the rind and how open the point is to light |
| `PanScale`, `KitchenScale` | The two pans, and a dial for one customer |
| `Swing` | The damped swing of both |
| `Hud`, `ProgressionHud` | Labels and buttons of each scene |
| `ShareTag` | What one label says: who, received, owed |
| `Texts` | All wording in Russian and English; remembers the chosen language |

## Scene

| Object | What is on it |
|---|---|
| "Game" | `CuttingBoard`, `KnifeInput` and the flow (`CuttingRound` or `Progression`): almost all settings are here |
| "Cheese Anchor" | An empty anchor: this is what rotates, and the cheese is created inside it |
| "Scale" | `PanScale`; the beam and pans are built from primitives |
| "Crumb Spot" | Where extra pieces fall |
| "Camera" | `CinemachineBrain`: the move takes 0.8 s. Change it together with `travelTime` on "Game", or the camera and the pieces will drift apart |
| "Camera: Inspect", "Camera: Weigh" | Cinemachine, FOV 35; switched by priority |
| "Row", "Camera: Row" | Only in `Progression`: the middle of the row of kitchen scales and the camera for it. `Progression` creates the scales from the prefab for each order |
| "UI" | `UIDocument` and `Hud` or `ProgressionHud` |
| "Cut Line" | `CutLine` |

### Where to change the numbers

The shape, timing and scale values are saved in the scene: change them in the inspector on "Game" and "Scale". `CheeseShape.Default` is used only by tests and by a newly added component; it does not affect the game. So change the shape in three places at once: `Prototype.unity`, `ClayTwins.unity` and `Default`.

`Progression` takes nothing from that: its crooked cheese is `CheeseShape.Default`, the other items are in `ItemGenerator`, and the shares and cuts are in `Order`. Its timing and layout are on "Game".

## How a cut works

1. On press, `CuttingBoard` stores a `Viewpoint` and builds a `Silhouette` of the whole item. The cheese and the camera do not move during a swipe.
2. `KnifeStroke` moves the knife in steps of 0.003 (about 5 pixels), so a fast swipe cannot jump over the cheese. Once the silhouette has been crossed, it returns a line with both ends outside.
3. `Carving` passes every piece to `SolidSlicer`, which splits the vertices into two sides by parity: a mesh edge crossed by the line joins different sides. The line does not have to be extended past the cheese, and the pieces are closed whatever its shape. A concave cheese can give more than two pieces. A part that the line does not touch, such as a letter of the title, goes to the side it lies on.
4. `Prototype`: the two largest go to the pans. `Progression`: `FairShare.Assign` chooses the pieces. The rest count as crumbs.
5. `FairShare` computes the error, and the labels show it after `weighTime`.

Precision: the line is laid onto the cheese mesh, so details smaller than its triangle (about 0.05) are lost. Shares are computed from the finished pieces, that is, from what is visible on screen. `LineRenderer` silently drops points closer together than about 0.003, so `CutLine` uses every third one.

## Limits of several cuts

- `PanScale` tilts by the difference between the pieces, not by the distance from the goal: an exact 2:1 cut would look completely unbalanced. So in `Progression` only 1:1 orders use it; the others use `KitchenScale`, which shows the distance from the goal. `Game.unity` has only kitchen scales.
- `Silhouette` is built once per swipe from the whole item, and `KnifeStroke` stops at the first silhouette it crosses. An item with a gap in its silhouette gives a cut that ends in the gap, if at least 2% is cut off by then. This is why the pirate ship is gone.
- The pieces are children of "Cheese Anchor" only until the last cut; then `Carry` moves them.
- `FairShare` gives one piece to one person. Two small pieces cannot make up one share.
- The shapes from `ImplicitMesher` have details no smaller than about 0.07, the cheese 0.055: thin parts come out thick and edges slightly jagged.

## The test scene of the motion

`TwinsMotion/TwinsMotion.unity` is order 1 with the motion of [animation.md](art/animation.md). It is a test: `Prototype` and `Progression` do not use it. The assembly `SliceALot.TwinsMotion` takes the input, the cut line, the pieces and `Core` from the game.

| Component | Responsible for |
|---|---|
| `TwinsOrder` | The only clock, 12 steps per second, and the order of events: from the falling cheese to "next". `Show` poses everything on a step, the cut pieces too; `ShowSmooth` moves the whole cheese and the hand that saws it on every frame |
| `SwipeBoard` | The cheese: turning, marking the line with the rules of the prototype, cutting the geometry the moment the line is ready. The old cheese stays on the screen until the knife is out, then `Step` opens it. It can also make several cuts with the rules of `CuttingBoard`: `Place` takes the number of cuts and customers, and after a cut that is not the last the pieces open, close and keep a thin seam (`Closing`) |
| `SawCut` | Where the knife is at every moment of one cut, planned from the whole line. No scene, only numbers |
| `KnifeHand` | The knife from `SawCut` and the arm behind it: the glove round the handle, the wrist, the elbow |
| `Relief` | How far the rind is under any point of the line, so that the knife, the dashes and the gap lie on it |
| `Film` | Keys, easing, and the conversion from mock-up units to Unity: twice as large, z flipped |
| `TwinPoses`, `TwinPose`, `TwinPuppet` | What a twin does on a step, the pose as numbers, the pose on the model |
| `SirHand`, `ClayScale`, `ClaySausage` | Gloves, scale, and bending arms, sleeves and cheese threads |
| `ClayLine`, `ClayLump`, `ClayButton`, `ClayDash`, `ClayPose` | Words made of clay lumps, one lump, the button, the dash of a planned cut, the pose of any of them on a step |
| `Lettering` | Which of these words stand on the counter in this scene |

- The coordinates and frame numbers are the ones of the mock-ups, so a storyboard can be compared with the code.
- The scene is built by `TwinsMotion.Build` from `Source~/TwinsMotion.cs`, the command is at the top of the file. Manual changes to the scene are lost.
- The limits of the three reactions are fields on "Stage".
- The shares cannot depend on the hand: `Carving.Cut` gets the marked line before `SawCut` exists.
- In the editor the frame in which the line is ready takes 50–80 ms, most of it `Carving.Cut`, which the prototype has too; `Relief` is about 17 ms of it. The frame in which the cheese opens takes about 30 ms. Not measured in a browser.

## The game scene

`Stage/Game.unity` is the whole game in the agreed look: the main menu, nine orders, the Moon, the receipt. It takes the cutting, the hand, the poses and the clay words from `SliceALot.TwinsMotion`, the rules from `Core` and the table of orders from `SliceALot.Game`. Its own assembly is `SliceALot.Stage`. `Prototype` and `Progression` do not use it.

| Component | Responsible for |
|---|---|
| `Day` | The clock of the orders, 12 steps per second, and the order of events: landing, inspection, weighing, leaving, the Moon, the receipt. All the motion of the pieces and scales. It opens `MainMenu` and waits for it |
| `MainMenu` | The title, the twins behind it, the first cut, the halves, the Wall of Fame. Its own clock at the same speed; it borrows the board with the knife and the twins from the orders |
| `MenuText`, `FinalScreen` | The words of the menu and the board (`UI/Menu.uxml`), of the receipt, the credits and the small board (`UI/Final.uxml`) |
| `ClayPaper` | A sheet or a board in the scene together with the letters on it |
| `Records`, `SoundSwitch`, `Palette` | What the browser remembers: the best games, the sound, the palette. `Palette` also holds the colours of all four |
| `Recolour` | Puts the palette on the shop, the twins and the sleeves, in copies of the meshes. It reads their vertices, so `SM_Twin.fbx` and `SM_TwinsMotion.fbx` are imported readable |
| `DawnSky` | The striped sky of the menu, which turns into the morning |
| `SoundIcon`, `PaletteIcon`, `DottedLine`, `Rows` | Two icons and a line drawn by code, the lines of the tables |
| `CounterShadow` | The shadow of a whole cheese on the counter |
| `CustomerGroup`, `Customer` | Who comes with an order. A customer has two places, at the item and behind the scale, a size, a neck and a stance for the hands that do not reach the counter; the pose itself is put on by `TwinPuppet` |
| `Stances` | The idle poses of the back row: hands on hips, crossed arms |
| `ClayDial` | A kitchen scale: the body, the plate that sinks, the needle |
| `ClayKnife` | A cut left: the small knife after the task and the dent it leaves. See [art/hints-and-cuts.md](art/hints-and-cuts.md#in-unity) |
| `RoundFigure` | What a piece of the round one grows into on the scale: one of five bodies and one of six heads. `Day` chooses them by the shares |
| `CounterText` | All the words on the counter, the result label in the centre and the points on the price tag, from `UI/Counter.uxml`; the colours and sizes are in `UI/Counter.uss`. The buttons have a fixed size, because a button does not measure the letters inside it |
| `ClayType`, `ClayLumpButton` | The big words, the buttons, the knives, the mice and the price tag as clay meshes: a mesh from `SM_Letters.fbx` or `SM_Hints.fbx` where the page has a letter, a button or a `thing`, the colour, thickness and focus string of a button. See [art/clay-lettering.md](art/clay-lettering.md#in-unity) |
| `DaySounds` | Everything that can be heard: the music and its level, twelve voices for short sounds, the whistle of the scale. `Day` tells it what happens. The clips and the main volumes are on "Stage" |
| `Shelves` | The gifts of the customers who have left; the garlic and sausages that hide the six kings |
| `TimeOfDay` | Morning, day, evening, night: the light, the sky and copies of the materials, so that the assets do not change |
| `ItemPaint` | The colours of everything that is not cheese, into the vertices. The same point of an item has the same colour in every piece |

- **The sounds are cut by a third recipe,** `Audio/Source~/Sounds.cs`; `Game.cs` takes them from `Audio/Cut/`. `DaySounds.Heard` tells what has been played, for checks.
- **Three recipes, all replace what they make.** `Source~/Papers.cs` makes the receipt, the slips, the boards and the dawn sky. `Source~/Models.cs` sculpts the customers, the gifts and the kitchen scale into `Stage/Meshes/` (about 20 s, or one group with `Models.Only`). `Source~/Game.cs` builds the scene from `TwinsMotion.unity`, `ReferenceFrame.unity` and those meshes. So run the recipes of those two scenes first if they change, then `Game.Build`. The commands are at the top of the files.
- The letters and the lump of the buttons come from Blender: the command is at the top of `Source~/sculpt_letters.py`. Run `Game.Build` after it. The figures of the round one come from `Source~/sculpt_round.py` in the same way; his colours are written there and in `ItemPaint`, change both.
- Coordinates are the ones of the mock-ups; `Film.Place` converts them.
- The eyes, brows, mouths, hands and sleeves of every customer are the twins' ones, recoloured. `Game.cs` says where they sit on each head.
- The pupils and the holes of the buttons of the round one are separate objects: the mesh of the lump is too coarse for them. Each is a child of the piece that has its place.
- The weight: about 170,000 vertices in `Stage/Meshes/` for all groups together, of which one group is on the screen, and 9 MB in the repository. The figures of the round one add about 75,000 in twelve meshes; four figures on the screen are about 50,000. Not measured in a browser.
- The nugget has its own material, `StageGold.mat`: the same clay shader with `_Metal` at 1. Gold is mostly dark and bright reflections, so a plain highlight on yellow clay looked like plastic. `_Metal` is 0 everywhere else.
- In the editor the Moon is built in about 350 ms and the nugget in about 510 ms, the slowest but one. The round one takes about 740 ms (27,000 vertices) and 130 ms more for the colours; on that day the nugget took 655 ms. Not measured in a browser.
- For checks `Day.Where` tells the order, the part, the step and what the knife is doing.

## Running and checking

- To play: open `Progression.unity` (the whole game) or `Prototype.unity` (one cut) and press Play. In `Progression` the keys 1–9 jump to an order, 0 to the epilogue; `firstOrder` on "Game" sets the one to start with.
- To play in the agreed look: open `Stage/Game.unity` and press Play. The keys are the same as in `Progression` and also skip the menu. To forget the best games, the palette and the sound in the editor: Edit → Clear All PlayerPrefs (it forgets the language too).
- To try the agreed motion: open `TwinsMotion/TwinsMotion.unity` and press Play.
- A script that plays with a fixed frame time: set `Time.captureDeltaTime` to 1/60, then one step of the film is exactly five frames. Set it back to 0. Such a run goes faster or slower than real time, so the speed of the motion cannot be judged from it.
- Tests: Window → General → Test Runner → EditMode, or `unity command test run --mode editor` with the editor open. The command refuses to run if the scene has unsaved changes.
- In Play Mode, each attempt writes a `[Playtest]` line to the console: attempt and shape numbers, shares, error, number of pieces, inspection time.
- `Progression` and `Game` write one `[Playtest]` line per order (order, shape, shares, error, pieces, seconds until the last cut) and one at the end with all the errors.
- Checking with simulated mouse events while the editor is in the background: UI Toolkit ignores the mouse until the editor window has focus, so buttons seem dead while the knife works. After the editor has had focus and lost it, the Input System ignores the simulated mouse and keyboard as well: for the run, set `InputSystem.settings` in memory to `IgnoreFocus` and `AllDeviceInputAlwaysGoesToGameView`, then set it back. Press a button with a `NavigationSubmitEvent`.

## The HTML5 build

Made only when Sergei asks. It goes into `Build/FairShare/`, which is not in git.

- **What goes in:** one scene, `Stage/Game.unity`, the only one in the build list.
- **The page** is our own template, `Assets/WebGLTemplates/FairShare/`: the picture always 16:9 in the middle of the window, the [loading screen](art/main-menu.md#in-unity), no browser menu on the right button, because it rotates the cheese. On a dense display the canvas is drawn at 1440 lines at most.
- **`Plugins/WebGL/Page.jslib`** tells the page which language the player has chosen, for the words of the loading screen.
- **Settings:** Brotli without the fallback, so the server must send `Content-Encoding: br`; the canvas 960×540; no Unity splash screen; quality "PC", because "Mobile" has hard shadows and draws at 80% of the size.
- **Not in git:** the code optimisation "Runtime Speed" is kept in `Library/`. On another computer set it in the Build Profiles window, or the default "Build Times" is used.
- The first build, 2026-12-19: 13 minutes, 31 MB to download, no errors or warnings. Of 33 MB unpacked, the meshes are 20.5: the letters 6.9, the figures of the round one 4.6.
- **Speed**, measured in Chrome on integrated graphics (Intel UHD), in the menu. The time grows with the number of pixels, so it goes to drawing, not to the scripts:

| Picture | First build | Now |
|---|---|---|
| 1563×879 | 64 ms, 16 frames per second | 32 ms, 31 |
| 1200×675, about the window on itch.io with the display at 125% | 45 ms, 22 | 22 ms, 45 |
| 800×450 | 26 ms, 39 | 14 ms, 70 |

- **What made it faster** (decision 95): the slope of the bumps in the clay and the cheese comes from the formula, `Cheese/Noise.hlsl`, instead of three more samples; four passes that no shader of ours reads are off in `PC_RPAsset` and `PC_Renderer`: ambient occlusion, the copies of the colour and the depth, HDR. The same frames were drawn with the old and the new shaders: on average 0.6–0.8 of 255 apart; the passes change no pixel.
- **What is left, if it has to be faster,** changes the picture. At 1600×900, of 33 ms: no soft shadows 4, no shadows at all 7, no smoothing of edges 7, smoothing 2x instead of 4x 3.

## The scene of the reference frame

`ReferenceFrame/ReferenceFrame.unity` is a still picture for comparing with [the mock-up](art.md#the-frame-in-unity). No scripts run in it and the game does not use the scene itself; `Game.unity` takes its shop, square and goods.

- The scene is made by `Source~/ReferenceFrame.cs`. It repeats the mock-up's recipe: lumps with positions, sizes and colours. Lumps of one colour grow together, different colours are separate surfaces in one mesh.
- To rebuild: `unity command script run --file "Assets/_Project/ReferenceFrame/Source~/ReferenceFrame.cs" --entry ReferenceFrame.Build --timeout 120`. **It replaces everything in the scene**, so change the recipe, not the scene. `ReferenceFrame.Only` with the start of a name (`--args '["Counter"]'`) refills only those meshes and leaves the scene alone: enough for a new colour, and `Game.unity` shows it at once. `ReferenceFrame.Shoot` takes a picture; right after a shader change the first one may come out without the cheese, take it again.
- All the clay is one material, `ReferenceClay.mat`, with `ClayTwins/ClayPart.shader`. The colour is in the vertices; in `Game.unity` `Recolour` changes it there for the other palettes.
- The soft dark corners are counted once, into the vertices, from the shop and the square only. Stand-ins and goods leave no mark there, so they can be replaced.
- `CounterShadow.shader` casts the shadow of the cheese only where it lands on the counter. The height and the far edge of the counter are numbers in `CheeseShadow.mat`.
- The weight: about 83,000 vertices, over the limit of 60,000 in [asset-production.md](art/asset-production.md#target-weight): shop 30,000, cheese 18,000, stand-ins 14,000, goods 11,000, square 10,000. The meshes take 9 MB in the repository as text.
