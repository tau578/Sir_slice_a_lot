# One more order: a tribute to The Neverhood

**Status: the idea is agreed (Sergei, 2026-12-18).** One customer modelled in the manner of The Neverhood asks the Sir to cut him in four. Details marked **[proposal]** were not confirmed separately. He is in the game, see [in Unity](#in-unity).

## Agreed

- **The customer** is the round one, alone.
- **What is cut** is the customer himself, in four equal parts with three cuts. The first version was three parts with two cuts. All three cuts have to be made, even if there are four pieces after two.
- **The background stays ours**: the usual shop and town. The black void and the land of the game are out, so the tribute is in the customer and his joke.
- **The place: order 7.** Sergei also swapped two of the agreed orders: the husband and wife are now 5, the dragon with three heads is 6. The robbers become 8, the kings 9, the aliens 10. The aliens are out since (Sergei, 2026-12-18), so the row ends with the kings.

## The order

| | |
|---|---|
| Place | 7, between the dragon with three heads and the robbers |
| Shares, planned cuts | 1:1:1:1, 3 |
| The line on the counter | Мне скучно. Порежьте меня на четверых. / I'm bored. Make four of me. Both agreed (Sergei, 2026-12-18). It takes two lines, see [ui.md](ui.md#tasks) |
| Name on the receipt | Круглый / The round one **[proposal]** |
| What is new for the player | The customer is the item. Three cuts that must not cross: the musketeers taught the cross, here it makes a piece too many |
| What it recalls | The creator alone in an empty world who made himself company; a world where everything is clay |

[The order, a bad cut, a good cut](neverhood-8-scenes.jpg): the mock-up of the look chosen on 2026-12-19; [the same in the game](neverhood-9-unity.jpg). The figures keep the volume: their sizes agree with the percentages.

## How he looks

**Chosen by Sergei in mock-ups (2026-12-19): the gangly one with four buttons**, [decision 85](../decisions.md). In the game since the same day; before that it had [the first look](#the-first-look).

- **On the counter** he sits as one closed lump: no neck, arms pressed to the sides, hands on the feet, so that the buttons are seen. There are no gaps between the arms and the body, see the [constraints](../story.md#constraints).
- **On the scales** each piece unfolds into a gangly figure: a thin neck, shoulders wider than the hips, long thin arms and legs, big hands and feet. Nothing is cut there any more, so the arms and legs may be free.
- **The face**: two ball eyes of different sizes under heavy lids, thick red lips wider than the face with a dip in the middle, one tooth; when he is angry or talks, two rows of teeth.
- **The rest**: warm cream skin, three dark bent hairs of different length, an orange vest, four purple buttons in two rows of two, as many as the parts he asks for.

From the manner of the game: the thin neck, the lips, the teeth, the long limbs, the big hands. Kept away from on purpose: Klaymen's single tuft, red shirt and three buttons in a row, the ring on Willie Trombone's head, Klogg's claws and moustache. The clay and the light are the same as for the other customers.

### In Unity

[The lump, a fair cut, a bad cut, the worst cut that was tried](neverhood-9-unity.jpg), all from `Game.unity`. The order itself is in `Order.cs` and `Texts.cs`. In the grey scenes he is a grey lump.

- **The lump** is made by `RoundOne.cs`, a little different for every seed. It is plumper than in the mock-up, and the feet and hands are closer to the body. The surface is taken as one closed shell, so the cavities under the hands of the mock-up cannot appear.
- **His hair on the counter is straight**, three stubs of different length. A bent lock has air under it: the cut ended there too early, and the tip fell off as a crumb. On the scales the hair is bent, as in the mock-up.
- The pupils and the holes of the buttons are separate small objects on the piece that has their place.
- **The figures on the scales** are ready-made meshes from `Stage/Source~/sculpt_round.py`: five bodies and six heads, put together by `RoundFigure`. While the needle swings all four are bored. Then, below the error at which everybody nods, each has a pose of his own; above it the biggest is smug, the second bares his teeth, the smallest pouts, the other one is envious. **[proposal]**
- **The size** goes with the cube root of the share. Four figures fit into the frame, also at 6 / 8 / 12 / 74%, where the hair of the biggest reaches the upper beam. The result label covers the bodies of the two in the middle, not their faces.

How hard he is to divide, calculated on 2026-12-19 with the game's own cutting code, 20 shapes, 400 random angles, straight cuts, error `E`. The first look was measured again with the same script, so the rows can be compared with each other and not with the older numbers [below](#the-row-of-orders):

| Shape | In half through the centre | Worst tenth from | In quarters at equal widths | The same from the front |
|---|---|---|---|---|
| The first look | 7.5% | 13.5% | 21.9% | 25.3% |
| In the game now | 5.8% | 10.9% | 22.7% | 25.3% |

So he is no harder than before. Three cuts that do not cross gave four portions and no crumbs in 240 tries of 240 (24 shapes, 10 angles in the plane of the screen); a test repeats 36 of them. The script is not in the repository, and this is not player behaviour.

### The first look

In the game from 2026-12-18 to 2026-12-19: [the order](neverhood-1-order.jpg), [after a good cut](neverhood-2-good.jpg), [after a bad cut](neverhood-3-bad.jpg). A wide cream head, three pegs for hair, an orange vest with one big purple button. In the game the fingers, the fat lips and the heavy eyelid were lost, and he looked like a chicken. After playtest 2 Sergei asked for a customer closer to The Neverhood and sent a drawn poster of its three main characters and a sheet of fan art; both belong to other people and are not in the repository.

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

The hint at the bottom warns the player: "Три разреза, четыре куска" / "Three cuts, four pieces" (Sergei, 2026-12-18). In the story a fifth piece can grow into a fifth one whom nobody invited.

## The row of orders

| Order | Shares | Planned cuts |
|---|---|---|
| 4. Lion and mouse | 2:1 | 1 |
| 5. Husband and wife, the blanket | 1:1 | 1 |
| 6. Dragon with three heads | 1:1:1 | 2 |
| **7. The round one** | **1:1:1:1** | **3** |
| 8. Robbers | 3:2:1 | 2 |
| 9. Six kings | 1:1:1:1:1:1 | 3 |

Orders 5, 6 and 7 go up evenly: one, two, three cuts for two, three, four parts.

Calculated on 2026-12-18 on a simplified lump of 14 ellipsoids with the proportions of the mock-up, 300 random angles:

- **In half, blind through the centre**, as in [design.md](../design.md#what-is-cut): median error 4.5%, from 11.6% for the worst tenth. That is close to the crooked cheese and the blanket (5.1%).
- **In quarters, at equal widths of the silhouette**: median error 21.8%. A plain ellipsoid gives 18.8%, so he is a little harder than an even lump.

This is a calculation, not player behaviour, and the script is not in the repository.

The first shape in the game was measured the same way on 2026-12-18, 20 shapes: in half 9.3%, the worst tenth from 13.1% (120 cuts); in quarters at equal widths 17.3% at random angles (60 cuts) and 24.5% from head to foot (20 cuts). Three parallel cuts gave four pieces every time. So he is harder to halve than the mock-up promised, and about as hard to quarter.

## Rejected

| Idea | Why |
|---|---|
| Our usual customers with only a joke from the game | Did not look like The Neverhood even roughly (Sergei) |
| The black void and the land of the game as the background | The background stays ours (Sergei) |
| A second customer: a long one, a beast, the author's hand, a headless one | He stays alone (Sergei) |
| Other items: a hole, a fruit, a lump of clay, a spare head, a cake for three guests | He himself was chosen (Sergei) |
| The new look as a long one: a drooping nose, an acorn cap, arms wound round him like ropes | Sergei chose the gangly one |
| The new look as a ball: the head is the whole body, on thin legs | Sergei chose the gangly one |
| One big button; three in a column; three odd ones | Sergei asked for several and chose four |
| A nose or ears for the gangly one | Claude left them out: without them he is closer to the game |

The pictures of the rejected variants are in the commits `a70119c`, `d096c20` and `a61f3a2`; of the new look, in `e6fd372` and `fc8b856`.

## Rights

According to articles and a fan wiki, the rights to The Neverhood belong to Electronic Arts; there is no official confirmation **[not verified]**. Its characters, names, music and pictures would need permission. This order takes none of them: the customer and the joke are our own, only the manner is a tribute, and nothing was copied from the game's files.

## Sources

[Hardcore Gaming 101](https://www.hardcoregaming101.net/neverhood-the/) (also the screenshots), [Wikipedia](https://en.wikipedia.org/wiki/The_Neverhood), [CzechCrunch](https://cc.cz/stacily-tri-tuny-plasteliny-a-vzniklo-nejdelsi-rihnuti-v-historii-tahle-hra-byla-pritom-nejdriv-propadak/), [Neverhood Wiki](https://neverhood.fandom.com/wiki/The_Neverhood) (the rights).
