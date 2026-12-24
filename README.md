# KTC Time Control

Control the speed of time in Kingdom Two Crowns, from 1x to 12x, with an extra jump to 24x. A small on-screen bar shows the current speed and how long a day takes, with a different design for each campaign.

![In game](nexus/images/norse-lands-24x.png)

## Features

- Change speed one step at a time, or hold to keep changing after a short pause.
- Keyboard, gamepad and mouse controls.
- Six bar designs, picked automatically from the current campaign.
- Each design comes alive as time speeds up, in four stages.
- The bar follows the language selected in the game.
- Speed changes are gradual, and the game's own pause and slow motion are respected.
- Turned off in online games.

| Speed | One in-game day |
|---|---|
| 1x | 4 min |
| 2x | 2 min |
| 6x | 40 s |
| 12x | 20 s |
| 24x | 10 s |

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Faster | `.` | Right stick up |
| Slower | `,` | Right stick down |
| Switch between 1x and the last speed | `T` | Press right stick |
| Jump to 24x | At 12x, release and press `.` again | At 12x, release and push up again |

You can also drag the bar with the mouse while it is visible.

## Designs

| Campaign | Emblem | As time speeds up |
|---|---|---|
| Base game (Europe) | Crown | It shines, then sparkles, then casts golden rays |
| Shogun (free) | Torii gate | More petals fall and a red sun rises behind it |
| Dead Lands (free) | Bat | It flaps faster, embers rise and a green moon appears |
| Norse Lands (DLC) | Longship | Wind and waves grow, then an aurora lights the sky |
| Call of Olympus (DLC) | Temple | Torches light up, then lightning strikes |
| Pharaoh Lands (DLC) | Pyramid | The sun climbs, with rays and a sandstorm |

![Animated designs](nexus/images/animated/all-designs.gif)

From left to right: 2x, 6x, 12x and 24x.

![Speed stages](nexus/images/speed-stages.png)

Challenge islands use the design of the campaign setting they are played in.

### In each campaign

| | |
|---|---|
| ![Base game](nexus/images/base-europe-6x.png) | ![Shogun](nexus/images/shogun-24x.png) |
| ![Dead Lands](nexus/images/dead-lands-6x.png) | ![Norse Lands](nexus/images/norse-lands-6x.png) |
| ![Call of Olympus](nexus/images/call-of-olympus-6x.png) | ![Pharaoh Lands](nexus/images/pharaoh-lands-24x.png) |

## Languages

English, Spanish, French, German, Italian, Portuguese (Brazil), Russian, Japanese, Korean, Simplified Chinese and Traditional Chinese. Any other language falls back to English.

![Languages](nexus/images/languages.png)

## Compatibility

| System | Status |
|---|---|
| macOS (Apple Silicon, through Rosetta) | Tested on game version 2.5.4 |
| Windows | Not tested yet |
| Linux | Not tested yet |

This build is for the Mono version of the game. If the game folder contains `GameAssembly.dll` or `GameAssembly.so`, that copy uses IL2CPP and this build will not work.

## Installation on macOS

1. Back up your saves: `~/Library/Application Support/nl.noio.kingdom-two-crowns`.
2. Install Rosetta if needed: `softwareupdate --install-rosetta`.
3. Download [BepInEx 6 build 793, Unity Mono, macOS x64](https://builds.bepinex.dev/projects/bepinex_be) and extract it into the game folder, next to `KingdomTwoCrowns.app`.
4. In `run_bepinex.sh`, set `executable_name="KingdomTwoCrowns.app"` and `archpreference="x86_64"`, then run `chmod +x run_bepinex.sh`.
5. Copy `KtcTimeControl.dll` into `BepInEx/plugins`.
6. In Steam, open Properties > Launch Options and enter the full path to the script, in quotes, followed by `%command%`:

```text
"/full/path/to/Kingdom Two Crowns/run_bepinex.sh" %command%
```

To uninstall, delete `BepInEx/plugins/KtcTimeControl.dll`.

## Settings

Start the game once, then edit `BepInEx/config/alejandrolepev.ktctimecontrol.cfg`.

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Keys | Faster / Slower / Toggle | Period / Comma / T | Keyboard controls |
| Gamepad | Enabled | true | Gamepad controls |
| Speed | MaximumSpeed | 12 | Top speed before the 24x jump |
| Speed | Step | 1 | Change per press |
| Speed | Ramp | 5 | How fast the game reaches the chosen speed |
| Hold | Delay | 0.6 | Seconds to hold before it keeps changing |
| Hold | StepsPerSecond | 3 | Steps per second while holding |
| Design | Theme | Automatic | Bar design, or automatic |
| Design | Animated | true | Set to false for a still design |

## Build

Requires the .NET SDK and a copy of the game with BepInEx 6 installed.

```sh
dotnet build src/KtcTimeControl.csproj -c Release -p:GameDir="/path/to/Kingdom Two Crowns"
```

On macOS, `GameDir` defaults to the standard Steam folder.

## Known limitations

- Above 12x the game is less smooth. In our test it ran at about 58 fps at 12x and 47 fps at 24x.
- Everything speeds up, including enemies. Slow down before nightfall.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).
