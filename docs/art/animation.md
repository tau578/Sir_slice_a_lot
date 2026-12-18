# Animation

**Status: the motion is agreed (Sergei, 2026-12-18).** All of it was approved from moving mock-ups with the twins as the example. Small details marked **[proposal]** were not confirmed separately. What is still to be drawn is in the [list for production](#list-for-production). Order 1 with the twins is built in Unity as a [test scene](#the-test-scene-in-unity); after it Sergei asked for a cheese that is smooth until the cut.

## Agreed

- **Everything except the whole cheese moves in steps, 12 times per second** (Sergei, 2026-12-18): the customers, the Sir's hands, the knife, the cut pieces, the scale and the lettering, as in a puppet film.

- **Until it is cut, the cheese moves smoothly, on every frame of the screen** (Sergei, 2026-12-18): turning and giving way under the knife. Right after the cut it switches to 12 steps per second: the pieces, the threads and the crumbs go in the poses of the mock-ups. **[proposal]** Falling in is smooth too, because it is before the cut. In the mock-ups the cheese was stepped all the time; in the [test scene](#the-test-scene-in-unity) that looked jerky to Sergei. Everything smooth was tried next and looked too fast, then the cheese smooth from beginning to end.

- **The transition: the lump is torn by hand** (Sergei, 2026-12-18), not chopped with a knife. Customers who stand apart are torn apart; a customer with one body is pulled out of the lump in one piece. The motion is approved on two examples: [twins to the dragon](animation-1-dragon.jpg), 5 s, and [tearing in two](animation-2-tear.jpg), 4.8 s. Every change is made by the Sir's hands: nothing grows or lands by itself except the cheese.

- **The Sir's hands: a plump cream glove** (Sergei, 2026-12-18) with three thick fingers and a thumb, stitching on the back, a rolled white cuff and a sleeve with folds. Rejected: a slimmer hand with four fingers.

- **Customers wait in a big manner, nod quietly at equal shares, and play a mistake big** (Sergei, 2026-12-18): [storyboard](animation-3-reactions.jpg).

- **The knife goes with the mouse** (Sergei, 2026-12-18) and cuts the cheese during the swipe, with a dent, a gap behind the blade and threads between the pieces: [frames](#the-cut).

- **After the last cut the pieces do not fall: they sink onto the scale the Sir puts under them** (Sergei, 2026-12-18), calmly, without blows or jerks: [storyboard](animation-8-to-scale.jpg).

- **The scale swings honestly** (Sergei, 2026-12-18) and dies out at the answer, with no false stop: [frames](#the-scale).

- **The Sir unscrews the Moon like a bulb** (Sergei, 2026-12-18): it flickers, goes out and lights up again in the hands: [storyboard](animation-5-moon.jpg).

- **The lettering is modelled from lumps of clay** (Sergei, 2026-12-18), in the same 12 steps per second: [storyboard](animation-7-lettering.jpg).

## What this means for the code

- **[proposal]** The mouse is read every frame and only the picture is stepped. The cut follows the real path of the mouse, so stepping does not make the cut less accurate.
- **[proposal]** All objects share one 12 per second clock, so they change on the same frame. The whole cheese goes by the same clock with fractions, so it stays in time with the rest. It switches to steps when the knife on the screen comes out, up to three steps after the mouse in a fast swipe.
- **[not verified]** How the smooth cheese looks next to the stepped knife: the gap opens in steps together with the blade. Watch for it in the [playtest](../playtests.md).

## The test scene in Unity

`Assets/_Project/TwinsMotion/TwinsMotion.unity`: order 1 from the falling cheese to "next", the cheese smooth until the cut and the rest in 12 steps per second. How it is built: [architecture.md](../architecture.md#the-test-scene-of-the-motion).

It was played by a script with simulated mouse events: turning, a release inside the cheese, a slow swipe, one so fast that it crosses the screen in one step, a swipe past the cheese, and all three reactions, with the larger piece on the left and on the right for the strong one. The present version was played by the script at 60 frames per second: turning, a release inside the cheese, a slow and a one-step swipe, an even and a far off result, "next". The whole cheese changed on every frame, the pieces and the rest on every fifth; no errors in the console. Sergei decided to keep the switch from the smooth cheese to the stepped pieces (2026-12-18).

What differs from the mock-ups:

- The cheese does not bend around the blade. It is pressed flat as a whole for 1/6 of a second, then a dark gap follows the knife. A local dent needs a change in the cheese mesh or its shader.
- The size of the swing is the same, but the final tilt depends on the difference between the pieces.
- The limits of the reactions are wider than the first proposal of 2% and 8% (Sergei, 2026-12-18). **[proposal]** The new numbers: an error below 5% is even (up to 45:55), below 15% a little off (up to 35:65), from 15% far off. They go into the scene together with the new cut; until then it has 2% and 8%. Moving 15% to 10% is proposed in [verdicts.md](verdicts.md#together-with-the-reactions-proposal), so that the gesture changes together with the customers' line.
- "Off by 4%" stands where the receipt will be. The font is the one of the prototype.
- After "next" the same twins get a new cheese: the transition between customers is not in the test.
- There is no shop, only the counter. The cheese is yellow, as in the whole game.

Seen in the pictures: when the knife comes from the left or goes sideways, the sleeve covers the cheese while the player is aiming. From above, as in the mock-up, the line stays visible.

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

Still to make, by the same rules, now that the looks are approved in [customers.md](customers.md#who-they-are): the dragon to four musketeers, the musketeers to a huge lion and a tiny mouse. The order is in [story.md](../story.md).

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

**The other customers react by the same four scenes** (Sergei, 2026-12-18, [decision 37](../decisions.md)). After a bad cut each group has one gesture of its own: [customers.md](customers.md#reactions-by-pose). These gestures are drawn as still pictures, not as motion. Waiting, the nod and the small mistake are drawn only for the twins.

**[proposal]**, not shown yet:

- A reaction can be interrupted by the "next" button.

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
| from 24 | **Last cut:** the pieces part slowly and stay in the air, see [From the cut to the scale](#from-the-cut-to-the-scale). In rows 1 and 2 of the storyboard they still fall on the counter: that end is replaced |
| 21–30 | **Not the last cut:** the pieces open, close again and leave a thin seam, as in [design.md](../design.md#the-whole-game-in-a-row) |

If the button is released inside the cheese **[proposal]**, the knife tugs twice, jerks out upwards and the cheese closes behind it without a mark, 8 frames. The customers breathe out.

What follows from this choice:

- **[proposal]** The hand is on the screen only while the button is held. While the player turns and judges the cheese, nothing covers it.
- **[proposal]** The hand comes from the lower right and the blade points up and to the left, so the line stays visible next to it.
- **[proposal]** In the mock-up the mouse itself slows down in the cheese. A real swipe can be faster, so inside the cheese the picture of the knife may lag 1–2 steps behind the cursor. The cut is still computed from the mouse.

## From the cut to the scale

**The pieces sink onto the scale** (Sergei, 2026-12-18): [storyboard](animation-8-to-scale.jpg). After the last cut they do not fall on the counter. They stay in the air, where the cheese hung before, and the Sir puts the scale under them. Everything here is calm: no blows, no jerks, no frightened or angry faces.

Frames of the approved mock-up, 12 per second, numbered as in the storyboard. The knife comes out 2 frames before frame 0.

| Frames | What happens |
|---|---|
| 0–9 | The pieces part slowly, three threads of cheese stretch and snap one by one. The task is squashed into the counter |
| 5–18 | The Sir's hands bring the scale from under the counter, over its front edge, and put it down quietly |
| 7–19 | The customers walk to the middle in small steps, looking at their pieces |
| 8–20 | The pieces drift to the sides and turn, each above its pan |
| 19–24 | The hands open and leave downwards |
| 18–26 | The pieces sink: the left one touches its pan on 25, the right one on 26. From here on it is [the scale](#the-scale) from its frame 8 |

- The pieces pass in front of the customers' faces for about 4 frames.
- **[proposal]** The kitchen scales come the same way, the whole row at once, and each piece sinks onto its own scale. Not drawn.
- In the prototype the pieces also hang after the cut and then travel to the scale, see [design.md](../design.md#one-attempt); there the camera follows them, here it stands still.

Rejected (Sergei, 2026-12-18): the scale banged down so that the pieces and the customers were thrown to their places, and hands that grabbed the pieces while frowning customers hauled the scale up, both as too aggressive; the pieces lifted from the counter on open palms while smiling customers brought the scale.

## The scale

**Honest swinging** (Sergei, 2026-12-18): the scale swings and dies out at the answer. Rejected: a false calm, where the scale first stops exactly level and then drops to the answer.

Frames of the approved mock-up, 12 per second, and the [storyboard](animation-6-scale.jpg), with the kitchen scales in the last row:

| Frames | What happens |
|---|---|
| up to 8 | The pieces touch the pans, see [From the cut to the scale](#from-the-cut-to-the-scale). In the storyboard they still drop from above and bounce: that beginning is replaced, and the first swing is softer |
| 8–34 | Swinging, each swing smaller. Both customers turn their heads after the lower pan, like at a tennis match |
| 34–38 | The last small swing. The customers lean in and stare |
| 38 | The scale stops at the answer |
| 44 | The reaction starts, as in [the table above](#customers-waiting-and-reacting) |

- Two pans and kitchen scales have the same timing. On the kitchen scales the needles start and stop together, the pieces touch them 1–2 frames apart.
- **[proposal]** At the kitchen scales a customer cannot sink behind the counter: their own piece hides them. They duck a little and come back.
- **[proposal]** The percentages appear together with the reaction, not before it. How they appear: [UI motion](#ui-motion).
- The lion and the mouse in the mock-up are drawn after the drafts; the approved looks are in [customers.md](customers.md#who-they-are).

## Finale: the Sir takes the Moon down

The epilogue from [story.md](../story.md#turning-points-proposal): night, everyone has left, the cheese has run out, the mouse points at the Moon.

**The Sir unscrews the Moon like a bulb** (Sergei, 2026-12-18): [storyboard](animation-5-moon.jpg). Rejected: cutting the thread it hangs on, so that it falls and bounces off a roof.

Frames of the approved mock-up, 12 per second, 6 s:

| Frames | What happens |
|---|---|
| 0–13 | The mouse looks at the player, at the empty counter, then points up |
| 15–21 | Both hands rise from below, reach into the sky and take the Moon |
| 22–34 | Three turns, with a new grip after each. The Moon flickers, dimmer each time |
| 35–37 | It comes off and goes out: the whole scene is dark, the mouse's eyes are wide. An empty bulb holder stays in the sky |
| 38–47 | The Moon blinks and lights up again in the hands, and grows on its way to the place of the cheese |
| 48–52 | It sways and stops; the hands leave downwards |
| 48–71 | The mouse grins and rubs its hands. The player can turn the Moon and cut |

**[proposal]**:

- The Moon is already in the sky during the last orders, in the same place, so the player has seen it before the mouse asks.
- The glow around it leaves the sky together with it.
- When the Moon stops, its craters and the chipped area face the player, and its own glow almost goes out, or the relief cannot be seen.

The stall, the town and the mouse in the mock-up are stand-ins: the chosen timber stall is in [art.md](../art.md#agreed), the approved look of the mouse in [customers.md](customers.md#who-they-are). The stall with green tiles in the other mock-ups on this page is out too; only the motion counts. The flying saucer with the galaxy, order 9, is not drawn yet.

## UI motion

What is on the screen and when is agreed in [ui.md](ui.md#screens); this page is only about how it moves.

**The lettering is modelled** (Sergei, 2026-12-18): [storyboard](animation-7-lettering.jpg), the new order in rows 1 and 2, the result in rows 3 and 4. Every letter is a lump of clay that drops on the counter, is pressed flat and becomes a letter: ball, pancake, too tall, letter, one frame each, 12 steps per second like everything else. To leave, a line is squashed into the counter in 3 frames. Rejected: lines that fade in smoothly and percentages that run up from 50%.

| Moment | What happens |
|---|---|
| The cheese has landed | The task, two letters per frame from left to right, 0.75 s for "Двоим поровну" |
| After the line | A dash for each cut left is pressed in |
| After the dash, order 1 only | The mouse hints; they are squashed at the first press of the knife |
| Four frames after the knife comes out, when the hand no longer covers it | The dash breaks in two and falls, 4 frames |
| The pieces part after the last cut | The task is squashed |
| The scale has stopped, the reaction starts | The left percentage, 3 frames later the next one |
| 7 frames after the first percentage | The error. Now it is printed on a bit of receipt from under the scale, see [leaderboard.md](leaderboard.md#screens); how the paper moves is not drawn |
| 11 frames after the first percentage | The button: a ball, a pancake, a button |
| "Next" pressed | Everything is squashed at once |

**[proposal]**, in the mock-up but not confirmed separately:

- The button answers on the same frame as the mouse and does not wait for the 12 per second clock: lighter under the cursor, darker, smaller and lower when pressed.
- "Next" works from the moment the button appears, even if the reaction is not over.
- The cream glove passes over the cream letters at the end of a cut from top to bottom, and for about 5 frames the task is hard to read. It is not needed at that moment.
- Nothing on the screen loops, blinks or calls for attention by itself.
- With six percentages all six land within 1 s, so they are one frame apart or two.

## List for production

Everything that moves, collected from this page and its neighbours. "Approved" means that Sergei has seen it move. "Picture" means an approved still picture without motion. "Not drawn" needs a mock-up or a decision first. Frames are at 12 per second.

### One order

| No. | Animation | Frames | State |
|---|---|---|---|
| 1 | Waiting: one loop for each customer, not in step with the others | 72, loops | Twins approved, the others not drawn |
| 2 | The player turns the item | while the button is held | Smooth, in the test scene |
| 3 | The hand with the knife comes to the cursor | 4 | [Approved](#the-cut) |
| 4 | Dent, the blade goes in, the gap opens behind it | as long as the swipe | Approved |
| 5 | The customers while cutting: watch, strain, gape | with 3–4 | Twins approved |
| 6 | A cut that is not the last: the pieces open and close, a seam stays | 10 | Approved |
| 7 | Cancelled cut: the knife jerks out, the cheese closes | 8 | In the mock-up, **[proposal]** |
| 8 | The last cut: the pieces part, threads snap | 10 | [Approved](#from-the-cut-to-the-scale) |
| 9 | The Sir puts the two pans on the counter, the pieces sink, the customers walk to the middle | 26, starts with 8 | Approved |
| 10 | The same with two, three, four and six kitchen scales | about the same | Not drawn |
| 11 | The two pans swing and stop; the customers follow with their heads | 30 | [Approved](#the-scale) |
| 12 | The needles of the kitchen scales swing and stop | 30 | Approved on two scales |
| 13 | Hold before the reaction | 6 | Approved |

### Reactions, by group

Each scene takes 36 frames and follows the [table above](#customers-waiting-and-reacting). The gestures after a bad cut are in [customers.md](customers.md#reactions-by-pose).

| No. | Group | Waiting | Nod | A little off | Far off |
|---|---|---|---|---|---|
| 14 | Twins | approved | approved | approved | approved |
| 15 | Dragon, two and three heads | not drawn | not drawn | not drawn | picture |
| 16 | Musketeers | not drawn | not drawn | not drawn | picture |
| 17 | Lion and mouse | not drawn | not drawn | not drawn | picture; at the scale they moved with the twins' gestures |
| 18 | Husband and wife | not drawn | not drawn | not drawn | picture |
| 19 | Robbers | not drawn | not drawn | not drawn | picture |
| 20 | Kings | not drawn | not drawn | not drawn | picture |
| 21 | Aliens | as the twins | as the twins | as the twins | as the twins; the antennae are not drawn |

### Between orders

| No. | Animation | Frames | State |
|---|---|---|---|
| 22 | Common beginning: fright, pushed into a lump, three squeezes | 22 | [Approved](#transition-between-customers) |
| 23 | Ending "torn apart", for customers who stand separately | 36 | Approved for two |
| 24 | Ending "pulled out of one lump", for the dragon | 38 | Approved for two heads |
| 25 | Endings for 3, 4 and 6 customers: how many tears, who is pulled out first | about 36 **[proposal]** | Not drawn. Also the dragon with three heads |
| 26 | The item falls in and bounces | 6, inside 23–24 | Approved for the cheese. Blanket, nugget and island: the same way **[proposal]** |
| 27 | A gift appears on the shelves in place of something sold, see [art.md](../art.md#agreed) | – | Not drawn |
| 28 | The flying saucer brings the aliens and lowers the galaxy in a beam | – | Not drawn. Also open: how the kings leave |

### Finale and screens

| No. | Animation | Frames | State |
|---|---|---|---|
| 29 | The aliens and the saucer leave, night, the mouse comes | – | Not drawn |
| 30 | The Moon is unscrewed and lights up in the hands | 72 | [Approved](#finale-the-sir-takes-the-moon-down) |
| 31 | The Moon is cut: as 3–8, the pieces stay in the air | 2 s in the prototype | Not drawn |
| 32 | The task, the dashes and the hints are modelled and squashed | 4 per letter, 9 for a line | [Approved](#ui-motion) |
| 33 | Percentages, then the button | 11–14 | Approved |
| 34 | The bit of receipt with the error and the points comes out from under the scale, see [leaderboard.md](leaderboard.md#screens) | – | Picture. It replaces the line with the error in 33 |
| 35 | "Next": lighter, pressed, squashed | at once; 3 to leave | Approved; the instant answer to the mouse is a **[proposal]** |
| 36 | The long receipt, the "Record" stamp, the mouse cheers | – | Picture |
| 37 | Menu: the title turns from clay to cheese while loading, the twins come out, the cut title falls apart, the twins pull the parts to themselves, see [main-menu.md](main-menu.md#behaviour) | – | Picture |

### Shared parts

- **The Sir's hands:** open, press, grip, pinch, and the hand with the knife. They are used in 3–10, 22–25 and 30.
- **Faces:** eyes with a moving pupil and a blink; brows that tilt and lift; mouths: smile, sad, straight, round, wide grin with teeth.
- **The lump:** a few shared models, recoloured, see [asset-production.md](asset-production.md#animation).
- **By formula, not by hand [proposal]:** the swing of the pans and the needles, the knife, the gap and the letters. They depend on the player, the result or the language. The rest is a list of held poses.

### Order of work **[proposal]**

1. The whole of order 1 with the twins: 1–9, 11, 13, 14, 32, 33, 35. Almost all of it is approved, and it shows the whole cycle of the game.
2. The transition to the dragon: 22, 24, 26.
3. Kitchen scales and the lion with the mouse: 10, 12, 17.
4. The other groups, one at a time: the ending of the transition, waiting, the nod, the small mistake, the bad cut.
5. The finale and the screens.

## Topics

| Topic | Status |
|---|---|
| Frame rate | agreed |
| Transition between customers | agreed |
| Customers waiting and reacting | agreed |
| The cut | agreed |
| From the cut to the scale | agreed |
| The scale | agreed |
| Finale: night and the Moon | agreed |
| UI motion | agreed |
