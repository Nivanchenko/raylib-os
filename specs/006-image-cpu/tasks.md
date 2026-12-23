---

description: "Задачи направления 006: работа с Image в CPU-памяти"

---

# Tasks: Работа с Image (CPU)

**Input**: Design documents from `/specs/006-image-cpu/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [contracts/public-api.md](./contracts/public-api.md)

**Tests**: отдельного тестового фреймворка нет; проверки — самопроверяющиеся примеры `src/test*.os`, `dotnet build`, `oscript -check` и ручная визуальная приёмка по `specs/manual-checklist.md`. Отдельные unit-тесты не создаются.

**Organization**: задачи сгруппированы по пользовательским историям из `spec.md` в порядке приоритета; каждая история независимо проверяема после фундаментальной фазы.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: к какой истории относится задача (`US1`, `US2`, `US3`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/` — исходники и примеры, `src/raylibos/Raylibos.cs` — публичный контракт, `specs/006-image-cpu/` — артефакты Spec Kit, `README.md` — пользовательская документация, `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: сверка с биндингом и фиксация исходного состояния.

- [x] T001 Сверить наличие и сигнатуры 31 метода работы с Image в raylib-cs 6.0.0 (XML и рефлексия пакета), включая `ref Image`-перегрузки мутаторов и управляемые перегрузки `ExportImage`/`GenImageText`/`LoadImageFromMemory`; зафиксировать в `specs/006-image-cpu/contracts/public-api.md`.
- [x] T002 Сверить фактическое состояние `src/raylibos/Raylibos.cs` (строки 11–33, 1478–1571), `src/testImageLoad.os`, `src/testTextureGen.os` и `README.md`; зафиксировать в `specs/006-image-cpu/plan.md`, что `src/testImageManipulation.os` отсутствует и создаётся в этой работе.
- [x] T003 Зафиксировать в `specs/006-image-cpu/contracts/public-api.md` контракт `LoadImageFromMemory`: `ДвоичныеДанные` → `byte[]` через `OpenStreamForRead()`, строка формата с точкой (например, `.png`); окно не требуется.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: общий хелпер мутации и фиксация имён, необходимые историям US2 и US3.

- [ ] T004 Добавить в `src/raylibos/Raylibos.cs` приватный хелпер для мутаторов `Image *image`: получить `ImageWrapper`, вызвать `ref`-перегрузку raylib-cs для локальной копии `Image` и записать результат обратно в `ImageWrapper.Image` (по образцу `LoadTextureFromImage`/`UnloadImage`).
- [ ] T005 Выбрать русские имена новых методов, проверить отсутствие дублей русского и английского имён в `src/raylibos/Raylibos.cs` и `README.md`, зафиксировать выбранные пары в `specs/006-image-cpu/contracts/public-api.md`.

**Checkpoint**: хелпер мутации готов, имена зафиксированы — можно реализовывать истории.

---

## Phase 3: User Story 1 - Загрузка, создание и экспорт изображения (Priority: P1)

**Goal**: доступны экспорт, создание однотонного/текстового изображения и загрузка из памяти, текстуры и экрана; существующие загрузка и генераторы сохранены.

**Independent Test**: `oscript src/testImageLoad.os` и `oscript src/testImageExport.os` выполняются без окна; `oscript src/testImageSources.os` открывает окно и закрывается автоматически.

- [x] T006 [US1] Сохранить существующие `ImageWrapper` (`Изображение`/`Image`), `ЗагрузитьИзображение`/`LoadImage`, `ИзображениеГотово`/`IsImageReady` (с fallback на `IsImageValid`), `ВыгрузитьИзображение`/`UnloadImage`, `ЗагрузитьТекстуруИзИзображения`/`LoadTextureFromImage` в `src/raylibos/Raylibos.cs`; проверка — `src/testImageLoad.os`.
- [x] T007 [US1] Сохранить существующие процедурные генераторы (`GenImageGradientLinear`, `GenImageGradientRadial`, `GenImageGradientSquare`, `GenImageChecked`, `GenImageWhiteNoise`, `GenImagePerlinNoise`, `GenImageCellular`) в `src/raylibos/Raylibos.cs`; проверка — `src/testTextureGen.os`.
- [ ] T008 [US1] Реализовать `GenImageColor` и `GenImageText` в `src/raylibos/Raylibos.cs` с возвратом нового `ImageWrapper` и парами имён из контракта.
- [ ] T009 [US1] Реализовать `ExportImage` в `src/raylibos/Raylibos.cs`: приём `ImageWrapper` и пути, возврат `Булево`; при ошибке изображение остаётся валидным, окно не требуется.
- [ ] T010 [US1] Реализовать `LoadImageFromMemory` (`ДвоичныеДанные` → `byte[]`), `LoadImageFromTexture` и `LoadImageFromScreen` в `src/raylibos/Raylibos.cs` с возвратом нового `ImageWrapper`; последние два требуют инициализированного окна.
- [ ] T011 [P] [US1] Создать `src/testImageExport.os`: без окна создать изображения через `GenImageColor`/`GenImageText`, проверить размеры, экспортировать PNG во временный каталог, загрузить обратно через `LoadImage`, сверить размеры и удалить файл; при ошибке экспорта вернуть `Ложь` без исключения.
- [ ] T012 [P] [US1] Создать `src/testImageSources.os`: после `ИнициализацияОкна` получить изображения из памяти (байты `resources/raylib_logo.png`), из текстуры и с экрана, проверить готовность и размеры, выгрузить изображения, текстуру и закрыть окно автоматически.
- [ ] T013 [P] [US1] Обновить `README.md` разделом о загрузке, создании и экспорте изображений: пары имён, пример, контракт `ДвоичныеДанные` для загрузки из памяти, правило выгрузки и ограничение по окну для текстуры/экрана.

**Checkpoint**: изображение можно создать, сохранить, загрузить из любого источника и освободить; история независима от модификации и рисования.

---

## Phase 4: User Story 2 - Модификация и анализ изображения (Priority: P2)

**Goal**: доступны копирование, обрезка, масштабирование, отражения, повороты, цветовые операции и чтение пикселя; изменения видны в переданном объекте `Изображение`.

**Independent Test**: `oscript src/testImageManipulation.os` — загрузка PNG, операции модификации, экспорт, показ текстуры и выгрузка; окно закрывается автоматически.

- [ ] T014 [US2] Реализовать `ImageCopy` и `ImageFromImage` в `src/raylibos/Raylibos.cs` с возвратом нового независимого `ImageWrapper` (контракт владения — в `contracts/public-api.md`).
- [ ] T015 [US2] Реализовать `ImageCrop`, `ImageResize`, `ImageResizeNN` в `src/raylibos/Raylibos.cs` через хелпер мутации T004.
- [ ] T016 [US2] Реализовать `ImageFlipVertical`, `ImageFlipHorizontal`, `ImageRotate`, `ImageRotateCW`, `ImageRotateCCW` в `src/raylibos/Raylibos.cs` через хелпер мутации T004; повороты на 90/270 меняют ширину и высоту местами.
- [ ] T017 [US2] Реализовать `ImageColorTint`, `ImageColorInvert`, `ImageColorGrayscale`, `ImageColorContrast`, `ImageColorBrightness`, `ImageColorReplace` и `GetImageColor` в `src/raylibos/Raylibos.cs`; для точки вне границ `GetImageColor` возвращает нулевой цвет.
- [ ] T018 [P] [US2] Создать `src/testImageManipulation.os` по старой карточке: `LoadImage` → копирование/фрагмент/обрезка/масштабирование/поворот/оттенки серого → `ExportImage` → `LoadTextureFromImage` → отрисовка → выгрузка изображений и текстуры; окно закрывается автоматически.
- [ ] T019 [P] [US2] Обновить `README.md` разделом о модификации изображений: пары имён, пример, независимость копий, владение оригиналом при замене копией, ограничения по геометрии и поворотам.

**Checkpoint**: изображение можно преобразовать и увидеть результат; копии и оригиналы освобождаются предсказуемо.

---

## Phase 5: User Story 3 - Рисование на изображении (Priority: P3)

**Goal**: на изображении можно рисовать пиксели, линии, круги, прямоугольники и текст, копировать фрагмент другого изображения.

**Independent Test**: `oscript src/testImageDraw.os` — рисование на изображении, экспорт, показ текстуры, выгрузка; окно закрывается автоматически.

- [ ] T020 [US3] Реализовать `ImageDrawPixel`, `ImageDrawLine`, `ImageDrawCircle`, `ImageDrawRectangle` в `src/raylibos/Raylibos.cs` через хелпер мутации T004.
- [ ] T021 [US3] Реализовать `ImageDraw` (копирование фрагмента `src` в `dst` с tint, источник не изменяется) и `ImageDrawText` (стандартный шрифт, размер в пикселях) в `src/raylibos/Raylibos.cs`.
- [ ] T022 [P] [US3] Создать `src/testImageDraw.os`: на созданном изображении нарисовать пиксель, линию, круг, прямоугольник и текст, скопировать фрагмент, проверить цвета через `GetImageColor`, экспортировать PNG и показать текстуру; выгрузить изображения/текстуру и закрыть окно автоматически.
- [ ] T023 [P] [US3] Обновить `README.md` разделом о рисовании на изображении: пары имён, пример, использование стандартного шрифта, ограничение по остальным `ImageDraw*`-вариантам.

**Checkpoint**: изображения можно генерировать программно и сохранять; история не зависит от загрузки из экрана и модификации.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: документация приёмки, сборка, регрессии и статус.

- [ ] T024 [P] Дополнить `specs/manual-checklist.md` сценариями визуальной проверки `src/testImageSources.os`, `src/testImageManipulation.os` и `src/testImageDraw.os` (ожидаемая картинка, авто-закрытие, действия наблюдателя).
- [ ] T025 Выполнить сборку и проверку синтаксиса: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для `src/testImageLoad.os`, `src/testImageExport.os`, `src/testImageSources.os`, `src/testImageManipulation.os`, `src/testImageDraw.os`, `src/testTextureGen.os`; зафиксировать коды возврата.
- [ ] T026 При наличии графического окружения запустить `src/testImageSources.os`, `src/testImageManipulation.os`, `src/testImageDraw.os`, а также безоконные `src/testImageLoad.os`, `src/testImageExport.os`; при отсутствии GUI явно указать, что визуальная проверка не выполнялась.
- [ ] T027 Проверить отсутствие дублей `[ContextMethod]` в `src/raylibos/Raylibos.cs`, регрессий `src/testImageLoad.os`/`src/testTextureGen.os`, корректность владения (нет двойной выгрузки и выгрузки неудачной загрузки) и актуальность `plan.md`.
- [ ] T028 Отметить выполненные задачи `[x]`, актуализировать `Current Implementation State` в `specs/006-image-cpu/plan.md` и `Status` в `specs/006-image-cpu/spec.md` (при закрытии всех обязательных задач — `Implemented`, иначе оставить `Partially Implemented`).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: выполнен при миграции; зависит только от сверки с биндингом.
- **Foundational (Phase 2)**: T004 блокирует T015–T017 и T020–T021; T005 блокирует все задачи реализации и документации с именами (T008–T023).
- **User Stories (Phase 3–5)**: после Foundational; истории независимы, но задачи реализации пишут в один файл `src/raylibos/Raylibos.cs`, поэтому выполняются последовательно P1 → P2 → P3.
- **Polish (Phase 6)**: после завершения выбранных историй; T028 — последней.

### User Story Dependencies

- **US1 (P1)**: после T005; не зависит от US2/US3.
- **US2 (P2)**: после T004, T005; зависит от общего файла `src/raylibos/Raylibos.cs`; для демо использует существующий `LoadImage`/`LoadTextureFromImage`.
- **US3 (P3)**: после T004, T005; для показа результата использует существующий `LoadTextureFromImage`; не зависит от US2.

### Within Each User Story

- Сначала методы в `src/raylibos/Raylibos.cs`, затем примеры и документация.
- T011–T013, T018–T019, T022–T023 помечены `[P]`: разные файлы и отсутствие взаимных зависимостей после завершения методов.
- T014–T017, T020–T021 последовательны: изменение одного файла `src/raylibos/Raylibos.cs`.

### Parallel Opportunities

- T011, T012, T013 — после T010.
- T018 и T019 — после T017.
- T022 и T023 — после T021.
- T024 — параллельно с T025–T027.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Foundational (T004–T005).
2. Реализовать US1 (T008–T013).
3. Остановиться и проверить `oscript src/testImageLoad.os`, `oscript src/testImageExport.os`, `oscript src/testImageSources.os`; это самостоятельный прирост: изображения можно создавать, сохранять и загружать из всех источников.

### Incremental Delivery

1. US1 → загрузка/создание/экспорт.
2. US2 → модификация и `src/testImageManipulation.os`.
3. US3 → рисование на изображении и `src/testImageDraw.os`.
4. Polish → сборка, регрессии, чеклист, статус.

## Notes

- Пометка `[P]` означает разные файлы и отсутствие зависимостей; задачи в одном `src/raylibos/Raylibos.cs` не параллелятся.
- Русские имена новых методов до реализации не зафиксированы; после выбора они вносятся в `contracts/public-api.md` и `README.md`.
- Мутаторы обязаны писать изменённую структуру обратно в `ImageWrapper.Image`; иначе вызывающий не увидит изменений.
- Новые изображения (`GenImageColor`, `GenImageText`, `ImageCopy`, `ImageFromImage`, загрузка из памяти/текстуры/экрана) освобождаются отдельно; неудачную загрузку выгружать нельзя.
- Расширенная обработка альфы/RAW/анимации/палитр, остальные `ImageDraw*`-варианты и `ImageDrawTextEx` — в `015-advanced-image-pixel-buffers` (см. `plan.md`).
- Визуальные пункты `manual-checklist.md` отмечаются только после реального запуска; `oscript -check` и сборка не заменяют визуальную проверку.
