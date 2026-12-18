# Where we are now

Updated 2026-12-18.

**Stage: the grey prototype is ready for its first playtest.** Scene: `Assets/_Project/Scenes/Prototype.unity`.

## Done

- The Unity project and this wiki.
- Cutting with a swipe, as in Fruit Ninja: a dashed trail, straight or curved. The right button rotates.
- Uneven cheese, scale, percentages, "Again" with a new shape.
- Russian and English, with a switch in the corner.
- 25 tests for the cut, the knife trail, volume and scoring. The full loop was run in the editor with mouse events.

## Next

1. First playtest, following [playtests.md](playtests.md): is cutting pleasant, is there room for skill, do people want another go.
2. Discuss [art.md](art.md).
3. After the playtest: several cuts, unequal shares, the results table. For what this changes in the code, see [architecture.md](architecture.md#what-only-works-for-one-cut-in-half).

## Waiting for a decision

| Question | When we decide |
|---|---|
| Art style | separate discussion |
| Score threshold: 0.25 from the brief or 0.10, see [design.md](design.md) | before the results table |
| The makeweight | after the playtest |
| How the scale shows 3, 4 and 6 pieces and 2:1 shares: now there are two pans, balanced only at 50:50 | before several cuts |
| Whether the cheese can be rotated between cuts and whether the pieces stay in place | before several cuts |
| What goes in the table before there are customers | before the results table |
| Title: "Поровну" ("Even Shares") or Sir Slice-a-lot | before publishing |
| Git LFS for models and textures | before the first large asset |

## Not verified

- Nobody else has played yet: we do not know what feels good or fair.
- A curved cut may make the game easier, because it can go around a bulge. Watch for this in the playtest.
- Computing a cut takes about 35 ms in the editor, 54 at worst. Not measured in a browser.
- No HTML5 build has been made, so the download size is unknown.
- No font of our own is included: Cyrillic has not been checked in a browser.
- There is no sound.
