# Architecture

## Folders

```
Assets/_Project/
  Scripts/Core/    geometry and scoring: no scene, input or UI
  Scripts/Game/    scene, input, scale, UI
  Tests/EditMode/  tests for Core
  UI/              Hud.uxml (layout), Hud.uss (look), HudPanel, Theme
  Scenes/          Prototype.unity
  Materials/       grey prototype materials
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
| `FairShare` | The order's error, using the formula from the brief |

Pieces stay closed solids, so they can be cut again.

## Game

| Component | Responsible for |
|---|---|
| `CuttingRound` | One attempt: inspection, cut, scale, result, new shape |
| `KnifeInput` | Mouse: the right button rotates, the left one moves the knife. Reads `Mouse.current`; `InputSystem_Actions` is left over from the template and is not used |
| `CutLine` | The dashed knife trail: a `LineRenderer` with the `Dash.png` texture |
| `CheesePiece` | The mesh of a piece: rind and flesh are two materials |
| `PanScale` | The swinging of the scale |
| `Hud` | Labels and buttons |
| `Texts` | All wording in Russian and English; remembers the chosen language |

## Scene

| Object | What is on it |
|---|---|
| "Game" | `CuttingRound`, `KnifeInput`: almost all settings are here |
| "Cheese Anchor" | An empty anchor: this is what rotates, and the cheese is created inside it |
| "Scale" | `PanScale`; the beam and pans are built from primitives |
| "Crumb Spot" | Where extra pieces fall |
| "Camera" | `CinemachineBrain`: the move takes 0.8 s. Change it together with `travelTime` on "Game", or the camera and the pieces will drift apart |
| "Camera: Inspect", "Camera: Weigh" | Cinemachine, FOV 35; switched by priority |
| "UI" | `UIDocument` and `Hud` |
| "Cut Line" | `CutLine` |

### Where to change the numbers

The shape, timing and scale values are saved in the scene: change them in the inspector on "Game" and "Scale". `CheeseShape.Default` is used only by tests and by a newly added component; it does not affect the game. So change the shape in two places at once: the scene and `Default`.

## How a cut works

1. On press, `CuttingRound` stores a `Viewpoint` and builds a `Silhouette`. The cheese and the camera do not move during a swipe.
2. `KnifeStroke` moves the knife in steps of 0.003 (about 5 pixels), so a fast swipe cannot jump over the cheese. Once the silhouette has been crossed, it returns a line with both ends outside.
3. `SolidSlicer` splits the vertices into two sides by parity: a mesh edge crossed by the line joins different sides. The line does not have to be extended past the cheese, and the pieces are closed whatever its shape. A concave cheese can give more than two pieces.
4. The two largest go to the pans; the rest count as crumbs.
5. `FairShare` computes the error, and `Hud` shows it after `weighTime`.

Precision: the line is laid onto the cheese mesh, so details smaller than its triangle (about 0.05) are lost. Shares are computed from the finished pieces, that is, from what is visible on screen. `LineRenderer` silently drops points closer together than about 0.003, so `CutLine` uses every third one.

## What only works for one cut in half

The code here will have to change when we get to several cuts and unequal shares. `SolidSlicer` and `FairShare` are already ready for that.

- The goal "equal shares for two" is the constant `Halves` in `CuttingRound`.
- After the first cut, `CuttingRound` turns the knife off and takes the pieces straight to the scale.
- A cut takes one solid. Cut several pieces one after another; if the line did not divide a piece, both lists come back empty.
- `Silhouette` is built only from the whole cheese, and `KnifeStroke` stops at the first silhouette it crosses.
- `PanScale` and `Hud` have exactly two places: left and right.
- `PanScale` tilts by the difference between the pieces, not by the distance from the goal: an exact 2:1 cut would look completely unbalanced.
- The pieces are not attached to "Cheese Anchor" and do not rotate with it.
- The task "Cut it in half" is written in `Texts`.

## Running and checking

- To play: open `Prototype.unity` and press Play.
- Tests: Window → General → Test Runner → EditMode, or `unity command test run --mode editor` with the editor open. The command refuses to run if the scene has unsaved changes.
- In Play Mode, each attempt writes a `[Playtest]` line to the console: attempt and shape numbers, shares, error, number of pieces, inspection time.
