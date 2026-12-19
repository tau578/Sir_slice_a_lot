# Playtests

## First: the grey prototype

Questions from the brief:

| No. | Question | What we look at | Bad sign |
|---|---|---|---|
| 1 | Is cutting pleasant without a story or points? | Comments out loud, repeated cuts | Cuts once and hands the mouse back |
| 2 | Is there room for skill? | Error in attempts 1–5 and 6–10 | Almost always below 1%, or scattered with no improvement |
| 3 | Do they want another go? | Number of voluntary "Again" presses | Fewer than three |

**If the second point fails,** change the shape of the cheese and the view; do not add content.

### How to run it

The grey `Prototype` scene this was written for is [deleted](architecture.md#deleted-scenes) and nobody but Sergei has played it. The three questions are still open: ask them with `Game.unity` or its browser build. Steps 1 and 5 need the old scene.

1. Before Play, set `firstSeed` on the "Game" object: 1 for odd players, 6 for even ones. Shapes 6–10 then come last for some and first for others, so growing skill cannot be confused with easier shapes. At 0 the shapes are random; set it back to 0 after the playtest.
2. Sit the person down at the game and explain nothing.
3. Write down whether they worked out that the right button rotates and that the knife must go from edge to edge, and after how many seconds. Separately: do they cut straight or along a curve.
4. Do not ask them to continue until they stop by themselves: that answers the third question.
5. If there were fewer than ten attempts, ask them to play up to ten: that answers the second. Compare attempts 1–5 and 6–10 even if they played more.
6. Copy the `[Playtest]` lines from the console before the next run. Their contents are described in [architecture.md](architecture.md#running-and-checking).

## Playtest 1 of the whole game, 2026-12-18

Sergei, the author, played `Game.unity` in the editor: three runs in a row, 22:00 to 22:15 UTC, the second without the epilogue. It is not a test on a fresh person, so it does not answer the three questions above. In general: it is fun and Sergei likes it.

Error by order, from the `[Playtest]` lines, in percent:

| Run | 1 twins | 2 dragon | 3 musketeers | 4 lion | 5 couple | 6 dragon, three heads | 7 round one | 8 robbers | 9 kings | 10 aliens, now out |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 2.6 | 3.3 | 6.4 | 7.4 | 5.9 | 24.4 | 25.3 | 29.2 | 34.8 | 3.9 |
| 2 | 2.5 | 13.9 | 5.9 | 4.6 | 5.6 | 21.3 | 25.5 | 11.4 | 31.4 | 12.4 |
| 3 | 1.4 | 2.8 | 13.5 | 21.4 | 20.4 | 26.7 | 14.5 | 11.4 | 23.8 | 5.9 |

- Orders 6 to 9 never got below 11%. The dragon with three heads stayed between 21% and 27%, the kings between 24% and 35%.
- The round one was cut into six pieces instead of four in two runs of three: the cuts crossed in spite of the hint.
- Three runs of one person are too few to change the shares or the shapes. Watch these orders with other players.

What Sergei said, and what was done the same day ([pictures](art/game-2-after-playtest-1.jpg)). Sergei has not seen the changes yet:

| Remark | Change |
|---|---|
| The twins are fine | – |
| The dragon's paws do not stand on the table | The arms reach over the edge, the paws lie on the counter |
| The musketeers behind lean on an invisible table | New poses, see [decision 68](decisions.md) |
| The nugget should look more like gold | A metal surface and knobs |
| The robber on the left should get a red beret, the fez could offend | [Decision 67](decisions.md) |
| The Moon is pale and poor, the craters should stand out | Craters with rims, warmer colours, a chip |
| The aliens do not fit in; the kings come last before the Moon | [Decision 66](decisions.md) |
| The two-pan scale stands on the cutting board (said on 2026-12-19) | It stands on the counter, see [decision 75](decisions.md) |

## Playtest 2 of the whole game, 2026-12-19

Sergei again, one run in the editor, with the main menu, the receipt and the Wall of Fame. 3467 points of 9000. Accuracy by order, in percent, as it was shown, `100 − E`; by the formula of [decision 82](decisions.md) the same cuts would show less, the dragon with three heads 82.2 instead of 91.1:

| 1 twins | 2 dragon | 3 musketeers | 4 lion | 5 couple | 6 dragon, three heads | 7 round one | 8 robbers | 9 kings |
|---|---|---|---|---|---|---|---|---|
| 96.5 | 99.9 | 93.2 | 86.8 | 97.0 | 91.1 | 80.5 | 89.5 | 80.7 |

By the same old formula orders 6 to 9 never got above 89% in playtest 1; now 6 and 8 are at 91.1 and 89.5. It is one run of the author, so it shows practice rather than the difficulty.

Ten remarks. "Done" means it is in `Game.unity` and Sergei has not seen it yet ([pictures](art/game-3-after-playtest-2.jpg)):

| No. | Remark | State |
|---|---|---|
| 1 | The leftmost musketeer should stand like the rightmost one | Done: crossed arms, mirrored. They touch their hats in turn |
| 2 | The pairs should have kitchen scales too | Done, [decision 79](decisions.md) |
| 3 | The mouse should ask "А правда, что Луна тоже сделана из сыра?" | Done, [decision 80](decisions.md) |
| 4 | A "Main menu" button on the results | Done, [decision 81](decisions.md) |
| 5 | A button for the language in the main menu | Done, decision 81. There was a switch and it worked, but it looked like a caption |
| 6 | The formula of the accuracy | Done, [decision 82](decisions.md): what is missing and what is extra both count |
| 7 | The round customer should look more like The Neverhood | Done, [decision 85](decisions.md): [pictures](art/neverhood-9-unity.jpg) |
| 8 | The buttons stand out of the story; buttons and letters should look modelled from clay | Done, see [clay-lettering.md](art/clay-lettering.md#in-unity) |
| 9 | Mouse icons together with the words for cutting and turning, in the main menu too | Done, [decision 84](decisions.md) and 87 |
| 10 | A better counter of the cuts left | Done, decisions 84 and 87: knives instead of dashes |

## Playtest 3 of the whole game, 2026-12-19

Sergei again, in the editor. The last corrections, all done the same day, [decision 92](decisions.md):

| Remark | Change |
|---|---|
| The line, the button and the points under the result touch the edge of the frame | The row is 16 points higher, the percentages 5, see [verdicts.md](art/verdicts.md#on-the-screen) |
| All sounds 30% quieter | Done, see [sound.md](art/sound.md#loudness) |
| Then: the cutting 15% quieter again, the music 10% louder | Done. Sergei: "great now" |

## Results

No names: player 1, player 2.

| Date | Player | "Again" unprompted | Attempts in total | Error, attempts 1–5 | Error, attempts 6–10 | Observations | What we change |
|---|---|---|---|---|---|---|---|
