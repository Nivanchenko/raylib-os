---
description: "Задачи направления 004 — экран ↔ мир, режимы рендера и шейдеры (rcore)"
---

# Tasks: Экран ↔ мир, режимы рендера и шейдеры (004-screen-space-render-shaders)

**Input**: Design documents from `/specs/004-screen-space-render-shaders/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: автоматического тестового фреймворка нет; проверки — `dotnet build`, `oscript -check`, самопроверяющийся `src/testCameraCoords.os`, `src/testRenderTexture.os` (3 с), `src/testShaderMode.os` (3 с), `src/testWaterShader.os` (один кадр), визуальные `src/waterDemo.os`/`src/test2dcamera.os` и ручные пункты G1/G2/G2a/C1 из `../manual-checklist.md`.

**Organization**: задачи сгруппированы по пользовательским сценариям (US1–US3) в порядке приоритета. Направление завершено: все задачи отмечены `[x]` по коду, примерам и документации; `GetScreenToWorldRayEx` отсутствует в raylib-cs 6.0.0 — вне объёма; визуальные проверки остаются в чеклисте.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: может выполняться параллельно (разные файлы, нет зависимостей)
- **[Story]**: пользовательский сценарий из `spec.md` (US1–US3)
- В описании — конкретные методы и пути к файлам; группы методов объединены в задачи

## Path Conventions

- **Single project**: исходники и примеры — `src/`, спецификация — `specs/004-screen-space-render-shaders/`, документация — `README.md`, шейдеры — `resources/shaders/`, ручной чеклист — `specs/manual-checklist.md`.
- Публичные методы: `src/raylibos/Raylibos.cs`; примеры: `src/testRenderTexture.os`, `src/testShaderMode.os`, `src/testCameraCoords.os`, `src/testWaterShader.os`, `src/waterDemo.os`, `src/test2dcamera.os`; сборка: `src/raylibos/raylibos.csproj`.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: зафиксировать объём и структуру артефактов Spec Kit.

- [x] T001 Зафиксировать объём направления: 26 C-сигнатур карточки (25 доступно, `GetScreenToWorldRayEx` отсутствует в raylib-cs 6.0.0) и смежные render texture-методы; сверить с `src/raylibos/Raylibos.cs`, `Raylib-cs.xml` 6.0.0, нативной raylib 5.5 и `basic_api.md`, результат отразить в `specs/004-screen-space-render-shaders/plan.md` и `specs/004-screen-space-render-shaders/contracts/public-api.md`.
- [x] T002 Создать структуру `specs/004-screen-space-render-shaders/`: `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md` по шаблонам `.specify/templates/` и соглашениям `specs/README.md`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: проверить существующие камеры/режимы и зафиксировать соглашения по типам, alias и владению.

**⚠️ CRITICAL**: без фиксации соответствия C-имён и alias, ownership GPU-ресурсов и fallback-механизма сценарии нельзя описывать и проверять однозначно.

- [x] T003 Проверить в `src/raylibos/Raylibos.cs` существующие камеры и режимы (`НоваяКамера2D`, `НоваяКамера3D`, `НачатьРежим2D`, `ЗакончитьРежим2D`, `НачатьРежим3D`, `ЗакончитьРежим3D`, `НачатьОтрисовку`, `ЗакончитьОтрисовку`, `НачатьРисованиеВТекстуру` и др.) и не переименовывать их; проверить наличие `IValueToCamera3D`/`IValueToCamera2D`/`IValueToRenderTexture2D`/`IValueToShader`.
- [x] T004 Зафиксировать в `specs/004-screen-space-render-shaders/contracts/public-api.md` соответствие C-имён и OneScript-алиасов: `GetScreenToWorldRay` → `ЛучИзЭкрана`/`GetMouseRay`; `IsShaderValid` → `ШейдерГотов`/`IsShaderReady`; `IsRenderTextureReady`/`IsRenderTextureValid` → `ТекстураРендераГотова`; `SetShaderValue`/`SetShaderValueV` → типизированные методы; `Vector3`/`Matrix`/`Ray` без геттеров компонентов.
- [x] T005 Зафиксировать вне объёма `GetScreenToWorldRayEx` (нет в raylib-cs 6.0.0, есть в нативной 5.5) и fallback-механизм для переименованных символов нативной raylib 5.5 (`GetScreenToWorldRay`, `IsShaderValid`, `IsRenderTextureValid`); в `plan.md` описать владение render texture/shader и отсутствие задачи на `GetScreenToWorldRayEx`.

**Checkpoint**: объём, алиасы, владение и fallback зафиксированы.

---

## Phase 3: User Story 1 - Рендер в текстуру и режимы рисования (Priority: P1) 🎯 MVP

**Goal**: пользователь создаёт render texture, рисует в неё, проверяет готовность, использует blend/scissor и корректно выгружает ресурс.

**Independent Test**: `oscript src/testRenderTexture.os` (3 с, нужен GUI): готовность, рендер в текстуру, Y-flip через отрицательную высоту источника, scissor/blend, однократная выгрузка; ручной G1.

### Implementation, Example & Documentation for User Story 1

- [x] T006 [US1] Реализовать render texture-методы в `src/raylibos/Raylibos.cs`: `ЗагрузитьТекстуруРендера`/`LoadRenderTexture`, `ТекстураРендераГотова`/`IsRenderTextureReady` (fallback `IsRenderTextureValid`), `ЦветоваяТекстураРендера`/`RenderTextureColor` (helper), `ВыгрузитьТекстуруРендера`/`UnloadRenderTexture`.
- [x] T007 [US1] Реализовать режимы рисования в `src/raylibos/Raylibos.cs`: `НачатьРисованиеВТекстуру`/`BeginTextureMode`, `ЗакончитьРисованиеВТекстуру`/`EndTextureMode`, `НачатьРежимСмешивания`/`BeginBlendMode`, `ЗакончитьРежимСмешивания`/`EndBlendMode`, `НачатьОбрезку`/`BeginScissorMode`, `ЗакончитьОбрезку`/`EndScissorMode`.
- [x] T008 [US1] Подготовить и проверить `src/testRenderTexture.os`: проверка готовности, рендер круга в текстуру 240×160, вывод через `НарисоватьТекстуруПро` с `НовыйПрямоугольник(0, 0, 240, -160)`, `НачатьОбрезку(0, 0, 480, 320)`, `НачатьРежимСмешивания(0)`, однократная `ВыгрузитьТекстуруРендера`, закрытие окна; проверить `oscript -check` (OK).
- [x] T009 [US1] Задокументировать render texture и режимы в `README.md` (Y-flip, владение цветовым буфером, `ЦветоваяТекстураРендера`), зафиксировать контракт владения в `contracts/public-api.md`; проверить, что `ВыгрузитьТекстуру` для цветового буфера не вызывается.

**Checkpoint**: US1 реализован; render texture и режимы доступны, пример проходит `-check` и самопроверяет готовность.

---

## Phase 4: User Story 2 - Шейдеры (Priority: P2)

**Goal**: пользователь загружает шейдеры из файлов/строк, проверяет готовность, задаёт uniform поддерживаемых типов, применяет и выгружает шейдер.

**Independent Test**: `oscript src/testShaderMode.os` (3 с): GLSL из строк, готовность, uniform Float/Int/Vector2/Vector3/массив, атрибут, режим шейдера, выгрузка. `oscript src/testWaterShader.os` (один кадр из корня) и `src/waterDemo.os` — файловый шейдер. Ручные G2/G2a.

### Implementation, Example & Documentation for User Story 2

- [x] T010 [US2] Реализовать загрузку/готовность/выгрузку шейдера в `src/raylibos/Raylibos.cs`: `ЗагрузитьШейдер`/`LoadShader`, `ЗагрузитьШейдерИзСтроки`/`LoadShaderFromMemory`, `ШейдерГотов`/`IsShaderReady` (fallback `IsShaderValid`), `ВыгрузитьШейдер`/`UnloadShader`.
- [x] T011 [US2] Реализовать расположения uniform/атрибутов в `src/raylibos/Raylibos.cs`: `ПозицияПараметраШейдера`/`GetShaderLocation`, `ПозицияАтрибутаШейдера`/`GetShaderLocationAttrib` (возврат `-1`, если не найдено).
- [x] T012 [US2] Реализовать типизированные uniform-методы в `src/raylibos/Raylibos.cs`: `УстановитьЗначениеШейдераFloat`/`SetShaderValueFloat`, `УстановитьЗначениеШейдераInt`/`SetShaderValueInt`, `УстановитьЗначениеШейдераVector2`/`SetShaderValueVector2`, `УстановитьЗначениеШейдераVector3`/`SetShaderValueVector3`, `УстановитьМассивШейдераFloat`/`SetShaderValueVFloat`, `УстановитьМатрицуШейдера`/`SetShaderValueMatrix`, `УстановитьТекстуруШейдера`/`SetShaderValueTexture`.
- [x] T013 [US2] Реализовать режим шейдера в `src/raylibos/Raylibos.cs`: `НачатьРежимШейдера`/`BeginShaderMode`, `ЗакончитьРежимШейдера`/`EndShaderMode`.
- [x] T014 [US2] Подготовить/проверить примеры: `src/testShaderMode.os` (GLSL из строк, готовность, uniform, атрибут, режим, однократная выгрузка), `src/testWaterShader.os` (файловый шейдер воды, uniform, один кадр), `src/waterDemo.os` (интерактивное демо); проверить `oscript -check` для всех (OK).
- [x] T015 [US2] Задокументировать шейдеры в `README.md` (загрузка, готовность, uniform-типы, режим, пример, вода), зафиксировать в `contracts/public-api.md` ограничение типов uniform, отсутствие общего `void*`, владение текстурой в uniform и непокрытые примерами `SetShaderValueMatrix`/`SetShaderValueTexture`.

**Checkpoint**: US2 реализован; шейдеры загружаются из строк и файлов, uniform задаются, ресурсы выгружаются один раз.

---

## Phase 5: User Story 3 - Экран ↔ мир, экранный луч и матрицы камер (Priority: P3)

**Goal**: пользователь переводит координаты между экраном и миром, получает матрицы камер и строит экранный луч.

**Independent Test**: `oscript src/testCameraCoords.os` (самопроверка 2D/3D, луч, матрицы; закрывает окно); `oscript src/test2dcamera.os` — визуально (C1).

### Implementation, Example & Documentation for User Story 3

- [x] T016 [US3] Реализовать 2D-преобразования и матрицу в `src/raylibos/Raylibos.cs`: `МирНаЭкран2D`/`GetWorldToScreen2D`, `ЭкранВМир2D`/`GetScreenToWorld2D`, `МатрицаКамеры2D`/`GetCameraMatrix2D`.
- [x] T017 [US3] Реализовать 3D-преобразования и матрицу в `src/raylibos/Raylibos.cs`: `МирНаЭкран3D`/`GetWorldToScreen`, `МирНаЭкран3DEx`/`GetWorldToScreenEx`, `МатрицаКамеры3D`/`GetCameraMatrix`.
- [x] T018 [US3] Реализовать экранный луч в `src/raylibos/Raylibos.cs`: `ЛучИзЭкрана`/`GetMouseRay` с fallback на нативный `GetScreenToWorldRay` и `ЛучПозиция`/`RayPosition`, `ЛучНаправление`/`RayDirection`.
- [x] T019 [US3] Подготовить и проверить `src/testCameraCoords.os`: round-trip 2D (±0.01), `МатрицаКамеры2D`, проекция 3D (`x` в 239..241), `МирНаЭкран3DEx`, `ЛучИзЭкрана` + `ЛучПозиция`/`ЛучНаправление`, `МатрицаКамеры3D`, закрытие окна; проверить `oscript -check` (OK). Учесть, что значения `Vector3`/матриц не читаются покомпонентно и не проверяются численно.
- [x] T020 [US3] Задокументировать координаты/луч/матрицы в `README.md` (2D и 3D), зафиксировать в `contracts/public-api.md` соответствие `Camera`→`Camera3D`/`Camera2D`, legacy alias `GetMouseRay`, fallback, отсутствие геттеров `Vector3`, вне-объёмный `GetScreenToWorldRayEx` и визуальный сценарий C1 для `src/test2dcamera.os`.

**Checkpoint**: US3 реализован; `testCameraCoords.os` самопроверяется, луч и матрицы доступны, `GetScreenToWorldRayEx` явно вне объёма.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: сверка контракта, примеров, ручных пунктов, ссылок и границ изменений.

- [x] T021 Зафиксировать в `specs/004-screen-space-render-shaders/plan.md` раздел Verification с командами `dotnet build`, `oscript -check` для шести скриптов, запусками `testCameraCoords.os`/`testRenderTexture.os`/`testShaderMode.os`/`testWaterShader.os`/`waterDemo.os`/`test2dcamera.os` и ожидаемыми результатами; проверить наличие `src/raylibos/bin/Debug/net6.0/raylibos.dll` (2026-12-17 01:43).
- [x] T022 [P] Проверить `oscript -check src/testRenderTexture.os`, `src/testShaderMode.os`, `src/testCameraCoords.os`, `src/testWaterShader.os`, `src/waterDemo.os`, `src/test2dcamera.os` (все OK, 2026-12-17); зафиксировать, что оконные/GPU-запуски и визуальная приёмка в рамках миграции не выполнялись.
- [x] T023 [P] Сверить `specs/004-screen-space-render-shaders/contracts/public-api.md` с `[ContextMethod]` в `src/raylibos/Raylibos.cs` (25 доступных методов + helpers), `README.md` и `basic_api.md`; проверить, что `GetScreenToWorldRayEx` не обёрнут и не является задачей.
- [x] T024 [P] Сверить ручные пункты G1, G2, G2a, C1 в `specs/manual-checklist.md` со спецификацией; убедиться, что они не отмечены `[x]`; зафиксировать ограничение `Vector3` без геттеров в `plan.md` (Risks) и `contracts/public-api.md`.
- [x] T025 Проверить, что `resources/shaders/water.vs`, `resources/shaders/water.fs`, `dependency/` и версии пакетов не изменялись; `git status --short` не показывает изменений в `src/`.
- [x] T026 Проверить ссылки: `grep -RE 'tasks[/]' specs/004-screen-space-render-shaders/` даёт только `**Migrated From**` в `spec.md`; относительные ссылки на `../manual-checklist.md`, `../002-timing-cursor-misc/spec.md`, `../013-frame-camera-vr/spec.md`, `../../src/raylibos/Raylibos.cs`, `../../resources/shaders/water.vs` корректны; `git add`/`commit` не выполнялись.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей.
- **Foundational (Phase 2)**: зависит от Setup; блокирует сценарии.
- **User Stories (Phase 3–5)**: все зависят от Foundational; исторически в порядке P1 → P2 → P3. US1 и US2 независимы по методам; US3 использует существующие камеры/окно.
- **Polish (Phase 6)**: после всех сценариев.

### User Story Dependencies

- **US1 (P1)**: render texture и режимы; не зависит от шейдеров и координат; `src/testRenderTexture.os`.
- **US2 (P2)**: шейдеры; независим от US1 по коду (может использовать render texture как текстуру, но не обязан); примеры `testShaderMode.os`, `testWaterShader.os`, `waterDemo.os`; `SetShaderValueMatrix`/`SetShaderValueTexture` не покрыты примерами.
- **US3 (P3)**: координаты/луч/матрицы; независим; использует существующие `НоваяКамера2D`/`НоваяКамера3D`; `testCameraCoords.os`; 2D-камера визуально — C1.

### Within Each User Story

- US1: T006–T007 → T008 → T009.
- US2: T010–T013 → T014 → T015.
- US3: T016–T018 → T019 → T020.

### Parallel Opportunities

- Задачи Polish T022, T023, T024 — независимые проверки разных артефактов, помечены `[P]`.
- Правки в общем файле `src/raylibos/Raylibos.cs` не распараллеливаются.
- Документация (`README.md`), примеры (`src/test*.os`) и файлы шейдеров (`resources/shaders/`) — разные файлы; в списке сгруппированы последовательно «реализация → пример → документация».

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1 (render texture + режимы) и `src/testRenderTexture.os`.
3. Проверить `oscript -check`, готовность ресурса и запуск G1; убедиться, что выгрузка однократна и цветовой буфер не выгружается отдельно.
4. Только после этого добавлять шейдеры и координаты.

### Incremental Delivery

1. US1 → render texture и режимы рисования.
2. US2 → шейдеры и uniform.
3. US3 → координаты, луч, матрицы камер.
4. Polish → сверка контракта, алиасов, ownership, ручных пунктов и ссылок.

### Parallel Team Strategy

После Foundational: разработчик A — US1 и `testRenderTexture.os`; разработчик B — US2 и `testShaderMode.os`/`testWaterShader.os`; разработчик C — US3 и `testCameraCoords.os`. Правки `src/raylibos/Raylibos.cs` сериализуются; визуальные проверки G1/G2/G2a/C1 выполняются человеком при наличии GPU/GLSL 330.

---

## Notes

- Направление завершено: все задачи `[x]`; `GetScreenToWorldRayEx` отсутствует в raylib-cs 6.0.0 — вне объёма, задача не создаётся.
- `SetShaderValue`/`SetShaderValueV` доступны только как типизированные методы (`SetShaderValueFloat/Int/Vector2/Vector3`, `SetShaderValueVFloat`, `SetShaderValueMatrix`, `SetShaderValueTexture`); общего `void*` нет.
- `SetShaderValueMatrix`/`SetShaderValueTexture` не покрыты примерами `src/test*.os`; их корректность подтверждена кодом/контрактом, но не сценарием.
- `ЛучПозиция`/`ЛучНаправление` возвращают `Vector3`; публичных геттеров компонентов `Vector3` нет — значения нельзя прочитать покомпонентно из OneScript (ограничение существующего API, зафиксировано в `plan.md`/контракте).
- GPU-ресурсы выгружаются один раз до `ЗакрытьОкно`; цветовая текстура render texture не выгружается отдельно; Y-flip компенсируется отрицательной высотой источника.
- `[P]` используется только для независимых проверок в Phase 6.
- Коммиты в рамках миграции не выполнялись.
