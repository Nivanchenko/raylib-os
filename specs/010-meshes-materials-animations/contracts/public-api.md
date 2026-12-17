# Public API Contract: Меши, материалы, анимации и 3D-коллизии

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, таблице методов `Raylib-cs.dll` (monodis) и экспортам `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0`; окончательная проверка — `dotnet build src/raylibos/raylibos.csproj` и оконный запуск.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы загрузка/выгрузка/отрисовка модели, `SetModelTexture`, `NewBoundingBox`, `CheckCollisionSpheres`, `CheckCollisionBoxes` и (ошибочно по имени) `GetMeshBoundingBox`. Открыты генераторы мешей, модель из меша, материалы, анимации и raycast.

## Особый случай: конфликт имени `GetMeshBoundingBox`

В `src/raylibos/Raylibos.cs:936-941` уже есть:

```csharp
[ContextMethod("ПолучитьОграничивающийБокс", "GetMeshBoundingBox")]
public IValue GetMeshBoundingBox(IValue model)
{
    BoundingBox bounds = Raylib.GetModelBoundingBox(IValueToModel(model));
    return COMWrapperContext.Create(bounds);
}
```

- Существующая пара `ПолучитьОграничивающийБокс` / `GetMeshBoundingBox` **принимает `Model`** и вызывает `GetModelBoundingBox(Model)`; она используется в `src/testModelTexture.os:23` и документирована в `README.md:485` как бокс модели.
- C-метод `GetMeshBoundingBox(Mesh)` в raylib-cs 6.0.0 и нативной raylib 5.5 **присутствует**, но **не обёрнут** ни под каким именем. Считать его реализованным нельзя.
- Переименовывать существующую пару запрещено (конституция, принцип I). Поэтому для `GetMeshBoundingBox(Mesh)` вводится **новый** alias, не совпадающий с `GetMeshBoundingBox` и `ПолучитьОграничивающийБокс`; кандидат — `GetMeshBounds` / `ПолучитьГраницыМеша`. Окончательный выбор фиксируется в T004 и в этой таблице.
- В документации и примерах всегда указывается, какой объект принимает метод: `Model` (старый `ПолучитьОграничивающийБокс`) или `Mesh` (новый alias).

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления. Отличия raylib-cs 6.0.0 от C API отмечены комментариями.

### Генерация мешей

```c
Mesh GenMeshPoly(int sides, float radius);
Mesh GenMeshPlane(float width, float length, int resX, int resZ);
Mesh GenMeshCube(float width, float height, float length);
Mesh GenMeshSphere(float radius, int rings, int slices);
Mesh GenMeshCylinder(float radius, float height, int slices);
Mesh GenMeshCone(float radius, float height, int slices);
Mesh GenMeshTorus(float radius, float size, int radSeg, int sides);
Mesh GenMeshHeightmap(Image heightmap, Vector3 size);
```

В raylib-cs 6.0.0 дополнительно есть (не входили в основной список карточки, планируются по потребности):

```c
Mesh GenMeshHemiSphere(float radius, int rings, int slices);
Mesh GenMeshKnot(float radius, float size, int radSeg, int sides);
Mesh GenMeshCubicmap(Image cubicmap, Vector3 cubeSize);
```

### Меши и модель из меша

```c
Model LoadModelFromMesh(Mesh mesh);
bool IsModelReady(Model model); // имя метода raylib-cs 6.0.0; нативная raylib 5.5 экспортирует IsModelValid
void UnloadMesh(Mesh mesh);
void DrawMesh(Mesh mesh, Material material, Matrix transform);
BoundingBox GetMeshBoundingBox(Mesh mesh); // в биндинге и нативной raylib есть; обёртка отсутствует из-за занятого alias
```

Продвинутое управление мешами (в биндинге 6.0.0 присутствует, но вне минимального объёма): `UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh` — см. «Вне объёма».

### Материалы

```c
Material LoadMaterialDefault(void);
bool IsMaterialReady(Material material); // имя метода raylib-cs 6.0.0; нативная raylib 5.5 экспортирует IsMaterialValid
void UnloadMaterial(Material material);
void SetMaterialTexture(Material *material, int mapType, Texture2D texture);
void SetModelMeshMaterial(Model *model, int meshId, int materialId);
```

`LoadMaterials` возвращает массив указателей с нативным владением (`Material *LoadMaterials(const char *fileName, int *materialCount);` в биндинге 6.0.0); не оборачивается без стратегии освобождения каждого ресурса — вне минимального объёма.

### Анимации

```c
ModelAnimation *LoadModelAnimations(const char *fileName, int *animCount);
void UpdateModelAnimation(Model model, ModelAnimation anim, float frame);
void UnloadModelAnimations(ModelAnimation *animations, int animCount);
bool IsModelAnimationValid(Model model, ModelAnimation anim);
```

Отличие raylib-cs 6.0.0: `UpdateModelAnimation(Model, ModelAnimation, int frame)` — номер кадра `int`, а не `float`; `LoadModelAnimations(string fileName, out uint animCount)`; `UnloadModelAnimations(ModelAnimation*, uint)`. В raylib 5.5 `frame` также целочисленный. В минимальный объём входят четыре метода выше; одиночный `UnloadModelAnimation` и `UpdateModelAnimationBones` — вне объёма.

### 3D-коллизии

```c
bool CheckCollisionSpheres(Vector3 center1, float radius1, Vector3 center2, float radius2);
bool CheckCollisionBoxes(BoundingBox box1, BoundingBox box2);
bool CheckCollisionBoxSphere(BoundingBox box, Vector3 center, float radius);
RayCollision GetRayCollisionSphere(Ray ray, Vector3 center, float radius);
RayCollision GetRayCollisionBox(Ray ray, BoundingBox box);
RayCollision GetRayCollisionMesh(Ray ray, Mesh mesh, Matrix transform);
RayCollision GetRayCollisionTriangle(Ray ray, Vector3 p1, Vector3 p2, Vector3 p3);
RayCollision GetRayCollisionQuad(Ray ray, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4);
```

Все восемь функций присутствуют в raylib-cs 6.0.0 и экспортируются нативной raylib 5.5. `CheckCollisionSpheres` и `CheckCollisionBoxes` уже обёрнуты; остальные открыты.

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod("РусскоеИмя", "EnglishName")]` в `src/raylibos/Raylibos.cs`. Имена и поведение не меняются; новые методы не должны их дублировать.

| C-функция / helper (English alias) | Русское имя | Строка `Raylibos.cs` | Аргументы → результат | Примечание |
|---|---|---|---|---|
| `LoadModel` | `ЗагрузитьМодель` | 910–915 | `(string fileName)` → `Model` | загрузка из файла; окно инициализировано |
| `UnloadModel` | `ВыгрузитьМодель` | 917–921 | `(Model model)` → `void` | выгружает меши/материалы модели; текстуры не выгружает |
| `SetModelTexture` (кастомный helper, не raylib) | `УстановитьТекстуруМодели` | 923–928 | `(Model model, Texture2D texture)` → `void` | меняет `Materials[0].Maps[0].Texture`; текстура остаётся у вызывающего |
| `DrawModel` | `НарисоватьМодель` | 930–934 | `(Model, Vector3 position, float scale, Color)` → `void` | требует окна |
| `GetModelBoundingBox` (под историческим alias `GetMeshBoundingBox`) | `ПолучитьОграничивающийБокс` | 936–941 | `(Model model)` → `BoundingBox` | **принимает `Model`**, не `Mesh`; см. особый случай выше |
| `NewBoundingBox` (кастомный конструктор) | `НовыйОграничивающийБокс` | 943–947 | `(Vector3 min, Vector3 max)` → `BoundingBox` | не требует окна |
| `CheckCollisionSpheres` | `ПересекаютсяСферы` | 949–953 | `(Vector3 c1, float r1, Vector3 c2, float r2)` → `Булево` | не требует окна |
| `CheckCollisionBoxes` | `ПересекаютсяБоксы` | 955–959 | `(BoundingBox box1, BoundingBox box2)` → `Булево` | не требует окна |

Смежные существующие методы, не входящие в объём 010 и не переделываемые: `НарисоватьОграничивающийБокс`/`DrawBoundingBox`, `НарисоватьСетку`/`DrawGrid`, `ОбновитьКамеру`/`UpdateCamera` (см. [013-frame-camera-vr](../../013-frame-camera-vr/spec.md)).

## Контракт OneScript: планируемые методы

Русское имя для планируемых методов **выбирается при реализации** по действующим правилам и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0, **кроме** `GetMeshBoundingBox(Mesh)` (занят; вводится новый alias). Новые вспомогательные геттеры и методы контейнеров не являются C-функциями и помечены отдельно.

### Меши и модель из меша

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `GenMeshPoly` | планируется | выбирается при реализации | `(int sides, float radius)` → `Mesh` |
| `GenMeshPlane` | планируется | выбирается при реализации | `(float width, float length, int resX, int resZ)` → `Mesh` |
| `GenMeshCube` | планируется | выбирается при реализации | `(float width, float height, float length)` → `Mesh` |
| `GenMeshSphere` | планируется | выбирается при реализации | `(float radius, int rings, int slices)` → `Mesh` |
| `GenMeshCylinder` | планируется | выбирается при реализации | `(float radius, float height, int slices)` → `Mesh` |
| `GenMeshCone` | планируется | выбирается при реализации | `(float radius, float height, int slices)` → `Mesh` |
| `GenMeshTorus` | планируется | выбирается при реализации | `(float radius, float size, int radSeg, int sides)` → `Mesh` |
| `GenMeshHeightmap` | планируется | выбирается при реализации | `(Image heightmap, Vector3 size)` → `Mesh`; `Image` через `ImageWrapper` |
| `GenMeshHemiSphere` | по потребности | выбирается при реализации | `(float radius, int rings, int slices)` → `Mesh` |
| `GenMeshKnot` | по потребности | выбирается при реализации | `(float radius, float size, int radSeg, int sides)` → `Mesh` |
| `GenMeshCubicmap` | по потребности | выбирается при реализации | `(Image cubicmap, Vector3 cubeSize)` → `Mesh`; `Image` через `ImageWrapper` |
| `LoadModelFromMesh` | планируется | выбирается при реализации | `(Mesh mesh)` → `Model`; после вызова исходный меш отдельно не выгружается |
| `IsModelReady` | планируется | выбирается при реализации | `(Model model)` → `Булево`; fallback на `IsModelValid` |
| `UnloadMesh` | планируется | выбирается при реализации | `(Mesh mesh)` → `void`; только для меша вне модели |
| `DrawMesh` | планируется | выбирается при реализации | `(Mesh mesh, Material material, Matrix transform)` → `void`; требует окна |
| `GetMeshBoundingBox` (Mesh) | планируется под **новым** alias (кандидат — `GetMeshBounds`) | кандидат — `ПолучитьГраницыМеша` | `(Mesh mesh)` → `BoundingBox`; не путать с `ПолучитьОграничивающийБокс(Model)` |
| `MatrixIdentity` (вспомогательный) | планируется | выбирается при реализации (кандидат — `ЕдиничнаяМатрица`) | `()` → `Matrix`; для `DrawMesh`/`GetRayCollisionMesh` |

### Коллизии и raycast

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `CheckCollisionBoxSphere` | планируется | выбирается при реализации | `(BoundingBox box, Vector3 center, float radius)` → `Булево` |
| `GetRayCollisionSphere` | планируется | выбирается при реализации | `(Ray ray, Vector3 center, float radius)` → `RayCollision` |
| `GetRayCollisionBox` | планируется | выбирается при реализации | `(Ray ray, BoundingBox box)` → `RayCollision` |
| `GetRayCollisionMesh` | планируется | выбирается при реализации | `(Ray ray, Mesh mesh, Matrix transform)` → `RayCollision` |
| `GetRayCollisionTriangle` | планируется | выбирается при реализации | `(Ray ray, Vector3 p1, Vector3 p2, Vector3 p3)` → `RayCollision` |
| `GetRayCollisionQuad` | планируется | выбирается при реализации | `(Ray ray, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4)` → `RayCollision` |

Луч `Ray` берётся из существующего `ЛучИзЭкрана`/`GetMouseRay` (или иного источника `Ray` из [004-screen-space-render-shaders](../../004-screen-space-render-shaders/spec.md)); конструктор `NewRay` в объём не входит.

**Геттеры результата `RayCollision`** (не C-функции; возвращают поля структуры по образцу `ЛучПозиция`/`ЛучНаправление`):

| Поле | Английский alias (условный) | Русское имя (кандидат) | Результат |
|---|---|---|---|
| `Hit` | `RayCollisionHit` | `ЕстьПопаданиеЛуча` | `Булево` |
| `Distance` | `RayCollisionDistance` | `ДистанцияЛуча` | число |
| `Point` | `RayCollisionPoint` | `ТочкаЛуча` | `Vector3` |
| `Normal` | `RayCollisionNormal` | `НормальЛуча` | `Vector3` |

### Материалы

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `LoadMaterialDefault` | планируется (US1, минимальный материал для `DrawMesh`) | выбирается при реализации | `()` → `Material` |
| `IsMaterialReady` | планируется (US1) | выбирается при реализации | `(Material material)` → `Булево`; fallback на `IsMaterialValid` |
| `UnloadMaterial` | планируется (US1) | выбирается при реализации | `(Material material)` → `void`; освобождает карты материала |
| `SetMaterialTexture` | планируется (US3) | выбирается при реализации | `(Material material, int mapType, Texture2D texture)` → `void`; `mapType` → `MaterialMapIndex`; текстура остаётся у вызывающего |
| `SetModelMeshMaterial` | планируется (US3) | выбирается при реализации | `(Model model, int meshId, int materialId)` → `void`; индексы не валидируются |

### Скелетные анимации

| C-функция / операция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `LoadModelAnimations` | планируется | выбирается при реализации | `(string fileName)` → непрозрачный контейнер анимаций (не сырой указатель); количество анимаций доступно из контейнера |
| `UpdateModelAnimation` | планируется | выбирается при реализации | `(Model model, контейнер анимаций, int animIndex, int frame)` → `void`; в биндинге `frame` — `int` |
| `IsModelAnimationValid` | планируется | выбирается при реализации | `(Model model, контейнер анимаций, int animIndex)` → `Булево` |
| `UnloadModelAnimations` | планируется | выбирается при реализации | `(контейнер анимаций)` → `void`; освобождает все анимации и массив ровно один раз |

Точная форма контейнера и имена его методов (`КоличествоАнимаций`, доступ по индексу и т.п.) фиксируются при реализации; наружу не отдаётся `ModelAnimation*`. Вспомогательные операции контейнера не являются C-функциями.

## Преобразования аргументов и результата

- `Vector3`, `BoundingBox`, `Model`, `Texture2D`, `Color`, `Image` принимаются существующими преобразованиями (`IValueToVector3`, `IValueToBoundingBox`, `IValueToModel`, `IValueToTexture2D`, `IValueToColor`; `Image` — через `ImageWrapper`/`IValueToImage`).
- Дробные аргументы (`float` размеры, радиусы, дистанции) принимаются как `IValue` и приводятся `IValueToFloat`; целые (`sides`, `rings`, `slices`, `resX`, `resZ`, `mapType`, `meshId`, `materialId`, `frame`, `animIndex`) — `int`.
- `Mesh`, `Material`, `Matrix`, `RayCollision` — структуры, передаваемые как `IValue` через `COMWrapperContext.Create`/`MarshalIValue`; добавляются приватные `IValueToMesh`, `IValueToMaterial`, `IValueToRayCollision` (и преобразование матрицы по образцу существующего `SetShaderValueMatrix`).
- `Mesh` содержит указатели на буферы, `Material` — указатель на карты, `ModelAnimation` — указатели на кости/кадры; владение этими указателями не передаётся в OneScript. Для списка анимаций и для будущих массивов используется непрозрачный контейнер.
- `RayCollision` возвращается как значение; поля читаются геттерами (`Hit`, `Distance`, `Point`, `Normal`).
- `DrawMesh` и `GetRayCollisionMesh` принимают `Matrix` как `IValue`; для единичной матрицы используется вспомогательная обёртка `MatrixIdentity` (или матрица, полученная существующим `МатрицаКамеры3D`).
- `IsModelReady`/`IsMaterialReady`: сначала вызов биндинга, при `EntryPointNotFoundException` — `DllImport("raylib", EntryPoint = "IsModelValid"/"IsMaterialValid")`; флаг запоминается. `IsModelAnimationValid` fallback не требует.

## Владение ресурсами

- **`LoadModelFromMesh`**: raylib 5.5 делает поверхностную копию меша (`model.meshes[0] = mesh`), а `UnloadModel` вызывает `UnloadMesh` для каждого меша. Исходный меш после `LoadModelFromMesh` **не выгружается** отдельно; выгружается только модель (`UnloadModel`).
- **Отдельный меш** (создан генератором и не передан в модель) выгружается через `UnloadMesh` ровно один раз; после выгрузки он непригоден для отрисовки и raycast.
- **`UnloadModel`** выгружает меши, карты материалов, массивы модели и скелет, но **не выгружает** текстуры и шейдеры; их освобождает вызывающий (пример — `src/testModelTexture.os`, где текстура выгружается до модели).
- **Материал**: `LoadMaterialDefault` создаёт материал с картами; `UnloadMaterial` освобождает его карты ровно один раз. `SetMaterialTexture` не забирает и не выгружает текстуру; `SetModelMeshMaterial` не забирает модель и не выгружает материалы.
- **`DrawMesh`** не владеет мешем/материалом/матрицей и не освобождает их; вызывающий гарантирует их жизнь до конца отрисовки.
- **`GenMeshHeightmap`/`GenMeshCubicmap`** не забирают `Image`; изображение выгружается вызывающим отдельно.
- **Анимации**: контейнер владеет массивом `ModelAnimation*` и всеми вложенными данными; `UnloadModelAnimations` освобождает всё ровно один раз. `UpdateModelAnimation`/`IsModelAnimationValid` не забирают владение; модель и контейнер должны быть живы во время вызова.
- **`RayCollision`/`BoundingBox`/`Matrix`** — значения без нативного владения; освобождать нечего.
- Ошибки загрузки (модель, анимации, изображение) не должны приводить к двойной выгрузке: выгружается только то, что реально создано.

## Граничные случаи

- **`GetMeshBoundingBox`**: старый вызов с `Model` продолжает работать как `GetModelBoundingBox`; новый вызов с `Mesh` использует только новый alias. Передача `Model` в Mesh-метод и наоборот — ошибка типа/маршалинга, а не «угадывание» по имени.
- **`IsModelReady`/`IsMaterialReady`** на нативной raylib 5.5: без fallback — `EntryPointNotFoundException`; с fallback возвращается корректный признак. Проверять запуском, не только сборкой.
- **`LoadModelFromMesh`**: повторный `UnloadMesh` исходного меша — двойная выгрузка; запрещён и в примерах, и в документации. `UnloadModel` после `UnloadMesh` отдельного меша, переданного в модель, также запрещён.
- **`UnloadModel` + текстура**: текстура, установленная через `SetModelTexture`/`SetMaterialTexture`, не выгружается моделью; двойная выгрузка текстуры или её выгрузка до модели — ошибка использования.
- **Пустой/отсутствующий файл анимаций, модель без скелета**: контейнер пуст или невалиден, исключение не возникает, сырой указатель не возвращается; `IsModelAnimationValid` даёт `Ложь`.
- **Кадр вне `[0, FrameCount)` и несовместимая анимация**: обёртка не валидирует; результат определяется raylib.
- **`GetRayCollisionMesh`** с незагруженным в GPU мешем или вырожденной матрицей: результат определяется raylib; обёртка не проверяет.
- **Граница/касание**: сфера ровно касается бокса, луч попадает ровно в грань/вершину — результат фиксируется тестом по фактическому поведению raylib 5.5.
- **Неверные параметры генераторов** (`sides < 3`, нулевые/отрицательные размеры и сегменты, `mapType` вне enum, индексы меша/материала вне диапазона): обёртка не валидирует; ответственность на вызывающем.
- **Окно**: генерация мешей и логические проверки коллизий окна не требуют; загрузка/отрисовка/выгрузка GPU-ресурсов и raycast по мешу выполняются после `ИнициализацияОкна`.
- **Анимированный ассет**: в `resources/` отсутствует; до добавления ассета с явной лицензией приёмка анимации ограничена обработкой ошибок/загрузкой.

## Вне объёма

- **`LoadMaterials`** — есть в raylib-cs 6.0.0 (`Material *LoadMaterials(const char *fileName, int *materialCount)`), но возвращает массив с нативным владением; нужна стратегия освобождения каждого ресурса (аналогично контейнеру анимаций).
- **`UploadMesh`, `UpdateMeshBuffer`, `DrawMeshInstanced`, `GenMeshTangents`, `ExportMesh`** — есть в биндинге 6.0.0 и нативной raylib 5.5, но требуют исследования владения буферами, указателями и матрицами экземпляров.
- **`UnloadModelAnimation`** (одиночная выгрузка), **`UpdateModelAnimationBones`** и прочие методы вне перечня старой карточки — вне минимального объёма.
- **`GetMeshBoundingBox(Mesh)` под именем `GetMeshBoundingBox`** — невозможно из-за занятого alias; реализуется только под новым alias.
- **`NewRay`** — в биндинге 6.0.0 отсутствует; луч берётся из `ЛучИзЭкрана`.
- **`UpdateCamera`, `DrawBoundingBox`, `DrawGrid`, `LoadModel`, `DrawModel`, `UnloadModel`, `SetModelTexture`** — уже реализованы/относятся к смежным направлениям и не переделываются.
- Обновление raylib-cs/нативной raylib, изменение `dependency/` и `.csproj` — только по отдельному решению.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная приёмка (G4 и новые сценарии).
- [009-3d-primitives](../../009-3d-primitives/spec.md), [013-frame-camera-vr](../../013-frame-camera-vr/spec.md) — смежные 3D-направления.
