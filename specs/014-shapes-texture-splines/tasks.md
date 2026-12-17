---
description: "Задачи направления 014: текстура фигур и вычисление сплайнов"
---

# Tasks: Текстура фигур и вычисление сплайнов

**Input**: Design documents from `/specs/014-shapes-texture-splines/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), contracts/public-api.md

**Tests**: тестовый фреймворк в репозитории не используется, но конституция требует проверяемого изменения: для каждой истории создаётся/обновляется `src/test*.os`, а `oscript -check` и сборка не заменяют проверку значений и визуальную приёмку.

**Organization**: задачи сгруппированы по пользовательским сценариям; все задачи открыты (`[ ]`), так как реализация не начата. Задачи, изменяющие `src/raylibos/Raylibos.cs`, выполняются последовательно.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: привязка к пользовательскому сценарию (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — обёртки; `src/test*.os` — примеры; `README.md` — пользовательская документация; `specs/014-shapes-texture-splines/` — артефакты Spec Kit; `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: подтвердить исходное состояние и отсутствие методов до начала изменений

- [ ] T001 [P] Проверить состояние репозитория и сборку: `git status --short`, `dotnet build src/raylibos/raylibos.csproj`; убедиться, что `grep -n "SetShapesTexture\|GetSplinePoint\|DrawSplineSegment" src/raylibos/Raylibos.cs` не даёт совпадений, и зафиксировать результат.
- [ ] T002 [P] Перепроверить по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` наличие `SetShapesTexture`, `GetSplinePoint*`, `DrawSplineSegment*` и отсутствие `GetShapesTexture`/`GetShapesTextureRectangle`; при расхождении обновить `specs/014-shapes-texture-splines/contracts/public-api.md` до начала кода.

## Phase 2: Foundational

**Purpose**: убедиться, что общая инфраструктура уже есть и новых типов не требуется

- [ ] T003 Проверить, что для всех методов 014 достаточно существующих преобразований `IValueToVector2`, `IValueToColor`, `IValueToRectangle`, `IValueToTexture2D` и `COMWrapperContext.Create` в `src/raylibos/Raylibos.cs`; новых публичных типов и хелперов не добавлять; при обнаружении пробела остановиться и зафиксировать его в `specs/014-shapes-texture-splines/plan.md`.

**Checkpoint**: инфраструктура подтверждена; можно начинать пользовательские сценарии

---

## Phase 3: User Story 1 - Вычисление точки сплайна по параметру t (Priority: P1) 🎯 MVP

**Goal**: пять методов `GetSplinePoint*` работают без окна и возвращают корректные `Vector2`.

**Independent Test**: `oscript src/testSplinePoints.os` без окна; код 0 и строка `Spline points: OK`.

- [ ] T004 [US1] Создать `src/testSplinePoints.os`: подключить `src/raylibos/bin/Debug/net6.0/raylibos.dll`, без `ИнициализацияОкна` проверить `GetSplinePointLinear` при `t = 0`, `0.5`, `1` на точках `(0, 0)`–`(10, 20)`, граничные и средние значения `GetSplinePointBasis`/`GetSplinePointCatmullRom`/`GetSplinePointBezierQuad`/`GetSplinePointBezierCubic`, совпадающие точки; выводить `Spline points: OK` и завершаться с кодом 0.
- [ ] T005 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртку `GetSplinePointLinear` (кандидат русского имени — `ТочкаСплайнаЛинейный`) с `[ContextMethod]` и возвратом `Vector2` через `COMWrapperContext.Create`; это первый небольшой шаг направления.
- [ ] T006 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `GetSplinePointBasis` и `GetSplinePointCatmullRom` (кандидаты — `ТочкаСплайнаБазисный`, `ТочкаСплайнаКатмуллРом`) с четырьмя точками и параметром `t`.
- [ ] T007 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `GetSplinePointBezierQuad` и `GetSplinePointBezierCubic` (кандидаты — `ТочкаСплайнаБезьеКвадратичный`, `ТочкаСплайнаБезьеКубический`) с тремя и четырьмя точками и `t`.
- [ ] T008 [US1] Собрать компонент, выполнить `oscript src/testSplinePoints.os`, проверить поведение при `t` вне `[0, 1]` и совпадающих точках; зафиксировать фактические эталонные значения raylib в тесте и убедиться, что окно не требуется.

**Checkpoint**: US1 полностью проверяема без графического окружения

---

## Phase 4: User Story 2 - Рисование отдельных сегментов сплайнов (Priority: P2)

**Goal**: пять методов `DrawSplineSegment*` рисуют сегменты в окне; демо с контрольными точками.

**Independent Test**: `oscript src/testSplineSegments.os` — окно с пятью сегментами; визуальная проверка по `specs/manual-checklist.md`.

- [ ] T009 [US2] Создать `src/testSplineSegments.os`: инициализация окна, контрольные точки, пять сегментов (`Linear`, `Basis`, `CatmullRom`, `BezierQuadratic`, `BezierCubic`) с разными цветами и толщиной; автоматическое закрытие по таймеру и корректный `ЗакрытьОкно`.
- [ ] T010 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртку `DrawSplineSegmentLinear` (кандидат — `НарисоватьСегментСплайнаЛинейный`) с `Vector2`, толщиной и `Color`.
- [ ] T011 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `DrawSplineSegmentBasis` и `DrawSplineSegmentCatmullRom` (кандидаты — `НарисоватьСегментСплайнаБазисный`, `НарисоватьСегментСплайнаКатмуллРом`).
- [ ] T012 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `DrawSplineSegmentBezierQuadratic` и `DrawSplineSegmentBezierCubic` (кандидаты — `НарисоватьСегментСплайнаБезьеКвадратичный`, `НарисоватьСегментСплайнаБезьеКубический`).
- [ ] T013 [US2] Собрать компонент, проверить `oscript -check src/testSplineSegments.os`, запустить демо при наличии GUI и зафиксировать результат в `specs/manual-checklist.md`; при отсутствии GUI явно отметить, что визуальная проверка не выполнялась.

**Checkpoint**: US2 работает независимо от US1 (использует те же типы, но не требует изменения `GetSplinePoint*`)

---

## Phase 5: User Story 3 - Пользовательская текстура для базовых фигур (Priority: P3)

**Goal**: `SetShapesTexture` устанавливает текстуру и прямоугольник источника; демо демонстрирует корректное владение и выгрузку.

**Independent Test**: `oscript src/testShapesTexture.os` — фигуры с текстурой, выгрузка после отрисовки; визуальная проверка по `specs/manual-checklist.md`.

- [ ] T014 [US3] Создать `src/testShapesTexture.os`: загрузить `resources/raylib_logo.png`, задать текстуру фигур с прямоугольником источника, нарисовать базовые фигуры, прекратить отрисовку фигур, выгрузить текстуру ровно один раз и закрыть окно; предусмотреть повторный сценарий со второй текстурой без двойной выгрузки.
- [ ] T015 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртку `SetShapesTexture` (кандидат — `УстановитьТекстуруФигур`) с `IValueToTexture2D` и `IValueToRectangle`; обёртка не владеет текстурой и не вызывает `UnloadTexture`.
- [ ] T016 [US3] Проверить сценарии владения для `SetShapesTexture`: одна загрузка — одна выгрузка; повторный вызов с другой текстурой не выгружает предыдущую; зафиксировать в `specs/014-shapes-texture-splines/contracts/public-api.md` и `README.md` невозможность восстановления встроенной текстуры без `GetShapesTexture`.
- [ ] T017 [US3] Собрать компонент, проверить `oscript -check src/testShapesTexture.os`, запустить демо при наличии GUI, зафиксировать ручную проверку в `specs/manual-checklist.md` (или явно отметить её невыполнение) и убедиться, что `GetShapesTexture`/`GetShapesTextureRectangle` не добавлены.

**Checkpoint**: все три сценария работают независимо и не дублируют 005

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: документация, сверка объёма и итоговые проверки

- [ ] T018 [P] Обновить `README.md`: русские имена и английские alias сплайнов и `SetShapesTexture`, примеры вызова, требование окна для рисования, время жизни текстуры фигур и ограничение восстановления встроенной текстуры.
- [ ] T019 [P] Добавить в `specs/manual-checklist.md` пункты визуальной проверки `src/testSplineSegments.os` и `src/testShapesTexture.os` со ссылкой на `specs/014-shapes-texture-splines/spec.md` (если они ещё не добавлены).
- [ ] T020 [P] Проверить отсутствие вне-объёмных и смежных методов: `grep -n "GetShapesTexture\|DrawSplineLinear\|DrawSplineBasis\|DrawSplineCatmullRom\|DrawSplineBezier" src/raylibos/Raylibos.cs` не даёт совпадений; многоточечные сплайны остаются в 005.
- [ ] T021 Финальная проверка: `dotnet build src/raylibos/raylibos.csproj`; `for script in src/test*.os; do oscript -check "$script" || exit 1; done`; `oscript src/testSplinePoints.os`; `git diff --check`; запуск оконных демо при наличии GUI; после выполнения открытых задач обновить `Status` в `specs/014-shapes-texture-splines/spec.md` и строку 014 в `specs/README.md`.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей, можно начинать сразу.
- **Foundational (Phase 2)**: зависит от Setup; блокирует все пользовательские сценарии.
- **User Stories (Phase 3+)**: зависят от Foundational; могут выполняться параллельно (разные файлы примеров), но изменение `src/raylibos/Raylibos.cs` сериализуется.
- **Polish (Phase 6)**: зависит от завершения нужных пользовательских сценариев.

### User Story Dependencies

- **US1 (P1)**: после Foundational; не зависит от US2/US3; даёт MVP (вычисления без окна).
- **US2 (P2)**: после Foundational; использует существующие `Vector2`/`Color`; не зависит от US1.
- **US3 (P3)**: после Foundational; использует существующие `ЗагрузитьТекстуру`/`ВыгрузитьТекстуру`; не зависит от US1/US2.

### Within Each User Story

- Сначала тестовый скрипт (если он применим), затем реализация методов в `src/raylibos/Raylibos.cs`, затем сборка и проверка поведения.
- Все задачи с изменением `src/raylibos/Raylibos.cs` выполняются последовательно в порядке ID.
- Задачи одной истории не должны требовать результатов другой истории.

### Parallel Opportunities

- T001 и T002 — независимые проверки, могут выполняться параллельно.
- T018, T019 и T020 касаются разных файлов/проверок и могут выполняться параллельно после завершения кода.
- Пользовательские сценарии могут разрабатываться параллельно разными исполнителями при условии последовательного изменения `Raylibos.cs` (например, один исполнитель — код, другой — примеры и документация).

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1: `src/testSplinePoints.os` и пять `GetSplinePoint*`.
3. **Остановиться и проверить**: `dotnet build`, `oscript src/testSplinePoints.os` (код 0, `Spline points: OK`).
4. Только после этого переходить к визуальным сценариям US2/US3.

### Incremental Delivery

1. US1 → проверка без окна → готовый MVP.
2. US2 → оконное демо сегментов → ручная проверка.
3. US3 → демо текстуры фигур → ручная проверка и фиксация ограничений.
4. Polish → README, ручной чеклист, финальные проверки и статус.

### Parallel Team Strategy

1. Один исполнитель подтверждает Setup/Foundational и ведёт `src/raylibos/Raylibos.cs`.
2. После готовности общих методов другой исполнитель может параллельно готовить `README.md`, `specs/manual-checklist.md` и проверять отсутствие вне-объёмных методов.

---

## Notes

- `[P]` — только задачи, не пересекающиеся по файлам; изменение `src/raylibos/Raylibos.cs` никогда не помечается `[P]` вместе с другой задачей по этому файлу.
- `[US1]`, `[US2]`, `[US3]` связывают задачи с `spec.md`; задачи Setup/Foundational/Polish меток историй не имеют.
- Все задачи открыты (`[ ]`), потому что направление в статусе `Not Started`.
- Не создавать задачи для `GetShapesTexture`, `GetShapesTextureRectangle` и многоточечных `DrawSpline*`: они вне объёма 014 (первые отсутствуют в биндинге, вторые — в 005).
- `oscript -check` проверяет только синтаксис; значения сплайнов и визуальный результат требуют реального запуска.
- Ручные пункты отмечаются только после реальной проверки; непроверенные остаются открытыми в `specs/manual-checklist.md`.
