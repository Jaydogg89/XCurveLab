# XCurveLab 0.9.1 · Windows x64

Tune trigger and thumbstick response for one XInput controller. Preview the changes live or send them to a virtual controller in game mode.

## Downloads

| File | What to do |
| --- | --- |
| **XCurveLab-Setup-0.9.1.exe** | Recommended. Run the offline installer. It includes the client library and offers the optional ViGEmBus driver. |
| **XCurveLab-0.9.1-portable.zip** | Extract the entire archive and run XCurveLab.exe. Keep ViGEmClient.dll beside it. GetClient.cmd restores a missing DLL. |
| **XCurveLab-0.9.1-source.zip** | Source code and build scripts. |
| **SHA256SUMS.txt** | SHA-256 checksums for the three downloads above. |

## Features

- Edit trigger curves and switch between radial and separate X/Y stick curves.
- Adjust dead zones, recenter sticks and smooth transitions between curve points.
- Choose English or Russian and switch between Glacier, Volt and Ember themes.

## Before playing

Preview works without a virtual controller. Game mode requires ViGEmBus, a retired driver. The physical controller remains visible and some games may register input twice. Rumble forwarding is unsupported. Check your game's rules on virtual controllers before playing online.

Profiles are stored in `%LOCALAPPDATA%\XCurveLab`. Existing profiles from the previous app folder are not imported automatically.

## Быстрый старт

Для установки скачайте **XCurveLab-Setup-0.9.1.exe**. Для запуска без установки распакуйте **portable.zip** целиком. Запускайте EXE из распакованной папки. GetClient.cmd нужен только для восстановления DLL. Выберите «Русский» на боковой панели и найдите геймпад. Для просмотра кривых драйвер не нужен. Для игрового режима требуется ViGEmBus.

## License · Лицензия

Use and modify XCurveLab free of charge for non-commercial purposes only. Private edits may remain private. Shared modifications require public source under the same license. Commercial use and monetization are prohibited.

XCurveLab можно бесплатно использовать и изменять в некоммерческих целях. Личные правки можно оставить у себя. При распространении изменённой версии необходимо открыть её исходники под той же лицензией. Коммерческое использование и монетизация запрещены.

[Full license · Полные условия](https://github.com/Jaydogg89/XCurveLab/blob/v0.9.1/LICENSE) · [Инструкция на русском](https://github.com/Jaydogg89/XCurveLab/blob/main/README.ru.md)
