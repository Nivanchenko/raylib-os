---

description: "Задачи направления 008: шрифты, текст и строковые утилиты"

---

# Tasks: Шрифты, текст и строковые утилиты

**Input**: Design documents from `/specs/008-fonts-text/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os`, `dotnet build`, `oscript -check` и ручная визуальная приёмка по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; каждая история независимо проверяема после фундаментальной фазы.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/` — исходники и примеры, `src/raylibos/Raylibos.cs` — публичный контракт, `resources/fonts/` — тестовый TTF, `specs/008-fonts-text/` — артефакты Spec Kit, `README.md` — пользовательская документация, `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры методов rtext в raylib-cs 6.0.0 (XML и рефлексия), включая управляемую перегрузку `LoadFontEx(string, int, int[], int)`, `TextSubtext`/`TextReplace`/`TextSplit`/`TextToInteger`, `MemFree` и отсутствие `TextToFloat`; небезопасную невариативную `TextFormat` зафиксировать вне объёма в `specs/008-fonts-text/contracts/public-api.md`.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (текст — 430–440, `DrawFPS` — 1410–1414), `src/testMeasureText.os`, `src/test.os`, `src/testRectPro.os`, `README.md` и `resources/`; зафиксировать в `specs/008-fonts-text/plan.md` отсутствие TTF, `src/testFonts.os` и типа `Font`.
- [x] T003 Зафиксировать в `specs/008-fonts-text/contracts/public-api.md` контракт владения шрифтами (стандартный не выгружается, пользовательский — ровно один раз), преобразование кодпоинтов `LoadFontEx`, освобождение памяти `TextReplace` через `MemFree`, ограничения `TextSplit` и требование TTF-ассета с лицензией.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: тип `Font` в обёртке и фиксация имён.

- [ ] T004 Добавить в `src/raylibos/Raylibos.cs` приватный хелпер `IValueToFont` (по образцу `IValueToTexture2D`) и убедиться, что `Font` корректно маршалится через `COMWrapperContext.Create`/`MarshalIValue`.
- [ ] T005 Выбрать русские имена новых методов и типа `Font`, проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать выбранные пары в `specs/008-fonts-text/contracts/public-api.md`.

**Checkpoint**: тип `Font` доступен обёрткам, имена зафиксированы — можно реализовывать истории.

---

## Phase 3: User Story 1 - Расширенное измерение и рисование текста стандартным шрифтом (Priority: P1)

**Goal**: доступны `GetFontDefault`, `MeasureTextEx`, `SetTextLineSpacing`, `DrawTextEx`, `DrawTextPro`; существующие `DrawText`, `MeasureText`, `DrawFPS` сохранены; TTF не требуется.

**Independent Test**: расширенный `oscript src/testMeasureText.os` — окно открывается, проверки измерения/интервала и отрисовки проходят, окно закрывается через ~2 с; стандартный шрифт не выгружается.

- [x] T006 [US1] Сохранить существующие `НарисоватьТекст`/`DrawText`, `ИзмеритьТекст`/`MeasureText` и `ПоказатьFPS`/`DrawFPS` в `src/raylibos/Raylibos.cs`; базовые проверки — `src/testMeasureText.os`, `src/test.os`, `src/testRectPro.os`.
- [ ] T007 [US1] Реализовать `GetFontDefault` в `src/raylibos/Raylibos.cs`: возврат общего стандартного шрифта через `COMWrapperContext.Create`; задокументировать, что его нельзя выгружать.
- [ ] T008 [US1] Реализовать `MeasureTextEx` (возврат `Vector2`) и `SetTextLineSpacing` в `src/raylibos/Raylibos.cs`; размеры и интервалы — дробные, число строк — по правилам raylib.
- [ ] T009 [US1] Реализовать `DrawTextEx` и `DrawTextPro` в `src/raylibos/Raylibos.cs` с управляемыми строковыми перегрузками; позиция/origin — `Vector2`, поворот — в градусах.
- [ ] T010 [P] [US1] Расширить `src/testMeasureText.os`: сохранить проверки `MeasureText` и центрирование; добавить `GetFontDefault`, проверку `MeasureTextEx` (пустая и непустая строка), влияние `SetTextLineSpacing` на многострочный текст, отрисовку `DrawTextEx` и `DrawTextPro`; окно закрывается через ~2 с, стандартный шрифт не выгружается.
- [ ] T011 [P] [US1] Обновить `README.md` разделами о тексте и стандартном шрифте: пары имён, примеры `MeasureTextEx`/`DrawTextEx`/`DrawTextPro`/`SetTextLineSpacing`, запрет выгрузки стандартного шрифта, обновить описание `src/testMeasureText.os`.

**Checkpoint**: стандартный шрифт и расширенное измерение/рисование работают без ассетов; история независима от загрузки TTF.

---

## Phase 4: User Story 2 - Загрузка и освобождение пользовательского шрифта (Priority: P2)

**Goal**: доступны `LoadFont`, `LoadFontEx`, `IsFontReady`, `UnloadFont`; TTF загружается, проверяется, используется для рисования/измерения и выгружается ровно один раз.

**Independent Test**: `oscript src/testFonts.os` — окно открывается, TTF загружается, `IsFontReady` = Истина, текст рисуется и измеряется, шрифт выгружается, окно закрывается автоматически.

- [ ] T012 [US2] Добавить в `src/raylibos/Raylibos.cs` `DllImport`-fallback на нативную `IsFontValid` и реализовать `IsFontReady` по образцу `IsRenderTextureReady`/`IsImageReady`.
- [ ] T013 [US2] Реализовать `LoadFont` и `LoadFontEx` в `src/raylibos/Raylibos.cs` через управляемые перегрузки; для `LoadFontEx` принять `Неопределено` (набор по умолчанию) или `Массив` целых кодпоинтов, число кодпоинтов — по массиву/счётчику; возвращать новый `Font`.
- [ ] T014 [US2] Реализовать `UnloadFont` в `src/raylibos/Raylibos.cs`: для пользовательского шрифта — выгрузка ровно один раз; для стандартного (`GetFontDefault`) — безопасный no-op (распознать стандартный шрифт и не вызывать нативный `UnloadFont`); в контракте и примере явно разделить эти случаи.
- [ ] T015 Добавить в `resources/fonts/` тестовый TTF с явной лицензией и источником (например, Roboto, Apache 2.0, или DejaVu Sans, Bitstream Vera); зафиксировать лицензию в `README.md` и рядом с ассетом.
- [ ] T016 [P] [US2] Создать `src/testFonts.os`: после `ИнициализацияОкна` загрузить TTF из `resources/fonts/` через `LoadFont` и `LoadFontEx` (явный набор ASCII-кодпоинтов), проверить `IsFontReady`, нарисовать и измерить текст, проверить защиту стандартного шрифта (вызов `UnloadFont` для `GetFontDefault` не ломает последующую отрисовку), выгрузить пользовательский шрифт один раз, закрыть окно автоматически; при отсутствии TTF тест завершается с понятной ошибкой, не маскируя непроверенную загрузку.
- [ ] T017 [P] [US2] Обновить `README.md` разделом о пользовательских шрифтах: пары имён, пример загрузки/выгрузки, `LoadFontEx` с кодпоинтами, лицензия и источник TTF, запрет выгрузки стандартного шрифта, добавить `src/testFonts.os` в список тестов.

**Checkpoint**: пользовательский шрифт загружается, проверяется, используется и освобождается; стандартный шрифт не затронут.

---

## Phase 5: User Story 3 - Строковые утилиты (Priority: P3)

**Goal**: доступны `TextSubtext`, `TextReplace`, `TextSplit`, `TextToInteger`; результаты копируются из буферов raylib, временная память освобождается.

**Independent Test**: `oscript src/testTextUtils.os` — без окна, без исключений; типовые и граничные случаи проверены.

- [ ] T018 [US3] Реализовать `TextSubtext` (немедленное копирование из статического буфера; позиция/длина в байтах) и `TextToInteger` в `src/raylibos/Raylibos.cs`.
- [ ] T019 [US3] Реализовать `TextReplace` в `src/raylibos/Raylibos.cs`: копировать результат в управляемую строку и освобождать нативную память через `MemFree` в `finally`; при `NULL` возвращать пустую строку.
- [ ] T020 [US3] Реализовать `TextSplit` в `src/raylibos/Raylibos.cs`: односимвольный ASCII-разделитель, копирование `count` строк в `Массив`, возврат пустого массива при нулевом счётчике; задокументировать ограничения буферов raylib.
- [ ] T021 [P] [US3] Создать `src/testTextUtils.os`: без окна проверить `TextSubtext` (обычный случай, позиция за концом, границы), `TextReplace` (множественная замена, пустой поиск, повторные вызовы), `TextSplit` (разделитель, отсутствие разделителя, пустая строка), `TextToInteger` (знак, нечисловой хвост, пустая строка).
- [ ] T022 [P] [US3] Обновить `README.md` разделом о строковых утилитах: пары имён, примеры, байтовые позиции и ограничения `TextSplit`, `TextFormat`/`TextToFloat` вне объёма, добавить `src/testTextUtils.os` в список тестов.

**Checkpoint**: строковые утилиты работают без окна; утечки памяти и перезапись статических буферов исключены.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: документация приёмки, сборка, регрессии и статус.

- [ ] T023 [P] Дополнить `specs/manual-checklist.md` сценариями визуальной проверки `src/testMeasureText.os` (расширенный) и `src/testFonts.os` (TTF): ожидаемая надпись, поворот, интервал, авто-закрытие.
- [ ] T024 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testMeasureText.os`, `src/testFonts.os`, `src/testTextUtils.os`, `src/test.os`, `src/testRectPro.os`; зафиксировать коды возврата.
- [ ] T025 При наличии графического окружения запустить `src/testTextUtils.os` (без окна), `src/testMeasureText.os`, `src/testFonts.os`, `src/test.os`, `src/testRectPro.os`; при отсутствии GUI явно указать, что визуальная проверка не выполнялась.
- [ ] T026 Проверить отсутствие дублей `[ContextMethod]` в `src/raylibos/Raylibos.cs`, регрессий существующих примеров, корректность владения (стандартный шрифт не выгружается; пользовательский — один раз; память `TextReplace` освобождается) и актуальность `plan.md`.
- [ ] T027 Отметить выполненные задачи `[x]`, актуализировать `Current Implementation State` в `specs/008-fonts-text/plan.md` и `Status` в `specs/008-fonts-text/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004 блокирует T007–T009, T012–T014; T005 блокирует все задачи реализации и документации с именами (T007–T022).
- **User Stories (Phase 3–5)**: после Foundational; US1 не требует TTF и может выполняться первой; US2 использует тип `Font` из US1 и TTF-ассет; US3 независима от шрифтов и окна.
- **Polish (Phase 6)**: после завершения выбранных историй; T027 — последней.

### User Story Dependencies

- **US1 (P1)**: после T004, T005; не зависит от US2/US3.
- **US2 (P2)**: после T004, T005 и T015 (TTF); интегрируется с US1 для отрисовки/измерения; может тестироваться отдельно загрузкой/готовностью/выгрузкой.
- **US3 (P3)**: после T005; не зависит от US1/US2 и окна.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем примеры и документация.
- T010–T011, T016–T017, T021–T022 помечены `[P]`: разные файлы и отсутствие взаимных зависимостей после завершения методов.
- T007–T009, T012–T014, T018–T020 последовательны: изменение одного файла `src/raylibos/Raylibos.cs`.

### Parallel Opportunities

- T010 и T011 — после T009.
- T015 (ассет) можно готовить параллельно с T012–T014; T016 и T017 — после T014 и T015.
- T021 и T022 — после T020.
- T023 — параллельно с T024–T026.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T005).
2. Реализовать US1 (T007–T011).
3. Остановиться и проверить `oscript src/testMeasureText.os`; это самостоятельный прирост: измерение и рисование текста с `Font` без внешних ассетов.

### Incremental Delivery

1. US1 → стандартный шрифт, измерение и отрисовка.
2. US2 → TTF-ассет, загрузка/выгрузка пользовательского шрифта, `src/testFonts.os`.
3. US3 → строковые утилиты и `src/testTextUtils.os`.
4. Polish → сборка, регрессии, чеклист, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- Русские имена новых методов и типа `Font` до реализации не зафиксированы; после выбора они вносятся в `contracts/public-api.md` и `README.md`.
- Стандартный шрифт (`GetFontDefault`) не выгружается; `UnloadFont` для него — безопасный no-op (защита проверяется в `src/testFonts.os`); пользовательский — ровно один раз; неудачная загрузка не выгружается.
- `LoadFontEx` использует управляемую перегрузку с `int[]`; `Неопределено` означает набор кодпоинтов по умолчанию.
- `TextReplace` освобождает память через `MemFree`; `TextSubtext`/`TextSplit` копируются из статических буферов немедленно; позиции и разделители — байтовые, не Unicode.
- `TextFormat` и `TextToFloat` задачами не являются: первая небезопасна без вариативных аргументов в raylib-cs 6.0.0, вторая отсутствует в биндинге.
- Без TTF-ассета задачи T013/T016 не закрываются; тест не должен маскировать отсутствие файла.
- Визуальные пункты `manual-checklist.md` отмечаются только после реального запуска; `oscript -check` и сборка не заменяют визуальную проверку.
