# "Поровну" ("Even Shares", working title)

Preliminary brief, 2026-12-18. **[proposal]** means the decision has not been approved yet. Translated from the Russian original; the content is unchanged.

## The idea

You sell cheese and are famous for your precise eye. Groups of people come to the counter needing something divided, and you cut huge irregular chunks by eye. Your fame grows, the customers become more and more serious, and in the finale two superpowers ask you to divide the Moon.

- **Context:** Mandragora Game Design Challenge, theme "Manual work".
- **Genre:** a short comedy game about judging by eye.
- **Platform:** desktop browser, mouse.
- **Length:** about 5 minutes, 7 orders of roughly 40 seconds each.

## Challenge requirements

- The game is made specially for the challenge; participation is individual.
- It has a beginning and an end.
- It runs from a link with no registration, sign-in or installation.
- It can be understood without explanations from the author.
- Graphics, implementation complexity and amount of content are not judged separately.

## One order

1. A group arrives. The number of people shows how many parts to make.
2. The player turns the cheese and looks at it from all sides.
3. They draw the cutting line. A cut cannot be undone, and the number of cuts is limited.
4. The pieces fall apart and land on the scale. The scale swings and does not show the result at once.
5. The customers react: they are pleased, eye someone else's piece, or take offence.
6. The result goes into the table, and the next group arrives.

You cannot lose: the story goes on whatever the result.

## Progression

Each order adds one new idea.

| No. | Customers | Task | Cuts | What is new |
|---|---|---|---|---|
| 1 | Twins | 2 equal parts, an almost even wheel | 1 | the basic action |
| 2 | A divorcing couple | 2 equal parts, crooked cheese | 1 | you have to turn and inspect |
| 3 | Heirs | 4 equal parts | 2 | errors add up |
| 4 | Robbers | 3 equal parts | 2 | the "in half" habit does not work |
| 5 | A farmer and the tax office | 2 parts, 2:1 | 1 | shares can differ |
| 6 | Countries with a disputed territory | 6 equal parts | 3 | one cut divides several pieces at once |
| 7 | Two superpowers | The Moon, 2 equal parts | 1 | the same action as at the start, but with the highest stakes |

Three parts come after four on purpose: four can be made by halving, while a third has to be measured by eye.

The Moon is not perfectly round: it has craters and a large chipped area, or the finale would be the easiest order.

**[proposal]** There is no money, shop or upgrades. The player's skill grows, not the knife's statistics.

## Results table

A row is added after each order, and the total is worked out at the end.

**The order's error** shows what part of the cheese went to the wrong person:

`E = 1 − Σ min(share_i, goal_i)`

Example: a 52:48 cut with a 50:50 goal gives an error of 2%.

**[proposal]** Points: `1000 × max(0, 1 − E / 0.25)`. The maximum is 1000 per order and 7000 per game. The 0.25 threshold is tuned in playtests.

- With unequal shares, the largest piece goes to whoever is owed more.
- Extra pieces count as crumbs: nobody gets them, and they increase the error.
- If there are not enough pieces, somebody leaves empty-handed.

**[proposal]** The final screen shows the table of seven orders, the total, the best result in this browser and an "Again" button. The Moon hangs above the table, cut the way the player cut it.

## Controls and feel

**[proposal]**

- Drag outside the cheese: rotate it.
- Drag on the cheese: stretch a cutting line. Release: cut. Right button: cancel before the cut.
- The cut goes through the whole cheese. The pieces stay in place until all the cuts are made.

The main points of game feel:

- The knife goes in with resistance, with a dense sound.
- The pieces fall apart heavily, and you can feel the weight.
- The pause on the scale creates tension in every order.

## How the game meets the criteria

| Criterion | How we meet it |
|---|---|
| Motivation | fairness for the customers, the point total, curiosity about who comes next |
| Game feel | the cut, the pieces falling apart, the scale |
| UX | one action; the number of people equals the number of parts |
| Dynamics | from an everyday trifle to dividing the Moon |
| Cohesion | one mechanic, one screen, and a finale that repeats the first order |
| Originality | judging by eye as a craft of global importance |

## First prototype

**Included:** one uneven cheese, rotation, a planar cut, volume calculation, a scale with percentages, an "Again" button with a new shape.

**Not included:** customers, story, table, several cuts.

**What we check:**

1. Is cutting pleasant without a story or points.
2. Is there room for skill: the results must be neither always perfect nor random.
3. Do you want to try again straight away.

If the second point fails, change the shape of the cheese and the view first, and only then add content.

## Order of work

1. The cutting prototype and the first playtest.
2. Several cuts, unequal shares, the table.
3. Seven orders with customers, lines and a finale.
4. Sound, polish, playtests with new people.
5. Publishing on itch.io and checking the link without signing in.

## Technology

**[proposal]** Three.js, TypeScript, Vite. The game loads quickly in a browser, and the volume of the pieces can be computed exactly from a closed mesh.

## Risks

- **Judging by eye** may turn out too easy or too random. Check this first.
- **Unfair shapes:** there must be no hidden cavities; all holes are visible from outside.
- **Six parts in three cuts:** if the lines do not meet on one axis, there will be an extra piece. Check whether that is funny or frustrating.
- **Geometry:** a concave cheese with holes may fall into more parts than expected.

## Open questions

1. Does the table show only your own game, or is there a shared online ranking? A ranking needs a server and protection against cheating.
2. Do we need a makeweight: cutting a slice off the larger piece and moving it to the smaller one?
3. Language of the game: Russian, English or both?
4. Do we confirm Three.js or use Unity?
5. The title.
