# One more order: a tribute to The Neverhood

**Status: the idea is agreed (Sergei, 2026-12-18).** One customer modelled in the manner of The Neverhood asks the Sir to cut him in four. Details marked **[proposal]** were not confirmed separately. The other pages and the game do not have this order yet, see [what has to change](#what-has-to-change).

## Agreed

- **The customer** is the round one, alone.
- **What is cut** is the customer himself, in four equal parts with three cuts. The first version was three parts with two cuts. All three cuts have to be made, even if there are four pieces after two.
- **The background stays ours**: the usual shop and town. The black void and the land of the game are out, so the tribute is in the customer and his joke.
- **The place: order 7.** Sergei also swapped two of the agreed orders: the husband and wife are now 5, the dragon with three heads is 6. The robbers become 8, the kings 9, the aliens 10.

## The order

| | |
|---|---|
| Place | 7, between the dragon with three heads and the robbers |
| Shares, planned cuts | 1:1:1:1, 3 |
| The line on the counter | Мне скучно. Порежьте меня на четверых. / I'm bored. Make four of me. The English one is a **[proposal]** |
| What is new for the player | The customer is the item. Three cuts that must not cross: the musketeers taught the cross, here it makes a piece too many |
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
5. **Good cut:** four equal ones look at each other, and all start talking at once.
6. **Bad cut**, the gesture of the group: the big one looks down at the others and is pleased, the next one bares his teeth at him, the two smallest pout. Who is who depends on the share.
7. **Gift:** his spare button, purple.

## Why three cuts and not two

Four musketeers in order 3 are divided with two crossing cuts. Here three cuts are planned, and by the [present rule](../design.md#when-the-cutting-ends) all of them have to be made even if there are enough pieces already:

- three cuts that do not cross give exactly four pieces;
- two crossing cuts give four, and the third then makes at least a fifth. Extra pieces go to nobody and count as an error.

**All three cuts are obligatory** (Sergei, 2026-12-18): the player starts from the number of cuts he has to make, otherwise there are too many combinations. So the present rule stays, without an exception for this order.

**[proposal]** The hint at the bottom warns the player, for example "Три разреза, четыре куска" / "Three cuts, four pieces". In the story a fifth piece can grow into a fifth one whom nobody invited.

## The row of orders

| Order | Shares | Planned cuts |
|---|---|---|
| 4. Lion and mouse | 2:1 | 1 |
| 5. Husband and wife, the blanket | 1:1 | 1 |
| 6. Dragon with three heads | 1:1:1 | 2 |
| **7. The round one** | **1:1:1:1** | **3** |
| 8. Robbers | 3:2:1 | 2 |
| 9. Six kings | 1:1:1:1:1:1 | 3 |
| 10. Aliens | 1:1 | 1 |

Orders 5, 6 and 7 go up evenly: one, two, three cuts for two, three, four parts.

Calculated on 2026-12-18 on a simplified lump of 14 ellipsoids with the proportions of the mock-up, 300 random angles:

- **In half, blind through the centre**, as in [design.md](../design.md#what-is-cut): median error 4.5%, from 11.6% for the worst tenth. That is close to the crooked cheese and the blanket (5.1%).
- **In quarters, at equal widths of the silhouette**: median error 21.8%. A plain ellipsoid gives 18.8%, so he is a little harder than an even lump.

This is a calculation, not player behaviour, and the script is not in the repository. The shape in the game has to be measured again **[not verified]**.

## What has to change

| Page | Change |
|---|---|
| [story.md](../story.md) | The husband and wife move to 5 and the dragon to 6, also in the turning points. The new row 7, ten orders, the robbers, kings and aliens move by one. The constraint "Living things are never cut" needs this exception, or the order contradicts it |
| [design.md](../design.md) | Ten orders, the lump in the table of items, the keys in Play Mode: 1–9 are no longer enough, the hint about the cuts that must not cross |
| [customers.md](customers.md) | A row in "Who they are" and a row in the reactions; new numbers for the spouses, the dragon and the last three groups |
| [ui.md](ui.md) | The line in both languages |
| [art.md](../art.md) | The gift in the list, ten gifts, the spouses' and the dragon's in the new order; the four times of day are counted from 0, 3, 6 and 9 orders |
| [leaderboard.md](leaderboard.md) | One more line in the receipt, the spouses before the dragon, 10,000 points at most instead of 9,000 |
| [decisions.md](../decisions.md) | A row for this order, the swap and the three obligatory cuts; decisions 24, 41 and 42 speak of nine |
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
