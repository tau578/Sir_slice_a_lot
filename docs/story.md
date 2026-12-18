# Story and progression

**Status: under discussion.** It replaces the list of seven orders in [brief.md](brief.md#progression). How the customers look is in [art/customers.md](art/customers.md).

## Agreed (Sergei, 2026-12-18)

- Customers: twins, a dragon straight after them, musketeers, a lion and a mouse, robbers, kings. The divorcing couple, the heirs, and the farmer with the tax office are out.
- Towards the end the Sir cuts more than cheese: people hear about him and bring him their disputes.
- The game may be a little longer than seven orders.
- The six kings are the last customers, right before the mouse with the Moon. So there are nine orders, then the epilogue.
- Aliens who ask the Sir to divide the galaxy were tried as order 10 after the kings and are out: they do not fit in. See the decision about the aliens in [decisions.md](decisions.md). The two generals are out too.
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

## Turning points **[proposal]**

- **The dragon returns.** In order 2 it has two heads, so one cut is enough. By order 6 it has grown a third.
- **The fame grows** from order to order. How to show it is open: there is no sign in the shop, see [decision 43](decisions.md).
- **The finale.** The six kings with their island are the last dispute and the largest one: six equal shares. After them comes the epilogue.
- **The epilogue.** Everyone has left and the cheese has run out. The mouse, who got the smaller share in order 4, comes back and points at the Moon. The Sir takes it down, and the player cuts off as much as they like: the only cut in the game that nobody weighs.

## Constraints

- Everything that is cut must be one solid closed shape with no hidden cavities, because shares are measured by volume. The blanket is a solid lump of clay.
- The silhouette must have no large gaps: the cut ends as soon as the knife leaves it, see [design.md](design.md#what-is-cut). Pirates with a ship were in the robbers' place until Sergei's cut ended between the mast and the hull, see [decision 33](decisions.md).
- Living things are never cut. The only exception is the round one in order 7, who asks for it himself: the cut shows plain clay, he is not hurt, and each piece grows into a whole one **[proposal]**, see [neverhood.md](art/neverhood.md#scene-by-scene-proposal).
