# Implementation Plan: 3D-примитивы и рисование моделей

**Branch**: `009-3d-primitives` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/009-3d-primitives/spec.md` (файл [spec.md](./spec.md)).

## Summary

Добавить в контракт `Рейлиб`/`Raylib` 22 метода rmodels: базовые 3D-примитивы (точки, окружности, треугольники, полоса треугольников, `*V`-куб, сферы с сегментами, плоскость, луч), цилиндры/капсулы, расширенные варианты рисования модели и три вида биллбордов. Существующие `DrawLine3D`, `DrawSphere`, `DrawCube`, `DrawCubeWires`, `DrawGrid`, `DrawModel`, `DrawBoundingBox` сохраняются. Новых типов и ассетов не требуется: `Ray` уже приходит из `ЛучИзЭкрана`, модель и текстуры есть в `resources/`.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A — новые ассеты не требуются; используются `resources/castle.obj`, `resources/castle_diffuse.png`, `resources/raylib_logo.png`.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build`, `oscript -check`, расширенный `src/test3dPrimitives.os`, новые `src/test3dModelDraw.os` и `src/test3dCylinders.os` (авто-закрытие), существующие `src/test3d.os`, `src/testModelTexture.os`, `src/testCollisions3D.os`; ручная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС с OpenGL; все 3D-методы требуют созданного окна и выполняются в 3D-режиме (`НачатьРежим3D`/`ЗакончитьРежим3D`).

**Project Type**: библиотека (внешняя компонента OneScript) + примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; каждый примитив — один вызов raylib; полоса треугольников копирует массив `Vector3` один раз.

**Constraints**: сырые указатели не возвращаются; модель/текстура/камера принадлежат вызывающему и выгружаются ровно один раз; версии пакетов, `dependency/` и `resources/` не меняются; существующие имена сохраняются.

**Scale/Scope**: 22 новых метода + `IValueToRay` + хелпер массива `Vector3` в `src/raylibos/Raylibos.cs`; 2 новых примера и расширение `src/test3dPrimitives.os`; разделы `README.md`; контракт.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Существующие пары (`НарисоватьЛинию3D`, `НарисоватьСферу`, `НарисоватьКуб`, `НарисоватьКубЛиния`, `НарисоватьСетку`, `НарисоватьМодель`, `НарисоватьОграничивающийБокс`) сохраняются; исторический alias `GetMeshBoundingBox` (фактически вызывает `GetModelBoundingBox` и принимает `Model`) не затрагивается. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias равны именам raylib-cs. `DrawRay` принимает `Ray` через новый `IValueToRay`; публичный `NewRay` не вводится.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Все 24 C-функции карточки присутствуют в raylib-cs 6.0.0 (проверено XML и рефлексией): `DrawTriangleStrip3D` имеет перегрузки `Vector3[]` и `Vector3*`; `DrawRay(Ray, Color)`; `DrawBillboard*` принимают `Camera3D`; `DrawModelEx`/`Wires*` — `Model`. Отсутствующих методов нет; `NewRay` в биндинге отсутствует и не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Каждая история проверяется оконным демо с авто-закрытием; визуальные пункты не отмечаются без реального запуска; `-check` не выдаётся за проверку поведения.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Функции отрисовки не создают и не выгружают ресурсы; модель и текстура выгружаются вызывающим ровно один раз; новые ассеты не добавляются; меши/материалы/анимации/raycast/3D-коллизии остаются в `010-meshes-materials-animations`.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён, примерами, требованием 3D-режима и владением; `tasks.md` и `Status` отражают фактическое состояние; расхождения карточки (`NewRay`, отсутствие новых ассетов, текущее состояние тестов) зафиксированы.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/009-3d-primitives/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, IValueToRay, хелпер массива Vector3, IValueTo*
src/test3dPrimitives.os           # базовые 3D-примитивы и луч; авто-закрытие (расширяется)
src/test3dModelDraw.os            # DrawModelEx/Wires* и биллборды (новый, окно, авто-закрытие)
src/test3dCylinders.os            # цилиндры и капсулы (новый, окно, авто-закрытие)
src/test3d.os                     # существующая интерактивная 3D-сцена с кубами/сферой/линией (сохраняется)
src/testModelTexture.os           # существующий пример модели с текстурой (сохраняется)
src/testCollisions3D.os           # существующий пример 3D-коллизий (сохраняется)
examples/minecraft/app.os         # существующее voxel-демо (регрессионная проверка синтаксиса)
README.md                         # разделы «3D Графика», «3D Модели», список тестов
specs/manual-checklist.md         # ручная визуальная приёмка
```

**Structure Decision**: одиночный проект-библиотека. Все обёртки и хелперы — в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; документация — `README.md`; контракт и приёмка — в каталоге спецификации и `specs/manual-checklist.md`.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 886–979), `src/test3d.os`, `src/test3dPrimitives.os`, `src/testModelTexture.os`, `src/testCollisions3D.os`, `README.md` и raylib-cs 6.0.0.

**Уже реализовано и подтверждено:**

- `НарисоватьЛинию3D`/`DrawLine3D` — 886–890; `НарисоватьСферу`/`DrawSphere` — 892–896; `НарисоватьКуб`/`DrawCube` — 898–902; `НарисоватьКубЛиния`/`DrawCubeWires` — 904–908; `НарисоватьМодель`/`DrawModel` — 930–934; `НарисоватьОграничивающийБокс`/`DrawBoundingBox` — 961–965; `НарисоватьСетку`/`DrawGrid` — 967–971.
- Связанные существующие методы (не входят в изменения): `ЗагрузитьМодель`/`LoadModel` (910–915), `ВыгрузитьМодель`/`UnloadModel` (917–921), `УстановитьТекстуруМодели`/`SetModelTexture` (923–928), `ПолучитьОграничивающийБокс`/`GetMeshBoundingBox` (936–941; исторический alias вызывает `GetModelBoundingBox`), `НовыйОграничивающийБокс`/`NewBoundingBox` (943–947), `ПересекаютсяСферы`/`CheckCollisionSpheres` (949–953), `ПересекаютсяБоксы`/`CheckCollisionBoxes` (955–959), `ОбновитьКамеру`/`UpdateCamera` (973–979), `ЛучИзЭкрана`/`GetMouseRay` (664–681), `ЛучПозиция`/`RayPosition`, `ЛучНаправление`/`RayDirection` (683–693).
- `src/test3d.os`: интерактивная сцена с кубами, сферой, линией. `src/test3dPrimitives.os`: короткая сцена с линией и сферой, авто-закрытие 2 с. `src/testModelTexture.os`: замок `.obj` с текстурой, `DrawModel`, `DrawGrid`, `DrawBoundingBox`; интерактивный. `src/testCollisions3D.os`: 3D-коллизии и сцена; авто-закрытие 2 с.
- `README.md`: «3D Графика» (219–237), «3D Модели» (442–490), список тестов (526, 533–535).

**Открыто:** 22 метода: `DrawPoint3D`, `DrawCircle3D`, `DrawTriangle3D`, `DrawTriangleStrip3D`, `DrawCubeV`, `DrawCubeWiresV`, `DrawSphereEx`, `DrawSphereWires`, `DrawCylinder`, `DrawCylinderEx`, `DrawCylinderWires`, `DrawCylinderWiresEx`, `DrawCapsule`, `DrawCapsuleWires`, `DrawPlane`, `DrawRay`, `DrawModelEx`, `DrawModelWires`, `DrawModelWiresEx`, `DrawBillboard`, `DrawBillboardRec`, `DrawBillboardPro`; хелпер `IValueToRay` и массив `Vector3`; примеры `test3dModelDraw.os`, `test3dCylinders.os`; расширение `test3dPrimitives.os`; документация.

**Расхождения и уточнения:**

- Все 24 C-функции карточки присутствуют в raylib-cs 6.0.0; отсутствующих среди них нет. Утверждение карточки «новые типы и ассеты не требуются» верно для ассетов, но для `DrawRay` нужен новый `IValueToRay` (сам тип `Ray` уже есть через `ЛучИзЭкрана`).
- `NewRay` в raylib-cs 6.0.0 отсутствует (подтверждено рефлексией); карточка и не требует его, если луч берётся из камеры. Отдельный конструктор не добавляется.
- `src/test3dPrimitives.os` уже существует (линия и сфера, автозакрытие) — расширяется, а не создаётся заново; `src/test3dModelDraw.os` и `src/test3dCylinders.os` отсутствуют и создаются в этой работе.
- `DrawModel` принимает только равномерный масштаб (`float`) — подтверждено; расширенные варианты добавляются.
- `GetMeshBoundingBox` исторически вызывает `GetModelBoundingBox` и принимает `Model` — это существующее поведение, не меняется (см. конституцию, принцип I).

## Technical Decisions & Constraints

1. **`Ray` для `DrawRay`.** Публичного конструктора `NewRay` в raylib-cs 6.0.0 нет; `Ray` уже возвращается `ЛучИзЭкрана`/`GetMouseRay`, компоненты читаются `ЛучПозиция`/`ЛучНаправление`. Добавляется приватный `IValueToRay` (по образцу `IValueToTexture2D`: `(Ray)COMWrapperContext.MarshalIValue(ray)`); `DrawRay(ray, color)` принимает `IValue`-луч. Передача не-`Ray` — ошибка типа OneScript. Raycast-коллизии и `RayCollision` — в `010-meshes-materials-animations`.
2. **Массив `Vector3` в `DrawTriangleStrip3D`.** В raylib-cs 6.0.0 есть перегрузки `Vector3[]` и `Vector3*`. Переиспользуется существующий паттерн `DrawLineStrip`/`DrawTriangleFan`/`DrawTriangleStrip` (`COMWrapperContext.MarshalIValue` → динамический массив → `Vector3[]` → перегрузка массива или `fixed`); при необходимости — приватный хелпер чтения массива `Vector3`. Массив с менее чем тремя точками — no-op без исключения; не-массив — ошибка типа.
3. **Порядок аргументов и семантика.** `DrawPoint3D(position, color)`; `DrawCircle3D(center, radius, rotationAxis, rotationAngle, color)` (угол в градусах); `DrawTriangle3D(v1, v2, v3, color)`; `DrawCubeV(position, size, color)`; `DrawCubeWiresV(position, size, color)`; `DrawSphereEx(centerPos, radius, rings, slices, color)`; `DrawSphereWires(centerPos, radius, rings, slices, color)`; `DrawPlane(centerPos, size Vector2, color)`; `DrawRay(ray, color)`.
4. **Цилиндры и капсулы.** `DrawCylinder(position, radiusTop, radiusBottom, height, slices, color)`; `DrawCylinderEx(startPos, endPos, startRadius, endRadius, sides, color)`; `DrawCylinderWires` — как `DrawCylinder`; `DrawCylinderWiresEx` — как `DrawCylinderEx`; `DrawCapsule(startPos, endPos, radius, slices, rings, color)`; `DrawCapsuleWires` — те же аргументы. Обёртка не валидирует радиусы/высоту/число сегментов; `slices < 3` и `height <= 0` могут не дать видимой фигуры.
5. **Модель.** `DrawModelEx(model, position, rotationAxis, rotationAngle, scale Vector3, tint)`; `DrawModelWires(model, position, scale float, tint)`; `DrawModelWiresEx(model, position, rotationAxis, rotationAngle, scale Vector3, tint)`. Модель загружается `ЗагрузитьМодель` после создания окна и выгружается вызывающим ровно один раз; функции отрисовки владельца не меняют. `SetModelTexture` (кастомный helper) и `GetMeshBoundingBox` не затрагиваются.
6. **Биллборды.** `DrawBillboard(camera Camera3D, texture Texture2D, position Vector3, scale float, tint)`; `DrawBillboardRec(camera, texture, source Rectangle, position Vector3, size Vector2, tint)`; `DrawBillboardPro(camera, texture, source Rectangle, position Vector3, up Vector3, size Vector2, origin Vector2, rotation float, tint)`. Камера — `Camera3D` (через `НоваяКамера3D`), текстура — `Texture2D` (через `ЗагрузитьТекстуру` или `ЗагрузитьТекстуруИзИзображения`), должна быть валидной и жить до конца отрисовки; `origin` — относительно биллборда, `rotation` — в градусах. Камера/текстура не выгружаются функциями отрисовки.
7. **Режим отрисовки.** Все примитивы и модели рисуются после `ИнициализацияОкна` и внутри `НачатьРежим3D(Камера)`/`ЗакончитьРежим3D()`; биллборды получают камеру параметром, но также вызываются в контексте кадра. Вне окна/3D-режима корректная проекция не гарантируется.
8. **Владение ресурсами.** Функции отрисовки не создают и не выгружают GPU-ресурсы. Модель и текстура выгружаются ровно один раз (`ВыгрузитьМодель`, `ВыгрузитьТекстуру`); камера, `Ray`, `Vector3`/`Vector2`/`Rectangle`/`Color` — управляемые значения. Сырые указатели не возвращаются.
9. **Имена.** Существующие пары сохраняются; новые русские имена выбираются при реализации и проверяются на занятость; английские alias равны именам raylib-cs 6.0.0. До реализации в контракте новые русские имена помечены как незафиксированные.
10. **Тесты и документация.** `src/test3dPrimitives.os` расширяется базовыми примитивами и лучом (авто-закрытие 2 с); `src/test3dModelDraw.os` использует `resources/castle.obj` + `resources/castle_diffuse.png` и биллборды с существующей текстурой (авто-закрытие); `src/test3dCylinders.os` — цилиндры и капсулы (авто-закрытие). Интерактивные `test3d.os`/`testModelTexture.os` сохраняются. `README.md` и `specs/manual-checklist.md` обновляются; `oscript -check` не заменяет визуальную проверку.
11. **Вне объёма.** Меши, материалы, анимации, 3D-коллизии и raycast — [010-meshes-materials-animations](../010-meshes-materials-animations/spec.md); камера/луч — [004-screen-space-render-shaders](../004-screen-space-render-shaders/spec.md); новые ассеты и обновление зависимостей не требуются.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/test3dPrimitives.os
oscript -check src/test3dModelDraw.os
oscript -check src/test3dCylinders.os
oscript -check src/test3d.os
oscript -check src/testModelTexture.os
oscript -check src/testCollisions3D.os
oscript -check examples/minecraft/app.os
```

Ожидаемые результаты:

- `dotnet build` — без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого скрипта.
- `oscript src/test3dPrimitives.os` — окно открывается, все базовые примитивы и луч отрисованы, окно закрывается через ~2 с.
- `oscript src/test3dModelDraw.os` — окно открывается, модель и биллборды отрисованы, ресурсы выгружены, окно закрывается автоматически.
- `oscript src/test3dCylinders.os` — окно открывается, цилиндры и капсулы отрисованы, окно закрывается через ~2 с.
- `oscript src/test3d.os`, `oscript src/testModelTexture.os` — прежнее поведение (визуально при наличии GUI).
- `oscript -check examples/minecraft/app.os` — синтаксис voxel-демо не нарушен.
- При отсутствии GUI фиксируется «визуальная проверка не выполнялась»; ручные пункты остаются открытыми.

## Out of Scope

- Меши, материалы, анимации, 3D-коллизии и raycast (`CheckCollisionBoxSphere`, `GetRayCollision*`, `RayCollision` и др.) — [010-meshes-materials-animations](../010-meshes-materials-animations/spec.md).
- Создание камеры, режимы 2D/3D, получение луча и матрицы камеры — [004-screen-space-render-shaders](../004-screen-space-render-shaders/spec.md).
- Новые ассеты, `NewRay`, обновление raylib-cs/нативной raylib, изменение `dependency/` и `resources/`.
- Дополнительные варианты отрисовки, не перечисленные в карточке (например, `DrawModelPoints` и т.п.), — по конкретной необходимости.

## Risks

- Большое число примитивов в одном кадре может сделать демо визуально перегруженным; сцена должна располагать фигуры на расстоянии и использовать понятную камеру.
- `DrawRay` зависит от корректного луча из `ЛучИзЭкрана`; без окна/камеры или при нулевом направлении луч не виден.
- Ошибочная выгрузка модели/текстуры до окончания отрисовки или двойная выгрузка ломает сцену; интерактивные примеры должны освобождать ресурсы после цикла, а новые тесты — один раз.
- Биллборды с `Camera2D` или невалидной текстурой дадут некорректный результат; контракт явно требует `Camera3D` и живую текстуру.
- Короткие массивы в `DrawTriangleStrip3D` и экстремальные параметры цилиндров/капсул не валидируются; документация фиксирует это как ответственность вызывающего.
- Визуальные проверки невозможны без GUI; пункты остаются открытыми.
