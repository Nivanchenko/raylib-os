---

description: "Задачи направления 010: меши, материалы, анимации и 3D-коллизии"

---

# Tasks: Меши, материалы, анимации и 3D-коллизии

**Input**: Design documents from `/specs/010-meshes-materials-animations/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os` (логические проверки и авто-закрытие окна), `dotnet build`, `oscript -check` и ручная визуальная приёмка по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; после фундаментальной фазы каждая история может быть реализована и проверена независимо. Отмеченные `[x]` задачи — уже реализованное и подтверждённое кодом/примерами; остальные открыты.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — публичный контракт и преобразования; `src/test*.os` — примеры; `specs/010-meshes-materials-animations/` — артефакты Spec Kit; `README.md` — пользовательская документация; `specs/manual-checklist.md` — ручная приёмка; `resources/` — ассеты.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры методов rmodels в raylib-cs 6.0.0 (XML и таблица методов `Raylib-cs.dll`) и нативной raylib 5.5 (экспорты `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0`); зафиксировать в `specs/010-meshes-materials-animations/contracts/public-api.md`, включая отсутствие `IsModelReady`/`IsMaterialReady` в нативной библиотеке (там `IsModelValid`/`IsMaterialValid`) и наличие `GetMeshBoundingBox(Mesh)`.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (строки 886–979), `src/testCollisions3D.os`, `src/testModelTexture.os` и `README.md`; зафиксировать в `specs/010-meshes-materials-animations/plan.md` реализованное и расхождения: `GetMeshBoundingBox` фактически вызывает `GetModelBoundingBox(Model)`, `LoadMaterials` и advanced-меши есть в биндинге, но не обёрнуты, `src/testMeshGen.os` отсутствует.
- [x] T003 Зафиксировать в `specs/010-meshes-materials-animations/plan.md` и `specs/010-meshes-materials-animations/contracts/public-api.md` конфликт имён `GetMeshBoundingBox`/`ПолучитьОграничивающийБокс` и правило: C-метод `GetMeshBoundingBox(Mesh)` не считается реализованным и получает новый alias; там же зафиксировать out-of-scope (`LoadMaterials`, `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh`).

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: преобразования новых типов, fallback проверок готовности и фиксация имён, необходимые всем историям.

- [ ] T004 Выбрать русские имена и свободные alias для новых методов (включая alias Mesh-варианта `GetMeshBoundingBox`, кандидат — `GetMeshBounds`/`ПолучитьГраницыМеша`, геттеры `RayCollision`, вспомогательную `MatrixIdentity`), проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать пары в `specs/010-meshes-materials-animations/contracts/public-api.md`.
- [ ] T005 Добавить в `src/raylibos/Raylibos.cs` приватные преобразования `IValueToMesh`, `IValueToMaterial`, `IValueToRayCollision` и fallback-хелперы для `IsModelReady`/`IsMaterialReady` (по образцу `IsSoundReady`/`IsSoundValid`, `src/raylibos/Raylibos.cs:51-52, 1597-1613`); существующие `IValueTo*` не переименовывать и не менять.

**Checkpoint**: преобразования и fallback готовы, имена зафиксированы — можно начинать реализацию историй.

---

## Phase 3: User Story 1 - Процедурная генерация мешей и модель из меша (Priority: P1)

**Goal**: доступны генераторы мешей, модель из меша, материал по умолчанию, отрисовка модели и отдельного меша, ограничивающий бокс меша; владение мешом при `LoadModelFromMesh` однозначно.

**Independent Test**: `oscript src/testMeshGen.os` — окно открывается, сфера и тор рисуются как модель и как отдельный меш, `GetMeshBounds` возвращает корректные границы, ресурсы освобождаются один раз, окно закрывается автоматически.

- [x] T006 [US1] Сохранить существующие обёртки моделей в `src/raylibos/Raylibos.cs` (строки 910–941): `ЗагрузитьМодель`/`LoadModel`, `ВыгрузитьМодель`/`UnloadModel`, `НарисоватьМодель`/`DrawModel`, `УстановитьТекстуруМодели`/`SetModelTexture` (кастомный helper) и `ПолучитьОграничивающийБокс`/`GetMeshBoundingBox` (фактически `GetModelBoundingBox(Model)`); имена и поведение не меняются.
- [x] T007 [US1] Сохранить существующий пример `src/testModelTexture.os` (`resources/castle.obj`, `resources/castle_diffuse.png`, `ПолучитьОграничивающийБокс(Модель)`) и текущее описание 3D-моделей в `README.md` (строки 442–488).
- [ ] T008 [US1] Реализовать в `src/raylibos/Raylibos.cs` генераторы `GenMeshPoly`, `GenMeshPlane`, `GenMeshCube`, `GenMeshSphere` с возвратом `Mesh` через `COMWrapperContext.Create`; результаты — значения, совместимые с `LoadModelFromMesh`/`DrawMesh`/`UnloadMesh`.
- [ ] T009 [US1] Реализовать в `src/raylibos/Raylibos.cs` генераторы `GenMeshCylinder`, `GenMeshCone`, `GenMeshTorus`, `GenMeshHeightmap`; для `GenMeshHeightmap` получить `Image` через `ImageWrapper` (`IValueToImage`) без передачи владения изображением.
- [ ] T010 [US1] Реализовать в `src/raylibos/Raylibos.cs` `LoadModelFromMesh`, `IsModelReady` (с fallback на `IsModelValid`) и `UnloadMesh`; зафиксировать в комментариях/README правило: после `LoadModelFromMesh` исходный меш отдельно не выгружается.
- [ ] T011 [US1] Реализовать в `src/raylibos/Raylibos.cs` C-метод `GetMeshBoundingBox(Mesh)` под новым alias из T004 (не подменяя и не переименовывая существующий `ПолучитьОграничивающийБокс`/`GetMeshBoundingBox` для `Model`); проверить оба вызова на разных объектах.
- [ ] T012 [US1] Реализовать в `src/raylibos/Raylibos.cs` `DrawMesh(Mesh, Material, Matrix)` и вспомогательную обёртку `MatrixIdentity` (при необходимости `MatrixTranslate`); матрица принимается как `IValue`, меш и материал не выгружаются внутри отрисовки.
- [ ] T013 [US1] Реализовать в `src/raylibos/Raylibos.cs` `LoadMaterialDefault`, `IsMaterialReady` (с fallback на `IsMaterialValid`), `UnloadMaterial` — минимальный материал по умолчанию, необходимый для `DrawMesh`; материал возвращается как `IValue` и освобождается ровно один раз.
- [ ] T014 [US1] Добавить по потребности генераторы `GenMeshHemiSphere`, `GenMeshKnot`, `GenMeshCubicmap` в `src/raylibos/Raylibos.cs` (для `GenMeshCubicmap` — `Image` через `ImageWrapper`); при отказе от них явно отметить это в `contracts/public-api.md`.
- [ ] T015 [US1] Создать `src/testMeshGen.os`: генерация сферы и тора, `LoadModelFromMesh` + `DrawModel`, отдельный меш с `LoadMaterialDefault` + `DrawMesh` и матрицей, проверка `GetMeshBounds`, выгрузка модели, отдельного меша и материала без двойной выгрузки, авто-закрытие окна.
- [ ] T016 [P] [US1] Обновить раздел «3D Модели» в `README.md`: новые пары русское/английское имя, пример вызова, ограничения (`LoadModelFromMesh` и владение мешом, матрица для `DrawMesh`, конфликт `GetMeshBoundingBox`, fallback `IsModelReady`/`IsMaterialReady`, владение материалом).

**Checkpoint**: меши, модель из меша, материал по умолчанию и отрисовка работают и проверены; история готова независимо от raycast и анимаций.

---

## Phase 4: User Story 2 - 3D-коллизии и raycast (Priority: P2)

**Goal**: доступны проверка «бокс–сфера» и raycast-пересечения с читаемым результатом `RayCollision`; существующие проверки сфер/боксов сохранены.

**Independent Test**: `oscript src/testRayCollision.os` — `CheckCollisionBoxSphere` проверяется до окна, raycast в окне возвращает `Hit`/дистанцию/точку/нормаль, окно закрывается автоматически; `oscript src/testCollisions3D.os` проходит как прежде.

- [x] T017 [US2] Сохранить существующие проверки в `src/raylibos/Raylibos.cs` (строки 943–959): `НовыйОграничивающийБокс`/`NewBoundingBox`, `ПересекаютсяСферы`/`CheckCollisionSpheres`, `ПересекаютсяБоксы`/`CheckCollisionBoxes`; они работают без окна.
- [x] T018 [US2] Сохранить существующий пример `src/testCollisions3D.os` (логические проверки сфер/боксов до окна, 2-секундная 3D-сцена) и раздел «Коллизии 3D» в `README.md` (строки 490–506).
- [ ] T019 [US2] Реализовать `CheckCollisionBoxSphere(BoundingBox, Vector3, float)` в `src/raylibos/Raylibos.cs`; результат — Булево, окно не требуется.
- [ ] T020 [US2] Реализовать `GetRayCollisionSphere`, `GetRayCollisionBox`, `GetRayCollisionTriangle`, `GetRayCollisionQuad` в `src/raylibos/Raylibos.cs` с возвратом `RayCollision` через `COMWrapperContext.Create`; луч принимается существующим преобразованием `IValueToRay`-типа.
- [ ] T021 [US2] Реализовать `GetRayCollisionMesh(Ray, Mesh, Matrix)` в `src/raylibos/Raylibos.cs` (использует `Mesh` из T005 и матрицу из T012); меш и матрица не изменяются и не выгружаются.
- [ ] T022 [US2] Добавить в `src/raylibos/Raylibos.cs` геттеры полей `RayCollision` (`Hit`, `Distance`, `Point`, `Normal`) по образцу `ЛучПозиция`/`ЛучНаправление` с именами из T004.
- [ ] T023 [US2] Создать `src/testRayCollision.os`: положительные и отрицательные проверки `CheckCollisionBoxSphere` до создания окна; в окне — луч из `ЛучИзЭкрана` и пересечения со сферой, боксом, треугольником (и мешем при наличии), промах; чтение результата через геттеры; авто-закрытие окна.
- [ ] T024 [P] [US2] Обновить раздел «Коллизии 3D» и при необходимости «3D Модели» в `README.md`: `CheckCollisionBoxSphere`, raycast-методы, геттеры `RayCollision`, пример и ограничения.

**Checkpoint**: raycast и проверка «бокс–сфера» работают и проверены; существующие коллизии не затронуты.

---

## Phase 5: User Story 3 - Назначение материалов и скелетные анимации (Priority: P3)

**Goal**: доступны назначение текстур на слоты и материалов мешам, а также загрузка и применение скелетных анимаций через безопасное владение; материал по умолчанию из US1 используется как основа.

**Independent Test**: `oscript src/testMaterials.os` (назначение текстуры и материала мешу; визуальная приёмка) и `oscript src/testAnimatedModel.os` (анимация по времени, `IsModelAnimationValid`, выгрузка); при отсутствии анимированного ассета с лицензией анимационный пример остаётся открытым.

- [ ] T025 [US3] Реализовать в `src/raylibos/Raylibos.cs` `SetMaterialTexture` (числовой `mapType` приводится к `MaterialMapIndex`) и `SetModelMeshMaterial`; текстура и модель не выгружаются, индексы не валидируются; используется материал/модель из существующего и US1 API.
- [ ] T026 [US3] Реализовать в `src/raylibos/Raylibos.cs` `LoadModelAnimations`, `UpdateModelAnimation`, `IsModelAnimationValid`, `UnloadModelAnimations` через непрозрачный контейнер владения (указатель + количество, без сырого указателя в OneScript); освобождение всех анимаций ровно один раз.
- [ ] T027 [US3] Создать `src/testMaterials.os`: `LoadMaterialDefault` (US1) и `SetMaterialTexture` на существующей текстуре (`resources/castle_diffuse.png` или `resources/raylib_logo.png`), `SetModelMeshMaterial` на `resources/castle.obj`, отрисовка и корректная выгрузка; авто-закрытие окна.
- [ ] T028 [US3] Подготовить анимированный ассет с явной лицензией (или зафиксировать его отсутствие) и создать `src/testAnimatedModel.os`: загрузка модели и анимаций, `UpdateModelAnimation` по времени, `IsModelAnimationValid`, выгрузка анимаций и модели; авто-закрытие окна. Без ассета задача остаётся открытой и не отмечается выполненной.
- [ ] T029 [P] [US3] Обновить `README.md` разделами о назначении материалов и скелетных анимациях: пары имён, пример, владение (материал, текстура, список анимаций), ограничения.

**Checkpoint**: назначение материалов и анимации реализованы и проверены в пределах доступных ассетов; ручные пункты без ассета остаются открытыми.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: ручная приёмка, сборка, регрессии и статус.

- [ ] T030 [P] Дополнить `specs/manual-checklist.md` сценариями визуальной проверки `src/testMeshGen.os`, `src/testRayCollision.os`, `src/testMaterials.os`, `src/testAnimatedModel.os` (ожидаемая картинка, авто-закрытие, действия наблюдателя); существующие G4/G5 согласовать с новыми примерами.
- [ ] T031 [P] Проверить отсутствие дублей `[ContextMethod]` (включая `GetMeshBoundingBox` и новые имена) и регрессий существующих примеров: `src/testCollisions3D.os`, `src/testModelTexture.os`, `src/test3d.os`.
- [ ] T032 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testMeshGen.os`, `src/testRayCollision.os`, `src/testMaterials.os`, `src/testAnimatedModel.os`, `src/testCollisions3D.os`, `src/testModelTexture.os`; зафиксировать коды возврата.
- [ ] T033 При наличии графического окружения запустить новые и затронутые примеры `src/testMeshGen.os`, `src/testRayCollision.os`, `src/testMaterials.os`, `src/testAnimatedModel.os`, `src/testCollisions3D.os`, `src/testModelTexture.os` и зафиксировать результат; при отсутствии GUI или анимированного ассета явно указать, что проверка не выполнялась.
- [ ] T034 Отметить выполненные задачи `[x]` (только подтверждённые кодом/тестом/запуском), актуализировать `Current Implementation State` в `specs/010-meshes-materials-animations/plan.md` и `Status` в `specs/010-meshes-materials-animations/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004 и T005 блокируют все задачи реализации (T008–T029); T004 также блокирует документацию и тесты, где используются имена.
- **User Stories (Phase 3–5)**: после Foundational. US2 зависит от US1 в части `Mesh` и матрицы (T021), поэтому при последовательной работе порядок P1 → P2 → P3; US3 использует `LoadMaterialDefault` из US1 (T013), но не зависит от генераторов/raycast.
- **Polish (Phase 6)**: после выбранных историй; T034 — последней.

### User Story Dependencies

- **US1 (P1)**: после T004–T005; независима от US2/US3 (существующая база T006–T007 уже подтверждена).
- **US2 (P2)**: после T004–T005, T012 (матрица) и T005 (`Mesh`); `CheckCollisionBoxSphere` и raycast по сфере/боксу/треугольнику не зависят от новых генераторов US1.
- **US3 (P3)**: после T004–T005 и T013 (`LoadMaterialDefault`); не зависит от US2.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем пример и документация.
- T016, T024, T029 помечены `[P]`: разные файлы (`README.md` и пример), но между историями они выполняются последовательно, так как редактируют один `README.md`.
- T023 зависит от T019–T022; T027 — от T013 и T025; T028 — от T026.

### Parallel Opportunities

- T015 и T016 — после T008–T014 (разные файлы).
- T023 и T024 — после T019–T022.
- T027, T028 и T029 — после T025–T026 (T027 и T028 — разные файлы; T027 также зависит от T013).
- T030 и T031 — параллельно после реализации; T032–T034 — последовательно.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T005).
2. Реализовать генераторы, модель из меша, `DrawMesh`, материал по умолчанию и `GetMeshBounds` (T008–T013), пример T015 и документацию T016.
3. Остановиться и проверить `oscript src/testMeshGen.os`; это самостоятельный прирост для 3D-прототипов.

### Incremental Delivery

1. US1 → процедурные меши, модель из меша и материал по умолчанию.
2. US2 → `CheckCollisionBoxSphere` и raycast с `RayCollision`.
3. US3 → назначение материалов и скелетные анимации (по наличию ассета).
4. Polish → чеклист, сборка, регрессии, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- `GetMeshBoundingBox`/`ПолучитьОграничивающийБокс` для `Model` не переименовываются; Mesh-вариант получает новый alias. Не отмечать T011 выполненной, пока не выбран и не проверен новый alias.
- `LoadModelFromMesh` + `UnloadModel` — единое владение мешом; примеры и README должны явно запрещать `UnloadMesh` исходного меша после создания модели.
- `IsModelReady`/`IsMaterialReady` требуют fallback на `IsModelValid`/`IsMaterialValid`; проверить запуском на поставляемой raylib 5.5, а не только сборкой.
- `LoadMaterialDefault`/`IsMaterialReady`/`UnloadMaterial` вынесены в US1 как минимальная основа для `DrawMesh`; назначение текстур/материалов и анимации — в US3.
- Методы, отсутствующие в raylib-cs 6.0.0 или отложенные по владению (`LoadMaterials`, `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh`), задачами не являются и перечислены в `plan.md` и контракте как вне объёма.
- Без анимированного ассета с явной лицензией T028 остаётся открытой; ручные пункты `manual-checklist.md` отмечаются только после реального запуска.
