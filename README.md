# KY-66 mk.2 Threadwaist

A single-seat attack helicopter for **Nuclear Option**: an old gunship hull, rebuilt again and again. The glass front is gone, a white sphere with three sensors looks for the pilot, and a big gun swings down from under the tail when you call for it.

![KY-66 mk.2 Threadwaist](media/hero.jpg)

<p align="center">
  <a href="https://buymeacoffee.com/napalmigel"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy me a coffee" height="60"></a><br>
  <b>Do you like flying her?</b> This mod is free and stays free, with everything in it. If you want to support it, buy me a coffee.
</p>

**Pre-release, and an unofficial community mod** ([notice](#unofficial-mod)). Made for game version 0.35.4. Multiplayer is **not tested yet**; host and players all need the mod, see [below](#multiplayer).

## What you get

- In the game: **KY-66 mk.2 Threadwaist**, short KY-66-2. Her files, folders and this address keep her project name, Project_66 mk.2
- Rank 2, price 45M, crew of one
- **The sting gun:** an armoured pod under the tail. Choose it as your weapon with the wheels up and more than 9 m of air below, and it swings forward under the belly. Choose something else and it folds away. Pick its calibre before the flight: 57 mm autocannon with 550 rounds, or 76 mm cannon with 80. It fires only when you pull the trigger, and it has its price: while the pod hangs out she is slower, less steady and harder to fly
- **The ball under the chin:** a 40 kW laser that burns missiles flying at you, and a small 20 mm gun with 300 rounds that fires at any enemy in reach. Both work by themselves while "engage at will" is on, and the laser goes first. Good help, not a shield: several missiles from close range still get through
- **Wings that turn:** they pitch on their round roots, up to 15 degrees up and 5 down, with everything that hangs on them. At speed a helicopter flies nose down, and rockets on fixed wings hit the ground far too short. Hers stay level, and with a target chosen they aim at it in height. In our test flights at about 260 to 350 km/h, twelve of sixteen of the game's own Lynchpin rockets, fired in level flight at a truck, came down within 40 m of it, the other four within 280 m; with the wings held still, 490 to 590 m
- Her own flight model. No tail rotor: a fan hidden in the boom holds the nose. In our test flights 346 km/h level with the pod folded, 270 with it out
- Her own closed cockpit: you look out through a dome of display tiles, over a padded panel with four live screens, dials and warning lamps. Seat with harness, consoles with readable labels, stick and throttle that follow your hands
- Ten paint schemes: Old Greys, five after old coastal aircraft of the USA and Japan, one from her own story, three in the style of the game
- Folding legs, 72 flares, a built-in radar jammer, damage and break-up in the style of the game

![The sting gun, swung out](media/sting.jpg)

![The ten paint schemes](media/paints.jpg)

**Paint your own livery:** the [paint kit](https://github.com/napalmigel/project-66-mk2/releases/download/v0.4.0/mk2_paint_kit.zip) is her paint sheet as a layered picture for Krita, GIMP or any program that opens PNG: every piece named, arrows to the nose, panel lines on a layer of their own, and a short how-to. Not tried by us yet: the last step, making the picture a livery in the game makers' Unity project.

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

**More weapons:** if you also have [Kuznia Arsenal](https://github.com/HoneyCEP/kuznia-arsenal) by HoneySelect, sixteen of its stores can hang on her pylons. It is optional and not included here.

## Background

Project_66 mk.2 began in the 1990s as a narrow single-seat coastal gunship from Tashio Heavy Works, a Pacific Asian marine-gearbox yard that had moved into helicopter overhauls. When 2030s patrol clashes around the Namiro Shoals exposed the original mk.1 hulls to barge-mounted dazzle lasers right after the foreign canopy supplier closed its 1990s moulding line, Tashio rebuilt twenty-two surviving hulls in Shed 4.

The yard sawed off the glass frames, put a compact armoured steel tub around the seat, and riveted a drone-profile alloy roof over the cockpit. A waterproof white three-lens optical sphere scavenged from a dockyard-inspection vehicle looks out for the pilot, who sits inside a dome of display tiles. To balance a 57 mm or 76 mm cannon on an old airframe, Tashio blanked off the jaw gun ring, spliced on a boom with a hidden yaw fan, and hung the cannon and rear wheels in a swinging tail pod. An automatic 40 kW chin laser and 20 mm gun followed in 2042. Crews called the rebuild the **Threadwaist**. In service she is the `KY-66 mk.2`. Pilots call her the **Dihbird**; watch the pod come down and you know why.

**The full story** of both sisters, their yard and the conflict they flew in: [LORE.md](LORE.md).

Her maker, the islands and the conflict are invented. So are the names on the hull; the old paint schemes are inspired by real aircraft and carry no real markings.

**Her sister:** [KY-66 mk.4 Sawfly](https://github.com/napalmigel/project-66-mk4) has a glass cockpit, a smaller gun pod and rank 1. She is a mod of her own; you can have both installed at the same time.

## Install

**You need:** Nuclear Option 0.35.4, BepInEx 5 and [Blueprinter](https://github.com/nikkorap/NOBlueprinter-Releases) 2.2.2 or newer.

1. Close the game.
2. Download `Project_66_mk2.zip` from Releases.
3. Unpack it into `BepInEx/plugins/Project_66_mk2/`. Keep the `.nobp` and the `.dll` together.

**Updating from 0.1.0:** delete the old file `Project_66_mk.2_0.1.0.nobp` first, wherever you put it under `BepInEx/plugins`. With two versions side by side Blueprinter loads neither of them, nor any other mod that needs it. From 0.2.0 on the file keeps its name: just unpack and replace.

## Multiplayer

Not tested yet. This is how it is meant to work:

- Host and players need the same mods in the same versions. Otherwise the game says "Incorrect version" and won't let you join.
- The host decides about two features, and everybody needs the same settings to join. They are in `BepInEx/config/project66.rules.cfg`; restart the game after a change:
  - `LaserHelp` under `Laser`: the chin laser also hears missiles that set off no warning, and those that have lost their lock but still fly on towards you. On by default.
  - `Enabled` under `Weapons of other packs`: weapons of Kuznia Arsenal on her pylons, if that pack is installed. On by default.
- The two weapons under the chin fire by themselves, as turrets do in the game. "Turret Control" silences them.

## Known limits

- In multiplayer the wings aim at a target only for the host. For everybody else they point where the helicopter flies.
- Multiplayer has not been tested.
- Ship hangars offer her, but nobody has started from a ship yet. The same goes for computer pilots flying her.
- The laser reaches 12 degrees up from her nose and about 55 down. At full speed the nose is low: slow down or pull up when a missile comes from ahead.
- The laser should stay off her own nose at steep angles. That is calculated, nobody has watched it in the game yet: if you see sparks there, tell us.
- No simpler model for the distance yet: many of them at once will cost frames.
- The Kuznia stores fit by measurement; not every one has been fired from her.

Found a problem? Open an issue and add your `BepInEx/LogOutput.log`.

## How it was made

- **AI-assisted.** The model, textures, code and builds were made with substantial help from an AI agent (Claude), directed and flown by Napalmigel. Her background story was written with a second one (Gemini).
- Hull, guns, cockpit and all textures in the mod were made for it.
- Sounds, effects, missiles, rocket pods and other stock parts are the game's own. They are linked through Blueprinter and are not included as files. Some settings and prefabs are edited copies of the game's, made with Blueprinter.
- `Project66Rules.dll` is a small helper. Its full source is in [`src`](src).

## Credits

- Napalmigel: idea, design direction, testing
- GryphusOne (`to_hell_and_back_`): her new name
- HoneySelect: the modding kit and know-how this was built with, and [Kuznia Arsenal](https://github.com/HoneyCEP/kuznia-arsenal)
- nikkorap: [Blueprinter](https://github.com/nikkorap/NOBlueprinter-Releases)
- Shockfront Studios: Nuclear Option

Terms of use: [LICENSE.md](LICENSE.md).

## Unofficial mod

This project is an unofficial community modification and is not affiliated with, sponsored by, or endorsed by Shockfront Studios Pty Ltd. Original Nuclear Option assets, vehicle designs, audio, and code are Copyright Shockfront Studios Pty Ltd 2026. All rights reserved. Nuclear Option, the Nuclear Option logo, Shockfront Studios, the Shockfront Studios logo, and all associated logos, illustrations, images, names, vehicles, aircraft, locations, weapons, characters, and the distinctive likeness thereof, are either ® or ™, and/or © Shockfront Studios Pty Ltd, variably registered around the world. Developed and published by Shockfront Studios Pty Ltd. All other trademarks, logos, and copyrights are property of their respective owners.
