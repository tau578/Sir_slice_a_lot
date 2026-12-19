# Sound and music

**Status: the first set is chosen (Sergei, 2026-12-18).** What is marked **[proposal]** was not confirmed. The files are in `Assets/_Project/Audio/`, see [assets.md](../assets.md). `Stage/Game.unity` plays them. Sergei has listened to it there and set the [loudness](#loudness) on 2026-12-19.

Listen: open [sound-candidates.html](sound-candidates.html) in a browser. It streams the second round, 12 pieces of music and 40 sounds, from the authors' sites; the chosen ones are marked.

## Chosen (Sergei, 2026-12-18)

All sounds are cartoonish. The first round, real recordings of cheese, bread, dough and metal, is in the commit `385afc2`.

Sergei chose the sounds by ear. The moments come from the page, where each sound stood next to one; the uses marked **[proposal]** are Claude's, to cover the moments for which nothing was ticked.

| Sound | Author | Length | Moment | Also **[proposal]** |
|---|---|---|---|---|
| [Onion Capers](https://incompetech.com/music/royalty-free/music.html) | Kevin MacLeod | 2:15 | music for the day | the whole game, also the Moon |
| [Cartoon Quick Zip 02](https://freesound.org/s/541507/) | se2001 | 0.2 s | every stroke of the saw | nothing now; it was for the bit of receipt, which is gone |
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
- **Nothing was ticked** for the night, kneading, a laugh, "hm" and the record fanfare. The table covers what it can; the night stays silent for now.

## Already fixed elsewhere

- The knife goes in with resistance, with a dense sound: [brief.md](../brief.md#controls-and-feel). The cartoonish cut has to keep some weight.
- The pieces sink onto the scale calmly, without blows: [animation.md](animation.md#from-the-cut-to-the-scale). So "Boing 2" has to be quiet there.
- The first swipe in the menu lets the browser play sound; there is one icon, on or off: [main-menu.md](main-menu.md#behaviour).
- The sounds are named in the credits under the Moon: [leaderboard.md](leaderboard.md#texts).

## In the game scene **[proposal]**

What `Stage/Game.unity` plays. The moments are Claude's reading of the table above; Claude cannot hear, so the volumes were first set by measured loudness and then corrected by Sergei's ear, see [below](#loudness). All of them are on "Stage", component `DaySounds`, and in its code.

| Moment | Sound |
|---|---|
| An order begins | music at its full level; the item falls and bounces: "Boing 2"; the first customer says the order: the voice |
| Letters and numbers land | "Plop!", quiet, on every step on which something lands |
| The player looks and cuts | the music goes quieter |
| The saw | "Cartoon Quick Zip 02" on every push of the saw, 4.5 per second, with the hand |
| The pieces come apart | "Cartoon Smooch", after every cut |
| The threads of cheese, two pieces only | "Stretch - Short", then three "Rubber Band Twang", each one higher |
| Not enough pieces for everybody | the voice, going down |
| The pieces touch the scale | "Boing 2", very quiet |
| The scale swings | the music almost disappears; the slide whistle goes up and down with the swing and fades |
| The scale stands still, half a second before the answer | "Gulp!" |
| The reaction | the music comes back; up to three customers speak, those furthest from a fair share: up if glad, down if sad; whoever is bigger speaks lower |
| Order 7, every piece grows into a whole one | "Plop!", lower |
| Buttons | "Plop!", low |
| The Moon comes apart | "Plop!", very low, and the slide whistle going down |

- **The whistle does not give the answer away:** it follows only the swing, which is the same for every result, and not the heavier piece.
- **Repeated sounds change their pitch a little** every time, and three customers in a row never say the same phrase.
- **"Cartoon Bonk Head Hit" is not used yet:** there is no "Record" stamp in the scene.
- The switch is an icon in the menu: it mutes everything and is remembered, see [main-menu.md](main-menu.md#behaviour).
- **The game plays cuts, not the downloads.** `Audio/Source~/Sounds.cs` makes `Audio/Cut/`: no silence around a sound, mono, about equally loud. The voice is cut at its own pauses into nine phrases, three for each mood. The whistle gives the way down and one long even note, whose pitch the game bends with the scale. To change a cut, change its seconds there, run the recipe and press Play.

## Loudness

Agreed (Sergei, 2026-12-19, [decision 92](../decisions.md)).

- **Everything is 30% quieter**, the music too: one number, `Loudness` = 0.7 in `SoundSwitch`. The switch in the menu goes between it and 0.
- **The saw is 15% quieter again:** 0.595 instead of 0.7, in `DaySounds.Saw`. The "Cartoon Smooch" of the pieces coming apart did not change.
- **The music is 10% louder again:** 0.44 between the orders, 0.176 during the cutting, 0.033 while the scale swings. These three are on "Stage" in the scene; the numbers in the code are only the defaults.

The last two are levels before the 0.7. So against playtest 3 the saw is at about 60% and the music at 77%.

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

1. Is there music during the cutting, or only in the menu, between orders and in the finale? For now it plays quietly during the cutting and almost disappears while the scale swings.
2. Are the moments in the game scene right? The volumes are agreed.
3. Do the previews sound good enough in the game? If not, Sergei downloads the originals.
