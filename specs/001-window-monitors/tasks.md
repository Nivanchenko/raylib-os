---
description: "Задачи направления 001 — окно и мониторы (rcore)"
---

# Tasks: Окно и мониторы (001-window-monitors)

**Input**: Design documents from `/specs/001-window-monitors/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: автоматического тестового фреймворка в репозитории нет; роль проверок выполняют `dotnet build`, `oscript -check`, интерактивный `src/testWindowState.os` и ручной сценарий W1 из `../manual-checklist.md`.

**Organization**: задачи сгруппированы по пользовательским сценариям (US1–US4) в порядке приоритета. Направление завершено и архивируется: все задачи ниже отмечены `[x]` по фактическому коду, примеру и документации; ручная визуальная приёмка W1 остаётся открытой в чеклисте и не выдаётся за выполненную.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: может выполняться параллельно (разные файлы, нет зависимостей)
- **[Story]**: пользовательский сценарий из `spec.md` (US1, US2, US3, US4)
- В описании указаны конкретные методы и пути к файлам; для завершённых направлений задачи сгруппированы по методам, а не раздроблены по одному вызову

## Path Conventions

- **Single project**: исходники и примеры — `src/`, спецификация — `specs/001-window-monitors/`, документация — `README.md`, ручной чеклист — `specs/manual-checklist.md`.
- Публичные методы: `src/raylibos/Raylibos.cs`; пример: `src/testWindowState.os`; сборка: `src/raylibos/raylibos.csproj`.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: зафиксировать объём миграции и структуру артефактов Spec Kit.

- [x] T001 Зафиксировать объём направления: 44 C-метода (состояние окна, заголовок/иконка/позиция/размеры, экран/мониторы, буфер обмена/события) и вне-объёмные `GetClipboardImage`/`GetWindowHandle`; сверить наличие и сигнатуры с `src/raylibos/Raylibos.cs` и `Raylib-cs.xml` 6.0.0, результат отразить в `specs/001-window-monitors/plan.md` и `specs/001-window-monitors/contracts/public-api.md`.
- [x] T002 Создать структуру `specs/001-window-monitors/`: `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md` по шаблонам `.specify/templates/` и соглашениям `specs/README.md`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: проверить совместимость с существующим публичным контрактом и зафиксировать общие соглашения до описания сценариев.

**⚠️ CRITICAL**: без проверки существующих имён и соглашений по типам нельзя безопасно добавлять методы окна.

- [x] T003 Проверить в `src/raylibos/Raylibos.cs` отсутствие конфликтов имён и пересечений с существующими `ИнициализацияОкна`/`InitWindow`, `ОкноДолжноЗакрыться`/`WindowShouldClose`, `НачатьОтрисовку`/`BeginDrawing`, `ЗакончитьОтрисовку`/`EndDrawing`, `ЗакрытьОкно`/`CloseWindow`; существующие пары не переименовывать.
- [x] T004 Зафиксировать в `specs/001-window-monitors/contracts/public-api.md` соглашения: флаги `ConfigFlags` как числовые коды, `Vector2` через `COMWrapperContext`, `Image` через `ImageWrapper` и владение иконками у вызывающего кода, строковые результаты без сырых указателей.
- [x] T005 Описать в `specs/001-window-monitors/plan.md` вне-объёмные пункты и порядок вызова: `GetClipboardImage` отсутствует в raylib-cs 6.0.0, `GetWindowHandle` отнесён к `../013-frame-camera-vr/spec.md`, остальные методы вызываются после `ИнициализацияОкна`.

**Checkpoint**: объём, имена и соглашения зафиксированы; можно описывать сценарии.

---

## Phase 3: User Story 1 - Состояние окна и полноэкранный режим (Priority: P1) 🎯 MVP

**Goal**: пользователь может узнавать состояние окна, работать с флагами и переключать/менять режим окна.

**Independent Test**: `oscript src/testWindowState.os` в среде с GUI: окно открывается, `F` переключает полноэкранный режим, отображаются размеры и позиция; ручной сценарий W1 в `../manual-checklist.md`.

### Implementation, Example & Documentation for User Story 1

- [x] T006 [US1] Реализовать запросы состояния окна в `src/raylibos/Raylibos.cs`: `ОкноГотово`/`IsWindowReady`, `ОкноПолноэкранное`/`IsWindowFullscreen`, `ОкноСкрыто`/`IsWindowHidden`, `ОкноСвёрнуто`/`IsWindowMinimized`, `ОкноРазвёрнуто`/`IsWindowMaximized`, `ОкноВФокусе`/`IsWindowFocused`, `ОкноИзменилоРазмер`/`IsWindowResized`.
- [x] T007 [US1] Реализовать работу с флагами окна в `src/raylibos/Raylibos.cs`: `ОкноИмеетФлаг`/`IsWindowState`, `УстановитьФлагиОкна`/`SetWindowState`, `ОчиститьФлагиОкна`/`ClearWindowState` с приведением `int` к `ConfigFlags`.
- [x] T008 [US1] Реализовать переключение и управление состоянием окна в `src/raylibos/Raylibos.cs`: `ПереключитьПолноэкранныйРежим`/`ToggleFullscreen`, `ПереключитьРежимБезРамки`/`ToggleBorderlessWindowed`, `РазвернутьОкно`/`MaximizeWindow`, `СвернутьОкно`/`MinimizeWindow`, `ВосстановитьОкно`/`RestoreWindow`, `УстановитьФокусОкна`/`SetWindowFocused`.
- [x] T009 [US1] Подготовить интерактивный пример `src/testWindowState.os`: `FLAG_WINDOW_RESIZABLE`, переключение полноэкранного режима по `F` через `КлавишаНажата`, вывод `ОкноПолноэкранное` и `ОкноДолжноЗакрыться` в цикле, закрытие окна.
- [x] T010 [US1] Проверить синтаксис `src/testWindowState.os` командой `oscript -check` (OK, 2026-12-17) и сверить ручной сценарий W1 в `specs/manual-checklist.md` с фактическим поведением примера (пункт W1 не отмечен).

**Checkpoint**: US1 реализован и проверяется отдельно; состояние окна и полноэкранный режим доступны из OneScript.

---

## Phase 4: User Story 2 - Заголовок, иконка, позиция и размеры окна (Priority: P2)

**Goal**: пользователь может задать заголовок, иконку, позицию, монитор, размеры и прозрачность окна, а также узнать позицию и масштаб DPI.

**Independent Test**: после `ИнициализацияОкна` вызвать методы группы и прочитать `ПозицияОкна`, `МасштабDPIОкна`, `ШиринаЭкрана`/`ВысотаЭкрана`; визуально проверить заголовок/иконку/размер/прозрачность.

### Implementation, Example & Documentation for User Story 2

- [x] T011 [US2] Реализовать заголовок и иконки в `src/raylibos/Raylibos.cs`: `УстановитьЗаголовокОкна`/`SetWindowTitle`, `УстановитьИконкуОкна`/`SetWindowIcon`, `УстановитьИконкиОкна`/`SetWindowIcons`; для иконок использовать `ImageWrapper` и `unsafe`-массив `Image` по аналогии с `DrawLineStrip`/`DrawTriangleFan`.
- [x] T012 [US2] Реализовать позицию, монитор, размеры и прозрачность в `src/raylibos/Raylibos.cs`: `УстановитьПозициюОкна`/`SetWindowPosition`, `УстановитьМониторОкна`/`SetWindowMonitor`, `УстановитьМинимальныйРазмерОкна`/`SetWindowMinSize`, `УстановитьМаксимальныйРазмерОкна`/`SetWindowMaxSize`, `УстановитьРазмерОкна`/`SetWindowSize`, `УстановитьПрозрачностьОкна`/`SetWindowOpacity`.
- [x] T013 [US2] Реализовать `ПозицияОкна`/`GetWindowPosition` и `МасштабDPIОкна`/`GetWindowScaleDPI` в `src/raylibos/Raylibos.cs` с возвратом `Vector2` через `COMWrapperContext.Create`.
- [x] T014 [US2] Отобразить `ПозицияОкна` через `ВекторX`/`ВекторY` в `src/testWindowState.os` и задокументировать группу в `README.md` (раздел «Управление окном и мониторами»), включая владение изображениями иконок и числовые флаги.
- [x] T015 [US2] Зафиксировать в `specs/001-window-monitors/contracts/public-api.md` преобразования `Image`/`Vector2`/чисел, владение иконками (вызывающий освобождает через `ВыгрузитьИзображение`) и отсутствие валидации прозрачности/индекса монитора.

**Checkpoint**: US2 реализован; позиция и DPI читаются из OneScript, остальные настройки вызываются без исключений.

---

## Phase 5: User Story 3 - Размеры экрана и параметры мониторов (Priority: P2)

**Goal**: пользователь может узнать размеры экрана/рендера и параметры мониторов.

**Independent Test**: `oscript src/testWindowState.os` выводит размеры экрана/рендера; отдельным вызовом проверяются `КоличествоМониторов`, `ТекущийМонитор` и параметры монитора с валидным индексом.

### Implementation, Example & Documentation for User Story 3

- [x] T016 [US3] Реализовать размеры в `src/raylibos/Raylibos.cs`: `ШиринаЭкрана`/`GetScreenWidth`, `ВысотаЭкрана`/`GetScreenHeight`, `ШиринаРендера`/`GetRenderWidth`, `ВысотаРендера`/`GetRenderHeight`.
- [x] T017 [US3] Реализовать запросы мониторов в `src/raylibos/Raylibos.cs`: `КоличествоМониторов`/`GetMonitorCount`, `ТекущийМонитор`/`GetCurrentMonitor`, `ПозицияМонитора`/`GetMonitorPosition`, `ШиринаМонитора`/`GetMonitorWidth`, `ВысотаМонитора`/`GetMonitorHeight`, `ФизическаяШиринаМонитора`/`GetMonitorPhysicalWidth`, `ФизическаяВысотаМонитора`/`GetMonitorPhysicalHeight`, `ЧастотаОбновленияМонитора`/`GetMonitorRefreshRate`, `ИмяМонитора`/`GetMonitorName` (строка через `GetMonitorName_`).
- [x] T018 [US3] Включить вывод `ШиринаЭкрана`/`ВысотаЭкрана`/`ШиринаРендера`/`ВысотаРендера` в `src/testWindowState.os` и проверить `oscript -check src/testWindowState.os` (OK).
- [x] T019 [US3] Задокументировать размеры и мониторы в `README.md` (включая константы `FLAG_*`); зафиксировать в `specs/001-window-monitors/contracts/public-api.md` строковый результат `ИмяМонитора` и границы индекса монитора.

**Checkpoint**: US3 реализован; размеры экрана/рендера отображаются в примере, мониторы доступны по индексу.

---

## Phase 6: User Story 4 - Буфер обмена и ожидание событий (Priority: P3)

**Goal**: пользователь может записать/прочитать текст буфера обмена и управлять ожиданием событий.

**Independent Test**: после `ИнициализацияОкна` выполнить `УстановитьТекстБуфераОбмена("проверка")` → `ТекстБуфераОбмена()`; вызвать `ВключитьОжиданиеСобытий`/`ОтключитьОжиданиеСобытий` без ошибок.

### Implementation, Example & Documentation for User Story 4

- [x] T020 [US4] Реализовать буфер обмена в `src/raylibos/Raylibos.cs`: `УстановитьТекстБуфераОбмена`/`SetClipboardText`, `ТекстБуфераОбмена`/`GetClipboardText` (строка через `GetClipboardText_`).
- [x] T021 [US4] Реализовать ожидание событий в `src/raylibos/Raylibos.cs`: `ВключитьОжиданиеСобытий`/`EnableEventWaiting`, `ОтключитьОжиданиеСобытий`/`DisableEventWaiting`.
- [x] T022 [US4] Задокументировать буфер обмена и ожидание событий в `README.md`, зафиксировать в `specs/001-window-monitors/contracts/public-api.md` и `plan.md` отсутствие выделенного сценарного примера, зависимость от ОС/окружения и поведение в headless-среде.

**Checkpoint**: US4 реализован; все 44 метода объёма доступны из OneScript.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: сверка контракта, документации, ссылок и границ изменений.

- [x] T023 Зафиксировать в `specs/001-window-monitors/plan.md` раздел Verification с командами `dotnet build src/raylibos/raylibos.csproj`, `oscript -check src/testWindowState.os`, запуском `src/testWindowState.os` и ожидаемыми результатами; проверить наличие актуальной сборки `src/raylibos/bin/Debug/net6.0/raylibos.dll` (2026-12-17 01:43).
- [x] T024 [P] Сверить `specs/001-window-monitors/contracts/public-api.md` с `[ContextMethod]` в `src/raylibos/Raylibos.cs` (44 пары) и с разделами `README.md`; расхождений пар не обнаружено.
- [x] T025 [P] Проверить отсутствие обёрток и задач для `GetClipboardImage`/`GetWindowHandle`: в `src/raylibos/Raylibos.cs` нет `[ContextMethod]` для этих имён, в `tasks.md` нет задач реализации; оба пункта описаны в `plan.md`/`contracts/public-api.md`.
- [x] T026 [P] Проверить ссылки: `grep -RE 'tasks[/]' specs/001-window-monitors/` даёт только `**Migrated From**` в `spec.md`; ссылки на `../manual-checklist.md`, `../013-frame-camera-vr/spec.md` и `../../src/...` корректны.
- [x] T027 Проверить `git status --short`: изменения в рамках миграции находятся только в `specs/001-window-monitors/`; файлы вне write scope и `git add`/`commit` не затрагивались.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей; начинается сразу.
- **Foundational (Phase 2)**: зависит от Setup; блокирует сценарии.
- **User Stories (Phase 3–6)**: все зависят от Foundational; исторически выполнялись в порядке приоритета P1 → P2 → P2 → P3. US2 и US3 независимы от US1 по коду, но используют то же окно и пример.
- **Polish (Phase 7)**: зависит от завершения всех сценариев.

### User Story Dependencies

- **US1 (P1)**: базовая; от неё зависит отображение состояния окна в примере. Не зависит от US2–US4.
- **US2 (P2)**: независим от US1 по методам; использует созданное окно и `ПозицияОкна` для проверки.
- **US3 (P2)**: независим от US1/US2; использует созданное окно; пример `src/testWindowState.os` общий с US1.
- **US4 (P3)**: независим от остальных сценариев; отдельных зависимостей по коду нет.

### Within Each User Story

- Реализация методов в `src/raylibos/Raylibos.cs` → пример/документация → проверка `oscript -check`/ручной сценарий.
- US1: T006–T008 → T009 → T010.
- US2: T011–T013 → T014 → T015.
- US3: T016–T017 → T018 → T019.
- US4: T020–T021 → T022.

### Parallel Opportunities

- Задачи Polish T024, T025, T026 — независимые проверки разных артефактов, помечены `[P]`.
- Внутри одного файла `src/raylibos/Raylibos.cs` задачи реализации не распараллеливаются (общий файл).
- Обновление `README.md` и `src/testWindowState.os` (разные файлы) могло бы выполняться параллельно; в tasks.md они сгруппированы без `[P]`, чтобы сохранить порядок «реализация → пример → документация».

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1 (состояние окна, флаги, переключение режимов) и пример `src/testWindowState.os`.
3. Проверить `oscript -check` и оконный запуск по W1.
4. Остановиться и убедиться, что окно управляется; только после этого расширять объём.

### Incremental Delivery

1. US1 → проверка состояния/полноэкранного режима.
2. US2 → заголовок, иконки, позиция, размеры, прозрачность, DPI.
3. US3 → размеры экрана и мониторы.
4. US4 → буфер обмена и ожидание событий.
5. Polish → сверка контракта, README, ссылок и границ изменений.

### Parallel Team Strategy

При наличии нескольких разработчиков после Foundational:
- разработчик A — US1 и пример `src/testWindowState.os`;
- разработчик B — US2/US3 и документация README;
- разработчик C — US4 и сверка контракта.
Из-за общего файла `src/raylibos/Raylibos.cs` правки методов сериализуются; параллельно безопасны только проверки и подготовка документации.

---

## Notes

- Направление завершено: все задачи отмечены `[x]` по коду, примеру и документации; ручной сценарий W1 в `../manual-checklist.md` остаётся открытым и не считается выполненным.
- `src/testWindowState.os` не покрывает все 44 метода (иконки, мониторы, буфер обмена, ожидание событий, часть состояния окна); это ограничение архива зафиксировано в `plan.md` (Current Implementation State, Risks).
- `GetClipboardImage` отсутствует в raylib-cs 6.0.0, `GetWindowHandle` отложен в `../013-frame-camera-vr/spec.md`; задачи на них не создаются.
- `FLAG_WINDOW_RESIZABLE` в примере выставляется после `ИнициализацияОкна`; поведение может зависеть от платформы (см. W1).
- `[P]` используется только для независимых проверок разных файлов в Phase 7.
- Коммиты в рамках миграции не выполнялись; изменения ограничены `specs/001-window-monitors/`.
