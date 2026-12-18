# In-game UI

**Status: under discussion.** Everything marked **[proposal]** still needs Sergei's approval. The page covers one order: inspection, cut, scale, result, next order. The leaderboard and the main menu have their own pages and take the shared rules from here.

## Shared rules for every screen

### Agreed

- Display lettering is Rubik Black (900) with the clay effect (Sergei, 2026-12-18).
- Everything works in Russian and in English.

### Proposals

- **[proposal] Two voices, one family.** Rubik Black with the clay effect for things the game says out loud: the task, percentages, buttons, screen titles. Rubik Medium (500) with no effect (500-700 in tables, see [leaderboard.md](leaderboard.md)) for small explanations: control hints, notes under a number, table text. One family covers both alphabets.
- **[proposal] Sizes**, at a window height of 720: task and titles 40, percentages 42, buttons 34, small text 20. Nothing is smaller than 18. The clay effect is not used below 30: it eats the letters.
- **[proposal] Colours** come from the mock-up kit until `palette.md` is agreed: cream `#F3DFB4` for letters on the scene and for plaques, dark plum `#4A2A50` for letters on cream, red `#D8452E` for the one main button. The leaderboard draft also marks the current game in red; settle this with `palette.md`.
- **[proposal] One main button per screen**: a red lump of clay with cream letters. Other actions are quiet text. Hover: the lump gets lighter. Press: it is pushed in by a finger's depth. Keyboard focus: a cream outline.
- **[proposal] Plaques** are cream clay slabs with a slight tilt of up to 2°, letters pressed in. No glows, gradients or thin frames.
- **[proposal] Text.** The task is a line the customers say, so it keeps its voice and its full stops, as in the approved frames: "Троим поровну. Быстро." Labels, buttons and notes have no full stop. No exclamation marks anywhere.
- **[proposal] Numbers**: one decimal. Russian `46,7 %` with a narrow no-break space, English `46.7%`.
- **[proposal] Safe area**: everything important fits into the middle 4:3 of the frame, so a narrower window only loses the void at the sides.

## What is hard in UI Toolkit

Checked against the API reference shipped with the 6000.3.11f1 editor, not tried in a build.

| In the mock-up | In UI Toolkit |
|---|---|
| Clay letters (an SVG filter: displaced edge, highlight, shadow) | No SVG filters. The editor has `filter` with a custom function and `-unity-material`; either could carry a clay shader. **[not verified]** in a browser. Simple fallback: plain Rubik Black with `text-shadow` |
| Pressed-in letters on a plaque | `text-shadow`, one light offset |
| Clay plaque and button | A model in the scene or a nine-slice picture. Not a USS border |
| Long strings | `-unity-text-auto-size` exists; still set a minimum of 18 |

## Three approaches, waiting for Sergei's choice

Each sheet shows inspection (first order), the cut, the scale swinging, the result, the next order, and the result in a 4:3 window. The stall and the cheese are the old mock-up and are not part of this choice.

| Approach | Task | Cuts left | Result | Pictures |
|---|---|---|---|---|
| A. Letters | Clay letters straight on the counter, as in the approved frames | Dashes after the task | Letters under the pans, one error line above the button | [ru](ui-draft-a-ru.jpg), [en](ui-draft-a-en.jpg) |
| B. Counter **(recommended)** | A plaque on the front of the counter | Knives stuck in the counter, one per cut | A price tag under each pan: the share, and how much is missing or extra | [ru](ui-draft-b-ru.jpg), [en](ui-draft-b-en.jpg) |
| C. Signboard | A board over the awning | Dashes on the board | The board shows the error, price tags show the shares | [ru](ui-draft-c-ru.jpg), [en](ui-draft-c-en.jpg) |

Why B: the number sits under the piece it belongs to, nothing floats over the picture, and the plaques match the price tags in leaderboard layout C. In C the board throws a shadow on the faces and is far from where the player looks. A is the cheapest, but the letters compete with the texture of the counter.

## What is on the screen

**[proposal]** The same in all three approaches.

| Moment | Shown | Removed |
|---|---|---|
| Inspection | The task, cuts left; in the first order also two mouse hints: left button "Режьте" / "Cut", right button "Вращайте" / "Turn" | The long hint sentence; a separate number of parts, because the task says it and the customers show it |
| Cut | The same, without hints | |
| Scale swinging | No numbers | The task |
| Result | Shares, error, the "Следующие" / "Next, please" button | Points: they belong to the leaderboard |
| Next order | The new task | |

The UI must not draw a wheel cut into three sectors for three parts: three sectors need three cuts to the centre, and the player has two straight ones.

## Languages and long strings

Widths at size 40, window height 720, measured in the mock-up. The task plaque holds about 490.

| String | Width |
|---|---|
| Троим поровну. Быстро. | 522 |
| Шестерым. Земля спорная. | 590 |
| Фермеру вдвое больше | 504 |
| Twice as much for the farmer | 614 |

Longer strings shrink to fit, down to 30; anything that needs less is rewritten. Switching the language replaces the text in place: plaques and buttons keep their size and position.

## Window sizes

- The picture is fitted by height; a wider window only shows more void.
- At 4:3 all the plaques still fit (last frame on each sheet). Narrower than 4:3, the camera moves back. **[not verified]**

## Still open

- Which approach.
- Whether the language switch stays in the corner during the game or lives only in the menu.
- Tags for three, four and six pieces: each customer has their own kitchen scales, see [art.md](../art.md#agreed).
- Hover, press and focus have no mock-up yet.
