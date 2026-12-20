# XCurveLab

**English** · [Русский](README.ru.md)

Tune how your XInput controller responds on Windows x64. Make small stick movements more precise, reduce drift near the center or reach full throttle with less trigger travel. Compare the physical input and the adjusted output live before you launch a game.

**[Download 0.9.2](https://github.com/Jaydogg89/XCurveLab/releases/tag/v0.9.2)** · [Release notes](RELEASE.md) · [Non-commercial license](#license)

![Trigger curves in the Glacier theme with example input values](docs/screenshots/en-triggers.png)

*Example input. Soft start on the left gives finer control at the start of travel. Quick on the right reaches higher output sooner.*

<details>
<summary>View stick calibration in Volt and Ember</summary>

![Left stick in radial mode with sample coordinates](docs/screenshots/en-left-stick.png)

![Right stick calibration in Ember](docs/screenshots/en-right-stick.png)

</details>

## How it works

XCurveLab reads your controller through XInput and applies your response curves and dead zones to stick and trigger movements. In game mode, it sends the adjusted input to a virtual Xbox 360 controller.

**XCurveLab is a controller configuration tool, not a cheat.** It does not automate gameplay, aim for you, compensate for recoil or modify game files or memory.

> **Use at your own risk.** Some games and tournaments restrict virtual controllers or third-party input tools. Check the rules before playing. Anti-cheat compatibility is not guaranteed.

## Get started

1. Run the **installer** or extract the entire **portable ZIP**. Keep `ViGEmClient.dll` beside `XCurveLab.exe`.
2. Connect your controller, launch XCurveLab and click **Find**. Select English or Russian in the sidebar.
3. Move a stick or press a trigger. Orange shows the physical input and turquoise shows the adjusted output. Preview works without a driver.
4. Adjust the curve, then click **Save**. To use the result in a game, follow [Game mode](#game-mode).

## Tune the response

- Choose **Radial** to preserve stick direction or **Per axis** to adjust X and Y independently.
- Double-click to add a point, drag to move it and right-click to remove it.
- Enable **Smooth** to round transitions without averaging input over time.
- Release the stick before using **Recenter**. Increase the inner zone to suppress drift.

## Game mode

Extract the entire portable ZIP before launching. ViGEmClient.dll is included. Close the app and run `GetClient.cmd` only if the DLL is missing. Virtual output also requires the separately installed [ViGEmBus driver](https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0).

[ViGEmClient](https://github.com/nefarius/ViGEmClient) (MIT) and [ViGEmBus](https://github.com/nefarius/ViGEmBus) (BSD-3-Clause) are archived third-party projects. Do not expect updates or security fixes. Preview works without either component. See the [retirement guidance](https://docs.nefarius.at/projects/ViGEm/End-of-Life/) and [third-party notices](THIRD_PARTY_NOTICES.txt). XCurveLab is independent of the ViGEm authors.

Enable game mode before starting your game, select the virtual controller and keep XCurveLab open. The virtual pad may occupy slot 2. Rumble forwarding is unsupported.

### Physical controller hiding in 0.9.2

**Why use HidHide?** A game can read the physical controller directly and ignore your curves, or receive input from both controllers. HidHide lets XCurveLab read the physical pad while the game sees only the adjusted virtual pad.

**Enable game mode before launching the game.** If the game was already running, restart it with game mode on. Some games keep the original controller connection. Once the game uses the virtual controller, you can adjust curves live.

[HidHide](https://github.com/nefarius/HidHide) is a separate project by Nefarius Software Solutions e.U. Its [MIT license](https://github.com/nefarius/HidHide/blob/v1.5.230.0/LICENSE) credits Eric Korff de Gidts and Benjamin Höglinger-Stelzer (nefarius). XCurveLab is independent and does not bundle HidHide.

Install [HidHide](https://github.com/nefarius/HidHide/releases/latest) separately and reconnect the controller. Restart Windows if requested. Connect a single USB XInput controller and leave Hide pad (HidHide) checked. This hides the physical device system-wide except for allowed apps. Without the driver or with hiding unchecked, games may receive duplicate input.

Disconnect restores visibility. A helper restores changes after a crash. If both processes stop, reopen XCurveLab. Restore retries recovery from the journal in the settings folder. Avoid editing HidHide settings during play.

Settings remain in `%LOCALAPPDATA%\XCurveLab`. See [README.txt](README.txt) for details.

## Build from source

On Windows x64 with .NET Framework 4.8, run `build.cmd` to compile the app. Run `XCurveLab.exe test` for the built-in checks.

To build the offline installer and run both test suites, use PowerShell in the project directory.

```powershell
.\build.ps1 -Fetch -Installer -Test
```

Omit `-Fetch` if the dependencies are already available locally. The installer is written to `build\XCurveLab-Setup-0.9.2.exe`.

## License

**You may use, study, build and modify XCurveLab free of charge for non-commercial purposes.** Private changes can stay private.

- You may share copies for free. Keep the license, attribution and third-party notices intact.
- If you distribute a modified version, publish its complete corresponding source under the same license. Use a distinct name and icon, credit XCurveLab and mark the build as unofficial. Document what changed and when.
- Commercial use and monetization are prohibited, including sales, paid bundles, advertising and donation requests tied to the software.

See the full [XCurveLab Non-Commercial License 1.0](LICENSE). [Third-party components](THIRD_PARTY_NOTICES.txt) retain their own licenses.
