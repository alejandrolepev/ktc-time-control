# KTC Time Control

Control the speed of time in Kingdom Two Crowns, from 1x to 12x, with an extra jump to 24x. A small on-screen scroll shows the current speed and how long a day takes, with a different design for each campaign.

![In game](nexus/images/norse-lands-24x.png)

## Features

- Change speed one step at a time, or hold to keep changing after a short pause.
- Keyboard, gamepad and mouse controls.
- Six scrolls of the same size, each made of a different material, picked automatically from the current campaign.
- Each scroll and its emblem change as time speeds up.
- The bar follows the language selected in the game.
- Speed changes are gradual, and the game's own pause and slow motion are respected.
- Off in online games by default. "Online speed" in the game's options lets the host change the speed for both players. The guest does not need the mod; with it, they also see the bar but cannot change the speed. Tested with two players on game version 2.5.5, with the mod only on the host.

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

| Campaign | Scroll | Emblem | As time speeds up |
|---|---|---|---|
| Base game (Europe) | Medieval manuscript | Crown | Vines grow along the edges, with flowers and gold |
| Shogun (free) | Washi paper with red brocade | Torii gate | Proverbs about time are written down the page, sakura petals fall and a red seal appears |
| Dead Lands (free) | Torn, bone-colored parchment | Bat | Blood drips, splatters and soaks the scroll |
| Norse Lands (DLC) | Stitched leather | Longship | A storm gathers, lightning strikes the ship and Thor's hammer flies across |
| Call of Olympus (DLC) | Midnight blue vellum | Temple | Golden constellations are drawn and torches light up |
| Pharaoh Lands (DLC) | Papyrus | Pyramid | The sun climbs, dunes rise and a sandstorm blows |

![Animated designs](nexus/images/animated/all-designs.gif)

From left to right: 2x, 6x, 12x and 24x.

![Speed stages](nexus/images/speed-stages.png)

### Shogun proverbs

| Japanese | Meaning |
|---|---|
| 光陰矢の如し | Time flies like an arrow |
| 時は金なり | Time is money |
| 歳月人を待たず | Time waits for no one |
| 一日千秋 | One day feels like a thousand autumns |
| 石の上にも三年 | Three years on a stone: patience pays off |
| 十年一昔 | Ten years ago is already another age |
| 明日は明日の風が吹く | Tomorrow's wind will blow tomorrow |
| 待てば海路の日和あり | Wait, and fair weather for sailing will come |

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
| Windows | Tested on game version 2.5.5 with keyboard, mouse and gamepad |
| Linux, native version | Tested on game version 2.5.5 with keyboard, mouse and gamepad. Starting it through Steam is not tested yet |
| Linux, Proton | Tested with Proton 11 on game version 2.5.5 with keyboard, mouse and gamepad |

Works alongside KTC Display Options. There are two builds with the same features:

| Build | Use it on |
|---|---|
| `mono` | macOS and native Linux |
| `il2cpp` | Windows and Proton. The game folder contains `GameAssembly.dll` |

Each release package contains the right build for the system in its name. Extract it into the game folder instead of copying the DLL.

## Installation on macOS

1. Back up your saves: `~/Library/Application Support/nl.noio.kingdom-two-crowns`.
2. Install Rosetta if needed: `softwareupdate --install-rosetta`.
3. Download [BepInEx 6 build 793, Unity Mono, macOS x64](https://builds.bepinex.dev/projects/bepinex_be) and extract it into the game folder, next to `KingdomTwoCrowns.app`.
4. In `run_bepinex.sh`, set `executable_name="KingdomTwoCrowns.app"` and `archpreference="x86_64"`, then run `chmod +x run_bepinex.sh`.
5. Copy the `mono` build of `KtcTimeControl.dll` into `BepInEx/plugins`.
6. In Steam, open Properties > Launch Options and enter the full path to the script, in quotes, followed by `%command%`:

```text
"/full/path/to/Kingdom Two Crowns/run_bepinex.sh" %command%
```

## Installation on native Linux

1. Back up your saves: `~/.config/unity3d/noio/KingdomTwoCrowns/Release`.
2. Download [BepInEx 6 build 793, Unity Mono, Linux x64](https://builds.bepinex.dev/projects/bepinex_be) and extract it into the game folder, next to `KingdomTwoCrowns.x86`.
3. In `run_bepinex.sh`, which comes with BepInEx, set `executable_name="KingdomTwoCrowns.x86"`, then run `chmod +x run_bepinex.sh`.
4. Copy the `mono` build of `KtcTimeControl.dll` into `BepInEx/plugins`.
5. In Steam, open Properties > Launch Options and enter `./run_bepinex.sh %command%`. Steam then runs the script every time the game starts, which loads BepInEx and the mods.

On laptops with two graphics cards, the native version may use the integrated one. To use an NVIDIA card, enter this instead:

```text
__NV_PRIME_RENDER_OFFLOAD=1 __GLX_VENDOR_LIBRARY_NAME=nvidia ./run_bepinex.sh %command%
```

## Installation on Linux with Proton

1. Back up your saves: `steamapps/compatdata/701160/pfx/drive_c/users/steamuser/AppData/LocalLow/noio/KingdomTwoCrowns/Release`, in your Steam library.
2. In Steam, open Properties > Compatibility and choose a Proton version. Steam downloads the Windows version of the game.
3. Follow the Windows steps below to install BepInEx and the `il2cpp` build of `KtcTimeControl.dll`.
4. In Steam, open Properties > Launch Options and enter the line below. Without it, no mod loads.

```text
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

## Installation on Windows

The official BepInEx builds 793 and 794 cannot read the current game version, so no mod loads with them. Until a newer official build works, use the unofficial version patched for this game by abevol. If that version is already installed, skip steps 2 and 3.

1. Back up your saves: `%USERPROFILE%\AppData\LocalLow\noio\KingdomTwoCrowns\Release`.
2. Download [BepInEx 6 build 793 KTC Fix, Windows x64](https://github.com/abevol/KTC-ModDevLibs/releases/tag/bepinex-be.793-ktc.1).
3. If another BepInEx is installed, delete `BepInEx/core` and `BepInEx/interop`. Then extract the file into the game folder, next to `KingdomTwoCrowns.exe`.
4. Copy the `il2cpp` build of `KtcTimeControl.dll` into `BepInEx/plugins`.
5. Start the game from Steam. The first start takes longer while BepInEx prepares its files.

## Uninstall

Delete `BepInEx/plugins/KtcTimeControl.dll`.

## Settings

Start the game once, then edit `BepInEx/config/onaaj.ktctimecontrol.cfg`.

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
dotnet build src/KtcTimeControl.csproj -c Release -p:Backend=IL2CPP -p:GameDir="/path/to/Kingdom Two Crowns"
```

The IL2CPP build needs the `BepInEx/interop` folder, which BepInEx creates the first time the game starts.

On macOS, `GameDir` defaults to the standard Steam folder.

## Known limitations

- The game is less smooth at 12x and above. On an M3 Pro with a 60 Hz display it ran between 26 and 59 fps, depending on what was happening in the game.
- The animated design adds about 2 ms per frame on that Mac and about 0.2 ms on the Windows computer used for testing. Set `Animated` to false if you need the extra performance.
- Everything speeds up, including enemies. Slow down before nightfall.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## License

[MIT](LICENSE)
