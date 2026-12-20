XCurveLab 0.9.2   |   Windows x64   |   XInput

Close XCurveLab before replacing XCurveLab.exe. Keep your existing ViGEmClient.dll.
Select English or Русский in the sidebar. English is the initial default.
Settings are saved in %LOCALAPPDATA%\XCurveLab (curves06.txt, sticks06.txt,
language.txt). The 0.6 profile is shared. Earlier profiles are imported if no 0.8 profile exists.

Appearance
Use the three dots above Language to choose Glacier, Volt or Ember (default).
The selection is saved immediately in %LOCALAPPDATA%\XCurveLab\theme.txt.

Use the title bar to move the window. Click or hold + and - to adjust values.
You can also type a number directly. Use English or Русский in the sidebar.

Editing curves
Drag points horizontally or vertically. Double-click to add, right-click to remove.
Smooth rounds the transitions between points using monotone cubic interpolation.
It preserves the points and uses a lookup table without averaging input over time.
Toggle Smooth separately for each trigger, radial curve and individual stick axis.
The switch is off when importing older profiles. A straight line stays straight.
Selecting a preset replaces the current points. Save or close to store changes.

Sticks
Radial preserves direction and limits output to a circle. Per axis uses separate
X and Y curves. Release the stick before clicking Recenter. The inner zone
suppresses drift. Max input sets where output reaches full scale. Anti-deadzone
sets the minimum active output. Orange shows input and turquoise shows output.

Game mode
Select the physical controller using Find or the slot menu. Confirm live input.
For first-time setup, GetClient.cmd downloads the x64 client DLL from the
vgamepad 0.1.0 archive on PyPI. It does not install the ViGEmBus driver.
The driver is required for virtual output. The project is retired.
https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0
Enable game mode and select the virtual controller in the game.
Optional HidHide support (0.9.2)
HidHide by Nefarius Software Solutions e.U. prevents duplicate input and helps
games use the adjusted signal. Restart any game opened before game mode.
Install HidHide separately from https://github.com/nefarius/HidHide/releases/latest
Reconnect the USB controller after installation. Restart Windows if requested.
With one USB XInput controller, leave Hide pad (HidHide) checked and enable
game mode before starting the game. The virtual controller may be player 2.
Without HidHide or with the box unchecked, both devices can be visible.
Hiding applies system-wide except to allowed applications. Avoid changing
HidHide settings during play. Disconnect restores the previous visibility.
A helper restores changes on a crash. If both processes stop, launch
XCurveLab again or use Restore. Keep the profile folder until recovery.
Keep XCurveLab open. Disconnect before changing device modes.
Rumble forwarding is unsupported. Polls/s is not a latency measurement.

Build with build.cmd. Run XCurveLab.exe test for the built-in checks.




