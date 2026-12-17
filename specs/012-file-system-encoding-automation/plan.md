# Implementation Plan: Файловая система, кодирование и automation events

**Branch**: `012-file-system-encoding-automation` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/012-file-system-encoding-automation/spec.md` (файл [spec.md](./spec.md)).

## Summary

Сохранить и подтвердить drag&drop файлов (`IsFileDropped`/`GetDroppedFiles`), уже реализованный с копированием UTF-8 путей в `Массив` и освобождением `FilePathList` в `finally`. По явному запросу добавить файловые утилиты raylib (существование, расширение, разбор путей, рабочий каталог/каталог приложения), логирование (`SetTraceLogLevel`/`TraceLog`) и Base64 (`EncodeDataBase64`/`DecodeDataBase64`). Automation events и `ComputeCRC32` не оборачиваются: в raylib-cs 6.0.0 отсутствуют типы/методы automation events и метод CRC32, хотя нативная raylib 5.5 экспортирует часть символов. Основной шаг (drag&drop) уже сделан; остальное — низкий приоритет и только по запросу.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: файловая система; временные файлы для `src/testFileUtils.os` создаются в каталоге запуска/временном каталоге и удаляются в примере.

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check`; `src/testDropFiles.os` (пустой список + ручное перетаскивание D1); `src/testFileUtils.os` (без окна: пути, существование, логирование, Base64).

**Target Platform**: настольные ОС (Windows/Linux/macOS); drag&drop требует окна и графического окружения; файловые утилиты/логирование/Base64 работают без окна.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; файловые утилиты — один вызов raylib; Base64 — O(n) с копированием результата.

**Constraints**: сырые указатели не возвращаются; нативные буферы (`FilePathList`, Base64) освобождаются ровно один раз; `dependency/`, версии пакетов и `.csproj` не меняются; ручной D1 не отмечать без реального перетаскивания.

**Scale/Scope**: 2 уже реализованных метода drag&drop; 9 файловых утилит, 2 метода логирования и 2 метода Base64 (по запросу); новый `src/testFileUtils.os`; обновление `README.md`, `specs/manual-checklist.md`; контракт `contracts/public-api.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Существующие пары `ФайлПеретащен`/`IsFileDropped` и `ПолучитьПеретащенныеФайлы`/`GetDroppedFiles` не переименовываются и не меняют смысл. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английский alias равен имени raylib-cs, русское имя выбирается при реализации и проверяется на занятость.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Сверено по raylib-cs 6.0.0 (XML, таблица методов `Raylib-cs.dll`) и нативной raylib 5.5: `FileExists`/`DirectoryExists`/`Get*` есть только в pointer-форме (у `IsFileExtension` есть `string`-перегрузка); `LoadDroppedFiles`/`UnloadDroppedFiles`/`IsFileDropped` есть; `SetTraceLogLevel`/`TraceLog` есть; `EncodeDataBase64`/`DecodeDataBase64` есть; `MemFree` есть; automation-типов/методов и `ComputeCRC32` в биндинге нет. `ComputeCRC32` и automation-символы есть в нативной библиотеке, но без биндинга не оборачиваются.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Пустой список drag&drop и файловые утилиты проверяются без окна; получение непустого списка при перетаскивании — только ручной D1. Сборка и `-check` не выдаются за проверку drag&drop. Ручные пункты остаются открытыми до реального запуска.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. `FilePathList` освобождается в `finally`; Base64-буферы освобождаются через `MemFree` после копирования; сырые указатели не покидают обёртку. `dependency/`, `.csproj`, `examples/` и чужие направления не затрагиваются.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён и ограничениями; `Status` и галочки отражают фактическое состояние; расхождения старой карточки зафиксированы ниже.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md` и `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками, отметкой `[x]` и обновлением статуса.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/012-file-system-encoding-automation/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки drag&drop, файловых утилит, логирования, Base64
src/testDropFiles.os              # существующий: drag&drop, пустой список, авто-закрытие 10 с
src/testFileUtils.os              # новый: пути/существование/логирование/Base64 без окна
README.md                         # раздел «Перетаскивание файлов в окно», новые разделы, «Тестовые файлы»
specs/manual-checklist.md         # ручная приёмка D1 и сценарий testFileUtils.os
resources/test_tone.wav           # существующий файл для проверок существования/расширения
```

**Structure Decision**: одиночный проект-библиотека. Все публичные методы — в существующем классе `Raylibos` (`src/raylibos/Raylibos.cs`); примеры — в `src/test*.os`; документация — в `README.md`; ручная приёмка — в `specs/manual-checklist.md`; контракт — в каталоге спецификации.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 1627–1648), `src/testDropFiles.os`, `README.md` (строки 194–208, 537), `specs/manual-checklist.md` (D1) и raylib-cs 6.0.0 / нативной raylib 5.5.

**Уже реализовано и подтверждено:**

- `IsFileDropped` → `ФайлПеретащен` и `GetDroppedFiles` → `ПолучитьПеретащенныеФайлы` — `src/raylibos/Raylibos.cs:1627-1648`. `GetDroppedFiles` вызывает `Raylib.LoadDroppedFiles()`, копирует UTF-8 пути в `ArrayImpl` (`Массив` строк) и освобождает `FilePathList` в `finally` через `Raylib.UnloadDroppedFiles`.
- `src/testDropFiles.os` — проверяет пустой список до перетаскивания, в цикле выводит пути и показывает последний файл, закрывает окно через 10 с; подтверждает отсутствие исключений на пустом списке.
- `README.md`: раздел «Перетаскивание файлов в окно» (строки 194–208) и строка 537 о `src/testDropFiles.os`.
- `specs/manual-checklist.md`: D1 — ручная проверка одного/нескольких файлов (и кириллицы) для `src/testDropFiles.os`; отмечено, что непустой список ранее вручную не подтверждался.
- Отдельные обёртки `LoadDroppedFiles`/`UnloadDroppedFiles` не создавались: `LoadDroppedFiles` вызывается внутри `GetDroppedFiles`, `UnloadDroppedFiles` — в `finally`; это соответствует карточке и контракту.

**Открыто:** 9 файловых утилит, `SetTraceLogLevel`/`TraceLog`, `EncodeDataBase64`/`DecodeDataBase64`; `src/testFileUtils.os`; разделы README; подтверждение D1.

**Расхождения старой карточки с фактическим состоянием:**

- Карточка относит `FileExists`, `DirectoryExists`, `GetFileExtension`, `GetFileName`, `GetFileNameWithoutExt`, `GetDirectoryPath`, `GetWorkingDirectory`, `GetApplicationDirectory` к «общей работе с файлами». Фактически в raylib-cs 6.0.0 они есть, но только с `sbyte*` (у `IsFileExtension` есть `string`-перегрузка); `FileExists`/`DirectoryExists` не документированы в XML, но присутствуют в таблице методов. Это свойство биндинга, а не отсутствие функций.
- Карточка пишет, что automation events «есть в `basic_api.md`, но отсутствуют в установленном raylib-cs 6.0.0». Подтверждено: типов `AutomationEvent`/`AutomationEventList` и методов `LoadAutomationEventList`, `UnloadAutomationEventList`, `SetAutomationEventList`, `StartAutomationEventRecording`, `StopAutomationEventRecording`, `PlayAutomationEvent` в биндинге нет. Дополнительно: нативная raylib 5.5 экспортирует `LoadAutomationEventList`, `UnloadAutomationEventList`, `SetAutomationEventList`, `PlayAutomationEvent`, `StartAutomationEventRecording`, `StopAutomationEventRecording`, `SetAutomationEventBaseFrame`, `ExportAutomationEventList` — но без типов/API в биндинге оборачивать их через DllImport в этом направлении нельзя.
- Карточка пишет, что `ComputeCRC32` «отсутствует в raylib-cs 6.0.0» — подтверждено для биндинга; при этом нативная raylib 5.5 экспортирует `ComputeCRC32`. Вне объёма до обновления биндинга/отдельного решения.
- Карточка называет `src/testDropFiles.os` существующим — подтверждено; ручная проверка непустого списка (D1) остаётся открытой.
- `SetTraceLogLevel`/`TraceLog`: `TraceLog` имеет `string`-перегрузку; `TraceLogLevel` — enum (`All`…`None`), принимается числом. `SetTraceLogCallback` в биндинге есть (неуправляемый указатель), но относится к [017-low-level-io-callbacks](../017-low-level-io-callbacks/spec.md) и вне объёма.
- `EncodeDataBase64`/`DecodeDataBase64` возвращают память, выделенную raylib (`RL_MALLOC`); освобождать её нужно через `MemFree` (есть в биндинге и нативной 5.5), а не `Marshal.FreeHGlobal`. В карточке это не отражено — фиксируется в контракте.

## Technical Decisions & Constraints

1. **Drag&drop (реализовано).** Сохранить текущую реализацию: `LoadDroppedFiles` → копирование `files.Paths[i]` через `Marshal.PtrToStringUTF8` в `ArrayImpl` → `UnloadDroppedFiles` в `finally`. Нативные указатели принадлежат raylib и освобождаются только через `UnloadDroppedFiles`; строки OneScript живут независимо. Отдельные `LoadDroppedFiles`/`UnloadDroppedFiles` не публиковать: иначе появился бы сырой `FilePathList` в OneScript.
2. **Повторный вызов.** `IsFileDropped` и `GetDroppedFiles` — парные: после обработки события список пуст; пример вызывает `GetDroppedFiles` только при `IsFileDropped` (кроме начальной проверки пустого списка).
3. **Файловые утилиты и UTF-8.** Для `FileExists`/`DirectoryExists`/`GetFileExtension`/`GetFileName`/`GetFileNameWithoutExt`/`GetDirectoryPath` в биндинге только `sbyte*`; `IsFileExtension` имеет `string`-перегрузку (использовать её). Для pointer-версий маршалить путь в UTF-8 (например, `Marshal.StringToCoTaskMemUTF8`/`AllocHGlobal` + `Encoding.UTF8.GetBytes` с нулевым терминатором) и освобождать временный буфер в `finally`. Возвращаемые `sbyte*` копировать в `string` немедленно: `GetFileExtension`/`GetFileName` указывают внутрь входной строки, `GetFileNameWithoutExt`/`GetDirectoryPath`/`GetWorkingDirectory`/`GetApplicationDirectory` — на статические буферы raylib. Сырой указатель не возвращается.
4. **Пути и каталоги.** `GetWorkingDirectory`/`GetApplicationDirectory` не принимают аргументов и возвращают строку; для теста создать временный файл/каталог в предсказуемом месте (например, `resources/` или временный каталог) и удалить после проверок. Пустая строка/путь без расширения — по поведению raylib; обёртка не валидирует.
5. **Логирование.** `SetTraceLogLevel(int)` приводит число к `TraceLogLevel`; `TraceLog(int logLevel, string text)` использует `string`-перегрузку. Коды уровней — `All`, `Trace`, `Debug`, `Info`, `Warning`, `Error`, `Fatal`, `None` (обычно 0..7), проверить по enum при реализации. Обёртка не перехватывает и не перенаправляет лог; `SetTraceLogCallback` — вне объёма (017). Тест не должен зависеть от точного формата строк лога: проверяется отсутствие исключений при вызове.
6. **Base64 и память.** `EncodeDataBase64(ДвоичныеДанные)` → `Строка`: получить массив байтов и длину, вызвать `Raylib.EncodeDataBase64` (в unsafe-блоке), скопировать `outputSize` байтов в управляемую строку (ASCII/UTF-8), затем `Raylib.MemFree` в `finally`. `DecodeDataBase64(Строка)` → `ДвоичныеДанные`: передать UTF-8 строку с нулевым терминатором (raylib читает до `\0`), получить `outputSize`, скопировать в `byte[]`/`BinaryData`, затем `MemFree` в `finally`. Пустой вход и неверный Base64 не валидируются; результат определяется raylib, падение процесса не допускается.
7. **Тип «ДвоичныеДанные».** Основной контракт Base64 использует стандартный тип OneScript `ДвоичныеДанные` (`BinaryData` из `OneScript.StandardLibrary`). При сложностях маршалинга допустим запасной вариант — `Массив` чисел (байты 0..255); выбор фиксируется в контракте и тесте. В любом случае сырые указатели и `MemFree` в OneScript не попадают.
8. **Automation events и CRC32.** В биндинге отсутствуют типы `AutomationEvent`/`AutomationEventList` и методы automation; `ComputeCRC32` в биндинге отсутствует. Оборачивать их через `DllImport` в этом направлении нельзя (обновление зависимости/отдельное решение). Перечислены в `plan.md` и контракте как вне объёма; задачи не создаются.
9. **Границы с другими направлениями.** Скриншоты (`TakeScreenshot`) — [002-timing-cursor-misc](../002-timing-cursor-misc/spec.md); бинарные файлы, каталоги, `LoadFileData`/`SaveFileData`, `CompressData` и колбэки — [017-low-level-io-callbacks](../017-low-level-io-callbacks/spec.md); `GetFileModTime`/`GetFileLength` и прочие метаданные, не входившие в карточку, — вне объёма.
10. **Имена.** Английские alias — имена raylib-cs 6.0.0; русские имена выбираются при реализации и проверяются на занятость. Занятые пары drag&drop (`ФайлПеретащен`, `ПолучитьПеретащенныеФайлы`) сохраняются. Кандидаты для новых имён (например, `ФайлСуществует`/`FileExists`, `КаталогСуществует`/`DirectoryExists`, `КодироватьBase64`/`EncodeDataBase64`) фиксируются в контракте после выбора; в `contracts/public-api.md` они помечены как предложения.
11. **Приёмка.** Автоматически проверяются пустой список drag&drop, файловые утилиты, логирование (вызовы) и Base64-раундтрип. Реальное перетаскивание — только ручной D1; при отсутствии GUI/возможности перетаскивания пункт остаётся открытым. `-check` не проверяет загрузку DLL и поведение окна.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testDropFiles.os
oscript -check src/testFileUtils.os
oscript src/testDropFiles.os
oscript src/testFileUtils.os
```

Ожидаемые результаты:

- `dotnet build` — код возврата 0.
- `oscript -check` — код возврата 0; синтаксис проверен, вызовы и загрузка DLL не проверяются.
- `oscript src/testDropFiles.os` — окно открывается, пустой список не бросает исключений, окно закрывается через 10 с; при ручном перетаскивании в окне и терминале появляются пути (D1). Без перетаскивания непустой список не подтверждается.
- `oscript src/testFileUtils.os` — выполняется без окна; проверки существования/отсутствия, расширения и разбора путей, рабочего каталога и каталога приложения проходят; `TraceLog` не бросает исключений; Base64 `[0, 1, 2, 255]` → `AAEC/w==` → исходные байты; временные файлы удалены; код возврата 0.
- Ручные пункты `specs/manual-checklist.md` отмечаются только после реальной проверки; при отсутствии GUI фиксируется «drag&drop вручную не проверялся».

## Out of Scope

- Automation events: `LoadAutomationEventList`, `UnloadAutomationEventList`, `SetAutomationEventList`, `StartAutomationEventRecording`, `StopAutomationEventRecording`, `PlayAutomationEvent` (и `SetAutomationEventBaseFrame`, `ExportAutomationEventList` в нативной raylib) — типов/методов нет в raylib-cs 6.0.0; обновление зависимости или DllImport-решение — отдельно.
- `ComputeCRC32` — есть в нативной raylib 5.5, отсутствует в raylib-cs 6.0.0; вне объёма.
- `SetTraceLogCallback` и иные колбэки, `LoadFileData`/`SaveFileData`/`LoadFileText`/`SaveFileText`, `LoadDirectoryFiles*`, `CompressData`/`DecompressData`, `MemAlloc`/`MemFree` как публичный API — [017-low-level-io-callbacks](../017-low-level-io-callbacks/spec.md).
- `TakeScreenshot` и скриншоты — [002-timing-cursor-misc](../002-timing-cursor-misc/spec.md).
- `GetFileModTime`, `GetFileLength`, `IsPathFile`, `GetPrevDirectoryPath` и прочие не входившие в карточку методы — по отдельному запросу.
- Публичные `LoadDroppedFiles`/`UnloadDroppedFiles` с сырым `FilePathList` — не публикуются; `LoadDroppedFiles` остаётся внутренним вызовом `GetDroppedFiles`.
- Обновление версий пакетов, `dependency/`, `.csproj`.

## Risks

- **Ручной drag&drop.** Реальное перетаскивание зависит от GUI/платформы; без него D1 остаётся неподтверждённым, и это должно быть явно отражено.
- **UTF-8 и статические буферы.** Ошибка копирования результата до следующего вызова raylib или неверная маршаллизация `sbyte*` дадут «мусор» в строках; тест с кириллицей и разными разделителями обязателен.
- **Base64-память.** Освобождение через `Marshal.FreeHGlobal` вместо `MemFree` или забытый `finally` приведут к повреждению кучи/утечке; копировать результат нужно до освобождения.
- **Некорректный Base64.** raylib не валидирует вход; тест не должен ожидать конкретной ошибки, только отсутствия падения.
- **Тип `ДвоичныеДанные`.** Маршалинг стандартного типа OneScript может потребовать дополнительного кода; при затруднении используется `Массив` чисел, решение фиксируется в контракте.
- **Автоматизация в нативной библиотеке.** Символы automation/CRC32 в нативной 5.5 могут создать ложное впечатление доступности; конституция требует не оборачивать методы, отсутствующие в биндинге, без отдельного решения.
