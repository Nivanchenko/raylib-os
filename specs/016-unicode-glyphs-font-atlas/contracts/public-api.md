# Public API Contract: Unicode, глифы и атласы шрифтов

**Спецификация**: [spec.md](../spec.md)
**План**: [plan.md](../plan.md)
**Направление**: `016-unicode-glyphs-font-atlas`
**Дата сверки**: 2026-12-17

## Источник истины и версия биндинга

- **Пакет**: Raylib-cs 6.0.0 (`src/raylibos/raylibos.csproj`), нативная raylib 5.5 из `dependency/`.
- **Проверка**: `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, рефлексия по `Raylib-cs.dll`; поведение владения сверено с исходниками raylib 5.5 (`rtext.c`). Окончательное подтверждение — `dotnet build src/raylibos/raylibos.csproj`.
- **Текущее состояние `src/raylibos/Raylibos.cs`**: ни один из планируемых методов не обёрнут; типа `Font`/глифов ещё нет (появляются в 008); есть `DrawText`, `MeasureText`, `DrawFPS`.
- **C-сигнатуры** приведены дословно по `basic_api.md`; расхождения с raylib-cs 6.0.0 и raylib 5.5 отмечены в таблицах.

## C-сигнатуры и статус

Обозначения: **planned** — входит в объём 016; **out-of-scope** — не оборачивается; **008** — относится к направлению [008](../../008-fonts-text/spec.md).

### Кодовые точки

```c
int GetCodepointCount(const char *text);                                              // Get total number of codepoints in a UTF-8 encoded string
int GetCodepoint(const char *text, int *codepointSize);                               // Get next codepoint in a UTF-8 encoded string, 0x3f('?') is returned on failure
int GetCodepointNext(const char *text, int *codepointSize);                           // Get next codepoint in a UTF-8 encoded string, 0x3f('?') is returned on failure
int GetCodepointPrevious(const char *text, int *codepointSize);                       // Get previous codepoint in a UTF-8 encoded string, 0x3f('?') is returned on failure
const char *CodepointToUTF8(int codepoint, int *utf8Size);                            // Encode one codepoint into UTF-8 byte array (array length returned as parameter)
int *LoadCodepoints(const char *text, int *count);                                    // Load all codepoints from a UTF-8 text string, codepoints count returned by parameter
void UnloadCodepoints(int *codepoints);                                               // Unload codepoints data from memory
char *LoadUTF8(const int *codepoints, int length);                                    // Load UTF-8 text encoded from codepoints array
void UnloadUTF8(char *text);                                                          // Unload UTF-8 text encoded from codepoints array
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `GetCodepointCount` | есть | есть `string` и `SByte*` | **planned** |
| `GetCodepoint` | есть | есть `string` + `out int codepointSize` и `SByte*` + `int*` | **planned** |
| `GetCodepointNext` | есть | **только `SByte*` + `int*`** | **planned** (обёртка передаёт байтовую позицию) |
| `GetCodepointPrevious` | есть | **только `SByte*` + `int*`** | **planned** (обёртка передаёт байтовую границу) |
| `CodepointToUTF8` | есть | `string CodepointToUTF8(int, out int utf8Size)` и `SByte*` | **planned** |
| `LoadCodepoints` | есть | `int[] LoadCodepoints(string, out int count)` и `int*` + `SByte*` | **planned** |
| `UnloadCodepoints` | есть | `Int32*` | **internal**: освобождение внутри обёртки |
| `LoadUTF8` | есть | `string LoadUTF8(int[], int)` и `SByte*` | **planned** |
| `UnloadUTF8` | есть | `SByte*` | **internal**: освобождение внутри обёртки |

### Глифы и отрисовка кодовых точек

```c
int GetGlyphIndex(Font font, int codepoint);                                          // Get glyph index position in font for a codepoint (unicode character), fallback to '?' if not found
GlyphInfo GetGlyphInfo(Font font, int codepoint);                                      // Get glyph font info data for a codepoint (unicode character), fallback to '?' if not found
Rectangle GetGlyphAtlasRec(Font font, int codepoint);                                  // Get glyph rectangle in font atlas for a codepoint (unicode character), fallback to '?' if not found
void DrawTextCodepoint(Font font, int codepoint, Vector2 position, float fontSize, Color tint); // Draw one character (codepoint)
void DrawTextCodepoints(Font font, const int *codepoints, int codepointCount, Vector2 position, float fontSize, float spacing, Color tint); // Draw multiple character (codepoint)
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `GetGlyphIndex` | есть | — | **planned** (зависит от `Font` из 008) |
| `GetGlyphInfo` | есть | возвращает `GlyphInfo` (`Value`, `OffsetX`, `OffsetY`, `AdvanceX`, `Image`) | **planned** (метрики → `Структура`; `Image` не переносится) |
| `GetGlyphAtlasRec` | есть | возвращает `Rectangle` | **planned** |
| `DrawTextCodepoint` | есть | — | **planned** (окно, `Font` из 008) |
| `DrawTextCodepoints` | есть | **только `Int32*` + `int`** | **planned** (массив → `int[]`, окно) |

### Загрузка шрифта, низкоуровневые глифы и атлас

```c
Font LoadFontFromImage(Image image, Color key, int firstChar);                        // Load font from Image (XNA style)
Font LoadFontFromMemory(const char *fileType, const unsigned char *fileData, int dataSize, int fontSize, const int *codepoints, int codepointCount); // Load font from memory buffer, fileType refers to extension: i.e. '.ttf'
GlyphInfo *LoadFontData(const unsigned char *fileData, int dataSize, int fontSize, const int *codepoints, int codepointCount, int type, int *glyphCount); // Load font data for further use
Image GenImageFontAtlas(const GlyphInfo *glyphs, Rectangle **glyphRecs, int glyphCount, int fontSize, int padding, int packMethod); // Generate image font atlas using chars info
void UnloadFontData(GlyphInfo *glyphs, int glyphCount);                               // Unload font chars info data (RAM)
bool ExportFontAsCode(Font font, const char *fileName);                               // Export font as code file, returns true on success
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `LoadFontFromImage` | есть | `Font LoadFontFromImage(Image, Color, int)` | **planned** (зависит от `Font` из 008) |
| `LoadFontFromMemory` | есть | `Font LoadFontFromMemory(string fileType, byte[] fileData, int fontSize, int[] codepoints, int codepointCount)` | **planned** (зависит от `Font` из 008) |
| `LoadFontData` | есть | `GlyphInfo* LoadFontData(Byte* fileData, Int32 dataSize, Int32 fontSize, Int32* fontChars, Int32 glyphCount, FontType type)` — **6 параметров, без выходного `glyphCount`**; в `basic_api.md` сигнатура с `int *glyphCount` (7 параметров) | **planned** (по потребности; контракт следует биндингу) |
| `GenImageFontAtlas` | есть | `Image GenImageFontAtlas(GlyphInfo* chars, Rectangle** recs, Int32 glyphCount, Int32 fontSize, Int32 padding, Int32 packMethod)` | **planned** (по потребности) |
| `UnloadFontData` | есть | `Void UnloadFontData(GlyphInfo* chars, Int32 glyphCount)` | **planned** (по потребности; через контекст `ДанныеГлифов`) |
| `ExportFontAsCode` | есть | **только `SByte*` fileName** | **planned** |

### Строковые утилиты (по потребности)

```c
bool TextIsEqual(const char *text1, const char *text2);                               // Check if two text string are equal
unsigned int TextLength(const char *text);                                            // Get text length, checks for '\0' ending
char *TextInsert(const char *text, const char *insert, int position);                 // Insert text in a defined byte position
char *TextJoin(char **textList, int count, const char *delimiter);                    // Join text strings with delimiter
void TextAppend(char *text, const char *append, int *position);                       // Append text at specific position and move cursor
int TextFindIndex(const char *text, const char *search);                              // Find first text occurrence within a string, -1 if not found
char *TextToUpper(const char *text);                                                  // Get upper case version of provided string
char *TextToLower(const char *text);                                                  // Get lower case version of provided string
char *TextToPascal(const char *text);                                                 // Get Pascal case notation version of provided string
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `TextIsEqual` | есть | только `SByte*` | **planned** (по потребности) |
| `TextLength` | есть | только `SByte*`; возвращает `uint` | **planned** (по потребности) |
| `TextInsert` | есть | только `SByte*`; возвращает выделенный `SByte*` | **planned** (по потребности) |
| `TextJoin` | есть | `SByte* TextJoin(SByte** textList, int count, SByte* delimiter)` | **planned** (по потребности) |
| `TextAppend` | есть | `Void TextAppend(SByte* text, SByte* append, Int32* position)` | **planned** (по потребности; адаптация к неизменяемым строкам OneScript) |
| `TextFindIndex` | есть | только `SByte*` | **planned** (по потребности) |
| `TextToUpper` | есть | только `SByte*` | **planned** (по потребности) |
| `TextToLower` | есть | только `SByte*` | **planned** (по потребности) |
| `TextToPascal` | есть | только `SByte*` | **planned** (по потребности) |
| `TextReplace`, `TextSplit`, `TextSubtext`, `TextToInteger` | есть | только `SByte*` / `SByte**` | **008** (см. [008](../../008-fonts-text/spec.md)) |
| `TextFormat` | есть | только невариативная `SByte* TextFormat(SByte*)` | **вне объёма**: небезопасно без вариативных аргументов; 008 его не оборачивает |
| `TextCopy` | есть | только `SByte*` | **out-of-scope / по запросу**: не входит в 9 методов US4 и не планируется 008 |
| `TextToFloat`, `TextToSnake`, `TextToCamel`, `TextRemoveSpaces`, `LoadTextLines`, `UnloadTextLines`, `GetTextBetween`, `TextReplaceAlloc`, `TextReplaceBetween`, `TextReplaceBetweenAlloc`, `TextInsertAlloc`, `MeasureTextCodepoints` | нет | — | **out-of-scope**: отсутствуют в биндинге 6.0.0 |

## Контракт OneScript

### Общие правила

- Планируемые методы объявляются в `src/raylibos/Raylibos.cs` через `[ContextMethod("РусскоеИмя", "EnglishName")]`; **English alias** совпадает с именем raylib-cs.
- **Русское имя** выбирается при реализации и проверяется на занятость; ниже — кандидаты-предложения.
- Многозначные результаты возвращаются `Структура` OneScript с именованными полями, out-параметры и сырые указатели в публичный API не попадают.
- `Font` — существующий тип из 008; `Rectangle`/`Vector2`/`Color` — существующие типы; `ДвоичныеДанные` — двоичные данные OneScript.
- `LoadCodepoints`/`LoadUTF8`/`GetGlyphInfo` копируют данные; `UnloadCodepoints`/`UnloadUTF8` не публикуются.

### Структуры и контекст

| Тип OneScript | Назначение | Поля/свойства |
|---|---|---|
| `Структура` кодовой точки | результат `GetCodepoint`, `GetCodepointNext`, `GetCodepointPrevious` | `КодоваяТочка` (int), `Размер` (int, байт UTF-8) |
| `Структура` UTF-8 | результат `CodepointToUTF8` | `Строка` (String), `Размер` (int, байт UTF-8) |
| `Структура` глифа | результат `GetGlyphInfo` | `Значение`, `СмещениеX`, `СмещениеY`, `ПродвижениеX` (int); `Image` не переносится |
| `Структура` атласа | результат `GenImageFontAtlas` | `Изображение` (`ImageWrapper`), `Прямоугольники` (`Массив` из `Rectangle`) |
| `Структура` дописывания | результат `TextAppend` | `Текст` (String), `Позиция` (int) |
| `ДанныеГлифов` / `GlyphData` | новый контекст `[ContextClass("ДанныеГлифов", "GlyphData")]`, владелец `GlyphInfo*` | `Количество` / `Count` (int); сырой указатель скрыт; создаётся `LoadFontData`, освобождается `UnloadFontData` |

### Планируемые методы

| C API / English alias | Предлагаемое русское имя | Аргументы OneScript | Результат | Примечания |
|---|---|---|---|---|
| `GetCodepointCount` | `КоличествоКодовыхТочек` | `text: Строка` | `Число` | Число символов, не байтов; без окна и шрифта |
| `GetCodepoint` | `ПолучитьКодовуюТочку` | `text: Строка` | `Структура` `{КодоваяТочка, Размер}` | Без окна; пустая строка → `0`, размер `1` |
| `GetCodepointNext` | `СледующаяКодоваяТочка` | `text: Строка`, `position: Число` (байтовое смещение) | `Структура` `{КодоваяТочка, Размер}` | Позиция `0..len-1`; вне диапазона — исключение |
| `GetCodepointPrevious` | `ПредыдущаяКодоваяТочка` | `text: Строка`, `position: Число` (байтовая граница) | `Структура` `{КодоваяТочка, Размер}` | Позиция `1..len` — граница после символа; вне диапазона — исключение |
| `CodepointToUTF8` | `КодоваяТочкаВUTF8` | `codepoint: Число` | `Структура` `{Строка, Размер}` | Без окна; невалидная кодовая точка — по raylib |
| `LoadCodepoints` | `ЗагрузитьКодовыеТочки` | `text: Строка` | `Массив` из чисел | Копия; длина = число кодовых точек; память освобождается в `finally` |
| `LoadUTF8` | `ЗагрузитьUTF8` | `codepoints: Массив` из чисел | `Строка` | Длина берётся из массива; пустой массив → `""` |
| `GetGlyphIndex` | `ИндексГлифа` | `font: Font`, `codepoint: Число` | `Число` | Fallback `?`; зависит от 008 |
| `GetGlyphInfo` | `ИнформацияОГлифе` | `font: Font`, `codepoint: Число` | `Структура` `{Значение, СмещениеX, СмещениеY, ПродвижениеX}` | `Image` не переносится |
| `GetGlyphAtlasRec` | `ПрямоугольникГлифаВАтласе` | `font: Font`, `codepoint: Число` | `Rectangle` | Fallback `?` |
| `DrawTextCodepoint` | `НарисоватьКодовуюТочку` | `font: Font`, `codepoint: Число`, `position: Vector2`, `fontSize: Число`, `tint: Color` | нет | Требует окна |
| `DrawTextCodepoints` | `НарисоватьКодовыеТочки` | `font: Font`, `codepoints: Массив` из чисел, `position: Vector2`, `fontSize: Число`, `spacing: Число`, `tint: Color` | нет | Требует окна; массив копируется в `int[]` |
| `LoadFontFromImage` | `ЗагрузитьШрифтИзИзображения` | `image: Изображение`, `key: Color`, `firstChar: Число` | `Font` | Изображение не выгружается; при ошибке может вернуться стандартный шрифт |
| `LoadFontFromMemory` | `ЗагрузитьШрифтИзПамяти` | `fileType: Строка`, `fileData: ДвоичныеДанные`, `fontSize: Число`, `codepoints: Массив` из чисел | `Font` | Пустой массив — набор по умолчанию (95 символов); зависит от 008 |
| `ExportFontAsCode` | `ЭкспортироватьШрифтВКод` | `font: Font`, `fileName: Строка` | `Булево` | Не выгружает шрифт |
| `LoadFontData` | `ЗагрузитьДанныеШрифта` | `fileData: ДвоичныеДанные`, `fontSize: Число`, `codepoints: Массив` из чисел, `type: Число` (`FontType`) | `ДанныеГлифов` | Пустой массив — 95 глифов; по потребности |
| `GenImageFontAtlas` | `СгенерироватьАтласШрифта` | `glyphs: ДанныеГлифов`, `fontSize: Число`, `padding: Число`, `packMethod: Число` | `Структура` `{Изображение, Прямоугольники}` | Освобождает `Rectangle*`; изображение принадлежит вызывающему |
| `UnloadFontData` | `ВыгрузитьДанныеШрифта` | `glyphs: ДанныеГлифов` | нет | Ровно один раз; повторный вызов — no-op; после выгрузки `GenImageFontAtlas` — исключение |
| `TextIsEqual` | `ТекстРавен` | `text1: Строка`, `text2: Строка` | `Булево` | Байтовое равенство; по потребности |
| `TextLength` | `ДлинаТекста` | `text: Строка` | `Число` | Длина в байтах, не в символах |
| `TextFindIndex` | `НайтиТекст` | `text: Строка`, `search: Строка` | `Число` | Байтовый индекс или `-1` |
| `TextInsert` | `ВставитьТекст` | `text: Строка`, `insert: Строка`, `position: Число` | `Строка` | Результат выделяется raylib; копируется и освобождается `MemFree` |
| `TextJoin` | `ОбъединитьТекст` | `textList: Массив` строк, `delimiter: Строка` | `Строка` | Статический буфер; копируется сразу; предел ~1024 байт |
| `TextAppend` | `ДописатьТекст` | `text: Строка`, `append: Строка`, `position: Число` | `Структура` `{Текст, Позиция}` | Адаптация: строки OneScript неизменяемы |
| `TextToUpper` | `ТекстВВерхнийРегистр` | `text: Строка` | `Строка` | Статический буфер; ASCII/байты, не Unicode |
| `TextToLower` | `ТекстВНижнийРегистр` | `text: Строка` | `Строка` | Статический буфер; ASCII/байты |
| `TextToPascal` | `ТекстВPascalCase` | `text: Строка` | `Строка` | Статический буфер; ASCII/байты |

### Владение ресурсами и граничные случаи

- **`Font`**: владелец — вызывающий; выгружается через `UnloadFont` из 008 ровно один раз. Стандартный шрифт (`GetFontDefault`) не выгружается; `UnloadFont` из 008 обязан это защищать. `LoadFontFromImage`/`LoadFontFromMemory` при ошибке могут вернуть стандартный шрифт — обёртка 016 не выгружает его и не выгружает переданное изображение/данные.
- **`ДанныеГлифов`**: создаётся `LoadFontData`; владеет массивом `GlyphInfo*` и вложенными изображениями глифов. `UnloadFontData` освобождает их ровно один раз и обнуляет указатель; повторный вызов — безопасный no-op. После выгрузки `GenImageFontAtlas` выбрасывает исключение. Невалидный TTF даёт объект с `Количество = 0`; нативная генерация для него не вызывается.
- **`LoadFontData`**: число глифов = длина массива кодовых точек; пустой массив означает 95 глифов (с 32) по правилам raylib 5.5. В raylib-cs 6.0.0 `glyphCount` — входной параметр; выходного `glyphCount` нет (отличие от `basic_api.md`). Если `codepoints` пуст, передаются `null` и `0`, а обёртка запоминает фактическое число `95` для последующей выгрузки.
- **`GenImageFontAtlas`**: вызывает нативную генерацию с `GlyphInfo*` из `ДанныеГлифов`; `Rectangle*` выделяется raylib и освобождается обёрткой (`MemFree`) после копирования в `Массив`; `packMethod` — 0 (базовая упаковка) или 1 (skyline), иное поведение не гарантируется; пустые/невалидные данные → пустое изображение и пустой массив. Изображение атласа — новый `ImageWrapper`, принадлежит вызывающему и выгружается один раз.
- **`LoadCodepoints`/`LoadUTF8`**: копируют данные в управляемые объекты; нативная память освобождается внутри (`UnloadCodepoints`/`UnloadUTF8` или управляемая перегрузка, проверенная тестом). `LoadUTF8` берёт длину из массива; `LoadCodepoints` — длину из результата raylib. Пустые входы дают пустой массив/строку.
- **Байтовые позиции**: `GetCodepointNext` принимает смещение начала символа `0..len-1`; `GetCodepointPrevious` — границу после символа `1..len` (в raylib 5.5 функция читает назад от указателя). Выход за диапазон — исключение OneScript до вызова нативной функции, чтобы не читать за пределами буфера. Невалидный UTF-8 не валидируется: возвращается `0x3F` и размер по правилам raylib.
- **`GetCodepoint` для пустой строки**: raylib читает нулевой байт и возвращает `0` с размером `1`; обёртка не подменяет это значение. `GetCodepointNext`/`Previous` для пустой строки недопустимы (исключение).
- **`DrawTextCodepoints`**: массив кодовых точек копируется в управляемый `int[]`; пустой массив — no-op; окно и валидный шрифт обязательны; сырой указатель не покидает вызов.
- **`Text*`**: `TextLength` и `TextFindIndex` работают в байтах; `TextToUpper/Lower/Pascal`, `TextJoin`, `TextSubtext` (008) возвращают статический буфер raylib — результат копируется немедленно; `TextInsert` (и `TextReplace` из 008) выделяет память — копируется и освобождается `MemFree`; `TextAppend` в C API изменяет буфер, поэтому в OneScript возвращает структуру `{Текст, Позиция}`. Функции не Unicode-осознанны: кириллица в регистр не преобразуется; длинные строки могут обрезаться статическим буфером (~1024 байта). Для типовых задач предпочтительны строковые функции OneScript.
- **Ошибки типов**: неверный тип аргумента даёт исключение OneScript при маршалинге; процесс не должен падать.

### Вне объёма

- Отсутствующие в raylib-cs 6.0.0: `TextToFloat`, `TextToSnake`, `TextToCamel`, `TextRemoveSpaces`, `LoadTextLines`, `UnloadTextLines`, `GetTextBetween`, `TextReplaceAlloc`, `TextReplaceBetween`, `TextReplaceBetweenAlloc`, `TextInsertAlloc`, `MeasureTextCodepoints` — не оборачиваются.
- `TextCopy` (копирование в char-буфер) — по конкретному запросу, вне 9 методов US4 и вне задач 008.
- Методы 008: `GetFontDefault`, `LoadFont`, `LoadFontEx`, `UnloadFont`, `IsFontReady`, `MeasureTextEx`, `DrawTextEx`, `DrawTextPro`, `SetTextLineSpacing`, `TextSubtext`, `TextReplace`, `TextSplit`, `TextToInteger`; `IsFontValid` в биндинге отсутствует (используется `IsFontReady`). `TextFormat` и `TextToFloat` в 008 явно вне объёма.
- Методы 006: `Image`-загрузка/генерация и `GetImageColor`; `LoadFontFromImage` использует переданное изображение, но не создаёт и не выгружает его.
- `LoadCodepoints`/`LoadUTF8` с ручным управлением нативной памятью через публичные `Unload*` — не публикуются; владение внутри обёртки.
- Обновление raylib-cs/нативной raylib, `DllImport`-фолбэки, автоматический CI.

## Проверка контракта

- Наличие в биндинге: `grep -n "GetCodepoint\|CodepointToUTF8\|LoadUTF8\|GetGlyph\|DrawTextCodepoint\|LoadFontFromImage\|LoadFontFromMemory\|LoadFontData\|GenImageFontAtlas\|UnloadFontData\|ExportFontAsCode\|TextIsEqual\|TextLength\|TextInsert\|TextJoin\|TextAppend\|TextFindIndex\|TextToUpper\|TextToLower\|TextToPascal" ~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и рефлексия; отсутствие `TextToFloat`/`TextToSnake`/`TextToCamel`/`LoadTextLines`/`MeasureTextCodepoints` подтверждается ими же.
- До реализации: `grep` по `src/raylibos/Raylibos.cs` не находит планируемых `ContextMethod` и типов `Font`/`ДанныеГлифов`.
- После реализации: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check`; запуск `src/testCodepoints.os`, `src/testGlyphs.os`, `src/testFontAtlas.os`, `src/testTextStrings.os` (код 0, строки `...: OK`) и оконных `src/testGlyphDraw.os`, `src/testUnicodeFont.os`; `grep` подтверждает отсутствие вне-объёмных и дублирующих 008 методов.
