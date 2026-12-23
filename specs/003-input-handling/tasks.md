---
description: "Задачи направления 003 — ввод: клавиатура, мышь, геймпад, касания и жесты (rcore)"
---

# Tasks: Ввод: клавиатура, мышь, геймпад, касания и жесты (003-input-handling)

**Input**: Design documents from `/specs/003-input-handling/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: автоматического тестового фреймворка нет; проверки — `dotnet build`, `oscript -check`, `oscript src/testInput.os` (5 с, безопасный опрос), ручные `src/testKeyDown.os`/`src/testMouse.os` и пункты I1/У1/У2 из `../manual-checklist.md`.

**Organization**: задачи сгруппированы по пользовательским сценариям (US1–US4) в порядке приоритета. Направление завершено: все задачи отмечены `[x]` по коду, примерам и документации; физическая проверка геймпада/тача вынесена в ручной чеклист и не является обязательной задачей реализации.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: может выполняться параллельно (разные файлы, нет зависимостей)
- **[Story]**: пользовательский сценарий из `spec.md` (US1–US4)
- В описании — конкретные методы и пути к файлам; группы методов объединены в задачи

## Path Conventions

- **Single project**: исходники и примеры — `src/`, спецификация — `specs/003-input-handling/`, документация — `README.md`, ручной чеклист — `specs/manual-checklist.md`.
- Публичные методы: `src/raylibos/Raylibos.cs`; примеры: `src/testKeyDown.os`, `src/testMouse.os`, `src/testInput.os`; сборка: `src/raylibos/raylibos.csproj`.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: зафиксировать объём и структуру артефактов Spec Kit.

- [x] T001 Зафиксировать объём направления: 41 C-метод (клавиатура, мышь, геймпад, касания, жесты) и вне-объёмные `GetKeyName`/`SetGamepadVibration`; сверить наличие и сигнатуры с `src/raylibos/Raylibos.cs`, `Raylib-cs.xml` 6.0.0 и нативной raylib 5.5, результат отразить в `specs/003-input-handling/plan.md` и `specs/003-input-handling/contracts/public-api.md`.
- [x] T002 Создать структуру `specs/003-input-handling/`: `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md` по шаблонам `.specify/templates/` и соглашениям `specs/README.md`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: проверить существующий контракт ввода и зафиксировать общие соглашения.

**⚠️ CRITICAL**: без фиксации исторических имён и семантики очередей сценарии нельзя описывать и проверять однозначно.

- [x] T003 Проверить в `src/raylibos/Raylibos.cs` существующие имена ввода и не переименовывать их: `КлавишаНажата`/`IsKeyDown` (удержание), `КнопкаМышиНажата`/`IsMouseButtonPressed`, `ПозицияМыши`/`GetMousePosition`, `ПозицияКолесаМыши`/`GetMouseWheelMove`, `КурсорСкрыт`/`IsCursorHidden`, `ПоказатьКурсор`/`ShowCursor`, `СкрытьКурсор`/`HideCursor`.
- [x] T004 Зафиксировать в `specs/003-input-handling/contracts/public-api.md` преобразования (числовые коды enum, `Vector2` через `ВекторX`/`ВекторY`, строки через `GetGamepadName_`), семантику очередей `GetKeyPressed`/`GetCharPressed` и единицы жестов (секунды/градусы).
- [x] T005 Зафиксировать вне объёма `GetKeyName` (нет в raylib-cs 6.0.0 и нативной 5.5) и `SetGamepadVibration` (нет в raylib-cs 6.0.0, есть в нативной 5.5), а также вынести ручные проверки физического геймпада и тача в `specs/manual-checklist.md` (пункты У1/У2), не создавая задач реализации.

**Checkpoint**: объём, исторические имена и ограничения зафиксированы.

---

## Phase 3: User Story 1 - Клавиатура (Priority: P1) 🎯 MVP

**Goal**: пользователь обрабатывает удержание, нажатие, повтор, отпускание, очереди клавиш/символов и клавишу выхода.

**Independent Test**: `oscript src/testKeyDown.os` (стрелки, события RIGHT) и `oscript src/testInput.os` (5 с: все события, очереди, `SetExitKey`); ручной I1.

### Implementation, Example & Documentation for User Story 1

- [x] T006 [US1] Реализовать клавиатурные события в `src/raylibos/Raylibos.cs`: `КлавишаНажатаОдин`/`IsKeyPressed`, `КлавишаПовторноНажата`/`IsKeyPressedRepeat`, `КлавишаОтпущена`/`IsKeyReleased`, `КлавишаНеНажата`/`IsKeyUp`; существующее `КлавишаНажата`/`IsKeyDown` не менять.
- [x] T007 [US1] Реализовать очереди ввода и клавишу выхода в `src/raylibos/Raylibos.cs`: `ПолучитьНажатуюКлавишу`/`GetKeyPressed`, `ПолучитьВведенныйСимвол`/`GetCharPressed`, `УстановитьКлавишуВыхода`/`SetExitKey`; возврат одного элемента за вызов и 0 при пустой очереди.
- [x] T008 [US1] Подготовить примеры: `src/testKeyDown.os` (удержание стрелок, `КлавишаНажатаОдин`/`КлавишаОтпущена` для RIGHT) и `src/testInput.os` (события A, очереди, `УстановитьКлавишуВыхода(256)`); проверить `oscript -check` для обоих (OK).
- [x] T009 [US1] Задокументировать клавиатуру в `README.md` (раздел «Ввод данных»): семантика исторических имён, очереди по одному элементу до 0, клавиша выхода; зафиксировать пары в `specs/003-input-handling/contracts/public-api.md`.

**Checkpoint**: US1 реализован; события и очереди доступны и вызываются в примерах.

---

## Phase 4: User Story 2 - Мышь (Priority: P1)

**Goal**: пользователь отслеживает кнопки, координаты, смещение, колесо и настраивает позицию/смещение/масштаб/форму курсора.

**Independent Test**: `oscript src/testMouse.os` (движение, кнопки, `H` — скрыть/показать курсор) и `oscript src/testInput.os` (кнопки, координаты, смещение, колесо, настройки); ручной I1.

### Implementation, Example & Documentation for User Story 2

- [x] T010 [US2] Реализовать кнопки мыши в `src/raylibos/Raylibos.cs`: `КнопкаМышиЗажата`/`IsMouseButtonDown`, `КнопкаМышиОтпущена`/`IsMouseButtonReleased`, `КнопкаМышиНеНажата`/`IsMouseButtonUp`; существующее `КнопкаМышиНажата`/`IsMouseButtonPressed` не менять.
- [x] T011 [US2] Реализовать координаты, смещение и колесо в `src/raylibos/Raylibos.cs`: `МышьX`/`GetMouseX`, `МышьY`/`GetMouseY`, `СмещениеМыши`/`GetMouseDelta` (`Vector2`), `КолесоМышиВектор`/`GetMouseWheelMoveV` (`Vector2`); существующие `ПозицияМыши`/`ПозицияКолесаМыши` не менять.
- [x] T012 [US2] Реализовать настройки мыши и курсора в `src/raylibos/Raylibos.cs`: `УстановитьПозициюМыши`/`SetMousePosition`, `УстановитьСмещениеМыши`/`SetMouseOffset`, `УстановитьМасштабМыши`/`SetMouseScale`, `УстановитьКурсорМыши`/`SetMouseCursor`.
- [x] T013 [US2] Подготовить/проверить примеры: `src/testMouse.os` (позиция, кнопки, `СкрытьКурсор`/`ПоказатьКурсор`/`КурсорСкрыт` по `H`) и `src/testInput.os` (кнопки, координаты, колесо, `УстановитьСмещениеМыши(0,0)`/`УстановитьМасштабМыши(1,1)`/`УстановитьКурсорМыши(0)`); проверить `oscript -check` (OK).
- [x] T014 [US2] Задокументировать мышь в `README.md` (раздел «Ввод данных») и зафиксировать в `specs/003-input-handling/contracts/public-api.md` семантику `СмещениеМыши` (за кадр), влияние offset/scale, отличие `УстановитьКурсорМыши` от видимости/захвата курсора.

**Checkpoint**: US2 реализован; мышь и настройки курсора доступны, примеры проходят `-check`.

---

## Phase 5: User Story 3 - Геймпад (Priority: P2)

**Goal**: пользователь безопасно опрашивает геймпад: доступность, имя, кнопки, оси, раскладку.

**Independent Test**: `oscript src/testInput.os` опрашивает геймпад только после `ГеймпадДоступен`; реальные нажатия/оси — вручную по У1.

### Implementation, Example & Documentation for User Story 3

- [x] T015 [US3] Реализовать базовый опрос геймпада в `src/raylibos/Raylibos.cs`: `ГеймпадДоступен`/`IsGamepadAvailable`, `ИмяГеймпада`/`GetGamepadName` (через `GetGamepadName_`), `КоличествоОсейГеймпада`/`GetGamepadAxisCount`, `ОсьГеймпада`/`GetGamepadAxisMovement`, `ПоследняяКнопкаГеймпада`/`GetGamepadButtonPressed`.
- [x] T016 [US3] Реализовать кнопки и раскладку геймпада в `src/raylibos/Raylibos.cs`: `КнопкаГеймпадаНажата`/`IsGamepadButtonPressed`, `КнопкаГеймпадаЗажата`/`IsGamepadButtonDown`, `КнопкаГеймпадаОтпущена`/`IsGamepadButtonReleased`, `КнопкаГеймпадаНеНажата`/`IsGamepadButtonUp`, `УстановитьРаскладкуГеймпада`/`SetGamepadMappings`.
- [x] T017 [US3] Включить в `src/testInput.os` безопасный опрос геймпада: чтение имени, осей и последней кнопки только внутри `Если Рейлиб.ГеймпадДоступен(0)`; проверить `oscript -check` (OK).
- [x] T018 [US3] Задокументировать геймпад в `README.md` (раздел «Геймпад, тач и жесты»), зафиксировать в контракте коды/типы `GamepadButton`/`GamepadAxis`, возврат `SetGamepadMappings` и условие «сначала `ГеймпадДоступен`»; отметить, что физическая проверка — У1 в `../manual-checklist.md`.

**Checkpoint**: US3 реализован; опрос геймпада безопасен без устройства, ручная проверка вынесена в чеклист.

---

## Phase 6: User Story 4 - Касания и жесты (Priority: P3)

**Goal**: пользователь получает данные касаний и параметры распознанных жестов; единицы измерения зафиксированы корректно.

**Independent Test**: `oscript src/testInput.os` выводит количество касаний, последний жест и параметры; физические касания/жесты — вручную по У2.

### Implementation, Example & Documentation for User Story 4

- [x] T019 [US4] Реализовать касания в `src/raylibos/Raylibos.cs`: `КасаниеX`/`GetTouchX`, `КасаниеY`/`GetTouchY`, `ПозицияКасания`/`GetTouchPosition` (`Vector2`), `ИдентификаторКасания`/`GetTouchPointId`, `КоличествоКасаний`/`GetTouchPointCount`.
- [x] T020 [US4] Реализовать управление и базовые жесты в `src/raylibos/Raylibos.cs`: `УстановитьДоступныеЖесты`/`SetGesturesEnabled`, `ЖестОбнаружен`/`IsGestureDetected`, `ПоследнийЖест`/`GetGestureDetected`, `ВремяУдержанияЖеста`/`GetGestureHoldDuration`.
- [x] T021 [US4] Реализовать векторы и углы жестов в `src/raylibos/Raylibos.cs`: `ВекторПеретаскиванияЖеста`/`GetGestureDragVector`, `УголПеретаскиванияЖеста`/`GetGestureDragAngle`, `ВекторМасштабированияЖеста`/`GetGesturePinchVector`, `УголМасштабированияЖеста`/`GetGesturePinchAngle`.
- [x] T022 [US4] Включить в `src/testInput.os` опрос касаний и жестов: `УстановитьДоступныеЖесты(1)` (TAP), проверка `КоличествоКасаний > 0` перед обращением по индексу, чтение всех параметров жестов; проверить `oscript -check` (OK).
- [x] T023 [US4] Зафиксировать фактические единицы жестов в `specs/003-input-handling/plan.md` и `contracts/public-api.md`: `ВремяУдержанияЖеста` — секунды (подтверждено анализом `GetGestureHoldDuration` в `libraylib.5.5.0.dylib` и `basic_api.md`), углы — градусы; отметить историческое расхождение с прежним `README.md`, XML-документацией биндинга и старой карточкой (миллисекунды). `README.md` исправлен в ходе миграции 2026-12-17 (теперь секунды); XML-документация `Raylib-cs` остаётся внешней и не правится.

**Checkpoint**: US4 реализован; данные касаний и жестов доступны, единицы измерения зафиксированы.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: сверка контракта, документации, ручных пунктов, ссылок и границ изменений.

- [x] T024 Зафиксировать в `specs/003-input-handling/plan.md` раздел Verification с командами `dotnet build`, `oscript -check` для трёх примеров, запуском `testInput.os`/`testKeyDown.os`/`testMouse.os` и ожидаемыми результатами; проверить наличие `src/raylibos/bin/Debug/net6.0/raylibos.dll` (2026-12-17 01:43).
- [x] T025 [P] Проверить `oscript -check src/testKeyDown.os`, `oscript -check src/testMouse.os`, `oscript -check src/testInput.os` (все OK, 2026-12-17); зафиксировать, что оконные запуски и визуальная приёмка в рамках миграции не выполнялись.
- [x] T026 [P] Сверить `specs/003-input-handling/contracts/public-api.md` с `[ContextMethod]` в `src/raylibos/Raylibos.cs` (41 пара) и с `README.md` (включая исправленные единицы `ВремяУдержанияЖеста` — секунды); проверить, что `GetKeyName`/`SetGamepadVibration` не обёрнуты и не являются задачами.
- [x] T027 [P] Сверить ручные пункты I1, У1, У2 в `specs/manual-checklist.md` со спецификацией; убедиться, что они не отмечены `[x]` и не превращены в обязательные задачи реализации.
- [x] T028 Проверить `git status --short`: собственные изменения в рамках миграции находятся только в `specs/003-input-handling/`; `README.md` исправлен лидом в ходе миграции (единицы `ВремяУдержанияЖеста`); `src/`, `examples/`, `dependency/`, `resources/` не затрагивались; `git add`/`commit` не выполнялись.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей.
- **Foundational (Phase 2)**: зависит от Setup; блокирует сценарии.
- **User Stories (Phase 3–6)**: все зависят от Foundational; исторически в порядке P1 → P1 → P2 → P3. US1 и US2 совместно используют `src/testInput.os`.
- **Polish (Phase 7)**: после всех сценариев.

### User Story Dependencies

- **US1 (P1)**: клавиатура; не зависит от мыши/геймпада/жестов; опирается на историческое `КлавишаНажата`.
- **US2 (P1)**: мышь; независим от US1 по методам; пример `src/testInput.os` общий; опирается на существующие методы видимости курсора.
- **US3 (P2)**: геймпад; независим; требует проверки `ГеймпадДоступен`; физическая приёмка — У1.
- **US4 (P3)**: касания и жесты; независим; требует проверки `КоличествоКасаний`; физическая приёмка — У2; единицы зафиксированы в T023.

### Within Each User Story

- US1: T006–T007 → T008 → T009.
- US2: T010–T012 → T013 → T014.
- US3: T015–T016 → T017 → T018.
- US4: T019–T021 → T022 → T023.

### Parallel Opportunities

- Задачи Polish T025, T026, T027 — независимые проверки разных артефактов, помечены `[P]`.
- Правки в общем файле `src/raylibos/Raylibos.cs` не распараллеливаются.
- Документация (`README.md`) и примеры (`src/test*.os`) — разные файлы, но в списке сгруппированы последовательно «реализация → пример → документация».

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1 (клавиатура) и проверить на `src/testKeyDown.os`/`src/testInput.os`.
3. Убедиться в корректности событий и очередей; только после этого добавлять мышь и остальные группы.

### Incremental Delivery

1. US1 → клавиатура.
2. US2 → мышь и настройки курсора.
3. US3 → геймпад (с проверкой У1 при наличии устройства).
4. US4 → касания и жесты (с проверкой У2 при наличии устройства).
5. Polish → сверка контракта, единиц, чеклиста и ссылок.

### Parallel Team Strategy

После Foundational: разработчик A — US1/US2 и примеры; разработчик B — US3/US4 и документация; проверки T025–T027 — параллельно. Правки `src/raylibos/Raylibos.cs` сериализуются; физические проверки У1/У2 выполняются человеком при наличии оборудования.

---

## Notes

- Направление завершено: все задачи `[x]`; `GetKeyName` и `SetGamepadVibration` отсутствуют в raylib-cs 6.0.0 — вне объёма, задачи не создаются.
- Физическая проверка геймпада/тача — в `../manual-checklist.md` (У1/У2), не в обязательных задачах; `src/testInput.os` лишь безопасно опрашивает устройства и не отображает значения кнопок/осей.
- **Расхождение единиц:** `ВремяУдержанияЖеста` фактически возвращает секунды, а не миллисекунды (см. T023); `README.md` исправлен в ходе миграции 2026-12-17, XML-документация биндинга остаётся устаревшей.
- Исторические имена: `КлавишаНажата` = `IsKeyDown` (удержание), `КлавишаНажатаОдин` = `IsKeyPressed` (один кадр); не путать.
- `[P]` используется только для независимых проверок в Phase 7.
- Коммиты в рамках миграции не выполнялись.
