# Animation

**Status: under discussion.** One topic at a time. Only what is listed under "Agreed" is approved by Sergei.

## Agreed

- **Everything moves in steps, 12 times per second** (Sergei, 2026-12-18): the customers, the cheese and the knife, as in a puppet film. Chosen from two moving mock-ups side by side; the other one kept the cheese and the knife smooth.

- **The transition: the lump is torn by hand** (Sergei, 2026-12-18), not chopped with a knife. Customers who stand apart are torn apart; a customer with one body is pulled out of the lump in one piece. The motion is approved on two examples: [twins to the dragon](animation-1-dragon.jpg), 5 s, and [tearing in two](animation-2-tear.jpg), 4.8 s. Every change is made by the Sir's hands: nothing grows or lands by itself except the cheese.

- **The Sir's hands: a plump cream glove** (Sergei, 2026-12-18) with three thick fingers and a thumb, stitching on the back, a rolled white cuff and a sleeve with folds. Rejected: a slimmer hand with four fingers.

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

**Waiting for Sergei's choice** of manner, shown on the twins:

- **A. Quiet.** Only the eyes, the brows and the head act.
- **B. Big [proposal], recommended.** The whole body acts. While the customers wait they are calmer than after the scale. In the main menu no text judges the cut ([main-menu.md](main-menu.md)), so the reaction has to read at a glance.

| Scene | A. Quiet | B. Big |
|---|---|---|
| Waiting, 72 frames | Glances at the other twin, a tilt of the head, blinking | One drums fingers and stretches to look over the cheese; the other sniffs it, licks lips, rubs hands |
| Equal shares, 36 frames | They look at each other and nod twice | Two jumps with raised arms, then a high five |
| A little off, 36 frames | One squints at the other's piece, the other looks away and whistles | One reaches for the other's piece, the other shields it |
| Far off, 36 frames | One turns away with closed eyes and peeks, the other is smug | One clutches at the head, sinks behind the counter and rises glaring, the other laughs |

Rules for both manners, **[proposal]**:

- The first 6 frames after the scale stops, 0.5 s, everybody holds still. Then the reaction starts.
- The two customers never move in step, except when they are happy together.
- Poses are held for 2 frames or longer; a reaction lasts 3 s and can be interrupted by the "next" button.
- While the player is drawing the cut, the waiting customers stop fidgeting and follow the knife with their eyes. **[not verified]**, not in the mock-up.

## Topics

| Topic | Status |
|---|---|
| Frame rate | agreed |
| Transition between customers | agreed |
| Customers waiting and reacting | under discussion |
| The cut | not started |
| The scale | not started |
| Finale: night and the Moon | not started |
| UI motion | not started |
