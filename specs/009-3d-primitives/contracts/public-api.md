# Public API Contract: 3D-примитивы и рисование моделей

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и рефлексии сборки; окончательная проверка — `dotnet build src/raylibos/raylibos.csproj`.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы `DrawCube`, `DrawCubeWires`, `DrawGrid`, `DrawModel`, `DrawBoundingBox`, `DrawLine3D`, `DrawSphere`; 22 метода открыты. Русские имена новых методов выбираются при реализации; английские alias равны именам raylib-cs.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления и сгруппированы как в карточке.

### Базовые 3D-примитивы

```c
void DrawLine3D(Vector3 startPos, Vector3 endPos, Color color);
void DrawPoint3D(Vector3 position, Color color);
void DrawCircle3D(Vector3 center, float radius, Vector3 rotationAxis, float rotationAngle, Color color);
void DrawTriangle3D(Vector3 v1, Vector3 v2, Vector3 v3, Color color);
void DrawTriangleStrip3D(const Vector3 *points, int pointCount, Color color);
void DrawCubeV(Vector3 position, Vector3 size, Color color);
void DrawCubeWiresV(Vector3 position, Vector3 size, Color color);
void DrawSphere(Vector3 centerPos, float radius, Color color);
void DrawSphereEx(Vector3 centerPos, float radius, int rings, int slices, Color color);
void DrawSphereWires(Vector3 centerPos, float radius, int rings, int slices, Color color);
void DrawCylinder(Vector3 position, float radiusTop, float radiusBottom, float height, int slices, Color color);
void DrawCylinderEx(Vector3 startPos, Vector3 endPos, float startRadius, float endRadius, int sides, Color color);
void DrawCylinderWires(Vector3 position, float radiusTop, float radiusBottom, float height, int slices, Color color);
void DrawCylinderWiresEx(Vector3 startPos, Vector3 endPos, float startRadius, float endRadius, int sides, Color color);
void DrawCapsule(Vector3 startPos, Vector3 endPos, float radius, int slices, int rings, Color color);
void DrawCapsuleWires(Vector3 startPos, Vector3 endPos, float radius, int slices, int rings, Color color);
void DrawPlane(Vector3 centerPos, Vector2 size, Color color);
void DrawRay(Ray ray, Color color);
```

### Расширенные варианты рисования модели

```c
void DrawModelEx(Model model, Vector3 position, Vector3 rotationAxis, float rotationAngle, Vector3 scale, Color tint);
void DrawModelWires(Model model, Vector3 position, float scale, Color tint);
void DrawModelWiresEx(Model model, Vector3 position, Vector3 rotationAxis, float rotationAngle, Vector3 scale, Color tint);
void DrawBillboard(Camera camera, Texture2D texture, Vector3 position, float scale, Color tint);
void DrawBillboardRec(Camera camera, Texture2D texture, Rectangle source, Vector3 position, Vector2 size, Color tint);
void DrawBillboardPro(Camera camera, Texture2D texture, Rectangle source, Vector3 position, Vector3 up, Vector2 size, Vector2 origin, float rotation, Color tint);
```

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod]` в `src/raylibos/Raylibos.cs`; они не переименовываются.

| C-функция (English alias) | Русское имя | Примечание |
|---|---|---|
| `DrawLine3D` | `НарисоватьЛинию3D` | `(Vector3 start, Vector3 end, Color)` |
| `DrawSphere` | `НарисоватьСферу` | `(Vector3 center, radius, Color)` |
| `DrawCube` | `НарисоватьКуб` | `(Vector3 position, width, height, length, Color)` |
| `DrawCubeWires` | `НарисоватьКубЛиния` | `(Vector3 position, width, height, length, Color)` |
| `DrawGrid` | `НарисоватьСетку` | `(int slices, float spacing)` |
| `DrawModel` | `НарисоватьМодель` | `(Model, Vector3 position, float scale, Color)`; равномерный масштаб |
| `DrawBoundingBox` | `НарисоватьОграничивающийБокс` | `(BoundingBox, Color)` |
| `LoadModel`/`UnloadModel` | `ЗагрузитьМодель`/`ВыгрузитьМодель` | загрузка/выгрузка модели; связанные существующие методы |
| `SetModelTexture` | `УстановитьТекстуруМодели` | кастомный helper, не из raylib; сохраняется |
| `GetModelBoundingBox` (alias `GetMeshBoundingBox`) | `ПолучитьОграничивающийБокс` | исторический alias: фактически вызывает `GetModelBoundingBox` и принимает `Model`; не меняется |

## Контракт OneScript: планируемые методы

Русское имя **выбирается при реализации** и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. После выбора пары вносятся в эту таблицу и в `README.md`.

### Базовые 3D-примитивы

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawPoint3D` | планируется | выбирается при реализации | `(Vector3 position, Color)` → `void` |
| `DrawCircle3D` | планируется | выбирается при реализации | `(Vector3 center, float radius, Vector3 rotationAxis, float rotationAngle, Color)` → `void`; угол в градусах |
| `DrawTriangle3D` | планируется | выбирается при реализации | `(Vector3 v1, Vector3 v2, Vector3 v3, Color)` → `void` |
| `DrawTriangleStrip3D` | планируется | выбирается при реализации | `(Массив Vector3 points, Color)` → `void`; минимум 3 точки; число точек = длина массива |
| `DrawCubeV` | планируется | выбирается при реализации | `(Vector3 position, Vector3 size, Color)` → `void` |
| `DrawCubeWiresV` | планируется | выбирается при реализации | `(Vector3 position, Vector3 size, Color)` → `void` |
| `DrawSphereEx` | планируется | выбирается при реализации | `(Vector3 centerPos, float radius, int rings, int slices, Color)` → `void` |
| `DrawSphereWires` | планируется | выбирается при реализации | `(Vector3 centerPos, float radius, int rings, int slices, Color)` → `void` |
| `DrawPlane` | планируется | выбирается при реализации | `(Vector3 centerPos, Vector2 size, Color)` → `void` |
| `DrawRay` | планируется | выбирается при реализации | `(Ray ray, Color)` → `void`; `Ray` — из `ЛучИзЭкрана` |

### Цилиндры и капсулы

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawCylinder` | планируется | выбирается при реализации | `(Vector3 position, float radiusTop, float radiusBottom, float height, int slices, Color)` → `void` |
| `DrawCylinderEx` | планируется | выбирается при реализации | `(Vector3 startPos, Vector3 endPos, float startRadius, float endRadius, int sides, Color)` → `void` |
| `DrawCylinderWires` | планируется | выбирается при реализации | `(Vector3 position, float radiusTop, float radiusBottom, float height, int slices, Color)` → `void` |
| `DrawCylinderWiresEx` | планируется | выбирается при реализации | `(Vector3 startPos, Vector3 endPos, float startRadius, float endRadius, int sides, Color)` → `void` |
| `DrawCapsule` | планируется | выбирается при реализации | `(Vector3 startPos, Vector3 endPos, float radius, int slices, int rings, Color)` → `void` |
| `DrawCapsuleWires` | планируется | выбирается при реализации | `(Vector3 startPos, Vector3 endPos, float radius, int slices, int rings, Color)` → `void` |

### Расширенное рисование модели и биллборды

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawModelEx` | планируется | выбирается при реализации | `(Model, Vector3 position, Vector3 rotationAxis, float rotationAngle, Vector3 scale, Color tint)` → `void`; поворот в градусах |
| `DrawModelWires` | планируется | выбирается при реализации | `(Model, Vector3 position, float scale, Color tint)` → `void` |
| `DrawModelWiresEx` | планируется | выбирается при реализации | `(Model, Vector3 position, Vector3 rotationAxis, float rotationAngle, Vector3 scale, Color tint)` → `void` |
| `DrawBillboard` | планируется | выбирается при реализации | `(Camera3D camera, Texture2D texture, Vector3 position, float scale, Color tint)` → `void` |
| `DrawBillboardRec` | планируется | выбирается при реализации | `(Camera3D camera, Texture2D texture, Rectangle source, Vector3 position, Vector2 size, Color tint)` → `void` |
| `DrawBillboardPro` | планируется | выбирается при реализации | `(Camera3D camera, Texture2D texture, Rectangle source, Vector3 position, Vector3 up, Vector2 size, Vector2 origin, float rotation, Color tint)` → `void`; поворот в градусах |

## Преобразования аргументов и результата

- `Vector3`, `Vector2`, `Rectangle`, `Color`, `Camera3D`, `Model`, `Texture2D` преобразуются существующими `IValueToVector3`/`IValueToVector2`/`IValueToRectangle`/`IValueToColor`/`IValueToCamera3D`/`IValueToModel`/`IValueToTexture2D`.
- `Ray` для `DrawRay`: новый приватный `IValueToRay` (`(Ray)COMWrapperContext.MarshalIValue(ray)`); луч получается через `ЛучИзЭкрана`/`GetMouseRay`; публичный конструктор `NewRay` не добавляется (в raylib-cs 6.0.0 отсутствует). Не-`Ray` в аргументе — ошибка типа OneScript.
- `DrawTriangleStrip3D`: массив `Vector3` копируется в управляемый `Vector3[]` (по образцу `DrawLineStrip`/`DrawTriangleFan`/`DrawTriangleStrip`); число точек равно длине массива; используется перегрузка `Vector3[]` или `fixed`-блок. Массив <3 точек — no-op; не-массив — ошибка типа.
- Дробные аргументы (`radius`, `height`, `startRadius`, `endRadius`, `scale`, `rotationAngle`, `rotation`) — через `IValueToFloat`; целые (`rings`, `slices`, `sides`) — `int`.
- `DrawPlane`: `centerPos` — `Vector3`, `size` — `Vector2` (ширина/длина в XZ). `DrawCircle3D`: `rotationAxis` — `Vector3`, `rotationAngle` в градусах.
- Биллборды: `camera` — `Camera3D` (не `Camera2D`), `texture` — `Texture2D`; `source` — `Rectangle` (область текстуры), `up` — `Vector3`, `size`/`origin` — `Vector2`, `rotation` — градусы.
- Все методы отрисовки возвращают `void`; результаты-структуры не создаются.

## Владение ресурсами

- Функции отрисовки не создают и не выгружают ресурсы: примитивы, модели, биллборды и луч — только чтение переданных значений.
- `Model` загружается через `ЗагрузитьМодель` (после создания окна) и выгружается вызывающим ровно один раз через `ВыгрузитьМодель`; `DrawModel*` владельца не меняют.
- `Texture2D` для биллбордов загружается через `ЗагрузитьТекстуру`/`ЗагрузитьТекстуруИзИзображения` и должна оставаться валидной до конца отрисовки; выгружается вызывающим ровно один раз через `ВыгрузитьТекстуру`.
- `Camera3D` — управляемое значение (`НоваяКамера3D`/`ОбновитьКамеру`); владения ресурсами не несёт.
- `Ray`, `Vector3`, `Vector2`, `Rectangle`, `Color` — управляемые значения; сырые указатели не возвращаются. Массив `Vector3` копируется, raylib не удерживает указатель после вызова.
- Двойная выгрузка модели/текстуры и выгрузка незагруженного ресурса недопустимы; после выгрузки рисование невозможно.

## Граничные случаи

- Отрисовка выполняется после `ИнициализацияОкна` и внутри `НачатьРежим3D`/`ЗакончитьРежим3D`; вне 3D-режима проекция не гарантируется. Биллборды получают камеру параметром, но также вызываются в кадре.
- `DrawCircle3D`: нулевая ось вращения — ориентация не определена; угол в градусах.
- `DrawTriangleStrip3D`: массив <3 точек — no-op; не-массив — ошибка типа; лишние точки обрабатываются raylib.
- `DrawCylinder`: `radiusTop`/`radiusBottom` = 0 допустимы (конус/усечённый конус); `height <= 0` и `slices < 3` не валидируются. `DrawCylinderEx`: совпадающие start/end дают вырожденный результат.
- `DrawCapsule`: совпадающие start/end — вырожденная капсула; `slices`/`rings` не валидируются.
- `DrawPlane`: отрицательные/нулевые размеры не валидируются; плоскость лежит в XZ.
- `DrawRay`: нулевое направление не даёт видимого луча; луч должен быть из `ЛучИзЭкрана`; не-`Ray` — ошибка типа.
- `DrawModelEx`/`DrawModelWiresEx`: нулевая ось вращения, нулевой/неравномерный масштаб и незагруженная модель не валидируются; модель должна быть загружена после создания окна.
- `DrawBillboard*`: `Camera3D`, валидная текстура; совпадение позиции камеры и биллборда, нулевой размер/масштаб не валидируются; `origin` — относительно биллборда, `rotation` — в градусах.
- `NewRay` в raylib-cs 6.0.0 отсутствует; `Ray` доступен только из `ЛучИзЭкрана` (или как значение от `GetMouseRay`).

## Вне объёма

- Меши, материалы, анимации, 3D-коллизии и raycast (`CheckCollisionBoxSphere`, `GetRayCollision*`, `RayCollision`, `LoadMesh*`, `LoadMaterial*`, `UpdateModelAnimation*` и др.) — [010-meshes-materials-animations](../../010-meshes-materials-animations/spec.md).
- Создание камеры, 2D/3D-режимы, получение луча и матрицы камеры — [004-screen-space-render-shaders](../../004-screen-space-render-shaders/spec.md).
- Дополнительные варианты отрисовки, не перечисленные в карточке, — по конкретной необходимости.
- `NewRay` (отсутствует в биндинге) и новые ассеты; обновление raylib-cs/нативной raylib, изменение `dependency/` и `resources/`.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная визуальная приёмка.
