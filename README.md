# Project_66 mk.2

A single-seat attack helicopter for **Nuclear Option**: an old gunship hull, rebuilt again and again. The glass front is gone, a white sphere with three sensors looks for the pilot, and a big gun swings down from under the tail when you call for it.

![Project_66 mk.2](media/hero.jpg)

**Pre-release.** Made for game version 0.35.4. Multiplayer is **not tested yet**; expect that everyone on the server needs the mod.

## What you get

- Rank 1, price 28M, crew of one
- **The sting gun:** an armoured pod under the tail. Choose it as your weapon with the wheels up and more than 9 m of air below, and it swings forward under the belly. Choose something else and it folds away. Pick its calibre before the flight: 57 mm autocannon with 550 rounds, or 76 mm cannon with 80
- **The ball under the chin:** a 40 kW laser that burns incoming missiles and a small 20 mm gun with 300 rounds. Both work by themselves while "engage at will" is on, and the laser goes first. Good help, not a shield: several missiles from close range still get through
- Her own flight model. No tail rotor: a fan hidden in the boom holds the nose. 345 km/h level in our test flight
- Her own closed cockpit. You look out through a dome of display tiles; four live screens, damage display, warning lamps
- Folding legs, 72 flares, a built-in radar jammer, damage and break-up in the style of the game

![The sting gun, swung out](media/sting.jpg)

| Place | Choice |
|---|---|
| Sting gun | 57 mm x550, 76 mm x80 |
| Chin | 20 mm x300 and 40 kW laser, always there |
| Inner pylons | AGM-48 x4, AT-145 x4, ATP-1 x6, AGM-68, Kingpin x4, IRM-S1 x3 |
| Outer pylons | Lynchpin x21 or x7, Kingpin x4, AGM-48 x2, Eyeball x2, IRM-S1 x3 |
| Wingtips | IRM-S1 x2, jammer pod, Eyeball x2 |

![Weapons](media/weapons.jpg)

![Out of the cockpit](media/cockpit.jpg)

![From behind](media/rear.jpg)

**More weapons:** if you also have [Kuznia Arsenal](https://github.com/HoneyCEP/kuznia-arsenal) by HoneySelect, seventeen of its stores can hang on her pylons. It is optional and not included here.

## Install

**You need:** Nuclear Option 0.35.4, BepInEx 5 and [Blueprinter](https://github.com/nikkorap/NOBlueprinter-Releases) 2.2.2 or newer.

1. Close the game.
2. Download `Project_66_mk2.zip` from Releases.
3. Unpack it into `BepInEx/plugins/Project_66_mk2/`. Keep the `.nobp` and the `.dll` together.
4. Updating? Delete the old `.nobp` first, so only one version is there.

## Known limits

- Multiplayer has not been tested.
- Ship hangars offer her, but nobody has started from a ship yet. The same goes for computer pilots flying her.
- One paint scheme so far.
- No simpler model for the distance yet: many of them at once will cost frames.
- The Kuznia stores fit by measurement; not every one has been fired from her.

Found a problem? Open an issue and add your `BepInEx/LogOutput.log`.

## How it was made

- **AI-assisted.** The model, textures, code and builds were made with substantial help from an AI agent (Claude), directed and flown by Napalmigel.
- Hull, guns, cockpit and all textures in the mod were made for it.
- Sounds, effects, missiles, rocket pods and other stock parts are the game's own. They are linked through Blueprinter and are not included as files. Some settings and prefabs are edited copies of the game's, made with Blueprinter.
- `Project66Rules.dll` is a small helper. Its full source is in [`src`](src).

## Credits

- Napalmigel: idea, design direction, testing
- HoneySelect: the modding kit and know-how this was built with, and [Kuznia Arsenal](https://github.com/HoneyCEP/kuznia-arsenal)
- nikkorap: [Blueprinter](https://github.com/nikkorap/NOBlueprinter-Releases)
- Shockfront Studios: Nuclear Option

A fan project, not affiliated with Shockfront Studios. Terms of use: [LICENSE.md](LICENSE.md).
