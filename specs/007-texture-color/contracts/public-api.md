# Public API Contract: Текстуры, NPatch и Color

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры, возвращаемые типы и значения enum проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, рефлексии сборки и исходникам raylib 5.5; окончательная проверка — `dotnet build src/raylibos/raylibos.csproj`.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы базовые текстуры, render texture (из 004), `Fade` и `ColorAlpha`; 18 методов (включая `UpdateTexture`) и helper `NPatchInfo` открыты. Русские имена новых методов выбираются при реализации; английские alias равны именам raylib-cs.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления и сгруппированы как в карточке.

### Текстуры (GPU)

```c
TextureCubemap LoadTextureCubemap(Image image, int layout);
RenderTexture2D LoadRenderTexture(int width, int height);   // см. также 004-screen-space-render-shaders (BeginTextureMode)
bool IsTextureReady(Texture2D texture); // имя метода raylib-cs 6.0.0
bool IsRenderTextureReady(RenderTexture2D target); // имя метода raylib-cs 6.0.0
void UnloadRenderTexture(RenderTexture2D target);
void UpdateTexture(Texture2D texture, const void *pixels);      // низкий приоритет — работа с raw pixel buffer из OneScript неудобна
void GenTextureMipmaps(Texture2D *texture);
void SetTextureFilter(Texture2D texture, int filter);
void SetTextureWrap(Texture2D texture, int wrap);
```

`UpdateTexture` присутствует в raylib-cs 6.0.0 (`Texture2D, void*`); он оборачивается через `ДвоичныеДанные` и не возвращает сырой указатель. `UpdateTextureRec` и расширенное извлечение пикселей — в [015-advanced-image-pixel-buffers](../../015-advanced-image-pixel-buffers/spec.md).

### Рисование

```c
void DrawTextureV(Texture2D texture, Vector2 position, Color tint);
void DrawTextureNPatch(Texture2D texture, NPatchInfo nPatchInfo, Rectangle dest, Vector2 origin, float rotation, Color tint);
```

### Color-утилиты (высокий приоритет внутри задачи — используются повсеместно)

```c
Color Fade(Color color, float alpha);
int ColorToInt(Color color);
Vector4 ColorNormalize(Color color);
Color ColorFromNormalized(Vector4 normalized);
Vector3 ColorToHSV(Color color);
Color ColorFromHSV(float hue, float saturation, float value);
Color ColorTint(Color color, Color tint);
Color ColorBrightness(Color color, float factor);
Color ColorContrast(Color color, float contrast);
Color ColorAlpha(Color color, float alpha);
Color ColorAlphaBlend(Color dst, Color src, Color tint);
// ColorIsEqual и ColorLerp из более нового C API отсутствуют в raylib-cs 6.0.0
Color GetColor(unsigned int hexValue);
```

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod]`/`[ContextClass]` в `src/raylibos/Raylibos.cs`; они не переименовываются.

### Текстуры и render texture (реализованы)

| C-функция (English alias) | Русское имя | Примечание |
|---|---|---|
| `LoadTexture` | `ЗагрузитьТекстуру` | `(string)` → `Texture2D`; окно требуется |
| `DrawTexture` | `НарисоватьТекстуру` | `(texture, posX, posY, Color)` |
| `DrawTextureEx` | `НарисоватьТекстуруПозиция` | `(texture, Vector2 position, rotation, scale, Color)` |
| `DrawTextureRec` | `НарисоватьТекстуруПрямоугольник` | `(texture, Rectangle source, Vector2 position, Color)` |
| `DrawTexturePro` | `НарисоватьТекстуруПро` | `(texture, source, dest, origin, rotation, Color)` |
| `UnloadTexture` | `ВыгрузитьТекстуру` | выгрузка GPU-ресурса; ровно один раз |
| `TextureWidth`/`TextureHeight` | `ТекстураШирина`/`ТекстураВысота` | ширина/высота текстуры |
| `LoadRenderTexture` | `ЗагрузитьТекстуруРендера` | `(width, height)` → `RenderTexture2D` |
| `IsRenderTextureReady` | `ТекстураРендераГотова` | fallback на `IsRenderTextureValid` |
| `RenderTextureColor` | `ЦветоваяТекстураРендера` | цветовая текстура цели; отдельно не выгружается |
| `UnloadRenderTexture` | `ВыгрузитьТекстуруРендера` | выгрузка цели; ровно один раз |
| `BeginTextureMode`/`EndTextureMode` | `НачатьРисованиеВТекстуру`/`ЗакончитьРисованиеВТекстуру` | рендер в цель (см. 004) |

### Цвет (реализованы)

| C-функция / helper (English alias) | Русское имя | Примечание |
|---|---|---|
| helper `NewColor` | `НовыйЦвет` | `(r, g, b, a)` → `Color`; компоненты 0..255 |
| `Fade` | `ЦветСПрозрачностью` | `(Color, alpha)` → новый `Color` |
| `ColorAlpha` | `АльфаЦвета` | `(Color, alpha)` → новый `Color` |

## Контракт OneScript: планируемые методы

Русское имя **выбирается при реализации** и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. После выбора пары вносятся в эту таблицу и в `README.md`.

### Текстуры (GPU)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `IsTextureReady` | планируется | выбирается при реализации | `(Texture2D)` → `Булево`; fallback на нативную `IsTextureValid` |
| `SetTextureFilter` | планируется | выбирается при реализации | `(Texture2D, int filter)` → `void`; коды `TextureFilter` 0..5 |
| `SetTextureWrap` | планируется | выбирается при реализации | `(Texture2D, int wrap)` → `void`; коды `TextureWrap` 0..3 |
| `GenTextureMipmaps` | планируется | выбирается при реализации | `(Texture2D)` → обновлённая `Texture2D`; результат нужно присвоить переменной |
| `UpdateTexture` | планируется | выбирается при реализации | `(Texture2D, ДвоичныеДанные pixels)` → `void`; требует окна; длина буфера = ширина × высота × байт на пиксель (RGBA — 4); несоответствие не проверяется |
| `LoadTextureCubemap` | планируется | выбирается при реализации | `(Изображение image, int layout)` → `Texture2D`; выгружается через `ВыгрузитьТекстуру` |

### Рисование

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawTextureV` | планируется | выбирается при реализации | `(Texture2D, Vector2 position, Color)` → `void` |
| `DrawTextureNPatch` | планируется | выбирается при реализации | `(Texture2D, NPatchInfo, Rectangle dest, Vector2 origin, float rotation, Color)` → `void` |

### Helper типа `NPatchInfo`

| Helper | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `NewNPatchInfo` (не метод raylib-cs) | планируется | выбирается при реализации (кандидат — `НовыйNPatch`) | `(Rectangle source, int left, int top, int right, int bottom, int layout)` → `NPatchInfo` (`IValue`) |

`NPatchInfo` — новый marshalable-тип (`COMWrapperContext.Create(new NPatchInfo { ... })`); геттеров полей не добавляется, объект передаётся в `DrawTextureNPatch`.

### Color-утилиты

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `ColorToInt` | планируется | выбирается при реализации | `(Color)` → целое 0..4294967295 (`0xRRGGBBAA`, беззнаковая интерпретация) |
| `GetColor` | планируется | выбирается при реализации | `(int 0..4294967295)` → `Color`; значение вне диапазона — ошибка OneScript |
| `ColorNormalize` | планируется | выбирается при реализации | `(Color)` → `Массив` из 4 чисел `[r, g, b, a]` в 0..1 |
| `ColorFromNormalized` | планируется | выбирается при реализации | `(Массив из 4 чисел 0..1)` → `Color`; иная длина — ошибка |
| `ColorToHSV` | планируется | выбирается при реализации | `(Color)` → `Массив` из 3 чисел `[h, s, v]`; h в градусах 0..360, s/v 0..1; для чёрного h = NaN |
| `ColorFromHSV` | планируется | выбирается при реализации | `(float hue, float saturation, float value)` → `Color` |
| `ColorTint` | планируется | выбирается при реализации | `(Color, Color tint)` → новый `Color` |
| `ColorBrightness` | планируется | выбирается при реализации | `(Color, float factor)` → новый `Color`; коэффициент ограничивается −1..1 в raylib |
| `ColorContrast` | планируется | выбирается при реализации | `(Color, float contrast)` → новый `Color`; коэффициент ограничивается −1..1 в raylib |
| `ColorAlphaBlend` | планируется | выбирается при реализации | `(Color dst, Color src, Color tint)` → новый `Color`; tint применяется к `src`, затем смешивание с `dst` |

## Коды enum-аргументов

Значения соответствуют raylib-cs 6.0.0; в OneScript передаются целыми числами и приводятся к enum внутри обёртки.

| Параметр | Коды |
|---|---|
| `SetTextureFilter` (`TextureFilter`) | `0` Point, `1` Bilinear, `2` Trilinear, `3` Anisotropic4X, `4` Anisotropic8X, `5` Anisotropic16X |
| `SetTextureWrap` (`TextureWrap`) | `0` Repeat, `1` Clamp, `2` MirrorRepeat, `3` MirrorClamp |
| `LoadTextureCubemap` (`CubemapLayout`) | `0` AutoDetect, `1` LineVertical, `2` LineHorizontal, `3` CrossThreeByFour, `4` CrossFourByThree, `5` Panorama |
| `NPatchInfo` (`NPatchLayout`) | `0` NinePatch, `1` ThreePatchVertical, `2` ThreePatchHorizontal |

Коды вне диапазонов не валидируются; поведение определяется raylib.

## Преобразования аргументов и результата

- `Color`, `Vector2`, `Rectangle`, `Texture2D`, `RenderTexture2D` преобразуются существующими `IValueToColor`, `IValueToVector2`, `IValueToRectangle`, `IValueToTexture2D`, `IValueToRenderTexture2D`; `Image` — через `ImageWrapper`.
- `ColorToInt` возвращает беззнаковое 32-битное значение как целое OneScript (0..4294967295), чтобы `GetColor(ColorToInt(color))` работал без ручного перевода отрицательных `int`; `GetColor` проверяет диапазон.
- `ColorNormalize`/`ColorToHSV` возвращают массивы чисел вместо `Vector4`/`Vector3`: в текущем публичном API нет геттеров компонент этих типов (есть только `ВекторX`/`ВекторY` для `Vector2`). `ColorFromNormalized` принимает массив из четырёх чисел; `ColorFromHSV` — три дробных аргумента, как в C-сигнатуре.
- `GenTextureMipmaps` возвращает обновлённую `Texture2D` (`COMWrapperContext.Create`), так как `ref`-мутация переданной из OneScript копии структуры не видна вызывающему.
- `UpdateTexture`: `ДвоичныеДанные` читаются в массив байт и пинятся на время вызова (или копируются), затем вызывается `UpdateTexture(Texture2D, void*)`; сырой указатель не покидает обёртку. Соответствие длины буфера и формата текстуры не проверяется — ответственность вызывающего.
- `LoadTextureCubemap` возвращает `Texture2D`; в C API это `TextureCubemap`, в raylib-cs 6.0.0 — `Texture2D`.
- `DrawTextureNPatch` принимает `NPatchInfo` как `IValue` и маршалит через `COMWrapperContext.MarshalIValue`.
- Дробные аргументы (`rotation`, `factor`, `contrast`, `hue`, `saturation`, `value`) — через `IValueToFloat`; целые (`filter`, `wrap`, `layout`, границы NPatch) — `int`.

## Владение ресурсами

- `LoadTexture`, `LoadTextureFromImage`, `LoadTextureCubemap`, `GenImage* → LoadTextureFromImage` создают GPU-ресурс: выгружается ровно один раз через `ВыгрузитьТекстуру`.
- `LoadRenderTexture` создаёт цель рендера; выгружается ровно один раз через `ВыгрузитьТекстуруРендера`. Цветовая текстура (`ЦветоваяТекстураРендера`) принадлежит цели и отдельно не выгружается.
- `SetTextureFilter`, `SetTextureWrap` и `GenTextureMipmaps` меняют параметры/состояние существующей текстуры, но не владельца; `GenTextureMipmaps` возвращает обновлённую структуру, которую нужно присвоить переменной текстуры.
- `LoadTextureCubemap` не забирает владение `Image`: изображение по-прежнему освобождается через `ВыгрузитьИзображение`.
- `UpdateTexture` обновляет содержимое существующей текстуры и не меняет её владельца; выгружается она вызывающим ровно один раз через `ВыгрузитьТекстуру`.
- `Color`-утилиты возвращают управляемые значения и не создают ресурсов; исходный цвет не изменяется. Публичные методы не возвращают сырые указатели.

## Граничные случаи

- `ColorToInt`/`GetColor`: упаковка `0xRRGGBBAA`; отрицательное или > 4294967295 значение в `GetColor` — ошибка OneScript; `GetColor(ColorToInt(c))` восстанавливает цвет точно.
- `ColorNormalize`/`ColorFromNormalized`: округление может дать расхождение в 1 единицу; массив неправильной длины — ошибка.
- `ColorToHSV`: для чёрного цвета hue = NaN (s = 0, v = 0); цикл Color→HSV→Color неточен из-за округления.
- `ColorTint`: умножение каждого канала на tint/255; белый tint не меняет цвет, чёрный обнуляет RGB и alpha.
- `ColorBrightness`/`ColorContrast`: коэффициент ограничивается raylib до −1..1; результат — новый цвет.
- `ColorAlphaBlend(dst, src, tint)`: при alpha `src` = 0 возвращается `dst`, при 255 — `src` (после tint); результат не зависит от исходных объектов.
- `SetTextureFilter`/`SetTextureWrap`: недопустимые коды не проверяются; фильтры с мипмапами учитывают фактическое число мипмапов текстуры (до `GenTextureMipmaps` — как без мипмапов).
- `GenTextureMipmaps`: требует окно; без присваивания результата объект текстуры в OneScript сохранит старое число мипмапов; для NPOT/драйверов без поддержки мипмапов результат зависит от OpenGL.
- `IsTextureReady`: проверять до выгрузки текстуры; для невалидной/выгруженной текстуры результат определяется raylib.
- `UpdateTexture`: требует окна и валидной текстуры; длина `ДвоичныеДанные` должна соответствовать `ширина × высота × байт на пиксель` (для стандартных RGBA-изображений — 4 байта на пиксель); слишком короткий буфер может привести к чтению чужой памяти; формат текстуры должен совпадать с форматом пикселей. Обновление прямоугольной области — `UpdateTextureRec` в 015.
- `LoadTextureCubemap`: высота = 6×ширина для LineVertical (код 1); ширина = 6×высота для LineHorizontal (код 2); cross-раскладки 3×4/4×3; квадратное изображение не распознаётся auto-detect; при несоответствии — пустая текстура/предупреждение; panorama (код 5) в raylib 5.5 не реализована; требуется окно.
- `DrawTextureNPatch`: границы left/top/right/bottom в пикселях; `origin` — относительно `dest`; `rotation` в градусах; границы больше текстуры/назначения не валидируются.
- `DrawTextureV` требует созданного окна; `Texture2D` должен быть валидным.

## Вне объёма

- `UpdateTextureRec` (обновление прямоугольной области) и извлечение/формирование пиксельных буферов (`LoadImageColors`, `LoadImagePalette`, `ExportImageToMemory`, `GetPixelDataSize` и др.) — [015-advanced-image-pixel-buffers](../../015-advanced-image-pixel-buffers/spec.md).
- `ColorIsEqual`, `ColorLerp` — отсутствуют в raylib-cs 6.0.0.
- Расширенная обработка изображений и пиксельных буферов — [006-image-cpu](../../006-image-cpu/spec.md) и [015-advanced-image-pixel-buffers](../../015-advanced-image-pixel-buffers/spec.md).
- `RenderTexture2D` и режимы рендера подробно описаны в [004-screen-space-render-shaders](../../004-screen-space-render-shaders/spec.md); здесь только сохранение существующих имён.
- Изменение версий пакетов, `dependency/`, `resources/`.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная визуальная приёмка.
