# Animation

**Status: under discussion.** One topic at a time. Only what is listed under "Agreed" is approved by Sergei.

## Agreed

- **Everything moves in steps, 12 times per second** (Sergei, 2026-12-18): the customers, the cheese and the knife, as in a puppet film. Chosen from two moving mock-ups side by side; the other one kept the cheese and the knife smooth.

- **The transition: the lump is torn by hand** (Sergei, 2026-12-18), not chopped with a knife. Customers who stand apart are torn apart; a customer with one body is pulled out of the lump in one piece. The motion is approved on two examples: [twins to the dragon](animation-1-dragon.jpg), 5 s, and [tearing in two](animation-2-tear.jpg), 4.8 s. Every change is made by the Sir's hands: nothing grows or lands by itself except the cheese.

- **The Sir's hands: a plump cream glove** (Sergei, 2026-12-18) with three thick fingers and a thumb, stitching on the back, a rolled white cuff and a sleeve with folds. Rejected: a slimmer hand with four fingers.

- **Customers wait in a big manner, nod quietly at equal shares, and play a mistake big** (Sergei, 2026-12-18): [storyboard](animation-3-reactions.jpg).

- **The knife goes with the mouse** (Sergei, 2026-12-18) and cuts the cheese during the swipe, with a dent, a gap behind the blade and threads between the pieces: [frames](#the-cut).

## What this means for the code

- **[proposal]** The mouse is read every frame and only the picture is stepped. The cut follows the real path of the mouse, so stepping does not make the cut less accurate.
- **[proposal]** All objects share one 12 per second clock, so they change on the same frame.
- **[not verified]** How turning the cheese at 12 steps per second feels over a whole game. Watch for it in the [playtest](../playtests.md).

## Transition between customers

The lump stretches into a thin neck, sticks for two frames and snaps. The knife stays the player's tool. Rejected: chopping the lump with a knife.

**Agreed** (Sergei, 2026-12-18). 58 frames, 4.8 s: [storyboard](animation-2-tear.jpg). The generals in it are only stand-ins for a transition from two to two: they are no longer in the game, see [customers.md](customers.md).

| Frames | What happens | The Sir's hands |
|---|---|---|
| 0–2 | The twins wait | not visible |
| 3–6 | They notice the hands and take fright | open, fingers moving |
| 7–11 | Pushed together into one lump | grab from the sides |
| 12–21 | Three squeezes, two frames each: from the sides, from above, twisted. New colours come in as streaks, shallow finger marks stay | grip, let go, grip |
| 22–29 | Pulled apart: stuck on 25–26, then a neck, then a sagging thread | grip |
| 30–31 | Snap, the ends jump back | let go |
| 33–36 | New figures are pulled up by the head | pinch |
| 39–45 | Caps are put on, the head sinks under the push | hold the cap, let go |
| 46–51 | The cheese falls and bounces | gone |

The hand has four poses: open, press, grip, pinch. The knife hand will follow the same look.

What changed from the [first draft](clay-6-transition.jpg):

| Problem | Change |
|---|---|
| The lump turned from plum to black and white in one frame | The new colours are kneaded in as streaks, more with every squeeze |
| The tear could not be seen | Seven frames of pulling before the snap |
| The kneading was six equal squeezes | Three different poses, each held for two frames: from the sides, from above, slantwise |
| The eyes rolled on every frame | The eyes hold a pose, sink into the lump at the second squeeze and pop out in the new customers |
| The new customer on the right went dark | Things in flight cast no shadow, and the cheese never casts one on the customers |
| The Sir's sleeve merged with the lump | The sleeve must differ in colour from the customers; here it is `#2B2440` |

### Twins to the dragon

**Agreed** (Sergei, 2026-12-18). 60 frames, 5 s: [storyboard](animation-1-dragon.jpg). The dragon has one body, so the lump is not torn: two necks are pulled out of it. The dragon in the mock-up is a stand-in for the motion; its look is decided in [customers.md](customers.md).

| Frames | What happens |
|---|---|
| 0–21 | As in the common part above; green and cream are kneaded in |
| 22–30 | The Sir pinches the top in two places and pulls; the necks stick on 26–27 |
| 31–34 | He lets go, the necks spring back, and the faces and paws pop out |
| 35–36 | Horns are pinched out |
| 37–39 | Three spikes on each neck, one per frame |
| 42–46 | The heads notice each other and are startled |
| 46–51 | The cheese falls, both heads look at it |

Still to make, by the same rules, once these customers are drawn: the dragon to four musketeers, the musketeers to a huge lion and a tiny mouse. The order is in [story.md](../story.md).

## Customers waiting and reacting

Chosen by Sergei on 2026-12-18 from two manners shown side by side, a quiet one and a big one. Storyboard, one row per scene: [waiting and reactions](animation-3-reactions.jpg).

| Scene | Manner | Left customer | Right customer |
|---|---|---|---|
| Waiting, 72 frames, loops | big | Drums fingers, 8–29; stretches to look over the cheese, 38–53 | Leans in and sniffs the cheese, 14–31; licks lips, 36–41; rubs hands, 44–61 |
| Equal shares, 36 frames | quiet | Both turn to each other, 9; smile, 11; nod twice, 16–21; look back at their pieces, 27 | the same |
| A little off, 36 frames | big | Has less: reaches for the other's piece, 10–16; pulls back and tries again, 22–26 | Has more: covers the piece with both hands from 13, slaps the reaching hand, 23–26 |
| Far off, 36 frames | big | Has much less: clutches at the head, 6–13; sinks behind the counter, 11–15; rises glaring, 23–29 | Has much more: laughs from 10 to the end |

So a good cut gets a calm nod, and a bad cut gets the comedy.

In the approved mock-ups:

- The first 6 frames after the scale stops, 0.5 s, everybody holds still. Then the reaction starts.
- The two customers do not move in step, except when they nod together.
- A happy open mouth is a wide grin with teeth and a tongue. A round mouth reads as fright.

**[proposal]**, not shown yet:

- A reaction can be interrupted by the "next" button.
- The other customers react by the same four scenes, each with their own gestures.

## The cut

**The knife goes with the mouse** (Sergei, 2026-12-18): the glove with the knife is at the cursor, and the cheese opens during the swipe. Rejected: drawing the whole line first and then pushing the knife through along it.

Frames of the approved mock-up, 12 per second, and the [storyboard](animation-4-cut.jpg): the last cut in rows 1 and 2, a cut that is not the last in row 3, a button released inside the cheese in row 4.

| Frames | What happens |
|---|---|
| 3–8 | The button is pressed: the hand with the knife comes to the cursor. The customers stop fidgeting and look at the knife |
| 9–11 | The knife touches the cheese: a dent, the whole cheese flattens to 86% of its height |
| 12 | The blade goes in, the cheese springs back |
| 12–20 | The blade moves with the mouse, the gap opens behind it. The customers strain |
| 21 | The knife is through: the cheese jumps up, crumbs fall, the customers gape |
| 21–23 | The pieces hold still, with only a gap between them |
| 24–30 | **Last cut:** the pieces part slowly, three threads of cheese stretch and snap one by one |
| 31–33 | **Last cut:** the pieces land, flatten, bounce once; the customers hop from the blow |
| 21–30 | **Not the last cut:** the pieces open, close again and leave a thin seam, as in [design.md](../design.md#the-whole-game-in-a-row) |

If the button is released inside the cheese **[proposal]**, the knife tugs twice, jerks out upwards and the cheese closes behind it without a mark, 8 frames. The customers breathe out.

What follows from this choice:

- **[proposal]** The hand is on the screen only while the button is held. While the player turns and judges the cheese, nothing covers it.
- **[proposal]** The hand comes from the lower right and the blade points up and to the left, so the line stays visible next to it.
- **[proposal]** In the mock-up the mouse itself slows down in the cheese. A real swipe can be faster, so inside the cheese the picture of the knife may lag 1–2 steps behind the cursor. The cut is still computed from the mouse.

## The scale

**Waiting for Sergei's choice** between two ways to hold the tension, shown side by side on the two pans and on the kitchen scales:

- **A. Honest swinging.** The scale swings and dies out at the answer, as in the grey prototype.
- **B. A false calm [proposal], recommended.** The swinging dies out exactly level, everybody freezes, and then the scale drops to the answer with a knock. On equal shares it only twitches and stays level, so the pause gives nothing away.

| Frames, A | Frames, B | What happens |
|---|---|---|
| 3–12 | 3–12 | The pieces drop from above, not together: the left one lands on 8, the right one on 10 as the scale comes back. Each bounces once |
| 8–34 | 8–27 | Swinging. Both customers turn their heads after the lower pan, like at a tennis match |
| 34–38 | 27–40 | Freeze: the customers lean in and stare. In B the scale trembles slightly, one gulps, a drop of sweat runs down |
| 38 | 41–44 | The answer. In B the scale twitches the other way, drops too far and settles in 3 frames |
| 44 | 47 | The reaction starts, as in [the table above](#customers-waiting-and-reacting) |

- Both last 6 s in the mock-up together with the reaction. B brings the answer 3 frames later than A, 0.25 s.
- **Kitchen scales:** the same timing, but the needles do not stop together: each next customer gets the answer 2 frames, 0.17 s, after the one before. In B the needles freeze on the green mark.
- **[proposal]** At the kitchen scales a customer cannot sink behind the counter: their own piece hides them. They duck a little and come back.
- **[proposal]** The percentages appear together with the reaction, not before it. How they appear is the UI motion topic.
- The lion and the mouse here are the draft looks from [customers.md](customers.md).

## Topics

| Topic | Status |
|---|---|
| Frame rate | agreed |
| Transition between customers | agreed |
| Customers waiting and reacting | agreed |
| The cut | agreed |
| The scale | under discussion |
| Finale: night and the Moon | not started |
| UI motion | not started |
