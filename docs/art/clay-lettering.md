# Letters and buttons modelled from clay

**Status: variant A, "puffy", is chosen (Sergei, 2026-12-19, [decision 83](../decisions.md)) and is in `Game.unity` since the same day: [picture](ui-clay-6-unity.jpg), see [In Unity](#in-unity). Sergei has not looked at it in the game yet.** The mock-ups answer two remarks from playtest 2: the buttons fall out of the story, and the letters and buttons could be three-dimensional too. The places, sizes and colours of the letters stay as agreed in [ui.md](ui.md) and [palette.md](palette.md#letters-and-the-button).

## The three variants

Each sheet: the task, the result, the menu, the final screen, and at the bottom the main and the second button, normal, hover, pressed and with keyboard focus.

| | Letters | Button |
|---|---|---|
| **[A, puffy](ui-clay-1-puffy.jpg), chosen** | Rubik Black, thick and rounded, every letter a little crooked | A soft lump with raised letters |
| [B, cut from a slab](ui-clay-2-slab.jpg) | Rubik Black with flat faces and knife-cut edges, like the cheese title | A plate on a wooden skewer, like the goods under the beam |
| [C, rolled](ui-clay-3-rolled.jpg) | Rubik Medium, strokes like rolled sausages. Gives up the agreed Rubik Black | A flat cake with a rolled rim |

[All three close up](ui-clay-4-compare.jpg). Why Claude proposed A: it looks the most like clay, keeps the agreed font, and the big number holds best over a busy picture. C is easier to read when small, but thinner and less like a lump. In B the skewer sticks out to the sides, where the customers' line, the slip and the sound icon are.

## The same in all three

Sergei saw this together with the variants and had no remarks; it was not discussed point by point.

- **Flat text.** Below size 30 (45 at 1920 x 1080) the letters stay flat: [clay above, flat below, at 48, 31, 24 and 18](ui-clay-5-small.jpg). So flat are the second buttons and everything on the receipt, the slips and the board. **On the counter every word is clay, the small ones too** (Sergei, 2026-12-19, decisions [89 and 91](../decisions.md)): the customers' line about the result and the second line under a task at 40, the points on their [price tag](leaderboard.md#screens) and the words of the mouse hints at 34, at 1920 x 1080. In Rubik Black with a little room between the letters they stay readable: [the small lines in the game](ui-clay-7-small-unity.jpg), [the result](result-7-unity.jpg).
- **The letters of the main button are clay** and grow from 28 to 32. Before, the rule gave them only a hard shadow.
- **The result label** keeps its dark outline: it is a thin plate of dark clay under each letter.
- **The second button** is a smaller lump of dark wood colour, `#6B3A2A`, with flat letters: "Главное меню" on the receipt. "Доска почёта" and the language were like that too; since [decision 97](../decisions.md) they are red with clay letters.
- **States.** Hover: lighter and thicker. Pressed: flattened and darker. Focus: a rolled cream string around it.
- The mouse hints and the counter of cuts are on [their own page](hints-and-cuts.md); the dash in the pictures is a stand-in.

## In Unity

- **UI Toolkit lays out, moves and listens; the scene shows.** A word with the class `clay` and a button with the class `lump` are invisible on the page. `ClayType` puts a mesh where every letter is, on every frame, with its size, squash and turn, so the steps ball, pancake, letter came over unchanged. `ClayLumpButton` is the lump behind a button.
- The letters stand just in front of the counter and throw real shadows on it. The task hangs over the step in the front of the counter, so its shadow falls lower than in the mock-up. The result label hangs nearer to the camera, before the customers and the scales, and throws no shadow.
- The model is `Stage/Meshes/SM_Letters.fbx`, made by `Stage/Source~/sculpt_letters.py` in Blender in about 15 s: both alphabets, the digits and a few signs, the dark plates for the digits and for "точно" and "fair", the ball, the lump, the string. 163 meshes, 115,000 vertices together, at most 3,540 in one; about 33,000 are on the screen with a result. The file is 6 MB; its size in a build is not known.
- **A new character needs a new model.** One that has no mesh is shown flat. A new word for the result label also needs its letters in `PLATES`, or it has no dark plate.
- Letters of the class `ink` are the same meshes in dark plum, for the cream price tag. `ClayType` makes a copy with other colours when a letter is first needed.
- The lump is stretched only in the middle, so one model serves every width. The red buttons are 72 high, "Main menu" is 54.
- The light of the game is cooler and brighter than that of the mock-ups, so the clay has other numbers than the screen: `#FFDF9C` comes out as about `#EBDEB4`, against `#F6DFB2` in the mock-up. The inner holes of the letters are a little wider than in the mock-up, or "9" and "6" closed up.
- "Режьте, чтобы начать" is at size 50, not 60: the approved menu with the mouse icon has it so, and at 60 it touched the language button.
- **Smoothing of edges (MSAA 4x) is on for the whole game**, in both quality levels: without it the letters had jagged edges. It was off before. [Decision 86](../decisions.md).
- Frame time in the editor at 1920 x 1080, with a result on the screen, median of 200 frames, measured twice: 4.7-4.8 ms; without the letters and lumps 0.3-0.4 less; without the smoothing 0.8-0.9 less. **[not verified]** in a browser and on a weak computer.

## How to build it: the ways compared before the choice

| Way | For | Against |
|---|---|---|
| **Ready-made meshes, one per letter, in the scene: built this way** | Real volume, the light of the hour, real shadows on the counter; any word in both languages; the steps ball, pancake, letter stay possible | The text has to be laid out by our own code; a few dozen more objects on the screen |
| Pictures of letters in an atlas, in UI Toolkit | Simple and cheap to draw | The light is baked in and does not follow the day; blurred in a large window; no shadow on the bumps of the counter |
| A clay shader on the text in UI Toolkit | The text stays ordinary text | Only imitates volume, there are no side walls. Custom materials exist in 6000.3 for URP; in a browser **[not verified]** |
| Free button pictures | Nothing to draw | A search found CC0 button sets, but none made of clay: they would fall out of the story too |

Measured on variant A: the present big strings need 93 characters, about 890 vertices each, 1.3 MB compressed with the plainest packing. On a picture these light meshes cannot be told from the heavy ones. They are made once and stored, so the second that the cheese title takes to build does not come back.

The pictures are made in Blender from Rubik and the frames of playtest 2. The old letters were painted out, so the background behind the big number is slightly blurred; that is not part of the design.
