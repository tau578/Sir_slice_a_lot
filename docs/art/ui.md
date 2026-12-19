# In-game UI

**Status: the mock-ups are approved (Sergei, 2026-12-18).** Letters on the counter, the screens of one order, the task lines and the button. What is still marked **[proposal]** was not part of that approval. The page covers one order. The [leaderboard](leaderboard.md) and the [main menu](main-menu.md) have their own pages and take the shared rules from here.

## Agreed

- **Letters straight on the front of the counter** (Sergei, 2026-12-18), no plaques and no signboard. Chosen out of three: [A](ui-draft-a-ru.jpg). Not taken: [B, plaques and knives](ui-draft-b-ru.jpg), [C, a signboard](ui-draft-c-ru.jpg).
- **One exception: the result label "96,7 % точно"** (Sergei, 2026-12-19) stands in the centre of the screen, over the customers and the scales, see [the result label](#the-result-label).
- Display lettering is Rubik Black (900) with the clay effect (Sergei, 2026-12-18).
- Everything works in Russian and in English.

## Screens

Approved (Sergei, 2026-12-18): [Russian](ui-1-screens-ru.jpg), [English](ui-1-screens-en.jpg). The stall, the sky and most customers are stand-ins, and a cheese stands for the nugget.

| Moment | On the screen |
|---|---|
| The customers have come, orders 1, 5–9 and the Moon | Only [their line](../story.md#what-they-say-when-they-come), where the task will be; no item and no knives yet |
| Inspection, order 1 | The task, a [knife for each cut left](hints-and-cuts.md), two [mouse hints](hints-and-cuts.md#the-mouse-hints): left button "Режьте" / "Cut", right button "Вращайте" / "Turn" |
| Inspection, later orders | The task and the knives, no hints; only in order 2 "Turn" once more, if the item was never turned in order 1 |
| Inspection, order 7 | Also a hint that the cuts must not cross: "Три разреза, четыре куска" / "Three cuts, four pieces" |
| Unequal shares | Also the share owed, on the counter in front of each customer: 1/2, 1/3, 1/6 |
| Cut | The same. After each cut a knife goes and leaves a dent |
| Planned cuts made, pieces missing | "Не всем хватило" / "Not enough for everyone", one knife, and below it "2 куска из 3" / "2 pieces of 3" |
| Scale swinging | Nothing |
| Result | The [label](#the-result-label) "96,7 % точно" / "96.7% fair" in the centre, a percentage under each piece, the [customers' line](verdicts.md#on-the-screen), the button "Следующие" / "Next, please" |
| Transition | Nothing; the new task appears together with the cheese |

- The knives replaced the dashes of the approved pictures (Sergei, 2026-12-19, [decision 84](../decisions.md)): a dash looked like an exclamation mark. Both are in `Game.unity`. Colour alone never shows anything.
- The button is always in the same place. The customers' line is to its left, the [price tag with the points](leaderboard.md#screens) to its right, the percentages above them. Until the pairs got kitchen scales (2026-12-19) their line stood above the button.
- Removed compared with the prototype: the order number, the customers' names, the long hint, "owed", the language switch. Language and sound are in the main menu.
- No picture of a wheel cut into sectors: three sectors need three cuts to the centre, and the player has two straight ones.
- Letters never catch the mouse: a swipe can start on top of them. Only the button does.

## The result label

Agreed (Sergei, 2026-12-19): [Russian](result-1-centre-ru.jpg), [English](result-1-centre-en.jpg). It replaces "Мимо на 3,3 %" / "Off by 3.3%" of the first approved screens. In `Game.unity` since 2026-12-19, modelled from clay.

- It shows `max(0, 100 − 2E)` in percent, where `E` is the error from [design.md](../design.md) (Sergei, 2026-12-19, [decision 82](../decisions.md)). What one customer is missing another has too much of, and both count: an error of 3.3% is "93,4 % точно" / "93.4% fair". Until then it was `100 − E`, and the pictures on this page and on the others still show those numbers.
- Two lines in the centre of the screen: the number at size 124, the word at size 64 below it. At a height of 720 their middles are at 382 and 476. It stays until the player presses the button.
- Rubik Black with the clay effect, cream, with a dark outline `#2A1A24` about 7 wide: it stands over the sky, the customers and the food, which can be pale or dark. The outline was in the approved pictures, nobody discussed it separately.
- The number is shown below 1% of error too. The old proposal to hide it was about "Off by 0.0%".
- **[proposal]** A number that rounds to 100.0 is written without the decimal: "100 % точно" / "100% fair".
- **Known cost:** with six customers it covers the two middle pieces and touches two faces, see the last frame of the pictures. Sergei saw this and chose the centre.
- 60:40 gives 80%, 75:25 gives 50%, and from an error of 50% on it is 0%.

Not taken: [on the counter](result-2-counter-ru.jpg) ([en](result-2-counter-en.jpg)), [on a hanging sign](result-3-sign-ru.jpg) ([en](result-3-sign-en.jpg)), [first the centre, then the counter](result-4-centre-then-counter-ru.jpg) ([en](result-4-centre-then-counter-en.jpg)), which Claude had recommended; [other fonts and sizes, "accurate" and "spot on"](result-5-type.jpg). The counter with six scales and a small error: [ru](result-6-six-small-ru.jpg), [en](result-6-six-small-en.jpg), the upper two strips.

In the pictures the frames come from `Game.unity`. The numbers of the twins with "96,7 %" are set by hand, and a dragon stands for the large error on two pans.

## Tasks

Approved (Sergei, 2026-12-18): [All of them on the counter](ui-2-tasks.jpg). The task is a line the customers say. Two lines are newer than the picture: line 7 came with the [tribute to The Neverhood](neverhood.md), and line 8 Sergei wrote when the robbers replaced the pirates. The picture also has the old order, with the dragon before the blanket, and the line about the galaxy of the aliens, who are out. Orders and shares are in [story.md](../story.md#orders).

| No. | Russian | English |
|---|---|---|
| 1 | Двоим поровну | Equal shares for two |
| 2 | Каждой голове поровну | The same for each head |
| 3 | Один на всех. Поровну. | One for all. Equal shares. |
| 4 | Льву вдвое больше | Twice as much for the lion |
| 5 | Одеяло. Пополам. | The blanket. In half. |
| 6 | Теперь нас трое | There are three of us now |
| 7 | Мне скучно. Порежьте меня на четверых. | I'm bored. Make four of me. |
| 8 | На троих, пожалуйста. И без лишних вопросов. | Three ways, please. And no questions asked. |
| 9 | Остров. На шестерых. | The island. Six ways. |
| Moon | Луну. Сколько не жалко. | The Moon. Help yourself. |

Line 8 does not name the shares: the fractions in front of the robbers do. It is too long for one line even at size 30 (an estimate from the number of letters). So it takes two lines (Sergei, 2026-12-18): the first sentence is the task at full size, the second goes below it in small text, like "2 pieces of 3"; when pieces are missing, that message replaces both.

Line 7, measured in Rubik Black in a browser: at size 40 the Russian line is 896 wide (line 3 is 497), so it fits into 700 only at size 31, and then nothing is left for the three dashes. So it takes two lines too (Sergei, 2026-12-18), as line 8, but the other way round: "Мне скучно." small above, "Порежьте меня на четверых." below it at full size. The English line is 559 wide and would fit, but it is split in the same way in `Texts.cs`. Since 2026-12-19 "Мне скучно." comes first, alone, as [his line](../story.md#what-they-say-when-they-come), and the task follows it.

## Shared rules for every screen

Taken from the approved mock-ups. Sizes are given for a window height of 720.

- **One family, two voices.** Rubik Black with the clay effect for what is said out loud: tasks, percentages, titles, since 2026-12-19 every word on the counter, the small lines and the hints too ([decision 91](../decisions.md)). Rubik Medium (500) without the effect for the second buttons and notes; 500-700 in tables.
- **Sizes.** The result label 124 and 64, task 44, percentages 48 for two pieces and 30 for six, the shares owed 31, button 32, small text 22. Nothing is smaller than 18. The customers' line about the result and the second line under a task are 27, the points and the words of the hints 23. The letters are not modelled from clay below 30, because the clay eats them, except for those four, see [clay-lettering.md](clay-lettering.md).
- **Colours** (Sergei, 2026-12-19): cream letters and one red button, the same in all four palettes; the values, the button states and the contrast are in [palette.md](palette.md#letters-and-the-button). The pictures here are older and show the first colours. Letters go only on the counter, never on the sky, which changes from pale to dark; the [result label](#the-result-label) is the one exception and has a dark outline for it.
- **One main button per screen**, a red lump of clay: [normal, hover, pressed, keyboard focus](ui-3-button.jpg). Hover is lighter; pressed is darker, smaller and 3 lower; focus is a cream string around it. The main menu has no main button, because a cut starts the game, so "Wall of Fame" and the language are the same red lumps with clay letters ([decision 97](../decisions.md)). "Main menu" on the receipt, next to the red "Again", is a smaller dark lump with flat letters, Rubik Medium, size 22; the class is `quiet` in `Menu.uss`. Sound and palette are icons. See [clay-lettering.md](clay-lettering.md).
- **Text.** Customers' lines may have full stops. Buttons, hints and notes have none. No exclamation marks.
- **Numbers.** One decimal: `46,7 %` in Russian with a no-break space, `46.7%` in English.

## Languages and long strings

- The longest task takes 540 of the 700 free on the counter at size 39-44; none of the tasks above goes lower, except line 8, which takes two lines, and the Russian line 7, which does not fit together with its cuts left. With the knives: [hints-and-cuts.md](hints-and-cuts.md#the-cuts-left-knives). A longer one shrinks to 30 at most, then it is rewritten.
- The task and its knives are centred together, so both languages stay in the middle.
- The button is wide enough for both languages and does not change size.

## Window sizes

- The picture is fitted by height; a wider window only shows more at the sides.
- Everything stays in the middle 4:3. The last frame of each sheet is a 4:3 window with six customers.
- Narrower than 4:3, the camera moves back. **[not verified]**

## What is hard in UI Toolkit

Checked against the API reference shipped with the 6000.3.11f1 editor, not tried in a build. The clay letters and buttons of `Game.unity` are not in UI Toolkit but in the scene: [clay-lettering.md](clay-lettering.md#in-unity).

| In the mock-up | In UI Toolkit |
|---|---|
| Clay letters (an SVG filter: displaced edge, highlight, shadow) | No SVG filters. `filter` with a custom function or `-unity-material` could carry a clay shader. **[not verified]** in a browser. Simple fallback: plain Rubik Black with `text-shadow`. Not used: the letters are meshes in the scene |
| Clay button | A nine-slice picture. Not a USS border. Not used: the lump is a mesh in the scene |
| Dashes | Small pictures next to the label |
| Percentages and shares under the customers | Position from the scene through `RuntimePanelUtils.CameraTransformWorldToPanel` |
| Long strings | `-unity-text-auto-size` with a minimum of 30 for tasks. `CounterText` instead counts the letters: 0.66 of the size for one letter of Rubik Black |
| Rubik | Three separate files for the weights 500, 600 and 900, in `Assets/_Project/Fonts/`. Not the variable font: loading it crashed the editor. The style stays `normal`: `bold` would thicken the letters once more |
| Words centred on a point, after the language changes | `translate: -50%` is not applied again when only the size of the element changes. `ClayPose.KeepCentred` sets it again |

## Still open

- How letters appear and leave: "UI motion" in [animation.md](animation.md#topics).
