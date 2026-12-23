---
description: "Задачи направления 002 — тайминг, курсор, random, misc (rcore)"
---

# Tasks: Тайминг, курсор, случайные значения и служебные функции (002-timing-cursor-misc)

**Input**: Design documents from `/specs/002-timing-cursor-misc/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: автоматического тестового фреймворка нет; роль проверок выполняют `dotnet build`, `oscript -check`, самопроверяющийся `src/testTiming.os` и отдельные ручные проверки скриншота/URL.

**Organization**: задачи сгруппированы по пользовательским сценариям (US1–US3) в порядке приоритета. Направление завершено: все задачи отмечены `[x]` по коду, примеру и документации; `LoadRandomSequence`/`UnloadRandomSequence` — вне объёма («по потребности»), задачи на них не создаются.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: может выполняться параллельно (разные файлы, нет зависимостей)
- **[Story]**: пользовательский сценарий из `spec.md` (US1, US2, US3)
- В описании — конкретные методы и пути к файлам; группы методов объединены в задачи

## Path Conventions

- **Single project**: исходники и примеры — `src/`, спецификация — `specs/002-timing-cursor-misc/`, документация — `README.md`.
- Публичные методы: `src/raylibos/Raylibos.cs`; пример: `src/testTiming.os`; сборка: `src/raylibos/raylibos.csproj`.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: зафиксировать объём и структуру артефактов Spec Kit.

- [x] T001 Зафиксировать объём направления: 11 C-методов (курсор, тайминг, `SetRandomSeed`, `TakeScreenshot`, `SetConfigFlags`, `OpenURL`) и вне-объёмные `LoadRandomSequence`/`UnloadRandomSequence`; сверить наличие и сигнатуры с `src/raylibos/Raylibos.cs` и `Raylib-cs.xml` 6.0.0, отразить в `specs/002-timing-cursor-misc/plan.md` и `specs/002-timing-cursor-misc/contracts/public-api.md`.
- [x] T002 Создать структуру `specs/002-timing-cursor-misc/`: `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md` по шаблонам `.specify/templates/` и соглашениям `specs/README.md`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: проверить совместимость с существующими методами и зафиксировать общие ограничения.

**⚠️ CRITICAL**: без проверки существующих имён и порядка вызовов нельзя безопасно описывать сценарии.

- [x] T003 Проверить в `src/raylibos/Raylibos.cs` отсутствие конфликтов с существующими `ПоказатьКурсор`/`ShowCursor`, `СкрытьКурсор`/`HideCursor`, `КурсорСкрыт`/`IsCursorHidden`, `Случайное`/`GetRandomValue`, `УстановитьЧастотуКадров`/`SetTargetFPS`, `ПоказатьFPS`/`DrawFPS`; существующие пары не переименовывать.
- [x] T004 Зафиксировать в `specs/002-timing-cursor-misc/contracts/public-api.md` преобразования (`float`/`double` → Число, `uint` seed с проверкой диапазона, флаги `int` → `ConfigFlags`), владение (окно закрывается `ЗакрытьОкно`, GPU-ресурсов нет) и граничные случаи.
- [x] T005 Зафиксировать порядок вызова в `specs/002-timing-cursor-misc/plan.md`: `УстановитьФлагиКонфигурации` до `ИнициализацияОкна`, остальные методы после; `LoadRandomSequence`/`UnloadRandomSequence` вынесены вне объёма как «по потребности».

**Checkpoint**: объём, имена и ограничения зафиксированы.

---

## Phase 3: User Story 1 - Измерять время кадра, FPS и делать паузы (Priority: P1) 🎯 MVP

**Goal**: пользователь получает `ВремяКадра`, `ВремяРаботы`, `ТекущийFPS` и `Подождать` для физики/анимации и диагностики.

**Independent Test**: `oscript src/testTiming.os` (~5 с, нужен GUI): вывод времени/FPS, рост `ВремяРаботы` после `Подождать(0.02)`, проверка `ВремяКадра > 0` и `ТекущийFPS > 0`, штатное закрытие.

### Implementation, Example & Documentation for User Story 1

- [x] T006 [US1] Реализовать тайминг и паузу в `src/raylibos/Raylibos.cs`: `ВремяКадра`/`GetFrameTime`, `ВремяРаботы`/`GetTime` (возврат `decimal`), `ТекущийFPS`/`GetFPS`, `Подождать`/`WaitTime` (приём числа, приведение к `double`).
- [x] T007 [US1] Подготовить `src/testTiming.os`: `УстановитьЧастотуКадров(60)`, замер `ВремяРаботы` до/после `Подождать(0.02)` с проверкой роста, цикл до 5 секунд с выводом `ВремяКадра`/`ВремяРаботы`/`ТекущийFPS`, флаги `ПолученКадр`/`ПолученFPS`, исключение при сбое, `ЗакрытьОкно`.
- [x] T008 [US1] Задокументировать тайминг, FPS и паузу в `README.md` (раздел «Дополнительные функции»), указав единицы (секунды) и применение `ВремяКадра` для движения, не зависящего от FPS; зафиксировать пары в `specs/002-timing-cursor-misc/contracts/public-api.md`.
- [x] T009 [US1] Проверить синтаксис `src/testTiming.os` командой `oscript -check` (OK, 2026-12-17); зафиксировать, что оконный запуск и визуальная проверка в рамках миграции не выполнялись.

**Checkpoint**: US1 реализован и самопроверяется в `src/testTiming.os`.

---

## Phase 4: User Story 2 - Управлять захватом курсора и проверять его положение (Priority: P2)

**Goal**: пользователь может захватить/освободить курсор (`ВключитьКурсор`/`ОтключитьКурсор`) и проверить `КурсорНаЭкране`, не путая это с видимостью.

**Independent Test**: `oscript src/testTiming.os` вызывает `ОтключитьКурсор`/`ВключитьКурсор` и выводит `КурсорНаЭкране`; визуально проверить захват/освобождение курсора.

### Implementation, Example & Documentation for User Story 2

- [x] T010 [US2] Реализовать группу курсора в `src/raylibos/Raylibos.cs`: `ВключитьКурсор`/`EnableCursor`, `ОтключитьКурсор`/`DisableCursor`, `КурсорНаЭкране`/`IsCursorOnScreen`.
- [x] T011 [US2] Включить в `src/testTiming.os` вызовы `ОтключитьКурсор`/`ВключитьКурсор` и вывод `КурсорНаЭкране` каждый кадр.
- [x] T012 [US2] Зафиксировать в `README.md` и `specs/002-timing-cursor-misc/contracts/public-api.md` различие `ВключитьКурсор`/`ОтключитьКурсор` (захват ввода) и `ПоказатьКурсор`/`СкрытьКурсор` (видимость); указать, что `КурсорСкрыт` проверяет видимость.
- [x] T013 [US2] Проверить, что существующие `ПоказатьКурсор`/`СкрытьКурсор`/`КурсорСкрыт` не изменены и по-прежнему используются в `src/testMouse.os`; проверить `oscript -check src/testMouse.os` (OK).

**Checkpoint**: US2 реализован; семантика захвата и видимости разделена и задокументирована.

---

## Phase 5: User Story 3 - Задавать seed, флаги окна, делать скриншоты и открывать URL (Priority: P3)

**Goal**: пользователь может задать seed, флаги конфигурации до создания окна, сохранить скриншот и открыть URL.

**Independent Test**: `oscript src/testTiming.os` проверяет детерминизм seed `4294967295` и предоконный `УстановитьФлагиКонфигурации(4)`; `СделатьСкриншот` — отдельным оконным запуском из временного каталога; `ОткрытьURL` — вручную, не автоматически.

### Implementation, Example & Documentation for User Story 3

- [x] T014 [US3] Реализовать `УстановитьЗерноСлучайныхЧисел`/`SetRandomSeed` в `src/raylibos/Raylibos.cs`: проверка целочисленности и диапазона `0..4294967295`, приведение к `uint`, `ArgumentOutOfRangeException` для недопустимых значений.
- [x] T015 [US3] Реализовать `СделатьСкриншот`/`TakeScreenshot`, `УстановитьФлагиКонфигурации`/`SetConfigFlags` (приведение `int` к `ConfigFlags`), `ОткрытьURL`/`OpenURL` в `src/raylibos/Raylibos.cs`.
- [x] T016 [US3] В `src/testTiming.os` проверить детерминизм seed (включая `4294967295`), вызвать `УстановитьФлагиКонфигурации(4)` до `ИнициализацияОкна`, не вызывать `ОткрытьURL` автоматически.
- [x] T017 [US3] Задокументировать seed, флаги, скриншот (сохранение в текущем рабочем каталоге даже при полном пути), URL и ограничения в `README.md` и `specs/002-timing-cursor-misc/contracts/public-api.md`; зафиксировать отсутствие автоматического примера для скриншота/URL и вынести `LoadRandomSequence`/`UnloadRandomSequence` вне объёма.

**Checkpoint**: US3 реализован; все 11 методов объёма доступны из OneScript.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: сверка контракта, документации, ссылок и границ изменений.

- [x] T018 Зафиксировать в `specs/002-timing-cursor-misc/plan.md` раздел Verification с командами `dotnet build src/raylibos/raylibos.csproj`, `oscript -check src/testTiming.os`, запуском `src/testTiming.os` и ожидаемыми результатами; проверить наличие `src/raylibos/bin/Debug/net6.0/raylibos.dll` (2026-12-17 01:43).
- [x] T019 [P] Сверить `specs/002-timing-cursor-misc/contracts/public-api.md` с `[ContextMethod]` в `src/raylibos/Raylibos.cs` (11 пар) и с `README.md`; проверить, что `LoadRandomSequence`/`UnloadRandomSequence` не обёрнуты и не являются задачами.
- [x] T020 [P] Проверить ссылки: `grep -RE 'tasks[/]' specs/002-timing-cursor-misc/` даёт только `**Migrated From**` в `spec.md`; ссылки на `../manual-checklist.md`, `../../src/...`, `../../README.md` корректны.
- [x] T021 [P] Проверить, что существующие `ПоказатьКурсор`, `СкрытьКурсор`, `КурсорСкрыт`, `Случайное`, `УстановитьЧастотуКадров`, `ПоказатьFPS` не переименованы; при необходимости сослаться на них в примечаниях `plan.md`.
- [x] T022 Проверить `git status --short`: изменения в рамках миграции находятся только в `specs/002-timing-cursor-misc/`; файлы вне write scope, `dependency/` и `resources/` не затрагивались; `git add`/`commit` не выполнялись.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей.
- **Foundational (Phase 2)**: зависит от Setup; блокирует сценарии.
- **User Stories (Phase 3–5)**: все зависят от Foundational; исторически в порядке P1 → P2 → P3. US1 и US2 совместно используют `src/testTiming.os`; US3 добавляет в него проверки seed/флагов.
- **Polish (Phase 6)**: после всех сценариев.

### User Story Dependencies

- **US1 (P1)**: базовая; использует окно и `src/testTiming.os`; не зависит от US2/US3.
- **US2 (P2)**: независим по методам; проверяется в том же `src/testTiming.os`; опирается на существующие методы видимости курсора.
- **US3 (P3)**: независим по методам; проверка seed/флагов встраивается в `src/testTiming.os`; `СделатьСкриншот`/`ОткрытьURL` проверяются отдельно вручную.

### Within Each User Story

- US1: T006 → T007 → T008 → T009.
- US2: T010 → T011 → T012 → T013.
- US3: T014–T015 → T016 → T017.

### Parallel Opportunities

- Задачи Polish T019, T020, T021 — независимые проверки разных артефактов, помечены `[P]`.
- Реализация методов в общем файле `src/raylibos/Raylibos.cs` не распараллеливается.
- Документация и пример (разные файлы) могли обновляться параллельно; в списке сгруппированы последовательно «реализация → пример → документация».

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1 (тайминг, FPS, пауза) и `src/testTiming.os`.
3. Проверить `oscript -check` и оконный запуск; убедиться в росте времени и ненулевых значениях.
4. Только после этого добавлять курсор и вспомогательные функции.

### Incremental Delivery

1. US1 → тайминг и паузы.
2. US2 → захват курсора и `КурсорНаЭкране`.
3. US3 → seed, флаги, скриншот, URL.
4. Polish → сверка контракта, README, ссылок, границ.

### Parallel Team Strategy

После Foundational: разработчик A — US1 и пример; разработчик B — US2/US3 и документация; проверки T019–T021 — параллельно. Правки `src/raylibos/Raylibos.cs` сериализуются.

---

## Notes

- Направление завершено: все задачи `[x]`; `LoadRandomSequence`/`UnloadRandomSequence` — вне объёма («по потребности»), не открытая задача.
- `СделатьСкриншот` и `ОткрытьURL` не покрыты автоматическим примером: первый проверялся отдельным оконным запуском из временного каталога (по данным карточки), второй намеренно не вызывается; это отражено в `plan.md`/`contracts/public-api.md`.
- Особенность `TakeScreenshot` (сохранение в текущем рабочем каталоге даже при полном пути) — из данных карточки и README; в миграции повторно не проверялась.
- Отдельного ручного пункта для 002 в `../manual-checklist.md` нет; визуальная проверка захвата курсора не отслеживается чеклистом.
- `[P]` используется только для независимых проверок в Phase 6.
- Коммиты в рамках миграции не выполнялись.
