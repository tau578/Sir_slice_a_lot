# Art style

**Status: the style is agreed in mock-ups (Sergei, 2026-12-18); the [reference frame](#the-reference-frame) shows it whole.** What is still open is in [Waiting for approval](#waiting-for-approval). Nothing is in the game yet except the yellow cheese: the game scenes stay grey until Sergei says otherwise. The shop of the reference frame is built in [a separate scene](#the-frame-in-unity).

## What the brief already fixes

- One screen and one counter for the whole game; the customers grow from twins to superpowers.
- The volume of the cheese must be readable by eye. Light and texture have no right to deceive.
- All holes are visible from outside; there are no hidden cavities.
- Finale: the Moon, with craters and a chipped area, in the same place where the cheese lay.

## The style in short

1. A puppet cartoon modelled by hand from matte plasticine. References: The Neverhood, "Plasticine Crow", "Wallace & Gromit".
2. Four palettes, "Blue" by default. Yellow is the accent and belongs to the cheese: [palette.md](art/palette.md).
3. One day from morning to night. The light on the cheese is always the same.
4. The customers are 3D figures, seen to the waist behind the counter: [customers.md](art/customers.md).
5. Of the Sir we see only the cream gloves and the knife: [animation.md](art/animation.md).
6. Rubik with a clay effect, letters straight on the front of the counter: [ui.md](art/ui.md).

## Agreed

- **Direction: plasticine** (Sergei, 2026-12-18). A puppet cartoon modelled by hand. Chosen out of three; drafts: [order](art/b-clay-order.jpg), [Moon](art/b-clay-moon.jpg).

- **References** (named by Sergei, 2026-12-18): The Neverhood, "Plasticine Crow", "Last Year's Snow Was Falling", "Wallace & Gromit", "Chicken Run".

- **The overall look** was accepted from mock-ups (Sergei, 2026-12-18): [inspection](art/clay-1-inspect.jpg), [scale](art/clay-2-weigh.jpg), [customers transforming](art/clay-3-morph.jpg), [robbers](art/clay-4-robbers.jpg), [Moon](art/clay-5-moon.jpg). Rough modelling as in The Neverhood and in Tatarsky's films, eyes and eyebrows as in Aardman's, a shop in a black void.

- **One day** (Sergei, 2026-12-18). The game runs from morning with the twins to night with the Moon. The sky and the shadows change colour; the light on the cheese keeps the same direction and strength, so that judging by eye stays fair.

- **The robbers and the generals** were approved as characters from the mock-ups (Sergei, 2026-12-18): [robbers](art/clay-4-robbers.jpg), [generals](art/clay-5-moon.jpg). The robbers are order 8 in the [story](story.md), and their boss now wears a red beret instead of the red fez in the pictures, see [customers.md](art/customers.md#who-they-are); the generals are no longer in the story. Three and more customers stand in two rows at the sides of the cheese, see [customers.md](art/customers.md#layout).

- **Lettering** (Sergei, 2026-12-18): Rubik Black with a clay effect, as in the mock-ups. It has both Cyrillic and Latin; every layout must work in Russian and in English.

- **The shop is a street stall** (Sergei, 2026-12-18): no back wall, the sky and the day are behind the customers. The green tiles are out: they looked like a hospital. We look from the seller's place, inside the stall, at the customers and the town square behind them.

- **The stall: a timber shop** (Sergei, 2026-12-18), the first of four variants: [day](art/shop-6-day.jpg) and [night](art/shop-6-night.jpg), top left in both. Dark planks, shelves with cheese, jars and bottles at the sides, sausages and garlic from the beam, a red and cream awning outside, a cutting board on the counter. The dark frame leaves the brightest place to the customers and the cheese.
  - The customers take the width from about 160 to 1130 of 1280 pixels, and the lion reaches almost up to the awning. So the shop has only the sides and a narrow strip on top. Six customers fit.
  - **The shelves tell the day** (Sergei, 2026-12-18): [four times of day](art/shop-7-day.jpg), after 0, 3, 6 and 9 orders of the nine there were then; the twins stand in for the other customers. In the morning they are full. Cheese disappears from order to order, and the customers' gifts take its place, so by the epilogue the cheese has run out, as in [story.md](story.md).
  - **One gift from each group** (Sergei, 2026-12-18), [the picture](art/shop-7-gifts.jpg), drawn before order 7 was added. It has the old order and a ninth gift, a piece of the galaxy in a jar, from the aliens, who are out since. A gift takes the place of a sold cheese, a jar or a bottle after its order:

    | Order | Gift |
    |---|---|
    | 1. Twins | a red bow tie, one for two |
    | 2. Dragon with two heads | a scale |
    | 3. Musketeers | a hat with a feather |
    | 4. Lion and mouse | a tuft of the mane, tied with a ribbon. Nothing from the mouse: it comes back in the epilogue |
    | 5. Husband and wife | patches left from their blanket |
    | 6. Dragon with three heads | the new head's milk tooth |
    | 7. The round one, the tribute to The Neverhood | **[proposal]** his spare button, purple, see [neverhood.md](art/neverhood.md) |
    | 8. Robbers | a mask, worn by a jar |
    | 9. Kings | the smallest crown, silver: yellow belongs to the cheese |

    The gift does not depend on how well the order was cut. That would be a new rule of the game, not a matter of looks.
  - **No sign and no shield** (Sergei, 2026-12-18), so the joke with "Cheese" turning into "Cheese and disputes" is not shown in the shop.
  - The front of the counter stays empty: the [lettering](art/ui.md) is there.
  - The ceiling and the walls cast no shadow, otherwise they would darken the faces and the cheese. Checked in [Unity](#the-frame-in-unity).
  - **The wood in the four palettes** (Sergei, 2026-12-19): [Blue, Plum, Brick, Quiet](art/shop-7-palettes.jpg), and with the agreed darker counter [by day](art/ui-colours-1-order-day.jpg) and [at night](art/ui-colours-2-order-night.jpg). The counter and the other colours are in [palette.md](art/palette.md#the-four-palettes). In Quiet the goods are muted too; the gifts keep their colours in every palette.

    | Role | Plum | Brick | Blue | Quiet |
    |---|---|---|---|---|
    | Planks | `#5E3638` | `#5A3A2A` | `#6B4134` | `#54474E` |
    | Posts and beam | `#7A4330` | `#2F5F49` | `#8E4630` | `#6E6478` |
    | Shelves | `#BC8350` | `#B98A58` | `#BC8350` | `#A58C76` |

- **Scales** (Sergei, 2026-12-19, [decision 79](decisions.md)). Kitchen scales, one for each customer, in every order; until then the 1:1 orders had a balance with two pans: [three](art/weigh-1-dials-3.jpg), [six](art/customers-weigh-6.jpg). The green mark at the top of the dial is the share this customer is owed: the needle on it means exactly the fair share, left is too little, right is too much. So 2:1 and 3:2:1 read the same way as equal shares.

- **Matte plasticine** (Sergei, 2026-12-18): variant B of three, [close-up](art/clay-7-matte-closeup.jpg), [all frames](art/clay-7-matte-variants.jpg). The clay has only a weak, wide highlight; the eyes stay glossy. The cheese keeps a soft highlight on purpose: without it the dents almost disappear, see [three rotations](art/clay-7-matte-cheese.jpg). What made the first draft look wet: [cause](art/clay-7-matte-cause.jpg). The one exception is the nugget of order 8: it is metal, because in matte clay it did not look like gold ([decision 68](decisions.md)).

  | Material | Highlight strength | Highlight width | Break-up by bumps | Rim light | Shadow softness |
  |---|---|---|---|---|---|
  | `Clay.mat` | 0.045 | 0.70 | 0.4 | 0.35 | 0.12 |
  | `ClayCheese.mat` | 0.16 | 0.48 | 1 | 0.35 | 0.06 |
  | Eyes, set in `Clay.mat` | 0.9 | 0.215 | – | as in the first draft | – |

  **No fingerprints** (Sergei, 2026-12-18): the rings of thin arcs drew attention and read as roughness. The dents and the soft unevenness stay: [before and after](art/clay-8-no-fingerprints.jpg). They are removed from both clay shaders; the older mock-ups still show them.

  The `ClayCheese.mat` row is for the mock-ups only: in the game the cheese is no longer plasticine, see the next point.

- **The cheese looks like real cheese, not like plasticine** (Sergei, 2026-12-18): it has a rind, pale flesh and eyes, and every cheese is a little different. How it is made and what it was compared with: [cheese.md](art/cheese.md). The new cheese goes into the reference frame, in yellow (Sergei, 2026-12-18), see [the colours](#the-reference-frame).

## The reference frame

[The picture](art/reference-frame-yellow.jpg): all the approved parts together. The scene in Unity is compared with it.

Sergei chose the yellow cheese (2026-12-18) over the [pale one](art/reference-frame-pale.jpg). He was told that the frame becomes the reference after this choice, and had no objections to the rest of it.

The moment: order 3, the four musketeers, by day, the cheese is whole and the Sir has raised the knife.

| Part | Taken from |
|---|---|
| Timber shop, day, Blue palette, two gifts on the shelves (the bow tie and the scale) | this page |
| Four musketeers in two rows | [customers.md](art/customers.md) |
| Glove and knife, coming from the lower right | [animation.md](art/animation.md) |
| Task and two dashes, one for each cut left | [ui.md](art/ui.md) |
| Cheese, the same formula as in the game | [cheese.md](art/cheese.md) |

The colour of the cheese, in the same units as in `Cheese.shader`. The yellow is in the shader, so the cheese is yellow in every scene. Next to plasticine the pale colours were close to the wood of the shelves and the cutting board, and yellow is the colour that belongs to the cheese.

| Part of the cheese | Pale, the first version | Yellow, in the shader |
|---|---|---|
| Flesh | 0.98, 0.89, 0.62 | 1.00, 0.88, 0.43 |
| Flesh near the rind | 0.95, 0.78, 0.42 | 0.98, 0.77, 0.25 |
| Rind | 0.92, 0.72, 0.36 | 0.97, 0.72, 0.16 |
| Dark spots on the rind | 0.81, 0.55, 0.24 | 0.88, 0.56, 0.10 |

What had to be changed to make the parts work together:

- The garlic, the sausages and the lamp moved along the beam, so that they do not hang over the hats.
- The hat brims and the goods on the beam cast no shadow, and the cheese casts one only on the counter. Otherwise the faces are dark.
- The knife passes below the faces and covers the chest of one musketeer.

**[not verified]** The musketeers, the glove and the letters exist only in the mock-up. The English line was checked only in a draft render; it fits.

### The frame in Unity

[The mock-up and Unity, one above the other](art/reference-frame-unity-1.jpg). The scene is `Assets/_Project/ReferenceFrame/ReferenceFrame.unity`; how it is built: [architecture.md](architecture.md#the-scene-of-the-reference-frame). Sergei likes the material as a whole (2026-12-18); the fingerprints he asked to remove are gone, though this picture still shows them. He has not judged the rest yet.

Checked in Unity, in the editor:

- The shop, the square, the day sky, the goods and the two gifts stand where they do in the mock-up, and so does the camera.
- The colours of the lit areas differ from the mock-up by about 5–15 out of 255: sky, counter, cutting board, beam, awning, jars. The front of the counter, the road and the hill are up to 50 lighter.
- The walls, the ceiling, the shelves, the hats and the goods on the beam cast no shadow, and the faces and the cheese are not dark.
- The cheese has its own light and darkens the counter but not the customers.

Different from the mock-up:

- **Stand-ins.** The musketeers have no faces, arms, crosses or feathers; the glove is a ball; a cream bar stands for the letters. Each is a separate task.
- **The cheese has another shape.** It comes from the game's generator (shape 15), which draws its random numbers differently from the mock-up. The lit eyes are yellow inside instead of amber, and their rims are a little jagged: the mesh is coarser than the mock-up.
- **The walls are real planks** with gaps and different shades. In the mock-up they are almost even.
- The flesh of the half wheels on the shelves shows as a wider patch.
- The shadow under the edge of the counter is narrower, so its front is lighter.
- The corners of the picture are not darkened.

**[not verified]** Play Mode, the browser, the other three palettes and the other times of day.

## Topics

Each topic was discussed with Sergei separately and has its own page.

| Topic | Page | State |
|---|---|---|
| Palette | [palette.md](art/palette.md) | all four are in, switched in the menu; Blue is the default. Blue by day is checked in Unity, the rest is not |
| Cheese | [cheese.md](art/cheese.md) | made in Unity, in the chosen yellow |
| Customers | [customers.md](art/customers.md) | layout, looks and reactions approved |
| In-game UI | [ui.md](art/ui.md) | mock-ups approved |
| Mouse hints and the cuts left | [hints-and-cuts.md](art/hints-and-cuts.md) | agreed in mock-ups, not in `Game.unity` yet |
| Leaderboard | [leaderboard.md](art/leaderboard.md) | the receipt, the points formula and the screens approved, in `Game.unity` |
| Customers' lines about the result | [verdicts.md](art/verdicts.md) | the steps and the Russian lines agreed |
| Main menu | [main-menu.md](art/main-menu.md) | title and mock-ups approved, in `Game.unity` |
| Animation | [animation.md](art/animation.md) | all topics approved in mock-ups; in `Game.unity`, except the transition |
| How to make assets | [asset-production.md](art/asset-production.md) | method chosen: code first |
| Reference frame | this page | made, with yellow cheese; its base is built in Unity, Sergei has not judged it yet |
| One more order, a tribute to The Neverhood | [neverhood.md](art/neverhood.md) | agreed: order 7, the round one is cut in four; the gift is a proposal |
| Sound and music | [sound.md](art/sound.md) | the first set chosen, plays in `Game.unity`; Sergei has not listened to it there yet |
| Shop | this page | timber shop, its shelves, the gifts and the wood colours agreed |

## Waiting for approval

**The timber shop** is agreed; these are the variants that were not taken.

Not taken, from the pictures with the four variants ([day](art/shop-6-day.jpg), [night](art/shop-6-night.jpg)): the Sir's wagon (its dark blue merges with the night sky), inside a cheese (little depth, the walls are as light as the faces), a cellar (too cold for a street fair).

Rejected: the [second round](art/shop-5-day.jpg) except its view from the seller's place, and the [first](art/shop-4-street-day.jpg), of which only the town square stays. Earlier drafts: [wood](art/shop-1-wood.jpg), [street](art/shop-2-street.jpg), [brick](art/shop-3-brick.jpg).

**The transition between customers**, a draft in a separate scene, `Assets/_Project/ClayTransition/ClayTransition.unity`: [storyboard](art/clay-6-transition.jpg). The Sir's hands push the twins into one lump, knead it and tear it in two, and a groom and a bride come out. The hat, the veil and the cheese fall from above. The figures change 12 times per second; the cheese falls smoothly. It lasts 4.5 s.

- Each frame is a separate model: 40 models, a 71 MB file. This will not do for a browser: it is a test of the motion, not a way to make assets.
- The figures are modelled from `Editor/transition.json`. After editing it: Tools → Sir Slice-a-lot → "Перелепить переход между клиентами" ("Remodel the transition between customers"), about a minute.
- The film, `TransitionFilm.asset`, is not in git ([decision 27](decisions.md)). In a fresh clone, run the same menu item, then assign the film and its stall and cheese meshes in `ClayTransition.unity` again: the new file gets a new GUID.
- The transition is not connected to the game (`Prototype.unity`).
