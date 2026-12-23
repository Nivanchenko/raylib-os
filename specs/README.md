# Спецификации raylibos (GitHub Spec Kit)

Репозиторий инициализирован под **GitHub Spec Kit 1.4.0** с интеграцией **DeepSeek Harness (DSH)**.
Старые карточки направлений из `tasks/` перенесены в `specs/`; `tasks/` после миграции удалён,
история изменений остаётся в Git.

## Что где лежит

| Путь | Назначение |
|---|---|
| [`.specify/memory/constitution.md`](../.specify/memory/constitution.md) | Конституция проекта: обязательные принципы, ограничения, процесс |
| `.specify/templates/` | Шаблоны Spec Kit (`spec-template`, `plan-template`, `tasks-template`, `checklist-template`, `constitution-template`) |
| `.specify/scripts/bash/` | Скрипты Spec Kit (`setup-plan`, `setup-tasks`, `check-prerequisites`, `create-new-feature`, `resolve-template`) |
| `.specify/feature.json` | Локальный указатель на текущую спецификацию для команд Spec Kit (не коммитится) |
| `.dsh/skills/speckit-*/SKILL.md` | Проектные навыки DSH: `specify`, `clarify`, `plan`, `tasks`, `analyze`, `implement`, `converge`, `checklist`, `constitution` |
| `specs/NNN-slug/` | Спецификация направления: `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md` |
| [manual-checklist.md](manual-checklist.md) | Кросс-проектный чеклист ручной проверки (перенесён из `tasks/manual-checklist.md`) |
| [`examples/minecraft/README.md`](../examples/minecraft/README.md) | Пользовательская документация voxel-демо |

## Как работать со Spec Kit в DSH

Проектные навыки обнаруживаются DSH из `.dsh/skills/`; `AGENTS.md` в корне загружается
автоматически. В DSH Web GUI команды вызываются через `/`-ввод:

| Команда | Назначение |
|---|---|
| `/speckit-constitution` | Создать или обновить конституцию проекта |
| `/speckit-specify <описание>` | Создать/обновить спецификацию новой возможности |
| `/speckit-clarify` | Уточнить неоднозначности текущей спецификации (до плана) |
| `/speckit-plan` | Построить план реализации и проектные артефакты |
| `/speckit-tasks` | Сгенерировать `tasks.md` по спецификации и плану |
| `/speckit-analyze` | Проверить согласованность `spec.md` / `plan.md` / `tasks.md` |
| `/speckit-implement` | Выполнить открытые задачи из `tasks.md` |
| `/speckit-converge` | Сверить код с артефактами и дописать оставшиеся задачи |
| `/speckit-checklist` | Сгенерировать чеклист качества требований |

Порядок для новой возможности: `specify` → (при необходимости `clarify`) → `plan` →
`tasks` → (при необходимости `analyze`) → `implement` → `converge` при расхождении.
Команды читают текущую спецификацию из `.specify/feature.json`; чтобы переключиться,
запустите `/speckit-specify` для новой возможности или укажите `feature_directory` вручную.
Перед реализацией читайте конституцию: её MUST-принципы обязательны.

## Соглашения миграции

- **Одна старая карточка `tasks/taskN.md` → одна спецификация `specs/NNN-<slug>/`.**
  Minecraft-демо перенесено целиком в `specs/018-minecraft-voxel-demo/`.
- **Язык.** Содержание — на русском; заголовки и служебные поля шаблонов Spec Kit — на
  английском, как в `.specify/templates/`.
- **Статусы** в `spec.md`: `Implemented` — реализовано, отложенные пункты явно вне объёма;
  `Partially Implemented` — часть реализована, в `tasks.md` есть открытые задачи;
  `Not Started` — реализация не начата; `Draft` — спецификация требует уточнения.
- **Галочки.** В `tasks.md` выполненные работы отмечены `[x]`, оставшиеся — `[ ]`.
  Формат задач: `- [ ] T001 [P] [US1] Описание с путём к файлу`; `[P]` — параллелизуемая,
  `[US1]` — привязка к пользовательскому сценарию из `spec.md`.
- **Границы.** Методы, отсутствующие в raylib-cs 6.0.0 или поставляемой нативной raylib,
  не являются задачами: они перечислены в `plan.md`/`contracts/public-api.md` как вне
  объёма до обновления зависимости. Пункты «по потребности» вынесены в отдельные
  user stories/задачи и не выдаются за обязательные.
- **Сверка.** Статусы и галочки сверены с `src/raylibos/Raylibos.cs`, `src/test*.os` и
  `examples/minecraft/`; при расхождении со старыми карточками приоритет у фактического
  кода, расхождение описано в `plan.md` соответствующей спецификации.
- **Ветки.** Поле `**Feature Branch**` в `spec.md` хранит каноническое имя `NNN-<slug>`
  для будущей отдельной ветки. Сама миграция выполнена в ветке `feature/speckit`.
- **Чеклисты требований.** `checklists/requirements.md` при миграции не создавались;
  их можно сгенерировать `/speckit-checklist` или `/speckit-clarify` при необходимости.
  Существующие чеклисты — это приёмка (ручная/автоматическая), а не оценка качества
  требований.

## Карта миграции

| Было | Стало |
|---|---|
| `tasks/task1.md` | [001-window-monitors](001-window-monitors/spec.md) |
| `tasks/task2.md` | [002-timing-cursor-misc](002-timing-cursor-misc/spec.md) |
| `tasks/task3.md` | [003-input-handling](003-input-handling/spec.md) |
| `tasks/task4.md` | [004-screen-space-render-shaders](004-screen-space-render-shaders/spec.md) |
| `tasks/task5.md` | [005-shapes-splines-collisions](005-shapes-splines-collisions/spec.md) |
| `tasks/task6.md` | [006-image-cpu](006-image-cpu/spec.md) |
| `tasks/task7.md` | [007-texture-color](007-texture-color/spec.md) |
| `tasks/task8.md` | [008-fonts-text](008-fonts-text/spec.md) |
| `tasks/task9.md` | [009-3d-primitives](009-3d-primitives/spec.md) |
| `tasks/task10.md` | [010-meshes-materials-animations](010-meshes-materials-animations/spec.md) |
| `tasks/task11.md` | [011-audio](011-audio/spec.md) |
| `tasks/task12.md` | [012-file-system-encoding-automation](012-file-system-encoding-automation/spec.md) |
| `tasks/task13.md` | [013-frame-camera-vr](013-frame-camera-vr/spec.md) |
| `tasks/task14.md` | [014-shapes-texture-splines](014-shapes-texture-splines/spec.md) |
| `tasks/task15.md` | [015-advanced-image-pixel-buffers](015-advanced-image-pixel-buffers/spec.md) |
| `tasks/task16.md` | [016-unicode-glyphs-font-atlas](016-unicode-glyphs-font-atlas/spec.md) |
| `tasks/task17.md` | [017-low-level-io-callbacks](017-low-level-io-callbacks/spec.md) |
| `tasks/minecraft/*` | [018-minecraft-voxel-demo](018-minecraft-voxel-demo/spec.md) |
| `tasks/README.md` | Этот файл |
| `tasks/manual-checklist.md` | [manual-checklist.md](manual-checklist.md) |

## Состояние покрытия API

`basic_api.md` — справочник по C API raylib, а `src/raylibos/Raylibos.cs` — фактически
опубликованные методы OneScript. Спецификации ниже — ориентиры и план, а не
синхронизируемая автоматически документация. Перед выбором метода проверяйте его наличие
в `Raylibos.cs` и сигнатуру в установленном пакете Raylib-cs из
`src/raylibos/raylibos.csproj` (XML-документация при стандартном расположении
NuGet-пакетов: `~/.nuget/packages/raylib-cs/<версия>/lib/net6.0/Raylib-cs.xml`;
окончательная проверка — сборка).

**Итог.** Покрыты базовое 2D-рисование, управление окном/мониторами, ввод (включая опрос
геймпада/тача/жестов), основные коллизии, часть 3D, базовый звук, drag-and-drop и
стандартный текст. Пользовательские шрифты, обработка Image, большинство
мешей/материалов/анимаций, потоковая музыка и низкоуровневый ввод-вывод остаются
отдельными направлениями. Точное число методов смотрите в `Raylibos.cs`: здесь намеренно
нет процента покрытия, поскольку C API и биндинг разных версий не совпадают один к одному.

**Что уже реализовано (модуль → функции):**

- **rcore / окно**: `InitWindow`, `WindowShouldClose`, `CloseWindow`, `BeginDrawing`,
  `EndDrawing`, `ClearBackground`, `SetTargetFPS`, `DrawFPS`, плюс полный набор
  состояния/размеров/мониторов/буфера обмена окна из [001](001-window-monitors/spec.md)
  (`IsWindow*`, `Set/ClearWindowState`, `Toggle*`, `Maximize/Minimize/RestoreWindow`,
  `SetWindowTitle/Icon(s)/Position/Monitor/Min/Max/Size/Opacity/Focused`,
  `Get*Screen/Render/Monitor*`, `GetWindowPosition/ScaleDPI`, `Get/SetClipboardText`,
  `Enable/DisableEventWaiting`).
- **rcore / курсор**: `ShowCursor`, `HideCursor`, `IsCursorHidden`.
- **rcore / тайминг и misc**: `GetFrameTime`, `GetTime`, `GetFPS`, `WaitTime`,
  `SetRandomSeed`, `TakeScreenshot`, `SetConfigFlags`, `OpenURL`, `EnableCursor`,
  `DisableCursor`, `IsCursorOnScreen`.
- **rcore / ввод**: клавиатура (`IsKeyPressed/Repeat/Down/Released/Up`, `GetKeyPressed`,
  `GetCharPressed`, `SetExitKey`), мышь (`IsMouseButton*`, `Get/SetMouse*`), геймпад,
  касания и жесты из [003](003-input-handling/spec.md) (кроме методов, отсутствующих в
  raylib-cs 6.0.0).
- **rcore / файлы**: `IsFileDropped` и `GetDroppedFiles` с копированием путей в массив
  OneScript.
- **rcore / камера**: `BeginMode2D`/`EndMode2D`, `BeginMode3D`/`EndMode3D`,
  `UpdateCamera` (3D), собственные конструкторы `NewCamera2D`/`NewCamera3D` + геттеры полей
  Camera2D, преобразования координат 2D/3D, экранный луч и матрицы камеры.
- **rcore / режимы и шейдеры**: render texture, `Begin/EndTextureMode`,
  `Begin/EndShaderMode`, `Begin/EndBlendMode`, `Begin/EndScissorMode`, загрузка шейдеров,
  uniform float/int/Vector2/Vector3/float[]/матрица/текстура.
- **rcore / random**: `GetRandomValue`.
- **rshapes**: `DrawCircle`, `DrawCircleGradient`, `DrawCircleLines`, `DrawEllipse`,
  `DrawEllipseLines`, `DrawRectangle`, `DrawRectangleLines`,
  `DrawRectangleGradientV/H`, `DrawRectanglePro`, `DrawTriangle`, `DrawTriangleLines`,
  `DrawLine`, `DrawLineStrip`, `DrawTriangleFan`, `DrawTriangleStrip`, `DrawPoly`,
  `DrawPolyLines`, `DrawPolyLinesEx`, `CheckCollisionRecs`, `CheckCollisionCircles`.
- **rtextures**: `LoadTexture`, `UnloadTexture`, `DrawTexture`, `DrawTextureEx`,
  `DrawTextureRec`, `DrawTexturePro`, render texture, `LoadImage`, `IsImageReady`, `Fade`,
  `ColorAlpha`, генераторы `GenImageGradientLinear/Radial/Square`, `GenImageChecked`,
  `GenImageWhiteNoise`, `GenImagePerlinNoise`, `GenImageCellular`, `LoadTextureFromImage`,
  `UnloadImage`.
- **rtext**: `DrawText`, `DrawFPS`, `MeasureText` для стандартного шрифта.
- **rmodels**: `LoadModel`, `UnloadModel`, `DrawModel`, `GetModelBoundingBox` (через alias
  `GetMeshBoundingBox`), `DrawBoundingBox`, `DrawGrid`, `DrawCube`, `DrawCubeWires`,
  `DrawLine3D`, `DrawSphere`, `CheckCollisionSpheres`, `CheckCollisionBoxes`,
  `NewBoundingBox`, `SetModelTexture` (кастомный helper, не из raylib).
- **raudio**: инициализация и закрытие устройства, проверка готовности,
  загрузка/проверка/воспроизведение/выгрузка `Sound`.

Правила выбора следующего шага и добавления методов — в
[`AGENTS.md`](../AGENTS.md) → «Добавление метода» и в
[конституции](../.specify/memory/constitution.md).

## Сводка по направлениям

Приоритет и «первый небольшой шаг» сохранены из старого плана; статус — фактический на
момент миграции (2026-12-17). Точный список открытых задач смотрите в `tasks.md`
соответствующей спецификации.

| № | Направление | Статус | Приоритет | Следующий шаг |
|---|---|---|---|---|
| 001 | [Окно и мониторы](001-window-monitors/spec.md) | `Implemented` | высокий, завершено | Архив направления; `GetClipboardImage` отсутствует в биндинге |
| 002 | [Тайминг, курсор, random, misc](002-timing-cursor-misc/spec.md) | `Implemented` | средний, основное завершено | `LoadRandomSequence`/`UnloadRandomSequence` — по потребности |
| 003 | [Ввод: клавиатура, мышь, геймпад, тач, жесты](003-input-handling/spec.md) | `Implemented` | высокий для клавиатуры/мыши | Проверка физического геймпада и тача; `GetKeyName`/`SetGamepadVibration` отсутствуют в биндинге |
| 004 | [Экран ↔ мир, режимы рендера, шейдеры](004-screen-space-render-shaders/spec.md) | `Implemented` | средний, завершено | `GetScreenToWorldRayEx` отсутствует в биндинге |
| 005 | [Примитивы, сплайны и коллизии 2D](005-shapes-splines-collisions/spec.md) | `Partially Implemented` | высокий, начато | `CheckCollisionCircleRec` и `CheckCollisionPointRec` |
| 006 | [Image (CPU)](006-image-cpu/spec.md) | `Partially Implemented` | средний, начато | `GenImageColor`/`GenImageText`, затем `ExportImage` |
| 007 | [Текстуры, NPatch и Color](007-texture-color/spec.md) | `Partially Implemented` | средний, начато | Color-утилиты (`ColorToInt`/`GetColor`), затем готовность и фильтры текстур |
| 008 | [Шрифты, текст, строковые утилиты](008-fonts-text/spec.md) | `Partially Implemented` | средний, начато | `GetFontDefault`, `LoadFont`/`LoadFontEx` и `MeasureTextEx` |
| 009 | [3D-примитивы и рисование моделей](009-3d-primitives/spec.md) | `Partially Implemented` | средний, начато | `DrawPoint3D`, `DrawCircle3D`, `DrawTriangle3D`, `DrawTriangleStrip3D`; затем `DrawSphereWires` и `DrawCylinder` |
| 010 | [Меши, материалы, анимации, 3D-коллизии](010-meshes-materials-animations/spec.md) | `Partially Implemented` | низкий, начато | Генерация мешей (`GenMesh*`) и `LoadModelFromMesh`; `CheckCollisionBoxSphere` — отдельным шагом |
| 011 | [Звук, музыка и аудиопотоки](011-audio/spec.md) | `Partially Implemented` | по потребности, начато | Настройки `Sound` (`StopSound`/`PauseSound`/`SetSoundVolume` и др.), затем потоковая музыка |
| 012 | [Файлы, кодирование, automation events](012-file-system-encoding-automation/spec.md) | `Partially Implemented` | низкий, основной шаг сделан | Проверить drag&drop вручную; остальное — по запросу |
| 013 | [Ручной кадр, камера Pro, VR](013-frame-camera-vr/spec.md) | `Not Started` | низкий | `UpdateCameraPro`; ручной кадр заблокирован до нативной сборки с `SUPPORT_CUSTOM_FRAME_CONTROL`, VR — при наличии оборудования |
| 014 | [Текстура фигур и вычисление сплайнов](014-shapes-texture-splines/spec.md) | `Not Started` | низкий, по потребности | `GetSplinePointLinear` с проверкой крайних точек |
| 015 | [Расширенные Image и пиксельные буферы](015-advanced-image-pixel-buffers/spec.md) | `Not Started` | средний для альфы, низкий для raw | `ImageAlphaCrop` на копии Image |
| 016 | [Unicode, глифы, атласы шрифтов](016-unicode-glyphs-font-atlas/spec.md) | `Not Started` | средний/низкий | `GetCodepointCount` на ASCII и кириллице |
| 017 | [Бинарные файлы, каталоги, колбэки](017-low-level-io-callbacks/spec.md) | `Not Started` | только по запросу | `LoadFileData` с копированием и выгрузкой |
| 018 | [Minecraft-подобное voxel-демо](018-minecraft-voxel-demo/spec.md) | `Implemented` (ручная приёмка частична) | отдельный пример | Завершить ручные пункты [чеклиста](018-minecraft-voxel-demo/manual-checklist.md) |
| 019 | [Инвентарь, время добычи и инструменты](019-minecraft-inventory-tools/spec.md) | `Partially Implemented` (логика, тесты и интеграция в `app.os` готовы; GUI-запуск и оконные тесты выполнены; полная ручная приёмка открыта) | отдельный пример | Завершить ручные пункты [чеклиста](019-minecraft-inventory-tools/manual-checklist.md), отметить T025/T026 и обновить статусы |
| 020 | [Расширение воксельной сцены и дневное освещение](020-minecraft-scene-lighting/spec.md) | `Implemented` | отдельный пример | Завершена [ручная приёмка](020-minecraft-scene-lighting/manual-checklist.md) |
| 021 | [Ходьба, прыжок и полёт в воксельном демо](021-minecraft-player-physics/spec.md) | `Implemented` | отдельный пример | Завершена [ручная приёмка](021-minecraft-player-physics/manual-checklist.md) |
| 022 | [Рука, инструменты и анимация добычи](022-voxel-mining-animation/spec.md) | `Implemented` | отдельный пример | Завершена [ручная приёмка](022-voxel-mining-animation/manual-checklist.md) |
| 023 | [2D-демо частиц](023-particles-demo/spec.md) | `Implemented` | отдельный пример | Ручная приёмка завершена |

Локальный указатель `.specify/feature.json` хранит выбранное направление. Перед реализацией
сверяйте статус с кодом: план и спецификации могут устареть.

## Что выяснилось при миграции

Статусы и заметки сверялись с `src/raylibos/Raylibos.cs`, тестами `src/test*.os`,
установленным raylib-cs 6.0.0 (XML/рефлексия) и поставляемой нативной raylib 5.5.
Наиболее важные расхождения старых карточек с фактом; подробности — в `plan.md` и
`contracts/public-api.md` соответствующих спецификаций:

- **003:** `ВремяУдержанияЖеста`/`GetGestureHoldDuration` возвращает **секунды**, а не
  миллисекунды (как в `basic_api.md` и нативной raylib 5.5). `README.md` исправлен в ходе
  миграции; XML raylib-cs 6.0.0 по-прежнему ошибочно указывает миллисекунды.
- **004:** `GetScreenToWorldRay` опубликован как `ЛучИзЭкрана`/`GetMouseRay`, проверки
  готовности — `ШейдерГотов`/`IsShaderReady` и
  `ТекстураРендераГотова`/`IsRenderTextureReady`. У `Vector3` нет покомпонентных геттеров
  в OneScript: значение можно только передать в методы.
- **005:** `src/testRoundedRect.os`, обещанный карточкой, отсутствует; его создание
  запланировано задачей T016.
- **006:** все 30 C-методов карточки есть в raylib-cs 6.0.0; мутаторы `Image *`
  оборачиваются через `ImageWrapper` с записью результата обратно.
- **007:** `IsRenderTextureReady` уже реализован; остаются `IsTextureReady`,
  фильтры/обёртки, NPatch, `DrawTextureV` и Color-утилиты.
- **008:** `TextFormat` в raylib-cs 6.0.0 невариативный (форматирование небезопасно), а
  `TextToFloat` отсутствует — оба вне объёма; TTF-ассета для шрифтов в `resources/` пока
  нет.
- **010:** alias `GetMeshBoundingBox` исторически принимает `Model` и вызывает
  `GetModelBoundingBox`; C-метод `GetMeshBoundingBox(Mesh)` не обёрнут и получает отдельный
  alias в рамках 010. У новых проверок готовности нативная 5.5 экспортирует `Is*Valid`,
  поэтому нужен fallback по `EntryPointNotFoundException` (как у `IsSoundReady`).
- **011:** у `IsSoundReady` уже есть fallback на нативный `IsSoundValid`; новым `IsMusicReady`/
  `IsAudioStreamReady`/`IsWaveReady` нужен такой же. Callback/processor API отложено до
  отдельного сценария; часть Wave/Sound-методов, названных в карточке отсутствующими,
  фактически есть в биндинге (учтено в объёме 011).
- **013:** поставляемая нативная raylib 5.5.0 собрана без `SUPPORT_CUSTOM_FRAME_CONTROL`:
  её `EndDrawing` сам обменивает буферы и опрашивает ввод, поэтому ручной кадр
  (`SwapScreenBuffer`/`PollInputEvents`) невозможен без отдельного решения о пересборке
  `dependency/`. Первый шаг — `UpdateCameraPro`.
- **015:** `GetPixelColor`/`SetPixelColor` требуют `void*` и вынесены вне объёма;
  `ImageFromChannel`, `ImageKernelConvolution` и `ImageDrawTriangle*` отсутствуют в
  биндинге.
- **016:** `GetCodepointNext`/`Previous` и `DrawTextCodepoints` — только pointer-перегрузки;
  `LoadFontData` в биндинге имеет 6 параметров (без выходного `glyphCount`). `TextFormat` и
  `TextToFloat` вне объёма, как в 008.
- **017:** `LoadFileText`/`SaveFileText`/`UnloadFileText` в биндинге **есть** (только
  pointer-перегрузки) и включены в объём; `FileRename`/`Remove`/`Copy`/`Move` и hash/FS-
  функции отсутствуют; колбэки и `MemAlloc`/`MemRealloc` отложены.
- **018 (Minecraft):** рамка цели в коде 1.02 против 1.005 в ТЗ; в старом плане P95
  указан как 4.24–6.23 мс, а в итоговых таблицах — 3.92/4.11/5.02 мс; ручные GUI-пункты
  остаются открытыми.
- **019 (Minecraft):** расширяет 018 конечным инвентарём (`DIRT 16`, `WATER 8`, `WOOD 8`),
  добычей удержанием ЛКМ с прогрессом и инструментами `HAND`/`SHOVEL`/`AXE` (4/5).
  Мгновенное удаление, безлимитная установка и отсутствие инвентаря заменены; остальные
  ограничения 018 сохранены. Старый вызов `Редактирование.Поставить` без пятого
  аргумента сохраняет поведение 018 и не проверяет запас; `app.os` всегда передаёт
  инвентарь. `dotnet build`, `oscript -check` 16 скриптов и все шесть headless-тестов
  (`testInventory.os` → `Inventory: OK`, `testMining.os` → `Mining: OK`) зелёные;
  независимое ревью блокеров не нашло. 2026-12-17 после разблокировки CUA
  (`sessionLocked=false`) выполнены GUI-запуск и оконные тесты: `app.os` запущен из корня,
  окно 960×568 (контент 960×540), GLSL 330 скомпилирован, стартовый HUD подтверждён
  скриншотом/OCR (`Block: DIRT`, `Count: 16`, `Tool: HAND`, `Inventory: DIRT 16  WATER 8
  WOOD 8`, `Cursor captured`), окно прожило ~139 с и закрыто через `AXCloseButton` с exit 0
  (`Window closed successfully`, shader/textures выгружены); `testLighting.os` →
  `Lighting: OK`, `testPerformance.os` → `Performance profiles: DONE` (новые числа и
  пояснение отличия от 018 — в `plan.md`; причина не изолирована, это не доказательство
  регрессии). Повторный запуск и CUA-инъекция `4`/`Tab` после `app.activate` не дали
  подтверждённого изменения HUD — это не проверка механики; ручные пункты чеклиста
  остаются открытыми, T025/T026 — `[ ]`. `Добыча.os` получает соседний
  `Редактирование` через `Вычислить` из контекста: в `app.os` и тестах это работает,
  standalone-пользователю нужен полный `#Использовать` примера (подробнее — в `plan.md`).
- **Не все методы покрыты примерами** (не незавершённая реализация, а пробелы приёмки):
  иконки/мониторы/буфер обмена (001), `TakeScreenshot`/`OpenURL` (002), значения
  кнопок/осей геймпада (003), `SetShaderValueMatrix`/`SetShaderValueTexture` (004) —
  перечислено в `Risks`/`Out of Scope` соответствующих планов.

## Проверки изменений

Команды сборки и синтаксиса — в [`AGENTS.md`](../AGENTS.md). Кратко из корня репозитория:

```bash
dotnet build src/raylibos/raylibos.csproj
for script in src/test*.os; do oscript -check "$script" || exit 1; done
oscript -check examples/physics/app.os
oscript -check examples/minecraft/app.os
```

Поведение оконных и звуковых методов `-check` не проверяет: для них нужен реальный запуск
с графическим окружением либо явная пометка «визуальная проверка не выполнялась».
Ручные сценарии и формат отчёта — в [manual-checklist.md](manual-checklist.md).
