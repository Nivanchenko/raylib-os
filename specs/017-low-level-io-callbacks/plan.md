# Implementation Plan: Бинарные файлы, каталоги и колбэки

**Branch**: `017-low-level-io-callbacks` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/017-low-level-io-callbacks/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить `Рейлиб`/`Raylib` методами `rcore` для бинарного и текстового обмена файлами, работы с каталогами/свойствами путей и сжатия/распаковки. Сырые указатели не возвращаются: `LoadFileData` копирует байты в `ДвоичныеДанные` и освобождает буфер в `finally`, `FilePathList` копируется в `Массив` строк до `UnloadDirectoryFiles`, `CompressData`/`DecompressData` копируются и освобождаются через `MemFree`, публичные `Unload*` не создаются. `LoadFileText`/`SaveFileText` в биндинге есть, но только с pointer-перегрузками — оборачиваются через UTF-8. Отсутствующие FileRename/Remove/Copy/Move и hash/FS-функции — вне объёма. Колбэки и ручная память (`Set*Callback`, `MemAlloc`/`MemRealloc`/`MemFree`) относятся к сложному ABI и откладываются до отдельного сценария; анализ фиксируется в документах, базовое логирование — через 012. Первый небольшой шаг — `LoadFileData` с тестом.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры и проверки — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary; для логирования и общих файловых утилит — 012.

**Storage**: файловая система; тесты работают с существующими `resources/raylib_logo.png` и временными файлами, создаваемыми и удаляемыми штатными средствами OneScript; новые ассеты не требуются.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build`, `oscript -check`, логические скрипты без окна (`src/testFileData.os`, `src/testFileWrite.os`, `src/testDirectories.os`, `src/testCompression.os`). Ручная визуальная приёмка не требуется — окно не открывается.

**Target Platform**: настольные ОС (Windows/Linux/macOS); поведение путей и текстового режима зависит от ОС и документируется.

**Project Type**: библиотека (внешняя компонента OneScript) + логические примеры в `src/test*.os` (без окна).

**Performance Goals**: отдельные требования не выдвигаются; чтение/запись/сжатие линейны по размеру данных; ограничения raylib (`INT_MAX` для файлов, `MAX_DECOMPRESSION_SIZE` для распаковки, `MAX_FILEPATH_CAPACITY` для рекурсивного обхода) документируются.

**Constraints**: не возвращать и не принимать сырые указатели; не менять версии пакетов и `dependency/`; нативная память/`FilePathList` освобождаются ровно один раз на всех путях; `ChangeDirectory` меняет процесс глобально и восстанавливается в тестах; `ExportDataAsCode` не вызывается для пустых данных; колбэки/ручная память не оборачиваются; не дублировать 012.

**Scale/Scope**: 14 публичных методов в `src/raylibos/Raylibos.cs` (внутренние `Unload*` не публикуются); четыре новых логических примера (`src/testFileData.os`, `src/testFileWrite.os`, `src/testDirectories.os`, `src/testCompression.os`); `README.md`; `specs/manual-checklist.md` (пометка об отсутствии визуальной приёмки); контракт.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias совпадают с raylib-cs; русские имена проверяются на занятость (кандидаты — в контракте). Сырые указатели, `out`-параметры и `FilePathList` не попадают в API; бинарные данные — `ДвоичныеДанные`, каталоги — `Массив` строк, многозначные результаты не требуются. Существующие `IsFileDropped`/`GetDroppedFiles` не изменяются.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Сверено по XML, рефлексии и `nm`: 14 планируемых методов есть в raylib-cs 6.0.0; `LoadFileText`/`SaveFileText`/`UnloadFileText` есть, но только pointer-перегрузки (карточка ошибочно считала их отсутствующими — исправлено в контракте); `FileRename`/`Remove`/`Copy`/`Move`/`FileTextReplace`/`FileTextFindIndex`/`GetDirectoryFileCount*`/`ComputeSHA256` отсутствуют и в биндинге, и в нативной raylib 5.5; `ComputeCRC32`/`MD5`/`SHA1`/`MakeDirectory`/`IsFileNameValid` есть в нативной, но не в биндинге — вне объёма. `LoadDirectoryFiles` имеет дополнительный `int* count`; `ExportDataAsCode` при пустых данных небезопасен. Обновление зависимости не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Все сценарии проверяются логическими скриптами без окна: реальные байты, round-trip, отсутствующие пути, пустые данные, сжатие/распаковка, восстановление рабочего каталога. `-check` и сборка не выдаются за проверку поведения; ручная визуальная приёмка не требуется, так как окно не открывается.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. `UnloadFileData`, `UnloadFileText`, `UnloadDirectoryFiles`, `MemFree` вызываются в `finally` только для ненулевых указателей; данные копируются до освобождения; публичные `Unload*` не создаются; `FilePathList` не покидает обёртку; `ExportDataAsCode` для пустых данных не вызывает нативный код; колбэки/`MemAlloc` не оборачиваются. `dependency/`, пакеты и 012 не изменяются.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` получает пары имён, примеры, ограничения (размеры, текстовый режим, смена каталога, отложенные колбэки/память, отсутствующие FileRename и hash-функции); `tasks.md` и `Status` отражают фактическое состояние; анализ callback ABI и проверка логирования — в Polish (T020–T022), с явным решением об отложенности.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Артефакты созданы; работа начинается с открытой задачи `- [ ] T###` и заканчивается проверками, документацией и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/017-low-level-io-callbacks/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, UTF-8/бинарные помощники
src/testFileData.os               # новый: LoadFileData (существующий/отсутствующий/пустой файл)
src/testFileWrite.os              # новый: SaveFileData, ExportDataAsCode, LoadFileText, SaveFileText
src/testDirectories.os            # новый: каталоги, длина/время, IsPathFile, ChangeDirectory
src/testCompression.os            # новый: CompressData/DecompressData
src/test*.os                      # существующие примеры; должны остаться работоспособными
README.md                         # пользовательская документация
specs/manual-checklist.md         # пометка об отсутствии визуальной приёмки для 017
```

**Structure Decision**: одиночный проект-библиотека с логическими примерами в `src/test*.os` (без инициализации окна); новых проектов, типов и ассетов не вводится.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs`, `raylibos.csproj`, `resources/` и raylib-cs 6.0.0 на 2026-12-17:

- **Не реализовано**: все 14 планируемых методов и `UnloadFileData`/`UnloadFileText`/`UnloadDirectoryFiles` отсутствуют; `grep` по `src/raylibos/Raylibos.cs` не находит `LoadFileData`, `SaveFileData`, `LoadDirectoryFiles`, `CompressData`, `LoadFileText` и т.д.
- **Есть образец**: `GetDroppedFiles` (в `Raylibos.cs`) копирует `FilePathList` в `ArrayImpl` через `Marshal.PtrToStringUTF8` и вызывает `UnloadDroppedFiles` в `finally` — этот приём переиспользуется для `LoadDirectoryFiles`/`LoadDirectoryFilesEx`.
- **Сверка биндинга**: `LoadFileData`, `SaveFileData`, `ExportDataAsCode`, `LoadFileText`, `SaveFileText`, `LoadDirectoryFiles`, `LoadDirectoryFilesEx`, `GetFileLength`, `GetFileModTime`, `GetPrevDirectoryPath`, `ChangeDirectory`, `IsPathFile`, `CompressData`, `DecompressData` — есть. `LoadFileText`/`SaveFileText`/`UnloadFileText`, `SaveFileData`, `ExportDataAsCode`, `GetFileLength`, `GetPrevDirectoryPath`, `ChangeDirectory`, `IsPathFile`, `LoadDirectoryFiles*`, `CompressData`, `DecompressData` — pointer-only. `LoadDirectoryFiles` binding имеет `Int32* count`. `LoadDirectoryFilesEx` — `CBool scanSubdirs`. `GetFileModTime` имеет `string`-перегрузку. `FilePathList` использует `Count`/`Paths` (как в `GetDroppedFiles`).
- **Отсутствуют в биндинге**: `FileRename`, `FileRemove`, `FileCopy`, `FileMove`, `FileTextReplace`, `FileTextFindIndex`, `MakeDirectory`, `IsFileNameValid`, `GetDirectoryFileCount`, `GetDirectoryFileCountEx`, `ComputeCRC32`, `ComputeMD5`, `ComputeSHA1`, `ComputeSHA256`. Первые шесть и `GetDirectoryFileCount*`/`ComputeSHA256` отсутствуют и в нативной raylib 5.5; остальные есть в нативной, но не в биндинге.
- **Поведение raylib 5.5 (сверено с `utils.c`/`rcore.c`)**: `LoadFileData` возвращает `NULL` и размер `0` при отсутствии/пустом файле; `LoadFileText` — `NULL` для отсутствующего/пустого файла; `ExportDataAsCode` при `dataSize = 0` обращается к `data[-1]`; `GetFileLength`/`GetFileModTime` возвращают `0` при отсутствии файла; `UnloadDirectoryFiles` не сбрасывает `count`; `DecompressData` не проверяет целостность потока и ограничен `MAX_DECOMPRESSION_SIZE`.
- **Расхождения со старой карточкой**: `LoadFileText`/`SaveFileText` не отсутствуют — они есть с pointer-перегрузками; поэтому включены в объём (US2). `UnloadFileData`/`UnloadFileText`/`UnloadDirectoryFiles` не публикуются: владение внутри `Load*`. FileRename/Remove/Copy/Move и hash/FS-функции подтверждены как отсутствующие. `Set*Callback`/`Mem*` есть в биндинге, но отложены.

## Technical Decisions & Constraints

### Решения

- **Владение при чтении**: `LoadFileData` → копирование `bytesRead` байт в `ДвоичныеДанные`, `UnloadFileData` в `finally` только при ненулевом указателе; `LoadFileText` → копирование строки UTF-8, `UnloadFileText` в `finally`; `LoadDirectoryFiles*` → копирование `files.Count` путей, `UnloadDirectoryFiles` в `finally`. Публичные `Unload*` не создаются.
- **UTF-8 пути и текст**: строки OneScript кодируются в UTF-8 с завершающим нулём и закрепляются на время вызова; пути `string` не обязательны — обёртка сама передаёт `SByte*`/`Byte*`, поэтому pointer-only методы становятся доступны из OneScript.
- **Бинарные данные**: `LoadFileData`/`CompressData`/`DecompressData` возвращают `ДвоичныеДанные`; `SaveFileData`/`ExportDataAsCode`/`CompressData`/`DecompressData` принимают `ДвоичныеДанные`. Содержимое копируется/закрепляется; сырые указатели не пересекают границу API.
- **`ExportDataAsCode` и пустые данные**: при пустом `ДвоичныеДанные` обёртка возвращает `Ложь` без вызова raylib (в raylib 5.5 `data[dataSize - 1]` при нулевом размере — неопределённое поведение).
- **`LoadDirectoryFiles`**: источник истины — `files.Count`; `count` из binding-перегрузки используется только как дополнительная проверка. `LoadDirectoryFilesEx`: `filter` передаётся строкой; рекурсия по `scanSubdirs`; ёмкость ограничена raylib.
- **`ChangeDirectory`**: обёртка просто вызывает raylib; тесты сохраняют текущий каталог (штатные средства OneScript или `GetWorkingDirectory` из 012) и восстанавливают его в `finally`/после проверки.
- **`LoadFileText`/`SaveFileText`**: текстовый режим raylib; UTF-8 без BOM; окончания строк могут трансформироваться ОС; для точного обмена — бинарный API.
- **Сжатие**: `CompressData`/`DecompressData` копируют результат и освобождают его через `MemFree` в `finally`; при нулевом указателе/нулевом размере — пустые `ДвоичныеДанные`; ограничение распаковки и отсутствие проверки целостности документируются.
- **Колбэки и ручная память**: не оборачиваются; анализ ABI (GC-root делегата, поток, время жизни буфера, запрет указателей) фиксируется в `plan.md`/`contracts/public-api.md`; базовое логирование — `SetTraceLogLevel`/`TraceLog` из 012. `MemFree` используется только внутри обёрток.
- **Имена**: английские alias — как в raylib-cs; русские имена выбираются при реализации, кандидаты — в контракте.

### Ограничения (перенесены из исходной карточки и сверки)

- Определить способ передачи бинарных данных OneScript, скопировать данные и пути перед освобождением указателей, задокументировать пределы размера.
- `LoadFileText`, `SaveFileText`, `FileRename/Remove/Copy/Move` и некоторые новые hash/FS-функции не найдены в биндинге 6.0.0: первые две **есть только с pointer-перегрузками** и оборачиваются; остальные отсутствуют и не являются списком готовых сигнатур для реализации.
- `SetLoadFileDataCallback`, `SetSaveFileDataCallback`, `SetLoadFileTextCallback`, `SetSaveFileTextCallback`, `SetTraceLogCallback` и `MemAlloc`, `MemRealloc`, `MemFree` относятся к нативной памяти и callback ABI. Требуется определить поток исполнения, GC-root делегата и время жизни буфера; не раскрывать указатели как обычные значения OneScript. В рамках 017 не реализуются.
- Для логов сначала проверить возможность использовать `SetTraceLogLevel`/`TraceLog` из 012 без callback.
- `FilePathList` содержит нативный ресурс; нельзя вернуть его напрямую или забыть `UnloadDirectoryFiles` после копирования строк.
- `ExportDataAsCode` с пустыми данными небезопасен; `LoadFileData` ограничен `INT_MAX`; `DecompressData` ограничен `MAX_DECOMPRESSION_SIZE` и не проверяет целостность; рекурсивный `LoadDirectoryFilesEx` ограничен `MAX_FILEPATH_CAPACITY`.
- `ChangeDirectory` глобально влияет на относительные пути; тесты и демо обязаны восстанавливать рабочий каталог.
- Не дублировать 012: `FileExists`, `DirectoryExists`, `IsFileExtension`, `GetFileExtension`, `GetFileName`, `GetFileNameWithoutExt`, `GetDirectoryPath`, `GetWorkingDirectory`, `GetApplicationDirectory`, `EncodeDataBase64`, `DecodeDataBase64`, `SetTraceLogLevel`, `TraceLog`, `IsFileDropped`, `GetDroppedFiles`.
- Не менять `dependency/`, версии пакетов и существующие публичные имена; ручные пункты не отмечать по `-check`.

## Verification

```bash
# 1. Сборка
dotnet build src/raylibos/raylibos.csproj

# 2. Синтаксис всех скриптов
for script in src/test*.os; do oscript -check "$script" || exit 1; done

# 3. Логические проверки без окна (из корня репозитория)
oscript src/testFileData.os     # ожидается код 0 и "File data: OK"
oscript src/testFileWrite.os    # ожидается код 0 и "File write: OK"
oscript src/testDirectories.os  # ожидается код 0 и "Directories: OK"
oscript src/testCompression.os  # ожидается код 0 и "Compression: OK"

# 4. Отсутствие вне-объёмных и дублирующих 012 методов
grep -n "FileRename\|FileRemove\|FileCopy\|FileMove\|MakeDirectory\|ComputeCRC32\|ComputeMD5\|ComputeSHA1\|ComputeSHA256\|SetLoadFileDataCallback\|SetTraceLogCallback\|MemAlloc\|MemRealloc\|MemFree\|SetTraceLogLevel\|TraceLog\|GetWorkingDirectory" src/raylibos/Raylibos.cs
# Ожидается: нет совпадений (File* и hash — вне объёма; MemFree — только внутренние вызовы, не ContextMethod; 012 не дублируется)

# 5. Гигиена diff
git diff --check
```

`oscript -check` проверяет только синтаксис; тесты должны реально проверять байты, round-trip, отсутствие файлов, пустые данные, сжатие/распаковку и восстановление рабочего каталога. Визуальная приёмка для 017 не требуется: окно не открывается; это фиксируется в `specs/manual-checklist.md` или отчёте.

## Out of Scope

- `FileRename`, `FileRemove`, `FileCopy`, `FileMove`, `FileTextReplace`, `FileTextFindIndex`, `MakeDirectory`, `IsFileNameValid`, `GetDirectoryFileCount`, `GetDirectoryFileCountEx`, `ComputeCRC32`, `ComputeMD5`, `ComputeSHA1`, `ComputeSHA256` — отсутствуют в raylib-cs 6.0.0.
- Публичные `UnloadFileData`, `UnloadFileText`, `UnloadDirectoryFiles`.
- `SetLoadFileDataCallback`, `SetSaveFileDataCallback`, `SetLoadFileTextCallback`, `SetSaveFileTextCallback`, `SetTraceLogCallback`, `MemAlloc`, `MemRealloc`, `MemFree` как публичные методы (анализ — задачи Polish T020–T022, реализация — отдельная спецификация при сценарии).
- Методы 012: общие файловые утилиты, base64, логирование, drag-and-drop.
- Обновление raylib-cs/нативной raylib, `DllImport`-фолбэки, автоматический CI, новые ассеты.
- Изменение других модулей и существующих примеров.

## Risks

- **Утечки/двойное освобождение**: `LoadFileData`, `LoadFileText`, `LoadDirectoryFiles*`, `CompressData`/`DecompressData` выделяют нативную память. Митигация: `finally` только для ненулевых указателей, копирование до освобождения, публичные `Unload*` не создаются, логические тесты с несколькими ресурсами.
- **Неопределённое поведение raylib на граничных данных**: `ExportDataAsCode` с пустыми данными, `DecompressData` на повреждённом потоке, файлы больше `INT_MAX`, рекурсивный обход сверх ёмкости. Митигация: не вызывать небезопасный нативный код для пустого экспорта; документировать ограничения; тесты фиксируют наблюдаемое поведение.
- **Побочный эффект `ChangeDirectory`**: может сломать последующие относительные пути и тесты. Митигация: сохранять/восстанавливать каталог, документировать, не вызывать в других примерах.
- **Различия ОС**: текстовый режим (CRLF/LF), пути, кодировки. Митигация: бинарный API для точного обмена, UTF-8 для текста, тесты на текущей ОС, явная документация.
- **Расхождение со старой карточкой**: `LoadFileText`/`SaveFileText` оказались в биндинге; если реализация покажет иные ограничения pointer-перегрузок, контракт и US2 корректируются до начала кода.
- **Колбэки/память**: соблазн обернуть `MemAlloc`/`SetLoadFileDataCallback` «для полноты» создаёт риск падений и утечек. Митигация: явный запрет в контракте, анализ — в Polish (T020–T022), реализация отложена до отдельной спецификации.
