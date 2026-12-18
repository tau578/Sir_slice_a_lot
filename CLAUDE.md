# Sir Slice-a-lot ("Поровну", "Even Shares")

A short comedy game about judging by eye: cut cheese into equal shares, and in the finale cut the Moon. Unity 6000.3.11f1, URP; the target is a browser and a mouse.

## Before you start

1. Read [docs/README.md](docs/README.md) and [docs/status.md](docs/status.md).
2. Open the wiki page for your topic. Code outranks the wiki: if they disagree, fix the wiki and say so.

## When you finish

- Changed behaviour, structure or a number: update the page that describes it in the same change.
- Made a decision: add a row to [docs/decisions.md](docs/decisions.md).
- Added a third-party or generated asset: add a row to [docs/assets.md](docs/assets.md).
- Update [docs/status.md](docs/status.md).

## Rules

- The repository is in English: wiki, comments, test names, scene object names, commits. Russian stays only in the game's own strings in `Texts.cs` and in the working title.
- No style, palette, lighting or polish until [docs/art.md](docs/art.md) is agreed. Until then the scene stays grey.
- Make an HTML5 build only when asked.
- `SliceALot.Core` is pure geometry and scoring with no scene; every change there comes with a test.
- Change scenes and assets through the open editor (`unity command …`), not by editing YAML.
- One `MonoBehaviour` per file, with the same name.
