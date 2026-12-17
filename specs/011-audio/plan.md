# Implementation Plan: Звук, музыка и аудиопотоки

**Branch**: `011-audio` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/011-audio/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить публичный контекст `Рейлиб`/`Raylib` методами модуля raudio: общая громкость, полное управление `Sound` (включая алиасы), потоковая музыка `Music` с обязательным `UpdateMusicStream` в кадре, базовая работа с `Wave`, `AudioStream` и callback/processor API. Уже реализованы и сохраняются `InitAudioDevice`/`IsAudioDeviceReady`/`CloseAudioDevice`, `LoadSound`/`IsSoundReady`/`PlaySound`/`UnloadSound`, а также fallback `IsSoundReady` → нативный `IsSoundValid`. Для новых проверок готовности (`IsWaveReady`, `IsMusicReady`, `IsAudioStreamReady`) нужен такой же fallback на `IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid`. Расширенные операции `Wave`, `UpdateSound`, `LoadMusicStreamFromMemory` и `LoadWaveFromMemory` вынесены вне минимального объёма.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A; аудиофайлы — существующий `resources/test_tone.wav`; сторонние ассеты не обязательны.

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check`; самопроверяющиеся примеры `src/testAudio.os`, `src/testMusic.os`, `src/testAudioStream.os` (авто-закрытие окна, проверка состояний); ручная приёмка слышимости и отсутствия треска — `specs/manual-checklist.md` (A1 и новые пункты).

**Target Platform**: настольные ОС (Windows/Linux/macOS); для примеров нужны графическое окружение и работающее аудиоустройство; логические проверки состояний аудиоустройства/потоков зависят от наличия устройства.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; аудио обрабатывается raylib/miniaudio в отдельном потоке; обёртка не добавляет копирования данных, кроме преобразования PCM-массива `UpdateAudioStream` и строк путей.

**Constraints**: сырые указатели и callback-указатели не возвращаются в OneScript; устройство закрывается после выгрузки всех ресурсов; `UpdateMusicStream` обязателен в кадре; `dependency/`, версии пакетов и `.csproj` не меняются; ручные пункты не отмечать без реального прослушивания.

**Scale/Scope**: до 49 новых методов в `src/raylibos/Raylibos.cs` (устройство, Sound, Music, Wave, AudioStream, callback/processor; часть callback-API может остаться открытой до фиксации контракта), преобразования новых типов `Music`/`AudioStream`/`Wave`; 2 новых примера и 1 расширенный; разделы `README.md`; контракт `contracts/public-api.md`; `specs/manual-checklist.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Существующие пары (`ИнициализироватьЗвук`/`InitAudioDevice`, `ЗвуковоеУстройствоГотово`/`IsAudioDeviceReady`, `ЗакрытьЗвуковоеУстройство`/`CloseAudioDevice`, `ЗагрузитьЗвук`/`LoadSound`, `ЗвукГотов`/`IsSoundReady`, `ВоспроизвестиЗвук`/`PlaySound`, `ВыгрузитьЗвук`/`UnloadSound`) не переименовываются. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английский alias равен имени raylib-cs 6.0.0, русское имя выбирается при реализации и проверяется на занятость (кандидаты из карточки: `ЗагрузитьМузыку`, `ВоспроизвестиМузыку`, `ОбновитьПотокМузыки`).
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Все планируемые методы сверены по raylib-cs 6.0.0 (XML и таблица методов `Raylib-cs.dll`): `SetMasterVolume`/`GetMasterVolume`, все `*Sound*`, `*Music*`, `*AudioStream*`, `Wave`, callback/processor API присутствуют; `IsWaveReady`/`IsMusicReady`/`IsAudioStreamReady` есть в биндинге, но нативная 5.5 экспортирует только `IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid` (как и `IsSoundValid`), поэтому нужен fallback по `EntryPointNotFoundException` по образцу существующего `IsSoundReady`. Методы вне объёма (`LoadMusicStreamFromMemory`, расширенный `Wave`, `UpdateSound`) явно перечислены; обновление зависимости не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Базовые вызовы и состояния проверяются примерами, но слышимость и отсутствие треска — только ручным прослушиванием (A1); `-check` и сборка не выдаются за проверку звука. Ручные пункты остаются открытыми до реального запуска; при отсутствии аудиоустройства это фиксируется явно.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Порядок выгрузки однозначен: алиас до источника; `Wave` отдельно от `Sound`; звук/музыка/поток до закрытия устройства; колбэк/процессоры снимаются до выгрузки потока; входной буфер `UpdateAudioStream` копируется. `dependency/`, `.csproj`, чужие примеры и направления не затрагиваются.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён, обязательным `UpdateMusicStream`, порядком выгрузки и ограничениями; `Status` и галочки отражают фактическое состояние; расхождения старой карточки зафиксированы ниже.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md` и `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками, отметкой `[x]` и обновлением статуса.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/011-audio/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, IValueToSound/Music/AudioStream/Wave, fallback Is*Ready
src/testAudio.os                  # существующий: устройство, WAV, воспроизведение, освобождение (расширяется)
src/testMusic.os                  # новый: потоковая музыка с UpdateMusicStream в кадре
src/testAudioStream.os            # новый: Wave, AudioStream, алиасы, callback/processor API (по потребности)
resources/test_tone.wav           # существующий синтезированный тон 440 Гц (0,2 с, моно, PCM 16 bit, 22050 Гц)
README.md                         # раздел «Звуковые эффекты», новый раздел о музыке/потоках, «Тестовые файлы»
specs/manual-checklist.md         # ручная приёмка A1 и новые сценарии
```

**Structure Decision**: одиночный проект-библиотека. Все публичные методы добавляются в существующий класс `Raylibos` в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; документация — в `README.md`; ручная приёмка — в `specs/manual-checklist.md`; контракт — в каталоге спецификации.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 51–58, 1573–1625), `src/testAudio.os`, `resources/test_tone.wav`, `README.md` (строки 274–298, 536) и raylib-cs 6.0.0 / нативной raylib 5.5.

**Уже реализовано и подтверждено:**

- Устройство: `InitAudioDevice` → `ИнициализироватьЗвук`, `IsAudioDeviceReady` → `ЗвуковоеУстройствоГотово`, `CloseAudioDevice` → `ЗакрытьЗвуковоеУстройство` — `src/raylibos/Raylibos.cs:1573-1589`.
- `Sound`: `LoadSound` → `ЗагрузитьЗвук`, `IsSoundReady` → `ЗвукГотов`, `PlaySound` → `ВоспроизвестиЗвук`, `UnloadSound` → `ВыгрузитьЗвук` — `src/raylibos/Raylibos.cs:1591-1625`.
- `IsSoundReady` имеет fallback: при `EntryPointNotFoundException` вызывает нативный `IsSoundValid` (`_useNewSoundName`, `IsSoundValidNative` — строки 51–58, 1597–1613); нативная 5.5 экспортирует `IsSoundValid`, а не `IsSoundReady`.
- `src/testAudio.os` — инициализация окна и устройства, проверка готовности, загрузка `resources/test_tone.wav`, воспроизведение и повтор по пробелу, выгрузка звука до закрытия устройства, авто-закрытие через 3 с; подтверждает базовый сценарий.
- `resources/test_tone.wav` — тон 440 Гц, 0,2 с, моно, PCM 16 bit, 22050 Гц, создан в репозитории; сторонних лицензий не требует.
- `README.md`: «Звуковые эффекты» (строки 274–298) и строка 536 о `src/testAudio.os`; `specs/manual-checklist.md`: A1 (слышимость), подготовка.

**Открыто:** `SetMasterVolume`/`GetMasterVolume`; управление `Sound` (`Stop`/`Pause`/`Resume`/`IsSoundPlaying`/`SetSoundVolume`/`SetSoundPitch`/`SetSoundPan`) и алиасы; все `Music`; базовые `Wave`; `AudioStream`; callback/processor API; примеры `src/testMusic.os`, `src/testAudioStream.os`; документация музыки/потоков.

**Расхождения старой карточки с фактическим состоянием:**

- Карточка говорит, что у `Wave` «пока также отсутствуют» `LoadWaveFromMemory`, `ExportWave`, `ExportWaveAsCode`, `WaveCopy`, `WaveCrop`, `WaveFormat`, `LoadWaveSamples`, `UnloadWaveSamples`, а у `Sound` — `LoadSoundAlias`, `UnloadSoundAlias`, `UpdateSound`, у `Music` — `LoadMusicStreamFromMemory`, `SeekMusicStream`, `SetMusicPitch`, `SetMusicPan`. Фактически все перечисленные методы **присутствуют** в raylib-cs 6.0.0, но не обёрнуты. Часть включена в план (`SeekMusicStream`, `SetMusicPitch`, `SetMusicPan`, `LoadSoundAlias`, `UnloadSoundAlias`, базовые `Wave`), остальные вынесены вне минимального объёма по причинам владения/двоичных данных, а не «отсутствуют в биндинге».
- `IsWaveValid` в биндинге 6.0.0 отсутствует (карточка это отмечает); имя проверки — `IsWaveReady`, а нативная 5.5 экспортирует `IsWaveValid`. Аналогично для `Music`/`AudioStream`: в биндинге `IsMusicReady`/`IsAudioStreamReady`, нативно — `IsMusicValid`/`IsAudioStreamValid`; карточка упоминает fallback только для `Sound`.
- Карточка называет `src/testAudio.os` существующим примером для базового шага — подтверждено; пример фоновой музыки с `UpdateMusicStream` отсутствует, задача открыта.
- `README.md` содержит только раздел «Звуковые эффекты»; разделов о музыке, `Wave` и `AudioStream` нет.
- `LoadSoundFromWave` не «владеет» переданной волной: по коду raylib 5.5 звук конвертирует и копирует данные, а `Wave` выгружается отдельно; это уточнение карточки фиксируется в контракте.
- `resources/test_tone.wav` подтверждён в репозитории; для потоковой музыки допустимо использовать его же (WAV поддерживается `LoadMusicStream`), длинный OGG/MP3 не обязателен.

## Technical Decisions & Constraints

1. **Проверки готовности и fallback.** `IsSoundReady` уже поддерживает оба имени. Для `IsWaveReady`, `IsMusicReady`, `IsAudioStreamReady` реализовать тот же механизм: статический флаг, вызов биндинга, при `EntryPointNotFoundException` — `DllImport("raylib", EntryPoint = "IsWaveValid"/"IsMusicValid"/"IsAudioStreamValid")`. Проверять запуском на поставляемой нативной 5.5, не только сборкой. `IsAudioDeviceReady` есть в нативной библиотеке и fallback не требует.
2. **Новые типы-структуры.** `Music`, `AudioStream`, `Wave` содержат указатели/буферы; добавить `IValueToMusic`, `IValueToAudioStream`, `IValueToWave` (по образцу `IValueToSound`), результаты `LoadMusicStream`/`LoadAudioStream`/`LoadWave` возвращать через `COMWrapperContext.Create`. `Sound` уже обёрнут (`IValueToSound`). Владение указателями не передаётся в OneScript.
3. **Порядок и устройство.** `InitAudioDevice` до загрузки; `CloseAudioDevice` после выгрузки всех `Sound`/`Music`/`AudioStream`/`Wave` и отключения колбэков. Примеры проверяют `IsAudioDeviceReady`; при недоступном устройстве — понятная ошибка и освобождение созданного.
4. **`Sound` и алиасы.** `LoadSoundAlias` разделяет сэмпловые данные с источником; `UnloadSoundAlias` освобождает только обёртку алиаса, `UnloadSound` источника — общие данные. Правило: выгружать алиас(ы) раньше источника и не использовать алиас после выгрузки источника. `UnloadSound`/`UnloadSoundAlias` вызываются ровно один раз.
5. **`Music`.** `LoadMusicStream(string)` и остальные методы `Music` присутствуют в биндинге; `UpdateMusicStream` обязателен в каждом кадре — при его отсутствии поток не проигрывается. `GetMusicTimeLength`/`GetMusicTimePlayed` возвращают `float`. `SeekMusicStream`, `SetMusicPitch`, `SetMusicPan` включаются как отдельные операции; `LoadMusicStreamFromMemory` вне объёма (нужен контракт двоичных данных).
6. **`Wave`.** `LoadWave`, `IsWaveReady`, `LoadSoundFromWave`, `UnloadWave` — минимальный набор. По коду raylib 5.5 `LoadSoundFromWave` конвертирует и копирует данные в собственный буфер `Sound`; `Wave` остаётся во владении вызывающего и выгружается отдельно (`UnloadWave`), после создания звука. Расширенные операции (`LoadWaveFromMemory`, `ExportWave`, `ExportWaveAsCode`, `WaveCopy`, `WaveCrop`, `WaveFormat`, `LoadWaveSamples`, `UnloadWaveSamples`) — вне объёма.
7. **`AudioStream` и `UpdateAudioStream`.** `LoadAudioStream(sampleRate, sampleSize, channels)` принимает целые (приводятся к `uint`). Для `UpdateAudioStream` в минимальном объёме принимается `Массив` чисел, интерпретируемых как PCM `float32` (`sampleSize = 32`); число кадров вычисляется как `длина массива / channels`; данные копируются во внутренний буфер raylib (по коду 5.5 — `memcpy` в обработанный суббуфер), входной массив после возврата не удерживается. Для 8/16-битного PCM нужен отдельный двоичный контракт — вне объёма. Вызов без обработанного буфера (`IsAudioStreamProcessed = Ложь`) не копирует данные; обёртка не бросает исключение, а возвращает/логирует результат по правилам raylib.
8. **Callback/processor API — отдельное исследование.** В биндинге 6.0.0 сигнатуры используют неуправляемые указатели функций (`delegate* unmanaged[Cdecl]<void*, uint, void>` для `SetAudioStreamCallback`/`AttachAudioStreamProcessor`/`AttachAudioMixedProcessor`). OneScript не умеет передавать такие указатели; передача сырого адреса из OneScript запрещена (принцип IV). Варианты: (а) ограниченный набор встроенных C#-обработчиков с параметрами (например, генератор/усиление), (б) отказ от публичного API до появления сценария. До выбора контракта методы не публикуются; задача на исследование и фиксацию контракта открыта. В любом варианте делегат должен быть статическим/закреплённым (GC-root), не вызывать OneScript, а отключение (`Detach*`/снятие callback) выполняется до выгрузки потока/устройства; обработчик исполняется в аудиопотоке и не должен обращаться к освобождённым данным.
9. **Ошибки загрузки.** `LoadSound`/`LoadMusicStream`/`LoadWave` с отсутствующим файлом возвращают неготовый ресурс; `Is*Ready` даёт `Ложь`. Обёртка не выгружает ресурс, если он не создан/не готов; примеры проверяют готовность до воспроизведения и освобождают только созданное.
10. **Имена.** Английские alias — имена raylib-cs 6.0.0; русские имена выбираются при реализации и проверяются на занятость. Уже заняты: `ИнициализироватьЗвук`, `ЗвуковоеУстройствоГотово`, `ЗакрытьЗвуковоеУстройство`, `ЗагрузитьЗвук`, `ЗвукГотов`, `ВоспроизвестиЗвук`, `ВыгрузитьЗвук`. Кандидаты из карточки для новых имён: `ЗагрузитьМузыку`, `ВоспроизвестиМузыку`, `ОбновитьПотокМузыки`; остальные подбираются по правилам.
11. **Ассеты.** `resources/test_tone.wav` достаточно для эффектов, музыки и `Wave`; сторонние аудиофайлы не обязательны. Если добавляется OGG/MP3 или иной ассет — только с явной лицензией и записью в документации/отчёте.
12. **Приёмка.** Автоматические тесты проверяют только вызовы/состояния; слышимость, громкость, тон, панорама и отсутствие треска — ручные пункты `specs/manual-checklist.md` (A1 и новые). `oscript -check` не проверяет загрузку DLL и звук. При отсутствии аудиоустройства/графического окружения проверка не имитируется и указывается в отчёте.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testAudio.os
oscript -check src/testMusic.os
oscript -check src/testAudioStream.os
oscript src/testAudio.os
oscript src/testMusic.os
oscript src/testAudioStream.os
```

Ожидаемые результаты:

- `dotnet build` — сборка без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого скрипта; синтаксис проверен, вызовы и загрузка DLL этим не проверяются.
- `oscript src/testAudio.os` — окно открывается, устройство инициализируется, тон воспроизводится, проверяются `IsSoundPlaying`/пауза/возобновление/остановка и параметры; звук выгружается до закрытия устройства; окно закрывается само через ~3 с; исключений нет. Слышимость подтверждается вручную (A1).
- `oscript src/testMusic.os` — поток загружается, `UpdateMusicStream` вызывается каждый кадр, `GetMusicTimePlayed` растёт, проверяются пауза/возобновление/остановка/перемотка/параметры, поток выгружается до устройства; окно закрывается автоматически; слышимость и отсутствие треска — вручную.
- `oscript src/testAudioStream.os` — `Wave` → `Sound` с безопасным порядком выгрузки, `AudioStream` с PCM-данными и проверкой состояний, при наличии выбранного контракта — callback/processor с отключением до выгрузки; окно закрывается автоматически.
- Ручные пункты `specs/manual-checklist.md` отмечаются только после реального прослушивания; при отсутствии аудиоустройства фиксируется «слышимость не проверялась».

## Out of Scope

- `LoadMusicStreamFromMemory`, `LoadWaveFromMemory` — требуют контракта передачи двоичных данных в OneScript (смежно с [017-low-level-io-callbacks](../017-low-level-io-callbacks/spec.md)).
- Расширенные операции `Wave`: `ExportWave`, `ExportWaveAsCode`, `WaveCopy`, `WaveCrop`, `WaveFormat`, `LoadWaveSamples`, `UnloadWaveSamples`.
- `UpdateSound` (обновление буфера `Sound` из PCM) — требует двоичного/сэмплового контракта и отдельного исследования владения.
- Публичные алиасы `IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid`: в биндинге их нет; используются `Is*Ready` с fallback.
- Публичный API callback/processor до фиксации контракта (см. Technical Decisions, п. 8); `SetTraceLogCallback` относится к [017](../017-low-level-io-callbacks/spec.md).
- Изменение версий пакетов, `dependency/`, `.csproj`; добавление сторонних аудиоассетов без явной лицензии.

## Risks

- **Отсутствие аудиоустройства/звука у проверяющего.** Логические проверки пройдут, но слышимость не подтвердится; ручной пункт A1 останется открытым.
- **Callback-API.** Наиболее рискованная часть: без приемлемого контракта для OneScript методы могут остаться открытыми; нельзя публиковать сырые указатели или позволять колбэку вызывать OneScript.
- **Сборка мусора и делегаты.** Если выбран вариант со встроенными обработчиками, статический делегат должен быть закреплён; иначе — падение в аудиопотоке. Проверять только реальным запуском.
- **Порядок выгрузки.** Алиас раньше источника, `Wave` отдельно от `Sound`, поток/колбэк до устройства; ошибка приводит к use-after-free/двойной выгрузке.
- **Короткий WAV для музыки.** `resources/test_tone.wav` длится 0,2 с; для проверки `GetMusicTimePlayed`/`GetMusicTimeLength` и слышимости может потребоваться зацикливание или более длинный ассет с лицензией. Тест не должен опираться на конкретные секунды.
- **Нативные имена проверок.** Без fallback `IsWaveReady`/`IsMusicReady`/`IsAudioStreamReady` упадут на нативной 5.5; fallback нужно подтвердить запуском.
- **Поведение `UpdateAudioStream`.** Данные копируются только в обработанный суббуфер; тест должен дожидаться `IsAudioStreamProcessed` и не считать один вызов гарантией непрерывного звука.
