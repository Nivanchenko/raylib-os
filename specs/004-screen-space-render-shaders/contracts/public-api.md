# Public API Contract: Экран ↔ мир, режимы рендера и шейдеры (004-screen-space-render-shaders)

**Спецификация**: [../spec.md](../spec.md)

**План**: [../plan.md](../plan.md)

**Статус**: Implemented

**Источник истины**: [`src/raylibos/Raylibos.cs`](../../../src/raylibos/Raylibos.cs), установленный пакет `Raylib-cs` 6.0.0 (`~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`), поставляемая нативная raylib 5.5 (`dependency/`, символы `GetScreenToWorldRay`, `GetScreenToWorldRayEx`, `IsShaderValid`, `IsRenderTextureValid`) и `basic_api.md` для C-сигнатур. `basic_api.md` — справочник C API и не является спецификацией сигнатур C#.

**Версия биндинга**: `Raylib-cs` 6.0.0; OneScript 2.0.0-rc.8; целевая платформа `net6.0`.

## C-сигнатуры (источник — карточка направления)

### Экран ↔ мир

```c
Ray GetScreenToWorldRay(Vector2 position, Camera camera);
Ray GetScreenToWorldRayEx(Vector2 position, Camera camera, int width, int height);
Vector2 GetWorldToScreen(Vector3 position, Camera camera);
Vector2 GetWorldToScreenEx(Vector3 position, Camera camera, int width, int height);
Vector2 GetWorldToScreen2D(Vector2 position, Camera2D camera);
Vector2 GetScreenToWorld2D(Vector2 position, Camera2D camera);
Matrix GetCameraMatrix(Camera camera);
Matrix GetCameraMatrix2D(Camera2D camera);
```

### Режимы рендера

```c
void BeginTextureMode(RenderTexture2D target);
void EndTextureMode(void);
void BeginShaderMode(Shader shader);
void EndShaderMode(void);
void BeginBlendMode(int mode);
void EndBlendMode(void);
void BeginScissorMode(int x, int y, int width, int height);
void EndScissorMode(void);
```

### Шейдеры

```c
Shader LoadShader(const char *vsFileName, const char *fsFileName);
Shader LoadShaderFromMemory(const char *vsCode, const char *fsCode);
bool IsShaderValid(Shader shader);
int GetShaderLocation(Shader shader, const char *uniformName);
int GetShaderLocationAttrib(Shader shader, const char *attribName);
void SetShaderValue(Shader shader, int locIndex, const void *value, int uniformType);
void SetShaderValueV(Shader shader, int locIndex, const void *value, int uniformType, int count);
void SetShaderValueMatrix(Shader shader, int locIndex, Matrix mat);
void SetShaderValueTexture(Shader shader, int locIndex, Texture2D texture);
void UnloadShader(Shader shader);
```

### Смежные render texture-функции (из заметок карточки и `basic_api.md`)

```c
RenderTexture2D LoadRenderTexture(int width, int height);
bool IsRenderTextureValid(RenderTexture2D target);
void UnloadRenderTexture(RenderTexture2D target);
```

В биндинге `Raylib-cs` 6.0.0 проверка готовности называется `IsRenderTextureReady`; нативная raylib 5.5 экспортирует `IsRenderTextureValid`; обёртка использует fallback. `RenderTextureColor` (`ЦветоваяТекстураРендера`) — кастомный helper, не входящий в C API.

## Контракт OneScript

Все методы ниже реализованы, кроме явно отмеченного `GetScreenToWorldRayEx`; пары «русское имя / английский alias» взяты из `[ContextMethod]` в `src/raylibos/Raylibos.cs`.

### Экран ↔ мир, луч, матрицы

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `GetScreenToWorldRay` | `ЛучИзЭкрана` | `GetMouseRay` | `(position: Vector2, camera: Camera3D) → Ray`; alias исторический, см. fallback ниже |
| `GetScreenToWorldRayEx` | не назначалось | не назначалось | **отсутствует в raylib-cs 6.0.0 / вне объёма** |
| `GetWorldToScreen` | `МирНаЭкран3D` | `GetWorldToScreen` | `(position: Vector3, camera: Camera3D) → Vector2` |
| `GetWorldToScreenEx` | `МирНаЭкран3DEx` | `GetWorldToScreenEx` | `(position: Vector3, camera: Camera3D, width: Целое, height: Целое) → Vector2` |
| `GetWorldToScreen2D` | `МирНаЭкран2D` | `GetWorldToScreen2D` | `(position: Vector2, camera: Camera2D) → Vector2` |
| `GetScreenToWorld2D` | `ЭкранВМир2D` | `GetScreenToWorld2D` | `(position: Vector2, camera: Camera2D) → Vector2` |
| `GetCameraMatrix` | `МатрицаКамеры3D` | `GetCameraMatrix` | `(camera: Camera3D) → Matrix` |
| `GetCameraMatrix2D` | `МатрицаКамеры2D` | `GetCameraMatrix2D` | `(camera: Camera2D) → Matrix` |
| — (helper) | `ЛучПозиция` | `RayPosition` | `(ray: Ray) → Vector3` |
| — (helper) | `ЛучНаправление` | `RayDirection` | `(ray: Ray) → Vector3` |

### Режимы рендера

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `BeginTextureMode` | `НачатьРисованиеВТекстуру` | `BeginTextureMode` | `(target: RenderTexture2D) → void` |
| `EndTextureMode` | `ЗакончитьРисованиеВТекстуру` | `EndTextureMode` | `() → void` |
| `BeginShaderMode` | `НачатьРежимШейдера` | `BeginShaderMode` | `(shader: Shader) → void` |
| `EndShaderMode` | `ЗакончитьРежимШейдера` | `EndShaderMode` | `() → void` |
| `BeginBlendMode` | `НачатьРежимСмешивания` | `BeginBlendMode` | `(mode: Целое) → void` (0 = `BLEND_ALPHA`) |
| `EndBlendMode` | `ЗакончитьРежимСмешивания` | `EndBlendMode` | `() → void` |
| `BeginScissorMode` | `НачатьОбрезку` | `BeginScissorMode` | `(x: Целое, y: Целое, width: Целое, height: Целое) → void` |
| `EndScissorMode` | `ЗакончитьОбрезку` | `EndScissorMode` | `() → void` |

### Смежные render texture-методы

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `LoadRenderTexture` | `ЗагрузитьТекстуруРендера` | `LoadRenderTexture` | `(width: Целое, height: Целое) → RenderTexture2D` |
| `IsRenderTextureReady` / `IsRenderTextureValid` | `ТекстураРендераГотова` | `IsRenderTextureReady` | `(target: RenderTexture2D) → Булево`; fallback на `IsRenderTextureValid` |
| — (helper) | `ЦветоваяТекстураРендера` | `RenderTextureColor` | `(target: RenderTexture2D) → Texture2D` (цветовой буфер; не выгружать отдельно) |
| `UnloadRenderTexture` | `ВыгрузитьТекстуруРендера` | `UnloadRenderTexture` | `(target: RenderTexture2D) → void` |

### Шейдеры

| C-метод | Русское имя | English alias | OneScript: аргументы → результат |
|---|---|---|---|
| `LoadShader` | `ЗагрузитьШейдер` | `LoadShader` | `(vertexFileName: Строка, fragmentFileName: Строка) → Shader` |
| `LoadShaderFromMemory` | `ЗагрузитьШейдерИзСтроки` | `LoadShaderFromMemory` | `(vertexCode: Строка, fragmentCode: Строка) → Shader` |
| `IsShaderValid` | `ШейдерГотов` | `IsShaderReady` | `(shader: Shader) → Булево`; fallback на `IsShaderValid` |
| `GetShaderLocation` | `ПозицияПараметраШейдера` | `GetShaderLocation` | `(shader: Shader, name: Строка) → Целое` (`-1`, если не найден) |
| `GetShaderLocationAttrib` | `ПозицияАтрибутаШейдера` | `GetShaderLocationAttrib` | `(shader: Shader, name: Строка) → Целое` (`-1`, если не найден) |
| `SetShaderValue` (Float) | `УстановитьЗначениеШейдераFloat` | `SetShaderValueFloat` | `(shader: Shader, location: Целое, value: Число) → void` |
| `SetShaderValue` (Int) | `УстановитьЗначениеШейдераInt` | `SetShaderValueInt` | `(shader: Shader, location: Целое, value: Целое) → void` |
| `SetShaderValue` (Vec2) | `УстановитьЗначениеШейдераVector2` | `SetShaderValueVector2` | `(shader: Shader, location: Целое, value: Vector2) → void` |
| `SetShaderValue` (Vec3) | `УстановитьЗначениеШейдераVector3` | `SetShaderValueVector3` | `(shader: Shader, location: Целое, value: Vector3) → void` |
| `SetShaderValueV` (Float array) | `УстановитьМассивШейдераFloat` | `SetShaderValueVFloat` | `(shader: Shader, location: Целое, values: Массив чисел) → void` |
| `SetShaderValueMatrix` | `УстановитьМатрицуШейдера` | `SetShaderValueMatrix` | `(shader: Shader, location: Целое, matrix: Matrix) → void` |
| `SetShaderValueTexture` | `УстановитьТекстуруШейдера` | `SetShaderValueTexture` | `(shader: Shader, location: Целое, texture: Texture2D) → void` |
| `UnloadShader` | `ВыгрузитьШейдер` | `UnloadShader` | `(shader: Shader) → void` |

> **Соответствие C API и OneScript:** универсальные `SetShaderValue`/`SetShaderValueV` с `const void *` не выставляются. `SetShaderValue` покрывается четырьмя типизированными методами (`...Float/Int/Vector2/Vector3`), `SetShaderValueV` — одним (`SetShaderValueVFloat`, только массив `float`). Английские alias типизированных методов — имена обёрток, а не C-методов.

## Преобразования аргументов и результата

- **Камеры:** C `Camera` → `Camera3D` raylib-cs, `Camera2D` → `Camera2D`. 3D-функции принимают `Camera3D`, 2D-функции — `Camera2D`; используются `IValueToCamera3D`/`IValueToCamera2D`. Нельзя выводить тип аргумента из C-имени `Camera`.
- **`Vector2`:** `МирНаЭкран3D`/`Ex`, `МирНаЭкран2D`, `ЭкранВМир2D` возвращают `Vector2`; компоненты читаются через `ВекторX`/`ВекторY`. 2D-функции принимают `Vector2` через `IValueToVector2`.
- **`Vector3`:** 3D-функции и методы шейдера принимают `Vector3` (например, от `НовыйВектор3`, `ЛучПозиция`, `ЛучНаправление`). Публичных геттеров компонентов `Vector3` в API нет — покомпонентно прочитать `Vector3` из OneScript нельзя (см. Edge Cases).
- **`Ray`:** `ЛучИзЭкрана` возвращает объект `Ray` через `COMWrapperContext.Create`; читается `ЛучПозиция`/`ЛучНаправление` (как `Vector3`); сырых указателей нет, освобождение не требуется.
- **`Matrix`:** `МатрицаКамеры3D`/`МатрицаКамеры2D` возвращают `Matrix4x4`; передаётся в `УстановитьМатрицуШейдера`; покомпонентного чтения из OneScript нет.
- **`RenderTexture2D`:** объект-обёртка; `ЦветоваяТекстураРендера` возвращает связанный `Texture2D`; `IValueToRenderTexture2D` извлекает структуру.
- **`Shader`:** объект-обёртка; `IValueToShader` извлекает структуру.
- **`Texture2D`:** принимается `УстановитьТекстуруШейдера` и `НарисоватьТекстуру*`; может быть цветовым буфером render texture или загруженной текстурой.
- **Blend/scissor:** `BeginBlendMode` принимает `int`, приводится к `(BlendMode)`; `0` = `BLEND_ALPHA`. `BeginScissorMode` — целые координаты и размеры.
- **Строки:** `LoadShader` принимает пути к файлам; `LoadShaderFromMemory` — исходники GLSL; `GetShaderLocation*` — имена uniform/атрибутов.
- **Массив float:** `SetShaderValueVFloat` принимает `Массив` чисел OneScript, преобразует в `float[]`; `count` = длина массива.

## Владение ресурсами и граничные случаи

- **Окно и OpenGL:** render texture и шейдеры загружаются после `ИнициализацияОкна` и выгружаются до `ЗакрытьОкно`; для шейдеров нужно графическое окружение с GLSL 330.
- **Render texture:** цветовая текстура принадлежит render texture. Нельзя вызывать `ВыгрузитьТекстуру` для `ЦветоваяТекстураРендера`. Освобождение — `ВыгрузитьТекстуруРендера(цель)` один раз; после выгрузки обе текстуры недействительны. Невалидная render texture (`ТекстураРендераГотова` = Ложь) не используется; `src/testRenderTexture.os` выбрасывает исключение до выгрузки.
- **Y-flip:** render texture перевёрнута по Y; при выводе через `НарисоватьТекстуруПро` используйте источник с отрицательной высотой (`НовыйПрямоугольник(0, 0, width, -height)`). Симметричная окружность в примере не проверяет ориентацию (G1).
- **Шейдер:** проверяйте `ШейдерГотов` до использования. При ошибке компиляции шейдер невалиден; `src/testShaderMode.os` выбрасывает исключение до применения и не вызывает `ВыгрузитьШейдер` (нет двойной выгрузки). Валидный шейдер выгружается один раз `ВыгрузитьШейдер`.
- **Расположения:** `ПозицияПараметраШейдера`/`ПозицияАтрибутаШейдера` возвращают `-1`, если имя не найдено; установка по `-1` бесполезна. Для массива uniform имя — `weights[0]` (так в `testShaderMode.os`). В примере проверяется атрибут `vertexPosition`.
- **Типы uniform:** поддержаны Float, Int, Vec2, Vec3, массив Float (`SetShaderValueVFloat`), Matrix4x4 и Texture2D. Vec4, uint, bool и массивы иных типов не обёрнуты; для них потребуется расширение контракта.
- **Массив float:** пустой массив передаёт `count = 0`; поведение raylib не гарантируется. Количество = размер массива.
- **Матрица/текстура в uniform:** `УстановитьМатрицуШейдера` принимает `Matrix4x4`; `УстановитьТекстуруШейдера` — `Texture2D`. Владение текстурой не передаётся шейдеру; её нельзя выгружать, пока шейдер использует uniform. Эти два метода не покрыты `src/test*.os` (проверены кодом/контрактом).
- **Парность begin/end:** `Begin/EndTextureMode`, `Begin/EndShaderMode`, `Begin/EndBlendMode`, `Begin/EndScissorMode` должны быть сбалансированы; обёртка не отслеживает вложенность, исключение между begin и end оставит режим активным.
- **`ЛучИзЭкрана` / fallback:** `ЛучИзЭкрана`/`GetMouseRay` сначала вызывает `Raylib.GetMouseRay` (историческое имя биндинга); при `EntryPointNotFoundException` вызывает нативный `GetScreenToWorldRay` (DllImport) и запоминает выбор (`_useNewRayName`). `ШейдерГотов`/`IsShaderReady` при отсутствии `IsShaderReady` вызывает `IsShaderValid`; `ТекстураРендераГотова`/`IsRenderTextureReady` — `IsRenderTextureValid`. Если не найден ни один символ — `EntryPointNotFoundException`.
- **`GetScreenToWorldRayEx`:** отсутствует в raylib-cs 6.0.0 (нативная 5.5 экспортирует); не обёрнут, задача не создаётся. Для нестандартного вьюпорта луч с шириной/высотой недоступен; `МирНаЭкран3DEx` использует переданные width/height.
- **`Vector3` без геттеров:** в API есть только `ВекторX`/`ВекторY` для `Vector2`; для `Vector3` методов чтения компонентов нет. `ЛучПозиция`/`ЛучНаправление` возвращают `Vector3`, пригодный для передачи в методы, принимающие `Vector3`, но не для чтения координат. `src/testCameraCoords.os` только вызывает эти методы и не проверяет значения.
- **Файлы:** `ЗагрузитьШейдер` разрешает пути относительно текущего рабочего каталога; `testWaterShader.os`/`waterDemo.os` запускаются из корня репозитория. `resources/shaders/water.vs|fs` не изменяются.
- **`ШейдерГотов`/`ТекстураРендераГотова` и C-имена:** в C API карточки указаны `IsShaderValid`/`IsRenderTextureReady`; английские alias OneScript — `IsShaderReady`/`IsRenderTextureReady` (исторические имена биндинга), что явно зафиксировано в таблице.

## Вне объёма

| C-метод | Статус | Причина |
|---|---|---|
| `Ray GetScreenToWorldRayEx(Vector2 position, Camera camera, int width, int height);` | Не обёрнут; задача не создаётся | Отсутствует в raylib-cs 6.0.0 (нативная raylib 5.5 экспортирует символ, но биндинг его не предоставляет). Вне объёма до отдельного решения об обновлении зависимости. |
| Общий `SetShaderValue`/`SetShaderValueV` с `const void *` | Не выставляется в OneScript | Заменён типизированными методами; универсальный указатель небезопасен и не нужен пользователю. |
| Uniform-типы Vec4, uint, bool, массивы иных типов | Не обёрнуты | Не входили в объём карточки; расширение — отдельная задача/спецификация. |
| Геттеры компонентов `Vector3` | Не обёрнуты | Существующее ограничение API; добавление — отдельное расширение. |

## Смежные существующие методы (вне списка карточки)

| C-метод | Русское имя | English alias | Назначение |
|---|---|---|---|
| `NewCamera2D` | `НоваяКамера2D` | `NewCamera2D` | Создание 2D-камеры |
| `NewCamera3D` | `НоваяКамера3D` | `NewCamera3D` | Создание 3D-камеры |
| `BeginMode2D` / `EndMode2D` | `НачатьРежим2D` / `ЗакончитьРежим2D` | `BeginMode2D` / `EndMode2D` | Режим 2D-камеры |
| `BeginMode3D` / `EndMode3D` | `НачатьРежим3D` / `ЗакончитьРежим3D` | `BeginMode3D` / `EndMode3D` | Режим 3D-камеры |
| `LoadTexture` / `UnloadTexture` | `ЗагрузитьТекстуру` / `ВыгрузитьТекстуру` | `LoadTexture` / `UnloadTexture` | Обычные текстуры (не цветовой буфер render texture) |
| `DrawTexturePro` | `НарисоватьТекстуруПро` | `DrawTexturePro` | Вывод текстуры (в т.ч. render texture с Y-flip) |
