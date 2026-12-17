---

description: "Задачи направления 005: примитивы, сплайны и коллизии 2D"

---

# Tasks: Примитивы, сплайны и коллизии 2D

**Input**: Design documents from `/specs/005-shapes-splines-collisions/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os` (логические проверки и авто-закрытие окна), `dotnet build`, `oscript -check` и ручная визуальная приёмка по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; каждая история может быть реализована и проверена независимо после фундаментальной фазы.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/` — исходники и примеры, `src/raylibos/Raylibos.cs` — публичный контракт, `specs/005-shapes-splines-collisions/` — артефакты Spec Kit, `README.md` — пользовательская документация, `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры методов rshapes в raylib-cs 6.0.0 (XML и рефлексия установленного пакета) и зафиксировать их в `specs/005-shapes-splines-collisions/contracts/public-api.md`; отсутствующие в биндинге `DrawLineDashed`, `DrawEllipseV`, `DrawEllipseLinesV`, `CheckCollisionCircleLine` пометить как вне объёма.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (строки 442–605) и `src/testCollisions.os`, зафиксировать в `specs/005-shapes-splines-collisions/plan.md` реализованные методы и расхождение: `src/testRoundedRect.os` в репозитории отсутствует.
- [x] T003 Зафиксировать в `specs/005-shapes-splines-collisions/contracts/public-api.md` контракт `CheckCollisionLines` (массив `[Булево, Vector2]`, без out-параметров и указателей) и `GetCollisionRec` (нулевой прямоугольник при отсутствии пересечения).

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: общий хелпер массива точек и фиксация имён, необходимые всем историям.

- [ ] T004 Добавить в `src/raylibos/Raylibos.cs` приватный хелпер чтения массива `Vector2` из `IValue` (по образцу `DrawLineStrip`/`DrawTriangleFan`/`DrawTriangleStrip`) для `CheckCollisionPointPoly` и `DrawSpline*`; существующие методы без необходимости не переписывать.
- [ ] T005 Выбрать русские имена новых методов, проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать выбранные пары в `specs/005-shapes-splines-collisions/contracts/public-api.md`.

**Checkpoint**: хелпер массива готов, имена зафиксированы — можно начинать реализацию историй.

---

## Phase 3: User Story 1 - Коллизии 2D без графического контекста (Priority: P1)

**Goal**: все 10 проверок коллизий из контракта доступны без окна; пересечение линий возвращает точку, пересечение прямоугольников — область.

**Independent Test**: `oscript src/testCollisions.os` — логические проверки до `ИнициализацияОкна` не бросают исключений; оконное демо закрывается автоматически и меняет цвета фигур при пересечении с курсором.

- [x] T006 [US1] Сохранить существующие обёртки `CheckCollisionRecs`/`CheckCollisionCircles` с публичными именами `ПересекаютсяПрямоугольники`/`ПересекаютсяКруги` в `src/raylibos/Raylibos.cs` без переименования и изменения поведения.
- [x] T007 [US1] Сохранить в `src/testCollisions.os` положительные/отрицательные проверки двух существующих коллизий до создания окна и 3-секундное оконное демо.
- [ ] T008 [US1] Реализовать `CheckCollisionCircleRec`, `CheckCollisionPointRec`, `CheckCollisionPointCircle` в `src/raylibos/Raylibos.cs` с парами русское/английское имя из контракта; результат — Булево.
- [ ] T009 [US1] Реализовать `CheckCollisionPointTriangle`, `CheckCollisionPointLine` (порог `int threshold`), `CheckCollisionPointPoly` (массив `Vector2` через хелпер T004) в `src/raylibos/Raylibos.cs`.
- [ ] T010 [US1] Реализовать `CheckCollisionLines` (возврат `Массив [Булево, Vector2]`, при отсутствии пересечения `[Ложь, (0, 0)]`) и `GetCollisionRec` (возврат `Rectangle`, при отсутствии пересечения — нулевой) в `src/raylibos/Raylibos.cs`.
- [ ] T011 [P] [US1] Расширить `src/testCollisions.os`: положительные и отрицательные проверки всех новых коллизий до создания окна, включая точку пересечения линий, отсутствие пересечения параллельных/внеотрезковых линий и нулевую область `GetCollisionRec`; обновить оконное демо и сохранить авто-закрытие.
- [ ] T012 [P] [US1] Обновить раздел «Коллизии 2D» в `README.md`: русские имена, английские alias, примеры (включая формат результата `CheckCollisionLines` и `GetCollisionRec`), ограничение по отсутствующим в биндинге методам.

**Checkpoint**: все коллизии работают без окна и проверены в `src/testCollisions.os`; история готова независимо от фигур и сплайнов.

---

## Phase 4: User Story 2 - Дополнительные 2D-фигуры (Priority: P2)

**Goal**: доступны пиксели, линии, секторы/кольца, варианты прямоугольников и скруглённые прямоугольники; визуально проверены.

**Independent Test**: `oscript src/testRoundedRect.os` и `oscript src/testShapesExtra.os` — окна открываются без исключений и закрываются автоматически; визуальная приёмка по `manual-checklist.md`.

- [ ] T013 [US2] Реализовать `DrawPixel`, `DrawPixelV`, `DrawLineV`, `DrawLineEx`, `DrawLineBezier` в `src/raylibos/Raylibos.cs` с парами русское/английское имя из контракта.
- [ ] T014 [US2] Реализовать `DrawCircleV`, `DrawCircleSector`, `DrawCircleSectorLines`, `DrawCircleLinesV`, `DrawRing`, `DrawRingLines` в `src/raylibos/Raylibos.cs`; углы в градусах, сегменты — целое число.
- [ ] T015 [US2] Реализовать `DrawRectangleV`, `DrawRectangleRec`, `DrawRectangleGradientEx`, `DrawRectangleLinesEx`, `DrawRectangleRounded`, `DrawRectangleRoundedLines` в `src/raylibos/Raylibos.cs`; у `DrawRectangleRoundedLines` использовать сигнатуру raylib-cs 6.0.0 с `lineThick`.
- [ ] T016 [P] [US2] Создать `src/testRoundedRect.os`: сетка прямоугольников с не менее чем пятью значениями `roundness` и разной толщиной линии, авто-закрытие окна (ранее отсутствовавший пример из карточки).
- [ ] T017 [P] [US2] Создать `src/testShapesExtra.os`: пиксели, тонкие/толстые линии, кривая Безье, заполненные и контурные секторы/кольца, новые варианты прямоугольников; авто-закрытие окна.
- [ ] T018 [P] [US2] Обновить раздел «Рисование примитивов» в `README.md`: новые пары имён, примеры, ограничения (включая `roundness` 0..1, углы в градусах и сигнатуру `DrawRectangleRoundedLines`).

**Checkpoint**: новые фигуры реализованы и визуально проверяемы; примеры запускаются независимо от коллизий и сплайнов.

---

## Phase 5: User Story 3 - Сплайны по массиву точек (Priority: P3)

**Goal**: доступны пять способов отрисовки сплайнов по массиву `Vector2`; короткие массивы безопасны.

**Independent Test**: `oscript src/testSplines.os` — все пять кривых отображаются, окно закрывается автоматически; пустой и короткий массивы не бросают исключений.

- [ ] T019 [US3] Реализовать `DrawSplineLinear`, `DrawSplineBasis`, `DrawSplineCatmullRom`, `DrawSplineBezierQuadratic`, `DrawSplineBezierCubic` в `src/raylibos/Raylibos.cs` на массиве `Vector2` (хелпер T004); при недостаточном числе точек — no-op без исключения.
- [ ] T020 [P] [US3] Создать `src/testSplines.os`: все пять сплайнов по набору из четырёх и более точек и отдельная проверка коротких массивов; авто-закрытие окна.
- [ ] T021 [P] [US3] Обновить `README.md` разделом о сплайнах: пары имён, пример вызова, правило минимального числа точек; сослаться на `014-shapes-texture-splines/spec.md` для сегментов и точек сплайнов.

**Checkpoint**: сплайны работают и проверены; границы с `014-shapes-texture-splines` не нарушены.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: документация приёмки, сборка, регрессии и статус.

- [ ] T022 [P] Дополнить `specs/manual-checklist.md` сценариями визуальной проверки `src/testRoundedRect.os`, `src/testShapesExtra.os` и `src/testSplines.os` (ожидаемая картинка, авто-закрытие, действия наблюдателя).
- [ ] T023 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testCollisions.os`, `src/testRoundedRect.os`, `src/testShapesExtra.os`, `src/testSplines.os`, `examples/physics/app.os`; зафиксировать коды возврата.
- [ ] T024 При наличии графического окружения запустить `src/testCollisions.os`, `src/testRoundedRect.os`, `src/testShapesExtra.os`, `src/testSplines.os` и зафиксировать результат; при отсутствии GUI явно указать, что визуальная проверка не выполнялась.
- [ ] T025 Проверить отсутствие дублей `[ContextMethod]` в `src/raylibos/Raylibos.cs`, регрессий существующих примеров (`src/test.os`, `src/testCollisions.os`, `examples/physics/app.os`) и актуальность `plan.md`.
- [ ] T026 Отметить выполненные задачи `[x]`, актуализировать `Current Implementation State` в `specs/005-shapes-splines-collisions/plan.md` и `Status` в `specs/005-shapes-splines-collisions/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004 блокирует T009, T010 и T019; T005 блокирует все задачи реализации и документации, где выбираются имена (T008–T021).
- **User Stories (Phase 3–5)**: после Foundational; истории независимы друг от друга, но задачи реализации пишут в один файл `src/raylibos/Raylibos.cs`, поэтому выполняются последовательно по приоритету P1 → P2 → P3.
- **Polish (Phase 6)**: после завершения выбранных историй; T026 — последней.

### User Story Dependencies

- **US1 (P1)**: после T004, T005; не зависит от US2/US3.
- **US2 (P2)**: после T004, T005; не зависит от US1/US3, кроме общего файла `src/raylibos/Raylibos.cs`.
- **US3 (P3)**: после T004, T005; использует хелпер массива, не зависит от US1/US2.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем примеры и документация.
- T011–T012, T016–T018, T020–T021 помечены `[P]`: разные файлы (пример и `README.md`/`manual-checklist.md`) и отсутствие взаимных зависимостей после завершения методов.
- T013–T015 последовательны: изменение одного файла `src/raylibos/Raylibos.cs`.

### Parallel Opportunities

- T011 и T012 — после T010.
- T016, T017 и T018 — после T015.
- T020 и T021 — после T019.
- T022 — параллельно с T023–T025.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T005).
2. Реализовать и проверить коллизии (T008–T012).
3. Остановиться и проверить `oscript src/testCollisions.os`; это самостоятельный прирост для игровой логики.

### Incremental Delivery

1. US1 → проверка коллизий без окна и демо.
2. US2 → визуальные демо фигур и `src/testRoundedRect.os`.
3. US3 → `src/testSplines.os`.
4. Polish → сборка, регрессии, чеклист, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- Русские имена новых методов до реализации не зафиксированы; после выбора они вносятся в `contracts/public-api.md` и `README.md`.
- Методы, отсутствующие в raylib-cs 6.0.0, задачами не являются и перечислены в `plan.md` и контракте как вне объёма.
- `src/testRoundedRect.os` из старой карточки отсутствовал — T016 обязателен; не отмечать его выполненным без реального файла.
- Визуальные пункты `manual-checklist.md` отмечаются только после реального запуска; `oscript -check` и сборка не заменяют визуальную проверку.
