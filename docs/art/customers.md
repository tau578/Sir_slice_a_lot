# Customers

**Status: under discussion.** Everything marked **[proposal]** needs Sergei's approval. The order of the groups and their tasks are in [story.md](../story.md).

## Agreed

- The divorcing couple, the heirs, the robbers, the farmer with the tax office, and the [generals](clay-5-moon.jpg) are out (Sergei, 2026-12-18). The mock-ups on this page still show some of them.
- Between orders the Sir crumples the customers into a lump and models the next ones: [storyboard](clay-6-transition.jpg).

## Layout

The number of customers tells the player how many parts to make, so everyone must be visible, and nobody may cover the cheese or the cut line.

| Variant | Idea | Pictures |
|---|---|---|
| A. At the sides **[proposal]** | The middle belongs to the cheese. Two rows on each side: the front ones at the counter, the back ones standing higher | [3](customers-layout-3.jpg), [4](customers-layout-4.jpg), [6](customers-layout-6-sides.jpg) |
| B. In a row | Everyone sits behind a barrier above the cheese. Easy to count, but the cheese is 27% smaller and a cut can pass over faces | [6](customers-layout-6-row.jpg) |

The shop in these pictures is a placeholder: it is being redesigned separately.

**At the scales [proposal].** The cheese is gone and the middle is free, so the customers step into one row, each behind their own piece, in the same order from left to right. [Six at the kitchen scales](customers-weigh-6.jpg). Which scales are used in which order: [art.md](../art.md#agreed).

- Six fit into the middle 4:3 of the frame, the safe area from [ui.md](ui.md).
- The scales stand closer to the camera than the customers, so their spacing is 0.765 of the customers' spacing. With equal spacing the outer scales drift towards the edges of the screen.
- With six customers the garlic and the sausages are removed: they cover the faces at the ends.

## Who they are

The numbers are the orders in [story.md](../story.md); the order itself is a proposal.

| No. | Group | Look | Funny detail | State |
|---|---|---|---|---|
| 1 | Twins | Curls, plum jumpers, red bow ties | to discuss | from the accepted mock-ups; [first model](#the-twins-as-a-model) waits for Sergei |
| 2, 5 | Dragon | One body, long necks, so that the cheese hides no head | Two heads at first, three when it returns; one stomach for all | chosen, not drawn |
| 3 | Musketeers, 4 | Big hats with feathers, four different moustaches | "One for all", but each wants his own cheese | chosen, not drawn |
| 4 | Lion and mouse | A huge mane and a tiny mouse | Literally the lion's share | chosen, not drawn |
| 6 | Husband and wife | Nightcaps | Each holds an end of the blanket | **[proposal]** |
| 7 | Pirates: captain, boatswain, parrot | to discuss | The parrot gets a share too | **[proposal]** |
| 8 | Kings, 6 | One colour and one absurd crown each. Invented: no real flags or national dress | All six kingdoms fit on the counter | chosen, not drawn |
| 9 | Aliens, 2 **[proposal]** | to discuss | As alike as the twins of order 1 **[proposal]** | chosen, not drawn; the number is a proposal |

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
