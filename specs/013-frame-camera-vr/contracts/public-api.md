# Public API Contract: Ручной кадр, камера Pro и VR

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, таблице методов `Raylib-cs.dll` (monodis), экспортам `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0` и исходникам raylib 5.5 (`rcore.c`, `rcamera.h`); окончательная проверка — `dotnet build src/raylibos/raylibos.csproj` и запуск с графическим окружением.

**Состояние на 2026-12-17**: `Not Started` — ни один из методов направления в `Raylibos.cs` не реализован. Все методы и типы присутствуют в raylib-cs 6.0.0 и нативной raylib 5.5, но ручной кадр заблокирован нативной сборкой без `SUPPORT_CUSTOM_FRAME_CONTROL`; `GetWindowHandle` публикуется только при конкретном сценарии; VR требует оборудования/симулятора.

## Ключевое ограничение: ручной кадр и нативная сборка

- В `basic_api.md` и raylib 5.5 `SwapScreenBuffer`/`PollInputEvents` относятся к **custom frame control**: по умолчанию `EndDrawing()` сам делает `SwapScreenBuffer()` + тайминг кадра + `PollInputEvents()`; чтобы управлять кадром вручную, нативная библиотека должна быть собрана с `SUPPORT_CUSTOM_FRAME_CONTROL` (в `config.h`).
- Проверено по `dependency/MacOS/libraylib.dylib` и `dependency/Linux/libraylib.so.5.5.0`:
  - символы `SwapScreenBuffer` и `PollInputEvents` экспортируются (`SwapScreenBuffer` — обёртка над `glfwSwapBuffers`, `PollInputEvents` — реальный опрос);
  - `EndDrawing` поставляемой сборки вызывает `glfwSwapBuffers` и `PollInputEvents` и выполняет ожидание кадра, то есть сборка выполнена **без** `SUPPORT_CUSTOM_FRAME_CONTROL`;
  - runtime-флага переключения в биндинге нет.
- Следствие: одни обёртки `SwapScreenBuffer`/`PollInputEvents` не дают рабочего ручного режима на текущей сборке — вызов их вместе с `EndDrawing` приведёт к двойному обмену буферами и двойному опросу ввода. До отдельного решения о пересборке `dependency/` (изменение нативной библиотеки — вне объёма этого направления) методы не публикуются; при пересборке с флагом `EndDrawing` перестаёт обменивать буферы/опрашивать ввод, и ручной цикл становится возможным.

## C-сигнатуры (из старой карточки и `basic_api.md`)

Старая карточка перечисляет методы в тексте; ниже — их C-сигнатуры и соответствующие C#-формы raylib-cs 6.0.0.

### Ручное управление кадром

```c
void SwapScreenBuffer(void);      // обмен заднего и переднего буферов
void PollInputEvents(void);       // опрос всех событий ввода
// Требуется нативная сборка с SUPPORT_CUSTOM_FRAME_CONTROL; по умолчанию EndDrawing делает это сам
```

В raylib-cs 6.0.0: `void SwapScreenBuffer()`, `void PollInputEvents()`. В нативной raylib 5.5 символы есть, но режим на текущей сборке не активен (см. выше).

### Камера Pro

```c
void UpdateCameraPro(Camera *camera, Vector3 movement, Vector3 rotation, float zoom);
```

В старой карточке: `UpdateCameraPro(ref Camera3D, Vector3 movement, Vector3 rotation, float zoom)` — соответствует C#-перегрузке `UpdateCameraPro(ref Camera3D camera, Vector3 movement, Vector3 rotation, float zoom)`; есть также перегрузка с `Camera3D*`. Семантика raylib 5.5 (`rcamera.h`): `movement.x` — вперёд/назад, `movement.y` — вправо/влево, `movement.z` — вверх/вниз; `rotation.x` — рыскание (yaw), `rotation.y` — тангаж (pitch), `rotation.z` — крен (roll), углы в градусах; `zoom` — движение к цели. Ввод не опрашивается.

### Нативный дескриптор окна

```c
void *GetWindowHandle(void);
```

В raylib-cs 6.0.0: `void* GetWindowHandle()`; в нативной raylib 5.5 экспортируется. Возвращает платформенный дескриптор (`HWND` в Windows, `NSWindow*` в macOS, `Display*`/оконный идентификатор в Linux — в зависимости от платформы и бэкенда).

### VR-стереорендеринг

```c
typedef struct VrDeviceInfo {
    int hResolution;                // Horizontal resolution in pixels
    int vResolution;                // Vertical resolution in pixels
    float hScreenSize;              // Horizontal size in meters
    float vScreenSize;              // Vertical size in meters
    float vScreenCenter;            // Screen center in meters
    float eyeToScreenDistance;      // Distance between eye and display in meters
    float lensSeparationDistance;   // Lens separation distance in meters
    float interpupillaryDistance;   // IPD (distance between pupils) in meters
    float lensDistortionValues[4];  // Lens distortion constant parameters
    float chromaAbCorrection[4];    // Chromatic aberration correction parameters
} VrDeviceInfo;

VrStereoConfig LoadVrStereoConfig(VrDeviceInfo device);
void BeginVrStereoMode(VrStereoConfig config);
void EndVrStereoMode(void);
void UnloadVrStereoConfig(VrStereoConfig config);
```

В raylib-cs 6.0.0: `VrDeviceInfo` (поля `HResolution`, `VResolution`, `HScreenSize`, `VScreenSize`, `VScreenCenter`, `EyeToScreenDistance`, `LensSeparationDistance`, `InterpupillaryDistance`, `LensDistortionValues` — fixed-буфер `[4]`, `ChromaAbCorrection` — fixed-буфер `[4]`), `VrStereoConfig` (матрицы `Projection1/2`, `ViewOffset1/2` и векторы `LeftLensCenter`, `RightLensCenter`, `LeftScreenCenter`, `RightScreenCenter`, `Scale`, `ScaleIn`). Все четыре функции в биндинге и нативной raylib 5.5 присутствуют; конструктора `VrDeviceInfo` в биндинге нет.

Отсутствующих в raylib-cs 6.0.0 методов среди перечисленных в карточке нет; придумывать дополнительные API (runtime-флаг ручного кадра, VR-симулятор) запрещено.

## Контракт OneScript: смежные реализованные методы (не меняются)

Пары взяты из `[ContextMethod]` в `src/raylibos/Raylibos.cs`; их имена и поведение сохраняются.

| C-функция (English alias) | Русское имя | Строка `Raylibos.cs` | Примечание |
|---|---|---|---|
| `NewCamera3D` | `НоваяКамера3D` | 614–626 | создание камеры |
| `BeginMode3D` | `НачатьРежим3D` | 628–632 | режим 3D |
| `EndMode3D` | `ЗакончитьРежим3D` | 634–638 | завершение 3D |
| `GetWorldToScreen` | `МирНаЭкран3D` | 652–656 | проекция мировой точки; используется для проверки `UpdateCameraPro` |
| `GetMouseRay` | `ЛучИзЭкрана` | 664–681 | луч из экрана |
| `GetCameraMatrix` | `МатрицаКамеры3D` | 695–699 | матрица камеры |
| `UpdateCamera` | `ОбновитьКамеру` | 973–979 | обновление по режиму (`CameraMode`), опрашивает ввод; не путать с `UpdateCameraPro` |

`UpdateCameraPro` добавляется отдельным методом; `ОбновитьКамеру` не переименовывается и не меняет поведение.

## Контракт OneScript: планируемые методы

Русское имя **выбирается при реализации** по действующим правилам и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. Кандидаты ниже — предложения.

### Камера Pro (US1, обязательный первый шаг)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `UpdateCameraPro` | планируется (US1) | кандидат — `ОбновитьКамеруPro` (занято `ОбновитьКамеру`) | `(Camera3D camera, Vector3 movement, Vector3 rotation, float zoom)` → `Camera3D` (новое значение; вход не мутируется) |

### Ручной кадр (US2, заблокировано нативной сборкой)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `SwapScreenBuffer` | заблокировано до пересборки native с `SUPPORT_CUSTOM_FRAME_CONTROL` | кандидат — `ПоменятьБуферыЭкрана` | `()` → `void`; не вызывать вместе с `EndDrawing` |
| `PollInputEvents` | заблокировано тем же условием | кандидат — `ОпросСобытийВвода` | `()` → `void`; не вызывать вместе с `EndDrawing` |

### Нативный дескриптор окна (US3, только при сценарии)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `GetWindowHandle` | при конкретном сценарии интеграции; иначе не публикуется | кандидат — `ПолучитьДескрипторОкна` | `()` → число (`IntPtr.ToInt64()`); без владения, действительно только при живом окне |

### VR (US4, при оборудовании/сценарии)

| C-функция / helper (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `NewVrDeviceInfo` (вспомогательный конструктор, не C-функция) | планируется (US4) | кандидат — `НовыйVrDeviceInfo` | `(int HResolution, int VResolution, float HScreenSize, float VScreenSize, float VScreenCenter, float EyeToScreenDistance, float LensSeparationDistance, float InterpupillaryDistance, Массив lensDistortionValues[4], Массив chromaAbCorrection[4])` → `VrDeviceInfo`; точный набор параметров/значения по умолчанию фиксируются при реализации |
| `LoadVrStereoConfig` | планируется (US4) | кандидат — `ЗагрузитьКонфигурациюVR` | `(VrDeviceInfo device)` → `VrStereoConfig` |
| `BeginVrStereoMode` | планируется (US4) | кандидат — `НачатьРежимVR` | `(VrStereoConfig config)` → `void` |
| `EndVrStereoMode` | планируется (US4) | кандидат — `ЗакончитьРежимVR` | `()` → `void`; после каждого `BeginVrStereoMode` |
| `UnloadVrStereoConfig` | планируется (US4) | кандидат — `ВыгрузитьКонфигурациюVR` | `(VrStereoConfig config)` → `void`; ровно один раз после `EndVrStereoMode` и до `ЗакрытьОкно` |

## Преобразования аргументов и результата

- `Camera3D` принимается существующим `IValueToCamera3D` (`COMWrapperContext.MarshalIValue`, строки 1674–1677); `Vector3` — `IValueToVector3`; `zoom` — `IValueToFloat`. Возвращаемая камера — `COMWrapperContext.Create(camera)` (новое значение).
- `VrDeviceInfo`, `VrStereoConfig` — новые типы-структуры; для них добавляются `IValueToVrDeviceInfo`/`IValueToVrStereoConfig` (или контекст-обёртки) и возврат через `COMWrapperContext.Create`. Массивы коэффициентов передаются как `Массив` из 4 чисел (либо 4 отдельных аргумента — решение фиксируется при реализации) и копируются в fixed-буферы структуры.
- `GetWindowHandle`: `void*` преобразуется в `IntPtr.ToInt64()` → число OneScript; указатель-объект, `IntPtr`-обёртка и сырой адрес в виде строки не возвращаются.
- `SwapScreenBuffer`/`PollInputEvents`/`BeginVrStereoMode`/`EndVrStereoMode`/`UnloadVrStereoConfig` не имеют аргументов или принимают/возвращают `IValue`-структуры; результаты `void`.
- `UpdateCameraPro` не читает ввод и не зависит от `CameraMode`; `movement`/`rotation` — `Vector3` в единицах/градусах согласно `rcamera.h`.

## Владение ресурсами

- **`UpdateCameraPro`**: операция над значением камеры; нативных ресурсов не создаёт и не освобождает. Входная камера не мутируется; результат — новое значение.
- **Ручной кадр**: `SwapScreenBuffer`/`PollInputEvents` не создают ресурсов; меняют состояние окна/ввода. Требуют нативной сборки с `SUPPORT_CUSTOM_FRAME_CONTROL`; на текущей сборке не публикуются. `EndDrawing` и ручные вызовы не смешиваются.
- **`GetWindowHandle`**: дескриптор принадлежит платформе/окну raylib; OneScript не получает владения и не освобождает его. Действителен, пока окно живо; после `ЗакрытьОкно` не используется. Не является ресурсом raylib, который нужно выгружать.
- **VR**: `VrDeviceInfo` — значение без нативного владения; `VrStereoConfig` создаётся `LoadVrStereoConfig` и освобождается ровно один раз через `UnloadVrStereoConfig` после `EndVrStereoMode` и до `ЗакрытьОкно`. Не выгружать конфигурацию до выхода из режима и не выгружать дважды. Внутренние матрицы/указатели конфигурации не покидают обёртку.
- **Ошибки**: если оборудование/сборка не поддерживают сценарий, ресурсы не создаются; при отказе от сценария/оборудования методы не публикуются и задачи остаются открытыми.

## Граничные случаи

- **`UpdateCameraPro`**: нулевые `movement`/`rotation`/`zoom` не меняют камеру; входная переменная OneScript не мутируется до присваивания результата; семантика осей и знаков — по `rcamera.h` (см. выше); ввод не опрашивается (в отличие от `ОбновитьКамеру(camera, mode)`). Публичных геттеров полей `Camera3D` нет — проверка в примере через `МирНаЭкран3D` и визуально.
- **Ручной кадр**: `EndDrawing` в сборке с `SUPPORT_CUSTOM_FRAME_CONTROL` не обменивает буферы/не опрашивает ввод; в сборке без флага (текущая 5.5.0) — делает это сам. Смешивание `EndDrawing` с `SwapScreenBuffer`/`PollInputEvents` → двойной обмен/опрос. Runtime-флага нет. При ручном режиме тайминг кадра, `GetFrameTime`, `GetFPS`, `SetTargetFPS` могут вести себя иначе; пример управляет ожиданием явно.
- **`GetWindowHandle`**: возвращает указатель на платформенный объект, значение и тип зависят от ОС и бэкенда; после `ЗакрытьОкно` недействителен; освобождать нельзя; без сценария интеграции не публикуется. Ненулевое значение ожидается после `ИнициализацияОкна`; до инициализации/после закрытия не гарантируется.
- **VR**: `LoadVrStereoConfig` до `BeginVrStereoMode`; `EndVrStereoMode` после каждого `BeginVrStereoMode`; `UnloadVrStereoConfig` — ровно один раз после `EndVrStereoMode` и до `ЗакрытьОкно`. Некорректные параметры `VrDeviceInfo` (разрешение ≤ 0, массивы не из 4 элементов, отрицательные расстояния) не валидируются — результат определяется raylib; без VR-оборудования/симулятора стерео может не отображаться.
- **Окно**: `UpdateCameraPro` — математическая операция (может работать без окна, но пример использует окно); `SwapScreenBuffer`/`PollInputEvents`/`GetWindowHandle`/VR требуют инициализированного окна и графического окружения.
- **Отсутствие методов в биндинге**: для перечисленных методов отсутствующих нет; если в будущем версия биндинга изменится, отсутствующие методы будут вынесены вне объёма, а не заменены самодельным API.

## Вне объёма

- Ручной кадр как рабочий режим на текущей нативной raylib 5.5.0; пересборка/замена `dependency/` — отдельное решение (не входит в реализацию).
- `GetWindowHandle` без конкретного сценария платформенной интеграции.
- VR-стерео без оборудования/симулятора; программный VR-симулятор, эмуляция стерео.
- Новые геттеры `Camera3D`/`Matrix`/`VrStereoConfig`, конструктор `Ray`, runtime-флаг `SUPPORT_CUSTOM_FRAME_CONTROL`, API сверх raylib-cs 6.0.0.
- Изменение существующих `NewCamera3D`/`UpdateCamera`/`BeginMode3D`/`GetCameraMatrix` и примеров камеры/окна.
- Обновление raylib-cs/нативной raylib, изменение `dependency/` и `.csproj`.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная приёмка (У3 и новые сценарии).
- [001-window-monitors](../../001-window-monitors/spec.md), [004-screen-space-render-shaders](../../004-screen-space-render-shaders/spec.md), [009-3d-primitives](../../009-3d-primitives/spec.md) — смежные направления.
