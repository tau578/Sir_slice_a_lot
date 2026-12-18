# Leaderboard and results

**Status: the receipt and the points formula are chosen (Sergei, 2026-12-18).** The screens redrawn for nine orders wait for his approval; everything marked **[proposal]** is not approved yet.

## Agreed

- **The final screen is a shop receipt** (Sergei, 2026-12-18): every order is a line, the total is at the bottom, the best games hang beside it. Chosen out of three first drafts: [B](leaderboard-b-receipt.jpg). Not taken: [A, a board](leaderboard-a-board.jpg), [C, the cut cheeses on the counter](leaderboard-c-counter.jpg) ([en](leaderboard-c-counter-en.jpg)). The drafts show the old seven orders.
- **Points: every 5 percentage points of error halve them** (Sergei, 2026-12-18), see below.

## Open question

Does "leaderboard" mean your own best games in this browser ([decision 12](../decisions.md)) or a ranking shared by all players? A shared one needs a server, protection against cheating and names. The screens below show your own games, as decision 12 says; for a shared ranking the date becomes a name.

## Points

`points = round(1000 × 0.5^(E / 0.05))`, where `E` is the error from `FairShare.cs`, see [design.md](../design.md). The same rule for all nine orders: 1000 at most for one, 9000 for a game. The Moon is not weighed and gives nothing. Not in the code yet.

| Error | Points |
|---|---|
| 0% | 1000 |
| 1% | 871 |
| 3.1%, crooked cheese halved by its outline | 651 |
| 5.6%, crooked cheese cut blind | 460 |
| 8.6%, nugget cut blind | 304 |
| 10% | 250 |
| 14.3%, island cut blind | 138 |

- Why not a threshold: with 0.25 from the brief a blind cut of the cheese gives 776, with 0.10 everything from 10% up gives zero, and the island is not worth trying. Here a better cut always earns more.
- The 5 is to be tuned in playtests. The errors come from simple strategies that divide in half, not from people or the real shares.
- **[proposal]** The points are computed from the exact error, not from the rounded one on the screen, and the total is the sum of the rounded points, so that the receipt adds up.

## Screens **[proposal]**

The numbers are placeholders, but the points and the total follow the formula. The palette is "Blue" from [palette.md](palette.md), the night and the mouse are from the approved [finale](animation.md#finale-the-sir-takes-the-moon-down), the rules for letters and buttons are from [ui.md](ui.md#shared-rules-for-every-screen). The stall is a stand-in: the [timber shop](../art.md#agreed) was chosen while these were being drawn.

| Moment | On the screen | Picture |
|---|---|---|
| The end of the game | The receipt, the cut Moon, the mouse, the five best games with this one marked red, the credits under the Moon, "Again" | [ru](leaderboard-1-final-ru.jpg), [en](leaderboard-1-final-en.jpg) |
| First game | The same; places 2–5 are dashes. No "Record" stamp: there was nothing to beat | [states](leaderboard-2-states.jpg), top left |
| New record | A red stamp on the receipt, the game takes place 1, the mouse cheers | [states](leaderboard-2-states.jpg), top right |
| After each order | The first bit of the receipt sticks out from under the scale: the error and the points | [states](leaderboard-2-states.jpg), middle: ru, en |
| From the menu | The board with the five best games and their dates, "Back" | [states](leaderboard-2-states.jpg), bottom left |
| From the menu, nothing played yet | Five dashes and a line | [states](leaderboard-2-states.jpg), bottom right |

- The bit of receipt replaces the plain line "Off by 3.3%" of the approved [result screen](ui.md#screens): the same words, now on paper and with the points. The percentages and the button stay where they are.
- If this game is not among the best five, the board has no red line.
- A game left halfway does not go into the table.
- Everything stays in the middle 4:3 of the window.

## Texts

| Where | Russian | English |
|---|---|---|
| Receipt, title | Поровну | Fair Share |
| Receipt, columns | мимо, очки | off by, points |
| Lines 1–9 | Близнецы, Дракон, Мушкетёры, Лев и мышь, Снова дракон, Муж и жена, Грабители, Короли, Инопланетяне | Twins, Dragon, Musketeers, Lion and mouse, Dragon again, Married couple, Robbers, Kings, Aliens |
| Last line | Луна: даром | The Moon: free |
| Total | Итого, из 9 000 | Total, of 9,000 |
| Bottom of the receipt | Луна возврату не подлежит | No refunds on the Moon |
| Stamp | Рекорд | Record |
| Board | Лучшие игры | Best games |
| Empty board | Сыр ещё цел | The cheese is still whole |
| Buttons | Ещё раз, Назад | Again, Back |
| After an order | Мимо на 3,3 % | Off by 3.3% |
| Credits | Автор: Сергей Воронов, Шрифт: Rubik | Made by Sergei Voronov, Typeface: Rubik |

The sounds join the credits when there are any. The [main menu](main-menu.md) calls its link "Таблица лидеров" / "Leaderboard"; if the list stays your own, "Лучшие игры" / "Best games" is the more exact name.

## Type

Rubik for everything, as in [ui.md](ui.md#shared-rules-for-every-screen). Black for the title, the total and buttons; 500–700 without the clay effect for names and numbers. Digits have equal width and are aligned to the right, so that the column reads at a glance. The smallest text is 18 at a window height of 720.

## Not verified

- What happens to the points when a cut leaves a lot of crumbs: they count as an error, and nobody has played it yet.
- The receipt in UI Toolkit. The paper is a picture, the lines on it are ordinary labels.
