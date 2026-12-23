---

description: "Задачи направления 012: файловая система, кодирование и automation events"

---

# Tasks: Файловая система, кодирование и automation events

**Input**: Design documents from `/specs/012-file-system-encoding-automation/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — существующий `src/testDropFiles.os` (пустой список и ручное перетаскивание), новый `src/testFileUtils.os` без окна, `dotnet build`, `oscript -check` и ручная приёмка D1 в `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; US1 уже в основном реализована; US2/US3 — низкоприоритетные задачи «по запросу».

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — публичный контракт и преобразования; `src/test*.os` — примеры; `specs/012-file-system-encoding-automation/` — артефакты Spec Kit; `README.md` — пользовательская документация; `specs/manual-checklist.md` — ручная приёмка; `resources/` — файлы для проверок.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры методов rcore (файлы, логирование, Base64, automation) в raylib-cs 6.0.0 (XML и таблица методов `Raylib-cs.dll`) и нативной raylib 5.5 (экспорты `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0`); зафиксировать в `specs/012-file-system-encoding-automation/contracts/public-api.md`, включая pointer-only формы `FileExists`/`DirectoryExists`/`Get*`, наличие `MemFree` и отсутствие automation-типов/методов и `ComputeCRC32` в биндинге.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (строки 1627–1648), `src/testDropFiles.os`, `README.md` (строки 194–208, 537) и `specs/manual-checklist.md` (D1); зафиксировать в `specs/012-file-system-encoding-automation/plan.md` реализованный drag&drop и расхождения: pointer-only биндинг, automation/CRC32 только в нативной библиотеке, `testFileUtils.os` отсутствует.
- [x] T003 По коду raylib 5.5 (`rcore.c`) зафиксировать владение: `LoadDroppedFiles` возвращает внутренние указатели, `UnloadDroppedFiles` их освобождает; `GetFileNameWithoutExt`/`GetDirectoryPath`/`GetWorkingDirectory`/`GetApplicationDirectory` используют статические буферы; `EncodeDataBase64`/`DecodeDataBase64` выделяют память через `RL_MALLOC` (освобождать `MemFree`); отразить в `plan.md` и контракте.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: хелперы UTF-8/копирования строк, решение по типу Base64 и фиксация имён, необходимые US2/US3.

- [ ] T004 Выбрать русские имена новых методов (кандидаты — `ФайлСуществует`/`FileExists`, `КаталогСуществует`/`DirectoryExists`, `КодироватьBase64`/`EncodeDataBase64` и т.п.), проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать пары в `specs/012-file-system-encoding-automation/contracts/public-api.md`.
- [ ] T005 Добавить в `src/raylibos/Raylibos.cs` приватные хелперы для pointer-методов: маршалинг пути в UTF-8 с нулевым терминатором, освобождение временного буфера в `finally`, немедленное копирование `sbyte*` в `string`; существующие методы drag&drop не переписывать без необходимости.
- [ ] T006 Подтвердить маршалинг типа `ДвоичныеДанные` (`BinaryData`) для Base64 и освобождение нативных буферов через `Raylib.MemFree`; при затруднениях зафиксировать запасной вариант `Массив` чисел (байты) в `contracts/public-api.md` и `plan.md`.

**Checkpoint**: хелперы и решение по Base64 готовы, имена зафиксированы.

---

## Phase 3: User Story 1 - Перетаскивание файлов в окно (Priority: P1)

**Goal**: существующий drag&drop сохранён и подтверждён; пустой список и повторный вызов проверяются автоматически, непустой список — вручную (D1).

**Independent Test**: `oscript src/testDropFiles.os` — пустой список не бросает исключений, повторный вызов без перетаскивания даёт пустой список, реальное перетаскивание показывает пути, окно закрывается автоматически; D1 — ручная проверка.

- [x] T007 [US1] Сохранить в `src/raylibos/Raylibos.cs` (строки 1627–1648) методы `ФайлПеретащен`/`IsFileDropped` и `ПолучитьПеретащенныеФайлы`/`GetDroppedFiles` с копированием UTF-8 путей в `Массив` и освобождением `FilePathList` в `finally`; отдельные `LoadDroppedFiles`/`UnloadDroppedFiles` не публиковать.
- [x] T008 [US1] Сохранить в `src/testDropFiles.os` проверку пустого списка до перетаскивания, вывод путей в цикле и авто-закрытие окна через 10 с.
- [x] T009 [US1] Сохранить документацию drag&drop в `README.md` (строки 194–208) и ручной сценарий D1 в `specs/manual-checklist.md`.
- [ ] T010 [US1] Дополнить `src/testDropFiles.os` проверкой повторного вызова `ПолучитьПеретащенныеФайлы` без нового перетаскивания (ожидается пустой `Массив`) и сохранением авто-закрытия; ручной сценарий перетаскивания не ломать.
- [ ] T011 [US1] Выполнить ручную проверку D1 (один файл, несколько файлов, файл с кириллицей в имени) на `src/testDropFiles.os` и зафиксировать результат в `specs/manual-checklist.md`; при отсутствии GUI или возможности перетаскивания оставить пункт открытым и указать это в отчёте.

**Checkpoint**: drag&drop сохранён и подтверждён в пределах доступного окружения; непустой список без реального перетаскивания не заявляется.

---

## Phase 4: User Story 2 - Проверка существования и разбор путей (Priority: P2)

**Goal**: по запросу доступны файловые утилиты raylib с корректным UTF-8 и без сырых указателей.

**Independent Test**: `oscript src/testFileUtils.os` без окна — существование/отсутствие файла и каталога, расширение, имя, имя без расширения, каталог, рабочий каталог и каталог приложения; код возврата 0.

- [ ] T012 [US2] Реализовать в `src/raylibos/Raylibos.cs` `FileExists` и `DirectoryExists` через UTF-8-маршалинг (хелпер T005) и возврат Булево; отсутствие файла — `Ложь`.
- [ ] T013 [US2] Реализовать в `src/raylibos/Raylibos.cs` `IsFileExtension` через `string`-перегрузку биндинга `IsFileExtension(string, string)`; регистр/формат расширения определяются raylib.
- [ ] T014 [US2] Реализовать в `src/raylibos/Raylibos.cs` `GetFileExtension`, `GetFileName`, `GetFileNameWithoutExt`, `GetDirectoryPath`: результат копируется в управляемую строку немедленно (указатель может указывать внутрь входа или на статический буфер); сырой указатель не возвращается.
- [ ] T015 [US2] Реализовать в `src/raylibos/Raylibos.cs` `GetWorkingDirectory` и `GetApplicationDirectory`; возвращаемые строки копируются немедленно.
- [ ] T016 [US2] Создать `src/testFileUtils.os` (без окна): создать временный файл и каталог, проверить `FileExists`/`DirectoryExists` для существующих и отсутствующих, `IsFileExtension` (`.wav` и без расширения), разбор `resources/test_tone.wav` (`.wav`, `test_tone.wav`, `test_tone`, `resources`), пути с разными разделителями и кириллицей, `GetWorkingDirectory`/`GetApplicationDirectory`; удалить временные файлы; вывести итог `File utils: OK`.
- [ ] T017 [P] [US2] Обновить `README.md` разделом о файловых утилитах: пары имён, пример, пометка «по запросу», UTF-8 и копирование строк, ограничения (пути без расширения/каталога, pointer-only биндинг).

**Checkpoint**: файловые утилиты работают и проверены без окна; история готова независимо от логирования и Base64.

---

## Phase 5: User Story 3 - Логирование и Base64-кодирование (Priority: P3)

**Goal**: по запросу доступны управление порогом логирования, запись сообщения и Base64-кодирование/декодирование без утечек.

**Independent Test**: `oscript src/testFileUtils.os` без окна — `SetTraceLogLevel`/`TraceLog` без исключений, Base64 `[0, 1, 2, 255]` → `AAEC/w==` → исходные байты, пустой вход; код возврата 0.

- [ ] T018 [US3] Реализовать в `src/raylibos/Raylibos.cs` `SetTraceLogLevel` (число → `TraceLogLevel`) и `TraceLog` (число + строка, использовать `string`-перегрузку); `SetTraceLogCallback` не оборачивать (017).
- [ ] T019 [US3] Реализовать в `src/raylibos/Raylibos.cs` `EncodeDataBase64` (`ДвоичныеДанные` → строка) и `DecodeDataBase64` (строка → `ДвоичныеДанные`) с копированием результата и освобождением нативной памяти через `Raylib.MemFree` в `finally`; пустой/некорректный вход не валидируется, падение не допускается.
- [ ] T020 [US3] Расширить `src/testFileUtils.os` проверками `SetTraceLogLevel`/`TraceLog` (вызовы без исключений), Base64-раундтрипа для `[0, 1, 2, 255]` и пустых данных; вывести итог `File utils: OK`.
- [ ] T021 [P] [US3] Обновить `README.md` разделами о логировании и Base64: пары имён, пример, коды уровней, владение памятью, ограничения некорректного Base64 и пустого входа, ссылка на 017 для колбэка логирования.

**Checkpoint**: логирование и Base64 работают и проверены без окна; автоматизация и CRC32 не обёрнуты.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: ручная приёмка, сборка, регрессии и статус.

- [ ] T022 [P] Дополнить `specs/manual-checklist.md` сценарием запуска `src/testFileUtils.os` (ожидаемый вывод `File utils: OK`) и при необходимости уточнить D1 (повторный запуск, несколько файлов, кириллица).
- [ ] T023 [P] Проверить отсутствие дублей `[ContextMethod]`, отсутствие обёрток automation events и `ComputeCRC32`, сохранность `ФайлПеретащен`/`ПолучитьПеретащенныеФайлы` и регрессий `src/testDropFiles.os`, `src/test.os`.
- [ ] T024 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testDropFiles.os`, `src/testFileUtils.os`; зафиксировать коды возврата.
- [ ] T025 Запустить `oscript src/testFileUtils.os` (без окна) и `oscript src/testDropFiles.os` (при наличии GUI); зафиксировать результат; при отсутствии GUI/возможности перетаскивания явно указать, что D1 не проверялся.
- [ ] T026 Отметить выполненные задачи `[x]` (только подтверждённые кодом/тестом/запуском), актуализировать `Current Implementation State` в `specs/012-file-system-encoding-automation/plan.md` и `Status` в `specs/012-file-system-encoding-automation/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004–T006 блокируют T012–T021; US1 от них не зависит (уже реализована).
- **User Stories (Phase 3–5)**: US1 независима; US2 и US3 после Foundational и независимы друг от друга (US3 расширяет тот же `src/testFileUtils.os`, что создаёт US2); общий файл `src/raylibos/Raylibos.cs` требует последовательной реализации.
- **Polish (Phase 6)**: после выбранных историй; T026 — последней.

### User Story Dependencies

- **US1 (P1)**: независима; T010–T011 не зависят от US2/US3.
- **US2 (P2)**: после T004–T006; T016 зависит от T012–T015; не зависит от US3.
- **US3 (P3)**: после T004–T006; T020 зависит от T018–T019 и созданного в US2 `src/testFileUtils.os` (если US2 не реализована, файл создаётся в T020); не зависит от US1.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем пример и документация.
- T017 и T021 помечены `[P]`: разные файлы (`README.md` и пример), но между историями выполняются последовательно, так как редактируют один `README.md`.
- T016 зависит от T012–T015; T020 — от T018–T019; T022–T023 — параллельно после реализации.

### Parallel Opportunities

- T010 (тест drag&drop) и T011 (ручная проверка) — после T008; ручная проверка не блокирует код.
- T016 и T017 — после T012–T015.
- T020 и T021 — после T018–T019.
- T022 и T023 — параллельно; T024–T026 — последовательно.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. US1 уже реализована: сохранить поведение, добавить T010 и выполнить T011 (D1).
2. Остановиться и убедиться, что drag&drop не сломан; остальное — по запросу.

### Incremental Delivery

1. US1 → drag&drop и документация.
2. US2 → файловые утилиты и `src/testFileUtils.os`.
3. US3 → логирование и Base64 в том же примере.
4. Polish → чеклист, сборка, регрессии, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- `ФайлПеретащен`/`ПолучитьПеретащенныеФайлы` не переименовываются; `GetDroppedFiles` продолжает освобождать `FilePathList` в `finally`.
- `FileExists`/`DirectoryExists`/`Get*` в биндинге — pointer-only; пути маршалятся в UTF-8, строки копируются немедленно. `IsFileExtension` использует `string`-перегрузку.
- Base64-буферы освобождаются через `MemFree`, а не `Marshal.FreeHGlobal`; копирование — до освобождения.
- Automation events и `ComputeCRC32` отсутствуют в биндинге (хотя часть символов есть в нативной raylib 5.5); задачи для них не создаются, они перечислены в `plan.md` и контракте как вне объёма.
- `SetTraceLogCallback` и бинарные файловые API — [017-low-level-io-callbacks](../017-low-level-io-callbacks/spec.md); скриншоты — [002-timing-cursor-misc](../002-timing-cursor-misc/spec.md).
- Ручные пункты `manual-checklist.md` (D1) отмечаются только после реального перетаскивания; `-check` и сборка не заменяют эту проверку.
