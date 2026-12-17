# Implementation Plan: Ручной кадр, камера Pro и VR

**Branch**: `013-frame-camera-vr` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/013-frame-camera-vr/spec.md` (файл [spec.md](./spec.md)).

## Summary

Добавить в публичный контекст `Рейлиб`/`Raylib` методы rcore/rcamera, которых ещё нет в `src/raylibos/Raylibos.cs`: `UpdateCameraPro` (первый шаг), ручное управление кадром (`SwapScreenBuffer`/`PollInputEvents`), `GetWindowHandle` и VR-стереорендеринг (`VrDeviceInfo`, `LoadVrStereoConfig`, `BeginVrStereoMode`, `EndVrStereoMode`, `UnloadVrStereoConfig`). Все методы присутствуют в raylib-cs 6.0.0 и экспортируются нативной raylib 5.5. Ключевое ограничение: поставляемая нативная raylib 5.5.0 собрана без `SUPPORT_CUSTOM_FRAME_CONTROL` — её `EndDrawing` сам выполняет обмен буферами и опрос ввода, поэтому ручной кадр заблокирован до отдельного решения о пересборке `dependency/`. `GetWindowHandle` публикуется только при конкретном сценарии интеграции; VR требует оборудования/симулятора.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A; новые ассеты не требуются.

**Testing**: автоматического тестового фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check`; `src/testCameraPro.os` (логические проверки + авто-закрытие); `src/testFrameControl.os` (только на сборке с `SUPPORT_CUSTOM_FRAME_CONTROL`); `src/testWindowHandle.os` (при сценарии); `src/testVrStereo.os` (при VR-оборудовании/симуляторе); ручная приёмка — `specs/manual-checklist.md` (У3 и новые пункты).

**Target Platform**: настольные ОС (Windows/Linux/macOS) с OpenGL и графическим окружением; ручной кадр — только нативная сборка с `SUPPORT_CUSTOM_FRAME_CONTROL`; VR — совместимое устройство/симулятор; `GetWindowHandle` платформенно-специфичен.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; `UpdateCameraPro` — один вызов rcamera; стек VR/кадра — штатные вызовы raylib.

**Constraints**: не придумывать API сверх raylib-cs 6.0.0; сырые указатели не возвращать; `dependency/`, версии пакетов и `.csproj` не менять; ручной кадр не публиковать как рабочий на текущей нативной сборке; ручные/VR-пункты не отмечать без реального запуска.

**Scale/Scope**: 8 методов и 1 вспомогательный конструктор в `src/raylibos/Raylibos.cs` (часть — после отдельных решений); 1 обязательный пример (`src/testCameraPro.os`) и до 3 условных (`src/testFrameControl.os`, `src/testWindowHandle.os`, `src/testVrStereo.os`); разделы `README.md`; контракт `contracts/public-api.md`; `specs/manual-checklist.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Существующие пары камеры/окна (`НоваяКамера3D`/`NewCamera3D`, `ОбновитьКамеру`/`UpdateCamera`, `НачатьРежим3D`/`BeginMode3D`, `МатрицаКамеры3D`/`GetCameraMatrix` и др.) не переименовываются. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английский alias равен имени raylib-cs 6.0.0, русское имя выбирается при реализации и проверяется на занятость (`ОбновитьКамеру` уже занято — кандидат `ОбновитьКамеруPro`).
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Все методы и типы сверены по raylib-cs 6.0.0 (XML и таблица методов `Raylib-cs.dll`) и нативной raylib 5.5 (экспорты `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0`, исходники raylib 5.5): `UpdateCameraPro`, `SwapScreenBuffer`, `PollInputEvents`, `GetWindowHandle`, `LoadVrStereoConfig`, `BeginVrStereoMode`, `EndVrStereoMode`, `UnloadVrStereoConfig`, типы `VrDeviceInfo`/`VrStereoConfig` есть. Отдельно проверено, что поставляемая нативная сборка не поддерживает `SUPPORT_CUSTOM_FRAME_CONTROL`; это зафиксировано как блокер, а не как повод придумать runtime-флаг.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. `UpdateCameraPro` проверяется в обычном окне (проекция контрольной точки + визуально); ручной кадр и VR не выдаются за рабочие без подходящей нативной сборки/оборудования; ручные пункты У3 остаются открытыми до реальной проверки.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. `VrStereoConfig` выгружается ровно один раз после `EndVrStereoMode` и до `ЗакрытьОкно`; `GetWindowHandle` не передаёт владение и не освобождается; сырые указатели не возвращаются; `dependency/` не изменяется — пересборка нативной библиотеки только по отдельному решению.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён, семантикой векторов и ограничениями; `Status` и галочки отражают фактическое состояние (Not Started до реализации); расхождения старой карточки зафиксированы ниже.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md` и `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками, отметкой `[x]` и обновлением статуса.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/013-frame-camera-vr/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки камеры/кадра/VR и конструктор VrDeviceInfo
src/testCameraPro.os              # новый (обязательный): UpdateCameraPro, скриптовое движение камеры
src/testFrameControl.os           # условный: ручной кадр (только сборка с SUPPORT_CUSTOM_FRAME_CONTROL)
src/testWindowHandle.os           # условный: нативный дескриптор окна (при сценарии интеграции)
src/testVrStereo.os               # условный: VR-стерео (при оборудовании/симуляторе)
src/testCameraCoords.os           # существующий: преобразования камеры (не ломать)
src/testModelTexture.os           # существующий: камера/модель (не ломать)
src/testWindowState.os            # существующий: окно и полноэкранный режим (не ломать)
README.md                         # разделы о камере, кадре, дескрипторе окна, VR; «Тестовые файлы»
specs/manual-checklist.md         # ручная приёмка У3 и новые сценарии
```

**Structure Decision**: одиночный проект-библиотека. Все публичные методы — в существующем классе `Raylibos` (`src/raylibos/Raylibos.cs`); примеры — в `src/test*.os`; документация — в `README.md`; ручная приёмка — в `specs/manual-checklist.md`; контракт — в каталоге спецификации.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 614–705, 973–979), `src/test*.os`, `README.md`, `specs/manual-checklist.md` (У3) и raylib-cs 6.0.0 / нативной raylib 5.5.

**Уже реализовано (смежное, не меняется):**

- `НоваяКамера3D`/`NewCamera3D` (`Raylibos.cs:614-626`), `НачатьРежим3D`/`EndMode3D` (`628-638`), `МирНаЭкран3D`/`GetWorldToScreen` и Ex, `ЛучИзЭкрана`/`GetMouseRay`, `МатрицаКамеры3D`/`GetCameraMatrix` (`640-705`), `ОбновитьКамеру`/`UpdateCamera` (`973-979`).
- Существующие примеры камеры/окна: `src/testCameraCoords.os`, `src/testModelTexture.os`, `src/test2dcamera.os`, `src/testWindowState.os`.
- `README.md` описывает `НоваяКамера3D`, `ОбновитьКамеру`, `МатрицаКамеры3D` и преобразования координат; `specs/manual-checklist.md` (У3) прямо указывает: «демо и обёрток ещё нет; это будущее направление 013, сейчас запускать нечего».

**Открыто:** `UpdateCameraPro`; `SwapScreenBuffer`/`PollInputEvents`; `GetWindowHandle`; `VrDeviceInfo`/`LoadVrStereoConfig`/`BeginVrStereoMode`/`EndVrStereoMode`/`UnloadVrStereoConfig`; примеры; документация.

**Расхождения старой карточки с фактическим состоянием (и результаты проверки):**

- **Ручной кадр.** Карточка предупреждает: «`SwapScreenBuffer`, `PollInputEvents` есть в raylib-cs 6.0.0… проверить поддержку в поставляемой нативной библиотеке и понять, как заменить `EndDrawing` без двойного обмена буферами». Проверено: символы `SwapScreenBuffer` и `PollInputEvents` экспортируются в `dependency/MacOS/libraylib.dylib` и `dependency/Linux/libraylib.so.5.5.0`; дизассемблирование `EndDrawing` в macOS-сборке показало, что она **сама** вызывает `glfwSwapBuffers`, `PollInputEvents` и ожидание кадра (то есть собрана без `SUPPORT_CUSTOM_FRAME_CONTROL`); Linux-сборка имеет те же экспорты; Windows-библиотеки (`dependency/Windows_mingw/raylib.dll`, `dependency/Windows_msvc16/raylib.dll`) экспортируют те же символы, но поведение `EndDrawing` на Windows запуском/дизассемблированием не проверялось; в исходниках raylib 5.5 обмен/опрос в `EndDrawing` исключаются только при сборке с `SUPPORT_CUSTOM_FRAME_CONTROL`, а `SwapScreenBuffer`/`PollInputEvents` — обёртки платформенных функций. Следовательно, проверенная macOS-сборка нативной 5.5.0 собрана **без** `SUPPORT_CUSTOM_FRAME_CONTROL` (для Windows/Linux перед ручным кадром это нужно подтвердить дизассемблированием/сборкой): одни обёртки не дают ручного режима (двойной обмен/опрос), runtime-флага в биндинге нет. Ручной кадр вне объёма до отдельного решения о пересборке `dependency/`; в отличие от предположения карточки, это не только вопрос обёртки.
- **`GetWindowHandle`.** Есть в raylib-cs 6.0.0 (`void* GetWindowHandle()`) и нативной 5.5; в `Raylibos.cs` отсутствует. Карточка требует не отдавать сырую память без сценария и правил жизни — подтверждено, план учитывает это.
- **VR.** Карточка утверждает, что `LoadVrStereoConfig(VrDeviceInfo)`, `BeginVrStereoMode`, `EndVrStereoMode`, `UnloadVrStereoConfig` есть в биндинге — подтверждено. `VrDeviceInfo` и `VrStereoConfig` — структуры; `VrDeviceInfo` содержит `HResolution`, `VResolution`, `HScreenSize`, `VScreenSize`, `VScreenCenter`, `EyeToScreenDistance`, `LensSeparationDistance`, `InterpupillaryDistance`, `LensDistortionValues[4]`, `ChromaAbCorrection[4]`; `VrStereoConfig` — матрицы и векторы. Конструктора `VrDeviceInfo` в биндинге нет — нужен вспомогательный конструктор.
- **`UpdateCameraPro`.** Есть в биндинге в двух формах (`Camera3D&` и `Camera3D*`); карточка упоминает `ref Camera3D` — соответствует. Метод не опрашивает ввод и меняет камеру по переданным векторам (проверено по `rcamera.h` raylib 5.5); это не описано в карточке подробно — фиксируется в контракте.
- **Примеры.** `src/testCameraPro.os`, `src/testFrameControl.os`, `src/testVrStereo.os`, `src/testWindowHandle.os` отсутствуют; `specs/manual-checklist.md` У3 ожидает будущее направление.
- **Обязательные методы.** Все перечисленные в карточке методы присутствуют в raylib-cs 6.0.0; отсутствующих в биндинге методов для этого направления нет. Придумывать дополнительные API (runtime-флаг ручного кадра, VR-симулятор) нельзя.

## Technical Decisions & Constraints

1. **`UpdateCameraPro`.** Вызвать `Raylib.UpdateCameraPro(ref camera, movement, rotation, zoom)`, где `camera` — локальная копия из `IValueToCamera3D`; вернуть `COMWrapperContext.Create(camera)` (новое значение). Не мутировать входной `IValue` и не полагаться на изменение OneScript-переменной. Семантика (raylib 5.5): `movement.x` — вперёд/назад, `movement.y` — вправо/влево, `movement.z` — вверх/вниз; `rotation.x` — рыскание, `rotation.y` — тангаж, `rotation.z` — крен (градусы); `zoom` — движение к цели. Метод не опрашивает клавиатуру/мышь и не зависит от `CameraMode`.
2. **Проверка `UpdateCameraPro` без новых геттеров.** Публичных геттеров полей `Camera3D` в `Raylibos.cs` нет; чтобы не вводить API вне карточки, в примере сравнивать проекцию фиксированной мировой точки через `МирНаЭкран3D`/`GetWorldToScreen` до и после вызова (`Vector2X`/`Vector2Y` или `ВекторX`/`ВекторY`): при ненулевом движении/повороте проекция меняется, при нулевых аргументах остаётся прежней (с допуском). Дополнительно — визуальное демо. Если для отладки понадобятся геттеры `Camera3D`, это отдельное расширение контракта, а не часть минимального шага.
3. **Ручной кадр — блокер нативной сборки.** `SwapScreenBuffer`/`PollInputEvents` не публиковать как рабочий режим до отдельного решения о пересборке нативной raylib с `SUPPORT_CUSTOM_FRAME_CONTROL` (изменение `dependency/` запрещено в чужих задачах; обновление/пересборка — отдельное решение). В сборке с флагом `EndDrawing` не обменивает буферы и не опрашивает ввод; в сборке без флага (текущая) он делает это сам. Смешивать `EndDrawing` с ручными `SwapScreenBuffer`/`PollInputEvents` нельзя. При ручном режиме тайминг кадра/`GetFPS`/`SetTargetFPS` могут вести себя иначе — пример должен явно управлять ожиданием (`WaitTime`) и не обещать автоматический FPS. Задачи US2 остаются открытыми и зависят от решения T009.
4. **`GetWindowHandle`.** Публиковать только при конкретном сценарии платформенной интеграции. Возвращать числовое значение (`IntPtr.ToInt64()`) нативного дескриптора (`HWND`/`NSWindow*`/`Display*` в зависимости от ОС), а не указатель-объект; владение не передаётся, освобождать дескриптор нельзя; действителен только пока окно живо; после `ЗакрытьОкно` не использовать; платформенная специфика документируется. Без сценария метод не публикуется.
5. **VR-конструктор `VrDeviceInfo`.** Добавить вспомогательный конструктор (не C-функция): принимает поля `HResolution`, `VResolution`, `HScreenSize`, `VScreenSize`, `VScreenCenter`, `EyeToScreenDistance`, `LensSeparationDistance`, `InterpupillaryDistance`, массивы `LensDistortionValues[4]` и `ChromaAbCorrection[4]`; для массивов использовать `Массив` из 4 чисел (или 4 отдельных аргумента — решение фиксируется при реализации; в контракте указан предпочтительный вариант). Возвращать `VrDeviceInfo` как `IValue` через `COMWrapperContext.Create`. Обёртки `LoadVrStereoConfig`, `BeginVrStereoMode`, `EndVrStereoMode`, `UnloadVrStereoConfig` принимают/возвращают `IValue`; конфигурация — значение, владение нативными матрицами не выходит в OneScript.
6. **Порядок VR и ресурсы.** `LoadVrStereoConfig` → `BeginVrStereoMode` → отрисовка → `EndVrStereoMode` → `UnloadVrStereoConfig` (ровно один раз) → `ЗакрытьОкно`. Не выгружать конфигурацию до `EndVrStereoMode` и не выгружать дважды; `EndVrStereoMode` — после каждого `BeginVrStereoMode`. Обёртка не валидирует параметры устройства и не эмулирует VR; без оборудования/симулятора пример не запускается.
7. **Типы и преобразования.** `IValueToCamera3D` уже есть (строки 1674–1677); `Vector3` и числа — существующими `IValueToVector3`/`IValueToFloat`. Для `VrDeviceInfo`/`VrStereoConfig` добавить `IValueToVrDeviceInfo`/`IValueToVrStereoConfig` (или контекст-обёртки) при реализации; `Matrix` для `UpdateCameraPro` не нужен. Сырые указатели не возвращаются.
8. **Имена.** Английские alias — имена raylib-cs 6.0.0; русские имена выбираются при реализации, проверяются на занятость. Кандидаты: `ОбновитьКамеруPro`/`UpdateCameraPro`, `ПоменятьБуферыЭкрана`/`SwapScreenBuffer`, `ОпросСобытийВвода`/`PollInputEvents`, `ПолучитьДескрипторОкна`/`GetWindowHandle`, `ЗагрузитьКонфигурациюVR`/`LoadVrStereoConfig`, `НачатьРежимVR`/`BeginVrStereoMode`, `ЗакончитьРежимVR`/`EndVrStereoMode`, `ВыгрузитьКонфигурациюVR`/`UnloadVrStereoConfig`, `НовыйVrDeviceInfo`/`NewVrDeviceInfo` (вспомогательный). Существующие имена не переименовываются.
9. **Новые API не выдумываются.** Runtime-флаг `SUPPORT_CUSTOM_FRAME_CONTROL`, программный VR-симулятор, геттеры `Camera3D`/`VrStereoConfig` в минимальный объём не входят. Если при реализации окажется, что метода нет в биндинге, задача не создаётся — метод фиксируется вне объёма.
10. **Приёмка.** `UpdateCameraPro` проверяется примером и визуально; ручной кадр — только на подходящей нативной сборке; `GetWindowHandle` — при сценарии; VR — при оборудовании/симуляторе. `oscript -check` и сборка не заменяют запуск и ручную проверку; У3 в `specs/manual-checklist.md` остаётся открытым до реального запуска.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testCameraPro.os
oscript -check src/testCameraCoords.os
oscript -check src/testModelTexture.os
oscript -check src/testWindowState.os
oscript src/testCameraPro.os
```

Ожидаемые результаты:

- `dotnet build` — код возврата 0.
- `oscript -check` — код возврата 0 для каждого скрипта; синтаксис проверен, вызовы и загрузка DLL не проверяются.
- `oscript src/testCameraPro.os` — окно открывается, скриптовое движение/поворот/зум меняют возвращённую камеру (проекция контрольной точки меняется), нулевые аргументы не меняют камеру, исходная переменная не мутируется, окно закрывается автоматически; визуальное движение камеры фиксируется по `specs/manual-checklist.md`.
- Условные примеры (`src/testFrameControl.os`, `src/testWindowHandle.os`, `src/testVrStereo.os`) запускаются только при выполнении своих предусловий (нативная сборка с `SUPPORT_CUSTOM_FRAME_CONTROL`, сценарий интеграции, VR-оборудование/симулятор); иначе задачи остаются открытыми и это явно указывается в отчёте.
- `oscript src/testCameraCoords.os`, `src/testModelTexture.os`, `src/testWindowState.os` — прежнее поведение сохранено.
- Ручные пункты отмечаются только после реального запуска; при отсутствии GUI/оборудования фиксируется «проверка не выполнялась».

## Out of Scope

- Ручной кадр как рабочий режим на текущей нативной raylib 5.5.0 (без `SUPPORT_CUSTOM_FRAME_CONTROL`); пересборка/замена `dependency/` — отдельное решение, не входит в реализацию.
- `GetWindowHandle` без конкретного сценария платформенной интеграции.
- VR-стерео без оборудования/симулятора; программный VR-симулятор не создаётся.
- Новые геттеры `Camera3D`/`Matrix`/`VrStereoConfig`, конструктор `Ray`, runtime-флаг ручного кадра и иные API сверх raylib-cs 6.0.0.
- Изменение существующих `NewCamera3D`/`UpdateCamera`/`BeginMode3D`/`GetCameraMatrix` и примеров камеры/окна; изменения в `src/raylibos/Raylibos.cs` вне перечисленных методов.
- Обновление raylib-cs/нативной raylib, изменение `dependency/` и `.csproj`.

## Risks

- **Блокер ручного кадра.** Нативная raylib 5.5.0 без `SUPPORT_CUSTOM_FRAME_CONTROL`; без отдельного решения о пересборке US2 останется нереализованной. Нельзя публиковать `SwapScreenBuffer`/`PollInputEvents` как «ручной кадр», не предупредив о двойном обмене/опросе.
- **Проверка камеры.** Без геттеров `Camera3D` логическая проверка опирается на проекцию контрольной точки; возможны допуски/платформенные отличия, поэтому визуальная приёмка обязательна.
- **Семантика осей.** Ошибка в трактовке `movement`/`rotation` (оси/знаки/градусы) даст неверное движение; контракт и тест должны явно фиксировать соответствие `rcamera.h`.
- **`GetWindowHandle`.** Платформенный дескриптор легко превратить в use-after-free после закрытия окна или попытаться освободить; контракт запрещает освобождение и использование после `ЗакрытьОкно`.
- **VR-оборудование.** Без устройства/симулятора невозможно подтвердить стереоэффект; выгрузка конфигурации и порядок Begin/End остаются непроверенными в реальном запуске.
- **Нативная сборка.** Пересборка `dependency/` может повлиять на остальные направления; решение должно быть отдельным и проверенным на всех примерах.
