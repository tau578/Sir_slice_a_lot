# Leaderboard and results

**Status: approved (Sergei, 2026-12-18): the receipt, the points formula, the screens below and a list of your own games only.** What is still marked **[proposal]** was not part of that approval. **All of it is in `Game.unity` since 2026-12-19**, see [in Unity](#in-unity). The approved pictures have nine lines, as many as there are [orders](../story.md#orders) now, but from the old row: the aliens, who are out since, are the last line, the round one is missing, and the dragon returns before the married couple. The receipt for the present row is in [the receipt redrawn](#the-receipt-redrawn).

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
- The first game and the new record are [redrawn too](leaderboard-4-states.jpg), in Russian.
- **The column says "точно", not "мимо"** (Sergei, 2026-12-19, [decision 71](../decisions.md)): it shows the same number as the [label](ui.md#the-result-label), `100 − 2E` since [decision 82](../decisions.md). The English "fair" follows from the label and is a **[proposal]** here. The points do not change.
- The tightest line is "Lion and mouse": 9 is left between the name and the number.

## Points

`points = round(1000 × 0.5^(E / 0.05))`, where `E` is the error from `FairShare.cs`, see [design.md](../design.md). The same rule for all nine orders: 1000 at most for one, 9,000 for a game. The 9,000 follows from the formula and the number of orders; Sergei did not approve it separately. The Moon is not weighed and gives nothing. In the code: `Points.cs` in `SliceALot.Core`.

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
| The end of the game | The receipt, the cut Moon, the mouse, the five best games with this one marked red, the credits on a slip under the Moon, "Again", since 2026-12-19 also "Main menu" | [ru](leaderboard-3-slip-ru.jpg), [en](leaderboard-3-slip-en.jpg); with the old row: [ru](leaderboard-1-final-ru.jpg), [en](leaderboard-1-final-en.jpg) |
| First game | The same; places 2–5 are dashes. No "Record" stamp: there was nothing to beat | [states](leaderboard-4-states.jpg), left |
| New record | A red stamp on the receipt, the game takes place 1, the mouse cheers | [states](leaderboard-4-states.jpg), right |
| After each order | A clay price tag beside the button: the points. [In the game](result-7-unity.jpg) | [old picture](leaderboard-2-states.jpg), middle, still with the error |
| From the menu | The board with the five best games and their dates, "Back" | [states](leaderboard-2-states.jpg), bottom left |
| From the menu, nothing played yet | Five dashes and a line | [states](leaderboard-2-states.jpg), bottom right |

- **After an order only the points are shown** (Sergei, 2026-12-19): the big [label](ui.md#the-result-label) already says how exact the cut was. Before the label it also carried "Off by 3.3%". They stand to the right of the button, the customers' line to the left.
- **The points are on a price tag of clay** (2026-12-19, [decision 89](../decisions.md)). Before, they were on a torn bit of receipt, and Sergei found it ugly and out of keeping with the buttons. **[proposal]** The tag: cream, as high and as thick as the button, pointed on the left, a hole in a red ring, the letters in dark plum, size 34 at 1920 x 1080. It is not a button: not red, and it does not answer to the mouse.
- If this game is not among the best five, the board has no red line.
- A game left halfway does not go into the table.
- Everything stays in the middle 4:3 of the window.

## In Unity

[Picture](leaderboard-5-unity.jpg): the old bit of receipt in both places, the receipt with a record in two languages.

- The paper and the boards are meshes, the letters on them are UI Toolkit and move together with them. The recipe of the meshes is `Stage/Source~/Papers.cs`.
- The games are kept in the browser as one line of text, the points and the date of each: `Records.cs`, `BestGames.cs`.
- An order that was not played has a dash on the receipt. It happens only with the digit keys; such a game does not go to the board.
- The credit for the music is the full text with "https://"; the address of the licence is broken into two lines.
- The Moon is smaller here than when it is cut, and the mouse stands aside, so that both fit beside the receipt.

## Texts

| Where | Russian | English |
|---|---|---|
| Receipt, title | Поровну | Fair Share |
| Receipt, columns | точно, очки | fair **[proposal]**, points |
| Lines 1–6 | Близнецы, Дракон, Мушкетёры, Лев и мышь, Муж и жена, Снова дракон | Twins, Dragon, Musketeers, Lion and mouse, Married couple, Dragon again |
| Line 7, the [round one](neverhood.md) | Круглый **[proposal]** | The round one **[proposal]** |
| Lines 8–9 | Грабители, Короли | Robbers, Kings |
| Last line | Луна: даром | The Moon: free |
| Total | Итого, из 9 000 | Total, of 9,000 |
| Bottom of the receipt | Луна возврату не подлежит | No refunds on the Moon |
| Stamp | Рекорд | Record |
| Board, menu link | Доска почёта | Wall of Fame |
| Empty board | Сыр ещё цел | The cheese is still whole |
| Buttons | Ещё раз, Главное меню, Назад | Again, Main menu, Back |
| After an order, on the price tag | 633 очка | 633 points |
| Credits | Автор: Сергей Воронов, Шрифт: Rubik | Made by Sergei Voronov, Typeface: Rubik |

The [text](sound.md#credit) that the licence of the music requires stands on the [slip](#the-receipt-redrawn), in English in both languages.

## Type

Rubik for everything, as in [ui.md](ui.md#shared-rules-for-every-screen). Black for the title, the total and buttons; 500–700 without the clay effect for names and numbers. Digits have equal width and are aligned to the right, so that the column reads at a glance. The smallest text is 18 at a window height of 720.

## Not verified

- What happens to the points when a cut leaves a lot of crumbs: they count as an error, and nobody has played it yet.
- A window that is not 16:9, and a browser.
