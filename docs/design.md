# How the game behaves now

The whole game in the agreed look is [`Game.unity`](#the-game-in-the-agreed-look). Before it there are two grey scenes. `Prototype.unity` is the first prototype: one cheese, one cut, divided in half; it is kept for the first playtest. `Progression.unity` is [the whole game in a row](#the-whole-game-in-a-row). The idea of the whole game is in [brief.md](brief.md).

All the numbers below come from the scene, not from the code. To change them, see [architecture.md](architecture.md#where-to-change-the-numbers).

## One attempt

This is `Prototype.unity`.

1. The cheese hangs in front of the camera; the scale is below the frame.
2. The right button rotates the cheese from anywhere on the screen. Dragging the height of the screen turns it by 300°.
3. The left button is the knife, also from anywhere. While it is held, a dashed trail follows the mouse. Outside the cheese only a tail a third of the screen height long remains; inside, the whole trail is visible.
4. The cut happens by itself as soon as the knife has entered the cheese from outside and come out on the other side. There is no need to release the button. The line can be straight or curved.
5. There is no cut if the button is released inside the cheese, if the swipe starts inside, or if it would take off less than 2%: that is an accidental graze of the edge. After a graze the swipe can continue.
6. The cut follows the trail exactly, along the line of sight, and cannot be undone. The pieces move apart (0.35 s), hang (0.35 s) and travel to the scale (0.8 s) cut side down; for a curved cut, its average direction is used. The camera moves down to the scale with them.
7. The scale swings. The first push is random and does not give away which piece is heavier.
8. After 2.4 s the shares, the error and the "Again" button appear; the button gives the next shape. The scale is still swaying slightly at this point.

The trail is smoothed a little to hide a shaky hand, and the cut uses the same smoothed line the player sees. If the line crosses itself, the loop is dropped: a plug cannot be cut out of the middle.

The knife becomes available when the camera has reached the cheese.

The tilt of the scale is exaggerated so that a small difference is visible too: it grows as the square root of the difference in shares and stops at 14° when the difference is 30 percentage points (65:35).

Scoring: `E = 1 − Σ min(share, goal)`. The grey scenes have no points; `Game.unity` has, see [leaderboard.md](art/leaderboard.md#points). The grey scenes show `E` itself; `Game.unity` shows the accuracy, `max(0, 1 − 2E)`, see [ui.md](art/ui.md#the-result-label). The points, the reactions and the customers' lines count `E`.

## The whole game in a row

Scene `Progression.unity`: nine orders, the epilogue and the list of errors, all in grey. The code keeps the table of orders in `Order.cs`; the row is the one in [story.md](story.md#orders). The cut itself works as described above. What is different:

1. The order is written at the top: number, customers, what they ask for. Below are the planned cuts left, the pieces made and needed, and a hint.
2. An order has 1, 2 or 3 planned cuts, and [more if there are not enough pieces](#when-the-cutting-ends). After a cut that is not the last, the pieces open for a moment, close again and leave a thin seam. They stay in place and rotate together. **[proposal]**
3. One swipe cuts every piece it passes. It must cross the whole item, not one piece: the seams do not count as outside. Every cut needs a new press of the button.
4. The 2% for a graze is counted from the whole item, over all pieces. A piece that would lose less than 0.2% of the item stays whole; specks under 0.05% are thrown away.
5. After the last cut everything goes to be weighed by itself. 1:1 orders use the two pans. In the others every customer has their own [kitchen scale](#kitchen-scales).
6. Each label shows who it is, the share received and the share owed. Pieces are handed out in the way that gives the smallest error; equal shares go from left to right. Extra pieces lie on the table with their own label and count as an error.
7. "Next" starts the next order. In the epilogue there is no scale, percentage or score: the cut Moon hangs for 2 s, then the nine errors and "Again" appear. "Again" gives new shapes.

In Play Mode, here and in `Game.unity`, the keys 1–9 open an order and 0 opens the epilogue; the minus does nothing any more. Orders that were skipped have no error in the list.

### When the cutting ends

The item goes to be weighed when both are true **[proposal]**:

- the planned cuts are made;
- there is a piece for every customer.

Two cuts that cross give four pieces, two that do not cross give only three. With three pieces for four musketeers the line at the bottom says that there are not enough pieces, and the player cuts on, as many times as it takes.

- A piece under 2% of the item is a crumb and does not count. It is the same 2% as for a graze.
- If there are enough pieces early, the planned cuts still have to be made. One cut can break a hill or a corner off as a separate bit, and without this rule such a bit would end the order and go to a customer.
- The epilogue has no customers: one cut ends it.
- In [order 7](art/neverhood.md#why-three-cuts-and-not-two) all three cuts are obligatory (Sergei, 2026-12-18), so this rule needs no exception. Three cuts that do not cross give exactly four pieces. Two that cross give four already, and the third makes at least a fifth, which goes to nobody and counts as an error. **[proposal]** A hint at the bottom warns the player.

### Kitchen scales

The mark at the top of the dial is the share this customer is owed: 2/3 for the lion, 1/3 for the mouse. The needle on the mark means exactly the fair share, to the left is too little, to the right too much.

The angle is `150° × d / (|d| + 15)`, where `d` is the difference from the fair share in percentage points. **[proposal]** A small mistake is exaggerated, and 150° is never reached, so a bigger mistake always shows as a bigger angle:

| Difference, percentage points | 1 | 5 | 10 | 15 | 30 |
|---|---|---|---|---|---|
| Needle | 9° | 38° | 60° | 75° | 100° |

Before the pieces land, the needle shows "nothing received". When the piece lands, the needle swings with a random push, and the shares appear after the same 2.4 s as with the pans. The numbers are in `Dial.cs`, the swing is on the `KitchenScale` prefab.

### What is cut

| Item | Shape | Blind cut through the centre, divided in half: median error |
|---|---|---|
| Even cheese | Almost even wheel with eyes | 0.6% |
| Crooked cheese | A chunk of a wheel, as [below](#the-shape-of-the-cheese) | 5.1% |
| Blanket | Thick sheet with folds, one corner turned over | 5.1% |
| The round one | One solid lump: no neck, arms pressed to the sides, hands on the feet | 5.8% |
| Nugget | Long lump with flat faces, one thick end and low knobs all over; its pieces are laid on the cut, like cheese | 8.2% |
| Island | Flat land, a mountain to one side and a hill | 14.3% |
| Moon | Ball covered with craters of three sizes with raised rims, and one chipped place | 1.1% |

Measured on 2026-12-18 outside the editor: 72 cuts of the blanket and of the island, three random straight cuts per shape, and 200 cuts of each cheese, one per shape. The nugget and the Moon were remade after playtest 1 and measured again the same day, six cuts per shape: 4800 cuts of the nugget and 1200 of the Moon. As a check, 1200 cuts of the island gave 14.6%. The measuring script is not in the repository. This is a calculation, not player behaviour. The nugget and the island are never divided in half in the game, so read their numbers only as "how lopsided it is". The round one got a new shape on 2026-12-19 and was measured separately, 400 cuts, 20 shapes; he is divided in four, not in half, see [neverhood.md](art/neverhood.md#in-unity).

- The nugget was first 5.4%, no harder than crooked cheese, so one end was made thicker: 8.6%. The knobs, added to make it look like gold, changed almost nothing: measured again in the same way, the nugget without them has 8.4%.
- The first Moon, with twelve craters without rims in random places, was 1.9%. Now there are 26, spread evenly over the whole ball. The Moon is not weighed, so this changes nothing for the player.
- The pirate ship, which the nugget replaced, was 23.6%, and most cuts at random angles left loose bits of sail.
- **No gaps in the silhouette.** The cut ends as soon as the knife comes out, if at least 2% is cut off by then. Random straight swipes that ended in a gap with more of the item ahead, from the starting view: the ship 73 of 206, the nugget with knobs 0 of 800 (without them 0 of 223), the island 0 of 202. From random sides: the nugget with knobs 1 of 800 (without them 0 of 423), the island 3 of 414, the blanket 1 of 395. The crooked cheese: 1 of 470 from the starting view, with a tiny edge ahead, and 0 of 470 from random sides. The round one with the new shape, random straight lines from the starting view: 23 of 2000; the shape before it gave 20 of 2000 in the same script. Every line from head to foot within 0.08 of his middle is clear, and the lines that make four equal parts lie at about 0.06, 0 and 0.06; a test checks this.

## The game in the agreed look

Scene `Assets/_Project/Stage/Game.unity`, put together from the test scenes. The orders, shares, cuts, items and the rule for [when the cutting ends](#when-the-cutting-ends) are the same as in `Progression.unity`. What is different:

1. **The motion** is the one of [animation.md](art/animation.md): the item falls on the counter, the player marks the line, the Sir saws along it, the hands bring the scale, the customers react. Every customer has a [kitchen scale](#kitchen-scales), pairs too; the two pans are only in the grey scenes and in `TwinsMotion.unity` ([decision 79](decisions.md)). A pair stands as far apart as the outer two of three customers, or the result label would cover the pieces.
2. **The customers** stand on both sides of the item, and behind their own scale when it is weighed. While they wait they blink and look at the item, while the knife moves they watch it. Those in the back row cannot reach the counter, so they wait with crossed arms and touch the hat (two musketeers, the safecracker, a king) or with their hands on their hips and twirl the moustache (another king). The two musketeers do it in turn, half a loop apart. The poses are in `Assets/_Project/Stage/Scripts/Stances.cs`.
3. **The words** stand on the front of the counter. In orders 1, 5–9 and with the Moon the customers first say [a line](story.md#what-they-say-when-they-come), and the item falls only after it: 26 steps of the film (2.2 s) after they begin to come up, 38 (3.2 s) if there is a small line below. A click of the left button cuts the line short. The numbers are a **[proposal]**. Then come the task, a [small knife](art/hints-and-cuts.md) for every planned cut, the fractions for unequal shares. If somebody has nothing, "Not enough for everyone" says how many pieces there are.
4. **The result**, in this order: the percentages, the big label "96,7 % точно" / "96.7% fair" in the centre ([ui.md](art/ui.md#the-result-label)), the [bit of receipt](art/leaderboard.md#screens) with the points, the [customers' line](art/verdicts.md), the button.
5. **The reactions** have the limits of decision 58. With more than two customers each reacts to their own share: whoever is owed more looks for the one who got the most too much, and whoever has about the right share looks on. **[proposal]**
6. **Order 7**: every piece of the round one grows into a [gangly figure](art/neverhood.md#in-unity), as large as the piece. **[proposal]** for the moment when it happens, when the scale has begun to swing, and for who makes which face.
7. The scales stand on the counter itself: the cutting board leaves before they come and is back for the next order. Extra pieces fall on the board and leave with it. They still count as an error.
8. The time of day changes every three orders: 1–3 are in the morning, 4–6 in the day, 7–9 in the evening. The night comes only with the Moon. The [gifts](story.md) of everybody who has left stand on the shelves.
9. The same customers' line does not come back until all the others of its step have been said.
10. The nugget has its own metal material, `StageGold.mat`; everything else that is not cheese is plain clay.

11. The receipt has two buttons: "Again" starts order 1 at once, "Main menu" goes back to the menu. Both give new shapes and keep the best games.

Not there yet: the [transition](art/animation.md#transition-between-customers), instead of which the customers sink behind the counter; the loading screen of the [main menu](art/main-menu.md#in-unity).

## The shape of the cheese

| Setting | Value | What it does |
|---|---|---|
| `flattening` | 0.4 | Height relative to width |
| `unevenness` | 0.1 | How far the outline is from a circle |
| `slope` | 0.7 | One side is thicker than the other |
| `swelling` | 0.12 | Swellings of the top and the bottom |
| `sides` | 2 | Sides sliced off with a knife: there the flesh is seen |
| `nearestSide`, `farthestSide` | 0.2 and 0.6 | How far from the middle a side is sliced |
| `eyes` | 30 | Round holes |
| `smallestEye`, `largestEye` | 0.09 and 0.24 | Their radius |
| `volume` | 4.2 | All shapes have the same volume |
| `cell` | 0.055 | Mesh detail: 20,000 to 45,000 triangles |

Lengths are relative to the radius of the wheel. The first order uses `CheeseShape.Even`: a whole wheel, no sliced sides, almost no slope.

- **Every cheese is different.** The shape is built from a number while the game runs; the first number is random at every start. The outline, the thick side, the sliced sides and every eye come from it. The same number gives the same cheese.
- **No hidden cavities.** Every eye opens to the outside, so the volume can be judged by eye. The eyes on a cut are the real holes the knife went through, not a picture.
- **The cheese is convex**, apart from the eyes. A wheel with a missing wedge looked good too, but its gap stopped the knife halfway, like the ship's masts.
- The first sliced side looks towards the player, up to 35° to the left or right. The cheese is tilted by 35°, so the rind and the flesh are both seen.

## Why the shape is so crooked

Measured on 2026-12-18: 200 shapes, a random viewing angle, one vertical cut. Error in percent of the cheese. The measuring script is not in the repository: if the shape changes, the measurement has to be written again.

| Shape | Blind, through the centre of the screen: median / worst 10% | Equal halves of the silhouette: median / worst 10% |
|---|---|---|
| Almost even wheel | 0.6 / from 1.6 | 1.6 / from 5.3 |
| **Chosen** | **5.1 / from 13.5** | **3.6 / from 8.6** |
| The smooth lump before it | 5.6 / from 14.8 | 3.1 / from 7.4 |

- With an even wheel you can ignore the cheese and still get it almost right. There is no room for skill.
- With the chosen shape, looking carefully is clearly better than cutting blind. Rotating should be better still **[not verified on people]**.
- The cheese rotates around the centre of its bounds, not its centre of mass; otherwise the centre of the screen would be a hint.

The measurement covers straight cuts. A curved cut can go around a thick place, and its effect on accuracy is **[not verified]**.

This is a calculation of simple strategies, not player behaviour. The [playtest](playtests.md) checks that.

## What this changes in the brief

- **The points have no threshold.** The formula in the brief is replaced by decision 41 in [decisions.md](decisions.md); the new one is in [leaderboard.md](art/leaderboard.md#points).
- **Order 1 (the almost even wheel)** will be very easy. That is good for learning, but nothing to boast about.
- **Extra pieces** did not appear once in 400 single straight cuts. This has not been counted for curved ones. They will matter once there are repeated cuts.
