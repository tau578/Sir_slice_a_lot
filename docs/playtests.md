# Playtests

## First: the grey prototype

Questions from the brief:

| No. | Question | What we look at | Bad sign |
|---|---|---|---|
| 1 | Is cutting pleasant without a story or points? | Comments out loud, repeated cuts | Cuts once and hands the mouse back |
| 2 | Is there room for skill? | Error in attempts 1–5 and 6–10 | Almost always below 1%, or scattered with no improvement |
| 3 | Do they want another go? | Number of voluntary "Again" presses | Fewer than three |

**If the second point fails,** change the shape of the cheese and the view; do not add content.

### How to run it

There is no build, so we play in the editor: the `Prototype` scene (not `Progression`, which is for checking the order of the customers), Game window maximised, Play.

1. Before Play, set `firstSeed` on the "Game" object: 1 for odd players, 6 for even ones. Shapes 6–10 then come last for some and first for others, so growing skill cannot be confused with easier shapes. At 0 the shapes are random; set it back to 0 after the playtest.
2. Sit the person down at the game and explain nothing.
3. Write down whether they worked out that the right button rotates and that the knife must go from edge to edge, and after how many seconds. Separately: do they cut straight or along a curve.
4. Do not ask them to continue until they stop by themselves: that answers the third question.
5. If there were fewer than ten attempts, ask them to play up to ten: that answers the second. Compare attempts 1–5 and 6–10 even if they played more.
6. Copy the `[Playtest]` lines from the console before the next run. Their contents are described in [architecture.md](architecture.md#running-and-checking).

## Results

No names: player 1, player 2.

| Date | Player | "Again" unprompted | Attempts in total | Error, attempts 1–5 | Error, attempts 6–10 | Observations | What we change |
|---|---|---|---|---|---|---|---|
