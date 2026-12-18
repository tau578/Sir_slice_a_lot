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

## Waiting for approval

**The transition between customers**, a draft in a separate scene, `Assets/_Project/ClayTransition/ClayTransition.unity`: [storyboard](art/clay-6-transition.jpg). The Sir's hands push the twins into one lump, knead it and tear it in two, and a groom and a bride come out. The hat, the veil and the cheese fall from above. The figures change 12 times per second; the cheese falls smoothly. It lasts 4.5 s.

- Each frame is a separate model: 40 models, a 71 MB file. This will not do for a browser: it is a test of the motion, not a way to make assets.
- The figures are modelled from `Editor/transition.json`. After editing it: Tools → Sir Slice-a-lot → "Перелепить переход между клиентами" ("Remodel the transition between customers"), about a minute.
- The transition is not connected to the game (`Prototype.unity`).

The exact palette, light, animation, UI, the way to make assets and the reference frame are still under discussion.
