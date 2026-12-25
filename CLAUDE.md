# KTC Time Control: shared working notes

Rules, context and current status for working on this mod from any machine. This file is the shared memory: keep it accurate and short. Never add personal data, credentials, local paths or save files.

## Workflow

1. **Start:** run `git status`, then `git pull` on `develop`. Read "Status" and "Next steps". If there are uncommitted changes, ask before touching them.
2. **Work on one machine at a time.** Before switching, push everything from the current one.
3. **Finish:** update "Status", "Next steps" and "Findings" below, then ask for approval to commit and push.

Record only what was checked. Name the system, game version and mod version, and keep "compiled" apart from "tested in the game".

## Rules

### Communication
- Reply in neutral Spanish, never voseo. Keep it short and start with the result.
- A message that starts with "duda" is only a question. Answer it without changing anything until the user says "continuemos".

### Git and versions
- `main` is production. Do not touch it until the first pull request, which will be 1.0.0.
- Work on `develop` with 0.x.y versions. Keep the version equal in `src/KtcTimeControl.csproj` and `src/Plugin.cs`, and update `CHANGELOG.md`.
- Commit and push only with the user's approval.
- Commit messages: one or two lines on what changed and at most one line on why. No Claude signature or session link.
- Use the user's personal GitHub account, not the work one. Do not run `git config`; ask the user to set the identity if it is missing.
- `dist/` is not versioned.

### Code and files
- Code, file names and documentation in English.
- No comments that explain decisions or history, and no local paths in the code.
- Keep `README.md` and `nexus/` up to date with every visible change. The mod will be published on Nexus Mods.

### Safety
- Back up the save files before testing.
- Close the game before replacing the DLL.
- Ask before downloading or installing third-party builds, including modified BepInEx versions.
- Stop only processes you started, unless the user asks otherwise.

## Expected behavior

- Speed goes from 1x to 12x in steps of 1x, plus a jump to 24x that needs a new press at 12x. Lowering from 24x returns to 12x.
- Holding a key or the stick waits 0.6 seconds and then changes 3 steps per second. Holding never jumps to 24x.
- Keyboard: `.` faster, `,` slower, `T` switches between 1x and the last speed. Gamepad: right stick and its press. The bar can be dragged with the mouse.
- Speed changes are gradual. The game's own pause and slow motion are respected, and speed returns to 1x outside play.
- Turned off in online games.
- The bar is a scroll of 520x104, the same size for every campaign. It follows the game language and picks the design from the campaign.
- This mod stays separate from KTC Display Options and must work with or without it.

### Designs approved by the user
Do not change them without asking.
- **Shogun:** proverbs about time as vertical calligraphy in the background of the scroll, never as a clean line of text. Sakura petals, torii gate and a red seal at 24x.
- **Norse Lands:** the longship is always visible. It is electrified from about 12x and more at 24x. Thor's hammer only flies across the background.
- **Others:** Base game with vines, Dead Lands with blood, Call of Olympus with constellations, Pharaoh Lands with dunes and a sandstorm.
- The Eighties game is out of scope.

## Code map

| File | Purpose |
|---|---|
| `src/Plugin.cs` | Settings, controls, time scale and mouse |
| `src/SpeedBar.cs` | Draws the bar with IMGUI |
| `src/Parchment.cs` | Scroll textures and effects for each campaign |
| `src/AnimatedEmblem.cs` | Animated emblem of each campaign |
| `src/Theme.cs` | Colors and shapes of each campaign |
| `src/BarLanguage.cs` | Texts and fonts for the 11 languages |

## Findings

- Checked with game version 2.5.4, Steam build 27502081, Unity 6000.3.8f1.
- macOS and native Linux use Mono. Windows and Proton use IL2CPP and need a second DLL.
- The official BepInEx builds 793 and 794 cannot read the current Windows version of the game. See the Windows installation steps and findings in the `ktc-display-options` repository, which already solved this and is the reference for the port.
- The mod sets `Time.timeScale` and also raises `Time.maximumDeltaTime` so that high speeds are real, and restores it on exit.
- On an M3 Pro without VSync at 12x, the still design took 12.7 ms per frame and the animated one 15.0 ms.

### Trial build for Windows
On 2026-12-25 a temporary copy of 0.7.0, with the plugin class changed to a plain `MonoBehaviour`, was compiled on a Mac against IL2CPP references. Only two errors appeared. More may show up once they are fixed, and nothing was run:
- `src/Plugin.cs`, `ReadControls`: `foreach` does not work on `ReInput.controllers.Joysticks`. Use an index or another way to list the gamepads.
- `src/SpeedBar.cs`, `FindFont`: `System.Array.Find` does not accept the array returned by `Resources.FindObjectsOfTypeAll<Font>()`. Use a loop.

### Porting plan
1. Follow `ktc-display-options`: one project with `Backend=Mono` or `Backend=IL2CPP`, a small `Plugin.cs` for each backend, and the shared logic in a plain class. On IL2CPP, `BasePlugin.Load` adds a registered `MonoBehaviour` that forwards `Update`, `LateUpdate`, `OnGUI` and `OnDestroy`.
2. Fix the two errors above without changing the Mono behavior.
3. Measure the cost of `Texture2D.SetPixels` in `AnimatedEmblem` and `Parchment`. On IL2CPP the managed array may be copied on every call.
4. Check `GetTemplate<IGamepadTemplate>()` with a real gamepad, since interfaces and generic methods can behave differently on IL2CPP.

## Status

Last update: 2026-12-25. Version 0.7.0.

| System | Compiled | Tested in the game |
|---|---|---|
| macOS | Yes | Yes, by the user in the real game and with automated checks in the six campaigns and 11 languages |
| Windows | No | No |
| Linux, native | No | No. It should use the Mono DLL |
| Linux, Proton | No | No |

## Next steps

1. **Windows:** port the mod as described above, as version 0.8.0.
2. **Windows:** check that it loads next to KTC Display Options, and test keyboard, hold, gamepad, mouse, the 24x jump, pause and slow motion, returning to 1x in menus, the designs, all languages, and FPS at 1x, 12x and 24x with the still and animated designs.
3. **Ask the user before changing it:** KTC Display Options now uses the identifier `onaaj.ktcdisplayoptions` and the MIT license. This mod still uses `alejandrolepev.ktctimecontrol` and has no license. Changing the identifier renames the settings file, so do it before the first release.
4. **macOS:** rebuild and repeat the checks after the port, since shared code will change.
5. **Linux:** test both mods with the native version, then with Proton.
6. Update `README.md` and `nexus/`, and prepare 1.0.0.
