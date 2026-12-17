# Implementation Plan: Экран ↔ мир, режимы рендера и шейдеры (rcore)

**Branch**: `004-screen-space-render-shaders` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Спецификация фичи из `/specs/004-screen-space-render-shaders/spec.md`

## Summary

Направление rcore «экранные координаты, режимы рендера, шейдеры» переносится в Spec Kit как завершённая (архивная) спецификация. В объёме — 25 доступных C-методов: render texture и режимы рисования, загрузка шейдеров и типизированные uniform-методы, преобразования экран↔мир, экранный луч и матрицы камер; `GetScreenToWorldRayEx` отсутствует в raylib-cs 6.0.0 и остаётся вне объёма. Все методы уже опубликованы в `src/raylibos/Raylibos.cs` с парами `[ContextMethod]`, включая fallback-механизм для переименованных символов нативной raylib 5.5 (`GetMouseRay` → `GetScreenToWorldRay`, `IsShaderReady` → `IsShaderValid`, `IsRenderTextureReady` → `IsRenderTextureValid`). Направление сопровождается примерами `src/testRenderTexture.os`, `src/testShaderMode.os`, `src/testCameraCoords.os`, `src/testWaterShader.os`, `src/waterDemo.os` и `src/test2dcamera.os`; ручные сценарии G1/G2/G2a/C1 остаются открытыми в чеклисте.

## Technical Context

**Language/Version**: C# (целевая платформа `net6.0`) для внешней компоненты OneScript; OneScript 2.0.0-rc.8.

**Primary Dependencies**: `Raylib-cs` 6.0.0; поставляемая нативная raylib 5.5 из `dependency/`; пакеты OneScript 2.0.0-rc.8; OpenGL/GLSL 330 для шейдеров. Версии зафиксированы в [raylibos.csproj](../../src/raylibos/raylibos.csproj) и не меняются.

**Storage**: N/A; GPU-ресурсы (render texture, шейдеры) живут в памяти raylib/OpenGL; шейдеры читаются из файлов `resources/shaders/water.vs|fs`.

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`, `oscript -check` для шести скриптов, запуск `oscript src/testCameraCoords.os` (самопроверяющийся), `oscript src/testRenderTexture.os` (3 с), `oscript src/testShaderMode.os` (3 с), `oscript src/testWaterShader.os` (один кадр), визуальные `src/waterDemo.os`/`src/test2dcamera.os`, ручные G1/G2/G2a/C1.

**Target Platform**: настольные ОС (macOS, Windows, Linux) с графическим окружением, OpenGL и поддержкой GLSL 330; сборка — .NET 6 SDK.

**Project Type**: библиотека — внешняя компонента OneScript.

**Performance Goals**: специальных требований нет; обёртка тонкая. Шейдеры и render texture — GPU-нагрузка, зависящая от драйвера.

**Constraints**: window/OpenGL-контекст до загрузки GPU-ресурсов; GLSL 330 для шейдеров; `GetScreenToWorldRayEx` отсутствует в биндинге; `SetShaderValue`/`SetShaderValueV` доступны только как типизированные методы; цветовая текстура render texture не выгружается отдельно; `resources/shaders/water.*` и `dependency/` не изменяются; новые зависимости не добавляются.

**Scale/Scope**: 1 модуль rcore (+ rtextures для render texture), 26 C-сигнатур карточки: 25 реализовано, 1 (`GetScreenToWorldRayEx`) вне объёма; 4 примера-сценария и 2 смежных (`waterDemo.os`, `test2dcamera.os`); 3 раздела README (render texture и режимы, шейдеры, координаты/камеры); 4 ручных сценария.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Принцип | Статус | Обоснование |
|---|---|---|
| I. Публичный контракт OneScript неприкосновенен | PASS | Все 25 доступных методов объявлены через `[ContextMethod]` с парами; пары и C-сигнатуры — в [contracts/public-api.md](./contracts/public-api.md). Исторические alias явно задокументированы: `GetMouseRay` (C API `GetScreenToWorldRay`), `IsShaderReady` (`IsShaderValid`), `IsRenderTextureReady` (`IsRenderTextureValid`); универсальный `SetShaderValue`/`SetShaderValueV` заменён типизированными `SetShaderValueFloat/Int/Vector2/Vector3/SetShaderValueVFloat` и `SetShaderValueMatrix`/`SetShaderValueTexture`. Существующие имена камер/режимов не переименованы. |
| II. Источник истины — установленный биндинг, сборка и `Raylibos.cs` | PASS | Сигнатуры и наличие сверены с `Raylib-cs.xml` 6.0.0, `Raylibos.cs` и нативной raylib 5.5 (`nm` подтверждает `GetScreenToWorldRay`, `IsShaderValid`, `IsRenderTextureValid`, `GetScreenToWorldRayEx`). `GetScreenToWorldRayEx` отсутствует в биндинге — не оборачивается, вынесен вне объёма. Fallback для старых имён биндинга реализован; версии пакетов не меняются. |
| III. Проверяемое изменение и честная приёмка | PASS (с оговоркой) | `oscript -check` шести скриптов пройден; `testCameraCoords.os` самопроверяющийся (round-trip 2D, проекция 3D, луч, матрицы), `testRenderTexture.os`/`testShaderMode.os` имеют встроенные проверки готовности, `testWaterShader.os` проверяет компиляцию GLSL и uniform. Визуальные G1/G2/G2a/C1 и запуск воды/2D-камеры требуют GUI/GPU и остаются открытыми в чеклисте; в миграции не выполнялись. `SetShaderValueMatrix`/`SetShaderValueTexture` не покрыты примерами — подтверждены кодом/контрактом, но не сценарием; это зафиксировано в Risks. |
| IV. Управление ресурсами и границы изменений | PASS | Шейдеры и render texture выгружаются один раз до `ЗакрытьОкно`; цветовая текстура render texture не выгружается отдельно; при невалидном ресурсе пример выбрасывает исключение до применения и не выгружает повторно. Сырые указатели наружу не возвращаются. `resources/shaders/water.*`, `dependency/` и исходники не изменяются. |
| V. Документация и статус — часть результата | PASS | `README.md` содержит разделы «Рендер в текстуру и режимы рисования», «Шейдеры» (с примером и водой), описания координат/луча/матриц и предупреждение о Y-flip и владении цветовым буфером. Статус `Implemented` согласован с кодом и галочками; `GetScreenToWorldRayEx` вынесен вне объёма. Полный перечень пар и алиасов — в контракте. Замечание о неполном перечне английских alias в README — общее для миграции, отмечено в Risks. |
| VI. Spec-Driven Development (NON-NEGOTIABLE) | PASS | Созданы `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md`; объём и вне-объёмные пункты зафиксированы; задачи с ID и галочками; миграция отражена в `specs/README.md`. |

Нарушений MUST-принципов, требующих раздела Complexity Tracking, нет.

## Project Structure

### Documentation (this feature)

```text
specs/004-screen-space-render-shaders/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/
    └── public-api.md
```

### Source Code (repository root)

```text
src/
├── raylibos/
│   ├── Raylibos.cs               # Публичные [ContextMethod], fallback-имена, преобразования
│   └── raylibos.csproj           # net6.0, OneScript 2.0.0-rc.8, Raylib-cs 6.0.0
├── testRenderTexture.os          # Рендер в текстуру, Y-flip, scissor/blend; 3 с
├── testShaderMode.os             # GLSL из строк, uniform всех типов; 3 с
├── testCameraCoords.os           # 2D/3D координаты, луч, матрицы; самопроверка
├── testWaterShader.os            # Файловый шейдер воды, один кадр из корня
├── waterDemo.os                  # Интерактивное демо воды (шейдер + клик)
└── test2dcamera.os               # Визуальная проверка 2D-камеры (C1)

resources/shaders/water.vs|fs     # GLSL-ассеты воды (не изменяются)
README.md                         # Render texture, шейдеры, координаты, примеры
specs/manual-checklist.md         # G1, G2, G2a, C1
dependency/                       # Нативные библиотеки raylib 5.5 (не изменяются)
```

**Structure Decision**: один проект — внешняя компонента OneScript в `src/raylibos/` с тематическими примерами в `src/test*.os`/`src/waterDemo.os` и документацией в `README.md`. Спецификация — в `specs/004-screen-space-render-shaders/`; отдельных research/data-model/quickstart артефактов при миграции не создавалось.

## Current Implementation State

Состояние сверено с `src/raylibos/Raylibos.cs`, шестью скриптами, `README.md`, XML `Raylib-cs` 6.0.0, `basic_api.md` и символами `dependency/MacOS/libraylib.5.5.0.dylib`.

- **Реализовано в коде (25 методов из 26 C-сигнатур карточки):**
  - экран ↔ мир, луч, матрицы (8 C-методов + 2 helper): `GetWorldToScreen`, `GetWorldToScreenEx`, `GetWorldToScreen2D`, `GetScreenToWorld2D`, `GetCameraMatrix`, `GetCameraMatrix2D`, `GetScreenToWorldRay` (через `ЛучИзЭкрана`/`GetMouseRay` с fallback), `ЛучПозиция`/`RayPosition`, `ЛучНаправление`/`RayDirection`;
  - режимы рендера (8): `BeginTextureMode`, `EndTextureMode`, `BeginShaderMode`, `EndShaderMode`, `BeginBlendMode`, `EndBlendMode`, `BeginScissorMode`, `EndScissorMode`;
  - шейдеры (9 C-методов, включая typed-варианты `SetShaderValue`/`SetShaderValueV`): `LoadShader`, `LoadShaderFromMemory`, `IsShaderValid` (через `ШейдерГотов`/`IsShaderReady` с fallback), `GetShaderLocation`, `GetShaderLocationAttrib`, `SetShaderValueFloat/Int/Vector2/Vector3`, `SetShaderValueVFloat`, `SetShaderValueMatrix`, `SetShaderValueTexture`, `UnloadShader`;
  - смежные render texture-методы (вне списка C-сигнатур карточки, реализованы совместно с 007): `LoadRenderTexture`, `IsRenderTextureReady` (с fallback на `IsRenderTextureValid`), `RenderTextureColor` (кастомный helper), `UnloadRenderTexture`.
- **Fallback-механика (подтверждена кодом):** статические флаги `_useNewRayName`, `_useNewShaderName`, `_useNewRenderTextureName`; при `EntryPointNotFoundException` вызываются нативные `GetScreenToWorldRay`, `IsShaderValid`, `IsRenderTextureValid` через `DllImport`. Аналогичные fallback есть для `IsImageValid`/`IsSoundValid` (вне 004).
- **Примеры:**
  - `src/testCameraCoords.os` (28 строк): 2D round-trip с допуском ±0.01, `МатрицаКамеры2D`, 3D-проекция, `МирНаЭкран3DEx`, `ЛучИзЭкрана` + `ЛучПозиция`/`ЛучНаправление`, `МатрицаКамеры3D`; проверяет `x` проекции 3D в диапазоне 239..241; закрывает окно.
  - `src/testRenderTexture.os` (38 строк): `ЗагрузитьТекстуруРендера(240,160)`, проверка готовности, рендер круга в текстуру, вывод через `НарисоватьТекстуруПро` с `НовыйПрямоугольник(0, 0, 240, -160)`, `НачатьОбрезку`/`НачатьРежимСмешивания(0)`, однократная выгрузка; 3 секунды.
  - `src/testShaderMode.os` (57 строк): GLSL из строк, `ШейдерГотов`, uniform Float/Int/Vector2/Vector3/массив float, проверка атрибута `vertexPosition`, `НачатьРежимШейдера`, `ВыгрузитьШейдер`; 3 секунды.
  - `src/testWaterShader.os` (32 строки): файловый шейдер `resources/shaders/water.vs|fs`, проверка готовности и uniform `uTime`/`uResolution`/`uMouse`/`uRipple`/`uRippleAge`, один кадр, выгрузка; запуск из корня.
  - `src/waterDemo.os` (интерактивное демо воды) и `src/test2dcamera.os` (2D-камера, визуальная проверка C1).
  - Синтаксис всех шести проверен `oscript -check` — OK (2026-12-17).
- **Не покрыто примерами:** `УстановитьМатрицуШейдера`, `УстановитьТекстуруШейдера`, `УстановитьЗначениеШейдераVector2/Vector3` — Vector2/Vector3 и массив float покрыты в `testShaderMode.os`; матрица и текстура — нет. `GetWorldToScreen` без `Ex` вызывается в `testCameraCoords.os`; `GetCameraMatrix`/`GetCameraMatrix2D` вызываются. `ЛучПозиция`/`ЛучНаправление` вызываются, но их значения не проверяются (и не могут быть прочитаны покомпонентно — см. ниже).
- **Документация:** `README.md` — «Рендер в текстуру и режимы рисования» (пример, Y-flip, владение цветовым буфером), «Шейдеры» (список методов, uniform, пример, демо воды), «2D Камера»/«3D Графика» (координаты, луч, матрицы), список примеров. Пункты G1/G2/G2a/C1 в чеклисте не отмечены.
- **Вне объёма:** `GetScreenToWorldRayEx` отсутствует в raylib-cs 6.0.0 (нативная 5.5 экспортирует). Не обёрнут, задача не создаётся.
- **Ограничение API (найдено при сверке):** для `Vector3` нет публичных геттеров компонентов (есть только `ВекторX`/`ВекторY` для `Vector2`). Поэтому `ЛучПозиция`/`ЛучНаправление` возвращают `Vector3`, пригодный только для передачи в методы, принимающие `Vector3`; покомпонентно прочитать его из OneScript нельзя. `src/testCameraCoords.os` лишь убеждается, что вызовы не падают. Это ограничение существующего API, не незавершённый метод; добавление геттеров — потенциальное расширение вне объёма.
- **Состояние сборки:** в `src/raylibos/bin/Debug/net6.0/` есть `raylibos.dll` (2026-12-17 01:43); полная сборка — интеграционная проверка корневого агента. Оконные/GPU-запуски в рамках миграции не выполнялись.
- **Расхождения со старой карточкой:** все заявленные методы на месте. Уточнения: (1) старый тезис «Все методы имеют русское имя и английский alias» верен с оговоркой: `GetScreenToWorldRay` доступен под историческим alias `GetMouseRay`, `IsShaderValid` — под `IsShaderReady`, `SetShaderValue`/`SetShaderValueV` — только как типизированные `SetShaderValue*`; (2) `GetScreenToWorldRayEx` отсутствует в биндинге, но присутствует в нативной 5.5; (3) `ЛучПозиция`/`ЛучНаправление` возвращают `Vector3` без средств чтения компонентов; (4) `IsShaderReady`/`IsRenderTextureReady` fallback подтверждён и в XML, и в коде.

## Technical Decisions & Constraints

### Маршалинг и типы

- **Камеры:** в C-сигнатурах `Camera` соответствует `Camera3D` raylib-cs, `Camera2D` — отдельному типу. Используются `IValueToCamera3D`/`IValueToCamera2D`; нельзя выводить тип из C-имени `Camera`. `GetWorldToScreen`/`Ex`, `GetCameraMatrix`, `GetScreenToWorldRay`/`GetMouseRay` принимают `Camera3D`; `GetWorldToScreen2D`/`GetScreenToWorld2D`/`GetCameraMatrix2D` — `Camera2D`.
- **RenderTexture2D:** передаётся через `IValueToRenderTexture2D`; `ЗагрузитьТекстуруРендера` возвращает объект `RenderTexture2D`; `ЦветоваяТекстураРендера` — кастомный helper, возвращающий `.Texture` (цветовой буфер). `IsRenderTextureReady` — проверка готовности с fallback. `UnloadRenderTexture` освобождает оба буфера.
- **Shader:** передаётся через `IValueToShader`; `LoadShader`/`LoadShaderFromMemory` возвращают объект `Shader`; `UnloadShader` освобождает GPU-программу.
- **`Vector2`:** `GetWorldToScreen*`, `GetScreenToWorld2D`, `GetMouseRay` (позиция), `GetGesture...` — результаты `Vector2` читаются через `ВекторX`/`ВекторY`.
- **`Vector3`:** `GetWorldToScreen`/`Ex` принимают `Vector3` от `НовыйВектор3`/`ЛучПозиция`/`ЛучНаправление`; публичных геттеров компонентов `Vector3` нет (см. Risks).
- **`Matrix`:** `GetCameraMatrix`/`GetCameraMatrix2D` возвращают `Matrix4x4`; `SetShaderValueMatrix` принимает `Matrix4x4` и передаёт в `SetShaderValueMatrix`; покомпонентного чтения матрицы из OneScript нет, но её можно передать в шейдер.
- **Массивы:** `SetShaderValueVFloat` принимает `Массив` чисел, преобразует в `float[]`, передаёт `SetShaderValueV(..., ShaderUniformDataType.Float, count)`; количество = длина массива.
- **Uniform-типы:** поддержаны `Float`, `Int`, `Vec2`, `Vec3`, `Float`-массив, `Matrix4x4`, `Texture2D`. Универсальный `const void *` не выставляется; другие типы (Vec4, uint, bool, иные массивы) не обёрнуты.
- **Blend/scissor:** `НачатьРежимСмешивания(mode)` принимает число и приводит к `(BlendMode)mode`; `0` = `BLEND_ALPHA`. `НачатьОбрезку(x, y, width, height)` — целые координаты. Значения не валидируются.

### Fallback-имена и версия raylib

- Биндинг `Raylib-cs` 6.0.0 ориентирован на raylib 5.0, а поставляемые нативные библиотеки — raylib 5.5, где часть символов переименована. В `Raylibos.cs` реализованы DllImport-объявления и fallback:
  - `ЛучИзЭкрана`/`GetMouseRay` → сначала `Raylib.GetMouseRay`; при `EntryPointNotFoundException` — нативный `GetScreenToWorldRay`; флаг `_useNewRayName`.
  - `ШейдерГотов`/`IsShaderReady` → сначала `Raylib.IsShaderReady`; при ошибке — нативный `IsShaderValid`; флаг `_useNewShaderName`.
  - `ТекстураРендераГотова`/`IsRenderTextureReady` → сначала `Raylib.IsRenderTextureReady`; при ошибке — нативный `IsRenderTextureValid`; флаг `_useNewRenderTextureName`.
  - Вне 004 аналогично устроены `IsImageReady`/`IsImageValid` и `IsSoundReady`/`IsSoundValid`.
- `nm -gU dependency/MacOS/libraylib.5.5.0.dylib` подтверждает символы `GetScreenToWorldRay`, `GetScreenToWorldRayEx`, `IsShaderValid`, `IsRenderTextureValid` и отсутствие старых `GetMouseRay`/`IsShaderReady`/`IsRenderTextureReady` (последние предоставляет биндинг, но не нативная 5.5).
- `GetScreenToWorldRayEx` отсутствует в биндинге, поэтому не оборачивается (принцип II). Нативный символ есть, но добавление нового DllImport-объявления — отдельное решение/объём, а не задача 004.
- Если в среде не окажется ни старого, ни нового символа, возникнет `EntryPointNotFoundException` — это ожидаемое поведение fallback.

### Владение и ошибки

- **Render texture:** цветовая текстура принадлежит render texture. Запрещено вызывать `ВыгрузитьТекстуру` для `ЦветоваяТекстураРендера`; освобождение — один раз `ВыгрузитьТекстуруРендера`. После выгрузки обе текстуры недействительны. В `src/testRenderTexture.os` это соблюдено (комментарий в коде).
- **Шейдер:** выгружается один раз после использования до `ЗакрытьОкно`. При неуспешной загрузке (`ШейдерГотов` = Ложь) пример `testShaderMode.os` выбрасывает исключение до применения и не вызывает `ВыгрузитьШейдер` (нет двойной выгрузки). Аналогично `testRenderTexture.os` проверяет готовность до использования.
- **Текстура в uniform:** `SetShaderValueTexture` не забирает владение `Texture2D`; текстуру нельзя выгружать, пока шейдер её использует.
- **Y-flip:** render texture перевёрнута по Y; при выводе через `НарисоватьТекстуруПро` используется отрицательная высота источника (`НовыйПрямоугольник(0, 0, 240, -160)`). В `testRenderTexture.os` рисуется симметричная окружность, поэтому визуально ориентацию не проверить (отмечено в G1).
- **Парность begin/end:** все четыре пары begin/end должны быть сбалансированы; обёртка не отслеживает вложенность. Исключение между begin/end может оставить режим активным.
- **Расположения:** `GetShaderLocation`/`GetShaderLocationAttrib` возвращают `-1` при отсутствии имени; установка по `-1` бесполезна. Для массива uniform используется имя `weights[0]` (так в `testShaderMode.os`).
- **Файлы:** `LoadShader` принимает пути; относительные пути разрешаются от рабочего каталога, поэтому `testWaterShader.os`/`waterDemo.os` запускаются из корня. `resources/shaders/water.*` не изменяются.
- **SMOKE-пример воды:** `testWaterShader.os` проверяет компиляцию GLSL и наличие uniform, рисует один кадр; `waterDemo.os` — интерактивное демо (клик по воде, рябь, изменение размера окна, Esc).

### Проверяемость и ограничения

- `oscript -check` проверяет только синтаксис; сборка — только компиляцию C#. Визуальная корректность шейдеров, render texture, Y-flip и 2D-камеры требует GUI/GPU и ручных пунктов G1/G2/G2a/C1.
- `testCameraCoords.os` — единственный полностью самопроверяющийся сценарий (числовые допуски); `testRenderTexture.os`/`testShaderMode.os` проверяют готовность ресурсов и завершаются по таймеру; `testWaterShader.os` проверяет компиляцию/расположения uniform.
- `Vector3` без геттеров: `ЛучПозиция`/`ЛучНаправление` нельзя проверить численно из OneScript; в `testCameraCoords.os` они только вызываются. Это ограничение существующего API; не выдаётся за проверенное значение.
- **Границы:** в рамках миграции не изменяются `src/`, `examples/`, `README.md`, `resources/`, `dependency/`, версии пакетов.

## Verification

Из корня репозитория:

```bash
# 1. Сборка компоненты (интеграционная проверка; ожидается exit code 0)
dotnet build src/raylibos/raylibos.csproj

# 2. Проверка синтаксиса примеров (выполнено 2026-12-17: все OK)
for script in src/testRenderTexture.os src/testShaderMode.os src/testCameraCoords.os \
              src/testWaterShader.os src/waterDemo.os src/test2dcamera.os; do
    oscript -check "$script" || exit 1
done

# 3. Запуски после сборки (нужен GUI/OpenGL; из корня репозитория)
oscript src/testCameraCoords.os   # самопроверка, закрывает окно сразу
oscript src/testRenderTexture.os  # ~3 с, закрывается сам
oscript src/testShaderMode.os     # ~3 с, закрывается сам
oscript src/testWaterShader.os    # один кадр, закрывается сам; нужны resources/shaders/water.*
oscript src/waterDemo.os          # интерактивно; G2a
oscript src/test2dcamera.os       # интерактивно; C1
```

Ожидаемые результаты:

- Сборка завершается без ошибок; `raylibos.dll` содержит все 25 доступных методов объёма и fallback-обёртки.
- `oscript -check` для шести скриптов — exit code 0 (только синтаксис).
- `testCameraCoords.os`: исключений нет; 2D round-trip в пределах ±0.01, 3D-проекция `x` в диапазоне 239..241; exit code 0.
- `testRenderTexture.os`: красная окружность на белом фоне в окне; сцена заполняет окно; нет чёрной/пустой текстуры и исключений; окно закрывается через ~3 с (полная визуальная оценка — G1, ориентация Y не проверяется).
- `testShaderMode.os`: красная окружность под шейдером, нет ошибок компиляции GLSL; окно закрывается через ~3 с (визуальная оценка — G2).
- `testWaterShader.os`: шейдер компилируется, uniform найдены, рисуется кадр, окно закрывается; нет сообщений `SHADER` об ошибках.
- `waterDemo.os` и `test2dcamera.os` проверяются вручную по G2a/C1; в миграции не запускались.

Дополнительные сверки (выполнены при миграции):

```bash
# Отсутствующий в биндинге метод не обёрнут; resources/shaders не менялись
grep -n 'GetScreenToWorldRayEx' src/raylibos/Raylibos.cs   # ожидается: пусто
git status --short resources/shaders/                      # ожидается: пусто
grep -RE 'tasks[/]' specs/004-screen-space-render-shaders/  # ожидается: только **Migrated From** в spec.md
```

## Out of Scope

- `GetScreenToWorldRayEx` — отсутствует в raylib-cs 6.0.0 (нативная 5.5 экспортирует); вне объёма до отдельного решения об обновлении зависимости. Задача не создаётся.
- Общий `SetShaderValue`/`SetShaderValueV` с `const void *`, а также типы uniform Vec4/uint/bool и массивы иных типов — не выставляются в OneScript; расширение — отдельный объём.
- Покомпонентное чтение `Vector3`/матриц из OneScript — существующее ограничение API; добавление геттеров не входит в 004.
- Новые шейдеры, изменение `resources/shaders/water.*` и `src/waterDemo.os` — вне миграции.
- Дополнительные примеры для `SetShaderValueMatrix`/`SetShaderValueTexture` — не создавались; при необходимости отдельная задача.
- VR/камера Pro/ручной кадр — направление [013-frame-camera-vr](../013-frame-camera-vr/spec.md).
- Текстуры, Image, Color — направления [006-image-cpu](../006-image-cpu/spec.md)/[007-texture-color](../007-texture-color/spec.md); render texture-хелперы реализованы совместно и описаны здесь как смежные.
- 2D-камера как самостоятельный объект (`НоваяКамера2D`, `НачатьРежим2D`, `ОбновитьКамеру2D`) — существовавшие ранее методы; в 004 входят только преобразования координат/матрицы 2D-камеры.
- Новые зависимости и изменение версий пакетов.

## Risks

- **Визуальная корректность не подтверждена:** G1/G2/G2a/C1 открыты; шейдеры зависят от GPU/драйвера и GLSL 330, render texture — от Y-flip и драйвера. `testRenderTexture.os` использует симметричную окружность и не проверяет ориентацию.
- **`Vector3` без геттеров:** значения `ЛучПозиция`/`ЛучНаправление` нельзя численно проверить из OneScript; пользователь может ожидать чтения координат по аналогии с `Vector2`. Ограничение зафиксировано в контракте и спецификации; при необходимости — отдельное расширение API.
- **`SetShaderValueMatrix`/`SetShaderValueTexture` без примера:** корректность передачи матрицы/текстуры подтверждена кодом и типами, но не сценарием; возможны ошибки жизненного цикла текстуры (выгрузка до окончания использования шейдером).
- **Fallback-имена зависят от нативной библиотеки:** на другой версии raylib (например, 5.0 или 6.x) набор символов может отличаться; fallback рассчитан на связку «биндинг 6.0.0 + нативная 5.5». При отсутствии обоих имён — `EntryPointNotFoundException`.
- **Двойная выгрузка:** цветовая текстура render texture не должна выгружаться отдельно; шейдер/текстура — один раз. Обёртка не защищает от повторной выгрузки; примеры соблюдают контракт.
- **Незакрытые режимы:** исключение между begin/end (например, в шейдере или scissor) оставит режим активным; обёртка не отслеживает вложенность.
- **`GetScreenToWorldRayEx`:** недоступен в биндинге, хотя нативно есть; нестандартный вьюпорт для луча нельзя задать. Отмечено в спецификации; при необходимости — обновление зависимости отдельным решением.
- **Документация:** README не перечисляет английские alias для всех методов; полный список — в контракте. Ограничение `Vector3` в README не описано.
- **Сборка:** полная сборка в рамках миграции не перезапускалась; имеется артефакт от 2026-12-17 01:43; финальная сборка — за корневым агентом.
