# Customers

**Status: under discussion.** Everything marked **[proposal]** needs Sergei's approval. The order of the groups and their tasks are in [story.md](../story.md).

## Agreed

- **The layout: at the sides of the cheese** (Sergei, 2026-12-18), [2, 3, 4 and 6 customers](customers-count-sides.jpg). Details are in [Layout](#layout).
- The divorcing couple, the heirs, the robbers, the farmer with the tax office, and the [generals](clay-5-moon.jpg) are out (Sergei, 2026-12-18). The mock-ups on this page still show some of them.
- Between orders the Sir crumples the customers into a lump and models the next ones: [storyboard](clay-6-transition.jpg).

## Layout

The number of customers tells the player how many parts to make, so everyone must be visible, and nobody may cover the cheese or the cut line.

Both variants with the new customers: [A, at the sides](customers-count-sides.jpg), [B, in a row](customers-count-row.jpg).

| Variant | Idea | Weak side |
|---|---|---|
| A. At the sides, **chosen** | The middle belongs to the cheese. Up to two customers stand at the counter; from three on there is a second, higher row behind them. Three: one and two. Four: two and two. Six: three and three | The back row is darker, in the shade of the stall; to be fixed with light |
| B. In a row, rejected | Everyone looks over a wall above the cheese. The easiest to count | The cheese is 27% smaller, the wall hides the bodies and the background, and a cut can pass over a face |

- The dragon has one body behind the cheese and its necks go round it, so its heads are placed like separate customers.
- **[proposal]** Size shows the share when the shares differ: the lion is about twice the mouse, and the captain, the boatswain and the parrot go down in size as 3:2:1 does.
- **[proposal]** Feathers and hats of the front row lean towards the cheese, or they cover the faces behind.
- The stall is one of the drafts in [art.md](../art.md), and cheese stands in for the ship and the island.
- Earlier pictures with customers who are now out: [3](customers-layout-3.jpg), [4](customers-layout-4.jpg), [6 at the sides](customers-layout-6-sides.jpg), [6 in a row](customers-layout-6-row.jpg).

**At the scales [proposal].** The cheese is gone and the middle is free, so the customers step into one row, each behind their own piece, in the same order from left to right. [Six at the kitchen scales](customers-weigh-6.jpg). Which scales are used in which order: [art.md](../art.md#agreed).

- Six fit into the middle 4:3 of the frame, the safe area from [ui.md](ui.md).
- The scales stand closer to the camera than the customers, so their spacing is 0.765 of the customers' spacing. With equal spacing the outer scales drift towards the edges of the screen.
- With six customers the garlic and the sausages are removed: they cover the faces at the ends.

## Who they are

The numbers are the orders in [story.md](../story.md); the order itself is a proposal.

Pictures: [dragon, lion and mouse, pirates, musketeers, kings](customers-count-sides.jpg); [husband and wife, aliens](customers-spouses-aliens.jpg); [twins](twins-model-1-inspect.jpg).

| No. | Group | Look | Funny detail | State |
|---|---|---|---|---|
| 1 | Twins | Curls, plum jumpers, red bow ties | to discuss | from the accepted mock-ups; [first model](#the-twins-as-a-model) waits for Sergei |
| 2, 5 | Dragon | Green, cream belly, red spikes, horns. One body, long necks, so that the cheese hides no head | Two heads at first, three when it returns; one stomach for all | chosen; draft look **[proposal]** |
| 3 | Musketeers, 4 | Blue tabards with a white cross, big hats with feathers; four builds and four different moustaches | "One for all", but each wants his own cheese | chosen; draft look **[proposal]** |
| 4 | Lion and mouse | A huge dark mane and a tiny grey mouse with big ears. The lion is red-brown, because yellow belongs to the cheese | Literally the lion's share | chosen; draft look **[proposal]** |
| 6 | Husband and wife | He: striped pyjamas, big moustache, nightcap with a bobble. She: pink nightdress and hair curlers | Each holds an end of the patchwork blanket | chosen; draft look **[proposal]** |
| 7 | Pirates: captain, boatswain, parrot | Captain: black beard, eyepatch, hat with a skull. Boatswain: thin, striped shirt, bandana. Parrot: red and blue, with angry brows | The parrot gets a share too | draft look **[proposal]** |
| 8 | Kings, 6 | One colour each, white fur collars and one absurd crown each: tall spikes, balls, three crowns stacked, a tiny one, horns, a castle. Invented: no real flags or national dress | All six kingdoms fit on the counter | chosen; draft look **[proposal]** |
| 9 | Aliens, 2 **[proposal]** | Pale turquoise, one big eye, two antennae with rings | The same plum jumpers and red bow ties as the twins of order 1, and just as alike **[proposal]** | chosen; draft look and number are a **[proposal]** |

## The twins as a model

The first customers modelled for the game, not for a mock-up. **Waiting for Sergei's opinion.** Pictures from Unity: [inspection](twins-model-1-inspect.jpg), [at the scale](twins-model-2-weigh.jpg), [from the side](twins-model-3-side.jpg).

- To play: open `Assets/_Project/ClayTwins/ClayTwins.unity`. It is a copy of `Prototype.unity`, which stays grey. Changed in the copy: the twins, clay materials, the key light of the mock-ups, and the weighing camera further back, or the heads leave the frame. The cheese casts no shadow, as agreed in [animation.md](animation.md).
- One model for both. The difference is the pose: the turn of the pupils and the brows, the tilt of the head, the mouth. The happy one and the suspicious one are a **[proposal]**.
- 15 separate rigid parts, no skeleton. The pivot of a pupil is the centre of the eye, so turning it moves the gaze. There are two mouths to swap, happy and sad.
- 13,518 vertices and 26,968 triangles for one twin, 27,036 vertices for both: less than half of the 60,000 proposed for a frame in [asset-production.md](asset-production.md#target-weight). The hair and the body take more than half. The FBX is 0.7 MB.
- The proportions come from the approved sketch in `ClayTransition/Editor/transition.json`. The mouths and the brows are pressed onto the face, so they do not hang in the air from the side.
- To remodel: run `ClayTwins/Source~/sculpt_twin.py` in Blender, then `ClayTwins.Build` from `Source~/ClayTwins.cs`; the commands are at the top of each file. The sculpting script stops if a part is not closed or has faces with more than four corners. `Build` puts the twins back in their poses, so manual changes to them are lost.

**[not verified]** The scene has not been run in Play Mode: the pictures show it standing still. `ClayPart.shader` computes the bumps on the fly, like the shader of the mock-ups, and is heavy for a browser.

**Known flaws.** During inspection the hands are below the frame, because the prototype's camera looks at the cheese high above the table. The fingerprint on the nose of the right twin is too strong.

## Still to discuss

Emotions by pose, how much of the Sir we see, one shared set of parts.
