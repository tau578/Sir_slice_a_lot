# Palette

**Status: the choice is made, the colours in the game are not.** The player picks the palette in the main menu; C, "Blue", is the default and the other three are included (Sergei, 2026-12-18). The exact colours below are a **[proposal]** until they are seen in Unity.

## Switching in the main menu

[Clickable mock-up](palette-switch.html) (open it in a browser) · [picture](palette-menu.jpg)

- A painter's palette icon stands in the bottom right corner, after the language and the sound. The dabs on it take the colours of the current palette.
- One click turns on the next palette at once: Blue, Plum, Brick, Quiet, and round again (Sergei, 2026-12-18). No list and no names on the screen: the whole picture is the answer.
- **[proposal]** The choice is remembered in the browser, like the language, and holds for the whole game. It can be changed only in the main menu.
- The palette changes only colours. The cheese, its light, the robbers and the lettering stay the same, so judging by eye is equally hard in all four.
- In the mock-up only the palette icon and the language work.

There is no main menu in the game yet, so the switch is not in Unity. When the menu is built, each palette is one set of colours applied to the shared clay materials; models and textures are not duplicated.

## The four palettes

[Menu and the day](palette-variants.jpg) · [the twins through the day](palette-day.jpg) · [colour blindness](palette-cvd.jpg)

Only the colours differ: shapes, camera and the light on the cheese are the same. The frames use a draft of the street stall; its final look is being chosen in [art.md](../art.md).

| Role | A. Plum | B. Brick | C. Blue | D. Quiet |
|---|---|---|---|---|
| Awning | `#D8452E` / `#F3DFB4` | `#2F6B4F` / `#F3DFB4` | `#D8452E` / `#F6F0E2` | `#A65A52` / `#E6DDD0` |
| Posts | `#8A4B2E` | `#2F5F49` | `#B4472F` | `#6E6478` |
| Counter | `#A8643C` | `#7A4A34` | `#AE6A40` | `#8A6A58` |
| Scale | `#EFE6D8` | `#EFE6D8` | `#F0E8DA` | `#EFE6D8` |
| Twins | `#2E7C80` | `#3D6FA8` | `#8E3140` | `#56687C` |
| The Sir's sleeve | `#2B2440` | `#2F5F49` | `#2C3A66` | `#3E3346` |
| Accent | `#D8452E` | `#2F6B4F` | `#D8452E` | `#A65A52` |

The same in all four: the cheese, the glove, lettering `#F3DFB4` and the robbers. These are material colours; on the screen the light and tone mapping make them brighter.

## Time of day

The menu shows the dawn just before order 1. Its sky, from the horizon up:

| A. Plum | B. Brick | C. Blue | D. Quiet |
|---|---|---|---|
| `#E0A9A0` `#C088A8` `#8A6AA0` `#553F78` | `#E3A98C` `#C97F6A` `#9C6470` `#5A4A5E` | `#E8B9A0` `#C79BB0` `#7E86B8` `#3F5F9C` | `#D9C3BA` `#BFAFB6` `#9792A4` `#6A6B80` |

Sky / far hill / near hill of the street stall:

| Time | A. Plum | B. Brick | C. Blue | D. Quiet |
|---|---|---|---|---|
| Morning | `#86688E` `#6F7F6A` `#5C6B63` | `#A0685C` `#7C8256` `#66703F` | `#8FA9C4` `#A9C4B0` `#9CBBA6` | `#BDB3BC` `#8C918A` `#787E7A` |
| Day | `#8A86B8` `#6E8560` `#58704F` | `#7BA6A8` `#8A6A48` `#755538` | `#5F9CC6` `#7F9150` `#647C45` | `#A3AFBA` `#8A927F` `#767F70` |
| Evening | `#664060` `#5A4560` `#46384F` | `#7E463C` `#5E4438` `#4B352E` | `#5A4F86` `#4A4A68` `#3B3C58` | `#8E7684` `#675E6B` `#57505E` |
| Night | `#241E42` `#33304E` `#28263E` | `#2B2030` `#3B2C30` `#2E2226` | `#1C2348` `#2B3350` `#212844` | `#2E2E3E` `#3A3A48` `#2F2F3C` |

The cheese has its own light, the same all day. The light on everything else keeps its strength and changes only its tint (linear RGB):

| Time | Light | Shadow |
|---|---|---|
| Morning | 1.00, 0.88, 0.80 | 0.74, 0.56, 0.66 |
| Day | 0.97, 0.92, 0.82 | 0.48, 0.64, 0.84 |
| Evening | 1.20, 0.82, 0.52 | 0.64, 0.42, 0.74 |
| Night | 0.82, 0.90, 1.08 | 0.36, 0.46, 0.80 |

**[not verified]** A separate light for the cheese has been tried only in the mock-up, not in Unity.

## How far apart the colours are

Distance in Lab between average colours of areas in the rendered street frames; the higher, the easier to tell apart. Use it to compare the variants, not as a pass mark. "Colour-blind" is the lowest value over protanopia, deuteranopia and tritanopia.

| Pair | A | B | C | D |
|---|---|---|---|---|
| Cheese and sky: morning / day / evening / night | 81 / 79 / 80 / 108 | 52 / 64 / 59 / 96 | 68 / 79 / 92 / 110 | 60 / 63 / 58 / 96 |
| Cheese and sky, colour-blind, worst time | 25 | 27 | 31 | 19 |
| Twins and the hill behind in the morning, colour-blind | 31 | 47 | 18 | 21 |
| Scale and twins | 50 | 60 | 70 | 53 |
| Robbers' black and the hill | 21 | 11 | 25 | 17 |
| The robber's blue cap and the sky | 47 | 67 | 34 | 33 |

- Rind and cut face: 39 in every palette, 15 with tritanopia.
- Changed after the first measurement: a darker morning sky in A and B (it was 17 and 11 for the colour-blind), paler morning hills in C (the red twins merged with them, 2), a light scale in D (it merged with the twins, 10).
- The robbers' black is close to the evening hills in every palette; their white stripes carry the figure.
- The twins were measured only in the morning: they appear only in order 1.

## Rules

- Yellow belongs to the cheese. The stars in the night sky are cream. **[proposal]** The robbers' nugget is a darker, redder gold, so that it is not taken for one more cheese.
- Colour alone never carries meaning: a share is shown by a number, the scale and a face.
