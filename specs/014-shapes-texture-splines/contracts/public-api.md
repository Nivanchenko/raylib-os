# Public API Contract: Текстура фигур и вычисление сплайнов

**Спецификация**: [spec.md](../spec.md)
**План**: [plan.md](../plan.md)
**Направление**: `014-shapes-texture-splines`
**Дата сверки**: 2026-12-17

## Источник истины и версия биндинга

- **Пакет**: Raylib-cs 6.0.0 (`src/raylibos/raylibos.csproj`), нативная raylib 5.5 из `dependency/`.
- **Проверка наличия и сигнатур**: `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и рефлексия по `Raylib-cs.dll`; окончательное подтверждение — `dotnet build src/raylibos/raylibos.csproj`.
- **Текущее состояние `src/raylibos/Raylibos.cs`**: ни один метод из этого контракта не обёрнут; `ContextMethod` с перечисленными именами отсутствует.
- **C-сигнатуры** приведены дословно по `basic_api.md`; C#-сигнатуры raylib-cs 6.0.0 сверены по XML/рефлексии. Для `Vector2` в C# используется `System.Numerics.Vector2`, для `Color`/`Rectangle`/`Texture2D` — одноимённые структуры `Raylib_cs`.

## C-сигнатуры и статус

Обозначения: **planned** — входит в объём 014; **out-of-scope** — отсутствует в raylib-cs 6.0.0 и не оборачивается.

### Текстура фигур (rshapes)

```c
void SetShapesTexture(Texture2D texture, Rectangle source); // Set texture and rectangle to be used on shapes drawing
Texture2D GetShapesTexture(void);                 // Get texture that is used for shapes drawing
Rectangle GetShapesTextureRectangle(void);        // Get texture source rectangle that is used for shapes drawing
```

| Метод C API | В raylib-cs 6.0.0 | C#-сигнатура raylib-cs 6.0.0 | Статус |
|---|---|---|---|
| `SetShapesTexture` | есть | `void SetShapesTexture(Texture2D texture, Rectangle source)` | **planned** |
| `GetShapesTexture` | нет | — | **out-of-scope**: отсутствует в биндинге 6.0.0 |
| `GetShapesTextureRectangle` | нет | — | **out-of-scope**: отсутствует в биндинге 6.0.0 |

### Рисование отдельных сегментов сплайнов (rshapes)

```c
void DrawSplineSegmentLinear(Vector2 p1, Vector2 p2, float thick, Color color);                    // Draw spline segment: Linear, 2 points
void DrawSplineSegmentBasis(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float thick, Color color); // Draw spline segment: B-Spline, 4 points
void DrawSplineSegmentCatmullRom(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float thick, Color color); // Draw spline segment: Catmull-Rom, 4 points
void DrawSplineSegmentBezierQuadratic(Vector2 p1, Vector2 c2, Vector2 p3, float thick, Color color); // Draw spline segment: Quadratic Bezier, 2 points, 1 control point
void DrawSplineSegmentBezierCubic(Vector2 p1, Vector2 c2, Vector2 c3, Vector2 p4, float thick, Color color); // Draw spline segment: Cubic Bezier, 2 points, 2 control points
```

| Метод C API | В raylib-cs 6.0.0 | C#-сигнатура raylib-cs 6.0.0 | Статус |
|---|---|---|---|
| `DrawSplineSegmentLinear` | есть | `void DrawSplineSegmentLinear(Vector2 p1, Vector2 p2, float thick, Color color)` | **planned** |
| `DrawSplineSegmentBasis` | есть | `void DrawSplineSegmentBasis(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float thick, Color color)` | **planned** |
| `DrawSplineSegmentCatmullRom` | есть | `void DrawSplineSegmentCatmullRom(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float thick, Color color)` | **planned** |
| `DrawSplineSegmentBezierQuadratic` | есть | `void DrawSplineSegmentBezierQuadratic(Vector2 p1, Vector2 c2, Vector2 p3, float thick, Color color)` | **planned** |
| `DrawSplineSegmentBezierCubic` | есть | `void DrawSplineSegmentBezierCubic(Vector2 p1, Vector2 c2, Vector2 c3, Vector2 p4, float thick, Color color)` | **planned** |

### Вычисление точек сплайнов (rshapes)

```c
Vector2 GetSplinePointLinear(Vector2 startPos, Vector2 endPos, float t);                           // Get (evaluate) spline point: Linear
Vector2 GetSplinePointBasis(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float t);              // Get (evaluate) spline point: B-Spline
Vector2 GetSplinePointCatmullRom(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float t);         // Get (evaluate) spline point: Catmull-Rom
Vector2 GetSplinePointBezierQuad(Vector2 p1, Vector2 c2, Vector2 p3, float t);                     // Get (evaluate) spline point: Quadratic Bezier
Vector2 GetSplinePointBezierCubic(Vector2 p1, Vector2 c2, Vector2 c3, Vector2 p4, float t);        // Get (evaluate) spline point: Cubic Bezier
```

| Метод C API | В raylib-cs 6.0.0 | C#-сигнатура raylib-cs 6.0.0 | Статус |
|---|---|---|---|
| `GetSplinePointLinear` | есть | `Vector2 GetSplinePointLinear(Vector2 startPos, Vector2 endPos, float t)` | **planned** |
| `GetSplinePointBasis` | есть | `Vector2 GetSplinePointBasis(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float t)` | **planned** |
| `GetSplinePointCatmullRom` | есть | `Vector2 GetSplinePointCatmullRom(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float t)` | **planned** |
| `GetSplinePointBezierQuad` | есть | `Vector2 GetSplinePointBezierQuad(Vector2 p1, Vector2 c2, Vector2 p3, float t)` | **planned** |
| `GetSplinePointBezierCubic` | есть | `Vector2 GetSplinePointBezierCubic(Vector2 p1, Vector2 c2, Vector2 c3, Vector2 p4, float t)` | **planned** |

### Смежные методы вне объёма 014 (направление 005)

Многоточечные функции `DrawSplineLinear`, `DrawSplineBasis`, `DrawSplineCatmullRom`, `DrawSplineBezierQuadratic`, `DrawSplineBezierCubic` есть в raylib-cs 6.0.0 (перегрузки `Vector2[]` и `Vector2*`), но относятся к спецификации [005 — примитивы, сплайны и коллизии 2D](../../005-shapes-splines-collisions/spec.md) и в 014 не оборачиваются.

## Контракт OneScript

### Общие правила

- Каждый планируемый метод объявляется в `src/raylibos/Raylibos.cs` через `[ContextMethod("РусскоеИмя", "EnglishName")]`.
- **English alias** совпадает с именем метода raylib-cs 6.0.0 (см. таблицы выше).
- **Русское имя** выбирается при реализации по действующим правилам и проверяется на занятость; ниже приведены кандидаты-предложения, а не зафиксированные имена.
- Преобразования аргументов — существующие: `Vector2` → `IValueToVector2`, `Color` → `IValueToColor`, `Rectangle` → `IValueToRectangle`, `Texture2D` → `IValueToTexture2D`; числа с плавающей точкой (`t`, `thick`) принимаются числом OneScript и приводятся к `float`; целые числа — `int`.
- Возврат `Vector2` — через `COMWrapperContext.Create(Vector2)`; новых публичных типов и сырых указателей контракт не вводит.

### Планируемые методы

| C API / English alias | Предлагаемое русское имя | Аргументы OneScript | Результат | Примечания |
|---|---|---|---|---|
| `GetSplinePointLinear` | `ТочкаСплайнаЛинейный` | `startPos: Vector2`, `endPos: Vector2`, `t: Число` | `Vector2` | Без окна; `t` ожидается в `[0, 1]` |
| `GetSplinePointBasis` | `ТочкаСплайнаБазисный` | `p1..p4: Vector2`, `t: Число` | `Vector2` | Без окна; граничные значения зависят от формулы raylib |
| `GetSplinePointCatmullRom` | `ТочкаСплайнаКатмуллРом` | `p1..p4: Vector2`, `t: Число` | `Vector2` | Без окна |
| `GetSplinePointBezierQuad` | `ТочкаСплайнаБезьеКвадратичный` | `p1: Vector2`, `c2: Vector2`, `p3: Vector2`, `t: Число` | `Vector2` | Без окна; `t=0` → `p1`, `t=1` → `p3` |
| `GetSplinePointBezierCubic` | `ТочкаСплайнаБезьеКубический` | `p1: Vector2`, `c2: Vector2`, `c3: Vector2`, `p4: Vector2`, `t: Число` | `Vector2` | Без окна; `t=0` → `p1`, `t=1` → `p4` |
| `DrawSplineSegmentLinear` | `НарисоватьСегментСплайнаЛинейный` | `p1: Vector2`, `p2: Vector2`, `thick: Число`, `color: Color` | нет | Требует инициализированного окна |
| `DrawSplineSegmentBasis` | `НарисоватьСегментСплайнаБазисный` | `p1..p4: Vector2`, `thick: Число`, `color: Color` | нет | Требует окна |
| `DrawSplineSegmentCatmullRom` | `НарисоватьСегментСплайнаКатмуллРом` | `p1..p4: Vector2`, `thick: Число`, `color: Color` | нет | Требует окна |
| `DrawSplineSegmentBezierQuadratic` | `НарисоватьСегментСплайнаБезьеКвадратичный` | `p1: Vector2`, `c2: Vector2`, `p3: Vector2`, `thick: Число`, `color: Color` | нет | Требует окна |
| `DrawSplineSegmentBezierCubic` | `НарисоватьСегментСплайнаБезьеКубический` | `p1: Vector2`, `c2: Vector2`, `c3: Vector2`, `p4: Vector2`, `thick: Число`, `color: Color` | нет | Требует окна |
| `SetShapesTexture` | `УстановитьТекстуруФигур` | `texture: Texture2D`, `source: Rectangle` | нет | Требует окна; текстура не выгружается обёрткой |

### Владение ресурсами и граничные случаи

- **`SetShapesTexture`**: обёртка передаёт `Texture2D` и `Rectangle` в raylib и не сохраняет владение. Текстура должна быть загружена до вызова и оставаться загруженной, пока рисуются фигуры; выгружает её вызывающий ровно один раз после последней отрисовки фигур.
- **Повторный вызов `SetShapesTexture`**: заменяет глобальное состояние raylib; предыдущая текстура не выгружается и не отслеживается обёрткой. Если она больше не нужна, вызывающий выгружает её сам, убедившись, что фигуры с ней не рисуются.
- **Восстановление встроенной текстуры**: невозможно через публичное API raylib-cs 6.0.0, поскольку `GetShapesTexture`/`GetShapesTextureRectangle` отсутствуют. Демо завершает отрисовку фигур и выгружает пользовательскую текстуру до `ЗакрытьОкно()`; при необходимости вернуться к встроенной текстуре без `GetShapesTexture` следует перезапустить окно/приложение.
- **`GetSplinePoint*`**: не создают ресурсов, работают без окна; `t` передаётся как есть. Диапазон `[0, 1]` — рекомендуемый; значения вне диапазона не валидируются. При совпадающих точках возвращается совпадающая точка; исключений обёртка не добавляет.
- **`DrawSplineSegment*`**: не создают нативных ресурсов; требуют инициализированного окна и активного кадра отрисовки. `thick` передаётся как есть (нулевая/отрицательная толщина не валидируется). Цвет — существующий `Color`.
- **Ошибки типов**: передача значения неверного типа в `Vector2`, `Color`, `Rectangle` или `Texture2D` приводит к исключению OneScript при маршалинге, как и в существующих методах; процесс не должен падать.
- **`GetShapesTexture`/`GetShapesTextureRectangle`**: не оборачиваются. Нативная raylib 5.5 экспортирует эти символы, а в `Raylibos.cs` есть прецедент `DllImport`-фолбэка для отсутствующих в биндинге функций, но по соглашениям миграции это отдельное решение (новый `DllImport`, проверка маршалинга, тесты и обновление контракта), вне объёма 014.

## Проверка контракта

- Наличие методов и сигнатур: `grep -n "SetShapesTexture\|GetSplinePoint\|DrawSplineSegment" ~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`; отсутствие `GetShapesTexture*` подтверждается тем же поиском и рефлексией.
- Отсутствие реализованных методов до начала работ: `grep -n "SetShapesTexture\|GetSplinePoint\|DrawSplineSegment" src/raylibos/Raylibos.cs` не даёт совпадений.
- После реализации: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check src/testSplinePoints.os src/testSplineSegments.os src/testShapesTexture.os`; `oscript src/testSplinePoints.os` (код 0, `Spline points: OK`); оконные демо запускаются вручную.
