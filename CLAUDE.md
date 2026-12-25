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
| `src/Plugin.cs` | Entry point for each backend |
| `src/SpeedController.cs` | Settings, controls, time scale and mouse |
| `src/Painter.cs` | Draws images and shapes, and uploads pixels, for each backend |
| `src/ManagedMath.cs` | `Mathf` and `Color` without native calls, only for IL2CPP |
| `src/SpeedBar.cs` | Draws the bar with IMGUI |
| `src/Parchment.cs` | Scroll textures and effects for each campaign |
| `src/AnimatedEmblem.cs` | Animated emblem of each campaign |
| `src/Theme.cs` | Colors and shapes of each campaign |
| `src/BarLanguage.cs` | Texts and fonts for the 11 languages |

Build commands are in `README.md`. `Backend=Mono` is the default and `Backend=IL2CPP` defines the `IL2CPP` symbol. Copy each DLL to `dist/mono` or `dist/il2cpp`.

## Findings

- Checked with game version 2.5.4, Steam build 27502081, Unity 6000.3.8f1. On Windows, the menu of that same build shows 2.5.5.
- macOS and native Linux use Mono. Windows and Proton use IL2CPP and need a second DLL.
- The official BepInEx builds 793 and 794 cannot read the current Windows version of the game. See the Windows installation steps and findings in the `ktc-display-options` repository, which already solved this and is the reference for the port.
- The mod sets `Time.timeScale` and also raises `Time.maximumDeltaTime` so that high speeds are real, and restores it on exit.
- On an M3 Pro without VSync at 12x, the still design took 12.7 ms per frame and the animated one 15.0 ms.

### Windows (IL2CPP)
- `GUI.DrawTexture`, `GUI.DrawTextureWithTexCoords` and `Graphics.DrawTexture` were stripped from the game and throw "Method unstripping failed". `Painter` draws the same shapes with `GL` and `GUI.blendMaterial`. `ScreenCapture.CaptureScreenshot` also fails.
- Every use of `Mathf`, `new Color`, color operators or `Rect` properties is a native call. With Unity's versions, drawing at 12x took 7.3 ms per frame with peaks of 42 ms. With `ManagedMath` and a reused pixel buffer it takes 0.7 ms. Keep per-pixel code free of Unity calls.
- Arrays returned by Unity work with `foreach` but not with `System.Array.Find`. Read `ReInput.controllers.Joysticks` by index.
- `GetTemplate<IGamepadTemplate>()` runs without errors on the keyboard controller, where it returns null, and works with a real gamepad.
- FPS on 2026-12-25 at 1920x1080 in a window with VSync, Royal Regalia 3.18.0 and KTC Display Options 0.2.1, in Dead Lands, 4 seconds each: 215 at 1x, 131 at 12x animated and 125 still, 83 at 24x animated and 96 still.
- Tests ran in a separate copy of the game with its own save folder, made by changing the company name in `globalgamemanagers` and `app.info`, plus a `steam_appid.txt`.

## Status

Last update: 2026-12-25. Version 0.8.0, which adds the IL2CPP build, the identifier `onaaj.ktctimecontrol` and the MIT license. After the identifier change, loading and the gamepad were checked on Windows. The Mono DLL has not been compiled since the shared code changed.

| System | Compiled | Tested in the game |
|---|---|---|
| macOS | 0.7.0 only | 0.7.0, by the user in the real game and with automated checks in the six campaigns and 11 languages |
| Windows | Yes | 0.8.0 in a separate copy, with simulated input: keyboard, hold, 24x jump, mouse, slow motion, menu, the six designs in their four stages (selected in the settings, in a Dead Lands campaign), 11 languages, alone and next to KTC Display Options and Royal Regalia. Gamepad by the user in the real game. Online games not tested |
| Linux, native | No | No. It should use the Mono DLL |
| Linux, Proton | Same DLL as Windows | No |

## Next steps

1. **Windows:** check that the mod turns off in online games.
2. **macOS:** compile the Mono build of 0.8.0 and repeat the checks, since shared code changed. The settings file has a new name: rename the old `.cfg` to keep its values.
3. **Linux:** test both mods with the native version, then with Proton.
4. Update `README.md` and `nexus/`, and prepare 1.0.0.
