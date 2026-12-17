# Implementation Plan: Меши, материалы, анимации и 3D-коллизии

**Branch**: `010-meshes-materials-animations` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/010-meshes-materials-animations/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить публичный контекст `Рейлиб`/`Raylib` методами модуля rmodels, которых ещё нет в `src/raylibos/Raylibos.cs`: 8 основных (и 3 дополнительных по потребности) генераторов мешей, модель из меша, отрисовку меша, ограничивающий бокс меша, raycast-коллизии, материалы и скелетные анимации. Уже реализованы и сохраняются `CheckCollisionSpheres`, `CheckCollisionBoxes`, `NewBoundingBox`, `LoadModel`, `SetModelTexture` и смежные 3D-методы. Особое внимание — конфликту имени `GetMeshBoundingBox`: существующий alias фактически обёртывает `GetModelBoundingBox(Model)`, поэтому C-метод `GetMeshBoundingBox(Mesh)` получает новый непересекающийся alias. Методы, требующие отдельного исследования владения массивами и указателями (`LoadMaterials`, `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh`), в минимальный объём не входят.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A — исходный код, примеры и документация; новые ассеты не требуются, кроме тестового анимированного ассета для скелетной анимации (нужен для полноценной приёмки, требует явной лицензии).

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` для затронутых скриптов; самопроверяющиеся примеры `src/testMeshGen.os`, `src/testRayCollision.os`, `src/testMaterials.os`, `src/testAnimatedModel.os`; существующие `src/testCollisions3D.os` и `src/testModelTexture.os`; ручная визуальная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС (Windows/Linux/macOS) с OpenGL для оконных демо; проверки сфер/боксов/«бокс–сфера» работают без окна.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; генерация мешей и проверки коллизий — один вызов raylib; raycast по мешу — по треугольникам меша силами raylib; дополнительная память — только обёртки/конверты владения.

**Constraints**: сырые указатели не возвращаются в OneScript; существующие публичные имена неприкосновенны; `dependency/`, версии пакетов и `.csproj` не меняются; `LoadModelFromMesh` требует однозначного правила выгрузки; ручные пункты не отмечать без реального запуска.

**Scale/Scope**: около 36 новых методов в `src/raylibos/Raylibos.cs` (включая 3 дополнительных генератора, вспомогательную матрицу и геттеры `RayCollision`); 4 новых/расширенных примера; разделы `README.md`; контракт `contracts/public-api.md`; `specs/manual-checklist.md` (дополняется при реализации).

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ с оговоркой по `GetMeshBoundingBox`. Существующие пары (`ЗагрузитьМодель`/`LoadModel`, `ВыгрузитьМодель`/`UnloadModel`, `УстановитьТекстуруМодели`/`SetModelTexture`, `НарисоватьМодель`/`DrawModel`, `ПолучитьОграничивающийБокс`/`GetMeshBoundingBox`, `НовыйОграничивающийБокс`/`NewBoundingBox`, `ПересекаютсяСферы`/`CheckCollisionSpheres`, `ПересекаютсяБоксы`/`CheckCollisionBoxes`) не переименовываются и не меняют смысл. Английский alias нового Mesh-варианта `GetMeshBoundingBox(Mesh)` **не может** совпадать с занятым `GetMeshBoundingBox`; вводится новый alias (кандидат — `GetMeshBounds`, русское имя — `ПолучитьГраницыМеша`), который фиксируется в контракте и `README.md`. Отклонение не является нарушением: конституция прямо требует не переименовывать занятые имена и явно фиксировать подобные исторические соответствия.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Наличие и сигнатуры сверены по `Raylib-cs.xml` и таблице методов `Raylib-cs.dll` (monodis), экспорты — по `dependency/MacOS/libraylib.dylib` и `dependency/Linux/libraylib.so.5.5.0`. `GetMeshBoundingBox(Mesh)` в биндинге есть, но обёртка его не вызывает; `GetModelBoundingBox(Model)` — вызывает. `LoadMaterials` и advanced-меши в биндинге есть, но вынесены вне минимального объёма по причинам владения. Для `IsModelReady`/`IsMaterialReady` учтено расхождение имён с нативной 5.5 (`IsModelValid`/`IsMaterialValid`).
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Логические проверки (`CheckCollisionBoxSphere`, геттеры `RayCollision`, ограничивающий бокс) выполняются без окна или до отрисовки; визуальные — в окнах с авто-закрытием. Сборка и `oscript -check` входят в задачи и не выдаются за проверку поведения. Ручные пункты остаются открытыми до реального запуска; отсутствие анимированного ассета фиксируется явно.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. `LoadModelFromMesh` + `UnloadModel` — единое владение мешом; отдельный меш выгружается через `UnloadMesh`; список анимаций возвращается непрозрачным контейнером и освобождается один раз; сырые указатели не покидают обёртку. `dependency/`, `.csproj`, `src/raylibos/Raylibos.cs` чужих направлений, `examples/` не затрагиваются.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён и ограничениями; `Status` и галочки отражают фактическое состояние; расхождения старой карточки зафиксированы в разделе «Current Implementation State».
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md` и `contracts/public-api.md`; работа начинается с открытой задачи `- [ ] T###` и заканчивается проверками, отметкой `[x]` и обновлением статуса.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/010-meshes-materials-animations/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, преобразования IValue, контейнер анимаций
src/testCollisions3D.os           # существующий: сферы/боксы, оконная 3D-сцена (не ломать)
src/testModelTexture.os           # существующий: LoadModel/SetModelTexture/GetModelBoundingBox
src/testMeshGen.os                # новый: генераторы, LoadModelFromMesh, DrawMesh, GetMeshBounds
src/testRayCollision.os           # новый: CheckCollisionBoxSphere и raycast (луч из экрана)
src/testMaterials.os              # новый: LoadMaterialDefault, SetMaterialTexture, SetModelMeshMaterial
src/testAnimatedModel.os          # новый: скелетная анимация (нужен анимированный ассет)
resources/castle.obj              # существующий ассет модели
resources/castle_diffuse.png      # существующая текстура
resources/raylib_logo.png         # существующая текстура для материалов
README.md                         # раздел «3D Модели», «Коллизии 3D», «Тестовые файлы»
specs/manual-checklist.md         # ручная приёмка (G4 и новые сценарии)
```

**Structure Decision**: одиночный проект-библиотека. Все публичные методы добавляются в существующий класс `Raylibos` в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; документация — в `README.md`; ручная приёмка — в `specs/manual-checklist.md`; контракт — в каталоге спецификации.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 886–979), `src/testCollisions3D.os`, `src/testModelTexture.os`, `README.md` (строки 442–506, 535) и raylib-cs 6.0.0 / нативной raylib 5.5.

**Уже реализовано и подтверждено:**

- `LoadModel`, `UnloadModel`, `DrawModel`, `SetModelTexture` (кастомный helper, не из raylib), `GetMeshBoundingBox` (фактически `GetModelBoundingBox`), `NewBoundingBox`, `CheckCollisionSpheres`, `CheckCollisionBoxes`, `DrawBoundingBox`, `DrawGrid` — `src/raylibos/Raylibos.cs:886-971`.
- `src/testCollisions3D.os` — логические проверки `ПересекаютсяСферы`/`ПересекаютсяБоксы`, `НовыйОграничивающийБокс` и 2-секундная 3D-сцена; подтверждает реализованные коллизии.
- `src/testModelTexture.os` — `ЗагрузитьМодель`, `УстановитьТекстуруМодели`, `ПолучитьОграничивающийБокс(Модель)` и отрисовка; подтверждает, что `ПолучитьОграничивающийБокс` принимает модель.
- `README.md`: «3D Модели» (строки 442–488), «Коллизии 3D» (490–506), строка 535 о `src/testCollisions3D.os`; `ПолучитьОграничивающийБокс(model)` документирован как бокс модели.
- `resources/castle.obj`, `resources/castle_diffuse.png`, `resources/raylib_logo.png` пригодны для материалов/raycast.

**Открыто:** 8 основных и 3 дополнительных генератора мешей; `LoadModelFromMesh`, `IsModelReady`, `UnloadMesh`, `DrawMesh`, `GetMeshBoundingBox(Mesh)`; `CheckCollisionBoxSphere` и 5 raycast-функций с геттерами `RayCollision`; 5 методов материалов; 4 метода анимаций; примеры и документация.

**Расхождения старой карточки с фактическим состоянием:**

- **`GetMeshBoundingBox`.** В `src/raylibos/Raylibos.cs:936-941` `[ContextMethod("ПолучитьОграничивающийБокс", "GetMeshBoundingBox")]` принимает `IValue model` и вызывает `Raylib.GetModelBoundingBox(IValueToModel(model))`. C-метод `GetMeshBoundingBox(Mesh)` в биндинге 6.0.0 и нативной 5.5 **есть**, но **не обёрнут**; английский alias и русское имя исторически заняты Model-вариантом. Считать `GetMeshBoundingBox(Mesh)` реализованным нельзя.
- **`LoadMaterials` и advanced-меши.** Старая карточка говорит, что `LoadMaterials`, `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh` «пока отсутствуют». Фактически они **присутствуют** в raylib-cs 6.0.0 (и экспортируются нативной 5.5), но не обёрнуты; причина — владение нативными массивами/указателями и матрицами экземпляров. В плане они вне минимального объёма, а не «отсутствуют в биндинге».
- **`IsModelReady`/`IsMaterialReady`.** В биндинге 6.0.0 методы называются `Is*Ready`; нативная raylib 5.5 экспортирует `IsModelValid`/`IsMaterialValid` (аналогично `IsSoundReady` → `IsSoundValid`). Без fallback вызов упадёт; в биндинге `IsModelAnimationValid` совпадает с нативным именем.
- **`src/testMeshGen.os`.** Упомянут в старой карточке как тестовый скрипт, но в репозитории отсутствует; задача на его создание открыта и не считается выполненной.
- **`src/testCollisions3D.os`.** Существует и подтверждает реализованное; описание «автоматическое закрытие окна» верно (2 с).
- **`SetModelTexture`.** Это не метод raylib, а кастомный helper, изменяющий `Materials[0].Maps[0].Texture`; в контракте помечается отдельно и не выдаётся за C-метод.
- **Анимированный ассет.** В `resources/` нет анимированной модели; старая карточка не упоминает это предусловие. Для скелетной анимации нужен ассет с явной лицензией либо приёмка ограничивается обработкой ошибок.

## Technical Decisions & Constraints

1. **Конфликт `GetMeshBoundingBox`.** Занятые пары `ПолучитьОграничивающийБокс`/`GetMeshBoundingBox` сохраняются за `GetModelBoundingBox(Model)` (уже используется в `src/testModelTexture.os` и `README.md`). Для C-метода `GetMeshBoundingBox(Mesh)` вводится новый свободный alias, например `GetMeshBounds` (русское имя — кандидат `ПолучитьГраницыМеша`); перед реализацией проверить отсутствие обоих имён. В `plan.md` и `contracts/public-api.md` соответствие фиксируется явно, чтобы alias не ввёл в заблуждение.
2. **Проверки готовности и нативные имена.** Для `IsModelReady` и `IsMaterialReady` реализовать fallback: сначала вызов биндинга, при `EntryPointNotFoundException` — `DllImport("raylib", EntryPoint="IsModelValid"/"IsMaterialValid")` по образцу `IsSoundReady`/`IsSoundValid` (`src/raylibos/Raylibos.cs:51-52, 1597-1613`). Флаг запоминается статически; `IsModelAnimationValid` в биндинге и нативной 5.5 совпадает и fallback не требует.
3. **Типы-структуры с указателями (`Mesh`, `Material`, `ModelAnimation`, `RayCollision`, `Matrix`).** Принимаются/возвращаются как `IValue` через `COMWrapperContext.Create`/`MarshalIValue`; добавить приватные `IValueToMesh`, `IValueToMaterial`, `IValueToRayCollision` (по образцу `IValueToModel`, `IValueToBoundingBox`). `Mesh` содержит указатели на буферы, поэтому передача структуры по значению не передаёт владение: обёртка не освобождает входные меш/материал и не сохраняет их после вызова.
4. **Владение при `LoadModelFromMesh`.** В raylib 5.5 `LoadModelFromMesh` делает поверхностную копию меша (`model.meshes[0] = mesh`), а `UnloadModel` вызывает `UnloadMesh` для каждого меша. Следствие: после `LoadModelFromMesh` исходный меш **нельзя** выгружать через `UnloadMesh` (двойная выгрузка); выгружается только модель. Меш, созданный генератором и не переданный в модель, выгружается через `UnloadMesh`. Это фиксируется в `README.md`, контракте и примере.
5. **Анимации.** `LoadModelAnimations` возвращает `ModelAnimation*` + счётчик; превращать указатель в `Массив` OneScript без контракта нельзя (старая карточка). Решение: непрозрачный контекст-контейнер (например, класс `АнимацииМодели` по образцу `ImageWrapper`/`AutoContext`) с количеством анимаций, применением кадра по индексу и выгрузкой; либо эквивалентный контейнер, хранящий указатель и `count`. `UpdateModelAnimation` принимает модель, контейнер и индекс/кадр; `IsModelAnimationValid` — модель, контейнер/индекс; `UnloadModelAnimations` освобождает все анимации и массив ровно один раз. Сырой указатель в OneScript не возвращается. `UnloadModelAnimation` для одиночной анимации в минимальный объём не входит.
6. **`RayCollision`.** Новый тип-значение с полями `Hit`, `Distance`, `Point`, `Normal`. Возвращается через `COMWrapperContext.Create`; для чтения из OneScript добавить геттеры по образцу `ЛучПозиция`/`ЛучНаправление`: `RayCollisionHit`/`RayCollisionDistance`/`RayCollisionPoint`/`RayCollisionNormal` (русские имена выбираются при реализации, кандидаты — `ЕстьПопаданиеЛуча`, `ДистанцияЛуча`, `ТочкаЛуча`, `НормальЛуча`). Отдельный конструктор `NewRay` не вводится: луч берётся из `ЛучИзЭкрана` (`GetMouseRay`); при необходимости headless-теста вопрос рассматривается отдельно.
7. **Матрица преобразования.** `DrawMesh(Mesh, Material, Matrix)` и `GetRayCollisionMesh(Ray, Mesh, Matrix)` требуют `Matrix`. Матрицы уже возвращаются как `IValue` (`МатрицаКамеры3D`/`GetCameraMatrix`); для единичной матрицы добавить вспомогательную обёртку существующего метода биндинга `MatrixIdentity` (кандидат `ЕдиничнаяМатрица`), при необходимости — `MatrixTranslate`. Это вспомогательный API, а не замена матриц камеры; фиксируется в контракте.
8. **`DrawMesh` и материалы.** `DrawMesh` принимает меш, материал и матрицу по значению и ничего не освобождает. `LoadMaterialDefault` возвращает материал по значению; `UnloadMaterial` освобождает его карты (`maps`) и должен вызываться ровно один раз. `SetMaterialTexture` принимает `IValue material`, числовой `mapType` (приводится к `MaterialMapIndex`) и `IValue texture`; текстура не выгружается, её владелец — вызывающий. `SetModelMeshMaterial` принимает `IValue model`, `meshId`, `materialId`; индексы не валидируются.
9. **`UnloadModel` и текстуры.** `UnloadModel` выгружает меши, карты материалов, массивы модели и скелет, но **не выгружает** текстуры и шейдеры; вызывающий освобождает их сам (как в `src/testModelTexture.os`, где текстура выгружается до модели).
10. **`GenMeshHeightmap`/`GenMeshCubicmap`.** Принимают `Image`; обёртка получает его через `ImageWrapper` (`IValueToImage`), не забирает владение и не выгружает изображение. Ошибка загрузки изображения — ответственность вызывающего.
11. **Граничные значения.** Нулевые/отрицательные размеры и количество сегментов, `sides < 3`, индексы вне диапазона, кадр анимации вне `[0, FrameCount)` не валидируются обёрткой; поведение определяется raylib и фиксируется тестом. `GetRayCollisionMesh` на незагруженном в GPU меше не гарантирует результат.
12. **Вне объёма.** `LoadMaterials` (массив материалов с нативным владением), `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh` — есть в биндинге 6.0.0, но требуют отдельной стратегии владения/указателей; не оборачиваются в минимальном объёме. `UnloadModelAnimation` (одиночная выгрузка), `UpdateModelAnimationBones` и прочие методы вне перечня карточки — вне объёма. `UpdateCamera`, `DrawBoundingBox`, `DrawGrid` уже реализованы и относятся к смежным направлениям ([009](../009-3d-primitives/spec.md), [013](../013-frame-camera-vr/spec.md)); поведение не меняется.
13. **Документация и приёмка.** `README.md` обновляется вместе с реализацией; ручные сценарии — в `specs/manual-checklist.md` (G4 и новые). Отсутствие GUI или анимированного ассета не имитируется: пункт остаётся открытым и указывается в отчёте.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testMeshGen.os
oscript -check src/testRayCollision.os
oscript -check src/testMaterials.os
oscript -check src/testAnimatedModel.os
oscript -check src/testCollisions3D.os
oscript -check src/testModelTexture.os
```

Ожидаемые результаты:

- `dotnet build` — сборка без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого существующего скрипта; синтаксис проверен, но вызовы и загрузка DLL этим не проверяются.
- `oscript src/testMeshGen.os` — окно открывается, генераторы и модель из меша рисуются без исключений, проверка `GetMeshBounds` проходит, ресурсы выгружаются один раз, окно закрывается автоматически; визуальный результат фиксируется по `specs/manual-checklist.md`.
- `oscript src/testRayCollision.os` — логические проверки `CheckCollisionBoxSphere` до окна не бросают исключений; raycast в окне возвращает `Hit`/дистанцию/точку/нормаль; окно закрывается автоматически.
- `oscript src/testMaterials.os` / `src/testAnimatedModel.os` — при наличии анимированного ассета модель отрисовывается в позе кадра; при отсутствии ассета запуск анимационного примера откладывается и это явно отмечается.
- `oscript src/testCollisions3D.os` и `oscript src/testModelTexture.os` — прежнее поведение сохранено; `testModelTexture.os` продолжает вызывать `ПолучитьОграничивающийБокс(Модель)`.
- Ручные пункты отмечаются только после реального запуска; при отсутствии GUI фиксируется «визуальная проверка не выполнялась».

## Out of Scope

- `LoadMaterials` — есть в биндинге 6.0.0, но возвращает массив материалов с нативным владением; нужна стратегия освобождения каждого ресурса (аналогично контейнеру анимаций).
- `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh` — есть в биндинге, но требуют исследования владения буферами/указателями и матрицами экземпляров.
- `UnloadModelAnimation` (одиночная), `UpdateModelAnimationBones` и прочие методы вне перечня карточки; `GetMeshBoundingBox` под занятым alias не переименовывается.
- `UpdateCamera`, `DrawBoundingBox`, `DrawGrid` — уже реализованы, относятся к смежным направлениям и не переделываются.
- Новый конструктор `Ray`/`NewRay`, изменение версий пакетов и `dependency/`, новые анимированные ассеты без явной лицензии.

## Risks

- **Анимированный ассет отсутствует.** Без файла с анимацией скелета нельзя проверить `UpdateModelAnimation` и `IsModelAnimationValid` в реальном сценарии; задача остаётся открытой до добавления ассета с лицензией.
- **Владение при `LoadModelFromMesh`.** Ошибка в примере или документации может привести к двойной выгрузке меша; правило должно быть явно проверено в `testMeshGen.os` и `README.md`.
- **Alias для Mesh-бокса.** Новое имя `GetMeshBounds` может пересечься с именами из параллельных направлений или будущих задач; перед реализацией обязательна проверка `[ContextMethod]` и `README.md`.
- **Нативные имена проверок.** Без fallback `IsModelReady`/`IsMaterialReady` упадут на поставляемой raylib 5.5; fallback нужно подтвердить запуском, а не только сборкой.
- **Raycast в тесте.** Для луча из экрана результат зависит от позиции мыши и размера окна; тест должен использовать предсказуемую сцену (луч в центр/известную точку) или явную проверку промаха, а не хрупкие ожидания.
- **Граничные случаи raylib.** Касание сферы/бокса и попадание луча в границу зависят от реализации 5.5; фиксируются фактическим поведением.
