# Leaderboard and results

**Status: approved (Sergei, 2026-12-18): the receipt, the points formula, the screens below and a list of your own games only.** What is still marked **[proposal]** was not part of that approval. Nothing here is in Unity yet. The approved pictures have nine lines, as many as there are [orders](../story.md#orders) now, but from the old row: the aliens, who are out since, are the last line, the round one is missing, and the dragon returns before the married couple. The receipt for the present row is in [the receipt redrawn](#the-receipt-redrawn).

## Agreed

- **The final screen is a shop receipt** (Sergei, 2026-12-18): every order is a line, the total is at the bottom, the best games hang beside it. Chosen out of three first drafts: [B](leaderboard-b-receipt.jpg). Not taken: [A, a board](leaderboard-a-board.jpg), [C, the cut cheeses on the counter](leaderboard-c-counter.jpg) ([en](leaderboard-c-counter-en.jpg)). The drafts show the old seven orders.
- **Points: every 5 percentage points of error halve them** (Sergei, 2026-12-18), see below.
- **The screens and their texts** (Sergei, 2026-12-18): [the end of the game](leaderboard-1-final-ru.jpg), [the other states](leaderboard-2-states.jpg).
- **Only your own best games, kept in this browser** (Sergei, 2026-12-18). This confirms [decision 12](../decisions.md): no server, no names, no shared ranking.
- **The list is called "Доска почёта" in Russian, "Wall of Fame" in English** (Sergei, 2026-12-18), on the board and in the menu link. It is a real board hanging in the shop, and all five places belong to the same person. Not taken: "Таблица лидеров" / "Leaderboard", "Лучшие игры" / "Best games", "Глаз-алмаз" / "A Good Eye", "Лучшие чеки" / "Best Receipts", "Зал славы" / "Hall of Fame".

## The receipt redrawn

**The credits stand on a paper slip of their own under the Moon** (Sergei, 2026-12-18): [ru](leaderboard-3-slip-ru.jpg), [en](leaderboard-3-slip-en.jpg). The credit for the music is the [full text](sound.md#credit) its licence asks for, so no links are needed. The pictures leave out "https://" in the address of the licence; the game should show the text exactly as it is there.

The pictures show the nine orders of the present row. The places and sizes of the receipt and the board did not change. The numbers are placeholders. The clay has no fingerprints, as agreed in [art.md](../art.md#agreed).

- Not taken: the credits as letters on the counter, with the title and the licence as links ([ru](leaderboard-3-final-ru.jpg), [en](leaderboard-3-final-en.jpg)).
- The slip stays in the middle 4:3, and its text is size 18, the smallest allowed.
- The [other states](leaderboard-2-states.jpg) still show the old row and the old credits on the counter.
- The column "мимо" / "off by" may change together with the new label on the result screen, which is being discussed.

## Points

`points = round(1000 × 0.5^(E / 0.05))`, where `E` is the error from `FairShare.cs`, see [design.md](../design.md). The same rule for all nine orders: 1000 at most for one, 9,000 for a game. The 9,000 follows from the formula and the number of orders; Sergei did not approve it separately. The Moon is not weighed and gives nothing. Not in the code yet.

| Error | Points |
|---|---|
| 0% | 1000 |
| 1% | 871 |
| 3.6%, crooked cheese halved by its outline | 607 |
| 5.1%, crooked cheese cut blind | 493 |
| 8.6%, nugget cut blind | 304 |
| 10% | 250 |
| 14.3%, island cut blind | 138 |

- Why not a threshold: with 0.25 from the brief a blind cut of the cheese gives 796, with 0.10 everything from 10% up gives zero, and the island is not worth trying. Here a better cut always earns more.
- The 5 is to be tuned in playtests. The errors come from simple strategies that divide in half, not from people or the real shares.
- **[proposal]** The points are computed from the exact error, not from the rounded one on the screen, and the total is the sum of the rounded points, so that the receipt adds up.

## Screens

The numbers are placeholders, but the points and the total follow the formula. The palette is "Blue" from [palette.md](palette.md), the night and the mouse are from the approved [finale](animation.md#finale-the-sir-takes-the-moon-down), the rules for letters and buttons are from [ui.md](ui.md#shared-rules-for-every-screen). The stall is a stand-in: the [timber shop](../art.md#agreed) was chosen while these were being drawn.

| Moment | On the screen | Picture |
|---|---|---|
| The end of the game | The receipt, the cut Moon, the mouse, the five best games with this one marked red, the credits on a slip under the Moon, "Again" | [ru](leaderboard-3-slip-ru.jpg), [en](leaderboard-3-slip-en.jpg); with the old row: [ru](leaderboard-1-final-ru.jpg), [en](leaderboard-1-final-en.jpg) |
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
| Lines 1–6 | Близнецы, Дракон, Мушкетёры, Лев и мышь, Муж и жена, Снова дракон | Twins, Dragon, Musketeers, Lion and mouse, Married couple, Dragon again |
| Line 7, the [round one](neverhood.md) | Круглый **[proposal]** | The round one **[proposal]** |
| Lines 8–9 | Грабители, Короли | Robbers, Kings |
| Last line | Луна: даром | The Moon: free |
| Total | Итого, из 9 000 | Total, of 9,000 |
| Bottom of the receipt | Луна возврату не подлежит | No refunds on the Moon |
| Stamp | Рекорд | Record |
| Board, menu link | Доска почёта | Wall of Fame |
| Empty board | Сыр ещё цел | The cheese is still whole |
| Buttons | Ещё раз, Назад | Again, Back |
| After an order | Мимо на 3,3 % | Off by 3.3% |
| Credits | Автор: Сергей Воронов, Шрифт: Rubik | Made by Sergei Voronov, Typeface: Rubik |

The music has to join the credits as soon as a scene plays it: its licence requires the [text](sound.md#credit). It stands on the [slip](#the-receipt-redrawn), in English in both languages.

## Type

Rubik for everything, as in [ui.md](ui.md#shared-rules-for-every-screen). Black for the title, the total and buttons; 500–700 without the clay effect for names and numbers. Digits have equal width and are aligned to the right, so that the column reads at a glance. The smallest text is 18 at a window height of 720.

## Not verified

- What happens to the points when a cut leaves a lot of crumbs: they count as an error, and nobody has played it yet.
- The receipt in UI Toolkit. The paper is a picture, the lines on it are ordinary labels.
