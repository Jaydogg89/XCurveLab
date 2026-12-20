XCurveLab 0.9.1   |   Windows x64   |   XInput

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
The physical controller remains visible and may cause duplicate input.
Keep XCurveLab open. Disconnect before changing device modes.
Rumble forwarding is unsupported. Polls/s is not a latency measurement.

Build with build.cmd. Run XCurveLab.exe test for the built-in checks.




