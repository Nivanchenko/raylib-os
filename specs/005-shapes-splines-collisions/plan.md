# Implementation Plan: Примитивы, сплайны и коллизии 2D

**Branch**: `005-shapes-splines-collisions` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/005-shapes-splines-collisions/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить контракт `Рейлиб`/`Raylib` методами модуля rshapes, которых ещё нет в `src/raylibos/Raylibos.cs`: 8 проверок коллизий (к двум существующим), 17 методов отрисовки пикселей, линий, кругов/колец и прямоугольников и 5 методов отрисовки сплайнов. Коллизии не требуют окна и проверяются логически, отрисовка — визуальными демо. Методы, отсутствующие в raylib-cs 6.0.0, не оборачиваются; `SetShapesTexture`, сегменты и точки сплайнов остаются в `014-shapes-texture-splines`.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры и проверки — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A — только исходный код, примеры и документация; новые ассеты не требуются.

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`, `oscript -check` для затронутых скриптов, самопроверяющиеся примеры `src/testCollisions.os` (логические проверки до окна), `src/testRoundedRect.os`, `src/testShapesExtra.os`, `src/testSplines.os`; ручная визуальная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС (Windows/Linux/macOS) с OpenGL для оконных демо; коллизии работают без графического окружения.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные примеры в `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; коллизии вызываются за O(1) (полигон — O(n)), отрисовка — один вызов raylib; дополнительная память — только копия массива точек.

**Constraints**: не возвращать сырые указатели и не использовать out-параметры в публичном контракте; не менять версии пакетов и `dependency/`; существующие публичные имена неприкосновенны; ручные пункты не отмечать без реального запуска.

**Scale/Scope**: 30 новых методов в `src/raylibos/Raylibos.cs`; расширение `src/testCollisions.os` + три новых примера (`src/testRoundedRect.os`, `src/testShapesExtra.os`, `src/testSplines.os`); разделы `README.md`; контракт `contracts/public-api.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Существующие пары (`ПересекаютсяПрямоугольники`/`CheckCollisionRecs`, `ПересекаютсяКруги`/`CheckCollisionCircles`, базовые фигуры) не переименовываются. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английский alias равен имени raylib-cs, русское имя выбирается при реализации и проверяется на занятость. `CheckCollisionLines` не тащит `ref`/указатель в OneScript: возвращается `Массив` из `[Булево, Vector2]`.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Наличие и сигнатуры сверены по raylib-cs 6.0.0 (XML и рефлексия): `DrawRectangleRoundedLines(Rectangle, float roundness, int segments, float lineThick, Color)` уже с `lineThick`; `CheckCollisionPointPoly` принимает `Vector2*` + `int`; у `DrawSpline*` есть перегрузки `Vector2[]` и `Vector2*`. `DrawLineDashed`, `DrawEllipseV`, `DrawEllipseLinesV`, `CheckCollisionCircleLine` в биндинге отсутствуют и вынесены вне объёма. Обновление зависимости не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Коллизии проверяются логически без окна; новые фигуры и сплайны — оконными демо с авто-закрытием; визуальные пункты остаются открытыми до реального запуска. Сборка и `oscript -check` входят в задачи, `-check` не выдаётся за проверку поведения.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Методы rshapes не создают нативных/GPU-ресурсов; массивы точек копируются в управляемый массив, указатели не покидают вызов. `examples/physics/`, `dependency/`, пакеты не изменяются; замена физического помощника — отдельное решение.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён и ограничениями; `tasks.md` и `Status` отражают фактическое состояние; расхождение с `src/testRoundedRect.os` зафиксировано ниже.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md` и `contracts/public-api.md`; работа начинается с открытой задачи `- [ ] T###` и заканчивается проверками и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/005-shapes-splines-collisions/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, преобразования IValue, хелпер массива точек
src/testCollisions.os             # логические проверки (до окна) + оконное демо коллизий (существует)
src/testRoundedRect.os            # сетка скруглённых прямоугольников (новый, отсутствует)
src/testShapesExtra.os            # пиксели, линии, секторы/кольца, варианты прямоугольников (новый)
src/testSplines.os                # пять видов сплайнов (новый)
src/test.os                       # базовые фигуры (существует, без обязательных изменений)
README.md                         # разделы «Рисование примитивов», «Коллизии 2D», сплайны
specs/manual-checklist.md         # ручная визуальная приёмка
examples/physics/Модули/ПомошникКолизий.os  # справочно; не изменяется
```

**Structure Decision**: одиночный проект-библиотека. Все публичные методы добавляются в существующий класс `Raylibos` в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; пользовательская документация — в `README.md`; контракт и приёмка — в каталоге спецификации и `specs/manual-checklist.md`.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 442–605), `src/testCollisions.os`, `README.md` и raylib-cs 6.0.0.

**Уже реализовано и подтверждено:**

- Базовые фигуры (19 методов): `DrawCircle`, `DrawCircleGradient`, `DrawCircleLines`, `DrawEllipse`, `DrawEllipseLines`, `DrawRectangle`, `DrawRectangleLines`, `DrawRectangleGradientV/H`, `DrawRectanglePro`, `DrawTriangle`, `DrawTriangleLines`, `DrawLine`, `DrawLineStrip`, `DrawTriangleFan`, `DrawTriangleStrip`, `DrawPoly`, `DrawPolyLines`, `DrawPolyLinesEx` — `src/raylibos/Raylibos.cs:442-593`.
- Коллизии (2 метода): `CheckCollisionRecs` → `ПересекаютсяПрямоугольники`, `CheckCollisionCircles` → `ПересекаютсяКруги` — `src/raylibos/Raylibos.cs:595-605`.
- `src/testCollisions.os`: положительные/отрицательные проверки двух коллизий до создания окна и 3-секундное демо смены цвета фигур при пересечении с курсором; относится к существующим базовым возможностям.
- `README.md`: разделы «Рисование примитивов» (строки 138–148) и «Коллизии 2D» (150–162).
- Паттерн маршалинга массива `Vector2` уже есть в `DrawLineStrip`/`DrawTriangleFan`/`DrawTriangleStrip` (`src/raylibos/Raylibos.cs:520-575`).

**Открыто:** 8 новых проверок коллизий, 17 методов отрисовки фигур, 5 методов сплайнов; новые примеры; документация новых методов.

**Расхождения старой карточки с фактическим состоянием:**

- Карточка упоминает `src/testRoundedRect.os`, но файла в репозитории нет. Это расхождение: задача на создание примера добавлена в `tasks.md` и не считается выполненной.
- Статус «базовые фигуры и `CheckCollisionRecs`/`CheckCollisionCircles` реализованы; остальное — нет» подтверждён кодом.
- Указанная в карточке сигнатура `DrawRectangleRoundedLines` с `lineThick` соответствует raylib-cs 6.0.0 (подтверждено рефлексией).

## Technical Decisions & Constraints

1. **Массивы точек.** Для `CheckCollisionPointPoly` и `DrawSpline*` точки передаются из OneScript как массив `Vector2`. Переиспользуется существующий паттерн `DrawLineStrip`/`DrawTriangleFan`/`DrawTriangleStrip`: `COMWrapperContext.MarshalIValue(points)` → динамический массив (`Count()`, `Get(i)`) → `Vector2[]` → `fixed (Vector2* ptr)` либо перегрузка `Vector2[]` для `DrawSpline*`. Для новых методов желательно вынести приватный хелпер чтения массива `Vector2` в `src/raylibos/Raylibos.cs`, чтобы не дублировать код; существующие методы без необходимости не переписываются. `CheckCollisionPointPoly` в raylib-cs 6.0.0 имеет только сигнатуру с `Vector2*` и `int pointCount`, поэтому ей нужен `fixed`-блок.
2. **`CheckCollisionLines`.** В raylib-cs 6.0.0 — `bool CheckCollisionLines(Vector2, Vector2, Vector2, Vector2, ref Vector2 collisionPoint)` (и перегрузка с указателем). В OneScript out-параметров нет, поэтому обёртка возвращает `Массив` из двух элементов `[найдено: Булево, точка: Vector2]`; при отсутствии пересечения — `[Ложь, (0, 0)]`. Отдельные методы `ЛинииПересекаются`/`ТочкаПересеченияЛиний` из заметок карточки не вводятся: они требуют двух вызовов raylib и допускают рассинхрон. Английский alias — `CheckCollisionLines`; русское имя выбирается при реализации (кандидат из карточки — `ЛинииПересекаются`).
3. **`GetCollisionRec`.** Возвращает `Rectangle` через `COMWrapperContext.Create`; при непересекающихся прямоугольниках raylib возвращает нулевой прямоугольник — это поведение фиксируется в контракте и тесте.
4. **Отсутствующие в raylib-cs 6.0.0 методы.** `DrawLineDashed`, `DrawEllipseV`, `DrawEllipseLinesV`, `CheckCollisionCircleLine` не оборачиваются и перечислены в `plan.md`/`contracts/public-api.md` как вне объёма до осознанного обновления зависимости.
5. **Границы с `014-shapes-texture-splines`.** `SetShapesTexture`, а также `DrawSplineSegment*` и `GetSplinePoint*` (они есть в raylib-cs 6.0.0) в эту спецификацию не входят и описаны в [014-shapes-texture-splines](../014-shapes-texture-splines/spec.md).
6. **Сплайны и короткие массивы.** Число точек равно длине массива. Для линейного сплайна нужно ≥2 точек, для квадратичного Безье — ≥3, для базисного/Catmull-Rom/кубического Безье — ≥4; при меньшем количестве вызов не рисует ничего и не бросает исключение (циклы raylib при этом безопасны). Не-массив в аргументе — ошибка типа OneScript.
7. **Углы и сегменты.** `DrawCircleSector`, `DrawCircleSectorLines`, `DrawRing`, `DrawRingLines` принимают углы в градусах и целое число сегментов; валидация диапазонов не добавляется, поведение соответствует raylib.
8. **Скруглённые прямоугольники.** `DrawRectangleRounded` принимает `roundness` (0..1) и `segments`; `DrawRectangleRoundedLines` в raylib-cs 6.0.0 — с дополнительным `lineThick` перед цветом. Значения вне диапазона не валидируются.
9. **Владение и ресурсы.** Методы rshapes не выделяют нативных ресурсов и не требуют освобождения. Входные массивы копируются; указатели не возвращаются и не сохраняются. Для коллизий окно не требуется; методы рисования вызываются после `ИнициализацияОкна`.
10. **Имена.** Используется `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias — имена raylib-cs. Перед добавлением проверяется отсутствие и русского, и английского имени. Русские имена новых методов выбираются при реализации; в `contracts/public-api.md` они помечены как незафиксированные, кандидат из карточки указан только для `CheckCollisionLines`.
11. **Физический пример.** `examples/physics/Модули/ПомошникКолизий.os` в рамках этой работы не изменяется; замена самописных коллизий на методы raylib — отдельная задача после проверки эквивалентности поведения и согласования объёма.
12. **Документация и приёмка.** `README.md` обновляется вместе с реализацией; ручные сценарии — в `specs/manual-checklist.md`. При отсутствии GUI визуальная проверка не имитируется.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testCollisions.os
oscript -check src/testRoundedRect.os
oscript -check src/testShapesExtra.os
oscript -check src/testSplines.os
oscript -check examples/physics/app.os
```

Ожидаемые результаты:

- `dotnet build` — сборка без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого скрипта; синтаксис проверен, но вызовы и загрузка DLL этим не проверяются.
- `oscript src/testCollisions.os` — логические проверки до окна не бросают исключений; демо закрывается через ~3 с; поведение курсора соответствует `manual-checklist.md` (G4).
- `oscript src/testRoundedRect.os` и `oscript src/testSplines.os` — окна открываются и закрываются автоматически, исключений нет; визуально видны сетка скруглений и пять кривых.
- Ручные пункты `specs/manual-checklist.md` отмечаются только после реального запуска; при отсутствии GUI фиксируется «визуальная проверка не выполнялась».

## Out of Scope

- `DrawLineDashed`, `DrawEllipseV`, `DrawEllipseLinesV`, `CheckCollisionCircleLine` — отсутствуют в raylib-cs 6.0.0; ждут обновления зависимости.
- `SetShapesTexture`, `DrawSplineSegment*`, `GetSplinePoint*` — `014-shapes-texture-splines`.
- Замена коллизий в `examples/physics/Модули/ПомошникКолизий.os` — отдельное изменение.
- Новые типы/ресурсы, не требуемые rshapes; изменение версий пакетов и `dependency/`.

## Risks

- Русское имя может совпасть с существующим или с именем из параллельно реализуемого направления — перед добавлением обязательна проверка `[ContextMethod]` и `README.md`.
- Граничные случаи треугольника/полигона и порога линии зависят от реализации raylib 5.5; тесты должны фиксировать фактическое поведение, а не предположения.
- `DrawRectangleRoundedLines` в старых примерах C API имеет другую сигнатуру; при копировании примеров из raylib нужно сверяться с raylib-cs 6.0.0.
- Без графического окружения визуальная часть остаётся неподтверждённой; это должно быть явно отражено в отчёте и чеклисте.
