# Sound and music

**Status: the first set is chosen (Sergei, 2026-12-18).** What is marked **[proposal]** was not confirmed. The files are in `Assets/_Project/Audio/`, see [assets.md](../assets.md); no scene plays them yet.

Listen: open [sound-candidates.html](sound-candidates.html) in a browser. It streams the second round, 12 pieces of music and 40 sounds, from the authors' sites; the chosen ones are marked.

## Chosen (Sergei, 2026-12-18)

All sounds are cartoonish. The first round, real recordings of cheese, bread, dough and metal, is in the commit `385afc2`.

Sergei chose the sounds by ear. The moments come from the page, where each sound stood next to one; the uses marked **[proposal]** are Claude's, to cover the moments for which nothing was ticked.

| Sound | Author | Length | Moment | Also **[proposal]** |
|---|---|---|---|---|
| [Onion Capers](https://incompetech.com/music/royalty-free/music.html) | Kevin MacLeod | 2:15 | music for the day | the whole game, also the aliens and the Moon |
| [Cartoon Quick Zip 02](https://freesound.org/s/541507/) | se2001 | 0.2 s | every stroke of the saw | the bit of receipt comes out |
| [Stretch - Short](https://freesound.org/s/676988/) | NearTheAtmoshphere | 1.1 s | the threads of cheese stretch | the lump is pulled apart between orders; one turn of the Moon |
| [Rubber Band Twang](https://freesound.org/s/882279/) | Qvantor | 0.7 s | a thread snaps | the neck of the lump snaps; the needles of the kitchen scales |
| [Cartoon Smooch](https://freesound.org/s/444493/) | Breviceps | 0.6 s | the pieces come unstuck | a squeeze of the lump |
| [Plop!](https://freesound.org/s/447910/) | Breviceps | 0.2 s | a letter lands, a head pops out | buttons; the Moon comes off |
| [Boing 2](https://freesound.org/s/540790/) | magnuswaker | 1.1 s | a piece touches the pan | the cheese falls in and bounces |
| [SLIDE WHISTLE - 1](https://freesound.org/s/517633/) | SamuelGremaud | 6.2 s | the scale swings | down: the Moon goes out; up: it lights up |
| [wa-wa effect](https://freesound.org/s/243379/) | JohnsonBrandEditing | 15.4 s | the customers talk | all reactions, higher or lower for each customer |
| [Gulp!](https://freesound.org/s/450624/) | Breviceps | 1.1 s | fright before the kneading | – |
| [Cartoon Bonk Head Hit](https://freesound.org/s/882289/) | Qvantor | 0.6 s | the "Record" stamp | – |

- **The customers have voices:** talking like a muted trumpet, without words, so there is nothing to translate.
- **Nothing was ticked** for the aliens, the saucer, the night, kneading, a laugh, "hm" and the record fanfare. The table covers what it can; the saucer and the night stay silent for now.

## Already fixed elsewhere

- The knife goes in with resistance, with a dense sound: [brief.md](../brief.md#controls-and-feel). The cartoonish cut has to keep some weight.
- The pieces sink onto the scale calmly, without blows: [animation.md](animation.md#from-the-cut-to-the-scale). So "Boing 2" has to be quiet there.
- The first swipe in the menu lets the browser play sound; there is one icon, on or off: [main-menu.md](main-menu.md#behaviour).
- The sounds are named in the credits under the Moon: [leaderboard.md](leaderboard.md#texts).

## To make them fit **[proposal]**

- **The music goes quiet while the scale swings**, so that the pause stays tense. It comes back with the reaction.
- **The slide whistle must not give the answer away:** it follows the swing, not the heavier piece.
- **Repeated sounds change their pitch a little** every time: the saw strokes, the letters, the voices.
- The long files are cut into pieces: the whistle into "up" and "down", the voice into short phrases.

## Licences

Checked on the sites on 2026-12-18.

| Source | Licence | What we owe |
|---|---|---|
| [incompetech](https://incompetech.com/music/royalty-free/faq.html), Kevin MacLeod | CC BY 4.0 | A credit the player can find: title, author, licence and link |
| [Freesound](https://freesound.org/), all ten sounds | CC0 | Nothing; we may thank the authors |

The ten sounds are MP3 previews from Freesound, 128 kbps, 0.7 MB together: the originals need a sign-in there. "Onion Capers" is 5.4 MB on the disk; what it weighs in the browser build is **[not verified]**, see the [target weight](asset-production.md#target-weight). Music by Kevin MacLeod is widely used, so players may recognise it **[not verified]**.

### Credit

The licence of the music asks for this text where the player can find it, so it goes to the [credits](leaderboard.md#texts) under the Moon:

> "Onion Capers" Kevin MacLeod (incompetech.com). Licensed under Creative Commons: By Attribution 4.0. https://creativecommons.org/licenses/by/4.0/

## Open questions

1. Is there music during the cutting, or only in the menu, between orders and in the finale?
2. Do the previews sound good enough in the game? If not, Sergei downloads the originals.
