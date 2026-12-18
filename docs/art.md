# Art style

**Status: the direction is chosen, the details are under discussion.** Until everything is agreed the scene stays grey and we do not generate assets.

## What the brief already fixes

- One screen and one counter for the whole game; the customers grow from twins to superpowers.
- The volume of the cheese must be readable by eye. Light and texture have no right to deceive.
- All holes are visible from outside; there are no hidden cavities.
- Finale: the Moon, with craters and a chipped area, in the same place where the cheese lay.

## What has to be decided

1. The style in one phrase, and 2–3 references.
2. Palette: 5–6 colours with roles, and one accent.
3. Light and time of day. Do they change towards the finale?
4. Customers: 3D figures, flat cut-outs, or only hands behind the counter?
5. Do we see the Sir himself and his knife?
6. The font and the character of the UI.

## Agreed

- **Direction: plasticine** (Sergei, 2026-12-18). A puppet cartoon modelled by hand. Chosen out of three; drafts: [order](art/b-clay-order.jpg), [Moon](art/b-clay-moon.jpg).

- **References** (named by Sergei, 2026-12-18): The Neverhood, "Plasticine Crow", "Last Year's Snow Was Falling", "Wallace & Gromit", "Chicken Run".

- **The overall look** was accepted from mock-ups (Sergei, 2026-12-18): [inspection](art/clay-1-inspect.jpg), [scale](art/clay-2-weigh.jpg), [customers transforming](art/clay-3-morph.jpg), [robbers](art/clay-4-robbers.jpg), [Moon](art/clay-5-moon.jpg). Rough modelling as in The Neverhood and in Tatarsky's films, eyes and eyebrows as in Aardman's, a shop in a black void.

- **One day** (Sergei, 2026-12-18). The game runs from morning with the twins to night with the Moon. The sky and the shadows change colour; the light on the cheese keeps the same direction and strength, so that judging by eye stays fair.

- **The robbers and the generals** were approved as characters from the mock-ups (Sergei, 2026-12-18), but are no longer in the [story](story.md): [robbers](art/clay-4-robbers.jpg), [generals](art/clay-5-moon.jpg). For three and more customers the layout still has to change: the cheese hides the one in the middle.

- **Lettering** (Sergei, 2026-12-18): Rubik Black with a clay effect, as in the mock-ups. It has both Cyrillic and Latin; every layout must work in Russian and in English.

- **The shop is a street stall** (Sergei, 2026-12-18): no back wall, the sky and the day are behind the customers. The green tiles are out: they looked like a hospital. The look of the stall itself is still being chosen, see below.

- **Scales** (Sergei, 2026-12-18). The balance with two pans for the 1:1 orders, and kitchen scales, one for each customer, for all the others: [three](art/weigh-1-dials-3.jpg), [six](art/customers-weigh-6.jpg). The green mark at the top of the dial is the share this customer is owed: the needle on it means exactly the fair share, left is too little, right is too much. So 2:1 and 3:2:1 read the same way as equal shares.

## Topics in progress

Each topic is discussed with Sergei separately and gets its own page. The reference frame is made last, after all the mock-ups are approved.

| Topic | Page |
|---|---|
| Palette | `art/palette.md` |
| Customers | `art/customers.md` |
| In-game UI | `art/ui.md` |
| Leaderboard | `art/leaderboard.md` |
| Main menu | `art/main-menu.md` |
| Animation | `art/animation.md` |
| How to make assets | `art/asset-production.md` |
| Shop | this page |
| Plasticine gloss | this page |

## Waiting for approval

**The look of the street stall**, second round: [day](art/shop-5-day.jpg), [night](art/shop-5-night.jpg), [six customers at the scales](art/shop-5-six.jpg), left to right, top to bottom. The fair's town square stays behind the customers, because Sergei liked it best; the stalls differ in how they are built.

| Variant | Idea | Weak side |
|---|---|---|
| 1. From the seller's place | We stand inside: a timber frame, shelves with cheese and jars, sausages and a lantern overhead | The frame takes the sides; there is no sign, it faces the customers |
| 2. Cheese head **[proposal]** | The stall is cut out of one huge cheese with holes and a red rind | Its flesh has to stay pale, or it competes with the cheese being cut |
| 3. Little house | Tiles, shutters, flowers, a curtain | The cosiest, but it says nothing about cheese |
| 4. Table under a tree | No stall at all: a checked tablecloth, a branch with lanterns and a sign | The tree is hard to model well; under the task the checks need to stay quiet |

- Recommended: the cheese head. It explains the shop without a word, works as the game's emblem, and is simple to model: a disc with holes.
- The yellow stays with the cheese being cut: the stall is cream and red.
- The sign follows the "fame" idea from [story.md](story.md): "Cheese" now, "Cheese and disputes" later. The longer text has not been tried.
- Colours are drafts; they are decided in the palette topic.

First round, not accepted (Sergei, 2026-12-18: "the fair is not bad", but none of the stalls): [fair, knight's tent, cart, crooked arch](art/shop-4-street-day.jpg), [at night](art/shop-4-street-night.jpg). All four were the same striped awning and bare counter with different decoration. Earlier drafts: [wood](art/shop-1-wood.jpg), [street](art/shop-2-street.jpg), [brick](art/shop-3-brick.jpg).

**The transition between customers**, a draft in a separate scene, `Assets/_Project/ClayTransition/ClayTransition.unity`: [storyboard](art/clay-6-transition.jpg). The Sir's hands push the twins into one lump, knead it and tear it in two, and a groom and a bride come out. The hat, the veil and the cheese fall from above. The figures change 12 times per second; the cheese falls smoothly. It lasts 4.5 s.

- Each frame is a separate model: 40 models, a 71 MB file. This will not do for a browser: it is a test of the motion, not a way to make assets.
- The figures are modelled from `Editor/transition.json`. After editing it: Tools → Sir Slice-a-lot → "Перелепить переход между клиентами" ("Remodel the transition between customers"), about a minute.
- The film, `TransitionFilm.asset`, is not in git ([decision 27](decisions.md)). In a fresh clone, run the same menu item, then assign the film and its stall and cheese meshes in `ClayTransition.unity` again: the new file gets a new GUID.
- The transition is not connected to the game (`Prototype.unity`).

**Plasticine gloss**, three variants on the same frames: [all frames](art/clay-7-matte-variants.jpg), [close-up](art/clay-7-matte-closeup.jpg), [cheese in three rotations](art/clay-7-matte-cheese.jpg), [what caused the gloss](art/clay-7-matte-cause.jpg). Sergei has not chosen yet; the materials currently hold variant B.

| Variant | Clay: strength / width / break-up of the highlight, rim light | Cheese: strength / width, shadow softness |
|---|---|---|
| Before | 0.22 / 0.51 / 1, 1 | 0.20 / 0.44, 0.14 |
| A, semi-matte | 0.08 / 0.62 / 0.6, 0.6 | 0.16 / 0.48, 0.06 |
| B, matte (recommended) | 0.045 / 0.70 / 0.4, 0.35 | 0.16 / 0.48, 0.06 |
| C, dry | 0.015 / 0.85 / 0.3, 0.15 | 0.07 / 0.68, 0.05 |

- All of these are sliders on `Clay.mat` and `ClayCheese.mat`. The eyes have their own two sliders and stay glossy.
- The cheese keeps a soft highlight on purpose: without it the dents almost disappear.
