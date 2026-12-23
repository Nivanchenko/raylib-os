---

description: "Задачи направления 007: текстуры, NPatch и Color"

---

# Tasks: Текстуры, NPatch и Color

**Input**: Design documents from `/specs/007-texture-color/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os`, `dotnet build`, `oscript -check` и ручная визуальная приёмка по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; каждая история независимо проверяема после фундаментальной фазы.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/` — исходники и примеры, `src/raylibos/Raylibos.cs` — публичный контракт, `specs/007-texture-color/` — артефакты Spec Kit, `README.md` — пользовательская документация, `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры методов текстур и Color в raylib-cs 6.0.0 (XML и рефлексия), включая возврат `Texture2D` у `LoadTextureCubemap`, `ref Texture2D` у `GenTextureMipmaps`, `void*` у `UpdateTexture`, `ref`/`out` у `Color*`; отсутствие `ColorIsEqual`/`ColorLerp` зафиксировать в `specs/007-texture-color/contracts/public-api.md`.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (текстуры — 1422–1469, render texture — 707–753, цвет — 66–83) и примеров `src/testColorUtils.os`, `src/testRenderTexture.os`, `src/testTexture*.os`; зафиксировать в `specs/007-texture-color/plan.md`, что `IsRenderTextureReady`/`LoadRenderTexture`/`UnloadRenderTexture` уже реализованы, а `IsTextureReady`, `SetTextureFilter`, `SetTextureWrap` отсутствуют.
- [x] T003 Зафиксировать в `specs/007-texture-color/contracts/public-api.md` решения по типам результатов: `ColorNormalize`/`ColorToHSV` возвращают массивы чисел, `ColorToInt`/`GetColor` работают с беззнаковым 0..4294967295, `GenTextureMipmaps` возвращает обновлённую текстуру, `UpdateTexture` принимает `ДвоичныеДанные`, `NPatchInfo` создаётся helper-конструктором.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: хелперы преобразований и фиксация имён.

- [ ] T004 Добавить в `src/raylibos/Raylibos.cs` приватные хелперы для новых Color-утилит: чтение `IValue`-массива из 3/4 чисел и сборка `Vector4`, приведение беззнакового 32-битного цвета; при необходимости — общий `DllImport`-хелпер проверки валидности.
- [ ] T005 Выбрать русские имена новых методов и helper-конструктора `NPatchInfo`, проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать выбранные пары в `specs/007-texture-color/contracts/public-api.md`.

**Checkpoint**: хелперы готовы, имена зафиксированы — можно реализовывать истории.

---

## Phase 3: User Story 1 - Утилиты цвета (Priority: P1)

**Goal**: доступны все Color-утилиты из контракта; существующие `Fade`/`ColorAlpha` сохранены; преобразования проверены логически без окна.

**Independent Test**: `oscript src/testColorMath.os` — без окна, без исключений, точные и допусковые проверки; `oscript src/testColorUtils.os` — визуальное демо с авто-закрытием.

- [x] T006 [US1] Сохранить существующие `НовыйЦвет`/`NewColor`, `ЦветСПрозрачностью`/`Fade`, `АльфаЦвета`/`ColorAlpha` в `src/raylibos/Raylibos.cs` и демо `src/testColorUtils.os` без изменения поведения.
- [ ] T007 [US1] Реализовать `ColorToInt` и `GetColor` в `src/raylibos/Raylibos.cs`: упаковка `0xRRGGBBAA`, беззнаковый диапазон 0..4294967295, проверка диапазона в `GetColor`; точный обратный цикл.
- [ ] T008 [US1] Реализовать `ColorNormalize` (массив `[r, g, b, a]` 0..1) и `ColorFromNormalized` (приём массива из четырёх чисел) в `src/raylibos/Raylibos.cs`.
- [ ] T009 [US1] Реализовать `ColorToHSV` (массив `[h, s, v]`, hue в градусах) и `ColorFromHSV` (три дробных аргумента) в `src/raylibos/Raylibos.cs`; для чёрного цвета зафиксировать поведение hue = NaN.
- [ ] T010 [US1] Реализовать `ColorTint`, `ColorBrightness`, `ColorContrast`, `ColorAlphaBlend` в `src/raylibos/Raylibos.cs` с возвратом нового `Color`; порядок аргументов `ColorAlphaBlend(dst, src, tint)` сохраняется.
- [ ] T011 [P] [US1] Создать `src/testColorMath.os`: без окна проверить `GetColor(ColorToInt(color))`, цикл нормализации, цикл HSV с допуском, `ColorTint` белым/чёрным, ограничение коэффициентов brightness/contrast, крайние случаи `ColorAlphaBlend` (alpha 0 и 255).
- [ ] T012 [P] [US1] Расширить `src/testColorUtils.os`: сохранить анимацию прозрачности через `Fade`/`ColorAlpha` и добавить визуальное применение новых утилит (`ColorTint`, `ColorBrightness`, `ColorContrast`, `ColorAlphaBlend`, `ColorFromHSV`, `GetColor`); окно закрывается через ~3 с.
- [ ] T013 [P] [US1] Обновить `README.md` разделом «Утилиты цвета»: пары имён, примеры, типы результатов (массивы), диапазоны и округление, обновить описание `src/testColorUtils.os` и добавить `src/testColorMath.os` в список тестов.

**Checkpoint**: Color-утилиты реализованы и проверены без окна; демо обновлено; история независима от текстур.

---

## Phase 4: User Story 2 - Готовность, настройка и обновление текстуры (Priority: P2)

**Goal**: доступны проверка готовности текстуры, фильтр, обёртка, мипмапы, загрузка кубокарты и обновление пикселей; существующие текстуры и render texture сохранены.

**Independent Test**: `oscript src/testTextureSettings.os` и `oscript src/testTextureUpload.os` — окна открываются, сценарии выполняются, ресурсы выгружаются, окна закрываются автоматически; визуальная проверка по `manual-checklist.md`.

- [x] T014 [US2] Сохранить существующие обёртки текстур и render texture (`ЗагрузитьТекстуру`/`LoadTexture`, `НарисоватьТекстуру*`, `ВыгрузитьТекстуру`/`UnloadTexture`, `ТекстураШирина`/`Высота`, `ЗагрузитьТекстуруРендера`/`LoadRenderTexture`, `ТекстураРендераГотова`/`IsRenderTextureReady`, `ЦветоваяТекстураРендера`, `ВыгрузитьТекстуруРендера`/`UnloadRenderTexture`, `Начать/ЗакончитьРисованиеВТекстуру`) в `src/raylibos/Raylibos.cs`; проверка — `src/testRenderTexture.os`, `src/testTexture.os`.
- [ ] T015 [US2] Реализовать `IsTextureReady` в `src/raylibos/Raylibos.cs` с fallback на нативную `IsTextureValid` через `DllImport` (по образцу `IsRenderTextureReady`), не меняя существующую `ТекстураРендераГотова`.
- [ ] T016 [US2] Реализовать `SetTextureFilter` и `SetTextureWrap` в `src/raylibos/Raylibos.cs`: приём целочисленных кодов и приведение к `TextureFilter`/`TextureWrap`; коды 0..5 и 0..3 зафиксированы в `contracts/public-api.md`.
- [ ] T017 [US2] Реализовать `GenTextureMipmaps` в `src/raylibos/Raylibos.cs`: вызвать `ref`-перегрузку для локальной копии и вернуть обновлённую `Texture2D`; задокументировать необходимость присваивания результата.
- [ ] T018 [US2] Реализовать `LoadTextureCubemap` в `src/raylibos/Raylibos.cs`: `Image` + целочисленная раскладка → `Texture2D`; проверить отображение кодов `CubemapLayout`, задокументировать требования к размерам изображения и выгрузку через `ВыгрузитьТекстуру`.
- [ ] T019 [US2] Реализовать `UpdateTexture` в `src/raylibos/Raylibos.cs`: приём `Texture2D` и `ДвоичныеДанные`, пиннинг/копирование байт на время вызова `UpdateTexture(Texture2D, void*)`; сырой указатель не возвращается, длина буфера не проверяется (документируется как ответственность вызывающего).
- [ ] T020 [P] [US2] Создать `src/testTextureSettings.os`: после создания окна сгенерировать текстуру, проверить `IsTextureReady`, применить `SetTextureFilter` и `SetTextureWrap`, вызвать `GenTextureMipmaps` с присваиванием результата, загрузить кубокарту из сгенерированного изображения 64×384 (раскладка 1), отрисовать, выгрузить текстуру и кубокарту, закрыть окно автоматически.
- [ ] T021 [P] [US2] Создать `src/testTextureUpload.os`: после создания окна получить текстуру 4×4 из существующего генератора изображений, сформировать `ДвоичныеДанные` из 64 байт RGBA (16 пикселей), вызвать `UpdateTexture`, отрисовать текстуру в увеличенном виде и закрыть окно автоматически; выгрузить текстуру один раз.
- [ ] T022 [P] [US2] Обновить `README.md` разделами о готовности, фильтрах, обёртке, мипмапах, кубокартах и `UpdateTexture`: пары имён, таблицы кодов, примеры, требования к буферу, владение ресурсами; добавить `src/testTextureSettings.os` и `src/testTextureUpload.os` в список тестов.

**Checkpoint**: текстуру можно проверить, настроить, обновить и загрузить как кубокарту; render texture не затронута.

---

## Phase 5: User Story 3 - NPatch и векторная отрисовка текстуры (Priority: P3)

**Goal**: доступны конструктор `NPatchInfo`, `DrawTextureV` и `DrawTextureNPatch`; визуально проверены.

**Independent Test**: `oscript src/testNPatch.os` — окно открывается, NPatch и `DrawTextureV` отрисовываются, текстура выгружается, окно закрывается автоматически.

- [ ] T023 [US3] Добавить в `src/raylibos/Raylibos.cs` helper-конструктор `NPatchInfo` (`NewNPatchInfo`): `Rectangle source`, `int left/top/right/bottom`, `int layout` (0/1/2) → `IValue` через `COMWrapperContext.Create`.
- [ ] T024 [US3] Реализовать `DrawTextureV` и `DrawTextureNPatch` в `src/raylibos/Raylibos.cs`; для `DrawTextureNPatch` маршалить `NPatchInfo` из `IValue`, передавать прямоугольник назначения, origin, поворот и tint.
- [ ] T025 [P] [US3] Создать `src/testNPatch.os`: сгенерировать текстуру, создать `NPatchInfo` с границами, нарисовать масштабированную рамку с поворотом и tint, а также `DrawTextureV`; выгрузить текстуру и закрыть окно автоматически.
- [ ] T026 [P] [US3] Обновить `README.md` разделом о NPatch: пары имён, helper-конструктор, коды раскладок, границы в пикселях, ограничения; добавить `src/testNPatch.os` в список тестов.

**Checkpoint**: NPatch и `DrawTextureV` работают; история независима от настроек текстур и Color-утилит.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: документация приёмки, сборка, регрессии и статус.

- [ ] T027 [P] Дополнить `specs/manual-checklist.md` сценариями визуальной проверки `src/testColorUtils.os` (новые утилиты), `src/testTextureSettings.os`, `src/testTextureUpload.os` и `src/testNPatch.os` (ожидаемая картинка, авто-закрытие, действия наблюдателя).
- [ ] T028 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testColorMath.os`, `src/testColorUtils.os`, `src/testTextureSettings.os`, `src/testTextureUpload.os`, `src/testNPatch.os`, `src/testRenderTexture.os`, `src/testTexture.os`, `src/testTexturePro.os`, `src/testTextureGen.os`; зафиксировать коды возврата.
- [ ] T029 При наличии графического окружения запустить `src/testColorMath.os` (без окна), `src/testColorUtils.os`, `src/testTextureSettings.os`, `src/testTextureUpload.os`, `src/testNPatch.os`, `src/testRenderTexture.os`; при отсутствии GUI явно указать, что визуальная проверка не выполнялась.
- [ ] T030 Проверить отсутствие дублей `[ContextMethod]` в `src/raylibos/Raylibos.cs`, регрессий существующих примеров, соблюдение правил выгрузки (кубокарта — `ВыгрузитьТекстуру`, render texture — `ВыгрузитьТекстуруРендера` без отдельной выгрузки цветовой текстуры, `UpdateTexture` не меняет владельца) и актуальность `plan.md`.
- [ ] T031 Отметить выполненные задачи `[x]`, актуализировать `Current Implementation State` в `specs/007-texture-color/plan.md` и `Status` в `specs/007-texture-color/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004 блокирует T007–T010; T005 блокирует задачи реализации и документации с новыми именами (T007–T013, T015–T026).
- **User Stories (Phase 3–5)**: после Foundational; истории независимы, но задачи реализации пишут в один файл `src/raylibos/Raylibos.cs`, поэтому выполняются последовательно P1 → P2 → P3.
- **Polish (Phase 6)**: после завершения выбранных историй; T031 — последней.

### User Story Dependencies

- **US1 (P1)**: после T004, T005; не зависит от US2/US3.
- **US2 (P2)**: после T005; не зависит от US1/US3, кроме общего файла `src/raylibos/Raylibos.cs`; использует существующие генераторы изображений.
- **US3 (P3)**: после T005; использует helper-конструктор и существующие `Texture2D`; не зависит от US1/US2.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем примеры и документация.
- T011–T013, T020–T022, T025–T026 помечены `[P]`: разные файлы и отсутствие взаимных зависимостей после завершения методов.
- T007–T010, T015–T019, T023–T024 последовательны: изменение одного файла `src/raylibos/Raylibos.cs`.

### Parallel Opportunities

- T011, T012, T013 — после T010.
- T020, T021, T022 — после T019.
- T025 и T026 — после T024.
- T027 — параллельно с T028–T030.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T005).
2. Реализовать Color-утилиты (T007–T013).
3. Остановиться и проверить `oscript src/testColorMath.os`; это самостоятельный прирост: все преобразования цвета доступны без окна.

### Incremental Delivery

1. US1 → Color-утилиты и `testColorMath.os`.
2. US2 → готовность/фильтры/мипмапы/кубокарта/`UpdateTexture`, `testTextureSettings.os` и `testTextureUpload.os`.
3. US3 → NPatch, `DrawTextureV` и `testNPatch.os`.
4. Polish → сборка, регрессии, чеклист, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- Русские имена новых методов и helper-конструктора до реализации не зафиксированы; после выбора они вносятся в `contracts/public-api.md` и `README.md`.
- `IsTextureReady` должен иметь fallback на нативную `IsTextureValid`, как существующие проверки готовности; иначе возможен `EntryPointNotFoundException` на поставляемой raylib 5.5.
- `GenTextureMipmaps` возвращает обновлённую текстуру — в примере и документации показывать присваивание результата.
- `UpdateTexture` принимает `ДвоичныеДанные`; длина буфера должна соответствовать размерам и формату текстуры (для RGBA — `ширина × высота × 4`), raylib её не проверяет. `UpdateTextureRec` и расширенные пиксельные буферы — в `015-advanced-image-pixel-buffers`.
- Коды `TextureFilter` (0..5), `TextureWrap` (0..3), `CubemapLayout` (0..5, panorama не реализована) и `NPatchLayout` (0..2) фиксируются в контракте и README.
- `ColorIsEqual`, `ColorLerp` отсутствуют в raylib-cs 6.0.0, задачами не являются.
- Визуальные пункты `manual-checklist.md` отмечаются только после реального запуска; `oscript -check` и сборка не заменяют визуальную проверку.
