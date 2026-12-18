# Leaderboard and results

**Status: layout B, the receipt, is chosen (Sergei, 2026-12-18).** The rest is under discussion.

## Agreed

- **The final screen is a shop receipt** (Sergei, 2026-12-18): every order is a line, the total is at the bottom, the best games hang beside it. Chosen out of three: [B](leaderboard-b-receipt.jpg). Not taken: [A, a board](leaderboard-a-board.jpg), [C, the cut cheeses on the counter](leaderboard-c-counter.jpg) ([en](leaderboard-c-counter-en.jpg)).

The mock-ups were drawn before the new [story](../story.md#orders). To redraw: nine orders instead of seven, the new customers, and no points for the Moon, because the epilogue is not weighed.

## Open questions

1. Does "leaderboard" mean your own best games in this browser ([decision 12](../decisions.md)) or a ranking shared by all players? A shared one needs a server, protection against cheating and names.
2. The points formula, below.

## Points

The error is already computed in `FairShare.cs`: the part of the item that went to the wrong person, see [design.md](../design.md). Points are not in the code yet. The same rule for every order, 1000 at most, so 9000 for nine orders.

| Error | Threshold 0.25 (brief) | Threshold 0.10 ([design.md](../design.md#what-this-changes-in-the-brief)) | Halving **[proposal]** |
|---|---|---|---|
| 0% | 1000 | 1000 | 1000 |
| 1% | 960 | 900 | 871 |
| 3.1%, crooked cheese halved by its outline | 876 | 690 | 651 |
| 5.6%, crooked cheese cut blind | 776 | 440 | 460 |
| 8.6%, nugget cut blind | 656 | 140 | 304 |
| 10% | 600 | 0 | 250 |
| 14.3%, island cut blind | 428 | 0 | 138 |

**[proposal]** Every 5 percentage points of error halve the points: `1000 × 0.5^(E / 0.05)`. It is about as strict as 0.10 on the cheese, and it never drops to zero, so a better cut of the nugget or the island still earns more. The 5 is to be tuned in playtests. The errors come from simple strategies that divide in half, not from people or the real shares.

The numbers in the mock-ups are placeholders made with the 0.10 threshold.

## Type **[proposal]**

Rubik for everything, as in [ui.md](ui.md#shared-rules-for-every-screen). Black with the clay effect for headings, the total and buttons. Weights 500–700 without the distortion for names and numbers, so that small digits stay sharp.

## Still to do

The redrawn receipt in both languages, the line after each order, the leaderboard opened from the menu, the first game, an empty list, a new record, and names if they are needed.
