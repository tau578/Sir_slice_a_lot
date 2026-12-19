# The page on itch.io

**Status: a draft, made on 2026-12-18. Nobody but Sergei can see it.** The build for it is ready since 2026-12-19; Sergei uploads it himself, and it is not known here whether it is already there. Sergei asked for the page; everything on it is a **[proposal]** until he has looked at it.

- Page: <https://sergeivoronov.itch.io/fair-share> (opens only for its owner while it is a draft)
- Editing: <https://itch.io/game/edit/5661981>

## What is on it

| Field | Value |
|---|---|
| Title | Fair Share |
| Tagline | Cut cheese by eye. Try not to offend the dragon. |
| Description | English first, then Russian under the heading "Поровну": what the game is, how to play, the languages. The kings and the Moon are not mentioned in the text |
| Kind, status | HTML, "In development" |
| Price | No payments |
| Genre, tags | Puzzle; 3d, casual, funny, short, mouse-only, stop-motion, food, cartoon |
| Generative AI | Yes: graphics, text, code. Not sound: the sounds are by people, see [assets.md](assets.md) |
| Window | 960×540 in the page, with a full screen button; not marked as mobile friendly |
| Metadata | Mouse, English and Russian, a few minutes |
| Comments | On, the default of itch.io |
| Colours | Background `#8FA9C4`, page `#F6F0E2`, text `#2B2440`, links `#B8331C`, headings `#8E3140`, buttons `#D8452E`; most come from "Blue" in [palette.md](art/palette.md) |

## Pictures

All are in [itch/](itch/).

- [Cover](itch/cover.png), 1260×1000: the two-headed dragon quarrels with itself over a cheese.
- [Key art](itch/key-art.jpg), 1920×1080: almost all the customers (one king and the smallest robber did not fit) look at one cheese, the Sir's hand with the knife in front. On the page it is the "Embed BG", the picture behind the button that starts the game. itch.io does not scale that picture, so the page has [a copy of exactly 960×540](itch/key-art-960.jpg), the size of the window.
- [Background](itch/background.jpg), 1440×1080: cheese, the customers' gifts and the goods of the shop on blue clay. It has no seams and repeats in both directions from the centre; at a window 1536 wide about 280 pixels are seen on each side of the column.
- Screenshots, 1920×1080, from a scripted run of `Game.unity` on 2026-12-18: [lion and mouse](itch/screenshot-1.jpg), [musketeers](itch/screenshot-2.jpg), [the round one](itch/screenshot-3.jpg), [robbers](itch/screenshot-4.jpg), [kings](itch/screenshot-5.jpg). On the page the musketeers come first. The Moon is left out so as not to give the finale away. They were taken before commit 6c32284 and show the old look: the robbers' boss still has the fez (now a red beret), and the back rows of musketeers and kings have the old poses.

## How the pictures were chosen

Sergei chose on 2026-12-19 (decision 77): key art A, cover C, background 3 with more things on it. The drafts:

[Three key arts](itch/keyart-drafts.jpg), each as 16:9, as the 630×500 cover and as small as in a list of games:

| | Idea | For | Against |
|---|---|---|---|
| A | Everybody wants this cheese: all the customers behind the counter, the Sir's hand with the knife in front | Shows the cast, the cheese and the action at once; Claude's choice for the key art | Faces get small in a list |
| B | The lion got a crumb, the mouse the rest | One joke that is read without words, also when small; Claude's choice for the cover | Shows only two customers; in the game the lion is owed more |
| C | The two-headed dragon quarrels with itself | Large, clear shapes | Says the least about cutting and shares |

[Three backgrounds](itch/background-drafts.jpg) behind the real draft page, for a window 1920 wide: 1, inside the shop (Claude's choice); 2, the clay town; 3, cheese and the customers' gifts as wrapping paper.

The final pictures are made by [KeyArt.cs](itch/KeyArt.cs): it poses a preview copy of `Game.unity`, models the letters of the title as cheese and saves nothing in the project. It was run in a separate copy of the project: `Art.Run` as an editor script, with the folder for the pictures in `ART_OUT`. [Tile.cs](itch/Tile.cs) then blends the edges of the background. By hand: one stray white dot next to the robber on the left of the key art is painted over.

**[not verified]** How the key art looks behind the start button: itch.io shows it only when there is a build.

## Before it goes public

1. Upload the build, `Build/fair-share-web.zip`: a ZIP with `index.html` at the top, marked "This file will be played in the browser". Limits: 1,000 files, 200 MB for one file, 500 MB in all ([rules](https://itch.io/docs/creators/html5)).
2. Try it in the page and in full screen, also without signing in.
3. Make the screenshots again: they show the look before playtest 1 (decisions 66 to 68), above all the robbers.
4. If the music is in the build, credit it: "Onion Capers" is CC BY 4.0, see [assets.md](assets.md).
5. Check that the text still matches the game.
6. Sergei switches the visibility to Public. The page gets into "Most Recent" only once, so polish it first ([rules](https://itch.io/docs/creators/quality-guidelines)).
