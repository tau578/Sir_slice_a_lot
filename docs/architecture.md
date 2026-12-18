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
| `Carving` | One item and all its pieces in the same coordinates: one line cuts them all. Counts the pieces without crumbs |
| `ItemKind`, `ItemGenerator` | Everything that is cut, by kind and number |
| `ImplicitMesher` | A closed mesh from a formula of the shape (marching tetrahedra) |
| `FairShare` | Who gets which piece, and the error, using the formula from the brief |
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
| `KnifeInput` | Mouse: the right button rotates, the left one moves the knife. After a cut it waits for the button to be released. Reads `Mouse.current`; `InputSystem_Actions` is left over from the template and is not used |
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
3. `Carving` passes every piece to `SolidSlicer`, which splits the vertices into two sides by parity: a mesh edge crossed by the line joins different sides. The line does not have to be extended past the cheese, and the pieces are closed whatever its shape. A concave cheese can give more than two pieces.
4. `Prototype`: the two largest go to the pans. `Progression`: `FairShare.Assign` chooses the pieces. The rest count as crumbs.
5. `FairShare` computes the error, and the labels show it after `weighTime`.

Precision: the line is laid onto the cheese mesh, so details smaller than its triangle (about 0.05) are lost. Shares are computed from the finished pieces, that is, from what is visible on screen. `LineRenderer` silently drops points closer together than about 0.003, so `CutLine` uses every third one.

## Limits of several cuts

- `PanScale` tilts by the difference between the pieces, not by the distance from the goal: an exact 2:1 cut would look completely unbalanced. So only 1:1 orders use it; the others use `KitchenScale`, which shows the distance from the goal.
- `Silhouette` is built once per swipe from the whole item, and `KnifeStroke` stops at the first silhouette it crosses. An item with a gap in its silhouette gives a cut that ends in the gap, if at least 2% is cut off by then. This is why the pirate ship is gone.
- The pieces are children of "Cheese Anchor" only until the last cut; then `Carry` moves them.
- `FairShare` gives one piece to one person. Two small pieces cannot make up one share.
- The shapes from `ImplicitMesher` have details no smaller than about 0.07, the cheese 0.055: thin parts come out thick and edges slightly jagged.

## Running and checking

- To play: open `Progression.unity` (the whole game) or `Prototype.unity` (one cut) and press Play. In `Progression` the keys 1–9 and 0 jump to an order; `firstOrder` on "Game" sets the one to start with.
- Tests: Window → General → Test Runner → EditMode, or `unity command test run --mode editor` with the editor open. The command refuses to run if the scene has unsaved changes.
- In Play Mode, each attempt writes a `[Playtest]` line to the console: attempt and shape numbers, shares, error, number of pieces, inspection time.
- `Progression` writes one `[Playtest]` line per order (order, shape, shares, error, pieces, seconds until the last cut) and one at the end with all the errors.
- Checking with simulated mouse events while the editor is in the background: UI Toolkit ignores the mouse until the editor window has focus, so buttons seem dead while the knife works. After the editor has had focus and lost it, the Input System ignores the simulated mouse and keyboard as well: for the run, set `InputSystem.settings` in memory to `IgnoreFocus` and `AllDeviceInputAlwaysGoesToGameView`, then set it back. Press a button with a `NavigationSubmitEvent`.
