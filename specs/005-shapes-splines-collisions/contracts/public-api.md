# Public API Contract: Примитивы, сплайны и коллизии 2D

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и рефлексии сборки `Raylib-cs.dll`; окончательная проверка — `dotnet build src/raylibos/raylibos.csproj`.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы 19 базовых фигур и 2 коллизии; 30 методов (8 коллизий, 17 фигур, 5 сплайнов) открыты. Пользовательские имена новых методов выбираются при реализации; английские alias фиксированы и равны именам raylib-cs.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления. Для отсутствующих в raylib-cs 6.0.0 методов это отмечено в комментариях и в разделе «Вне объёма».

### Пиксели и линии

```c
void DrawPixel(int posX, int posY, Color color);
void DrawPixelV(Vector2 position, Color color);
void DrawLineV(Vector2 startPos, Vector2 endPos, Color color);
void DrawLineEx(Vector2 startPos, Vector2 endPos, float thick, Color color);
void DrawLineBezier(Vector2 startPos, Vector2 endPos, float thick, Color color);
// DrawLineDashed из более нового C API отсутствует в raylib-cs 6.0.0 — не включать без обновления пакета
```

### Круги, эллипсы, кольца

```c
void DrawCircleV(Vector2 center, float radius, Color color);
void DrawCircleSector(Vector2 center, float radius, float startAngle, float endAngle, int segments, Color color);
void DrawCircleSectorLines(Vector2 center, float radius, float startAngle, float endAngle, int segments, Color color);
void DrawCircleLinesV(Vector2 center, float radius, Color color);
// DrawEllipseV/DrawEllipseLinesV из более нового C API отсутствуют в raylib-cs 6.0.0
void DrawRing(Vector2 center, float innerRadius, float outerRadius, float startAngle, float endAngle, int segments, Color color);
void DrawRingLines(Vector2 center, float innerRadius, float outerRadius, float startAngle, float endAngle, int segments, Color color);
```

### Прямоугольники

```c
void DrawRectangleV(Vector2 position, Vector2 size, Color color);
void DrawRectangleRec(Rectangle rec, Color color);
void DrawRectangleGradientEx(Rectangle rec, Color topLeft, Color bottomLeft, Color bottomRight, Color topRight);
void DrawRectangleLinesEx(Rectangle rec, float lineThick, Color color);
void DrawRectangleRounded(Rectangle rec, float roundness, int segments, Color color);
void DrawRectangleRoundedLines(Rectangle rec, float roundness, int segments, float lineThick, Color color); // сигнатура raylib-cs 6.0.0
```

### Сплайны (рисование + оценка точки)

```c
void DrawSplineLinear(const Vector2 *points, int pointCount, float thick, Color color);
void DrawSplineBasis(const Vector2 *points, int pointCount, float thick, Color color);
void DrawSplineCatmullRom(const Vector2 *points, int pointCount, float thick, Color color);
void DrawSplineBezierQuadratic(const Vector2 *points, int pointCount, float thick, Color color);
void DrawSplineBezierCubic(const Vector2 *points, int pointCount, float thick, Color color);
// Отдельные DrawSplineSegment* и GetSplinePoint* вынесены в 014-shapes-texture-splines
```

### Коллизии (важно для игр)

```c
bool CheckCollisionRecs(Rectangle rec1, Rectangle rec2);
bool CheckCollisionCircles(Vector2 center1, float radius1, Vector2 center2, float radius2);
bool CheckCollisionCircleRec(Vector2 center, float radius, Rectangle rec);
// CheckCollisionCircleLine из более нового C API отсутствует в raylib-cs 6.0.0
bool CheckCollisionPointRec(Vector2 point, Rectangle rec);
bool CheckCollisionPointCircle(Vector2 point, Vector2 center, float radius);
bool CheckCollisionPointTriangle(Vector2 point, Vector2 p1, Vector2 p2, Vector2 p3);
bool CheckCollisionPointLine(Vector2 point, Vector2 p1, Vector2 p2, int threshold);
bool CheckCollisionPointPoly(Vector2 point, const Vector2 *points, int pointCount);
bool CheckCollisionLines(Vector2 startPos1, Vector2 endPos1, Vector2 startPos2, Vector2 endPos2, Vector2 *collisionPoint);
Rectangle GetCollisionRec(Rectangle rec1, Rectangle rec2);
```

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod("РусскоеИмя", "EnglishName")]` в `src/raylibos/Raylibos.cs`. Эти имена и поведение не меняются; новые методы не должны их дублировать.

### Базовые фигуры (уже реализованы, вне изменений)

| C-функция (English alias) | Русское имя | Примечание |
|---|---|---|
| `DrawCircle` | `НарисоватьКруг` | целые координаты, радиус `IValue` → `float` |
| `DrawCircleGradient` | `НарисоватьКругГрадиент` | два цвета |
| `DrawCircleLines` | `НарисоватьКругЛиния` | контур |
| `DrawEllipse` | `НарисоватьЭллипс` | два радиуса |
| `DrawEllipseLines` | `НарисоватьЭллипсЛиния` | контур |
| `DrawRectangle` | `НарисоватьПрямоугольник` | целые координаты и размеры |
| `DrawRectangleLines` | `НарисоватьПрямоугольникЛиния` | контур |
| `DrawRectangleGradientV` | `НарисоватьПрямоугольникГрадиентВертикальный` | сверху вниз |
| `DrawRectangleGradientH` | `НарисоватьПрямоугольникГрадиентГоризонтальный` | слева направо |
| `DrawRectanglePro` | `НарисоватьПрямоугольникПро` | `Rectangle`, origin `Vector2`, поворот |
| `DrawTriangle` | `НарисоватьТреугольник` | три `Vector2` |
| `DrawTriangleLines` | `НарисоватьТреугольникЛиния` | контур |
| `DrawLine` | `НарисоватьЛинию` | целые координаты |
| `DrawLineStrip` | `НарисоватьЛинииПолоса` | массив `Vector2` |
| `DrawTriangleFan` | `НарисоватьТреугольникВеер` | массив `Vector2` |
| `DrawTriangleStrip` | `НарисоватьТреугольникПолоса` | массив `Vector2` |
| `DrawPoly` | `НарисоватьПолигон` | стороны, радиус, поворот |
| `DrawPolyLines` | `НарисоватьПолигонЛиния` | контур |
| `DrawPolyLinesEx` | `НарисоватьПолигонЛинияТолстый` | контур с толщиной |

### Коллизии (реализованы)

| C-функция (English alias) | Русское имя | Аргументы → результат |
|---|---|---|
| `CheckCollisionRecs` | `ПересекаютсяПрямоугольники` | `(Rectangle, Rectangle)` → `Булево` |
| `CheckCollisionCircles` | `ПересекаютсяКруги` | `(Vector2, radius, Vector2, radius)` → `Булево` |

## Контракт OneScript: планируемые методы

Русское имя для планируемых методов **выбирается при реализации** по действующим правилам и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs. Кандидат из старой карточки указан только там, где он был предложен (`CheckCollisionLines`). После выбора пары вносятся в эту таблицу и в `README.md`.

### Пиксели и линии

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawPixel` | планируется | выбирается при реализации | `(int posX, int posY, Color)` → `void` |
| `DrawPixelV` | планируется | выбирается при реализации | `(Vector2 position, Color)` → `void` |
| `DrawLineV` | планируется | выбирается при реализации | `(Vector2 start, Vector2 end, Color)` → `void` |
| `DrawLineEx` | планируется | выбирается при реализации | `(Vector2 start, Vector2 end, float thick, Color)` → `void` |
| `DrawLineBezier` | планируется | выбирается при реализации | `(Vector2 start, Vector2 end, float thick, Color)` → `void` |

### Круги, эллипсы, кольца

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawCircleV` | планируется | выбирается при реализации | `(Vector2 center, float radius, Color)` → `void` |
| `DrawCircleSector` | планируется | выбирается при реализации | `(Vector2 center, float radius, float startAngle, float endAngle, int segments, Color)` → `void`; углы в градусах |
| `DrawCircleSectorLines` | планируется | выбирается при реализации | те же аргументы; контур сектора |
| `DrawCircleLinesV` | планируется | выбирается при реализации | `(Vector2 center, float radius, Color)` → `void`; контур круга |
| `DrawRing` | планируется | выбирается при реализации | `(Vector2 center, float innerRadius, float outerRadius, float startAngle, float endAngle, int segments, Color)` → `void` |
| `DrawRingLines` | планируется | выбирается при реализации | те же аргументы; контур кольца |

### Прямоугольники

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawRectangleV` | планируется | выбирается при реализации | `(Vector2 position, Vector2 size, Color)` → `void` |
| `DrawRectangleRec` | планируется | выбирается при реализации | `(Rectangle rec, Color)` → `void` |
| `DrawRectangleGradientEx` | планируется | выбирается при реализации | `(Rectangle rec, Color topLeft, Color bottomLeft, Color bottomRight, Color topRight)` → `void`; порядок цветов сохраняется |
| `DrawRectangleLinesEx` | планируется | выбирается при реализации | `(Rectangle rec, float lineThick, Color)` → `void` |
| `DrawRectangleRounded` | планируется | выбирается при реализации | `(Rectangle rec, float roundness, int segments, Color)` → `void`; `roundness` 0..1 |
| `DrawRectangleRoundedLines` | планируется | выбирается при реализации | `(Rectangle rec, float roundness, int segments, float lineThick, Color)` → `void`; сигнатура raylib-cs 6.0.0 |

### Сплайны

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawSplineLinear` | планируется | выбирается при реализации | `(Массив Vector2 points, float thick, Color)` → `void`; минимум 2 точки |
| `DrawSplineBasis` | планируется | выбирается при реализации | `(Массив Vector2 points, float thick, Color)` → `void`; минимум 4 точки |
| `DrawSplineCatmullRom` | планируется | выбирается при реализации | `(Массив Vector2 points, float thick, Color)` → `void`; минимум 4 точки |
| `DrawSplineBezierQuadratic` | планируется | выбирается при реализации | `(Массив Vector2 points, float thick, Color)` → `void`; минимум 3 точки |
| `DrawSplineBezierCubic` | планируется | выбирается при реализации | `(Массив Vector2 points, float thick, Color)` → `void`; минимум 4 точки |

Число точек `pointCount` в OneScript не передаётся: оно равно длине массива.

### Коллизии

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `CheckCollisionCircleRec` | планируется | выбирается при реализации | `(Vector2 center, float radius, Rectangle rec)` → `Булево` |
| `CheckCollisionPointRec` | планируется | выбирается при реализации | `(Vector2 point, Rectangle rec)` → `Булево` |
| `CheckCollisionPointCircle` | планируется | выбирается при реализации | `(Vector2 point, Vector2 center, float radius)` → `Булево` |
| `CheckCollisionPointTriangle` | планируется | выбирается при реализации | `(Vector2 point, Vector2 p1, Vector2 p2, Vector2 p3)` → `Булево` |
| `CheckCollisionPointLine` | планируется | выбирается при реализации | `(Vector2 point, Vector2 p1, Vector2 p2, int threshold)` → `Булево`; порог в пикселях |
| `CheckCollisionPointPoly` | планируется | выбирается при реализации | `(Vector2 point, Массив Vector2 points)` → `Булево` |
| `CheckCollisionLines` | планируется | выбирается при реализации; кандидат из карточки — `ЛинииПересекаются` | `(Vector2 start1, Vector2 end1, Vector2 start2, Vector2 end2)` → `Массив` из двух элементов: `[Булево найдено, Vector2 точка]`; при отсутствии пересечения — `[Ложь, (0, 0)]` |
| `GetCollisionRec` | планируется | выбирается при реализации | `(Rectangle rec1, Rectangle rec2)` → `Rectangle`; при отсутствии пересечения — `(0, 0, 0, 0)` |

## Преобразования аргументов и результата

- `Color`, `Vector2`, `Rectangle` принимаются как `IValue` и преобразуются существующими приватными методами `IValueToColor`, `IValueToVector2`, `IValueToRectangle` (`COMWrapperContext.MarshalIValue`).
- Дробные `float`-аргументы (`radius`, `thick`, `lineThick`, `roundness`, `startAngle`, `endAngle`) принимаются как `IValue` и приводятся `IValueToFloat` (через `decimal`); целые аргументы (`segments`, `threshold`, координаты пикселя) — `int`.
- Результаты-структуры (`Rectangle` в `GetCollisionRec`) возвращаются через `COMWrapperContext.Create` и ведут себя как остальные структуры OneScript (`НовыйПрямоугольник`).
- Массив точек принимается как `IValue`-массив `Vector2` и копируется в управляемый `Vector2[]`; исходный массив OneScript не изменяется. Для `DrawSpline*` допустима перегрузка raylib-cs `Vector2[]`, для `CheckCollisionPointPoly` — только `Vector2*` + `pointCount`, поэтому используется `fixed`-блок.
- `CheckCollisionLines`: результат `ref Vector2 collisionPoint` упаковывается в `Массив` из двух элементов `[Булево, Vector2]`; при `false` второй элемент — `(0, 0)`. Отдельный метод для точки пересечения не вводится.
- Проверки коллизий возвращают `bool` → `Булево`; методы отрисовки возвращают `void`.

## Владение ресурсами

- Методы rshapes не создают текстур, изображений, шейдеров и иных нативных ресурсов; освобождать после них нечего.
- Входные массивы `Vector2` копируются; raylib не удерживает указатель после возврата из вызова. Сырые указатели в OneScript не возвращаются.
- Результаты-структуры (`Rectangle`, `Vector2` внутри массива) — управляемые значения; их жизненный цикл не связан с нативными ресурсами.
- Методы рисования требуют инициализированного окна; коллизии — нет.

## Граничные случаи

- Касание точки с границей прямоугольника/круга трактуется как пересечение (согласно raylib); для треугольника, полигона и порога линии результат определяется raylib 5.5 и фиксируется тестом.
- `CheckCollisionLines`: параллельные/коллинеарные отрезки и пересечение вне пределов отрезков → `[Ложь, (0, 0)]`.
- `GetCollisionRec`: непересекающиеся и только касающиеся прямоугольники → `(0, 0, 0, 0)`.
- `CheckCollisionPointPoly`: массив менее чем из трёх точек — результат по поведению raylib, попадание внутрь не гарантируется.
- Сплайны: пустой массив или массив короче минимума (2/3/4 точки по типу) — no-op без исключения; лишние точки обрабатываются последовательными группами по правилам raylib.
- Не-массив в аргументе точек — ошибка типа OneScript (исключение).
- Отрицательные радиусы, нулевые сегменты, `roundness` вне 0..1 не валидируются обёрткой; ответственность на вызывающем.

## Вне объёма

- `DrawLineDashed` (более новый C API), `DrawEllipseV`, `DrawEllipseLinesV` — отсутствуют в raylib-cs 6.0.0.
- `CheckCollisionCircleLine` — отсутствует в raylib-cs 6.0.0.
- `SetShapesTexture`, `DrawSplineSegment*`, `GetSplinePoint*` — относятся к [014-shapes-texture-splines](../../014-shapes-texture-splines/spec.md) (в raylib-cs 6.0.0 присутствуют, кроме `GetSplinePointBezierQuadratic`).
- Все методы считаются вне объёма до отдельного решения об обновлении raylib-cs/нативной raylib.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная визуальная приёмка.
