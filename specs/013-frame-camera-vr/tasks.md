---

description: "Задачи направления 013: ручной кадр, камера Pro и VR"

---

# Tasks: Ручной кадр, камера Pro и VR

**Input**: Design documents from `/specs/013-frame-camera-vr/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os` (логические проверки и авто-закрытие окна), `dotnet build`, `oscript -check` и ручная приёмка по `specs/manual-checklist.md`. Все задачи открыты (`[ ]`), так как реализация направления не начата.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета. US2 (ручной кадр) зависит от отдельного решения по нативной сборке, US3 (дескриптор окна) — от конкретного сценария, US4 (VR) — от оборудования/симулятора.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`, `US4`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — публичный контракт и преобразования; `src/test*.os` — примеры; `specs/013-frame-camera-vr/` — артефакты Spec Kit; `README.md` — пользовательская документация; `specs/manual-checklist.md` — ручная приёмка; `dependency/` — нативная библиотека (не изменяется в рамках направления).

## Phase 1: Setup

**Purpose**: подтвердить исходное состояние, наличие методов в биндинге и блокер ручного кадра.

- [ ] T001 [P] Проверить состояние репозитория и сборку: `git status --short`, `dotnet build src/raylibos/raylibos.csproj`; убедиться, что `grep -n "UpdateCameraPro\|SwapScreenBuffer\|PollInputEvents\|GetWindowHandle\|VrDeviceInfo\|VrStereoConfig" src/raylibos/Raylibos.cs` не даёт совпадений, и зафиксировать результат.
- [ ] T002 [P] Перепроверить по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и таблице методов `Raylib-cs.dll`, а также по экспортам `dependency/MacOS/libraylib.dylib` и `dependency/Linux/libraylib.so.5.5.0` наличие `UpdateCameraPro`, `SwapScreenBuffer`, `PollInputEvents`, `GetWindowHandle`, `LoadVrStereoConfig`, `BeginVrStereoMode`, `EndVrStereoMode`, `UnloadVrStereoConfig`; подтвердить, что поставляемая нативная 5.5.0 собрана без `SUPPORT_CUSTOM_FRAME_CONTROL` (`EndDrawing` сам делает swap+poll), и зафиксировать это в `specs/013-frame-camera-vr/plan.md` и контракте.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: фиксация имён и правил преобразований, общих для историй.

- [ ] T003 Выбрать русские имена и проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md` (кандидаты: `ОбновитьКамеруPro`/`UpdateCameraPro`, `ПоменятьБуферыЭкрана`/`SwapScreenBuffer`, `ОпросСобытийВвода`/`PollInputEvents`, `ПолучитьДескрипторОкна`/`GetWindowHandle`, `ЗагрузитьКонфигурациюVR`/`LoadVrStereoConfig`, `НачатьРежимVR`/`BeginVrStereoMode`, `ЗакончитьРежимVR`/`EndVrStereoMode`, `ВыгрузитьКонфигурациюVR`/`UnloadVrStereoConfig`, `НовыйVrDeviceInfo`/`NewVrDeviceInfo`); зафиксировать пары в `specs/013-frame-camera-vr/contracts/public-api.md`.
- [ ] T004 Зафиксировать в `specs/013-frame-camera-vr/contracts/public-api.md` правила преобразований: для `UpdateCameraPro` используется существующий `IValueToCamera3D`; для VR — `VrDeviceInfo` (конструктор) и `VrStereoConfig` как `IValue`; для `GetWindowHandle` — числовое значение (`IntPtr.ToInt64()`) без владения; сырые указатели не возвращаются.

**Checkpoint**: имена и правила преобразований зафиксированы; можно начинать US1.

---

## Phase 3: User Story 1 - Камера Pro: движение, поворот и зум векторами (Priority: P1) 🎯 MVP

**Goal**: `UpdateCameraPro` возвращает новую камеру по векторам движения/поворота и зуму, не мутируя входное значение и не опрашивая ввод; пример и документация готовы.

**Independent Test**: `oscript src/testCameraPro.os` — скриптовое движение/поворот/зум меняют возвращённую камеру (проекция контрольной точки через `МирНаЭкран3D`), нулевые аргументы не меняют камеру, исходная переменная не мутируется, окно закрывается автоматически; визуальная проверка — `specs/manual-checklist.md`.

- [ ] T005 [US1] Реализовать в `src/raylibos/Raylibos.cs` `UpdateCameraPro`: принять камеру (существующий `IValueToCamera3D`), `Vector3 movement`, `Vector3 rotation`, число `zoom`; вызвать `Raylib.UpdateCameraPro(ref camera, ...)`, вернуть новую `Camera3D` через `COMWrapperContext.Create`, не изменяя входной `IValue`; зафиксировать семантику осей в комментарии/контракте.
- [ ] T006 [US1] Создать `src/testCameraPro.os`: окно, камера через `НоваяКамера3D`, сценарий со скриптовым движением/поворотом/зумом; проверка изменения камеры через проекцию фиксированной мировой точки (`МирНаЭкран3D` до/после), проверка нулевых аргументов (проекция не меняется), проверка неизменности исходной переменной до присваивания; отрисовка сцены, авто-закрытие окна.
- [ ] T007 [P] [US1] Обновить `README.md` разделом о `UpdateCameraPro`: пара имён, семантика `movement`/`rotation`/`zoom`, возврат новой камеры и необходимость присваивания, отличие от `ОбновитьКамеру(camera, mode)`, пример вызова.
- [ ] T008 [P] [US1] Дополнить `specs/manual-checklist.md` сценарием визуальной проверки `src/testCameraPro.os` (ожидаемое движение/поворот/зум, авто-закрытие, действия наблюдателя).

**Checkpoint**: `UpdateCameraPro` работает и проверен; US1 готова независимо от ручного кадра, `GetWindowHandle` и VR.

---

## Phase 4: User Story 2 - Ручное управление кадром (Priority: P2)

**Goal**: при отдельном решении о нативной сборке с `SUPPORT_CUSTOM_FRAME_CONTROL` доступны `SwapScreenBuffer`/`PollInputEvents` и демо ручного цикла; на текущей сборке обёртки не публикуются и блокер задокументирован.

**Independent Test**: `oscript src/testFrameControl.os` на сборке с `SUPPORT_CUSTOM_FRAME_CONTROL` — ручной цикл отображает кадр, опрашивает ввод и закрывает окно без двойного обмена/опроса; на текущей сборке пример не запускается, ограничение зафиксировано.

- [ ] T009 [US2] Исследовать и принять отдельное решение о нативной сборке raylib с `SUPPORT_CUSTOM_FRAME_CONTROL` (оценка пересборки `dependency/` для всех платформ и влияния на существующие примеры); зафиксировать решение и условия в `specs/013-frame-camera-vr/plan.md` и `contracts/public-api.md`; без положительного решения US2 остаётся открытой, `dependency/` в рамках направления не изменяется.
- [ ] T010 [US2] После положительного решения T009 реализовать в `src/raylibos/Raylibos.cs` `SwapScreenBuffer` и `PollInputEvents`; задокументировать, что они применяются только в сборке с `SUPPORT_CUSTOM_FRAME_CONTROL`, не смешиваются с `EndDrawing` и не дают ручного режима на текущей 5.5.0.
- [ ] T011 [US2] Создать `src/testFrameControl.os` (только для сборки с `SUPPORT_CUSTOM_FRAME_CONTROL`): ограниченный по времени пример, сравнивающий обычный цикл (`НачатьОтрисовку`/`ЗакончитьОтрисовку`) и ручной (`НачатьОтрисовку`, отрисовка, `SwapScreenBuffer`, `PollInputEvents`), обновление клавиатуры, корректное закрытие окна и тайминг; предусмотреть явный отказ/сообщение на сборке без флага.
- [ ] T012 [P] [US2] Обновить `README.md` и `specs/manual-checklist.md` (У3): при реализации — порядок вызовов, предупреждение о нативной сборке и двойном обмене/опросе; при отсутствии решения — явная запись, что ручной кадр вне объёма на текущей сборке.

**Checkpoint**: ручной кадр либо реализован и проверен на подходящей сборке, либо явно заблокирован и задокументирован; двойного обмена/опроса нет.

---

## Phase 5: User Story 3 - Нативный дескриптор окна (Priority: P3)

**Goal**: при конкретном сценарии платформенной интеграции `GetWindowHandle` возвращает числовое значение дескриптора с правилами жизни; без сценария метод не публикуется.

**Independent Test**: `oscript src/testWindowHandle.os` (при сценарии) — после `ИнициализацияОкна` дескриптор ненулевой, после `ЗакрытьОкно` не используется; окно закрывается. Без сценария — метод не публикуется, ограничение зафиксировано.

- [ ] T013 [US3] Определить и зафиксировать в `specs/013-frame-camera-vr/contracts/public-api.md` конкретный сценарий интеграции и контракт `GetWindowHandle`: числовое значение (`IntPtr.ToInt64()`), без передачи владения, действительно только при живом окне, платформенно-специфично (`HWND`/`NSWindow*`/`Display*`), не освобождается, не используется после `ЗакрытьОкно`; при отсутствии сценария метод не публикуется.
- [ ] T014 [US3] При принятом сценарии реализовать в `src/raylibos/Raylibos.cs` `GetWindowHandle` с возвратом числового значения (без сырого указателя-объекта) и документированием времени жизни.
- [ ] T015 [US3] При принятом сценарии создать `src/testWindowHandle.os`: после `ИнициализацияОкна` получить ненулевой дескриптор, вывести его, закрыть окно и не использовать дескриптор после закрытия; авто-закрытие окна. При отказе от сценария задачу не выполнять и зафиксировать отказ в контракте.
- [ ] T016 [P] [US3] Обновить `README.md` (при реализации) разделом о `GetWindowHandle`: платформенные типы, время жизни, запрет освобождения и использования после закрытия; при отказе — зафиксировать отсутствие метода в разделе ограничений.

**Checkpoint**: дескриптор окна либо опубликован с явным контрактом и проверен, либо осознанно не публикуется.

---

## Phase 6: User Story 4 - VR-стереорендеринг (Priority: P4)

**Goal**: при наличии VR-оборудования/симулятора доступны конструктор `VrDeviceInfo`, загрузка конфигурации стерео, стерео-цикл и корректная выгрузка.

**Independent Test**: `oscript src/testVrStereo.os` на совместимом устройстве/симуляторе — стерео-цикл отображает сцену, конфигурация выгружается ровно один раз после `EndVrStereoMode` и до `ЗакрытьОкно`; без оборудования пример не запускается, У3 остаётся открытым.

- [ ] T017 [US4] Реализовать в `src/raylibos/Raylibos.cs` вспомогательный конструктор `VrDeviceInfo` (например, `НовыйVrDeviceInfo`): принять `HResolution`, `VResolution`, `HScreenSize`, `VScreenSize`, `VScreenCenter`, `EyeToScreenDistance`, `LensSeparationDistance`, `InterpupillaryDistance`, массивы `LensDistortionValues[4]` и `ChromaAbCorrection[4]`; возвращать `VrDeviceInfo` как `IValue`; точный набор параметров/значений по умолчанию зафиксировать в контракте.
- [ ] T018 [US4] Реализовать в `src/raylibos/Raylibos.cs` `LoadVrStereoConfig`, `BeginVrStereoMode`, `EndVrStereoMode`, `UnloadVrStereoConfig` с преобразованиями `VrDeviceInfo`/`VrStereoConfig`; порядок: загрузка → `BeginVrStereoMode` → отрисовка → `EndVrStereoMode` → `UnloadVrStereoConfig` (ровно один раз) → `ЗакрытьОкно`; параметры не валидируются, VR не эмулируется.
- [ ] T019 [US4] Создать `src/testVrStereo.os`: параметры `VrDeviceInfo`, `LoadVrStereoConfig`, несколько кадров `BeginVrStereoMode`/`EndVrStereoMode`, выгрузка конфигурации ровно один раз до `ЗакрытьОкно`, выход по Esc/таймеру; запуск только при наличии совместимого VR-устройства/симулятора; без оборудования не считать пример проверенным.
- [ ] T020 [P] [US4] Обновить `README.md` разделом о VR: пары имён, пример, параметры `VrDeviceInfo`, порядок вызовов и выгрузки, требования к оборудованию/симулятору, ограничения.
- [ ] T021 [P] [US4] Дополнить `specs/manual-checklist.md` (У3) сценарием VR: оборудование/симулятор, ожидаемое стерео, действия, порядок выгрузки; без оборудования пункт остаётся открытым.

**Checkpoint**: VR-сценарий реализован в пределах биндинга и проверен при наличии оборудования; без него явно отложен.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: регрессии, сборка, ручная приёмка и статус.

- [ ] T022 [P] Проверить отсутствие дублей `[ContextMethod]`, отсутствие API сверх raylib-cs 6.0.0 и регрессии существующих примеров: `src/testCameraCoords.os`, `src/testModelTexture.os`, `src/testWindowState.os`, `src/test3d.os`.
- [ ] T023 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testCameraPro.os`, `src/testCameraCoords.os`, `src/testModelTexture.os`, `src/testWindowState.os` и (если созданы) `src/testFrameControl.os`, `src/testWindowHandle.os`, `src/testVrStereo.os`; зафиксировать коды возврата.
- [ ] T024 Запустить `oscript src/testCameraPro.os` и зафиксировать результат; условные примеры запускать только при выполнении их предусловий (нативная сборка, сценарий, VR-оборудование); при отсутствии условий явно указать, что проверка не выполнялась.
- [ ] T025 Актуализировать `Current Implementation State` в `specs/013-frame-camera-vr/plan.md`, `Status` в `specs/013-frame-camera-vr/spec.md` и галочки: `Not Started` — пока ничего не реализовано; `Partially Implemented` — после первых закрытых задач; `Implemented` — только при закрытии всех обязательных задач. Не отмечать `[x]` без подтверждения кодом/тестом/запуском.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей; T001 и T002 параллельны.
- **Foundational (Phase 2)**: T003–T004 после Setup; блокируют реализацию историй.
- **User Stories (Phase 3–6)**: после Foundational; US1 независима. US2 зависит от решения T009; US3 — от сценария T013; US4 — от оборудования/сценария. Общий файл `src/raylibos/Raylibos.cs` требует последовательной реализации методов.
- **Polish (Phase 7)**: после желаемых историй; T025 — последней.

### User Story Dependencies

- **US1 (P1)**: после T003–T004; не зависит от US2–US4; обязательный MVP.
- **US2 (P2)**: после T003–T004 и T009 (решение о нативной сборке); не зависит от US1/US3/US4.
- **US3 (P3)**: после T003–T004 и T013 (сценарий); не зависит от US1/US2/US4.
- **US4 (P4)**: после T003–T004; T018 зависит от T017; не зависит от US1–US3.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем пример и документация.
- US1: T006 после T005; T007–T008 параллельны после T005.
- US2: T010 после T009; T011 после T010; T012 — после T010/T011 или при отрицательном решении T009 (фиксация блокера).
- US3: T014 после T013; T015 после T014; T016 — после T014 или при отказе от сценария.
- US4: T018 после T017; T019 после T018; T020–T021 параллельны после T018.

### Parallel Opportunities

- T001 и T002 — параллельно.
- T007 и T008 — параллельно после T005.
- T020 и T021 — параллельно после T018.
- T022 — параллельно с T023–T024.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup (T001–T002) и Foundational (T003–T004).
2. Реализовать `UpdateCameraPro` (T005), пример (T006) и документацию (T007–T008).
3. Остановиться и проверить `oscript src/testCameraPro.os`; это самостоятельный первый шаг направления без VR и ручного кадра.

### Incremental Delivery

1. US1 → `UpdateCameraPro` и пример.
2. US2 → только после отдельного решения о нативной сборке с `SUPPORT_CUSTOM_FRAME_CONTROL`.
3. US3 → только при конкретном сценарии платформенной интеграции.
4. US4 → только при VR-оборудовании/симуляторе.
5. Polish → регрессии, сборка, чеклист, статус.

## Notes

- Все задачи открыты (`[ ]`): реализация направления не начата.
- Ручной кадр заблокирован: поставляемая нативная raylib 5.5.0 собрана без `SUPPORT_CUSTOM_FRAME_CONTROL`, и `EndDrawing` сам выполняет swap+poll. Не публиковать `SwapScreenBuffer`/`PollInputEvents` как рабочий ручной режим до отдельного решения о пересборке `dependency/`; не смешивать их с `EndDrawing`.
- `GetWindowHandle` — не ресурс OneScript: только числовое значение, без освобождения и без использования после `ЗакрытьОкно`; без сценария не публиковать.
- `VrDeviceInfo`/`VrStereoConfig` — структуры; конфигурация выгружается ровно один раз после `EndVrStereoMode` и до `ЗакрытьОкно`; VR не эмулируется.
- Не придумывать API сверх raylib-cs 6.0.0 (runtime-флаг ручного кадра, VR-симулятор, геттеры `Camera3D` и т.п.).
- Существующие `НоваяКамера3D`/`ОбновитьКамеру`/`НачатьРежим3D`/`МатрицаКамеры3D` и примеры не переименовывать и не ломать.
- Ручные пункты `specs/manual-checklist.md` (У3 и новые) отмечаются только после реального запуска; `oscript -check` и сборка не заменяют проверку поведения и оборудования.
