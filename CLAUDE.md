# Sir Slice-a-lot ("Поровну", "Fair Share")

A short comedy game about judging by eye: cut cheese into equal shares, and in the finale cut the Moon. Unity 6000.3.11f1, URP; the target is a browser and a mouse.

## Before you start

1. Read [docs/README.md](docs/README.md) and [docs/status.md](docs/status.md).
2. Open the wiki page for your topic. Code outranks the wiki: if they disagree, fix the wiki and say so.

## When you finish

- Changed behaviour, structure or a number: update the page that describes it in the same change.
- Made a decision: add a row to [docs/decisions.md](docs/decisions.md).
- Added a third-party or generated asset: add a row to [docs/assets.md](docs/assets.md).
- Update [docs/status.md](docs/status.md).
- Commit: see below.

## Commits

- Commit after every finished update, without being asked. One update, one commit, together with its wiki changes. Do not push unless asked.
- All work happens on `main`; `swipe-cut` is merged and no longer used (decision 90).
- Several sessions share this checkout and branch. Commit only the files you changed, by explicit path: `git add <paths>`, then `git commit -m "..." -- <paths>`. Never `git add -A`, `git add .` or `git commit -a`, and do not stash, reset or switch branches.
- If a shared page such as `docs/status.md` also holds another session's edits, commit it whole and say so in the message.
- Commit a Unity asset together with its `.meta`.
- A hook in `.claude/settings.json` checks this at the end of each turn and sends you back once if something is left.

## Rules

- The repository is in English: wiki, comments, test names, scene object names, commits. Russian stays only in the game's own strings in `Texts.cs` and in the working title.
- The style is agreed in [docs/art.md](docs/art.md), but the game scenes `Prototype.unity` and `Progression.unity` stay grey, except for the cheese, until Sergei says to move the style there. Build and compare the style in separate scenes (decision 53).
- Make an HTML5 build only when asked.
- `SliceALot.Core` is pure geometry and scoring with no scene; every change there comes with a test.
- Change scenes and assets through the open editor (`unity command …`), not by editing YAML.
- One `MonoBehaviour` per file, with the same name.
