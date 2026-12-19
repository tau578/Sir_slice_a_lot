# Palette

**Status: the choice is made, and all four are in `Game.unity`, with the switch in the menu.** The player picks the palette in the main menu; C, "Blue", is the default and the other three are included (Sergei, 2026-12-18). The colours of the counter, the [letters and the button](#letters-and-the-button) and the [wood of the shop](../art.md#agreed) are agreed from mock-ups (Sergei, 2026-12-19), and are in `Game.unity`. The other exact colours below are a **[proposal]**: Sergei has not looked at them in Unity yet.

## Switching in the main menu

[Clickable mock-up](palette-switch.html) (open it in a browser) · [picture](palette-menu.jpg)

- A painter's palette icon stands in the bottom right corner, after the language and the sound. The dabs on it take the colours of the current palette.
- One click turns on the next palette at once: Blue, Plum, Brick, Quiet, and round again (Sergei, 2026-12-18). No list and no names on the screen: the whole picture is the answer.
- **[proposal]** The choice is remembered in the browser, like the language, and holds for the whole game. It can be changed only in the main menu.
- The palette changes only colours. The cheese, its light, the robbers and the lettering stay the same, so judging by eye is equally hard in all four.
- In the mock-up only the palette icon and the language work.

In Unity since 2026-12-19. The colours of the four palettes are in `Palette.cs`. `Recolour` finds the Blue colours in the vertices of the shop and the twins and replaces them, shades included; models and textures are not duplicated. The other customers, the goods, the gifts and the kitchen scales keep their colours. The row "Scale" below is the old balance with two pans, which is not in the game any more. So in Quiet the goods are not muted yet, as [art.md](../art.md#agreed) says they should be. Looked at: the menu in all four, orders 1, 5, 9 and the receipt in Brick.

## The four palettes

[Menu and the day](palette-variants.jpg) · [the twins through the day](palette-day.jpg) · [colour blindness](palette-cvd.jpg)

Only the colours differ: shapes, camera and the light on the cheese are the same. The frames use a draft of the street stall; its final look is being chosen in [art.md](../art.md).

| Role | A. Plum | B. Brick | C. Blue | D. Quiet |
|---|---|---|---|---|
| Awning | `#D8452E` / `#F3DFB4` | `#2F6B4F` / `#F3DFB4` | `#D8452E` / `#F6F0E2` | `#A65A52` / `#E6DDD0` |
| Counter | `#8A5231` | `#7A4A34` | `#8B5433` | `#755A4B` |
| Scale | `#EFE6D8` | `#EFE6D8` | `#F0E8DA` | `#EFE6D8` |
| Twins | `#2E7C80` | `#3D6FA8` | `#8E3140` | `#56687C` |
| The Sir's sleeve | `#2B2440` | `#2F5F49` | `#2C3A66` | `#3E3346` |
| Accent | `#D8452E` | `#2F6B4F` | `#D8452E` | `#A65A52` |

The posts, planks and shelves of the shop are in [art.md](../art.md#agreed). Pictures older than 2026-12-19 show a lighter counter in Plum, Blue and Quiet. The same in all four: the cheese, the glove, the [lettering and the button](#letters-and-the-button) and the robbers. These are material colours; on the screen the light and tone mapping make them brighter.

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

## Letters and the button

Agreed (Sergei, 2026-12-19). In `Game.unity` since the same day, with the counter of Blue: [picture](ui-colours-8-unity.jpg). Mock-ups: [an order by day](ui-colours-1-order-day.jpg) · [at night](ui-colours-2-order-night.jpg) · [menu](ui-colours-3-menu.jpg) · [the counter, before and after](ui-colours-4-counter.jpg) · [the button in the accent colour or red](ui-colours-5-button-red.jpg) · [button states](ui-colours-6-button-states.jpg) · [colour blindness](ui-colours-7-colour-blind.jpg)

The counter was made darker together with them, because small text was hard to read on it: `#A8643C` in Plum, `#AE6A40` in Blue and `#8A6A58` in Quiet became the colours in [the table](#the-four-palettes). Brick did not change.

The same in all four palettes:

| Role | Colour |
|---|---|
| Letters, percentages, dashes, focus outline | `#F3DFB4` |
| Small text, text on the button | `#F8EBCB` |
| Button | `#C93A26` |
| Button, hover / pressed | `#D8452E` / `#A12C1B` |
| Button, dark rim / shadow of its letters | `#4A120A` / `#6E170C`, not used since the buttons are modelled |
| Second button, hover / pressed | `#6B3A2A`, `#7D4733` / `#4E281C` |

On the modelled letters and buttons these are the colours on the screen, roughly; the clay itself has other numbers, see [clay-lettering.md](clay-lettering.md#in-unity). The contrast below was measured on the flat letters and not again on the clay ones.

Contrast, measured on the rendered mock-ups against the average colour behind the text. The aim is 4.5 for small text and 3 for large letters.

| Pair | Before, worst palette by day | Agreed, worst palette, day and night |
|---|---|---|
| Small text on the lit edge of the counter (measured on "Off by 3.3%", since replaced by the [result label](ui.md#the-result-label)) | 3.2 | 4.6 |
| Percentages | 3.3 | 4.5 |
| Task | 4.2 | 5.9 |
| Text on the button: normal / hover / pressed | 3.2 / 2.8 / 3.5 | 3.6 / 3.2 / 4.7 |

In `Game.unity`, measured the same way in the four times of day at 1920 x 1080:

| Pair | Contrast |
|---|---|
| Task | 6.4-7.0 |
| Hints | 6.8-7.6 |
| Percentages, two shares / four shares | 5.3-5.8 / 3.7-4.3 |
| The customers' line, two shares / three and more | 4.5-4.9 / 9.1-9.6 |

The customers' line was measured again after the [result label](ui.md#the-result-label) came, in orders 1, 2, 8 and 9 at 1280 x 720. With two shares it stands on the lit edge of the counter and only just reaches the aim of 4.5; before, in the stand-in font, it had 4.0-4.4. The result label does not depend on what is behind it: it has a dark outline.

- On the lightest 5% of the wood the percentages drop to 2.7; the shadow of the letters helps there.
- One red for all palettes: in Quiet the muted accent is half as far from the counter (28 against 53 in Lab). In Brick a green button is just as readable; red is kept so that the one action on the screen always looks the same.
- For the colour-blind the button is told by its dark rim, its place and its word, not by red.

## Rules

- Yellow belongs to the cheese. The stars in the night sky are cream. **[proposal]** The robbers' nugget is a darker, redder gold, so that it is not taken for one more cheese.
- Colour alone never carries meaning: a share is shown by a number, the scale and a face.
