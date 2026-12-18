# Main menu

**Status: the title and the mock-ups are approved (Sergei, 2026-12-18).**

## Title

**"Поровну" in Russian, "Fair Share" in English** (Sergei, 2026-12-18). Chosen over "Sir Slice-a-lot", "Even Steven" and "Even Shares": [English versions](main-menu-english-names.jpg), [first logos](main-menu-logos.jpg).

A quick search on 2026-12-18 found no game on Steam or itch.io called exactly "Fair Share". It was not a trademark check.

## Mock-ups

All three are approved (Sergei, 2026-12-18).
Each picture shows Russian on the left and English on the right. The stall, the sky and the colours are placeholders until [art.md](../art.md) and [palette.md](palette.md) are agreed.

| Moment | Picture |
|---|---|
| Loading | [picture](main-menu-5-loading.jpg) |
| Menu | [picture](main-menu-1-title.jpg) |
| Right after the cut | [picture](main-menu-4-after-cut.jpg) |

## Behaviour

1. **Loading.** The title stands on the counter as plain clay and turns into cheese from left to right: that is the progress bar. No percentage. It has to be drawn by the web page before Unity starts, so it is two still pictures, clay and cheese, with a moving boundary between them.
2. **Menu.** The picture does not jump: the camera and the title stay where they were, the dawn sky appears behind and the twins come out. The title is the logo, there is no separate one.
3. **Start.** A swipe through the title, the same gesture as in the game. There is no "Play" button. The dashed line shows the gesture and disappears when the player starts a swipe.
4. **After the cut.** The word falls into two parts where the player cut it. The twins pull the parts to themselves, one is pleased, the other looks at his brother's share. No text judges the cut (Sergei, 2026-12-18): the faces are enough. Then order 1 begins by itself.
5. The trial cut is not scored and does not go into the table.
6. The first swipe also lets the browser play sound: browsers keep a page silent until the player does something.
7. The language is taken from the browser the first time and remembered after a switch. The title changes with the language.

## On the screen

| Element | Russian | English |
|---|---|---|
| Title | ПОРОВНУ | FAIR SHARE |
| Loading | Лепим сыр | Shaping the cheese |
| Hint | Режьте, чтобы начать | Slice to start |
| Results | Таблица лидеров | Leaderboard |
| Language switch | English | Русский |
| Sound | icon, on or off | icon, on or off |
| Palette | icon, a click turns on the next one | icon, a click turns on the next one |

Sizes, letters and the safe area follow [ui.md](ui.md). The wording of "Leaderboard" depends on [leaderboard.md](leaderboard.md).

## Settings and credits

Agreed (Sergei, 2026-12-18):

- No settings screen: sound and language are already in the menu. So is the palette: an icon next to the sound, four palettes, "Blue" by default (Sergei, 2026-12-18). Mock-up and behaviour: [palette.md](palette.md#switching-in-the-main-menu).
- The credits are shown at the very end, under the cut Moon: the author, the font and the sounds. They are not in the menu. The final screen is described in [leaderboard.md](leaderboard.md).

## Ideas not taken

- [Closed shutter](main-menu-2-shutter.jpg): cut the rope, the shutter rolls up, the twins are already there.
- [Sleeping twins](main-menu-3-sleep.jpg): the first cut is order 1 itself and counts straight away.

## Not verified

- Cutting the title in Unity. `PolygonTriangulator` supports outlines with holes, but nobody has tried the slicer on a word made of several letters.
