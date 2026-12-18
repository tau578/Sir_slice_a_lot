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

- **The robbers and the generals** were approved as characters from the mock-ups (Sergei, 2026-12-18): [robbers](art/clay-4-robbers.jpg), [generals](art/clay-5-moon.jpg). The robbers are order 7 in the [story](story.md); the generals are no longer in it. For three and more customers the layout still has to change: the cheese hides the one in the middle.

- **Lettering** (Sergei, 2026-12-18): Rubik Black with a clay effect, as in the mock-ups. It has both Cyrillic and Latin; every layout must work in Russian and in English.

- **The shop is a street stall** (Sergei, 2026-12-18): no back wall, the sky and the day are behind the customers. The green tiles are out: they looked like a hospital. We look from the seller's place, inside the stall, at the customers and the town square behind them. Which stall exactly is still being chosen, see below.

- **Scales** (Sergei, 2026-12-18). The balance with two pans for the 1:1 orders, and kitchen scales, one for each customer, for all the others: [three](art/weigh-1-dials-3.jpg), [six](art/customers-weigh-6.jpg). The green mark at the top of the dial is the share this customer is owed: the needle on it means exactly the fair share, left is too little, right is too much. So 2:1 and 3:2:1 read the same way as equal shares.

- **Matte plasticine** (Sergei, 2026-12-18): variant B of three, [close-up](art/clay-7-matte-closeup.jpg), [all frames](art/clay-7-matte-variants.jpg). The clay has only a weak, wide highlight; the eyes stay glossy. The cheese keeps a soft highlight on purpose: without it the dents almost disappear, see [three rotations](art/clay-7-matte-cheese.jpg). What made the first draft look wet: [cause](art/clay-7-matte-cause.jpg).

  | Material | Highlight strength | Highlight width | Break-up by bumps | Rim light | Shadow softness |
  |---|---|---|---|---|---|
  | `Clay.mat` | 0.045 | 0.70 | 0.4 | 0.35 | 0.12 |
  | `ClayCheese.mat` | 0.16 | 0.48 | 1 | 0.35 | 0.06 |
  | Eyes, set in `Clay.mat` | 0.9 | 0.215 | – | as in the first draft | – |

## Topics in progress

Each topic is discussed with Sergei separately and gets its own page. The reference frame is made last, after all the mock-ups are approved.

| Topic | Page | State |
|---|---|---|
| Palette | [palette.md](art/palette.md) | four variants, not chosen |
| Customers | [customers.md](art/customers.md) | layout and looks approved |
| In-game UI | [ui.md](art/ui.md) | mock-ups approved |
| Leaderboard | [leaderboard.md](art/leaderboard.md) | the receipt is chosen; points are open |
| Main menu | [main-menu.md](art/main-menu.md) | title and mock-ups approved |
| Animation | [animation.md](art/animation.md) | topic by topic, partly approved |
| How to make assets | [asset-production.md](art/asset-production.md) | method chosen: code first |
| Shop | this page | view from inside chosen, the stall is not |

## Waiting for approval

**The stall seen from inside**: [day](art/shop-6-day.jpg), [night](art/shop-6-night.jpg), left to right, top to bottom. The walls run towards the camera, goods stand on shelves at the sides, the town square is outside.

| Variant | Idea | Weak side |
|---|---|---|
| 1. Timber shop **[proposal]** | Dark planks, shelves full of cheese, jars and bottles, sausages, a red and cream awning outside | The most expected of the four |
| 2. The Sir's wagon | Dark blue walls, a helmet, a shield and crossed knives: we learn who he is | The dark blue merges with the night sky; fewer goods |
| 3. Inside a cheese | Pale walls, the goods lie in the holes | Little depth; the light walls are close to the faces in brightness |
| 4. Cellar | Boulders, hanging cheeses | Colder than a street fair asks for |

- Recommended: the timber shop. The dark frame leaves the brightest place to the customers and the cheese. The Sir's helmet and shield can move in from variant 2.
- **[proposal]** **The shelves tell the day**: [morning and night](art/shop-6-shelves.jpg). In the morning they are full. Cheese disappears from order to order, so by the epilogue it has run out, as in [story.md](story.md). In its place stand gifts: a dragon's scale, a musketeer's hat, a crown. Who gives what is still to be decided.
- Limits: the customers take the width from about 160 to 1130 of 1280 pixels, and the lion reaches almost up to the awning. So the shop has only the sides and a narrow strip on top. Six customers fit into all four.
- The ceiling and the walls cast no shadow, otherwise they would darken the faces and the cheese. **[not verified]** in Unity.
- There is no sign: it would face the customers. The "fame" idea with "Cheese" and "Cheese and disputes" needs another place, for example a board hung sideways.
- Colours are drafts; they are decided in the palette topic. The yellow stays with the cheese being cut.

Rejected: the [second round](art/shop-5-day.jpg) except its view from the seller's place, and the [first](art/shop-4-street-day.jpg), of which only the town square stays. Earlier drafts: [wood](art/shop-1-wood.jpg), [street](art/shop-2-street.jpg), [brick](art/shop-3-brick.jpg).

**The transition between customers**, a draft in a separate scene, `Assets/_Project/ClayTransition/ClayTransition.unity`: [storyboard](art/clay-6-transition.jpg). The Sir's hands push the twins into one lump, knead it and tear it in two, and a groom and a bride come out. The hat, the veil and the cheese fall from above. The figures change 12 times per second; the cheese falls smoothly. It lasts 4.5 s.

- Each frame is a separate model: 40 models, a 71 MB file. This will not do for a browser: it is a test of the motion, not a way to make assets.
- The figures are modelled from `Editor/transition.json`. After editing it: Tools → Sir Slice-a-lot → "Перелепить переход между клиентами" ("Remodel the transition between customers"), about a minute.
- The film, `TransitionFilm.asset`, is not in git ([decision 27](decisions.md)). In a fresh clone, run the same menu item, then assign the film and its stall and cheese meshes in `ClayTransition.unity` again: the new file gets a new GUID.
- The transition is not connected to the game (`Prototype.unity`).
