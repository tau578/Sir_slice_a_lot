# How to make the assets

**Status: the method is chosen, the details are under discussion.** Everything marked **[proposal]** needs Sergei's approval. Nothing has been generated, downloaded or bought.

## Decided

- **Code first** (Sergei, 2026-12-18). Every asset is modelled from code. If something looks bad, and only then, we bring in outside tools for that one asset.
- The outside tools are Midjourney for a reference picture and Tripo for a model from it; Sergei has both. Picture first, so that a bad idea costs no Tripo credits (Sergei, 2026-12-18).

## Method for each kind

The method is decided; the notes are **[proposal]**.

| Asset | Method | Note |
|---|---|---|
| Cheese and Moon | Code, `SliceALot.Core` | No fallback: the game cuts them and counts their exact volume |
| Customers | Code, from a shared set: heads, noses, eyes, brows, mouths, hats, bodies, hands | About 20 figures and a cat, see [customers.md](customers.md) |
| The Sir's hands and the knife | Code | The first candidate for the fallback: a hand is the hardest shape |
| Shop and small things | Code | After the shop and the palette are chosen |
| Scale | Code, moving parts apart | After the type of scale is chosen |
| The lump in the transition | Code | A few shared models, no model per frame |
| Clay material | One for everything: a small repeating height texture that we bake, colour set per part | No unwrapping; the same on a fallback model, so it does not stand out |
| Lettering | Rubik Black, see [ui.md](ui.md) | |
| Sound | Ready recordings with a free licence | The first set is chosen: [sound.md](sound.md) |

## Steps for one asset

1. Claude writes the recipe: a list of lumps with positions, sizes and colours.
2. A script turns it into separate parts in Blender: lumps of one colour grow together, dents are added to the shape, extra triangles are removed. Thin details such as a mouth are pressed onto the face.
3. Claude shows a picture next to the mock-up. Sergei looks and says what is wrong.
4. At most two rounds of fixes **[proposal]**. Still bad: the fallback below.
5. Check in the game's light next to its neighbours, then a row in [assets.md](../assets.md).

## First trial from code

[The sheet](assets-code-trial.jpg). Made outside the repository; the game is untouched. Sergei has not judged it yet.

1 the mock-up, 2 the model, 3 another mouth and brows, 4 from the side, 5 triangles; 6 the mock-up, 7 the model, 8 from the side, 9 triangles, 10 the height texture.

| | Parts | Vertices | After gzip |
|---|---|---|---|
| Robber's head with two mouths | 13 | 3,565 | about 110 KB |
| Hand, knife and sleeve | 6 | 3,809 | about 115 KB |
| Height texture, 1024×1024, JPG | | | about 70 KB; heavier once Unity compresses it for the graphics card |

**[not verified]** The pictures are rendered by Blender, not by Unity or a browser. The light is close to the mock-up, not the same. Known flaws: from the side the brows hang in front of the face, and the raised brows lie on the fez.

## Fallback: Midjourney, then Tripo

1. Claude gives a prompt and a clean input picture, for example [the robber's head](assets-robber-head-input.jpg).
2. Sergei generates in Midjourney and picks one picture.
3. Sergei uploads it to Tripo without texture and downloads a GLB. At most two tries per picture.
4. Claude cleans the model in Blender and puts our clay material on it.

- What Tripo wants ([checklist](https://www.tripo3d.ai/help/features/how-to-get-better-image-to-3d-results)): one object, 70–85% of the frame, plain white or light grey background, even light, at least 1024×1024, nothing shiny, nothing covered.
- A head, a hat and a body are generated apart: a model is 15 credits, splitting a finished one starts at 35.
- Eyes, brows and mouths stay ours: they are swapped to show emotion.
- Before the first generation check that the Tripo plan says "Commercial Use": a model made on the free plan stays public even after upgrading.

## What we measured on the draft transition

| Fact | Number |
|---|---|
| Finished models, one per animation frame | 71.3 MB, 50.8 MB after gzip |
| The recipe for the same 4.5 s (positions and sizes of lumps) | 434 KB, 34 KB after gzip |
| One vertex with its triangles | 40 bytes, about 28 after gzip |
| Lumps in a frame with two customers | 69–112 |

So the weight comes from storing a new model for every frame, not from the clay look. The small bumps are computed in `Clay.shader`, so the models can be much coarser. The shader of the game, `ClayPart.shader`, computes the same bumps and is fast enough for a browser since decision 95, so nothing is baked.

## Animation

Everything except the whole cheese moves in steps, 12 times per second, see [animation.md](animation.md). The rest is **[proposal]**.

- A figure is a set of rigid parts that jump to a new pose. No skeleton and no blend shapes: Unity's manual does not say how they run on WebGL2, and the style does not need them.
- A mouth or a brow changes by swapping the part.
- For the crumple: the parts are hidden behind a few shared lump models, recoloured for each order. No model per frame.

## Target weight

**[proposal]** The first browser build, 2026-12-19, is over it: 20.5 MB of meshes before compression, 29 MB to download for the whole game. It was not cut down: nobody has complained about the wait yet, and there is no clay texture.

| What | Limit after compression |
|---|---|
| All models | 5 MB, about 180,000 vertices in total |
| Clay texture | 1.5 MB |
| Font | 0.5 MB |
| Vertices in one frame | 60,000; the draft has up to 112,000 with the shop |

For scale: itch.io accepts up to 500 MB extracted, 200 MB per file and 1,000 files ([HTML5 rules](https://itch.io/docs/creators/html5)). The player's waiting time is the real limit.

## Storage

**[proposal]** Git keeps the recipes, the script and the finished small models. Raw files from Tripo, if any, stay out of git. No Git LFS while every file is under 10 MB. The 71 MB draft film is not committed: it can be rebuilt from its recipe in about a minute.

- GitHub warns above 50 MiB and blocks above 100 MiB ([large files](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github)).
- If LFS is needed later, the free quota is 10 GiB of storage and 10 GiB of traffic a month. Anyone's download counts against the owner ([LFS billing](https://docs.github.com/en/billing/concepts/product-billing/git-lfs)).
- An asset goes to `C:\Dev\asset_library` after it has been checked in the game, see [assets.md](../assets.md). The clay material is the first candidate.

## Prices and licences

Checked on the official pages on 2026-12-18. Tripo and Meshy had Christmas sales. Meshy is here only for comparison.

| Tool | Price | Who owns the result |
|---|---|---|
| Blender | Free | Us: the GPL covers the program, not the artwork ([manual](https://docs.blender.org/manual/en/latest/getting_started/about/license.html)) |
| [Tripo](https://www.tripo3d.ai/pricing) Free | $0, 200 credits a month | Do not use: the pages disagree. Pricing says non-commercial, [help](https://www.tripo3d.ai/help/privacy-policy/how-to-use-tripo-models-commercially) says Tripo keeps all rights, the [terms](https://www.tripo3d.ai/terms) (5.2.1) make the output free for everyone |
| Tripo Pro | $20 a month, 3,000 credits. A model is 15 credits, splitting into parts from 35 | You; this stays after the subscription ends (terms 5.2.2) |
| [Meshy](https://www.meshy.ai/pricing) Free | €0, 100 credits a month | Meshy owns it and gives CC BY 4.0: Meshy must be credited ([terms](https://www.meshy.ai/terms-of-use) 3.2) |
| Meshy Pro | €19 a month, 1,000 credits. A model is [20 credits](https://help.meshy.ai/en/articles/10000507-how-many-credits-does-each-generation-task-cost) without texture | You. What happens after cancelling is not stated on the pages we read |
| Midjourney | Sergei has it | You, also after cancelling; a business grossing over $1,000,000 a year needs Pro or Mega ([commercial use](https://docs.midjourney.com/hc/en-us/articles/27870375276557-Using-Images-Videos-Commercially)) |
| Rubik | Free | [OFL 1.1](https://github.com/googlefonts/rubik/blob/main/OFL.txt): may be embedded; ship the licence text with the game |

Neither service gives rights to the input picture: it must be our own. The challenge allows ready-made assets and any tools if their terms are followed.

## Order of work up to the reference frame

**[proposal]**

1. Sergei judges the first trial: good enough, or what to fix.
2. The clay material in Unity, checked in a browser when Sergei asks for a build.
3. The twins: heads, hair, bodies, hands.
4. The shop and the scale, after they and the palette are chosen.
5. The Sir's second hand.
6. The reference frame: twins, shop, cheese, lettering. Sergei approves it.
7. The other customers and the Moon.

## Open questions

1. Is the first trial good enough?
2. The open questions about sound: [sound.md](sound.md#open-questions)
