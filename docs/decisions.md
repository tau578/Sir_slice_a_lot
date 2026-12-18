# Decisions

Newest first. A cancelled decision is not deleted: mark it "cancelled" and link to the new one.

| No. | Date | Decision | Why | Who |
|---|---|---|---|---|
| 34 | 2026-12-18 | The looks of all the customers are approved from the mock-ups, see [art/customers.md](art/customers.md#who-they-are). The robbers look as in the earlier mock-up | Each group is recognised by its silhouette at a glance | Sergei |
| 33 | 2026-12-18 | Order 7: robbers with a gold nugget instead of pirates with a ship. The shares stay 3:2:1: boss, safecracker, lookout. This cancels decision 21 for the robbers | Sergei cut across the mast, the knife came out into the gap before the hull, and the game counted the cut as finished. A nugget is one compact lump with no such gaps. The robbers were already approved as characters | Sergei; the roles and the texts: Claude's proposal |
| 32 | 2026-12-18 | While the cheese is whole, the customers stand at its sides: from three on, in two rows. Rejected: everyone in a row behind a wall. See [art/customers.md](art/customers.md#layout) | The cheese stays large, and nobody covers it or the cut line. In a row the cheese is 27% smaller and a cut can pass over a face | Sergei |
| 31 | 2026-12-18 | The plasticine is matte: variant B of three. The eyes stay glossy and the cheese keeps a soft highlight. The numbers are in [art.md](art.md#agreed) | The first draft shone as if wet. Without any highlight the dents in the cheese almost disappear, and its volume must be readable by eye | Sergei |
| 30 | 2026-12-18 | An order is weighed when its planned cuts are made and every customer has a piece; until then the player cuts on. A piece under 2% does not count. Enough pieces early do not cancel the planned cuts. See [design.md](design.md#when-the-cutting-ends) | Sergei's first run: two cuts that did not cross gave the four musketeers three pieces, and they were weighed at once. He asked to go by the number of pieces for the customers. A bit under 2% is not an honest share; a bit that breaks off by chance must not end the order | The check: Sergei. The 2% and the planned cuts: Claude's proposal |
| 29 | 2026-12-18 | The needle of a kitchen scale turns by the difference in percentage points, exaggerated for small mistakes, and never reaches the limit. The formula is in [design.md](design.md#kitchen-scales) | The same difference counts the same in the score, whoever it happens to. A small mistake must be visible and a large one must not run off the dial | Claude's proposal |
| 28 | 2026-12-18 | In the grey progression the pieces stay together and rotate as one item until the last cut; then everything is weighed by itself | The player can look at the item from all sides before each cut, and one swipe can cut several pieces. To be confirmed by playing | Claude's proposal |
| 27 | 2026-12-18 | `TransitionFilm.asset`, the baked draft of the customer transition, is not in git | 68 MB for a test of the motion, and it can be rebuilt from `transition.json` in about a minute. The cost: in a fresh clone it must be rebuilt and assigned in `ClayTransition.unity` again | Sergei |
| 26 | 2026-12-18 | Every session commits its own work after each finished update, without pushing. A hook reminds it at the end of a turn; the rules are in [CLAUDE.md](../CLAUDE.md) | Several sessions work in one folder, and a whole day of work had piled up uncommitted | Sergei |
| 25 | 2026-12-18 | Two pans for the 1:1 orders, kitchen scales for each customer in all the others. The [carousel](art/weigh-3-carousel.jpg) is rejected | A dial can show any share, not only equal ones; the carousel's arms cross the faces. The swinging pans stay where they work, so the finale repeats the first order | Sergei |
| 24 | 2026-12-18 | The order of the customers in [story.md](story.md) is agreed. Prototype all of it without assets: only the things that are cut | To find out how the whole progression plays | Sergei |
| 23 | 2026-12-18 | After the kings, aliens ask the Sir to divide the galaxy. The two generals are out; this replaces that part of decision 21 | The generals looked plain after the six kings, and Sergei did not like the finale with them | Sergei |
| 22 | 2026-12-18 | Towards the end the Sir cuts more than cheese: people bring him their disputes. The game may be a little longer than seven orders | The gameplay is simple, so the variety comes from the customers and what they bring. The order is in [story.md](story.md) | Sergei |
| 21 | 2026-12-18 | New customers: a dragon, musketeers, a lion and a mouse, kings. The twins and the generals stay (the generals: cancelled by decision 23); the divorcing couple, the heirs, the robbers (the robbers: back in decision 33), and the farmer with the tax office are out | Sergei liked only the twins and the generals from the brief's list | Sergei |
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
