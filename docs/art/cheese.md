# Cheese

**Status: made in Unity; the look and the yellow colour are chosen from a mock-up (Sergei, 2026-12-18).** He has not judged the number and the size of the eyes in the game yet. The request (Sergei, 2026-12-18): the cheese looked like plasticine; study real references, and generate the meshes so that every cheese is a little different.

[Six cheeses](cheese-shapes.jpg) · [the same six cut in half](cheese-cut.jpg) · [the first order's wheel](cheese-even.jpg)

## What real cheese looks like

Photos of Emmental on Wikimedia Commons, only looked at, nothing is copied into the game: [holes on a cut](https://commons.wikimedia.org/wiki/File:%D7%92%D7%91%D7%99%D7%A0%D7%AA_%D7%A2%D7%99%D7%9F.jpg), [a hole against the light](https://commons.wikimedia.org/wiki/File:Emmental_Cheese_2holes.jpg), [a small piece](https://commons.wikimedia.org/wiki/File:Mustaleima.png), chunks of a wheel [one](https://commons.wikimedia.org/wiki/File:Emmental_015.jpg) and [two](https://commons.wikimedia.org/wiki/File:French_fair,_%C5%81%C3%B3d%C5%BA_Piotrkowska_Street_May_2015_12.jpg).

| Seen in the photos | What was wrong before | Now |
|---|---|---|
| A chunk of a wheel: flat sliced sides, a round back | A smooth pebble | A wheel with two sides sliced off |
| Pale, creamy flesh | One lemon yellow all over | Pale flesh, darker next to the rind |
| A thin, darker, matte rind; on a cut it is a narrow band | No rind | The same, 0.035 thick |
| Round and oval eyes of different sizes with a sharp rim | Five soft dents | Up to 30 eyes, cut by the knife like everything else |
| Inside an eye: amber, smooth, shiny | – | Darker and glossier with depth |
| Soft, warm edge of a shadow: light goes into the flesh | A hard one | Red light reaches further than blue |

## Rules

- The pattern must not lie about the volume: no painted holes, and the bumps on the flesh are fainter than any dent.
- The cheese has its own light strength and colour in the shader, the same in every scene and at any time of day, see [palette.md](palette.md#time-of-day). Only the direction and the shadows come from the scene.
- `ClayTwins.unity` uses variants of the two materials that cast no shadow on the customers.

## Open

- The shader still has the first, pale colours. The chosen yellow ones are in [art.md](../art.md#the-reference-frame). They were not compared with the four palettes.
- The number and the size of the eyes: Sergei has not looked at them in the game yet.
- **[not verified]** The shader computes its noise for every pixel. It has not been tried in a browser.
- The Moon still looks grey: is it made of cheese too?
