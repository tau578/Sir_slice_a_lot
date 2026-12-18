# Where we are now

Updated 2026-12-18.

**Stage: two grey scenes are ready to play.** `Assets/_Project/Scenes/Prototype.unity` is one cut, for the first playtest. `Assets/_Project/Scenes/Progression.unity` is the whole game in a row: nine orders and the epilogue. Ten orders are agreed, the tenth is not in the code yet.

## Done

- The Unity project and this wiki.
- Cutting with a swipe, as in Fruit Ninja: a dashed trail, straight or curved. The right button rotates.
- Uneven cheese, scale, percentages, "Again" with a new shape.
- The cheese looks like cheese in all three scenes: rind, flesh, eyes, a new mesh each time, see [cheese.md](art/cheese.md). Everything else is still grey.
- Russian and English, with a switch in the corner.
- The whole progression in grey: several cuts, unequal shares, seven kinds of items, two pans or a kitchen scale for each customer, the list of errors, the epilogue with the Moon. How it behaves: [design.md](design.md#the-whole-game-in-a-row).
- An order is weighed only when every customer has a piece, see [design.md](design.md#when-the-cutting-ends). This came from Sergei's first run.
- The robbers with a gold nugget replaced the pirates (order 7 in the code, 8 in the agreed row): Sergei's cut of the pirate ship ended in the gap between the mast and the hull, see [design.md](design.md#what-is-cut). The shape of the nugget waits for his opinion.
- 78 tests for the cut, several cuts, the cheese, the items, the knife trail, volume, scoring and the dial. Both scenes were run in the editor with simulated mouse events, the progression from the first order to "Again"; no errors in the console. With the new cheese only order 2 was played this way, in a copy of the project.
- The customers are agreed in mock-ups: who they are, how they look, stand and react, see [customers.md](art/customers.md). Only the twins have a model so far.
- A tribute to The Neverhood is agreed as the new order 7: the round customer asks to be cut in four, see [neverhood.md](art/neverhood.md). The couple and the dragon with three heads swapped places. This is in the wiki only: `Order.cs` and `Texts.cs` still have nine orders in the old row, and there is no shape for him.
- The final screen and the points formula are agreed in mock-ups, see [leaderboard.md](art/leaderboard.md). Neither is in the code yet.
- The customers' lines about the result are agreed, in steps of 10% of error, see [verdicts.md](art/verdicts.md). Not in the code yet.
- The animation is agreed in moving mock-ups with the twins as the example, see [animation.md](art/animation.md). What is still to be drawn is in its list for production.
- A test scene of this motion: order 1 with the twins, `Assets/_Project/TwinsMotion/TwinsMotion.unity`, see [animation.md](art/animation.md#the-test-scene-in-unity). The cheese moves smoothly until the cut, the pieces and the rest in 12 steps per second. Sergei keeps it this way. The cut is new: first the line, then a hand that saws along it and turns with it, see [the cut](art/animation.md#the-cut). Sergei chose it in a mock-up and has not played it in Unity yet. The two grey scenes do not have this motion.
- The cheese is yellow in every scene. The base of the reference frame is built in a separate scene, `Assets/_Project/ReferenceFrame/ReferenceFrame.unity`: the timber shop, the square, the goods, the light. The musketeers, the glove and the letters are stand-ins. [Compared with the mock-up](art.md#the-frame-in-unity); no errors in the console, not run in Play Mode.
- The clay has no fingerprints any more, in every scene that uses it, see [art.md](art.md#agreed). Looked at only in the reference frame.
- A draft of the first customers: the twins as clay models in a copy of the prototype scene, `Assets/_Project/ClayTwins/ClayTwins.unity`, see [customers.md](art/customers.md#the-twins-as-a-model). Not run in Play Mode yet.

## Next

1. First playtest, following [playtests.md](playtests.md): is cutting pleasant, is there room for skill, do people want another go.
2. Sergei looks at [the frame in Unity](art.md#the-frame-in-unity) next to the mock-up and says what is wrong. After that: the musketeers, the glove with the knife and the letters instead of the stand-ins. The game scenes stay grey until then.
3. Sergei plays `Progression.unity` and decides on the shares, the number of cuts and the items that do not work.

## Waiting for a decision

| Question | When we decide |
|---|---|
| The sawing hand in Unity: is it the one from the mock-up, and is its speed right, see [animation.md](art/animation.md#the-cut) | after Sergei plays `TwinsMotion.unity` |
| The limits of the three reactions, now 5% and 15%: are these numbers right, see [animation.md](art/animation.md#the-test-scene-in-unity), or should 15% become 10% to match the lines, see [verdicts.md](art/verdicts.md#together-with-the-reactions-proposal) | after Sergei plays `TwinsMotion.unity` |
| The customers' lines about the result: the English texts and the place on the screen, see [verdicts.md](art/verdicts.md) | before they go into the code |
| The base of the reference frame in Unity: is it close enough to the mock-up, and do the plank walls stay, see [art.md](art.md#the-frame-in-unity) | after Sergei looks at the picture |
| The wood colours of the shop in the four palettes, see [art.md](art.md#waiting-for-approval) | after Sergei looks at the picture |
| Order 7, the round one: the English line, the hint, the reactions and the gift are proposals, and he has no name on the receipt yet, see [neverhood.md](art/neverhood.md) and [leaderboard.md](art/leaderboard.md#texts) | before the order goes into the code |
| The new cheese, whose look and yellow colour are chosen from the mock-up: the number and size of the eyes, and whether the Moon is made of the same cheese, see [cheese.md](art/cheese.md#open) | after Sergei looks at it in the game |
| The exact colours of the four palettes, see [palette.md](art/palette.md#switching-in-the-main-menu) | when the main menu is built in Unity |
| The twins as a model: do the shape and the two characters work, see [customers.md](art/customers.md#the-twins-as-a-model) | before the other customers are modelled |
| The turning points: the dragon growing a third head, how to show the fame growing, how the finale with the aliens is staged, see [story.md](story.md) | after trying `Progression.unity` |
| What ends the cutting: is 2% a fair limit for a crumb, and should the planned cuts be made even if there are enough pieces early (for order 7 Sergei said yes, decision 57), see [design.md](design.md#when-the-cutting-ends) | after trying `Progression.unity` |
| The makeweight | after the playtest |
| Whether the cheese can be rotated between cuts and whether the pieces stay in place. In the prototype: yes to both | after trying `Progression.unity` |
| Git LFS for models and textures | before the first large asset |

## Not verified

- Nobody else has played yet: we do not know what feels good or fair.
- A curved cut may make the game easier, because it can go around a bulge. Watch for this in the playtest.
- In the editor a crooked cheese is built in about 270 ms, 446 at worst, and one cut of it takes about 41 ms, 133 at worst; the first order's wheel takes 56 and 198. It was 35 and 54 before the eyes. The cheese shader has not been tried in a browser either. In the order with six kings each of the three cuts takes 45–65 ms, 103 at worst, plus about 8 ms for the new meshes; the island itself is built in about 170 ms. Not measured in a browser.
- The row of nine orders in the code has been played only by a script, with straight cuts near the centre. Whether it is fun, and how long it takes a person, is unknown.
- The kings' island may be too hard, see [design.md](design.md#what-is-cut).
- The step of 5 percentage points in the points formula is to be tuned in playtests, see [leaderboard.md](art/leaderboard.md#points).
- No HTML5 build has been made, so the download size is unknown.
- No font of our own is included: Cyrillic has not been checked in a browser.
- There is no sound.
