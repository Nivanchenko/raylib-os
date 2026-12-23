---

description: "Задачи направления 009: 3D-примитивы и рисование моделей"

---

# Tasks: 3D-примитивы и рисование моделей

**Input**: Design documents from `/specs/009-3d-primitives/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os`, `dotnet build`, `oscript -check` и ручная визуальная приёмка по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; каждая история независимо проверяема после фундаментальной фазы.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/` — исходники и примеры, `src/raylibos/Raylibos.cs` — публичный контракт, `specs/009-3d-primitives/` — артефакты Spec Kit, `resources/` — существующие модели и текстуры, `README.md` — пользовательская документация, `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры 24 C-функций rmodels в raylib-cs 6.0.0 (XML и рефлексия), включая `DrawTriangleStrip3D(Vector3[])`, `DrawRay(Ray, Color)`, `DrawBillboard*(Camera3D, ...)` и отсутствие `NewRay`; зафиксировать в `specs/009-3d-primitives/contracts/public-api.md`.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (строки 886–979), `src/test3d.os`, `src/test3dPrimitives.os`, `src/testModelTexture.os`, `src/testCollisions3D.os` и `README.md`; зафиксировать в `specs/009-3d-primitives/plan.md` реализованные методы и отсутствие `src/test3dModelDraw.os`/`src/test3dCylinders.os`.
- [x] T003 Зафиксировать в `specs/009-3d-primitives/contracts/public-api.md` решения: `Ray` берётся из `ЛучИзЭкрана` и передаётся через новый `IValueToRay` (`NewRay` не вводится); массив `Vector3` копируется; модель и текстура принадлежат вызывающему; новые ассеты не нужны.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: хелперы `Ray` и массива `Vector3`, фиксация имён.

- [ ] T004 Добавить в `src/raylibos/Raylibos.cs` приватный хелпер `IValueToRay` и хелпер чтения массива `Vector3` из `IValue` (по образцу `DrawLineStrip`/`DrawTriangleFan`) для `DrawRay` и `DrawTriangleStrip3D`.
- [ ] T005 Выбрать русские имена новых методов, проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать выбранные пары в `specs/009-3d-primitives/contracts/public-api.md`.

**Checkpoint**: хелперы готовы, имена зафиксированы — можно реализовывать истории.

---

## Phase 3: User Story 1 - Базовые 3D-примитивы и луч (Priority: P1)

**Goal**: доступны точка, окружность, треугольники, `*V`-куб, сферы с сегментами, плоскость и луч; существующие примитивы сохранены.

**Independent Test**: расширенный `oscript src/test3dPrimitives.os` — окно открывается, все примитивы и луч отрисованы, окно закрывается через ~2 с.

- [x] T006 [US1] Сохранить существующие `НарисоватьЛинию3D`/`DrawLine3D`, `НарисоватьСферу`/`DrawSphere`, `НарисоватьКуб`/`DrawCube`, `НарисоватьКубЛиния`/`DrawCubeWires`, `НарисоватьСетку`/`DrawGrid`, `НарисоватьОграничивающийБокс`/`DrawBoundingBox` и `НарисоватьМодель`/`DrawModel` в `src/raylibos/Raylibos.cs`; базовые примеры — `src/test3d.os`, `src/test3dPrimitives.os`, `src/testModelTexture.os`.
- [ ] T007 [US1] Реализовать `DrawPoint3D`, `DrawCircle3D`, `DrawTriangle3D`, `DrawTriangleStrip3D` в `src/raylibos/Raylibos.cs`; для `DrawTriangleStrip3D` использовать хелпер массива `Vector3` (T004), короткий массив — no-op.
- [ ] T008 [US1] Реализовать `DrawCubeV`, `DrawCubeWiresV`, `DrawSphereEx`, `DrawSphereWires` в `src/raylibos/Raylibos.cs` с парами имён из контракта.
- [ ] T009 [US1] Реализовать `DrawPlane` (`Vector3 center`, `Vector2 size`, `Color`) и `DrawRay` (через `IValueToRay`; луч из `ЛучИзЭкрана`) в `src/raylibos/Raylibos.cs`.
- [ ] T010 [P] [US1] Расширить `src/test3dPrimitives.os`: сохранить линию и сферу; добавить точку, окружность, треугольник, полосу треугольников, `DrawCubeV`/`DrawCubeWiresV`, `DrawSphereEx`/`DrawSphereWires`, плоскость и луч из `ЛучИзЭкрана`; окно закрывается через ~2 с.
- [ ] T011 [P] [US1] Обновить `README.md` раздел «3D Графика»: новые пары имён, примеры (включая `DrawRay` с лучом из `ЛучИзЭкрана`), требование `НачатьРежим3D`, обновить описание `src/test3dPrimitives.os` в списке тестов.

**Checkpoint**: все базовые примитивы и луч работают; история независима от моделей и цилиндров.

---

## Phase 4: User Story 2 - Расширенное рисование модели и биллборды (Priority: P2)

**Goal**: доступны `DrawModelEx`, `DrawModelWires`, `DrawModelWiresEx` и три вида биллбордов; модель и текстура освобождаются корректно.

**Independent Test**: `oscript src/test3dModelDraw.os` — окно открывается, модель и биллборды отрисованы, ресурсы выгружены, окно закрывается автоматически.

- [ ] T012 [US2] Реализовать `DrawModelEx`, `DrawModelWires`, `DrawModelWiresEx` в `src/raylibos/Raylibos.cs`; модель принимается через `IValueToModel`, владение не меняется.
- [ ] T013 [US2] Реализовать `DrawBillboard`, `DrawBillboardRec`, `DrawBillboardPro` в `src/raylibos/Raylibos.cs`: камера — `Camera3D`, текстура — `Texture2D`, источник — `Rectangle`, размер/точка опоры — `Vector2`, поворот — в градусах.
- [ ] T014 [P] [US2] Создать `src/test3dModelDraw.os`: загрузить `resources/castle.obj` и `resources/castle_diffuse.png`, нарисовать модель через `DrawModelEx`, `DrawModelWires`, `DrawModelWiresEx`, показать `DrawBillboard`, `DrawBillboardRec`, `DrawBillboardPro` (текстура из `resources/`), выгрузить модель и текстуру по одному разу, закрыть окно автоматически.
- [ ] T015 [P] [US2] Обновить `README.md` разделы о моделях и биллбордах: пары имён, примеры, владение моделью/текстурой, ограничения камеры; добавить `src/test3dModelDraw.os` в список тестов.

**Checkpoint**: модель рисуется с поворотом/масштабом и каркасом, биллборды работают; история независима от цилиндров.

---

## Phase 5: User Story 3 - Цилиндры и капсулы (Priority: P3)

**Goal**: доступны четыре варианта цилиндров и два варианта капсул; визуально проверены.

**Independent Test**: `oscript src/test3dCylinders.os` — окно открывается, все цилиндры и капсулы отрисованы, окно закрывается через ~2 с.

- [ ] T016 [US3] Реализовать `DrawCylinder`, `DrawCylinderEx`, `DrawCylinderWires`, `DrawCylinderWiresEx` в `src/raylibos/Raylibos.cs` с порядком аргументов из контракта.
- [ ] T017 [US3] Реализовать `DrawCapsule` и `DrawCapsuleWires` в `src/raylibos/Raylibos.cs`; параметры `startPos`, `endPos`, `radius`, `slices`, `rings`.
- [ ] T018 [P] [US3] Создать `src/test3dCylinders.os`: после создания окна и камеры нарисовать все четыре варианта цилиндров и обе капсулы; окно закрывается через ~2 с.
- [ ] T019 [P] [US3] Обновить `README.md` разделом о цилиндрах и капсулах: пары имён, пример, ограничения параметров; добавить `src/test3dCylinders.os` в список тестов.

**Checkpoint**: цилиндры и капсулы работают; история независима от моделей и базовых примитивов.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: документация приёмки, сборка, регрессии и статус.

- [ ] T020 [P] Дополнить `specs/manual-checklist.md` сценариями визуальной проверки расширенного `src/test3dPrimitives.os`, `src/test3dModelDraw.os` и `src/test3dCylinders.os` (ожидаемая картинка, авто-закрытие, действия наблюдателя).
- [ ] T021 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/test3dPrimitives.os`, `src/test3dModelDraw.os`, `src/test3dCylinders.os`, `src/test3d.os`, `src/testModelTexture.os`, `src/testCollisions3D.os`, `examples/minecraft/app.os`; зафиксировать коды возврата.
- [ ] T022 При наличии графического окружения запустить `src/test3dPrimitives.os`, `src/test3dModelDraw.os`, `src/test3dCylinders.os` (авто-закрытие), а также `src/test3d.os` и `src/testModelTexture.os`; при отсутствии GUI явно указать, что визуальная проверка не выполнялась.
- [ ] T023 Проверить отсутствие дублей `[ContextMethod]` в `src/raylibos/Raylibos.cs`, регрессий существующих примеров, корректность владения (модель и текстура выгружаются один раз, функции отрисовки ресурсы не выгружают) и актуальность `plan.md`.
- [ ] T024 Отметить выполненные задачи `[x]`, актуализировать `Current Implementation State` в `specs/009-3d-primitives/plan.md` и `Status` в `specs/009-3d-primitives/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004 блокирует T007 и T009; T005 блокирует все задачи реализации и документации с именами (T007–T019).
- **User Stories (Phase 3–5)**: после Foundational; истории независимы, но задачи реализации пишут в один файл `src/raylibos/Raylibos.cs`, поэтому выполняются последовательно P1 → P2 → P3.
- **Polish (Phase 6)**: после завершения выбранных историй; T024 — последней.

### User Story Dependencies

- **US1 (P1)**: после T004, T005; не зависит от US2/US3.
- **US2 (P2)**: после T005; использует существующие `ЗагрузитьМодель`/`ЗагрузитьТекстуру` и `НоваяКамера3D`; не зависит от US1/US3, кроме общего файла `src/raylibos/Raylibos.cs`.
- **US3 (P3)**: после T005; не зависит от US1/US2, кроме общего файла `src/raylibos/Raylibos.cs`.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем примеры и документация.
- T010–T011, T014–T015, T018–T019 помечены `[P]`: разные файлы и отсутствие взаимных зависимостей после завершения методов.
- T007–T009, T012–T013, T016–T017 последовательны: изменение одного файла `src/raylibos/Raylibos.cs`.

### Parallel Opportunities

- T010 и T011 — после T009.
- T014 и T015 — после T013.
- T018 и T019 — после T017.
- T020 — параллельно с T021–T023.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T005).
2. Реализовать US1 (T007–T011).
3. Остановиться и проверить `oscript src/test3dPrimitives.os`; это самостоятельный прирост: все базовые примитивы и луч доступны без моделей и новых ассетов.

### Incremental Delivery

1. US1 → базовые примитивы и луч, расширенный `test3dPrimitives.os`.
2. US2 → `DrawModel*Ex` и биллборды, `test3dModelDraw.os`.
3. US3 → цилиндры и капсулы, `test3dCylinders.os`.
4. Polish → сборка, регрессии, чеклист, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- Русские имена новых методов до реализации не зафиксированы; после выбора они вносятся в `contracts/public-api.md` и `README.md`.
- `DrawRay` принимает луч только из `ЛучИзЭкрана`; `NewRay` не добавляется (отсутствует в raylib-cs 6.0.0).
- `DrawTriangleStrip3D` безопасен для массивов менее чем из трёх точек; массив копируется.
- Модель и текстура выгружаются вызывающим ровно один раз; новые тесты не должны выгружать их дважды и выгружать до окончания отрисовки.
- Биллборды требуют `Camera3D`; `Camera2D` не подходит.
- Новые ассеты не нужны; используются `resources/castle.obj`, `resources/castle_diffuse.png`, `resources/raylib_logo.png`.
- Визуальные пункты `manual-checklist.md` отмечаются только после реального запуска; `oscript -check` и сборка не заменяют визуальную проверку.
