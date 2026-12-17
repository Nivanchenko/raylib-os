---

description: "Задачи направления 011: звук, музыка и аудиопотоки"

---

# Tasks: Звук, музыка и аудиопотоки

**Input**: Design documents from `/specs/011-audio/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os` (состояния и авто-закрытие окна), `dotnet build`, `oscript -check` и ручная приёмка слышимости по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; после фундаментальной фазы каждая история может быть реализована и проверена независимо.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — публичный контракт и преобразования; `src/test*.os` — примеры; `resources/` — ассеты; `specs/011-audio/` — артефакты Spec Kit; `README.md` — пользовательская документация; `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры методов raudio в raylib-cs 6.0.0 (XML и таблица методов `Raylib-cs.dll`) и нативной raylib 5.5 (экспорты `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0`); зафиксировать в `specs/011-audio/contracts/public-api.md`, включая нативные `IsSoundValid`/`IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid` вместо `Is*Ready` и отсутствие `IsWaveValid` в биндинге.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (строки 51–58, 1573–1625), `src/testAudio.os`, `resources/test_tone.wav` и `README.md`; зафиксировать в `specs/011-audio/plan.md` реализованное и расхождения: перечисленные в карточке «отсутствующие» методы фактически есть в биндинге, `src/testMusic.os` отсутствует.
- [x] T003 По коду raylib 5.5 (`raudio.c`) зафиксировать владение и порядок выгрузки: `LoadSoundFromWave` копирует данные волны, `LoadSoundAlias` разделяет сэмплы, `UpdateAudioStream` копирует PCM в обработанный суббуфер, callback/processor исполняются в аудиопотоке; отразить в `specs/011-audio/plan.md` и `contracts/public-api.md`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: преобразования новых типов, fallback проверок готовности и фиксация имён, необходимые всем историям.

- [ ] T004 Выбрать русские имена новых методов (кандидаты из карточки — `ЗагрузитьМузыку`, `ВоспроизвестиМузыку`, `ОбновитьПотокМузыки`; остальные — по правилам), проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать пары в `specs/011-audio/contracts/public-api.md`.
- [ ] T005 Добавить в `src/raylibos/Raylibos.cs` приватные преобразования `IValueToMusic`, `IValueToAudioStream`, `IValueToWave` (по образцу `IValueToSound`, строки 1720–1723) и возврат `LoadMusicStream`/`LoadAudioStream`/`LoadWave` через `COMWrapperContext.Create`; существующие преобразования не менять.
- [ ] T006 Добавить в `src/raylibos/Raylibos.cs` fallback-хелперы для `IsWaveReady`/`IsMusicReady`/`IsAudioStreamReady` по образцу `IsSoundReady` (`IsSoundValidNative`, строки 51–52, 1597–1613): при `EntryPointNotFoundException` вызывать нативные `IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid`; флаг запоминать.

**Checkpoint**: преобразования и fallback готовы, имена зафиксированы — можно начинать реализацию историй.

---

## Phase 3: User Story 1 - Звуковые эффекты и общая громкость (Priority: P1)

**Goal**: базовый сценарий `Sound` сохранён, добавлены управление воспроизведением, параметры эффекта и общая громкость; пример и документация обновлены.

**Independent Test**: `oscript src/testAudio.os` — устройство, загрузка `resources/test_tone.wav`, воспроизведение, пауза/возобновление/остановка, `IsSoundPlaying`, громкость/тон/панорама и общая громкость, выгрузка до закрытия устройства, авто-закрытие окна; слышимость — A1.

- [x] T007 [US1] Сохранить существующие обёртки устройства и `Sound` в `src/raylibos/Raylibos.cs` (строки 1573–1625) с именами `ИнициализироватьЗвук`/`InitAudioDevice`, `ЗвуковоеУстройствоГотово`/`IsAudioDeviceReady`, `ЗакрытьЗвуковоеУстройство`/`CloseAudioDevice`, `ЗагрузитьЗвук`/`LoadSound`, `ЗвукГотов`/`IsSoundReady`, `ВоспроизвестиЗвук`/`PlaySound`, `ВыгрузитьЗвук`/`UnloadSound` и fallback `IsSoundReady` → `IsSoundValid`.
- [x] T008 [US1] Сохранить базовый сценарий в `src/testAudio.os` (`resources/test_tone.wav`, воспроизведение сразу и по пробелу, выгрузка звука до закрытия устройства, авто-закрытие через 3 с) и текущий раздел «Звуковые эффекты» в `README.md` (строки 274–298, 536).
- [ ] T009 [US1] Реализовать `SetMasterVolume` и `GetMasterVolume` в `src/raylibos/Raylibos.cs`; громкость принимается числом, результат `GetMasterVolume` — число.
- [ ] T010 [US1] Реализовать `StopSound`, `PauseSound`, `ResumeSound`, `IsSoundPlaying` в `src/raylibos/Raylibos.cs`; звук передаётся существующим `IValueToSound`, результат — Булево.
- [ ] T011 [US1] Реализовать `SetSoundVolume`, `SetSoundPitch`, `SetSoundPan` в `src/raylibos/Raylibos.cs`; диапазоны не валидируются, ответственность на вызывающем.
- [ ] T012 [US1] Расширить `src/testAudio.os`: сохранить базовый сценарий, добавить проверки `IsSoundPlaying`/паузы/возобновления/остановки, изменение громкости/тона/панорамы и общей громкости; выгрузка звука и закрытие устройства сохранены; авто-закрытие окна.
- [ ] T013 [P] [US1] Обновить `README.md` разделом «Звуковые эффекты»: новые пары имён, пример паузы/остановки/громкости, ограничение диапазонов и обязательный порядок «выгрузить звук → закрыть устройство».

**Checkpoint**: управление эффектами и громкостью работает и проверено; история готова независимо от музыки и потоков.

---

## Phase 4: User Story 2 - Потоковая музыка (Priority: P2)

**Goal**: доступна потоковая музыка с обязательным `UpdateMusicStream` в кадре, управлением, временем и перемоткой.

**Independent Test**: `oscript src/testMusic.os` — загрузка потока, `UpdateMusicStream` в каждом кадре, рост `GetMusicTimePlayed`, `GetMusicTimeLength` > 0, пауза/возобновление/остановка/перемотка/параметры, выгрузка до устройства; слышимость и отсутствие треска — ручная проверка.

- [ ] T014 [US2] Реализовать в `src/raylibos/Raylibos.cs` ядро `Music`: `LoadMusicStream`, `IsMusicReady` (fallback из T006), `UnloadMusicStream`, `PlayMusicStream`, `IsMusicStreamPlaying`, `UpdateMusicStream`, `StopMusicStream`, `PauseMusicStream`, `ResumeMusicStream`.
- [ ] T015 [US2] Реализовать в `src/raylibos/Raylibos.cs` `SetMusicVolume`, `GetMusicTimeLength`, `GetMusicTimePlayed`, `SeekMusicStream`, `SetMusicPitch`, `SetMusicPan`; время и параметры — числа, поток — существующим преобразованием.
- [ ] T016 [US2] Создать `src/testMusic.os`: загрузка потока (`resources/test_tone.wav`, при необходимости с зацикливанием), `UpdateMusicStream` в каждом кадре, проверка `IsMusicStreamPlaying`, `GetMusicTimeLength`/`GetMusicTimePlayed`, пауза/возобновление/остановка/перемотка и параметры, выгрузка потока до закрытия устройства, авто-закрытие окна.
- [ ] T017 [P] [US2] Обновить `README.md` разделом о потоковой музыке: пары имён, пример с `UpdateMusicStream` в игровом цикле, обязательность обновления потока, время/перемотка, порядок выгрузки.

**Checkpoint**: потоковая музыка работает и проверена; история готова независимо от `Wave`/`AudioStream`/колбэков.

---

## Phase 5: User Story 3 - AudioStream, Wave, алиасы и колбэки (Priority: P3)

**Goal**: доступны базовые `Wave`, `AudioStream` с PCM-данными, алиасы `Sound` и (при выбранном контракте) callback/processor API; порядок выгрузки и владение делегатами соблюдены.

**Independent Test**: `oscript src/testAudioStream.os` — `Wave` → `Sound` с безопасным порядком выгрузки, `AudioStream` с PCM-данными и состояниями, при наличии контракта — колбэк с отключением до выгрузки; окно закрывается автоматически.

- [ ] T018 [US3] Реализовать в `src/raylibos/Raylibos.cs` базовый `Wave`: `LoadWave`, `IsWaveReady` (fallback из T006), `LoadSoundFromWave`, `UnloadWave`; зафиксировать, что `Wave` выгружается отдельно от созданного `Sound` (после `LoadSoundFromWave`).
- [ ] T019 [US3] Реализовать в `src/raylibos/Raylibos.cs` `LoadSoundAlias` и `UnloadSoundAlias`; зафиксировать правило: алиас выгружается раньше источника, `UnloadSoundAlias` не освобождает общие сэмплы.
- [ ] T020 [US3] Реализовать в `src/raylibos/Raylibos.cs` базовый `AudioStream`: `LoadAudioStream`, `IsAudioStreamReady` (fallback из T006), `UnloadAudioStream`, `PlayAudioStream`, `StopAudioStream`, `PauseAudioStream`, `ResumeAudioStream`, `IsAudioStreamPlaying`, `IsAudioStreamProcessed`; целые параметры приводятся к `uint`.
- [ ] T021 [US3] Реализовать в `src/raylibos/Raylibos.cs` `UpdateAudioStream` (PCM `float32` как `Массив` чисел; число кадров = длина массива / channels; данные копируются, входной массив не удерживается), `SetAudioStreamVolume`, `SetAudioStreamPitch`, `SetAudioStreamPan`, `SetAudioStreamBufferSizeDefault`.
- [ ] T022 [US3] Исследовать и зафиксировать в `specs/011-audio/contracts/public-api.md` контракт callback/processor API для OneScript: OneScript-делегаты в аудиопоток не передаются; выбрать между ограниченным набором встроенных C#-обработчиков и отказом от публичного API; описать закрепление статического делегата, отключение до выгрузки и запрет вызова OneScript из аудиопотока.
- [ ] T023 [US3] Реализовать в `src/raylibos/Raylibos.cs` выбранный в T022 контракт для `SetAudioStreamCallback`, `AttachAudioStreamProcessor`, `DetachAudioStreamProcessor`, `AttachAudioMixedProcessor`, `DetachAudioMixedProcessor`; при отказе от публичного API — зафиксировать это в контракте и не публиковать методы.
- [ ] T024 [US3] Создать `src/testAudioStream.os`: `LoadWave("resources/test_tone.wav")` → `IsWaveReady` → `LoadSoundFromWave` → воспроизведение → выгрузка звука/волны в безопасном порядке; `AudioStream` с `sampleSize = 32`, заполнение через `UpdateAudioStream` с учётом `IsAudioStreamProcessed`, управление и параметры; при наличии контракта — колбэк/процессор с отключением до выгрузки; авто-закрытие окна.
- [ ] T025 [P] [US3] Обновить `README.md` разделами о `Wave`, `AudioStream`, алиасах и (если реализован) callback/processor API: пары имён, пример, порядок выгрузки, ограничение `float32` для `UpdateAudioStream`, ограничения колбэков.

**Checkpoint**: низкоуровневый звук и алиасы работают в пределах выбранного контракта; ручные пункты без аудиоустройства остаются открытыми.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: ручная приёмка, сборка, регрессии и статус.

- [ ] T026 [P] Дополнить `specs/manual-checklist.md` сценариями `src/testMusic.os`, `src/testAudioStream.os` и уточнить A1 (слышимость, пауза/остановка, громкость/тон/панорама, отсутствие треска, действия наблюдателя); существующий A1 для `src/testAudio.os` согласовать с расширенным примером.
- [ ] T027 [P] Проверить отсутствие дублей `[ContextMethod]` (включая новые имена) и регрессий существующих примеров: `src/testAudio.os`, `src/test.os`; убедиться, что выгрузка ресурсов идёт до закрытия устройства.
- [ ] T028 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testAudio.os`, `src/testMusic.os`, `src/testAudioStream.os`; зафиксировать коды возврата.
- [ ] T029 При наличии графического окружения и аудиоустройства запустить `src/testAudio.os`, `src/testMusic.os`, `src/testAudioStream.os` и зафиксировать результат; при отсутствии оборудования явно указать, что звуковая проверка не выполнялась.
- [ ] T030 Отметить выполненные задачи `[x]` (только подтверждённые кодом/тестом/запуском), актуализировать `Current Implementation State` в `specs/011-audio/plan.md` и `Status` в `specs/011-audio/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004–T006 блокируют все задачи реализации (T009–T024); T004 также блокирует документацию и тесты, где используются имена.
- **User Stories (Phase 3–5)**: после Foundational; US1 и US2 независимы друг от друга и от US3 (кроме общего `src/raylibos/Raylibos.cs`); US3 использует `Sound` из US1 для алиасов и `LoadSoundFromWave`.
- **Polish (Phase 6)**: после выбранных историй; T030 — последней.

### User Story Dependencies

- **US1 (P1)**: после T004–T006; независима от US2/US3.
- **US2 (P2)**: после T004–T006; использует существующий `IValueToFloat` и новый `IValueToMusic`; не зависит от US1/US3.
- **US3 (P3)**: после T004–T006; `LoadSoundAlias` использует `Sound` из US1; `Wave`/`AudioStream` независимы от US2.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем пример и документация.
- T013, T017, T025 помечены `[P]`: разные файлы (`README.md` и пример), но между историями они выполняются последовательно, так как редактируют один `README.md`.
- T012 зависит от T009–T011; T016 — от T014–T015; T023 — от T022; T024 — от T018–T021 и T023 (если контракт выбран).

### Parallel Opportunities

- T012 и T013 — после T011 (разные файлы).
- T016 и T017 — после T015.
- T023, T024 и T025 — после T022 при выбранном контракте; T024 может быть создан до T023 с пропуском колбэк-части.
- T026 и T027 — параллельно после реализации; T028–T030 — последовательно.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T006).
2. Реализовать `SetMasterVolume`/`GetMasterVolume`, управление и параметры `Sound` (T009–T011), расширить `src/testAudio.os` (T012) и документацию (T013).
3. Остановиться и проверить `oscript src/testAudio.os`; это законченное управление короткими эффектами.

### Incremental Delivery

1. US1 → полное управление `Sound` и общая громкость.
2. US2 → потоковая музыка с `UpdateMusicStream`.
3. US3 → `Wave`, `AudioStream`, алиасы, при необходимости колбэки.
4. Polish → чеклист, сборка, регрессии, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- Уже занятые русские имена (`ИнициализироватьЗвук`, `ЗвуковоеУстройствоГотово`, `ЗакрытьЗвуковоеУстройство`, `ЗагрузитьЗвук`, `ЗвукГотов`, `ВоспроизвестиЗвук`, `ВыгрузитьЗвук`) не переименовываются; новые имена проверяются на дубли.
- `IsWaveReady`/`IsMusicReady`/`IsAudioStreamReady` требуют fallback на `IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid`; проверить запуском на поставляемой raylib 5.5, а не только сборкой.
- `UpdateMusicStream` обязателен в каждом кадре; без него пример музыки не считается рабочим.
- Алиас выгружается до источника; `Wave` — отдельно от `Sound`; поток/колбэк — до устройства. Никаких сырых указателей и вызовов OneScript из аудиопотока.
- `UpdateAudioStream` в минимальном объёме принимает `float32`-сэмплы (`sampleSize = 32`); для 8/16-битного PCM нужен отдельный двоичный контракт.
- Методы вне объёма (`LoadMusicStreamFromMemory`, расширенный `Wave`, `UpdateSound`) задачами не являются и перечислены в `plan.md` и контракте.
- Ручные пункты `manual-checklist.md` отмечаются только после реального прослушивания; `oscript -check` и сборка не заменяют проверку звука.
