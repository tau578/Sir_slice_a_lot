# Architecture

## Folders

```
Assets/_Project/
  Scripts/Core/    geometry and scoring: no scene, input or UI
  Scripts/Game/    input, pieces, the table of orders, texts
  Tests/EditMode/  tests for Core
  UI/              HudPanel and Theme, shared by the pages of Stage/UI
  Materials/       CutLine, the dashed line of the knife
  Plugins/WebGL/   Page.jslib: what the game tells the web page, see below
  Cheese/          the cheese shader and its two materials
  Audio/           the music and the downloaded sounds; Cut/ is what the game plays, made by Source~/Sounds.cs; what plays where: art/sound.md
  ClayTwins/       the clay shader, the model and the materials of the twins
  TwinsMotion/     the motion: the cutting, the hand, the poses, the clay words; its own assembly, see below
  ReferenceFrame/  the meshes of the shop and the square, and their recipe, see below
  Stage/           the whole game in the agreed look: Game.unity, its own assembly, UI, meshes and recipes, see below
  Stage/Editor/    ClaySculptor: models things from lumps of clay for the recipes in Source~, editor only
Assets/Settings/   URP settings from the Unity template
Assets/WebGLTemplates/  our web page for the HTML5 build, see below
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
| `Order` | The table of orders: who, what, shares, planned cuts, initial tilt |
| `KnifeInput` | Mouse: the right button rotates, the left one moves the knife. After a cut it waits for the button to be released. Takes every event of the mouse in order, not only where it is in each frame: at 30 frames per second a quick swipe is already inside the cheese in the frame after the press, and did not cut. For the same reason it sets `disableRedundantEventsMerging`, or the Input System joins the press with the movement after it; `InputSystem_Actions` is left over from the template and is not used |
| `CutLine` | The dashed knife trail: a `LineRenderer` with the `Dash.png` texture |
| `CheesePiece` | The mesh of a piece: rind and flesh are two materials. For cheese it also gives the shader the point inside the whole cheese, the depth under the rind and how open the point is to light |
| `Texts` | All wording in Russian and English; remembers the chosen language |

### Where to change the numbers

The shares and the cuts are in `Order`, the shapes in `CheeseShape.Default` and `ItemGenerator`. Timing and layout are in the code of `Day` and on "Stage" in `Game.unity`.

## How a cut works

1. On press, `SwipeBoard` stores a `Viewpoint` and builds a `Silhouette` of the whole item. The cheese and the camera do not move during a swipe.
2. `KnifeStroke` moves the knife in steps of 0.003 (about 5 pixels), so a fast swipe cannot jump over the cheese. Once the silhouette has been crossed, it returns a line with both ends outside.
3. `Carving` passes every piece to `SolidSlicer`, which splits the vertices into two sides by parity: a mesh edge crossed by the line joins different sides. The line does not have to be extended past the cheese, and the pieces are closed whatever its shape. A concave cheese can give more than two pieces. A part that the line does not touch, such as a letter of the title, goes to the side it lies on.
4. `FairShare.Assign` chooses the pieces. The rest count as crumbs.
5. `FairShare` computes the error, and `Day` shows it when the scales have stopped.

Precision: the line is laid onto the cheese mesh, so details smaller than its triangle (about 0.05) are lost. Shares are computed from the finished pieces, that is, from what is visible on screen. `LineRenderer` silently drops points closer together than about 0.003, so `CutLine` uses every third one.

## Limits of several cuts

- `Silhouette` is built once per swipe from the whole item, and `KnifeStroke` stops at the first silhouette it crosses. An item with a gap in its silhouette gives a cut that ends in the gap, if at least 2% is cut off by then. This is why the pirate ship is gone.
- `FairShare` gives one piece to one person. Two small pieces cannot make up one share.
- The shapes from `ImplicitMesher` have details no smaller than about 0.07, the cheese 0.055: thin parts come out thick and edges slightly jagged.

## The motion

The assembly `SliceALot.TwinsMotion` holds the motion of [animation.md](art/animation.md). It began as a test scene of order 1 with the twins, which is [deleted](#deleted-scenes). It takes the input, the cut line, the pieces and `Core` from the game.

| Component | Responsible for |
|---|---|
| `SwipeBoard` | The cheese: turning, marking the line, cutting the geometry the moment the line is ready. The old cheese stays on the screen until the knife is out, then `Step` opens it. `Place` takes the number of cuts and customers, and after a cut that is not the last the pieces open, close and keep a thin seam (`Closing`) |
| `SawCut` | Where the knife is at every moment of one cut, planned from the whole line. No scene, only numbers |
| `KnifeHand` | The knife from `SawCut` and the arm behind it: the glove round the handle, the wrist, the elbow |
| `Relief` | How far the rind is under any point of the line, so that the knife, the dashes and the gap lie on it |
| `Film` | Keys, easing, and the conversion from mock-up units to Unity: twice as large, z flipped |
| `TwinPoses`, `TwinPose`, `TwinPuppet` | What a twin does on a step, the pose as numbers, the pose on the model |
| `SirHand`, `ClaySausage` | Gloves, and bending arms, sleeves and cheese threads |
| `ClayLine`, `ClayLump`, `ClayButton`, `ClayPose` | Words made of clay lumps, one lump, the button, the pose of any of them on a step |

- The coordinates and frame numbers are the ones of the mock-ups, so a storyboard can be compared with the code.
- The shares cannot depend on the hand: `Carving.Cut` gets the marked line before `SawCut` exists.
- In the editor the frame in which the line is ready takes 50–80 ms, most of it `Carving.Cut`; `Relief` is about 17 ms of it. The frame in which the cheese opens takes about 30 ms. Not measured in a browser.

## The game scene

`Stage/Game.unity` is the whole game in the agreed look: the main menu, nine orders, the Moon, the receipt. It takes the cutting, the hand, the poses and the clay words from `SliceALot.TwinsMotion`, the rules from `Core` and the table of orders from `SliceALot.Game`. Its own assembly is `SliceALot.Stage`.

**The scene is edited by hand now.** The recipe that put it together took parts of it from the deleted test scenes, so it is gone too. The recipes of the meshes and the sounds stay and refill their files in place; the scene shows the change at once.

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

- **The sounds are cut by a third recipe,** `Audio/Source~/Sounds.cs`; the scene takes them from `Audio/Cut/`. `DaySounds.Heard` tells what has been played, for checks.
- **Two recipes, both replace what they make.** `Source~/Papers.cs` makes the receipt, the slips, the boards and the dawn sky. `Source~/Models.cs` sculpts the customers, the gifts and the kitchen scale into `Stage/Meshes/` (about 20 s, or one group with `Models.Only`).
- The letters and the lump of the buttons come from Blender: the command is at the top of `Source~/sculpt_letters.py`. The figures of the round one come from `Source~/sculpt_round.py` in the same way; his colours are written there and in `ItemPaint`, change both.
- Coordinates are the ones of the mock-ups; `Film.Place` converts them.
- The eyes, brows, mouths, hands and sleeves of every customer are the twins' ones, recoloured.
- The pupils and the holes of the buttons of the round one are separate objects: the mesh of the lump is too coarse for them. Each is a child of the piece that has its place.
- The weight: about 170,000 vertices in `Stage/Meshes/` for all groups together, of which one group is on the screen, and 9 MB in the repository. The figures of the round one add about 75,000 in twelve meshes; four figures on the screen are about 50,000. Not measured in a browser.
- The nugget has its own material, `StageGold.mat`: the same clay shader with `_Metal` at 1. Gold is mostly dark and bright reflections, so a plain highlight on yellow clay looked like plastic. `_Metal` is 0 everywhere else.
- In the editor the Moon is built in about 350 ms and the nugget in about 510 ms, the slowest but one. The round one takes about 740 ms (27,000 vertices) and 130 ms more for the colours; on that day the nugget took 655 ms. Not measured in a browser.
- For checks `Day.Where` tells the order, the part, the step and what the knife is doing.

## Running and checking

- To play: open `Stage/Game.unity` and press Play. The keys 1–9 jump to an order, 0 to the epilogue; they also skip the menu. To forget the best games, the palette and the sound in the editor: Edit → Clear All PlayerPrefs (it forgets the language too).
- A script that plays with a fixed frame time: set `Time.captureDeltaTime` to 1/60, then one step of the film is exactly five frames. Set it back to 0. Such a run goes faster or slower than real time, so the speed of the motion cannot be judged from it.
- Tests: Window → General → Test Runner → EditMode, or `unity command test run --mode editor` with the editor open. The command refuses to run if the scene has unsaved changes.
- In Play Mode the game writes one `[Playtest]` line per order (order, shape, shares, error, pieces, seconds until the last cut) and one at the end with all the errors.
- Checking with simulated mouse events while the editor is in the background: UI Toolkit ignores the mouse until the editor window has focus, so buttons seem dead while the knife works. After the editor has had focus and lost it, the Input System ignores the simulated mouse and keyboard as well: for the run, set `InputSystem.settings` in memory to `IgnoreFocus` and `AllDeviceInputAlwaysGoesToGameView`, then set it back. Press a button with a `NavigationSubmitEvent`.

## The HTML5 build

Made only when Sergei asks. It goes into `Build/FairShare/`, which is not in git.

- **What goes in:** one scene, `Stage/Game.unity`, the only one in the build list.
- **The page** is our own template, `Assets/WebGLTemplates/FairShare/`: the picture always 16:9 in the middle of the window, the [loading screen](art/main-menu.md#in-unity), no browser menu on the right button, because it rotates the cheese. On a dense display the canvas is drawn at 1440 lines at most.
- **`Plugins/WebGL/Page.jslib`** tells the page which language the player has chosen, for the words of the loading screen.
- **Settings:** Brotli without the fallback, so the server must send `Content-Encoding: br`; the canvas 960×540; no Unity splash screen; quality "PC", because "Mobile" has hard shadows and draws at 80% of the size.
- **Not in git:** the code optimisation "Runtime Speed" is kept in `Library/`. On another computer set it in the Build Profiles window, or the default "Build Times" is used.
- For itch.io the contents of the folder go into one ZIP with `index.html` at the top, `Build/fair-share-web.zip`, not in git either.
- The build of 2026-12-19 from the cleaned project: 6 minutes, 29 MB to download, no errors or warnings. The first one, the same day, took 13 minutes and had 31 MB. Of 33 MB unpacked, the meshes are 20.5: the letters 6.9, the figures of the round one 4.6.
- **Speed**, measured in Chrome on integrated graphics (Intel UHD), in the menu. The time grows with the number of pixels, so it goes to drawing, not to the scripts:

| Picture | First build | Now |
|---|---|---|
| 1563×879 | 64 ms, 16 frames per second | 32 ms, 31 |
| 1200×675, about the window on itch.io with the display at 125% | 45 ms, 22 | 22 ms, 45 |
| 800×450 | 26 ms, 39 | 14 ms, 70 |

- **What made it faster** (decision 95): the slope of the bumps in the clay and the cheese comes from the formula, `Cheese/Noise.hlsl`, instead of three more samples; four passes that no shader of ours reads are off in `PC_RPAsset` and `PC_Renderer`: ambient occlusion, the copies of the colour and the depth, HDR. The same frames were drawn with the old and the new shaders: on average 0.6–0.8 of 255 apart; the passes change no pixel.
- **What is left, if it has to be faster,** changes the picture. At 1600×900, of 33 ms: no soft shadows 4, no shadows at all 7, no smoothing of edges 7, smoothing 2x instead of 4x 3.

## The shop and the square

The meshes in `ReferenceFrame/Meshes/` began as a still scene for comparing with [the mock-up](art.md#the-frame-in-unity); the scene is [deleted](#deleted-scenes).

- The meshes are made by `Source~/ReferenceFrame.cs`. It repeats the mock-up's recipe: lumps with positions, sizes and colours. Lumps of one colour grow together, different colours are separate surfaces in one mesh.
- To refill the meshes whose names begin with "Counter", for example after a new colour: `unity command script run --file "Assets/_Project/ReferenceFrame/Source~/ReferenceFrame.cs" --entry ReferenceFrame.Only --args '["Counter"]' --timeout 120`. `Game.unity` shows it at once. **Do not run `ReferenceFrame.Build`:** it makes the deleted still scene again.
- All the clay is one material, `ReferenceClay.mat`, with `ClayTwins/ClayPart.shader`. The colour is in the vertices; in `Game.unity` `Recolour` changes it there for the other palettes.
- The soft dark corners are counted once, into the vertices, from the shop and the square only. The goods leave no mark there, so they can be replaced.
- `CounterShadow.shader` casts the shadow of the cheese only where it lands on the counter. The height and the far edge of the counter are numbers in `Stage/Materials/StageShadow.mat`.
- The weight: about 51,000 vertices: shop 30,000, goods 11,000, square 10,000.

## Deleted scenes

On 2026-12-19, when the first browser build was made, Sergei asked to remove the earlier scenes (decision 96). They are in the git history, the last commit with them is `56cccfc`:

| Scene | What it was |
|---|---|
| `Scenes/Prototype.unity` | One cut in grey, for the first playtest |
| `Scenes/Progression.unity` | The whole game in grey |
| `ClayTwins/ClayTwins.unity` | The prototype with the first clay twins |
| `TwinsMotion/TwinsMotion.unity` | Order 1 with the agreed motion |
| `ReferenceFrame/ReferenceFrame.unity` | The still frame to compare with the mock-up |
| `ClayTransition/ClayTransition.unity` | A draft of the transition between customers |

Their own scripts, materials and recipes went with them.
