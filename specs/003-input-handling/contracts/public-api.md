# Public API Contract: Ввод: клавиатура, мышь, геймпад, касания и жесты (003-input-handling)

**Спецификация**: [../spec.md](../spec.md)

**План**: [../plan.md](../plan.md)

**Статус**: Implemented

**Источник истины**: [`src/raylibos/Raylibos.cs`](../../../src/raylibos/Raylibos.cs), установленный пакет `Raylib-cs` 6.0.0 (`~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`), поставляемая нативная raylib 5.5 (`dependency/`), а для единиц жестов — также `basic_api.md` и анализ символа `GetGestureHoldDuration` в `libraylib.5.5.0.dylib`.

**Версия биндинга**: `Raylib-cs` 6.0.0; OneScript 2.0.0-rc.8; целевая платформа `net6.0`.

## C-сигнатуры (источник — карточка направления)

### Клавиатура

```c
bool IsKeyPressed(int key);        // один раз при нажатии
bool IsKeyPressedRepeat(int key);
bool IsKeyReleased(int key);       // один раз при отпускании
bool IsKeyUp(int key);
int GetKeyPressed(void);           // очередь кодов клавиш
int GetCharPressed(void);          // очередь unicode-символов
// GetKeyName отсутствует в raylib-cs 6.0.0
void SetExitKey(int key);
```

### Мышь

```c
bool IsMouseButtonDown(int button);
bool IsMouseButtonReleased(int button);
bool IsMouseButtonUp(int button);
int GetMouseX(void);
int GetMouseY(void);
Vector2 GetMouseDelta(void);
void SetMousePosition(int x, int y);
void SetMouseOffset(int offsetX, int offsetY);
void SetMouseScale(float scaleX, float scaleY);
Vector2 GetMouseWheelMoveV(void);
void SetMouseCursor(int cursor);
```

### Геймпад

```c
bool IsGamepadAvailable(int gamepad);
const char *GetGamepadName(int gamepad);
bool IsGamepadButtonPressed(int gamepad, int button);
bool IsGamepadButtonDown(int gamepad, int button);
bool IsGamepadButtonReleased(int gamepad, int button);
bool IsGamepadButtonUp(int gamepad, int button);
int GetGamepadButtonPressed(void);
int GetGamepadAxisCount(int gamepad);
float GetGamepadAxisMovement(int gamepad, int axis);
int SetGamepadMappings(const char *mappings);
// SetGamepadVibration отсутствует в raylib-cs 6.0.0
```

### Касания

```c
int GetTouchX(void);
int GetTouchY(void);
Vector2 GetTouchPosition(int index);
int GetTouchPointId(int index);
int GetTouchPointCount(void);
```

### Жесты (module rgestures)

```c
void SetGesturesEnabled(unsigned int flags);
bool IsGestureDetected(unsigned int gesture);
int GetGestureDetected(void);
float GetGestureHoldDuration(void);
Vector2 GetGestureDragVector(void);
float GetGestureDragAngle(void);
Vector2 GetGesturePinchVector(void);
float GetGesturePinchAngle(void);
```

## Контракт OneScript

Все 41 метод ниже реализованы; пары «русское имя / английский alias» взяты из `[ContextMethod]` в `src/raylibos/Raylibos.cs`. Планируемых методов в объёме нет.

### Клавиатура

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `IsKeyPressed` | `КлавишаНажатаОдин` | `IsKeyPressed` | `(key: Целое) → Булево` (один кадр нажатия) |
| `IsKeyPressedRepeat` | `КлавишаПовторноНажата` | `IsKeyPressedRepeat` | `(key: Целое) → Булево` (автоповтор) |
| `IsKeyReleased` | `КлавишаОтпущена` | `IsKeyReleased` | `(key: Целое) → Булево` (один кадр отпускания) |
| `IsKeyUp` | `КлавишаНеНажата` | `IsKeyUp` | `(key: Целое) → Булево` (клавиша не зажата) |
| `GetKeyPressed` | `ПолучитьНажатуюКлавишу` | `GetKeyPressed` | `() → Целое` (код клавиши; 0 — очередь пуста) |
| `GetCharPressed` | `ПолучитьВведенныйСимвол` | `GetCharPressed` | `() → Целое` (Unicode-код; 0 — очередь пуста) |
| `SetExitKey` | `УстановитьКлавишуВыхода` | `SetExitKey` | `(key: Целое) → void` |

### Мышь

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `IsMouseButtonDown` | `КнопкаМышиЗажата` | `IsMouseButtonDown` | `(button: Целое) → Булево` |
| `IsMouseButtonReleased` | `КнопкаМышиОтпущена` | `IsMouseButtonReleased` | `(button: Целое) → Булево` |
| `IsMouseButtonUp` | `КнопкаМышиНеНажата` | `IsMouseButtonUp` | `(button: Целое) → Булево` |
| `GetMouseX` | `МышьX` | `GetMouseX` | `() → Целое` |
| `GetMouseY` | `МышьY` | `GetMouseY` | `() → Целое` |
| `GetMouseDelta` | `СмещениеМыши` | `GetMouseDelta` | `() → Vector2` (смещение за кадр) |
| `SetMousePosition` | `УстановитьПозициюМыши` | `SetMousePosition` | `(x: Целое, y: Целое) → void` |
| `SetMouseOffset` | `УстановитьСмещениеМыши` | `SetMouseOffset` | `(offsetX: Целое, offsetY: Целое) → void` |
| `SetMouseScale` | `УстановитьМасштабМыши` | `SetMouseScale` | `(scaleX: Число, scaleY: Число) → void` |
| `GetMouseWheelMoveV` | `КолесоМышиВектор` | `GetMouseWheelMoveV` | `() → Vector2` |
| `SetMouseCursor` | `УстановитьКурсорМыши` | `SetMouseCursor` | `(cursor: Целое) → void` |

### Геймпад

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `IsGamepadAvailable` | `ГеймпадДоступен` | `IsGamepadAvailable` | `(gamepad: Целое) → Булево` |
| `GetGamepadName` | `ИмяГеймпада` | `GetGamepadName` | `(gamepad: Целое) → Строка` |
| `IsGamepadButtonPressed` | `КнопкаГеймпадаНажата` | `IsGamepadButtonPressed` | `(gamepad: Целое, button: Целое) → Булево` |
| `IsGamepadButtonDown` | `КнопкаГеймпадаЗажата` | `IsGamepadButtonDown` | `(gamepad: Целое, button: Целое) → Булево` |
| `IsGamepadButtonReleased` | `КнопкаГеймпадаОтпущена` | `IsGamepadButtonReleased` | `(gamepad: Целое, button: Целое) → Булево` |
| `IsGamepadButtonUp` | `КнопкаГеймпадаНеНажата` | `IsGamepadButtonUp` | `(gamepad: Целое, button: Целое) → Булево` |
| `GetGamepadButtonPressed` | `ПоследняяКнопкаГеймпада` | `GetGamepadButtonPressed` | `() → Целое` |
| `GetGamepadAxisCount` | `КоличествоОсейГеймпада` | `GetGamepadAxisCount` | `(gamepad: Целое) → Целое` |
| `GetGamepadAxisMovement` | `ОсьГеймпада` | `GetGamepadAxisMovement` | `(gamepad: Целое, axis: Целое) → Число` |
| `SetGamepadMappings` | `УстановитьРаскладкуГеймпада` | `SetGamepadMappings` | `(mappings: Строка) → Целое` |

### Касания

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `GetTouchX` | `КасаниеX` | `GetTouchX` | `() → Целое` |
| `GetTouchY` | `КасаниеY` | `GetTouchY` | `() → Целое` |
| `GetTouchPosition` | `ПозицияКасания` | `GetTouchPosition` | `(index: Целое) → Vector2` |
| `GetTouchPointId` | `ИдентификаторКасания` | `GetTouchPointId` | `(index: Целое) → Целое` |
| `GetTouchPointCount` | `КоличествоКасаний` | `GetTouchPointCount` | `() → Целое` |

### Жесты

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `SetGesturesEnabled` | `УстановитьДоступныеЖесты` | `SetGesturesEnabled` | `(flags: Целое) → void` |
| `IsGestureDetected` | `ЖестОбнаружен` | `IsGestureDetected` | `(gesture: Целое) → Булево` |
| `GetGestureDetected` | `ПоследнийЖест` | `GetGestureDetected` | `() → Целое` |
| `GetGestureHoldDuration` | `ВремяУдержанияЖеста` | `GetGestureHoldDuration` | `() → Число` (**секунды**, см. ниже) |
| `GetGestureDragVector` | `ВекторПеретаскиванияЖеста` | `GetGestureDragVector` | `() → Vector2` |
| `GetGestureDragAngle` | `УголПеретаскиванияЖеста` | `GetGestureDragAngle` | `() → Число` (градусы) |
| `GetGesturePinchVector` | `ВекторМасштабированияЖеста` | `GetGesturePinchVector` | `() → Vector2` |
| `GetGesturePinchAngle` | `УголМасштабированияЖеста` | `GetGesturePinchAngle` | `() → Число` (градусы) |

## Преобразования аргументов и результата

- **Булево:** `bool` → Булево OneScript.
- **Целые:** коды клавиш/кнопок/осей/жестов, координаты и количество — `int` → Целое; `unsigned int` флагов жестов в OneScript передаётся целым числом и приводится к `Gesture`.
- **Числа:** `float` (оси геймпада, длительность и углы жестов) → `decimal` (Число OneScript). `SetMouseScale` принимает числа и приводит к `float`.
- **Строки:** `GetGamepadName` возвращает управляемую строку через `GetGamepadName_`; `SetGamepadMappings` принимает строку SDL_GameControllerDB. Сырые `const char *` наружу не отдаются.
- **`Vector2`:** `СмещениеМыши`, `КолесоМышиВектор`, `ПозицияКасания`, `ВекторПеретаскиванияЖеста`, `ВекторМасштабированияЖеста` возвращают объект `COMWrapperContext.Create(Vector2)`; компоненты читаются через `ВекторX`/`ВекторY`.
- **Коды перечислений:** `KeyboardKey`, `MouseButton`, `GamepadButton`, `GamepadAxis`, `MouseCursor`, `Gesture` принимаются числами и приводятся к типу raylib-cs; отдельные перечисления OneScript не создаются.

## Единицы жестов и коды (важно)

- **`ВремяУдержанияЖеста` / `GetGestureHoldDuration` возвращает секунды.** В поставляемой нативной raylib 5.5 (`dependency/MacOS/libraylib.5.5.0.dylib`, x86_64 и arm64) функция вычисляет `glfwGetTime() - gestureStartTime` и возвращает `float` без умножения на 1000; время старта удержания сохраняется как `glfwGetTime()`; порог распознавания удержания — 0.3 с. `basic_api.md` также указывает «in seconds».
  - Исторически в `README.md` («время в миллисекундах»), XML-документации `Raylib-cs` 6.0.0 (summary «in milliseconds») и старой карточке указывались миллисекунды — это было **устаревшее/ошибочное** описание. Обёртка передаёт значение как есть; фактически это секунды. В ходе миграции 2026-12-17 `README.md` исправлен — теперь там секунды; XML-документация биндинга остаётся внешней и по-прежнему ошибочно указывает миллисекунды. Историческое расхождение зафиксировано в [../plan.md](../plan.md).
  - Значение ненулевое только пока активен жест `HOLD`; в остальное время возвращается 0.
- **Углы жестов** (`УголПеретаскиванияЖеста`, `УголМасштабированияЖеста`) возвращаются в **градусах** (в нативной raylib 5.5 — `atan2f * 180/π`, диапазон 0–360).
- **Коды `Gesture`:** `TAP = 1`, `DOUBLETAP = 2`, `HOLD = 4`, `DRAG = 8`, `SWIPE_RIGHT = 16`, `SWIPE_LEFT = 32`, `SWIPE_UP = 64`, `SWIPE_DOWN = 128`, `PINCH_IN = 256`, `PINCH_OUT = 512`. `УстановитьДоступныеЖесты(flags)` принимает битовую маску; `ЖестОбнаружен(gesture)` проверяет конкретный жест; `ПоследнийЖест()` возвращает код последнего обнаруженного жеста.

## Владение ресурсами и граничные случаи

- **Окно:** все методы вызываются после `ИнициализацияОкна` и до `ЗакрытьОкно`; окно — глобальный ресурс raylib, освобождается `ЗакрытьОкно`. GPU-ресурсов и нативных ресурсов, требующих выгрузки из OneScript, у методов ввода нет.
- **`GetKeyPressed`/`GetCharPressed`:** один элемент очереди за вызов; 0 — очередь пуста. Для всех событий за кадр вызывайте в цикле до 0. Очереди раздельные. `0` также является `KEY_NULL`, поэтому цикл останавливается на 0.
- **`УстановитьКлавишуВыхода`:** по умолчанию ESC (256); после изменения `ОкноДолжноЗакрыться` реагирует на новую клавишу. Коды не валидируются.
- **`СмещениеМыши`:** смещение за кадр, не абсолютная позиция.
- **`УстановитьСмещениеМыши`/`УстановитьМасштабМыши`:** меняют отображение координат и смещения; пример `src/testInput.os` сбрасывает их в `(0, 0)` и `(1, 1)`.
- **`УстановитьПозициюМыши`:** может игнорироваться при захваченном курсоре и в некоторых оконных менеджерах.
- **`УстановитьКурсорМыши`:** меняет форму курсора, но не видимость и не захват. Видимость — `ПоказатьКурсор`/`СкрытьКурсор`; захват — `ВключитьКурсор`/`ОтключитьКурсор` (см. [002-timing-cursor-misc](../../002-timing-cursor-misc/contracts/public-api.md)).
- **Геймпад:** `ИмяГеймпада`, `КоличествоОсейГеймпада`, `ОсьГеймпада`, кнопки — только после `ГеймпадДоступен(index)`. Индекс не валидируется. При отсутствии устройства запросы могут вернуть пустую строку/0; поведение с физическим геймпадом проверяется вручную (У1).
- **Касания:** `ПозицияКасания(index)` и `ИдентификаторКасания(index)` — только при `КоличествоКасаний() > index`; `КасаниеX`/`КасаниеY` — координаты текущего касания. На настольных системах возможно эмуляция касаний мышью; реальные мультитач-жесты требуют устройства (У2).
- **`УстановитьРаскладкуГеймпада`:** строка передаётся в raylib (SDL_GameControllerDB); обёртка не хранит ссылку и не требует освобождения строки. Возвращается число загруженных раскладок.
- **`ВремяУдержанияЖеста`:** см. раздел «Единицы жестов» — секунды; `README.md` исправлен в ходе миграции 2026-12-17, XML-документация биндинга всё ещё ошибочно указывает миллисекунды; ненулевое только при активном HOLD.

## Вне объёма

| C-метод | Статус | Причина |
|---|---|---|
| `const char *GetKeyName(int key);` | Не обёрнут; задача не создаётся | Отсутствует в raylib-cs 6.0.0 и в поставляемой нативной raylib 5.5 (в `basic_api.md` — из более новой версии raylib). Вне объёма до отдельного решения об обновлении зависимости. |
| `void SetGamepadVibration(int gamepad, float leftMotor, float rightMotor, float duration);` | Не обёрнут; задача не создаётся | Отсутствует в raylib-cs 6.0.0 (нативная raylib 5.5 экспортирует `SetGamepadVibration`, но биндинг его не предоставляет). Вне объёма до отдельного решения об обновлении зависимости. |

## Смежные существующие методы (вне списка карточки)

Эти методы уже существовали до направления и используются в примерах/документации; их пары и поведение не изменялись:

| C-метод | Русское имя | English alias | Назначение |
|---|---|---|---|
| `IsKeyDown` | `КлавишаНажата` | `IsKeyDown` | Удержание клавиши (историческое имя; не путать с `КлавишаНажатаОдин`) |
| `IsMouseButtonPressed` | `КнопкаМышиНажата` | `IsMouseButtonPressed` | Одно нажатие кнопки мыши |
| `GetMousePosition` | `ПозицияМыши` | `GetMousePosition` | Позиция мыши как `Vector2` |
| `GetMouseWheelMove` | `ПозицияКолесаМыши` | `GetMouseWheelMove` | Прокрутка колеса числом |
| `ShowCursor` | `ПоказатьКурсор` | `ShowCursor` | Показать курсор (видимость) |
| `HideCursor` | `СкрытьКурсор` | `HideCursor` | Скрыть курсор (видимость) |
| `IsCursorHidden` | `КурсорСкрыт` | `IsCursorHidden` | Проверка видимости курсора |
| `EnableCursor` | `ВключитьКурсор` | `EnableCursor` | Разблокировать/показать курсор (см. 002) |
| `DisableCursor` | `ОтключитьКурсор` | `DisableCursor` | Захватить/скрыть курсор (см. 002) |
| `IsCursorOnScreen` | `КурсорНаЭкране` | `IsCursorOnScreen` | Курсор в области окна (см. 002) |
