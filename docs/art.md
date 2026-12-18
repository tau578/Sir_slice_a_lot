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

**The look of the street stall**, four variants on the same frame: [day](art/shop-4-street-day.jpg), [night](art/shop-4-street-night.jpg), left to right, top to bottom. The [first street draft](art/shop-2-street.jpg), the [wooden](art/shop-1-wood.jpg) and the [brick](art/shop-3-brick.jpg) shops are kept for comparison.

| Variant | Idea | Weak side |
|---|---|---|
| 1. Fair | Twisted posts, flags, a town square with houses close behind | The busiest background, the least sky |
| 2. Knight's tent | Curtains at the sides, a shield for a sign, a castle far away: the Sir is a knight | Red and white stripes pull the eye |
| 3. Cheese cart **[proposal]** | A narrow counter on two wheels, an arched awning, a road to the hills | The right wheel is behind the Sir's hand |
| 4. Crooked arch | One lump of clay with little windows, as in The Neverhood | Says "cheese shop" only by its sign |

- Recommended: the cart. It has the most open sky, which the dragon's necks, the flying saucer and the Moon need, and its outline is the easiest to recognise. The tent's curtains can be added to it.
- [Six customers with kitchen scales](art/shop-4-cart-six.jpg) fit into all four; only the cart was drawn in full quality. Nothing hangs inside the middle 4:3 of the frame, so no face is covered.
- The sign follows the "fame" idea from [story.md](story.md): "Cheese" now, "Cheese and disputes" later. The longer text has not been tried.
- Colours are drafts; they are decided in the palette topic.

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
