# One more order: a tribute to The Neverhood

**Status: the idea is agreed (Sergei, 2026-12-18).** One customer modelled in the manner of The Neverhood asks the Sir to cut him in three. Details marked **[proposal]** were not confirmed separately. The other pages and the game do not have this order yet, see [what has to change](#what-has-to-change).

## Agreed

- **The customer** is the round one, alone.
- **What is cut** is the customer himself, in three equal parts.
- **The background stays ours**: the usual shop and town. The black void and the land of the game are out, so the tribute is in the customer and his joke.
- **The order is added to the agreed row** by its difficulty, and the others keep their sequence. Sergei left the exact place to the curve; order 7 is the **[proposal]** from it, see below.

## The order

| | |
|---|---|
| Place | 7, between the husband and wife and the robbers. The robbers become 8, the kings 9, the aliens 10 |
| Shares, planned cuts | 1:1:1, 2 |
| The line on the counter | Мне скучно. Порежьте меня на троих. / I'm bored. Make three of me. The Russian one was in the mock-up he chose; the English one is a **[proposal]** |
| What is new for the player | The customer is the item. His face and button mark the middle, but a third is needed |
| What it recalls | The creator alone in an empty world who made himself company; a world where everything is clay |

Pictures: [the order](neverhood-1-order.jpg), [after a good cut](neverhood-2-good.jpg), [after a bad cut](neverhood-3-bad.jpg). The dashed lines only show the number of cuts. The figures keep the volume: their sizes agree with the percentages.

## How he looks

A wide cream head, two ball eyes of different sizes, one eyelid half down, thick red lips, three pegs for hair, an orange vest with a big purple button, puffed sleeves, large hands. From the manner of the game: thick lips, ball eyes, the big button, puffed sleeves. The clay and the light are the same as for the other customers.

To be cut he sits on the counter as one solid lump: no neck, arms pressed to the sides, hands on the belly. There are no gaps between the arms and the body, see the [constraints](../story.md#constraints).

## Scene by scene **[proposal]**

1. He comes to the counter alone, climbs on it and presses himself into a lump.
2. While the player turns him, only his eyes move.
3. The cut shows plain clay: no insides, no blood, and he is not hurt.
4. On the [kitchen scales](../design.md#kitchen-scales) each piece grows into a whole one of its own size.
5. **Good cut:** three equal ones look at each other, and all start talking at once.
6. **Bad cut**, the gesture of the group: the big one looks down at the others and is pleased, the middle one bares his teeth at him, the tiny one pouts. Who is who depends on the share.
7. **Gift:** his spare button, purple.

## Why order 7

| Order | Shares | Why he is harder or easier |
|---|---|---|
| 5. Dragon with three heads | 1:1:1 | The same shares on a cheese. He comes later: he is no wheel, and his face pulls the knife to the wrong place |
| 6. Husband and wife | 1:1 | One cut. The first order without cheese, so he follows it |
| **7. The round one** | **1:1:1** | **Two cuts on a lump with a wide belly and a narrower head** |
| 8. Robbers | 3:2:1 | Two cuts too, but three different shares |
| 9. Six kings | 1:1:1:1:1:1 | Three cuts |

Calculated on 2026-12-18 on a simplified lump of 14 ellipsoids with the proportions of the mock-up, 300 random angles:

- **In half, blind through the centre**, as in [design.md](../design.md#what-is-cut): median error 4.5%, from 11.6% for the worst tenth. That is close to the crooked cheese and the blanket (5.1%).
- **In thirds, at equal widths of the silhouette**: median error 17.9%. A plain ellipsoid gives 14.8%, so a third by eye is a little harder on him than on an even lump.

This is a calculation, not player behaviour, and the script is not in the repository. The shape in the game has to be measured again **[not verified]**.

## What has to change

| Page | Change |
|---|---|
| [story.md](../story.md) | The new row 7, ten orders, the robbers, kings and aliens move by one. The constraint "Living things are never cut" needs this exception, or the order contradicts it |
| [design.md](../design.md) | Ten orders, the lump in the table of items, the keys in Play Mode: 1–9 are no longer enough |
| [customers.md](customers.md) | A row in "Who they are" and a row in the reactions; new numbers for the last three groups |
| [ui.md](ui.md) | The line in both languages |
| [art.md](../art.md) | The gift in the list, ten gifts; the four times of day are counted from 0, 3, 6 and 9 orders |
| [leaderboard.md](leaderboard.md) | One more line in the receipt, 10,000 points at most instead of 9,000 |
| [decisions.md](../decisions.md) | A row for this order; decisions 24, 41 and 42 speak of nine |
| [status.md](../status.md) | The discussion is closed |

In the game: `Order.cs`, `Texts.cs`, a new solid for the lump, a place on the shelves.

## Rejected

| Idea | Why |
|---|---|
| Our usual customers with only a joke from the game | Did not look like The Neverhood even roughly (Sergei) |
| The black void and the land of the game as the background | The background stays ours (Sergei) |
| A second customer: a long one, a beast, the author's hand, a headless one | He stays alone (Sergei) |
| Other items: a hole, a fruit, a lump of clay, a spare head, a cake for three guests | He himself was chosen (Sergei) |

The pictures of the rejected variants are in the commits `a70119c`, `d096c20` and `a61f3a2`.

## Rights

According to articles and a fan wiki, the rights to The Neverhood belong to Electronic Arts; there is no official confirmation **[not verified]**. Its characters, names, music and pictures would need permission. This order takes none of them: the customer and the joke are our own, only the manner is a tribute, and nothing was copied from the game's files.

## Sources

[Hardcore Gaming 101](https://www.hardcoregaming101.net/neverhood-the/) (also the screenshots), [Wikipedia](https://en.wikipedia.org/wiki/The_Neverhood), [CzechCrunch](https://cc.cz/stacily-tri-tuny-plasteliny-a-vzniklo-nejdelsi-rihnuti-v-historii-tahle-hra-byla-pritom-nejdriv-propadak/), [Neverhood Wiki](https://neverhood.fandom.com/wiki/The_Neverhood) (the rights).
