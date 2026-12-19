# Main menu

**Status: the title and the mock-ups are approved (Sergei, 2026-12-18). The menu is in `Game.unity` since 2026-12-19, [the loading screen](#in-unity) in the web page since the first HTML5 build.**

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
7. The language is taken from the browser and remembered after a switch, see [below](#the-language-of-the-browser). The title changes with the language.

## On the screen

| Element | Russian | English |
|---|---|---|
| Title | ПОРОВНУ | FAIR SHARE |
| Loading | Лепим сыр | Shaping the cheese |
| Hint, after a [mouse with the left button marked](hints-and-cuts.md#the-main-menu) (agreed 2026-12-19, in Unity) | Режьте, чтобы начать | Slice to start |
| Results | Доска почёта | Wall of Fame |
| Language switch, a [red button](ui.md#shared-rules-for-every-screen) | English | Русский |
| Sound | icon, on or off | icon, on or off |
| Palette | icon, a click turns on the next one | icon, a click turns on the next one |

Sizes, letters and the safe area follow [ui.md](ui.md). The link opens the board from [leaderboard.md](leaderboard.md), which also says why it is called so. The mock-ups show the older "Таблица лидеров" / "Leaderboard".

## In Unity

[Picture](main-menu-6-unity.jpg): the menu in Russian, in English with the Plum palette, after the cut, the Wall of Fame.

- The title is a real solid, `TitleWord`, cut by the same slicer as the cheese. Any line through it works, level ones too: then one twin gets the upper halves of the letters and the other the lower ones.
- The bigger part goes with the pleased face. Nobody says so in words.
- A click on a link does not start a swipe, and the links go away while the knife works.
- The language, the sound and the palette are remembered in the browser.
- "Again" on the receipt starts order 1; "Main menu" below it comes back here, with the title whole again, at dawn and with new shapes for the next game (Sergei, 2026-12-19).
- The language switch was a plain word like "Wall of Fame". It worked, but in playtest 2 Sergei asked for such a button, so it became a small dark lump of clay, like "Wall of Fame".
- **Both buttons look like the ones in the game** (Sergei, 2026-12-19, [decision 97](../decisions.md)): the red lump, 72 high, with clay letters in Rubik Black: [picture](main-menu-9-buttons.jpg). The letters are 40 instead of 48, or the Russian row does not fit; the sound and the palette stand a little further to the right for the same reason. The older pictures show the dark ones.
- **[proposal]** The dashes that show where to cut are cream, as in the mock-up; the line of the player's own swipe stays dark, as in the orders.
- **[proposal]** The twins stand a little lower than in the mock-up, or the sausages of the timber shop would hang over their foreheads.
- The loading screen is in the web page around the game, `Assets/WebGLTemplates/FairShare/index.html`: two pictures of the menu without the twins and the words, the title in clay and in cheese, and the second one opens from left to right. There are two pairs, one for each language. If the menu or the title changes, the pictures have to be made again.

## The language of the browser

Agreed (Sergei, 2026-12-19, [decision 93](../decisions.md)): a browser in Russian gets the Russian game, any other the English one.

- `Texts.Russian` asks Unity for `Application.systemLanguage`, and in a browser Unity takes it from `navigator.language`. That is the first language in the list of the browser, not the country or the keyboard.
- Once the player has used the switch in the menu, the choice is remembered and the browser is not asked any more.
- **Checked in a browser** on 2026-12-19, with a tiny separate build that held only `Texts.cs`, not with the game. The language of the browser was replaced by the page. Russian: `ru`, `ru-RU`, `ru-UA`, `ru-KZ`. English: `en`, `en-US`, `uk-UA`, `be`, `kk-KZ`, `de-DE`, `fr`, `zh-CN`, `sr-RS`. A switch in either direction was still there on the next visit.
- The loading screen follows the same rule, the remembered choice included: after a switch the game tells the page the language through `Page.jslib`. Checked in the HTML5 build: after a switch to English the next visit loads with "Shaping the cheese".

## Settings and credits

Agreed (Sergei, 2026-12-18):

- No settings screen: sound and language are already in the menu. So is the palette: an icon next to the sound, four palettes, "Blue" by default (Sergei, 2026-12-18). Mock-up and behaviour: [palette.md](palette.md#switching-in-the-main-menu).
- The credits are shown at the very end, under the cut Moon: the author, the font and the sounds. They are not in the menu. The final screen is described in [leaderboard.md](leaderboard.md).

## Ideas not taken

- [Closed shutter](main-menu-2-shutter.jpg): cut the rope, the shutter rolls up, the twins are already there.
- [Sleeping twins](main-menu-3-sleep.jpg): the first cut is order 1 itself and counts straight away.

## Not verified

- The title takes about 1 s to build in the editor, at the start and at the first switch of the language. Not measured in a browser, where it will be slower.
- A window that is not 16:9.
- Only a script has played the menu so far, with simulated mouse events.
