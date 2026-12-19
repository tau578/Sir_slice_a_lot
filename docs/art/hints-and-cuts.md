# Mouse hints and the cuts left

**Status: agreed from mock-ups and built into `Game.unity` (Sergei, 2026-12-19), see [In Unity](#in-unity). Sergei has not seen it in the game yet.** The knives and the mice answer remarks 9 and 10 of [playtest 2](../playtests.md#playtest-2-of-the-whole-game-2026-12-19): there the hints were plain words, and one dash after "Equal shares for two" looked like an exclamation mark.

All sizes are for 1920 x 1080.

## The cuts left: knives

Agreed (Sergei, 2026-12-19): [Russian](cuts-1-knives.jpg), [English](cuts-1-knives-en.jpg). After the task stands one small knife, the Sir's own, for each cut still to be made.

| Moment | What is seen |
|---|---|
| A new task | 1 to 3 knives |
| After a cut | The last knife is gone, its dent stays in the wood. So both the cuts left and the planned number can be seen, and not by colour alone |
| "Не всем хватило" / "Not enough for everyone" | The dents are gone with the old task, one new knife |
| Order 7 | Three knives, and "Три разреза, четыре куска" / "Three cuts, four pieces" below the task |

- A knife is 132 high and stands upright, leaning a little, 58 from the next one and 26 from the task. The task and the knives are centred together.
- All the tasks and "Not enough for everyone" fit in both languages, measured in Rubik Black in a browser, with at most 1050 for the line and its knives. The smallest is "Порежьте меня на четверых." with three knives, at size 51; below 45 the letters [would be flat](clay-lettering.md#the-same-in-all-three).
- **[proposal]** The motion: the knife comes from the viewer and is pressed in, 3 frames. When the big knife is out, the small one is pulled off towards the viewer and up, 4 frames, and the dent shows from the second one. When the task is squashed, the dents close from the sides in 3 frames.
- **[proposal]** In the orders with unequal shares, the lion and the robbers, the knives are 0.8 of their size and 8 lower. At full size they covered "1/3" and "1/6".

Not taken, [all four side by side](cuts-5-compare.jpg):

| Variant | Why not recommended |
|---|---|
| [Knives on the cutting board](cuts-2-board.jpg) | Small, and in the shadow of the cheese |
| [A slip with a number](cuts-3-slip.jpg), "2 разреза" | The clearest, but looks like the bit of receipt with the points and repeats the hint of order 7 |
| [A sausage with dashed marks](cuts-4-sausage.jpg), cut piece by piece | Two crossing cuts give four pieces, the sausage would show three |

## The mouse hints

[Order 1 in both languages](hints-1-order.jpg). That they are mouse icons with words was decided before; Sergei saw this drawing and asked for no changes.

- A clay mouse 66 x 92. The button to press is red and pressed in. Next to it is the movement: the dashed line of the knife, or a turning arrow. Below it is the word in clay letters, size 34 (flat and 38 until [decision 90](../decisions.md), [picture](ui-clay-7-small-unity.jpg)): "Режьте" / "Cut", "Вращайте" / "Turn".
- They stand at the ends of the counter, the middles of the words at 345 and 1574, inside the middle 4:3.
- Only in order 1. **[proposal]** Each one goes when the player has done its action: "Cut" when the line has cut the item, "Turn" after 15 degrees of turning. A press that cuts nothing leaves them. If the item was never turned in order 1, "Turn" comes once more in order 2. There the line and its knife get 930 instead of 1050, or the Russian one runs into the mouse.

## The main menu

Agreed (Sergei, 2026-12-19): [both languages](main-menu-7-mouse.jpg). The same mouse with the left button, then "Режьте, чтобы начать" / "Slice to start". No movement sign: the dashed line already crosses the title.

- The letters are 50 instead of 60 and stand closer together than in the task, so that the Russian line does not touch the language button. The gap is 49 in the mock-up and about 35 in the game: the clay letters are wider.
- [The other words](main-menu-8-words.jpg), in the pictures with the language switch from before playtest 2: "чтобы разрезать" / "to slice" does not say that the game starts, and there is no "Play" button; "Проведите, чтобы разрезать" / "Swipe to slice" is too long in Russian.

## Material

As the [agreed clay letters](clay-lettering.md), variant A: matte, soft round edge, uneven outline, shadow to the lower right, no dark outline. The colours of the letters and of the red are in [palette.md](palette.md#letters-and-the-button).

The pictures are drawn by code over frames of the game, with the old letters painted out. The letters of the task are only close to the agreed ones. The frame of the kings stands in for order 7.

## In Unity

[Pictures from the game](hints-2-unity.jpg): order 1, order 2 after an order 1 without turning, order 7 after one cut, "Not enough for everyone", the menu.

- The models are in `Stage/Meshes/SM_Hints.fbx`, made by `Stage/Source~/sculpt_hints.py` in Blender in about 20 s: the knife, its dent, the two mice, the dashed line and the arrow, 730 to 3,070 vertices each. The [price tag](leaderboard.md#screens) with the points is there too, about 4,200. One unit is 100 points of the page.
- They are shown [as the letters are](clay-lettering.md#in-unity): an element of the page with the class `thing` is invisible, and `ClayType` puts the mesh of the same name there, with its size and turn. `ClayKnife` moves a knife and its dent.
- The dent is a dark flat shape with a lit edge: nothing is pressed into the counter itself.
- The mice keep their distance from the middle of the window.
- A script looked at all nine tasks and the Moon in both languages, "Not enough for everyone" in both languages, the knives going after 1, 2 and 3 cuts, the hints with and without turning, and the menu in both languages. In a 4:3 window it looked at orders 1, 2, 7 and 8 and the menu: the knives and the mice fit. No errors in the console.
- In that 4:3 window other things are cut off at the edges, as before: the first and the last letter of the title, "Wall of Fame", the palette icon, the share of the third robber.

**[not verified]** The other three palettes, a browser. "Not enough for everyone" in order 8 with the smaller knife: two cuts always give three pieces there unless one is a crumb, and the script made none.
