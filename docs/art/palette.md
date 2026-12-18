# Palette

**Status: under discussion.** Nothing on this page is approved yet; everything is a **[proposal]**. Sergei chooses.

## Four variants on the same frames

[All variants](palette-variants.jpg) · [the twins through the day](palette-day.jpg) · [the three shops](palette-shops.jpg) · [colour blindness](palette-cvd.jpg)

Only the colours differ: shapes, camera and the light on the cheese are the same. The main frames use the street stall recommended in [art.md](../art.md); the shop itself is not chosen yet. The Moon frame keeps its approved look without a stall.

| Role | A. Plum | B. Brick | C. Blue | D. Quiet |
|---|---|---|---|---|
| Awning | `#D8452E` / `#F3DFB4` | `#2F6B4F` / `#F3DFB4` | `#D8452E` / `#F6F0E2` | `#A65A52` / `#E6DDD0` |
| Posts | `#8A4B2E` | `#2F5F49` | `#B4472F` | `#6E6478` |
| Counter | `#A8643C` | `#7A4A34` | `#AE6A40` | `#8A6A58` |
| Scale | `#EFE6D8` | `#EFE6D8` | `#F0E8DA` | `#3E3346` |
| Twins | `#2E7C80` | `#3D6FA8` | `#8E3140` | `#56687C` |
| The Sir's sleeve | `#2B2440` | `#2F5F49` | `#2C3A66` | `#3E3346` |
| Accent | `#D8452E` | `#2F6B4F` | `#D8452E` | `#A65A52` |
| Back wall, if the shop has one | `#63455F` | `#74443A` | `#50668A` | `#A39DB0` |

The same in all four: the cheese, the glove, plaques and lettering `#F3DFB4`, the robbers and the generals. These are material colours; on the screen the light and tone mapping make them brighter.

**Recommended: A.** The sky stays on the violet side, opposite yellow, so the cheese stands out all day. The shop and the twins do not use up the generals' blue and red.

## Time of day

Sky / far hill / near hill of the street stall:

| Time | A. Plum | B. Brick | C. Blue | D. Quiet |
|---|---|---|---|---|
| Morning | `#A88BA8` `#6F7F6A` `#5C6B63` | `#C08A78` `#7C8256` `#66703F` | `#8FA9C4` `#6C8A72` `#547560` | `#BDB3BC` `#8C918A` `#787E7A` |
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
| Cheese and sky: morning / day / evening / night | 69 / 79 / 77 / 102 | 47 / 64 / 58 / 92 | 68 / 79 / 90 / 104 | 60 / 63 / 58 / 92 |
| Cheese and sky, colour-blind, worst time | 17 | 11 | 31 | 19 |
| Twins and the hill behind, colour-blind, worst time | 31 | 46 | 2 | 18 |
| Scale and twins | 51 | 61 | 72 | 10 |
| Robbers' black and the hill | 20 | 10 | 24 | 16 |
| The robber's blue cap and the sky | 47 | 63 | 38 | 27 |

- Rind and cut face: 38 in every variant, 15 with tritanopia.
- A, B and D: with tritanopia, a rare type, the cheese is close in colour to the pale morning sky. A darker morning sky would help.
- C: with protanopia the red twins merge with the green hills.
- D: the dark scale is close to the grey-blue twins, so it would need another colour.
- The robbers' black is close to the evening hills in every variant; their white stripes carry the figure.

## Rules to agree

- Yellow belongs to the cheese. Exceptions are in the Moon frame, where there is no cheese: the generals' gold and the stars.
- Colour alone never carries meaning: a share is shown by a number, the scale and a face.
