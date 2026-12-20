# XCurveLab

Customize XInput controller response curves on Windows x64.

**Version 0.9.1** · English and Russian interface

[Download XCurveLab 0.9.1 for Windows x64](https://github.com/Jaydogg89/XCurveLab/releases/tag/v0.9.1) · [Release notes](RELEASE.md)

## Build and run

1. Run `build.cmd` on Windows x64 with the .NET Framework 4.x compiler installed.
2. Open `XCurveLab.exe` and select your controller with **Find**.
3. Move a stick or press a trigger. Orange shows the input and turquoise shows the output.

Run `XCurveLab.exe test` from a terminal to run the built-in checks.

## Tune the response

- Choose **Radial** to preserve stick direction or **Per axis** to adjust X and Y independently.
- Double-click to add a point, drag to move it and right-click to remove it.
- Enable **Smooth** to round transitions without averaging input over time.
- Release the stick before using **Recenter**. Increase the inner zone to suppress drift.

## Game mode

Extract the entire portable ZIP before launching. ViGEmClient.dll is included. Close the app and run `GetClient.cmd` only if the DLL is missing. Virtual output also requires the separately installed [ViGEmBus driver](https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0). The driver project is retired.

Enable game mode, select the virtual controller in your game and keep XCurveLab open. The physical controller stays visible and may cause duplicate input. Rumble forwarding is unsupported.

Settings remain in `%LOCALAPPDATA%\XCurveLab`. See [README.txt](README.txt) for details.

## Offline installer

Run `powershell -File .\build.ps1 -Fetch -Installer -Test` to fetch dependencies, build the installer and run the checks. With dependencies available locally, omit `-Fetch`. The installer is written to `build\XCurveLab-Setup-0.9.1.exe`.

See [LICENSE](LICENSE) and [third-party notices](THIRD_PARTY_NOTICES.txt).


