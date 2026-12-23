---
description: "Задачи направления 017: бинарные файлы, каталоги и колбэки"
---

# Tasks: Бинарные файлы, каталоги и колбэки

**Input**: Design documents from `/specs/017-low-level-io-callbacks/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), contracts/public-api.md; для Polish (T020) — `SetTraceLogLevel`/`TraceLog` из `specs/012-file-system-encoding-automation/`.

**Tests**: тестовый фреймворк не используется, но конституция требует проверяемого изменения: создаются логические `src/test*.os` без окна; `-check` и сборка не заменяют проверку байтов, round-trip, отсутствующих путей и владения ресурсами. Визуальная приёмка для 017 не требуется.

**Organization**: задачи сгруппированы по пользовательским сценариям; анализ callback ABI и проверка логирования вынесены в Polish (по потребности). Все задачи открыты (`[ ]`), реализация не начата. Задачи, изменяющие `src/raylibos/Raylibos.cs`, выполняются последовательно.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: привязка к пользовательскому сценарию (`US1`–`US4`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — обёртки; `src/test*.os` — примеры; `README.md` — документация; `specs/017-low-level-io-callbacks/` — артефакты Spec Kit; `specs/manual-checklist.md` — кросс-проектный чеклист.

## Phase 1: Setup

**Purpose**: подтвердить исходное состояние, сигнатуры и границы объёма

- [ ] T001 [P] Проверить `git status --short`, выполнить `dotnet build src/raylibos/raylibos.csproj` и убедиться, что в `src/raylibos/Raylibos.cs` нет планируемых методов: `grep -n "LoadFileData\|SaveFileData\|ExportDataAsCode\|LoadFileText\|SaveFileText\|LoadDirectoryFiles\|GetFileLength\|GetFileModTime\|GetPrevDirectoryPath\|ChangeDirectory\|IsPathFile\|CompressData\|DecompressData\|SetLoadFileDataCallback\|SetTraceLogCallback\|MemAlloc" src/raylibos/Raylibos.cs` не даёт совпадений (кроме существующих `IsFileDropped`/`GetDroppedFiles`).
- [ ] T002 [P] Перепроверить по `Raylib-cs.xml`, рефлексии и `nm` по `dependency/`: наличие 14 планируемых методов; pointer-only `LoadFileText`/`SaveFileText`/`UnloadFileText`/`SaveFileData`/`ExportDataAsCode`/`GetFileLength`/`GetPrevDirectoryPath`/`ChangeDirectory`/`IsPathFile`/`LoadDirectoryFiles*`/`CompressData`/`DecompressData`; `int* count` у `LoadDirectoryFiles`; отсутствие `FileRename`/`Remove`/`Copy`/`Move`/`FileTextReplace`/`FileTextFindIndex`/`GetDirectoryFileCount*`/`ComputeSHA256`; наличие в нативной, но не в биндинге `ComputeCRC32`/`MD5`/`SHA1`/`MakeDirectory`/`IsFileNameValid`; при расхождении обновить `specs/017-low-level-io-callbacks/contracts/public-api.md`.

## Phase 2: Foundational

**Purpose**: общие безопасные приёмы работы с UTF-8, бинарными данными и нативными списками

- [ ] T003 Проверить/добавить в `src/raylibos/Raylibos.cs` приватные помощники: `string` → UTF-8 null-terminated `SByte*`/`Byte*` с закреплением; `ДвоичныеДанные` ↔ закреплённый `byte[]`/`byte*`; копирование нативных буферов в `ДвоичныеДанные`/строку; переиспользовать существующие помощники других направлений, если они уже есть.
- [ ] T004 Проверить/добавить в `src/raylibos/Raylibos.cs` приватные помощники копирования `FilePathList` в `ArrayImpl` и освобождения нативных ресурсов (`UnloadFileData`, `UnloadFileText`, `UnloadDirectoryFiles`, `MemFree`) в `finally`; переиспользовать образец `GetDroppedFiles`; новых публичных типов не вводить.
- [ ] T005 [P] Проверить наличие в `specs/012-file-system-encoding-automation/` методов `SetTraceLogLevel`/`TraceLog` (и при необходимости `GetWorkingDirectory` для восстановления каталога в тестах); если их ещё нет, зафиксировать зависимость в `plan.md` и оставить T020 и связанные с 012 проверки открытыми, не дублируя 012.

**Checkpoint**: инфраструктура подтверждена; можно начинать US1

---

## Phase 3: User Story 1 - Чтение бинарного файла в OneScript (Priority: P1) 🎯 MVP

**Goal**: `LoadFileData` возвращает `ДвоичныеДанные` с копированием и освобождением нативной памяти.

**Independent Test**: `oscript src/testFileData.os` — код 0 и `File data: OK`; непустые данные с сигнатурой PNG, пустой результат для отсутствующего файла.

- [ ] T006 [US1] Создать `src/testFileData.os`: без окна проверить `LoadFileData("resources/raylib_logo.png")` (непустые данные, первые байты `89 50 4E 47`), отсутствующий путь (пустые данные, без исключения), пустой файл и путь к каталогу (пустые данные); вывести `File data: OK`.
- [ ] T007 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртку `LoadFileData` (кандидат — `ЗагрузитьДанныеФайла`): путь → UTF-8, вызов pointer-перегрузки, копирование `bytesRead` байт в `ДвоичныеДанные`, `UnloadFileData` в `finally` только для ненулевого указателя; это первый небольшой шаг направления.
- [ ] T008 [US1] Собрать компонент, выполнить `oscript src/testFileData.os`; проверить отсутствие утечек/двойного освобождения на успехе и ошибке, пустых `ДвоичныеДанные` и ограничение размера `INT_MAX` (документировать).

**Checkpoint**: US1 — готовый MVP без окна и других новых методов

---

## Phase 4: User Story 2 - Запись бинарных данных, экспорт в C-код и текстовые файлы (Priority: P2)

**Goal**: `SaveFileData`, `ExportDataAsCode`, `LoadFileText`, `SaveFileText` работают с корректными UTF-8 и владением.

**Independent Test**: `oscript src/testFileWrite.os` — код 0 и `File write: OK`; временные файлы удалены.

- [ ] T009 [US2] Создать `src/testFileWrite.os`: сохранить временный бинарный файл и прочитать его обратно через `LoadFileData` (байты совпадают); экспортировать непустые данные в временный `.h` (файл создан, содержит объявление массива) и проверить пустые данные (`Ложь`, файл не создаётся); выполнить round-trip текста `"Привет, мир!"` через `SaveFileText`/`LoadFileText`; проверить отсутствующий текстовый файл (пустая строка); удалить временные файлы; вывести `File write: OK`.
- [ ] T010 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `SaveFileData` (кандидат — `СохранитьДанныеФайла`; `ДвоичныеДанные` → закреплённый буфер, путь UTF-8, возврат `bool`) и `ExportDataAsCode` (кандидат — `ЭкспортироватьДанныеВКод`; пустые данные → `Ложь` без нативного вызова).
- [ ] T011 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `LoadFileText` (кандидат — `ЗагрузитьТекстФайла`; pointer-перегрузка, копирование UTF-8 строки, `UnloadFileText` в `finally`, пустая строка при ошибке) и `SaveFileText` (кандидат — `СохранитьТекстФайла`; путь и текст UTF-8, возврат `bool`); публичные `UnloadFileData`/`UnloadFileText` не добавлять.
- [ ] T012 [US2] Собрать компонент, выполнить `oscript src/testFileWrite.os`; проверить отсутствие утечек, поведение пустых данных/отсутствующих путей, удаление временных файлов и отличие текстового режима от бинарного.

**Checkpoint**: US2 работает независимо от US3/US4; US1 не затронут

---

## Phase 5: User Story 3 - Каталоги и свойства файлов (Priority: P2)

**Goal**: списки каталогов (с фильтром/рекурсией), длина, время, родительский каталог, `IsPathFile` и `ChangeDirectory`.

**Independent Test**: `oscript src/testDirectories.os` — код 0 и `Directories: OK`; рабочий каталог восстановлен.

- [ ] T013 [US3] Создать `src/testDirectories.os`: `LoadDirectoryFiles("resources")` содержит `raylib_logo.png`, без `.`/`..`; `LoadDirectoryFilesEx("resources", "*.*", false)` и с `scanSubdirs = Истина` (включает `shaders/`); отсутствующий каталог → пустой массив; `GetFileLength`/`GetFileModTime` для существующего файла и отсутствующего (`0`); `GetPrevDirectoryPath`; `IsPathFile` для файла/каталога/несуществующего пути; `ChangeDirectory` с сохранением и восстановлением исходного каталога; вывести `Directories: OK`.
- [ ] T014 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртки `LoadDirectoryFiles` (кандидат — `ЗагрузитьФайлыКаталога`) и `LoadDirectoryFilesEx` (кандидат — `ЗагрузитьФайлыКаталогаРасширенный`): путь/фильтр → UTF-8, копирование `files.Count` путей в `ArrayImpl`, `UnloadDirectoryFiles` в `finally`; `scanSubdirs` — `Булево`; публичный `UnloadDirectoryFiles` не добавлять.
- [ ] T015 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртки `GetFileLength` (`ДлинаФайла`), `GetFileModTime` (`ВремяИзмененияФайла`), `GetPrevDirectoryPath` (`РодительскийКаталог`; копия статического буфера), `ChangeDirectory` (`СменитьКаталог`) и `IsPathFile` (`ЭтоФайл`).
- [ ] T016 [US3] Собрать компонент, выполнить `oscript src/testDirectories.os`; проверить пустые/отсутствующие каталоги, фильтр/рекурсию, восстановление рабочего каталога после `ChangeDirectory` и отсутствие двойной выгрузки `FilePathList`.

**Checkpoint**: US3 работает независимо; смена каталога не оставляет побочных эффектов после теста

---

## Phase 6: User Story 4 - Сжатие и распаковка данных (Priority: P3)

**Goal**: `CompressData`/`DecompressData` выполняют round-trip и освобождают память через `MemFree`.

**Independent Test**: `oscript src/testCompression.os` — код 0 и `Compression: OK`.

- [ ] T017 [US4] Создать `src/testCompression.os`: сжать и распаковать содержимое `resources/raylib_logo.png` и текстовые данные, проверить побайтное равенство и непустые сжатые данные; проверить пустые входные данные и повреждённый поток (без падения, результат фиксируется); вывести `Compression: OK`.
- [ ] T018 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртки `CompressData` (кандидат — `СжатьДанные`) и `DecompressData` (кандидат — `РаспаковатьДанные`): `ДвоичныеДанные` → закреплённый буфер, копирование результата, `MemFree` в `finally` только для ненулевого указателя; пустой результат при нулевом указателе/размере.
- [ ] T019 [US4] Собрать компонент, выполнить `oscript src/testCompression.os`; проверить отсутствие утечек/двойного освобождения, ограничение `MAX_DECOMPRESSION_SIZE` и поведение на повреждённых данных; задокументировать ограничения.

**Checkpoint**: US4 работает; сырые указатели не покидают обёртку

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: документация, проверка границ объёма, анализ callback ABI и итоговые проверки

- [ ] T020 Проверить и задокументировать, что `SetTraceLogLevel`/`TraceLog` из `specs/012-file-system-encoding-automation/` покрывают сценарий логирования без `SetTraceLogCallback`; если методов ещё нет в 012, оставить пункт открытым и сослаться на зависимость, не дублируя их в 017.
- [ ] T021 Проверить и при необходимости уточнить уже зафиксированный в `specs/017-low-level-io-callbacks/plan.md` и `contracts/public-api.md` анализ ABI `SetLoadFileDataCallback`/`SetSaveFileDataCallback`/`SetLoadFileTextCallback`/`SetSaveFileTextCallback`/`SetTraceLogCallback` и памяти `MemAlloc`/`MemRealloc`/`MemFree`: GC-root делегата, поток исполнения, время жизни буфера, реентерабельность, запрет сырых указателей; подтвердить явное решение об отложенности до отдельной спецификации и конкретного сценария.
- [ ] T022 Проверить, что `SetLoadFileDataCallback`, `SetSaveFileDataCallback`, `SetLoadFileTextCallback`, `SetSaveFileTextCallback`, `SetTraceLogCallback`, `MemAlloc`, `MemRealloc`, `MemFree` отсутствуют как `[ContextMethod]` в `src/raylibos/Raylibos.cs` (кроме внутренних вызовов `MemFree`), и что отложенность отражена в `README.md`.
- [ ] T023 [P] Обновить `README.md`: русские имена и английские alias, примеры для бинарных/текстовых файлов, каталогов и сжатия, ограничения (размеры, текстовый режим, `ChangeDirectory`, отложенные колбэки/память, отсутствующие FileRename и hash-функции).
- [ ] T024 [P] Проверить, что ручная визуальная приёмка для 017 не требуется (все примеры без окна), и при необходимости добавить соответствующую пометку в `specs/manual-checklist.md` со ссылкой на `specs/017-low-level-io-callbacks/spec.md`.
- [ ] T025 [P] Проверить отсутствие вне-объёмных и дублирующих 012 методов: `grep -n "FileRename\|FileRemove\|FileCopy\|FileMove\|MakeDirectory\|ComputeCRC32\|ComputeMD5\|ComputeSHA1\|ComputeSHA256\|SetLoadFileDataCallback\|SetTraceLogCallback\|MemAlloc\|MemRealloc\|SetTraceLogLevel\|TraceLog\|GetWorkingDirectory" src/raylibos/Raylibos.cs` не даёт совпадений; `MemFree` используется только внутри обёрток.
- [ ] T026 Финальная проверка: `dotnet build src/raylibos/raylibos.csproj`; `for script in src/test*.os; do oscript -check "$script" || exit 1; done`; запуск всех четырёх логических тестов; `git diff --check`; после выполнения задач обновить `Status` в `specs/017-low-level-io-callbacks/spec.md` и строку 017 в `specs/README.md`.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей.
- **Foundational (Phase 2)**: зависит от Setup; блокирует US1–US4 и T020 (T005 — только T020 и тесты, связанные с 012).
- **User Stories (Phase 3–6)**: зависят от Foundational; US1 не зависит от остальных; US2 использует `LoadFileData` для round-trip; US3–US4 самостоятельны.
- **Polish (Phase 7)**: зависит от завершения нужных сценариев; включает T020–T022 (анализ callback ABI и проверка 012).

### User Story Dependencies

- **US1 (P1)**: после Foundational; не зависит от других историй; даёт MVP.
- **US2 (P2)**: после Foundational; тест round-trip использует `LoadFileData` из US1; остальные методы самостоятельны.
- **US3 (P2)**: после Foundational; не зависит от US1/US2; `ChangeDirectory` требует сохранения/восстановления каталога (OneScript или `GetWorkingDirectory` из 012).
- **US4 (P3)**: после Foundational; не зависит от US1–US3 (может сжимать данные из файла/строки).

### Within Each User Story

- Сначала тестовый скрипт, затем реализация в `src/raylibos/Raylibos.cs`, затем сборка и проверка.
- Все задачи с изменением `src/raylibos/Raylibos.cs` последовательны (не `[P]`).
- Нативные ресурсы освобождаются ровно один раз в `finally`; временные файлы удаляются; рабочий каталог восстанавливается.

### Parallel Opportunities

- T001 и T002 — независимые проверки; T005 — отдельная проверка зависимостей.
- T023, T024 и T025 — разные файлы/проверки, могут выполняться параллельно после кода.
- US4 может выполняться параллельно другим исполнителем при условии последовательного изменения `Raylibos.cs`.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1: `src/testFileData.os` и `LoadFileData`.
3. **Остановиться и проверить**: `dotnet build`, `oscript src/testFileData.os` (код 0, `File data: OK`).
4. Только после этого переходить к записи/тексту, каталогам и сжатию.

### Incremental Delivery

1. US1 → чтение бинарного файла → MVP.
2. US2 → запись, экспорт в C-код, текстовые файлы → логический тест.
3. US3 → каталоги и свойства файлов → логический тест.
4. US4 → сжатие/распаковка → логический тест.
5. Polish → анализ callback ABI/памяти, проверка логирования через 012, README и финальные проверки.
6. Polish → README, пометка ручного чеклиста, финальные проверки и статус.

### Parallel Team Strategy

1. Один исполнитель ведёт `src/raylibos/Raylibos.cs` и общие UTF-8/бинарные помощники.
2. После стабилизации контракта другие могут параллельно готовить `README.md`, `specs/manual-checklist.md` и независимые проверки.

---

## Notes

- `[P]` — только задачи с разными файлами; изменение `src/raylibos/Raylibos.cs` не помечается `[P]` вместе с другой задачей по этому файлу.
- `[US1]`–`[US4]` связывают задачи со `spec.md`; Setup/Foundational/Polish меток историй не имеют.
- Все задачи открыты (`[ ]`): направление в статусе `Not Started`.
- T020–T022 — пункт «по потребности»: новые обёртки колбэков/памяти не создаются, фиксируется анализ и решение об отложенности.
- Не создавать задачи для `FileRename`/`Remove`/`Copy`/`Move`/`FileTextReplace`/`FileTextFindIndex`/`MakeDirectory`/`IsFileNameValid`/`GetDirectoryFileCount*`/`Compute*` и для методов 012.
- `oscript -check` проверяет только синтаксис; тесты должны проверять байты, round-trip, отсутствующие пути, сжатие/распаковку и восстановление рабочего каталога.
- Визуальная приёмка не требуется: все примеры 017 не открывают окно; это фиксируется в отчёте/`specs/manual-checklist.md`.
