# XCurveLab 0.9.1 · Windows x64

Tune trigger and thumbstick response for one XInput controller. Preview the changes live or send them to a virtual controller in game mode.

## Downloads

| File | What to do |
| --- | --- |
| **XCurveLab-Setup-0.9.1.exe** | Recommended. Run the offline installer. It includes the client library and offers the optional ViGEmBus driver. |
| **XCurveLab-0.9.1-portable.zip** | Extract the entire archive and run XCurveLab.exe. Keep ViGEmClient.dll beside it. GetClient.cmd restores a missing DLL. |
| **XCurveLab-0.9.1-source.zip** | Source code and build scripts. |
| **SHA256SUMS.txt** | SHA-256 checksums for the three downloads above. |

## Screenshots · Скриншоты

![English interface with sample trigger values](https://raw.githubusercontent.com/Jaydogg89/XCurveLab/main/docs/screenshots/en-triggers.png)

![Русский интерфейс с примером настройки стика](https://raw.githubusercontent.com/Jaydogg89/XCurveLab/main/docs/screenshots/ru-left-stick.png)

## Features

- Edit trigger curves and switch between radial and separate X/Y stick curves.
- Adjust dead zones, recenter sticks and smooth transitions between curve points.
- Choose English or Russian and switch between Glacier, Volt and Ember themes.

## How it works

XCurveLab reads your controller through XInput and applies your response curves and dead zones to stick and trigger movements. In game mode, it sends the adjusted input to a virtual Xbox 360 controller.

**XCurveLab is a controller configuration tool, not a cheat.** It does not automate gameplay, aim for you, compensate for recoil or modify game files or memory.

> **Use at your own risk.** Some games and tournaments restrict virtual controllers or third-party input tools. Check the rules before playing. Anti-cheat compatibility is not guaranteed.

## Before playing

Preview works without a virtual controller. Game mode requires ViGEmBus, a retired driver. The physical controller remains visible and some games may register input twice. Rumble forwarding is unsupported.

Profiles are stored in `%LOCALAPPDATA%\XCurveLab`. Existing profiles from the previous app folder are not imported automatically.

## Быстрый старт

Для установки скачайте **XCurveLab-Setup-0.9.1.exe**. Для запуска без установки распакуйте **portable.zip** целиком. Запускайте EXE из распакованной папки. GetClient.cmd нужен только для восстановления DLL. Выберите «Русский» на боковой панели и найдите геймпад. Для просмотра кривых драйвер не нужен. Для игрового режима требуется ViGEmBus.

## Как это работает

XCurveLab считывает сигнал геймпада через XInput и применяет настроенные кривые отклика и мёртвые зоны к движениям стиков и нажатиям триггеров. В игровом режиме программа передаёт обработанный сигнал виртуальному геймпаду Xbox 360.

**XCurveLab — инструмент настройки геймпада, а не чит.** Программа не автоматизирует игровые действия, не наводит прицел, не компенсирует отдачу и не изменяет файлы или память игры.

> **Используйте программу на свой страх и риск.** В некоторых играх и турнирах действуют ограничения на виртуальные геймпады и сторонние программы для обработки ввода. Перед игрой проверьте правила. Совместимость с античитом не гарантируется.

## ViGEm

[ViGEmClient](https://github.com/nefarius/ViGEmClient) (MIT) and [ViGEmBus](https://github.com/nefarius/ViGEmBus) (BSD-3-Clause) are archived third-party projects. Do not expect updates or security fixes. Preview works without either component. See the [retirement guidance](https://docs.nefarius.at/projects/ViGEm/End-of-Life/) and [third-party notices](https://github.com/Jaydogg89/XCurveLab/blob/main/THIRD_PARTY_NOTICES.txt). XCurveLab is independent of the ViGEm authors.

Разработка [ViGEmClient](https://github.com/nefarius/ViGEmClient) (MIT) и [ViGEmBus](https://github.com/nefarius/ViGEmBus) (BSD-3-Clause) прекращена. На обновления и исправления безопасности рассчитывать не стоит. Для просмотра кривых оба компонента не нужны. См. [рекомендации разработчика](https://docs.nefarius.at/projects/ViGEm/End-of-Life/) и [лицензии компонентов](https://github.com/Jaydogg89/XCurveLab/blob/main/THIRD_PARTY_NOTICES.txt). XCurveLab — независимый проект.

## License · Лицензия

Use and modify XCurveLab free of charge for non-commercial purposes only. Private edits may remain private. Shared modifications require public source under the same license. Commercial use and monetization are prohibited.

XCurveLab можно бесплатно использовать и изменять в некоммерческих целях. Личные правки можно оставить у себя. При распространении изменённой версии необходимо открыть её исходники под той же лицензией. Коммерческое использование и монетизация запрещены.

[Full license · Полные условия](https://github.com/Jaydogg89/XCurveLab/blob/v0.9.1/LICENSE) · [Инструкция на русском](https://github.com/Jaydogg89/XCurveLab/blob/main/README.ru.md)
