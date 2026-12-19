# What the customers say about the result

**Status: the steps and the Russian lines are agreed (Sergei, 2026-12-18), the English lines and the place on the screen too (Sergei, 2026-12-19).** What is marked **[proposal]** was not confirmed separately. In the code since 2026-12-18: `ErrorStep.cs`, `Texts.cs`, shown in `Game.unity`.

## Agreed

- **The result is judged in steps of 10% of error** (Sergei, 2026-12-18). The error is `E` in [design.md](../design.md); the screen shows [`100 − 2E`](ui.md#the-result-label), so an error of 3.3% is "93,4 % точно", and the step "10–20%" below is 80–60% on the screen. The steps count `E` and did not change with the formula of the label.
- The first step is divided into three: below 1%, below 5%, below 10%. Half of the blind cuts of a crooked cheese are within 5.1% and only one in ten is worse than 13.5%, see [design.md](../design.md#why-the-shape-is-so-crooked). With one step for all of them the player would see the same line too often.
- **The customers say the line**, as they say the task. Not taken: the dry voice of the receipt ("Усушка, утруска").
- The points do not change: they are computed from the exact error, see [leaderboard.md](leaderboard.md#points).

## Lines

A lower limit belongs to its step: exactly 10% is "10–20%". The English lines are agreed (Sergei, 2026-12-19).

| Off by | For example, for two | Russian | English |
|---|---|---|---|
| below 1% | 50:50 | Даже поспорить не о чем. | Nothing to argue about. |
| | | Перевесьте. Не верим. | Weigh it again. We don't believe it. |
| | | Подозрительно честно. | Suspiciously fair. |
| 1–5% | 53:47 | На глаз как в аптеке. | Good as a pharmacist's scale. |
| | | Придраться можно, но лень. | We could complain, but why bother. |
| | | Почти честно. Сойдёт. | Almost fair. It'll do. |
| 5–10% | 57:43 | Сделаем вид, что не заметили. | We'll pretend we didn't notice. |
| | | Кому-то повезло. Чуть-чуть. | Somebody got lucky. Slightly. |
| | | Спишем на крошки. | Let's blame the crumbs. |
| 10–20% | 65:35 | Кто-то сегодня любимчик. | Somebody is the favourite today. |
| | | Теперь нам есть что обсудить. | Now we have something to discuss. |
| 20–30% | 75:25 | А пришли друзьями. | And we came here as friends. |
| | | Один доволен. Угадайте кто. | One of us is happy. Guess who. |
| 30–40% | 85:15 | Вы делили или отнимали? | Was that division or subtraction? |
| | | Просили разрезать, а не рассорить. | We asked for a cut, not a feud. |
| 40–50% | 95:5 | Одним всё, другим опыт. | Some get it all, some get experience. |
| | | Это не доля, это сдача. | That's not a share, that's change. |
| from 50% | impossible with two pieces | Проще было не резать. | Better not to have cut it at all. |
| | | В следующий раз режем сами. | Next time we'll cut it ourselves. |

## Rules for new lines

- One set for all nine orders. So no "cheese", because a blanket, a nugget and an island are cut too, and no "equal", because the lion and the robbers are owed unequal shares.
- Full stops are fine, exclamation marks are not, as in [ui.md](ui.md#shared-rules-for-every-screen).
- **[proposal]** A line is not repeated within one game while its step still has an unused one. The first three steps have three lines each because most results are expected there.
- The epilogue has no line: nobody weighs the Moon.

## On the screen

Agreed (Sergei, 2026-12-19): [Russian](result-1-centre-ru.jpg), [English](result-1-centre-en.jpg).

- The line stands on the counter, to the left of the button, while the [big label](ui.md#the-result-label) is in the centre of the screen.
- **It is in [clay letters](clay-lettering.md), like the task and the percentages** (Sergei, 2026-12-19, [decision 89](../decisions.md)): [pictures from the game](result-7-unity.jpg). Before this it was flat small text, size 22.
- **[proposal]** The size is 40 at 1920 x 1080. A line longer than 18 characters breaks into two, where the halves are closest in length, rather after a comma or a full stop: `Texts.InTwoLines`. For the two lines the percentages stand 23 points higher than at first.
- **There is a gap under the row** (Sergei, 2026-12-19, [decision 92](../decisions.md)): the line, the button and the price tag stand 16 points higher than before, about 24 points above the edge of the frame. The three move together, in `Counter.uss`.
- The label is shown on every step, below 1% of error too. Before this the line was to stand there alone.
- In `Game.unity` since 2026-12-19. A script showed all 19 lines in both languages: the widest, "something to discuss.", takes 519 of 1920 and ends 18 before the button. A new line must not be wider: there is no check in the game.

## Together with the reactions

The limits of the [three reactions](animation.md#the-test-scene-in-unity) do not follow the steps of the lines (Sergei, 2026-12-18): far off starts at 15%, in the middle of the step 10–20%. So the same line can come with the quarrel over the piece or with despair and laughter.

| Off by | Reaction |
|---|---|
| below 5% | the nod |
| 5–15% | a little off: the quarrel over the piece |
| from 15% | far off: despair and laughter |

Rejected: far off from 10%, so that the line and the gesture change together.

## Not verified

- How often each step comes up for people. The shares of blind cuts are a calculation for one cheese divided in half.
- The lines in a window that is not 16:9.
