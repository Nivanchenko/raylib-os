# Public API Contract: Окно и мониторы (001-window-monitors)

**Спецификация**: [../spec.md](../spec.md)

**План**: [../plan.md](../plan.md)

**Статус**: Implemented

**Источник истины**: [`src/raylibos/Raylibos.cs`](../../../src/raylibos/Raylibos.cs), установленный пакет `Raylib-cs` 6.0.0 (`~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`) и поставляемая нативная raylib 5.5 (`dependency/`). `basic_api.md` — справочник C API и не является спецификацией сигнатур C#.

**Версия биндинга**: `Raylib-cs` 6.0.0; OneScript 2.0.0-rc.8; целевая платформа `net6.0`.

## C-сигнатуры (источник — карточка направления)

### Состояние окна

```c
bool IsWindowReady(void);
bool IsWindowFullscreen(void);
bool IsWindowHidden(void);
bool IsWindowMinimized(void);
bool IsWindowMaximized(void);
bool IsWindowFocused(void);
bool IsWindowResized(void);
bool IsWindowState(unsigned int flag);
void SetWindowState(unsigned int flags);
void ClearWindowState(unsigned int flags);
void ToggleFullscreen(void);
void ToggleBorderlessWindowed(void);
void MaximizeWindow(void);
void MinimizeWindow(void);
void RestoreWindow(void);
void SetWindowFocused(void);
```

### Заголовок, иконка, позиция, размеры

```c
void SetWindowTitle(const char *title);
void SetWindowIcon(Image image);
void SetWindowIcons(Image *images, int count);
void SetWindowPosition(int x, int y);
void SetWindowMonitor(int monitor);
void SetWindowMinSize(int width, int height);
void SetWindowMaxSize(int width, int height);
void SetWindowSize(int width, int height);
void SetWindowOpacity(float opacity);
Vector2 GetWindowPosition(void);
Vector2 GetWindowScaleDPI(void);
```

### Размеры экрана и мониторы

```c
int GetScreenWidth(void);
int GetScreenHeight(void);
int GetRenderWidth(void);
int GetRenderHeight(void);
int GetMonitorCount(void);
int GetCurrentMonitor(void);
Vector2 GetMonitorPosition(int monitor);
int GetMonitorWidth(int monitor);
int GetMonitorHeight(int monitor);
int GetMonitorPhysicalWidth(int monitor);
int GetMonitorPhysicalHeight(int monitor);
int GetMonitorRefreshRate(int monitor);
const char *GetMonitorName(int monitor);
```

### Буфер обмена и события

```c
void SetClipboardText(const char *text);
const char *GetClipboardText(void);
// GetClipboardImage есть в C API, но отсутствует в raylib-cs 6.0.0
void EnableEventWaiting(void);
void DisableEventWaiting(void);
```

## Контракт OneScript

Все методы ниже реализованы; пары «русское имя / английский alias» взяты из атрибутов `[ContextMethod]` в `src/raylibos/Raylibos.cs`. Планируемых методов в объёме нет.

### Состояние окна

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `IsWindowReady` | `ОкноГотово` | `IsWindowReady` | `()` → Булево |
| `IsWindowFullscreen` | `ОкноПолноэкранное` | `IsWindowFullscreen` | `()` → Булево |
| `IsWindowHidden` | `ОкноСкрыто` | `IsWindowHidden` | `()` → Булево |
| `IsWindowMinimized` | `ОкноСвёрнуто` | `IsWindowMinimized` | `()` → Булево |
| `IsWindowMaximized` | `ОкноРазвёрнуто` | `IsWindowMaximized` | `()` → Булево |
| `IsWindowFocused` | `ОкноВФокусе` | `IsWindowFocused` | `()` → Булево |
| `IsWindowResized` | `ОкноИзменилоРазмер` | `IsWindowResized` | `()` → Булево |
| `IsWindowState` | `ОкноИмеетФлаг` | `IsWindowState` | `(flag: Целое) → Булево` |
| `SetWindowState` | `УстановитьФлагиОкна` | `SetWindowState` | `(flags: Целое) → void` |
| `ClearWindowState` | `ОчиститьФлагиОкна` | `ClearWindowState` | `(flags: Целое) → void` |
| `ToggleFullscreen` | `ПереключитьПолноэкранныйРежим` | `ToggleFullscreen` | `() → void` |
| `ToggleBorderlessWindowed` | `ПереключитьРежимБезРамки` | `ToggleBorderlessWindowed` | `() → void` |
| `MaximizeWindow` | `РазвернутьОкно` | `MaximizeWindow` | `() → void` |
| `MinimizeWindow` | `СвернутьОкно` | `MinimizeWindow` | `() → void` |
| `RestoreWindow` | `ВосстановитьОкно` | `RestoreWindow` | `() → void` |
| `SetWindowFocused` | `УстановитьФокусОкна` | `SetWindowFocused` | `() → void` |

Преобразования: флаги `int` → `(ConfigFlags)flags`; битовые коды соответствуют `FLAG_*` из raylib и перечислены в `README.md`.

### Заголовок, иконка, позиция, размеры

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `SetWindowTitle` | `УстановитьЗаголовокОкна` | `SetWindowTitle` | `(title: Строка) → void` |
| `SetWindowIcon` | `УстановитьИконкуОкна` | `SetWindowIcon` | `(image: Изображение) → void` |
| `SetWindowIcons` | `УстановитьИконкиОкна` | `SetWindowIcons` | `(images: Массив) → void`; элементы — `Изображение` |
| `SetWindowPosition` | `УстановитьПозициюОкна` | `SetWindowPosition` | `(x: Целое, y: Целое) → void` |
| `SetWindowMonitor` | `УстановитьМониторОкна` | `SetWindowMonitor` | `(monitor: Целое) → void` |
| `SetWindowMinSize` | `УстановитьМинимальныйРазмерОкна` | `SetWindowMinSize` | `(width: Целое, height: Целое) → void` |
| `SetWindowMaxSize` | `УстановитьМаксимальныйРазмерОкна` | `SetWindowMaxSize` | `(width: Целое, height: Целое) → void` |
| `SetWindowSize` | `УстановитьРазмерОкна` | `SetWindowSize` | `(width: Целое, height: Целое) → void` |
| `SetWindowOpacity` | `УстановитьПрозрачностьОкна` | `SetWindowOpacity` | `(opacity: Число) → void` |
| `GetWindowPosition` | `ПозицияОкна` | `GetWindowPosition` | `()` → `Vector2` (читать `ВекторX`/`ВекторY`) |
| `GetWindowScaleDPI` | `МасштабDPIОкна` | `GetWindowScaleDPI` | `()` → `Vector2` (читать `ВекторX`/`ВекторY`) |

### Размеры экрана и мониторы

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `GetScreenWidth` | `ШиринаЭкрана` | `GetScreenWidth` | `()` → Целое |
| `GetScreenHeight` | `ВысотаЭкрана` | `GetScreenHeight` | `()` → Целое |
| `GetRenderWidth` | `ШиринаРендера` | `GetRenderWidth` | `()` → Целое |
| `GetRenderHeight` | `ВысотаРендера` | `GetRenderHeight` | `()` → Целое |
| `GetMonitorCount` | `КоличествоМониторов` | `GetMonitorCount` | `()` → Целое |
| `GetCurrentMonitor` | `ТекущийМонитор` | `GetCurrentMonitor` | `()` → Целое |
| `GetMonitorPosition` | `ПозицияМонитора` | `GetMonitorPosition` | `(monitor: Целое) → Vector2` |
| `GetMonitorWidth` | `ШиринаМонитора` | `GetMonitorWidth` | `(monitor: Целое) → Целое` |
| `GetMonitorHeight` | `ВысотаМонитора` | `GetMonitorHeight` | `(monitor: Целое) → Целое` |
| `GetMonitorPhysicalWidth` | `ФизическаяШиринаМонитора` | `GetMonitorPhysicalWidth` | `(monitor: Целое) → Целое` |
| `GetMonitorPhysicalHeight` | `ФизическаяВысотаМонитора` | `GetMonitorPhysicalHeight` | `(monitor: Целое) → Целое` |
| `GetMonitorRefreshRate` | `ЧастотаОбновленияМонитора` | `GetMonitorRefreshRate` | `(monitor: Целое) → Целое` |
| `GetMonitorName` | `ИмяМонитора` | `GetMonitorName` | `(monitor: Целое) → Строка` |

### Буфер обмена и события

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `SetClipboardText` | `УстановитьТекстБуфераОбмена` | `SetClipboardText` | `(text: Строка) → void` |
| `GetClipboardText` | `ТекстБуфераОбмена` | `GetClipboardText` | `()` → Строка |
| `EnableEventWaiting` | `ВключитьОжиданиеСобытий` | `EnableEventWaiting` | `() → void` |
| `DisableEventWaiting` | `ОтключитьОжиданиеСобытий` | `DisableEventWaiting` | `() → void` |

## Преобразования аргументов и результата

- **Булево:** результаты `IsWindow*` возвращаются как `bool` → Булево OneScript.
- **Целые:** размеры, индексы и частоты — `int` → Целое OneScript; `unsigned int` C-сигнатур (флаги) в OneScript представляются целым числом и приводятся к `ConfigFlags`; диапазон допустимых битов не проверяется.
- **Числа:** `SetWindowOpacity(float)` принимает число OneScript (`decimal`), преобразуемое в `float`; диапазон 0.0–1.0 не валидируется.
- **Строки:** `SetWindowTitle` принимает строку OneScript; `GetClipboardText` и `GetMonitorName` возвращают управляемую строку, полученную через `GetClipboardText_`/`GetMonitorName_` биндинга. Сырые `const char *` наружу не отдаются.
- **`Vector2`:** возвращается объект, созданный `COMWrapperContext.Create(Vector2)`; компоненты читаются методами `ВекторX`/`ВекторY` (или передаётся в методы, принимающие `Vector2`).
- **`Image`:** передаётся объект `Изображение` (`ImageWrapper`), из которого берётся `Image`. Для `SetWindowIcons` ожидается массив OneScript с элементами `Изображение`; количество берётся из размера массива.

## Владение ресурсами и граничные случаи

- **Изображения иконок:** обёртка не создаёт, не копирует и не выгружает `Image`; после `SetWindowIcon`/`SetWindowIcons` изображение остаётся во владении вызывающего кода и освобождается через `ВыгрузитьИзображение`. Выгружать изображение до вызова или повторно нельзя. Пустой массив для `SetWindowIcons` передаёт `count = 0`; полагаться на это как на сброс иконки не следует.
- **Окно:** все методы вызываются после `ИнициализацияОкна` и до `ЗакрытьОкно`. Окно — глобальный ресурс raylib; отдельных вызовов освобождения для мониторов, буфера обмена или флагов нет.
- **`ОкноИзменилоРазмер`:** истинно только в кадре, следующем за изменением размера; не является накопительным флагом.
- **Индексы мониторов:** не валидируются; корректный диапазон — `0 .. КоличествоМониторов() - 1`. Для недопустимого индекса raylib может вернуть 0/пустую строку; обёртка это не исправляет. `ИмяМонитора` возвращает строку (возможно пустую).
- **`УстановитьМониторОкна`:** индекс вне диапазона не проверяется; поведение зависит от raylib/оконной системы.
- **`УстановитьПрозрачностьОкна`:** значения вне 0.0–1.0 передаются как есть; поведение зависит от ОС/оконного менеджера.
- **Фокус и режимы окна:** `УстановитьФокусОкна`, сворачивание, разворачивание и полноэкранный режим могут игнорироваться оконным менеджером; это среда, а не ошибка маршалинга.
- **`ОкноИмеетФлаг`/`УстановитьФлагиОкна`/`ОчиститьФлагиОкна`:** принимают числовые коды; неизвестные биты не отклоняются. `FLAG_WINDOW_RESIZABLE = 4` и другие значения — в `README.md`.
- **Буфер обмена:** `ТекстБуфераОбмена` может вернуть пустую/неопределённую строку, если буфер недоступен (headless/удалённая среда); исключение не гарантируется. Запись и чтение — платформенно-зависимые операции.
- **Ожидание событий:** `ВключитьОжиданиеСобытий`/`ОтключитьОжиданиеСобытий` меняют поведение `ЗакончитьОтрисовку`; эффект проверяется только в реальном оконном запуске.

## Вне объёма

| C-метод | Русское имя / English alias | Причина |
|---|---|---|
| `Image GetClipboardImage(void);` | не назначались | Отсутствует в `Raylib-cs` 6.0.0 (хотя нативная raylib 5.5 экспортирует символ). Вне объёма до отдельного решения об обновлении зависимости. Задача реализации не создаётся. |
| `void *GetWindowHandle(void);` | не назначались (в биндинге `GetWindowHandle` есть) | Возвращает сырой нативный указатель; требуется отдельный контракт владения и сценарий интеграции. Отнесён к [013-frame-camera-vr](../../013-frame-camera-vr/spec.md), в 001 не входит. |

## Смежные существующие методы (вне списка карточки)

Эти методы уже существовали до направления и используются в примерах; их пары и поведение не изменялись:

| C-метод | Русское имя | English alias |
|---|---|---|
| `InitWindow` | `ИнициализацияОкна` | `InitWindow` |
| `WindowShouldClose` | `ОкноДолжноЗакрыться` | `WindowShouldClose` |
| `BeginDrawing` | `НачатьОтрисовку` | `BeginDrawing` |
| `EndDrawing` | `ЗакончитьОтрисовку` | `EndDrawing` |
| `CloseWindow` | `ЗакрытьОкно` | `CloseWindow` |
