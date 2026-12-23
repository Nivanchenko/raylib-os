# Public API Contract: Шрифты, текст и строковые утилиты

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры и нативные символы проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, рефлексии сборки и `nm` по `dependency/`; окончательная проверка — `dotnet build src/raylibos/raylibos.csproj`.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы `DrawText`, `MeasureText` и `DrawFPS`; 13 методов и тип `Font` открыты. Русские имена новых методов и типа выбираются при реализации; английские alias равны именам raylib-cs.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления и сгруппированы как в карточке.

### Шрифты (среднее)

```c
Font GetFontDefault(void);
Font LoadFont(const char *fileName);
Font LoadFontEx(const char *fileName, int fontSize, const int *codepoints, int codepointCount); // C API; управляемую перегрузку raylib-cs см. ниже
bool IsFontReady(Font font); // имя метода raylib-cs 6.0.0
void UnloadFont(Font font);
```

### Рисование текста (высокое внутри задачи — сразу нужно после LoadFont)

```c
void DrawTextEx(Font font, const char *text, Vector2 position, float fontSize, float spacing, Color tint);
void DrawTextPro(Font font, const char *text, Vector2 position, Vector2 origin, float rotation, float fontSize, float spacing, Color tint);
```

### Измерение текста (высокое — нужно для центрирования текста в UI)

```c
int MeasureText(const char *text, int fontSize);
Vector2 MeasureTextEx(Font font, const char *text, float fontSize, float spacing);
void SetTextLineSpacing(int spacing);
```

### Строковые утилиты (низкое — в OneScript уже есть свои строковые функции, обёртка нужна только если не хватает функционала raylib, например `TextFormat`)

```c
const char *TextFormat(const char *text, ...);
const char *TextSubtext(const char *text, int position, int length);
char *TextReplace(const char *text, const char *search, const char *replacement);
char **TextSplit(const char *text, char delimiter, int *count);
int TextToInteger(const char *text);
float TextToFloat(const char *text);
```

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod]` в `src/raylibos/Raylibos.cs`; они не переименовываются.

| C-функция (English alias) | Русское имя | Аргументы → результат |
|---|---|---|
| `DrawText` | `НарисоватьТекст` | `(string text, int posX, int posY, int fontSize, Color)` → `void`; стандартный шрифт |
| `MeasureText` | `ИзмеритьТекст` | `(string text, int fontSize)` → `int`; ширина стандартным шрифтом |
| `DrawFPS` | `ПоказатьFPS` | `(int posX = 10, int posY = 10)` → `void`; счётчик FPS |

## Контракт OneScript: планируемые методы и тип

Русское имя **выбирается при реализации** и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. После выбора пары вносятся в эту таблицу и в `README.md`.

### Тип `Font`

| Элемент | Статус | Имя | Примечание |
|---|---|---|---|
| Тип | планируется | русское имя выбирается при реализации (например, `Шрифт`); английское — `Font` | marshalable-структура raylib-cs через `COMWrapperContext.Create`; новый `IValueToFont`; отдельный контекст-класс не создаётся |

### Шрифты

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `GetFontDefault` | планируется | выбирается при реализации | `()` → `Font`; общий стандартный шрифт; **не выгружать**; требуется окно |
| `LoadFont` | планируется | выбирается при реализации | `(string fileName)` → `Font`; новый пользовательский шрифт; требуется окно |
| `LoadFontEx` | планируется | выбирается при реализации | `(string fileName, int fontSize, IValue codepoints, int codepointCount)` → `Font`; `codepoints` — `Массив` целых или `Неопределено` (набор по умолчанию); см. преобразования |
| `IsFontReady` | планируется | выбирается при реализации | `(Font)` → `Булево`; fallback на нативную `IsFontValid` |
| `UnloadFont` | планируется | выбирается при реализации | `(Font)` → `void`; пользовательский шрифт — ровно один раз; для стандартного шрифта — безопасный no-op без вызова нативного `UnloadFont` |

### Рисование текста

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `DrawTextEx` | планируется | выбирается при реализации | `(Font font, string text, Vector2 position, float fontSize, float spacing, Color tint)` → `void` |
| `DrawTextPro` | планируется | выбирается при реализации | `(Font font, string text, Vector2 position, Vector2 origin, float rotation, float fontSize, float spacing, Color tint)` → `void`; `rotation` в градусах |

### Измерение текста

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `MeasureTextEx` | планируется | выбирается при реализации | `(Font font, string text, float fontSize, float spacing)` → `Vector2` (ширина, высота); читается через `ВекторX`/`ВекторY` |
| `SetTextLineSpacing` | планируется | выбирается при реализации | `(int spacing)` → `void`; глобальная настройка raylib |

### Строковые утилиты

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `TextSubtext` | планируется | выбирается при реализации | `(string text, int position, int length)` → `string`; позиция/длина в байтах UTF-8 |
| `TextReplace` | планируется | выбирается при реализации | `(string text, string search, string replacement)` → `string`; нативная память освобождается внутри обёртки |
| `TextSplit` | планируется | выбирается при реализации | `(string text, string delimiter)` → `Массив` строк; `delimiter` — один ASCII-символ; `count` определяется внутри |
| `TextToInteger` | планируется | выбирается при реализации | `(string text)` → `int`; правила raylib |

## Преобразования аргументов и результата

- `Font` возвращается через `COMWrapperContext.Create(font)` и принимается через новый `IValueToFont` (по образцу `IValueToTexture2D`). `Font` — blittable-структура raylib-cs; обёртка-класс наподобие `ImageWrapper` не нужна.
- `LoadFontEx` использует управляемую перегрузку `LoadFontEx(string fileName, int fontSize, int[] codepoints, int codepointCount)`:
  - `codepoints` — `Неопределено`: вызов `LoadFontEx(fileName, fontSize, null, 0)` (набор кодпоинтов по умолчанию).
  - `codepoints` — `Массив` целых: преобразуется в `int[]`; `count = codepointCount > 0 ? min(codepointCount, chars.Length) : chars.Length`; вызов с массивом и `count`.
  - иной тип — ошибка OneScript.
- `DrawTextEx`/`DrawTextPro`/`MeasureTextEx` используют управляемые перегрузки со `string` (а не `SByte*`); строки OneScript передаются как UTF-8.
- `Vector2` (позиция, origin, результат измерения) — существующие `IValueToVector2`/`COMWrapperContext.Create`; компоненты результата читаются `ВекторX`/`ВекторY`.
- Дробные аргументы (`fontSize`, `spacing`, `rotation`) — через `IValueToFloat`; целые (`fontSize` у `MeasureText`/`DrawText`, `spacing` у `SetTextLineSpacing`, `position`, `length`) — `int`.
- `TextSubtext`: результат `SByte*` указывает на статический буфер raylib; строка копируется немедленно (`Marshal.PtrToStringUTF8`) до любого следующего вызова.
- `TextReplace`: результат `SByte*` выделен raylib через `RL_MALLOC`; строка копируется, затем `Raylib.MemFree(ptr)` вызывается в `finally`; при `NULL` возвращается пустая строка, освобождать нечего.
- `TextSplit`: `SByte**` и `count` указывают на статические буферы raylib; обёртка копирует `count` строк в `Массив` OneScript; `delimiter` — строка из одного ASCII-символа (первый байт), иная длина/не-ASCII — ошибка или документированное ограничение.
- `TextToInteger`: `int` → целое OneScript.

## Владение ресурсами

- Стандартный шрифт (`GetFontDefault`) — общий ресурс raylib; **не выгружается** через `UnloadFont`: обёртка распознаёт стандартный шрифт (сравнение с `GetFontDefault`, например по указателю глифов/идентификатору атласа) и не передаёт его нативному `UnloadFont` (безопасный no-op). Это защищает отрисовку текста во всём процессе и согласуется с ожиданиями `016-unicode-glyphs-font-atlas`.
- Пользовательский шрифт (`LoadFont`, `LoadFontEx`) — GPU-ресурс (атлас): выгружается ровно один раз через `UnloadFont`; неудачно загруженный шрифт (`IsFontReady` = `Ложь`) не выгружается.
- `DrawTextEx`, `DrawTextPro`, `MeasureTextEx`, `IsFontReady` не меняют владельца шрифта и не создают новых ресурсов; `MeasureTextEx` не требует выгрузки результата.
- `TextReplace` освобождает выделенную raylib память внутри обёртки; вызывающий получает управляемую строку. `TextSubtext`/`TextSplit` не требуют освобождения, но их результат должен быть скопирован до следующего вызова raylib.
- Публичные методы не возвращают сырые указатели.

## Граничные случаи

- `GetFontDefault` и `LoadFont`/`LoadFontEx` требуют созданного окна (шрифт включает GPU-текстуру атласа); `MeasureText`/`MeasureTextEx` также вызываются после `ИнициализацияОкна`.
- `IsFontReady` для неудачно загруженного/повреждённого TTF возвращает `Ложь`; такой шрифт не выгружается.
- `UnloadFont(GetFontDefault())` — безопасный no-op: стандартный шрифт остаётся пригодным для отрисовки и измерения; нативный `UnloadFont` не вызывается.
- `LoadFontEx` с `Неопределено` загружает набор по умолчанию; с массивом — указанные кодпоинты; символы вне набора/отсутствующие в TTF не гарантированно отрисуются.
- `MeasureTextEx` для пустой строки — нулевые размеры; для многострочного текста учитывает `SetTextLineSpacing`; результат — `Vector2`.
- `SetTextLineSpacing` — глобальная настройка; обёртка её не сбрасывает и не восстанавливает.
- `TextSubtext`: позиция и длина в байтах UTF-8; позиция за концом строки → пустая строка; слишком большая длина ограничивается длиной текста; многобайтовый символ может быть разрезан.
- `TextReplace`: пустой поиск → `NULL` в raylib → пустая строка; при успешной замене память освобождается; повторные вызовы не накапливают память.
- `TextSplit`: разделитель — один ASCII-символ (байт); не-ASCII разделитель не поддерживается; буферы raylib ограничены (примерно 1024 байта текста, до 128 частей), длинный текст может обрезаться; при отсутствии разделителя возвращается массив из одной части, для пустой строки — пустой массив/одна пустая часть по поведению raylib (фиксируется тестом).
- `TextToInteger`: ведущие `+`/`-` учитываются, разбор останавливается на первом нецифровом символе; пустая строка и строка без цифр → 0; исключений нет.
- `TextFormat`: не оборачивается — в raylib-cs 6.0.0 доступна только `SByte* TextFormat(SByte*)` без вариативных аргументов; вызов с `%`-спецификаторами небезопасен. Для форматирования строк используется OneScript (`СтрШаблон`, `Формат`).
- `TextToFloat`: отсутствует в raylib-cs 6.0.0; преобразование строки в число выполняется средствами OneScript.

## Вне объёма

- `TextFormat` (невариативная сигнатура raylib-cs 6.0.0; в 016 не дублируется и остаётся вне объёма до появления безопасной перегрузки/обновления биндинга) и `TextToFloat` (отсутствует в биндинге).
- Остальные `Text*`-функции, не перечисленные в карточке: `TextToUpper`, `TextToLower`, `TextToPascal`, `TextLength`, `TextFindIndex`, `TextInsert`, `TextJoin`, `TextAppend`, `TextCopy` — по конкретному запросу (частично пересекаются с [016-unicode-glyphs-font-atlas](../../016-unicode-glyphs-font-atlas/spec.md)).
- Unicode-кодпоинты, глифы, атласы, `LoadFontFromMemory`, `LoadFontFromImage`, `LoadFontData`, `DrawTextCodepoint(s)`, `GetCodepoint*`, `GenImageFontAtlas`, `ExportFontAsCode` — [016-unicode-glyphs-font-atlas](../../016-unicode-glyphs-font-atlas/spec.md).
- Изображения и текстуры — [006-image-cpu](../../006-image-cpu/spec.md), [007-texture-color](../../007-texture-color/spec.md).
- Обновление raylib-cs/нативной raylib и изменение `dependency/`.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная визуальная приёмка.
