# Decisions

Newest first. A cancelled decision is not deleted: mark it "cancelled" and link to the new one.

| No. | Date | Decision | Why | Who |
|---|---|---|---|---|
| 20 | 2026-12-18 | The repository is in English; the game stays in Russian and English | Sergei's request | Sergei |
| 19 | 2026-12-18 | Taking off less than 2% does not count: it is a graze of the edge | There is one cut and it cannot be undone, so wasting it by accident is frustrating | Claude's proposal |
| 18 | 2026-12-18 | Rotation is on the right button | The left one now moves the knife everywhere. Right-click to cancel is not needed: releasing inside the cheese is enough | Claude's proposal |
| 17 | 2026-12-18 | Cut with a swipe, as in Fruit Ninja: a dashed trail from anywhere on the screen, a cut on passing through the whole cheese, straight or curved. Replaces the controls in the brief | Tried the first prototype and wanted the cutting redone | Sergei |
| 16 | 2026-12-18 | `quality-bar.md` is kept out of git | Private information | Sergei |
| 15 | 2026-12-18 | A shared asset library: a separate folder with a catalogue outside the projects; copy what is needed into the game | The assets will be useful in other projects. For its location, see [assets.md](assets.md) | Sergei |
| 14 | 2026-12-18 | The wiki stays in `docs/` and is read in Obsidian | The pages change together with the code, and reading and searching are easier | Sergei |
| 13 | 2026-12-18 | Decide on the makeweight after the playtest | First check whether a single cut is pleasant | Sergei |
| 12 | 2026-12-18 | Only your own scores, stored in the browser | No server or cheating protection needed | Sergei |
| 11 | 2026-12-18 | Russian and English | All texts are in one table, `Texts.cs` | Sergei |
| 10 | 2026-12-18 | The game is in 3D | The skill is judging a volume you cannot see all of | Sergei |
| 9 | 2026-12-18 | A shape with bulges and a taper instead of an even wheel | On an even shape a blind cut is almost never wrong; measured in [design.md](design.md) | Claude |
| 8 | 2026-12-18 | UI in UI Toolkit | Layout and styles are text, so they show up in diffs and are easy to restyle once the style is chosen | Claude's proposal |
| 7 | 2026-12-18 | We compute the cut ourselves, with no third-party library; pieces are always closed | The volume of a closed mesh is exact, and a piece can be cut again | Claude |
| 6 | 2026-12-18 | No Unity Cloud, accounts or analytics | The challenge requires the game to run without registration; services would make the build heavier | Claude's proposal |
| 5 | 2026-12-18 | No HTML5 build for now | Work on the project itself comes first | Sergei |
| 4 | 2026-12-18 | Polish and art style are separate; the prototype is grey | Discuss the style before making it | Sergei |
| 3 | 2026-12-18 | Work through a wiki in `docs/` | A new session can start without a recap, and decisions are not lost | Sergei |
| 2 | 2026-12-18 | Editor 6000.3.11f1, URP | Already installed, with the web module | Claude's proposal |
| 1 | 2026-12-18 | Unity instead of Three.js from the brief | Sergei's choice. The cost: a heavier web build, so the download size must be measured | Sergei |
