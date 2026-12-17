# Implementation Plan: Текстура фигур и вычисление сплайнов

**Branch**: `014-shapes-texture-splines` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/014-shapes-texture-splines/spec.md` (файл [spec.md](./spec.md)).

## Summary

Добавить в публичный контекст `Рейлиб`/`Raylib` методы модуля rshapes, которых нет в `src/raylibos/Raylibos.cs`: пять функций вычисления точек сплайнов (`GetSplinePoint*`), пять функций рисования отдельных сегментов (`DrawSplineSegment*`) и установку пользовательской текстуры для базовых фигур (`SetShapesTexture`). Вычисление точек не требует окна и проверяется логически; рисование сегментов и текстура фигур требуют окна и ручной визуальной приёмки. `GetShapesTexture`/`GetShapesTextureRectangle` отсутствуют в raylib-cs 6.0.0 и остаются вне объёма; многоточечные `DrawSpline*` относятся к 005.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры и проверки — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A — только исходный код, примеры и документация; новые ассеты не требуются (`resources/raylib_logo.png` уже есть).

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`, `oscript -check` затронутых скриптов, самопроверяющийся `src/testSplinePoints.os` (без окна, код 0 и `Spline points: OK`), оконные демо `src/testSplineSegments.os` и `src/testShapesTexture.os`, ручная визуальная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС (Windows/Linux/macOS) с OpenGL для оконных демо; вычисление точек работает без графического окружения.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные примеры в `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; вычисление точки — один вызов raylib без выделения нативных ресурсов; рисование сегмента — один вызов raylib; дополнительная память — только обёртки `Vector2`.

**Constraints**: не возвращать сырые указатели; не менять версии пакетов и `dependency/`; существующие публичные имена неприкосновенны; `SetShapesTexture` не владеет текстурой и не выгружает её; встроенную текстуру фигур нельзя восстановить без отсутствующих в биндинге геттеров; ручные пункты не отмечать без реального запуска.

**Scale/Scope**: 11 новых методов в `src/raylibos/Raylibos.cs`; три новых примера (`src/testSplinePoints.os`, `src/testSplineSegments.os`, `src/testShapesTexture.os`); разделы `README.md`; при необходимости — пункты `specs/manual-checklist.md`; контракт `contracts/public-api.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias равны именам raylib-cs (`SetShapesTexture`, `GetSplinePoint*`, `DrawSplineSegment*`), русские имена выбираются при реализации и проверяются на занятость (кандидаты — в контракте). Существующие `Vector2`/`Color`/`Rectangle`/`Texture2D` сохраняют представление; сырых указателей и out-параметров в контракте нет.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Сверено по `Raylib-cs.xml` 6.0.0 и рефлексии: `SetShapesTexture`, все 5 `GetSplinePoint*` и все 5 `DrawSplineSegment*` присутствуют; `GetShapesTexture`/`GetShapesTextureRectangle` отсутствуют и вынесены вне объёма. `GetSplinePointBezierQuad`/`BezierCubic` — именно такие имена методов raylib-cs (не `BezierQuadratic`). Обновление зависимости не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Точки сплайнов проверяются логическим тестом без окна (значения при `t = 0`, `0.5`, `1`, а не только сборка); сегменты и текстура фигур — оконными демо с фиксацией ручной проверки. `oscript -check` и `dotnet build` не выдаются за проверку поведения; при отсутствии GUI визуальная проверка явно отмечается невыполненной.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. `GetSplinePoint*` и `DrawSplineSegment*` не создают ресурсов; `SetShapesTexture` не выгружает и не удерживает текстуру, повторный вызов не освобождает предыдущую; демо выгружает текстуру ровно один раз после последней отрисовки фигур. `dependency/`, пакеты, `src/raylibos/raylibos.csproj` и примеры 005 не изменяются.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` получает пары имён, примеры и ограничения; `tasks.md` и `Status` отражают фактическое состояние; визуальные пункты остаются открытыми до реальной проверки.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md` и `contracts/public-api.md`; работа начинается с открытой задачи `- [ ] T###` и заканчивается проверками и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/014-shapes-texture-splines/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки и существующие преобразования IValue
src/testSplinePoints.os           # новый: логические проверки GetSplinePoint* без окна
src/testSplineSegments.os         # новый: оконное демо DrawSplineSegment*
src/testShapesTexture.os          # новый: оконное демо SetShapesTexture и владения текстурой
src/test*.os                      # существующие примеры; должны остаться работоспособными
README.md                         # пользовательская документация: имена, примеры, ограничения
specs/manual-checklist.md         # кросс-проектные пункты ручной визуальной проверки
```

**Structure Decision**: одиночный проект-библиотека (`src/raylibos/`) с примерами в `src/test*.os` и документацией Spec Kit в `specs/014-shapes-texture-splines/`; новых проектов, каталогов и типов не вводится.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs`, `src/raylibos/raylibos.csproj` и установленным пакетом на 2026-12-17:

- **Не реализовано**: `SetShapesTexture`, `GetSplinePointLinear/Basis/CatmullRom/BezierQuad/BezierCubic`, `DrawSplineSegmentLinear/Basis/CatmullRom/BezierQuadratic/BezierCubic` в `Raylibos.cs` отсутствуют; `grep -n "SetShapesTexture\|GetSplinePoint\|DrawSplineSegment" src/raylibos/Raylibos.cs` совпадений не даёт.
- **Есть инфраструктура**: `НовыйВектор`/`ВекторX`/`ВекторY` (`Vector2`), `НовыйЦвет`, `НовыйПрямоугольник`, `ЗагрузитьТекстуру`/`ВыгрузитьТекстуру`, преобразования `IValueToVector2`, `IValueToColor`, `IValueToRectangle`, `IValueToTexture2D` и `COMWrapperContext.Create`. Отдельный `DllImport`-фолбэк в `Raylibos.cs` уже применяется для отсутствующих в биндинге методов (`GetScreenToWorldRay`, `IsShaderValid`, `IsRenderTextureValid`, `IsImageValid`, `IsSoundValid`).
- **Сверка биндинга**: `SetShapesTexture(Texture2D, Rectangle)` и все 10 сплайновых методов есть в raylib-cs 6.0.0; `GetShapesTexture`/`GetShapesTextureRectangle` отсутствуют и в XML, и в метаданных DLL. Нативная raylib 5.5 экспортирует `GetShapesTexture`/`GetShapesTextureRectangle`, но это не меняет решение по объёму.
- **Смежно**: многоточечные `DrawSpline*` есть в биндинге, но по карте направлений относятся к 005; в `specs/005-shapes-splines-collisions/` они запланированы и здесь не дублируются.
- **Ранее зафиксированная оговорка**: по одному `dotnet build` нельзя делать вывод о точности формул сплайнов — нужны проверки значений и визуальное демо.

## Technical Decisions & Constraints

### Решения

- **Только существующие типы**: `Vector2` возвращается через `COMWrapperContext.Create`, аргументы преобразуются существующими `IValueTo*`; новых публичных типов, обёрток и `DllImport` в 014 не добавляется.
- **`GetSplinePoint*` без окна**: функции чисто вычислительные; обёртка не проверяет инициализацию окна и не создаёт ресурсов. `t` принимается числом OneScript и передаётся как `float` без валидации диапазона.
- **`DrawSplineSegment*` с окном**: рисование выполняется в активном кадре; обёртка не создаёт ресурсов и не валидирует толщину. Демо должно закрываться автоматически (по таймеру, как `src/testMeasureText.os`) или по закрытию окна, чтобы проверка была воспроизводимой.
- **`SetShapesTexture` без владения**: обёртка не сохраняет `Texture2D` и не вызывает `UnloadTexture`. Текстура живёт у вызывающего и должна быть загружена до вызова и до последней отрисовки фигур; выгружается ровно один раз после завершения отрисовки.
- **Повторный `SetShapesTexture`**: raylib заменяет глобальное состояние; предыдущая текстура не выгружается. Если она больше не используется, вызывающий выгружает её сам.
- **Восстановление встроенной текстуры**: недоступно через публичное API raylib-cs 6.0.0, так как `GetShapesTexture`/`GetShapesTextureRectangle` отсутствуют. Демо не пытается вернуть встроенную текстуру: оно прекращает рисовать фигуры и выгружает свою текстуру до закрытия окна. Это ограничение фиксируется в README и контракте; при необходимости его можно снять отдельным решением через `DllImport` или обновление зависимости.
- **Имена**: английские alias — точно как в raylib-cs (`GetSplinePointBezierQuad`, `DrawSplineSegmentBezierQuadratic` и т.д.); русские имена выбираются при реализации, кандидаты приведены в `contracts/public-api.md` и проверяются на занятость.
- **`t` и крайние точки**: для теста фиксируются фактические значения raylib (для Linear — точная интерполяция; для Bezier — крайние опорные точки при `t=0`/`1`; для Basis/CatmullRom — эталонные значения формулы raylib, а не предположение о прохождении через контрольные точки).

### Ограничения (перенесены из исходной карточки и сверки)

- `GetShapesTexture` и `GetShapesTextureRectangle` указаны в `basic_api.md`, но в raylib-cs 6.0.0 не найдены: **не оборачивать** без отдельного решения (обновление зависимости или `DllImport`).
- Многоточечные `DrawSpline*` уже запланированы в 005 — **не дублировать**; 014 не зависит от 005.
- Текстура фигур должна жить до прекращения её использования фигурами; **не выгружать её во время рендера**. Демо должно корректно завершать этот сценарий (остановить отрисовку фигур → выгрузить текстуру → закрыть окно); восстановление исходной текстуры без геттеров не обещается.
- Для вычисления точек проверять концы и середину на простом отрезке; для рисования — оконное демо с контрольными точками. **Не делать вывод о точности по одному лишь `dotnet build`.**
- Рисование требует инициализированного окна; вычисление точек — нет.
- Не менять `dependency/`, версии пакетов и существующие публичные имена; ручные пункты не отмечать по `-check`.
- Новые ассеты не нужны; демо `src/testShapesTexture.os` использует существующий `resources/raylib_logo.png`; запускать из корня репозитория.

## Verification

```bash
# 1. Сборка компонента (из корня репозитория)
dotnet build src/raylibos/raylibos.csproj

# 2. Синтаксис всех затронутых и существующих скриптов
for script in src/test*.os; do oscript -check "$script" || exit 1; done

# 3. Логические проверки точек сплайнов без окна
oscript src/testSplinePoints.os
# Ожидается: код 0 и строка "Spline points: OK"

# 4. Оконные демо (нужен GUI; запускать из корня репозитория)
oscript src/testSplineSegments.os
oscript src/testShapesTexture.os
# Ожидается: окно с сегментами/фигурами и корректное закрытие без исключений

# 5. Проверка отсутствия вне-объёмных и смежных методов
grep -n "GetShapesTexture\|DrawSplineLinear\|DrawSplineBasis\|DrawSplineCatmullRom\|DrawSplineBezier" src/raylibos/Raylibos.cs
# Ожидается: нет совпадений (многоточечные сплайны — в 005, геттеры — вне объёма)

# 6. Гигиена diff
git diff --check
```

Для оконных методов `oscript -check` проверяет только синтаксис; визуальный результат фиксируется в `specs/manual-checklist.md` после реального запуска с указанием ОС и команды. При отсутствии GUI в отчёте явно пишется, что визуальная проверка не выполнялась.

## Out of Scope

- `GetShapesTexture`, `GetShapesTextureRectangle` — отсутствуют в raylib-cs 6.0.0; обёртка через `DllImport` или обновление зависимости — отдельное решение.
- Многоточечные `DrawSplineLinear/Basis/CatmullRom/BezierQuadratic/BezierCubic` — спецификация [005](../005-shapes-splines-collisions/spec.md).
- Восстановление встроенной текстуры фигур после `SetShapesTexture` без `GetShapesTexture` — не гарантируется и не реализуется.
- Изменения существующих базовых фигур, коллизий, загрузки/выгрузки текстур (007) и других модулей.
- Новые ассеты, обновление raylib-cs/нативной raylib, автоматический CI и тестовый фреймворк.
- Замена каких-либо существующих примеров или ручных коллизий из 005.

## Risks

- **Ограничение восстановления текстуры фигур**: пользователь может выгрузить текстуру, пока фигуры ещё рисуются, и получить некорректную отрисовку/падение нативной библиотеки. Митигация: явное документирование времени жизни, демо с корректным порядком, проверка сценария вручную.
- **Ожидания по экстремумам сплайнов**: Basis/CatmullRom не обязаны проходить через крайние контрольные точки; неверные ожидания в тесте приведут к ложному провалу. Митигация: тест фиксирует фактические значения raylib для `t=0/0.5/1`, а не геометрические догадки.
- **Расхождение с будущими направлениями**: 005 может изменить состав многоточечных сплайнов; 014 от них не зависит, но документацию нужно поддерживать согласованной.
- **Платформенные различия графики**: визуальное поведение `SetShapesTexture` и толщины линий зависит от GPU/OpenGL; при отсутствии GUI ручная приёмка остаётся открытой.
- **Техническая возможность `DllImport`**: нативная raylib 5.5 экспортирует `GetShapesTexture*`; если направление станет востребованным, решение потребует отдельного плана, тестов маршалинга и обновления контракта, чтобы не нарушить принцип II конституции.
