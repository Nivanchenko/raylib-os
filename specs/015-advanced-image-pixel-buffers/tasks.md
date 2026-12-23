---
description: "Задачи направления 015: расширенные Image и пиксельные буферы"
---

# Tasks: Расширенные Image и пиксельные буферы

**Input**: Design documents from `/specs/015-advanced-image-pixel-buffers/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), contracts/public-api.md; для части задач — `Font` из `specs/008-fonts-text/` и `GetImageColor` из `specs/006-image-cpu/`.

**Tests**: тестовый фреймворк не используется, но конституция требует проверяемого изменения: создаются логические `src/test*.os` и оконное демо; `-check` и сборка не заменяют проверку значений и владения ресурсами.

**Organization**: задачи сгруппированы по пользовательским сценариям; все задачи открыты (`[ ]`), реализация не начата. Задачи, изменяющие `src/raylibos/Raylibos.cs`, выполняются последовательно.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: привязка к пользовательскому сценарию (`US1`–`US4`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — обёртки; `src/test*.os` — примеры; `README.md` — документация; `specs/015-advanced-image-pixel-buffers/` — артефакты Spec Kit; `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: подтвердить исходное состояние, сигнатуры и границы объёма

- [ ] T001 [P] Проверить `git status --short`, собрать `dotnet build src/raylibos/raylibos.csproj` и убедиться, что `grep -n "ImageAlpha\|LoadImageRaw\|LoadImageAnim\|ImageText\|ExportImageAsCode\|ImageFormat\|ImageToPOT\|ImageBlurGaussian\|ImageResizeCanvas\|ImageMipmaps\|ImageDither\|GetImageAlphaBorder\|ImageClearBackground\|ImageDraw\|LoadImageColors\|LoadImagePalette\|ExportImageToMemory\|GetPixelDataSize\|UpdateTextureRec" src/raylibos/Raylibos.cs` не даёт совпадений.
- [ ] T002 [P] Перепроверить по `Raylib-cs.xml` 6.0.0 и рефлексии список из контракта: отсутствие `ImageFromChannel`/`ImageKernelConvolution`/`ImageDrawTriangle*`, pointer-only `ImageDrawCircleLines`/`V`, `int fontSize` у ref-перегрузки `ImageDrawTextEx`, `Char*` у `ExportImageToMemory`, наличие `GetImageColor` (006) и `GetPixelColor`/`SetPixelColor`; при расхождении обновить `specs/015-advanced-image-pixel-buffers/contracts/public-api.md`.

## Phase 2: Foundational

**Purpose**: общие безопасные приёмы работы с `ImageWrapper` и нативными буферами

- [ ] T003 Проверить/добавить в `src/raylibos/Raylibos.cs` приватный приём мутации `ImageWrapper` (локальная копия `Image` → вызов `ref`/pointer-перегрузки → запись обратно в `ImageWrapper.Image`) и переиспользовать helper из 006, если он уже появился; новых публичных типов не вводить.
- [ ] T004 Проверить/добавить в `src/raylibos/Raylibos.cs` приватные помощники копирования нативных буферов в `ArrayImpl`/`ДвоичныеДанные` и освобождения (`UnloadImageColors`, `UnloadImagePalette`, `MemFree`) в `finally`, а также преобразования `string` → UTF-8 `SByte*` для `fileType`/путей.
- [ ] T005 [P] Проверить наличие типа `Font` из `specs/008-fonts-text/` и `GetImageColor` из `specs/006-image-cpu/`; если их ещё нет, зафиксировать зависимость в `plan.md` и оставить задачи T012 (часть `ImageTextEx`) и T018 (часть `ImageDrawTextEx`) заблокированными, не подменяя `Font` заглушкой.

**Checkpoint**: инфраструктура и зависимости подтверждены; можно начинать US1

---

## Phase 3: User Story 1 - Альфа-обработка изображения (Priority: P1) 🎯 MVP

**Goal**: пять альфа-операций работают на CPU без окна и корректно обновляют `ImageWrapper`.

**Independent Test**: `oscript src/testImageAlpha.os` — код 0 и `Image alpha: OK`; проверка размеров и пикселей.

- [ ] T006 [US1] Создать `src/testImageAlpha.os`: сгенерировать изображение с прозрачной рамкой существующим генератором (например, `GenImageGradientRadial` с прозрачным внешним цветом), проверить `ImageAlphaCrop` (уменьшение размеров и сохранение содержимого), отсутствие изменений для непрозрачного изображения, `ImageAlphaClear`, `ImageAlphaPremultiply`, `ImageAlphaMask` (маска не выгружается обёрткой), `GetImageAlphaBorder`; выгрузить каждое изображение ровно один раз, вывести `Image alpha: OK`.
- [ ] T007 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртку `ImageAlphaCrop` (кандидат — `ОбрезатьИзображениеПоАльфе`); это первый небольшой шаг направления.
- [ ] T008 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `ImageAlphaClear` и `ImageAlphaPremultiply` (кандидаты — `ОчиститьАльфуИзображения`, `ПремультиплицироватьАльфу`).
- [ ] T009 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `ImageAlphaMask` (вторая `ImageWrapper`, без выгрузки маски) и `GetImageAlphaBorder` (возврат `Rectangle` через `COMWrapperContext.Create`).
- [ ] T010 [US1] Собрать компонент, выполнить `oscript src/testImageAlpha.os`, проверить отсутствие двойной выгрузки и корректность размеров/границ; зафиксировать фактические результаты raylib для полностью прозрачного изображения.

**Checkpoint**: US1 — готовый MVP, не требующий GPU и Font

---

## Phase 4: User Story 2 - Загрузка RAW/анимаций, текст на Image и экспорт (Priority: P2)

**Goal**: RAW/анимация, текст, формат, POT и экспорт в C-код работают с корректным владением.

**Independent Test**: `oscript src/testImageIo.os` — код 0 и `Image IO: OK`; временные файлы удалены.

- [ ] T011 [US2] Создать `src/testImageIo.os`: подготовить временный RAW-файл штатными средствами OneScript, проверить `LoadImageRaw` (успех и отсутствующий файл), `LoadImageAnim` на `resources/raylib_logo.png` (не менее одного кадра), `ImageFormat`, `ImageToPOT`, `ImageText`, `ExportImageAsCode` (файл создан и непуст); проверить `ImageTextEx` после появления `Font` из 008; удалить временные файлы, выгрузить изображения ровно один раз, вывести `Image IO: OK`.
- [ ] T012 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `ImageText`, `ImageTextEx` (кандидаты — `ИзображениеСТекстом`, `ИзображениеСШрифтом`; `ImageTextEx` зависит от `Font` из 008), `ExportImageAsCode` (возврат `bool`), `ImageFormat` и `ImageToPOT`.
- [ ] T013 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `LoadImageRaw` (формат числом → `PixelFormat`) и `LoadImageAnim` (результат — `Структура` с полями `Изображение` и `Кадров`; при ошибке — невалидное изображение и `0` кадров).
- [ ] T014 [US2] Собрать компонент, выполнить `oscript src/testImageIo.os`; проверить, что невалидные изображения не выгружаются, временные файлы удалены, а `ImageTextEx` корректно работает при наличии `Font` (иначе задача остаётся заблокированной до 008).

**Checkpoint**: US2 работает независимо от US3/US4

---

## Phase 5: User Story 3 - Фильтры, геометрия и рисование на Image (Priority: P2)

**Goal**: CPU-фильтры и рисование на `Image` обновляют изображение и не ломают владение.

**Independent Test**: `oscript src/testImageDrawEx.os` — код 0 и `Image draw variants: OK`; пиксели проверяются через `GetImageColor` (006).

- [ ] T015 [US3] Создать `src/testImageDrawEx.os`: на сгенерированном изображении проверить `ImageClearBackground`, `ImageDrawPixelV`, `ImageDrawLineV`, `ImageDrawCircleV`, `ImageDrawCircleLines`, `ImageDrawCircleLinesV`, `ImageDrawRectangleV`, `ImageDrawRectangleRec`, `ImageDrawRectangleLines`; проверить неизменность размеров и значения пикселей через `GetImageColor` (006); проверить `ImageBlurGaussian`, `ImageResizeCanvas`, `ImageMipmaps`, `ImageDither`; `ImageDrawTextEx` — после 008; выгрузить изображение ровно один раз, вывести `Image draw variants: OK`.
- [ ] T016 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртки `ImageBlurGaussian`, `ImageResizeCanvas`, `ImageMipmaps`, `ImageDither` (кандидаты — `РазмытьИзображениеПоГауссу`, `ИзменитьРазмерХолстаИзображения`, `ПостроитьМипмапыИзображения`, `ДизеритьИзображение`).
- [ ] T017 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртки `ImageClearBackground`, `ImageDrawPixelV`, `ImageDrawLineV`, `ImageDrawCircleV`, `ImageDrawRectangleV`, `ImageDrawRectangleRec`, `ImageDrawRectangleLines` (кандидаты — в контракте; `Vector2`/`Rectangle`/`Color` — существующие преобразования).
- [ ] T018 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртки `ImageDrawCircleLines` и `ImageDrawCircleLinesV` (только pointer-перегрузка: локальная копия и `fixed`) и `ImageDrawTextEx` (ref-перегрузка с `int fontSize`; зависит от `Font` из 008).
- [ ] T019 [US3] Собрать компонент, выполнить `oscript src/testImageDrawEx.os`; проверить, что pointer-перегрузки не возвращают указатели, изображение выгружается один раз, а результаты фильтров/рисования соответствуют raylib.

**Checkpoint**: US3 работает после US1/US2; `ImageDrawTextEx` может оставаться заблокированной до 008

---

## Phase 6: User Story 4 - Пиксельные данные и обновление области текстуры (Priority: P3)

**Goal**: безопасные массивы цветов/палитры, экспорт в память, размер данных и `UpdateTextureRec`.

**Independent Test**: `oscript src/testImagePixels.os` (без окна) и `oscript src/testTextureUpdate.os` (с окном); визуальная приёмка — `specs/manual-checklist.md`.

- [ ] T020 [US4] Создать `src/testImagePixels.os`: проверить длину и значения `LoadImageColors` (`width × height`), длину палитры `LoadImagePalette` (не больше максимума), `ExportImageToMemory` для `.png` (непустые данные, сигнатура `89 50 4E 47`), `GetPixelDataSize` для известных форматов; выгрузить изображение ровно один раз, вывести `Image pixels: OK`.
- [ ] T021 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртки `LoadImageColors` и `LoadImagePalette` (кандидаты — `ПолучитьЦветаИзображения`, `ПолучитьПалитруИзображения`): копирование в `ArrayImpl` из `Color`, освобождение нативной памяти в `finally`; публичные `UnloadImageColors`/`UnloadImagePalette` не добавлять.
- [ ] T022 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртки `ExportImageToMemory` (кандидат — `ЭкспортироватьИзображениеВПамять`; возврат `ДвоичныеДанные`, чтение `byte*` до `fileSize`, `MemFree` в `finally`) и `GetPixelDataSize` (кандидат — `РазмерПиксельныхДанных`).
- [ ] T023 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртку `UpdateTextureRec` (кандидат — `ОбновитьОбластьТекстуры`): приём `Texture2D`, `Rectangle`, `ДвоичныеДанные`; вызов подходящей перегрузки с буфером байт; требование окна документировать.
- [ ] T024 [US4] Создать `src/testTextureUpdate.os`: после `ИнициализацияОкна` создать изображение и текстуру, изменить пиксели в прямоугольной области, вызвать `UpdateTextureRec`, отрисовать текстуру и закрыть окно; выгрузить текстуру и изображение ровно один раз.
- [ ] T025 [US4] Собрать компонент, выполнить `oscript src/testImagePixels.os`, проверить `oscript -check src/testTextureUpdate.os`, запустить оконное демо при наличии GUI и зафиксировать результат в `specs/manual-checklist.md`; при отсутствии GUI явно отметить, что визуальная проверка не выполнялась.

**Checkpoint**: все четыре сценария работают; сырые указатели в публичном API отсутствуют

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: документация, проверка границ объёма и итоговые проверки

- [ ] T026 [P] Обновить `README.md`: русские имена и английские alias новых методов, примеры, ограничения по владению и памяти, требование окна для `UpdateTextureRec`, отложенные `GetPixelColor`/`SetPixelColor`.
- [ ] T027 [P] Добавить в `specs/manual-checklist.md` пункт визуальной проверки `src/testTextureUpdate.os` со ссылкой на `specs/015-advanced-image-pixel-buffers/spec.md` (если он ещё не добавлен).
- [ ] T028 [P] Проверить отсутствие вне-объёмных и дублирующих методов: `grep -n "ImageFromChannel\|ImageKernelConvolution\|ImageDrawTriangle\|GetPixelColor\|SetPixelColor" src/raylibos/Raylibos.cs` не даёт совпадений; `GetImageColor`, `ImageDraw`, `UpdateTexture`, `SetTextureFilter` не продублированы (006/007).
- [ ] T029 Финальная проверка: `dotnet build src/raylibos/raylibos.csproj`; `for script in src/test*.os; do oscript -check "$script" || exit 1; done`; запуск логических тестов и оконного демо; `git diff --check`; после выполнения задач обновить `Status` в `specs/015-advanced-image-pixel-buffers/spec.md` и строку 015 в `specs/README.md`.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей.
- **Foundational (Phase 2)**: зависит от Setup; блокирует все сценарии (T005 — только US2/US3-часть с `Font`).
- **User Stories (Phase 3–6)**: зависят от Foundational; US1 не зависит от US2–US4; US2 и US3 используют общие helper'ы; US4 — после стабильных CPU-операций.
- **Polish (Phase 7)**: после завершения нужных сценариев.

### User Story Dependencies

- **US1 (P1)**: после Foundational; не зависит от других историй; даёт MVP.
- **US2 (P2)**: после Foundational; `ImageTextEx` зависит от `Font` из 008; остальные методы самостоятельны.
- **US3 (P2)**: после Foundational; логические проверки пикселей зависят от `GetImageColor` из 006; `ImageDrawTextEx` — от `Font` из 008; `ImageBlurGaussian`/`ResizeCanvas`/`Mipmaps`/`Dither` самостоятельны.
- **US4 (P3)**: после Foundational; `LoadImageColors`/`Palette`/`ExportImageToMemory`/`GetPixelDataSize` самостоятельны; `UpdateTextureRec` требует окна и текстуры.

### Within Each User Story

- Сначала тестовый скрипт, затем реализация в `src/raylibos/Raylibos.cs`, затем сборка и проверка.
- Все задачи с изменением `src/raylibos/Raylibos.cs` последовательны (не `[P]`).
- Временные файлы удаляются, ресурсы выгружаются ровно один раз на всех путях.

### Parallel Opportunities

- T001 и T002 — независимые проверки; T005 — отдельная проверка зависимостей.
- T026, T027 и T028 касаются разных файлов/проверок и могут выполняться параллельно после кода.
- Документация и ручной чеклист могут готовиться параллельно реализации примеров.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1: `src/testImageAlpha.os` и пять альфа-методов.
3. **Остановиться и проверить**: `dotnet build`, `oscript src/testImageAlpha.os` (код 0, `Image alpha: OK`).
4. Показать MVP (подготовка спрайтов по альфе) и только затем переходить к US2–US4.

### Incremental Delivery

1. US1 → альфа-операции → MVP.
2. US2 → RAW/анимация/текст/экспорт → логический тест.
3. US3 → фильтры и рисование → логический тест (с проверкой пикселей).
4. US4 → пиксельные данные и GPU-обновление → логический тест + оконное демо.
5. Polish → README, ручной чеклист, финальные проверки и статус.

### Parallel Team Strategy

1. Один исполнитель ведёт `src/raylibos/Raylibos.cs` и общие helper'ы.
2. Другие могут параллельно готовить `README.md`, `specs/manual-checklist.md` и независимые проверки/демо после стабилизации контракта.

---

## Notes

- `[P]` — только задачи с разными файлами; изменение `src/raylibos/Raylibos.cs` не помечается `[P]` вместе с другой задачей по этому файлу.
- `[US1]`–`[US4]` связывают задачи со `spec.md`; Setup/Foundational/Polish меток историй не имеют.
- Все задачи открыты (`[ ]`): направление в статусе `Not Started`.
- Не создавать задачи для `ImageFromChannel`, `ImageKernelConvolution`, `ImageDrawTriangle*`, `GetPixelColor`, `SetPixelColor` и методов 006/007.
- `oscript -check` проверяет только синтаксис; логические тесты должны проверять реальные значения, а визуальный результат — фиксироваться после запуска.
- Ручные пункты отмечаются только после реальной проверки; непроверенные остаются открытыми в `specs/manual-checklist.md`.
