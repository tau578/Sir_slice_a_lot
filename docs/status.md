# Where we are now

Updated 2026-12-19. The work is on the branch `main`.

**Stage: the first version of the whole game in the agreed look is ready to play:** `Assets/_Project/Stage/Game.unity`, see [design.md](design.md#the-game-in-the-agreed-look). It is the only scene: the earlier ones are [deleted](architecture.md#deleted-scenes), and where this page speaks of them, it is history.

## Done

- **The first HTML5 build is made** (2026-12-19), with our own page and the loading screen, see [architecture.md](architecture.md#the-html5-build). The build of the same evening, from the cleaned project, is 29 MB to download; Sergei uploads it to itch.io himself, see [itch.md](itch.md). The drawing was made about twice as fast with the same look, 31–45 frames per second on integrated graphics, and a quick swipe cuts at a low frame rate too (decision 95). "Wall of Fame" and the language in the menu are now red clay buttons like those in the game (decision 97).
- **The remarks of playtest 3 are in `Game.unity`** (2026-12-19): the row under the result stands clear of the edge of the frame, all sounds are quieter, the saw more so, the music a little less, see [playtests.md](playtests.md#playtest-3-of-the-whole-game-2026-12-19). Sergei: "great now". A script played order 1 in both languages and showed the result for the six kings; the levels were read from the playing sources.
- **All ten remarks of playtest 2 are in `Game.unity`** (2026-12-19): the pose of the leftmost musketeer, kitchen scales for the pairs, the mouse's line about the Moon, "Main menu" on the receipt, the language as a button, the formula of the accuracy, the clay letters and buttons, the mouse hints, the knives for the cuts left, the round customer. See [playtests.md](playtests.md#playtest-2-of-the-whole-game-2026-12-19). A script played a whole game in Russian and one in English, "Again", and the way from the receipt to the menu and into a second game; no errors in the console. The accuracy was looked at on result screens and on the receipt in both languages. The round customer came later and is not in that run.
- **The gangly round customer is in `Game.unity`** (2026-12-19), see [neverhood.md](art/neverhood.md#in-unity) and the [picture](art/neverhood-9-unity.jpg). A script played order 7 with a fair, a bad and a very bad cut, went on to order 8, and cut him in four in `Progression.unity`; no errors in the console, 178 tests passed. Sergei has not seen him in the game yet.
- **The whole game put together**, `Assets/_Project/Stage/Game.unity`: the timber shop, the square, the time of day, the nine orders, the sawing hand, the scales, the reactions, the customers' lines, the gifts, the Moon and, at first, a list of errors. A script played it with simulated mouse events while there were still ten orders: all of them and the epilogue, "Next", the language switch, not enough pieces, "Again"; no errors in the console. [Pictures before playtest 1](art/game-1-orders.jpg). The customers other than the twins are first drafts.
- **The main menu, the receipt, the points, the Wall of Fame and the four palettes are in `Game.unity`** (2026-12-19), see [main-menu.md](art/main-menu.md#in-unity) and [leaderboard.md](art/leaderboard.md#in-unity). A script played a whole game from the first cut through the title to "Again", the board with and without games, a record, a level cut of the title, both languages; no errors in the console. Sergei played it in playtest 2.
- **Playtest 1**: Sergei played the whole game three times and likes it. The remarks are done: the paws, the back row, the gold, the beret, the Moon, no aliens: [pictures](art/game-2-after-playtest-1.jpg). After that a script played all nine orders, the epilogue and "Again", no errors in the console. See [playtests.md](playtests.md#playtest-1-of-the-whole-game-2026-12-18).
- **The agreed colours of the letters, the button and the counter are in `Game.unity`**, for the Blue palette, see [palette.md](art/palette.md#letters-and-the-button). A script looked at orders 1, 3 and 4, the result, the button states and the final list, no errors in the console.
- **The sound is in `Game.unity`**: the music and nine of the ten chosen sounds, see [sound.md](art/sound.md#in-the-game-scene-proposal). A script played all nine orders and the Moon: every sound came at its moment, no errors in the console.
- **The customers say why they came**, one line before the item falls, in orders 1, 5–9 and with the Moon, see [story.md](story.md#what-they-say-when-they-come). In `Game.unity`.
- The Unity project and this wiki.
- Cutting with a swipe, as in Fruit Ninja: a dashed trail, straight or curved. The right button rotates.
- Uneven cheese, scale, percentages, "Again" with a new shape.
- The cheese looks like cheese in all three scenes: rind, flesh, eyes, a new mesh each time, see [cheese.md](art/cheese.md). Everything else is still grey.
- Russian and English, with a switch in the corner.
- The whole progression in grey: several cuts, unequal shares, seven kinds of items, two pans or a kitchen scale for each customer, the list of errors, the epilogue with the Moon. How it behaves: [design.md](design.md#the-whole-game-in-a-row).
- An order is weighed only when every customer has a piece, see [design.md](design.md#when-the-cutting-ends). This came from Sergei's first run.
- The robbers with a gold nugget replaced the pirates (order 8): Sergei's cut of the pirate ship ended in the gap between the mast and the hull, see [design.md](design.md#what-is-cut). After playtest 1 it is knobbly and made of metal.
- 178 tests for the cut, several cuts, the cheese, the items, the knife trail, volume, scoring, the accuracy, the points, the best games, the title and the dial. All passed in the editor on 2026-12-19. Both grey scenes were run in the editor with simulated mouse events, the progression from the first order to "Again"; no errors in the console. With the new cheese only order 2 was played this way, in a copy of the project.
- The customers are agreed in mock-ups: who they are, how they look, stand and react, see [customers.md](art/customers.md). The twins have a model, the others first drafts in `Game.unity`.
- A tribute to The Neverhood is agreed as the new order 7: the round customer asks to be cut in four, see [neverhood.md](art/neverhood.md). The couple and the dragon with three heads swapped places. The code has the new row and his shape since 2026-12-18, see [design.md](design.md#what-is-cut). Order 7 has been played only by a script, in `Game.unity` and in `Progression.unity`.
- The final screen and the points formula are agreed in mock-ups, see [leaderboard.md](art/leaderboard.md). Both are in `Game.unity`.
- The customers' lines about the result are agreed, in steps of 10% of error, see [verdicts.md](art/verdicts.md). They are in `Game.unity`.
- **The result label is in `Game.unity`**: a big "96,7 % точно" / "96.7% fair" in the centre instead of "Off by 3.3%", and all the words are in Rubik, see [ui.md](art/ui.md#the-result-label). A script looked at the results of orders 1, 2, 4, 6, 7, 8 and 9, at six tasks and at "Not enough for everyone", in both languages between them; no errors in the console.
- **The letters and the buttons modelled from clay are in `Game.unity`** (2026-12-19), variant A, "puffy", see [clay-lettering.md](art/clay-lettering.md#in-unity) and the [picture](art/ui-clay-6-unity.jpg). A script played the menu, the board, orders 1, 4, 6, 8 and 9, the Moon, the receipt and the way back to the menu, orders 1 and 8 in English (order 9 before the last change of the colours and shapes), and the states of the button; no errors in the console. Sergei has seen the result screen.
- **The customers' line about the result is in clay letters, the points are on a clay price tag** (2026-12-19), see [verdicts.md](art/verdicts.md#on-the-screen) and the [picture](art/result-7-unity.jpg). A script showed all 19 lines in both languages and played orders 1, 4, 6, 7 and 9, the Moon and the way back to the menu; no errors in the console, 178 tests passed. Not seen: a browser, a window that is not 16:9.
- **The small lines and the words of the mouse hints are in clay letters too** (2026-12-19), see [clay-lettering.md](art/clay-lettering.md#the-same-in-all-three) and the [picture](art/ui-clay-7-small-unity.jpg). A script looked at every arrival line and task, "Not enough for everyone" and both hints in both languages; no errors in the console, 178 tests passed. Not seen: a browser, a window that is not 16:9.
- **The knives for the cuts left, the mouse hints and the mouse in the main menu are in `Game.unity`** (2026-12-19), see [hints-and-cuts.md](art/hints-and-cuts.md#in-unity) and the [picture](art/hints-2-unity.jpg). A script looked at all the tasks, 1 to 3 cuts, "Not enough for everyone", both hints and the menu, and at a 4:3 window; no errors in the console, 139 tests passed. Sergei has not seen them in the game yet.
- The animation is agreed in moving mock-ups with the twins as the example, see [animation.md](art/animation.md). What is still to be drawn is in its list for production.
- A test scene of this motion, now deleted: order 1 with the twins, see [animation.md](art/animation.md#the-test-scene-in-unity). The cheese moves smoothly until the cut, the pieces and the rest in 12 steps per second. Sergei keeps it this way. The cut is new: first the line, then a hand that saws along it and turns with it, see [the cut](art/animation.md#the-cut). Sergei chose it in a mock-up and plays it in `Game.unity`.
- The cheese is yellow in every scene. The base of the reference frame was built in a separate scene, now deleted: the timber shop, the square, the goods, the light. The musketeers, the glove and the letters are stand-ins. [Compared with the mock-up](art.md#the-frame-in-unity); no errors in the console, not run in Play Mode.
- The clay has no fingerprints any more, in every scene that uses it, see [art.md](art.md#agreed). Looked at only in the reference frame.
- A draft of the first customers: the twins as clay models in a copy of the prototype scene, now deleted, see [customers.md](art/customers.md#the-twins-as-a-model).
- **A draft of the itch.io page**: texts in two languages, the key art, the cover and the background Sergei chose, the colours, five screenshots that are out of date. No build on it, not public, see [itch.md](itch.md).

## Next

1. Sergei looks at the ten changes after playtest 2. Then, in the order he chooses: the transition between customers, better models of the customers.
2. First playtest, following [playtests.md](playtests.md): is cutting pleasant, is there room for skill, do people want another go.
3. Sergei looks at [the frame in Unity](art.md#the-frame-in-unity) next to the mock-up and says what is wrong.
4. Sergei decides on the shares, the number of cuts and the items that do not work.

## Waiting for a decision

| Question | When we decide |
|---|---|
| The first drafts of the customers in `Game.unity`, the reactions of three and more customers, the poses and faces of the four round ones, the new poses of the back row, the gold, the new Moon, see [design.md](design.md#the-game-in-the-agreed-look) | after Sergei plays `Game.unity` |
| The English lines, the break of the mouse's line into a large and a small part, and how long a line stays, see [story.md](story.md#what-they-say-when-they-come) | after Sergei plays `Game.unity` |
| The sawing hand in Unity: is it the one from the mock-up, and is its speed right, see [animation.md](art/animation.md#the-cut) | after Sergei says so about `Game.unity` |
| The base of the reference frame in Unity: is it close enough to the mock-up, and do the plank walls stay, see [art.md](art.md#the-frame-in-unity) | after Sergei looks at the picture |
| Order 7, the round one: the reactions, the gift and his name on the receipt are proposals, see [neverhood.md](art/neverhood.md) and [leaderboard.md](art/leaderboard.md#texts) | after Sergei plays the order |
| The new cheese, whose look and yellow colour are chosen from the mock-up: the number and size of the eyes, and whether the Moon is made of the same cheese, see [cheese.md](art/cheese.md#open) | after Sergei looks at it in the game |
| The rest of the colours in the four palettes: awning, twins, sky, hills. The counter, the wood, the letters and the button are agreed; all four are in `Game.unity`, see [palette.md](art/palette.md#switching-in-the-main-menu) | after Sergei clicks through them in the menu |
| The twins as a model: do the shape and the two characters work, see [customers.md](art/customers.md#the-twins-as-a-model) | before the other customers are modelled |
| The turning points: the dragon growing a third head, how to show the fame growing, how the finale with the kings is staged, see [story.md](story.md) | not set |
| What ends the cutting: is 2% a fair limit for a crumb, and should the planned cuts be made even if there are enough pieces early (for order 7 Sergei said yes, decision 57), see [design.md](design.md#when-the-cutting-ends) | not set |
| Sound in `Game.unity`: the moments, the music during the cutting, whether the previews from Freesound are good enough, see [sound.md](art/sound.md#open-questions) | after Sergei listens to the game |
| The itch.io page: the texts, the tags, the AI disclosure, see [itch.md](itch.md) | after Sergei looks at the draft |
| The price tag with the points and the size of the small clay letters on the counter (decisions 89 and 91), and where "Again" leads, see [leaderboard.md](art/leaderboard.md#screens) | after Sergei sees it in `Game.unity` |
| The clay letters and buttons in the game: the look, the states, the smoothing of edges (decision 86), see [clay-lettering.md](art/clay-lettering.md#in-unity) | after Sergei looks at them in `Game.unity` |
| The makeweight | after the playtest |
| Whether the cheese can be rotated between cuts and whether the pieces stay in place. Now: yes to both | not set |
| Git LFS for models and textures | before the first large asset |

## Not verified

- The buttons, now modelled from clay, were pressed by a script, not with a real mouse; hover and pressed were shown by sent events. Pairs with kitchen scales were looked at only in the Blue palette.
- `Game.unity`: how long a frame takes, a browser, a window that is not 16:9; at 4:3 the edges of the menu and one share of the robbers are cut off, see [hints-and-cuts.md](art/hints-and-cuts.md#in-unity). The title takes about 1 s to build in the editor, at the start and at the first switch of the language. The orders in Plum and Quiet have not been looked at. Sergei has played it without the menu at full speed and had no remarks about the pace.
- One scripted run of `Game.unity` got no answer to the mouse at all: none of its strokes marked a line. It came right after a full test run; five later runs, one of them after a full test run again, were fine. The cause is not found. If the knife ever does not answer to a person, start here.
- Nobody but Sergei has played yet: we do not know what feels good or fair.
- A curved cut may make the game easier, because it can go around a bulge. Watch for this in the playtest.
- In the editor a crooked cheese is built in about 270 ms, 446 at worst, and one cut of it takes about 41 ms, 133 at worst; the first order's wheel takes 56 and 198. It was 35 and 54 before the eyes. The cheese shader has not been tried in a browser either. In the order with six kings each of the three cuts takes 45–65 ms, 103 at worst, plus about 8 ms for the new meshes; the island itself is built in about 170 ms. Not measured in a browser.
- Orders 6 to 9 may be too hard: in three runs Sergei never got below 11% in them, see [playtests.md](playtests.md#playtest-1-of-the-whole-game-2026-12-18).
- The kings' island may be too hard, see [design.md](design.md#what-is-cut).
- The step of 5 percentage points in the points formula is to be tuned in playtests, see [leaderboard.md](art/leaderboard.md#points).
- A script has played the whole HTML5 build in the built-in browser, on Chromium: the title, the nine orders, the Moon, the receipt, with no errors in the console. Nobody has played it by hand yet, nor in Firefox or Safari, nor in full screen on itch.io.
- Twice, right after a reload in the built-in browser, the picture was 1.25 times too large and cut off on the right and at the bottom: the canvas had lost the scale of the display. It did not come back in more than ten later loads and the cause is not known. If a player reports it, reloading the page is the first thing to try.
- The choice of the language by the browser works in a small separate build, see [main-menu.md](art/main-menu.md#the-language-of-the-browser); the game itself has been started only with a Russian browser.
- The sound plays in the browser after the first click: measured at the output, nobody has listened to it there. In the editor Sergei has listened to it and set the loudness.
- The loading screen has been seen only from this computer, where it is gone in 5–8 seconds, not over the network.
