# Story and progression

**Status: under discussion.** It replaces the list of seven orders in [brief.md](brief.md#progression). How the customers look is in [art/customers.md](art/customers.md).

## Agreed (Sergei, 2026-12-18)

- Customers: twins, a dragon straight after them, musketeers, a lion and a mouse, robbers, kings. The divorcing couple, the heirs, and the farmer with the tax office are out.
- Towards the end the Sir cuts more than cheese: people hear about him and bring him their disputes.
- The game may be a little longer than seven orders.
- The six kings are the last customers, right before the mouse with the Moon. So there are nine orders, then the epilogue.
- Aliens who ask the Sir to divide the galaxy were tried as order 10 after the kings and are out: they do not fit in. See [decision 66](decisions.md). The two generals are out too.
- Order 7 is a tribute to The Neverhood: the round customer asks to be cut in four himself. The husband and wife now come before the dragon with three heads. See [neverhood.md](art/neverhood.md) and [decision 57](decisions.md).

## Orders

The customers, what is cut and the order are agreed (Sergei, 2026-12-18), and so are the shares and the cuts of order 7. The other shares and numbers of cuts are a **[proposal]** to be tried in the prototype.

The code has this row in `Order.cs`.

| No. | Customers | What is cut | Shares | Planned cuts | What is new |
|---|---|---|---|---|---|
| 1 | Twins | Even cheese | 1:1 | 1 | the basic action |
| 2 | Dragon with two heads | Crooked cheese | 1:1 | 1 | you have to turn and inspect |
| 3 | Four musketeers | Cheese | 1:1:1:1 | 2 | errors add up |
| 4 | Lion and mouse | Cheese | 2:1 | 1 | shares can differ |
| 5 | Husband and wife | Their blanket | 1:1 | 1 | not cheese: a flat, crumpled shape |
| 6 | The same dragon, now with three heads | Cheese | 1:1:1 | 2 | the "in half" habit does not work |
| 7 | The round one, alone | Himself | 1:1:1:1 | 3 | the customer is the item; the cuts must not cross |
| 8 | Robbers: boss, safecracker, lookout | Their gold nugget | 3:2:1 | 2 | three different shares |
| 9 | Six kings | An island with a mountain | 1:1:1:1:1:1 | 3 | one cut divides several pieces at once |
| – | The mouse | The Moon | any | 1 | no scale and no points |

The robbers are owed by their part in the robbery: the boss made the plan, the safecracker opened the safe, the lookout stood in the street. The joke: thieves bring stolen goods and demand a fair division.

At the brief's 40 seconds per order the nine orders take 6 minutes, plus the epilogue **[not verified]**.

Spare order: a polar bear and a penguin with an iceberg.

## What they say when they come

**Agreed** (Sergei, 2026-12-19), except what is marked. In `Game.unity` since the same day.

The story in one sentence: people came to the shop for cheese, then they started coming for a fair division; by night the cheese is gone and only the Moon is left. The picture already told it: the time of day, the goods that give way to gifts, the bigger and bigger disputes. But no task ever named the cheese, so a blanket was no surprise.

First the customers come up and say one line, with the counter still empty. Then the item falls and the [task](art/ui.md#tasks) takes the place of the line. [The three ways that were compared](art/intro-1-variants-ru.jpg), [all the lines](art/intro-2-lines-ru.jpg), [in the game, both languages](art/intro-3-game.jpg).

| No. | Russian | English **[proposal]** | What it does |
|---|---|---|---|
| 1 | Нам сыра. | Some cheese, please. | An ordinary cheese shop |
| 2–4 | – | – | The player gets used to cheese, the pace stays |
| 5 | Мы не за сыром. / Говорят, вы делите что угодно. | We're not here for cheese. / We hear you can divide anything. | The turn: word has spread |
| 6 | Это снова мы. | It's us again. | Customers come back |
| 7 | Мне скучно. | I'm bored. | It used to stand above the task |
| 8 | Мы тоже не за сыром. | We're not here for cheese either. | The joke repeats |
| 9 | О вас говорят при дворе. / При всех шести. | They speak of you at court. / At all six. | The height of the fame |
| Moon | А правда, что Луна / тоже сделана из сыра? | Is it true the Moon / is made of cheese too? | All day people brought things that are not cheese. The mouse still thinks about cheese, and looks at the only round yellow thing left |

- After "/" comes the small line below.
- No line praises or blames the cutting: it has to fit after a bad cut too.
- The round one is the customer himself, so he falls first and speaks afterwards.
- Rejected: the line in small text above the task, easy to miss and the item gives the joke away; a speech bubble, which breaks the rule "letters only on the counter" and has no room next to six kings. For the mouse: "Сыр ещё остался?" and "А я за сыром.", which was in the game until playtest 2.
- The mouse's line is Sergei's (2026-12-19, [decision 80](decisions.md)). It asks the question to which the cut is the answer, so it is clear why the mouse points at the Moon. The break into two lines is Claude's: in one line the Russian text would be about 1140 wide at the smallest size (an estimate from its first half), and the task has 1050.

## Turning points **[proposal]**

- **The dragon returns.** In order 2 it has two heads, so one cut is enough. By order 6 it has grown a third.
- **The fame grows** from order to order. The [customers' lines](#what-they-say-when-they-come) tell it; there is no sign in the shop, see [decision 43](decisions.md).
- **The finale.** The six kings with their island are the last dispute and the largest one: six equal shares. After them comes the epilogue.
- **The epilogue.** Everyone has left and the cheese has run out. The mouse, who got the smaller share in order 4, comes back, asks whether the Moon is made of cheese too and points at it. The Sir takes it down, and the player cuts off as much as they like: the only cut in the game that nobody weighs.

## Constraints

- Everything that is cut must be one solid closed shape with no hidden cavities, because shares are measured by volume. The blanket is a solid lump of clay.
- The silhouette must have no large gaps: the cut ends as soon as the knife leaves it, see [design.md](design.md#what-is-cut). Pirates with a ship were in the robbers' place until Sergei's cut ended between the mast and the hull, see [decision 33](decisions.md).
- Living things are never cut. The only exception is the round one in order 7, who asks for it himself: the cut shows plain clay, he is not hurt, and each piece grows into a whole one **[proposal]**, see [neverhood.md](art/neverhood.md#scene-by-scene-proposal).
