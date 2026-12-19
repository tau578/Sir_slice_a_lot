# Asset register

The row is added in the same change as the file itself. An asset without a licence does not go into the project.

| Asset | Path | Source or tool | Licence | What we changed | Suitable for other projects |
|---|---|---|---|---|---|
| Clay letters, the lump of the buttons, the focus string | `Assets/_Project/Stage/Meshes/SM_Letters.fbx` | Made by a script, `Stage/Source~/sculpt_letters.py`, in Blender 5.2 from the outlines of Rubik Black | Our own, the outlines under [SIL OFL 1.1](https://openfontlicense.org/) | — | no |
| Knife for a cut left, its dent, the mice and signs of the hints, the price tag of the points | `Assets/_Project/Stage/Meshes/SM_Hints.fbx` | Made by a script, `Stage/Source~/sculpt_hints.py`, in Blender 5.2 | Our own | — | no |
| Figures the round customer grows into: five bodies, six heads, the hole of a button | `Assets/_Project/Stage/Meshes/SM_RoundFigure.fbx` | Made by a script, `Stage/Source~/sculpt_round.py`, in Blender 5.2 | Our own | — | no |
| Dash of the knife trail | `Assets/_Project/Materials/Dash.png` | Made by a script: a white 64×4 strip, 60% opaque | Our own | — | no |
| Twin, the first customer | `Assets/_Project/ClayTwins/SM_Twin.fbx` | Modelled from code in Blender: `ClayTwins/Source~/sculpt_twin.py` | Our own | — | not decided |
| Parts for the motion test: the twin's torso, hands, mouths and eyelids, the Sir's gloves, knife, clay scale | `Assets/_Project/TwinsMotion/SM_TwinsMotion.fbx` | Modelled from code in Blender: `TwinsMotion/Source~/sculpt_motion.py` | Our own | — | not decided |
| Shop, goods, town square and stand-ins of the reference frame | `Assets/_Project/ReferenceFrame/Meshes/` | Modelled from code in the editor: `ReferenceFrame/Source~/ReferenceFrame.cs` | Our own | — | not decided |
| Customers of orders 2–9, their gifts, the kitchen scale: first drafts | `Assets/_Project/Stage/Meshes/` | Modelled from code in the editor: `Stage/Source~/Models.cs`, recoloured twin parts: `Stage/Source~/Game.cs` | Our own | — | not decided |
| Receipt, slips, boards of the Wall of Fame, dawn sky | `Assets/_Project/Stage/Meshes/` (`SM_Receipt`, `SM_CreditsSlip`, `SM_BestGamesBoard`, `SM_BestGamesStrip`, `SM_WallofFame`, `SM_DawnSky`) | Modelled from code in the editor: `Stage/Source~/Papers.cs` | Our own | — | no |
| Outlines of the letters of the cheese title | `Assets/_Project/Scripts/Core/TitleGlyphs.cs` | Taken from Rubik Black, see the font below | [SIL OFL 1.1](https://openfontlicense.org/) | Only the letters of the two titles, as points | no |
| Pictures of the loading screen: the menu with the title in clay and in cheese, in two languages | `Assets/WebGLTemplates/FairShare/*.jpg` | Frames of `Game.unity` | Our own | — | no |
| Rubik Black for the loading screen | `Assets/WebGLTemplates/FairShare/Rubik-Black.ttf` | A copy of the file in `Assets/_Project/Fonts/`, see the font below | [SIL OFL 1.1](https://openfontlicense.org/) | — | yes |
| Key art, cover, background and screenshots for the itch.io page | `docs/itch/` | Frames of `Game.unity`, posed by `docs/itch/KeyArt.cs`; the letters of the title are modelled there too | Our own | — | no |
| Music "Onion Capers" | `Assets/_Project/Audio/MUS_OnionCapers.mp3` | [incompetech.com](https://incompetech.com/music/royalty-free/music.html), Kevin MacLeod, downloaded 2026-12-18 | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), credit required: [text](art/sound.md#credit) | — | yes |
| "Cartoon Quick Zip 02" | `Assets/_Project/Audio/SFX_SawZip.mp3` | [Freesound 541507](https://freesound.org/s/541507/), se2001 | CC0 | — | yes |
| "Stretch - Short" | `Assets/_Project/Audio/SFX_Stretch.mp3` | [Freesound 676988](https://freesound.org/s/676988/), NearTheAtmoshphere | CC0 | — | yes |
| "Rubber Band Twang" | `Assets/_Project/Audio/SFX_BandTwang.mp3` | [Freesound 882279](https://freesound.org/s/882279/), Qvantor | CC0 | — | yes |
| "Cartoon Smooch" | `Assets/_Project/Audio/SFX_Smooch.mp3` | [Freesound 444493](https://freesound.org/s/444493/), Breviceps | CC0 | — | yes |
| "Plop!" | `Assets/_Project/Audio/SFX_Plop.mp3` | [Freesound 447910](https://freesound.org/s/447910/), Breviceps | CC0 | — | yes |
| "Boing 2" | `Assets/_Project/Audio/SFX_Boing.mp3` | [Freesound 540790](https://freesound.org/s/540790/), magnuswaker | CC0 | — | yes |
| "SLIDE WHISTLE - 1" | `Assets/_Project/Audio/SFX_SlideWhistle.mp3` | [Freesound 517633](https://freesound.org/s/517633/), SamuelGremaud | CC0 | — | yes |
| "wa-wa effect" | `Assets/_Project/Audio/SFX_WaWaVoice.mp3` | [Freesound 243379](https://freesound.org/s/243379/), JohnsonBrandEditing | CC0 | — | yes |
| "Gulp!" | `Assets/_Project/Audio/SFX_Gulp.mp3` | [Freesound 450624](https://freesound.org/s/450624/), Breviceps | CC0 | — | yes |
| "Cartoon Bonk Head Hit" | `Assets/_Project/Audio/SFX_Bonk.mp3` | [Freesound 882289](https://freesound.org/s/882289/), Qvantor | CC0 | — | yes |
| Font Rubik 2.300: Medium, SemiBold, Black | `Assets/_Project/Fonts/` | [Google Fonts](https://fonts.google.com/specimen/Rubik), The Rubik Project Authors, downloaded 2026-12-19 | [SIL OFL 1.1](https://openfontlicense.org/), the text is next to the files: `OFL.txt` | — | yes |

Only the music, the sounds and the font are third-party. The game plays the music as it is, and the sounds as cuts in `Assets/_Project/Audio/Cut/`: trimmed, mono, equally loud, made by `Audio/Source~/Sounds.cs`; "Cartoon Bonk Head Hit" is not used yet. The sounds from Freesound are its MP3 previews, 128 kbps, downloaded on 2026-12-18; the originals need a sign-in there. The cheese and the scale are built from code and Unity primitives.

## Shared library

Assets for different projects are in `C:\Dev\asset_library`; the catalogue and rules are in its `README.md`. Copy what is needed into the game and add a row here: the project must open without the library. If the last column says "yes", add the asset to the library too once it has been checked in the game.
