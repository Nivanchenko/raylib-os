# Public API Contract: Расширенные Image и пиксельные буферы

**Спецификация**: [spec.md](../spec.md)
**План**: [plan.md](../plan.md)
**Направление**: `015-advanced-image-pixel-buffers`
**Дата сверки**: 2026-12-17

## Источник истины и версия биндинга

- **Пакет**: Raylib-cs 6.0.0 (`src/raylibos/raylibos.csproj`), нативная raylib 5.5 из `dependency/`.
- **Проверка**: `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, рефлексия по `Raylib-cs.dll`; окончательно — `dotnet build src/raylibos/raylibos.csproj`.
- **Текущее состояние `src/raylibos/Raylibos.cs`**: ни один из планируемых методов не обёрнут; есть `ImageWrapper` (`Ширина`/`Высота`, свойство `Image`), `ЗагрузитьИзображение`, `ИзображениеГотово`, генераторы `GenImage*`, `ЗагрузитьТекстуруИзИзображения`, `ВыгрузитьИзображение`.
- **C-сигнатуры** ниже приведены дословно по `basic_api.md`; C#-сигнатуры raylib-cs 6.0.0 сверены по XML/рефлексии.

## C-сигнатуры и статус

Обозначения: **planned** — входит в объём 015; **out-of-scope** — не оборачивается (отсутствует в биндинге или требует сырого указателя); **internal** — используется обёрткой внутри, но не публикуется отдельным методом.

### Расширенная обработка Image

```c
Image LoadImageRaw(const char *fileName, int width, int height, int format, int headerSize);       // Load image from RAW file data
Image LoadImageAnim(const char *fileName, int *frames);                                            // Load image sequence from file (frames appended to image.data)
Image ImageText(const char *text, int fontSize, Color color);                                      // Create an image from text (default font)
Image ImageTextEx(Font font, const char *text, float fontSize, float spacing, Color tint);         // Create an image from text (custom sprite font)
bool ExportImageAsCode(Image image, const char *fileName);                                         // Export image as code file defining an array of bytes, returns true on success
void ImageFormat(Image *image, int newFormat);                                                     // Convert image data to desired format
void ImageToPOT(Image *image, Color fill);                                                         // Convert image to POT (power-of-two)
void ImageAlphaCrop(Image *image, float threshold);                                                // Crop image depending on alpha value
void ImageAlphaClear(Image *image, Color color, float threshold);                                  // Clear alpha channel to desired color
void ImageAlphaMask(Image *image, Image alphaMask);                                                // Apply alpha mask to image
void ImageAlphaPremultiply(Image *image);                                                          // Premultiply alpha channel
void ImageBlurGaussian(Image *image, int blurSize);                                                // Apply Gaussian blur using a box blur approximation
void ImageResizeCanvas(Image *image, int newWidth, int newHeight, int offsetX, int offsetY, Color fill); // Resize canvas and fill with color
void ImageMipmaps(Image *image);                                                                   // Compute all mipmap levels for a provided image
void ImageDither(Image *image, int rBpp, int gBpp, int bBpp, int aBpp);                            // Dither image data to 16bpp or lower (Floyd-Steinberg dithering)
Rectangle GetImageAlphaBorder(Image image, float threshold);                                       // Get image alpha border rectangle
Image ImageFromChannel(Image image, int selectedChannel);                                          // Create an image from a selected channel of another image (GRAYSCALE)
void ImageKernelConvolution(Image *image, const float *kernel, int kernelSize);                    // Apply custom square convolution kernel to image
```

| Метод C API | В raylib-cs 6.0.0 | Статус |
|---|---|---|
| `LoadImageRaw` | есть (`string` и `SByte*`; `Image LoadImageRaw(string, int, int, PixelFormat, int)`) | **planned** |
| `LoadImageAnim` | есть (`string` + `out int frames`; `SByte*` + `int*`) | **planned** |
| `ImageText` | есть (`string` и `SByte*`) | **planned** |
| `ImageTextEx` | есть (`string` и `SByte*`) | **planned** (зависит от `Font` из 008) |
| `ExportImageAsCode` | есть (`string` и `SByte*`) | **planned** |
| `ImageFormat` | есть (`Image&` и `Image*`) | **planned** |
| `ImageToPOT` | есть (`Image&` и `Image*`) | **planned** |
| `ImageAlphaCrop` | есть (`Image&` и `Image*`) | **planned** |
| `ImageAlphaClear` | есть (`Image&` и `Image*`) | **planned** |
| `ImageAlphaMask` | есть (`Image&` и `Image*`) | **planned** |
| `ImageAlphaPremultiply` | есть (`Image&` и `Image*`) | **planned** |
| `ImageBlurGaussian` | есть (`Image&` и `Image*`) | **planned** |
| `ImageResizeCanvas` | есть (`Image&` и `Image*`) | **planned** |
| `ImageMipmaps` | есть (`Image&` и `Image*`) | **planned** |
| `ImageDither` | есть (`Image&` и `Image*`) | **planned** |
| `GetImageAlphaBorder` | есть | **planned** |
| `ImageFromChannel` | нет | **out-of-scope**: отсутствует в биндинге 6.0.0 |
| `ImageKernelConvolution` | нет | **out-of-scope**: отсутствует в биндинге 6.0.0 |

### Рисование на Image

```c
void ImageClearBackground(Image *dst, Color color);                                                // Clear image background with given color
void ImageDrawPixelV(Image *dst, Vector2 position, Color color);                                   // Draw pixel within an image (Vector version)
void ImageDrawLineV(Image *dst, Vector2 start, Vector2 end, Color color);                          // Draw line within an image (Vector version)
void ImageDrawCircleV(Image *dst, Vector2 center, int radius, Color color);                        // Draw a filled circle within an image (Vector version)
void ImageDrawCircleLines(Image *dst, int centerX, int centerY, int radius, Color color);          // Draw circle outline within an image
void ImageDrawCircleLinesV(Image *dst, Vector2 center, int radius, Color color);                   // Draw circle outline within an image (Vector version)
void ImageDrawRectangleV(Image *dst, Vector2 position, Vector2 size, Color color);                 // Draw rectangle within an image (Vector version)
void ImageDrawRectangleRec(Image *dst, Rectangle rec, Color color);                                // Draw rectangle within an image
void ImageDrawRectangleLines(Image *dst, Rectangle rec, int thick, Color color);                   // Draw rectangle lines within an image
void ImageDrawTextEx(Image *dst, Font font, const char *text, Vector2 position, float fontSize, float spacing, Color tint); // Draw text (custom sprite font) within an image (destination)
void ImageDrawTriangle(Image *dst, Vector2 v1, Vector2 v2, Vector2 v3, Color color);               // Draw triangle within an image
void ImageDrawTriangleEx(Image *dst, Vector2 v1, Vector2 v2, Vector2 v3, Color c1, Color c2, Color c3); // Draw triangle with interpolated colors within an image
void ImageDrawTriangleLines(Image *dst, Vector2 v1, Vector2 v2, Vector2 v3, Color color);          // Draw triangle outline within an image
void ImageDrawTriangleFan(Image *dst, const Vector2 *points, int pointCount, Color color);          // Draw a triangle fan defined by points within an image (first vertex is the center)
void ImageDrawTriangleStrip(Image *dst, const Vector2 *points, int pointCount, Color color);        // Draw a triangle strip defined by points within an image
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `ImageClearBackground` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawPixelV` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawLineV` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawCircleV` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawCircleLines` | есть | **только `Image*`** (нет `Image&`) | **planned** через локальную копию и `fixed` |
| `ImageDrawCircleLinesV` | есть | **только `Image*`** (нет `Image&`) | **planned** через локальную копию и `fixed` |
| `ImageDrawRectangleV` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawRectangleRec` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawRectangleLines` | есть | `Image&` и `Image*` | **planned** |
| `ImageDrawTextEx` | есть | ref-перегрузка: `(Image&, Font, string, Vector2, int fontSize, float spacing, Color)` | **planned** (зависит от `Font` из 008) |
| `ImageDrawTriangle*` (`Triangle`, `TriangleEx`, `TriangleLines`, `TriangleFan`, `TriangleStrip`) | нет | — | **out-of-scope**: отсутствуют в биндинге 6.0.0 |

### Пиксельные данные, экспорт и обновление текстуры

```c
Color *LoadImageColors(Image image);                                                               // Load color data from image as a Color array (RGBA - 32bit)
Color *LoadImagePalette(Image image, int maxPaletteSize, int *colorCount);                         // Load colors palette from image as a Color array (RGBA - 32bit)
void UnloadImageColors(Color *colors);                                                             // Unload color data loaded with LoadImageColors()
void UnloadImagePalette(Color *colors);                                                            // Unload colors palette loaded with LoadImagePalette()
unsigned char *ExportImageToMemory(Image image, const char *fileType, int *fileSize);              // Export image to memory buffer, memory must be MemFree()
Color GetPixelColor(void *srcPtr, int format);                                                     // Get Color from a source pixel pointer of certain format
void SetPixelColor(void *dstPtr, Color color, int format);                                         // Set color formatted into destination pixel pointer
int GetPixelDataSize(int width, int height, int format);                                           // Get pixel data size in bytes for certain format
void UpdateTextureRec(Texture2D texture, Rectangle rec, const void *pixels);                       // Update GPU texture rectangle with new data (pixels and rec should fit in texture)
```

| Метод C API | В raylib-cs 6.0.0 | Статус |
|---|---|---|
| `LoadImageColors` | есть (`Color* LoadImageColors(Image)`) | **planned** (копирование, затем `UnloadImageColors`) |
| `LoadImagePalette` | есть (`Color* LoadImagePalette(Image, int, int*)`) | **planned** (копирование, затем `UnloadImagePalette`) |
| `UnloadImageColors` | есть | **internal**: вызывается обёрткой в `finally` |
| `UnloadImagePalette` | есть | **internal**: вызывается обёрткой в `finally` |
| `ExportImageToMemory` | есть | **planned**: `Char* ExportImageToMemory(Image, SByte*, Int32*)`; тип `Char*` — особенность биндинга, читать как байты, освобождать `MemFree` |
| `GetPixelColor` | есть (`Color GetPixelColor(void*, PixelFormat)`) | **out-of-scope**: требует сырого `void*`; безопасного пиксельного буфера пока нет |
| `SetPixelColor` | есть (`void SetPixelColor(void*, Color, PixelFormat)`) | **out-of-scope**: требует сырого `void*`; см. альтернативы ниже |
| `GetPixelDataSize` | есть | **planned** |
| `UpdateTextureRec` | есть (generic `T[]`, `ReadOnlySpan<T>`, `void*`) | **planned**; требует окна и валидной текстуры |

## Контракт OneScript

### Общие правила

- Планируемые методы объявляются в `src/raylibos/Raylibos.cs` через `[ContextMethod("РусскоеИмя", "EnglishName")]`; **English alias** равен имени raylib-cs.
- **Русское имя** выбирается при реализации и проверяется на занятость; ниже — кандидаты-предложения.
- `Image` передаётся как `ImageWrapper` (через `COMWrapperContext.MarshalIValue`); новый `Image` возвращается новым `ImageWrapper`.
- Мутаторы (`Image *image`, `Image *dst`): локальная копия `Image`, вызов ref-перегрузки (или pointer-перегрузки для `ImageDrawCircleLines*`), запись результата обратно в `ImageWrapper.Image`.
- `PixelFormat` принимается целым числом и приводится к `Raylib_cs.PixelFormat`; допустимые значения — по raylib 5.5, обёртка не валидирует.
- `Color`, `Vector2`, `Rectangle` — существующие типы и преобразования; `Font` — тип из направления 008.
- Сырые указатели не возвращаются и не принимаются в публичном API; бинарные данные — `ДвоичныеДанные`, массивы цветов — `Массив` из `Color`.

### Планируемые методы

| C API / English alias | Предлагаемое русское имя | Аргументы OneScript | Результат | Примечания |
|---|---|---|---|---|
| `ImageAlphaCrop` | `ОбрезатьИзображениеПоАльфе` | `image: Изображение`, `threshold: Число` | нет | Мутирует; первый небольшой шаг |
| `ImageAlphaClear` | `ОчиститьАльфуИзображения` | `image: Изображение`, `color: Color`, `threshold: Число` | нет | Мутирует |
| `ImageAlphaMask` | `НаложитьМаскуНаИзображение` | `image: Изображение`, `alphaMask: Изображение` | нет | Маска не выгружается; тот же объект в качестве маски не рекомендуется |
| `ImageAlphaPremultiply` | `ПремультиплицироватьАльфу` | `image: Изображение` | нет | Мутирует |
| `GetImageAlphaBorder` | `ГраницаАльфыИзображения` | `image: Изображение`, `threshold: Число` | `Rectangle` | Не мутирует |
| `LoadImageRaw` | `ЗагрузитьИзображениеRAW` | `fileName: Строка`, `width: Число`, `height: Число`, `format: Число`, `headerSize: Число` | `Изображение` | Проверять `ИзображениеГотово`; невалидное не выгружать |
| `LoadImageAnim` | `ЗагрузитьАнимацию` | `fileName: Строка` | `Структура` с полями `Изображение`, `Кадров` | При ошибке — невалидное изображение и `0` кадров |
| `ImageText` | `ИзображениеСТекстом` | `text: Строка`, `fontSize: Число`, `color: Color` | `Изображение` | Стандартный шрифт; кириллица не гарантируется |
| `ImageTextEx` | `ИзображениеСШрифтом` | `font: Font`, `text: Строка`, `fontSize: Число`, `spacing: Число`, `tint: Color` | `Изображение` | Зависит от `Font` (008); шрифт не выгружается |
| `ExportImageAsCode` | `ЭкспортироватьИзображениеВКод` | `image: Изображение`, `fileName: Строка` | `Булево` | Создаёт файл; `Истина` при успехе |
| `ImageFormat` | `УстановитьФорматИзображения` | `image: Изображение`, `newFormat: Число` | нет | Мутирует |
| `ImageToPOT` | `ПривестиИзображениеКСтепениДвойки` | `image: Изображение`, `fill: Color` | нет | Мутирует; каноническое английское имя — `ImageToPOT` |
| `ImageBlurGaussian` | `РазмытьИзображениеПоГауссу` | `image: Изображение`, `blurSize: Число` | нет | Мутирует |
| `ImageResizeCanvas` | `ИзменитьРазмерХолстаИзображения` | `image: Изображение`, `newWidth: Число`, `newHeight: Число`, `offsetX: Число`, `offsetY: Число`, `fill: Color` | нет | Мутирует |
| `ImageMipmaps` | `ПостроитьМипмапыИзображения` | `image: Изображение` | нет | Мутирует |
| `ImageDither` | `ДизеритьИзображение` | `image: Изображение`, `rBpp: Число`, `gBpp: Число`, `bBpp: Число`, `aBpp: Число` | нет | Мутирует |
| `ImageClearBackground` | `ОчиститьИзображениеФоном` | `dst: Изображение`, `color: Color` | нет | Мутирует |
| `ImageDrawPixelV` | `НарисоватьПиксельНаИзображении` | `dst: Изображение`, `position: Vector2`, `color: Color` | нет | Мутирует |
| `ImageDrawLineV` | `НарисоватьЛиниюНаИзображении` | `dst: Изображение`, `start: Vector2`, `end: Vector2`, `color: Color` | нет | Мутирует |
| `ImageDrawCircleV` | `НарисоватьКругНаИзображении` | `dst: Изображение`, `center: Vector2`, `radius: Число`, `color: Color` | нет | Мутирует |
| `ImageDrawCircleLines` | `НарисоватьКругЛиниюНаИзображении` | `dst: Изображение`, `centerX: Число`, `centerY: Число`, `radius: Число`, `color: Color` | нет | Pointer-only перегрузка в биндинге |
| `ImageDrawCircleLinesV` | `НарисоватьКругЛиниюВекторНаИзображении` | `dst: Изображение`, `center: Vector2`, `radius: Число`, `color: Color` | нет | Pointer-only перегрузка в биндинге |
| `ImageDrawRectangleV` | `НарисоватьПрямоугольникНаИзображении` | `dst: Изображение`, `position: Vector2`, `size: Vector2`, `color: Color` | нет | Мутирует |
| `ImageDrawRectangleRec` | `НарисоватьПрямоугольникRecНаИзображении` | `dst: Изображение`, `rec: Rectangle`, `color: Color` | нет | Мутирует |
| `ImageDrawRectangleLines` | `НарисоватьПрямоугольникЛиниюНаИзображении` | `dst: Изображение`, `rec: Rectangle`, `thick: Число`, `color: Color` | нет | Мутирует |
| `ImageDrawTextEx` | `НарисоватьТекстНаИзображении` | `dst: Изображение`, `font: Font`, `text: Строка`, `position: Vector2`, `fontSize: Число`, `spacing: Число`, `tint: Color` | нет | `fontSize` в ref-перегрузке — `int`; зависит от `Font` (008) |
| `LoadImageColors` | `ПолучитьЦветаИзображения` | `image: Изображение` | `Массив` из `Color` | Длина `width × height`; нативная память освобождается в `finally` |
| `LoadImagePalette` | `ПолучитьПалитруИзображения` | `image: Изображение`, `maxPaletteSize: Число` | `Массив` из `Color` | Длина — фактическое число цветов; память освобождается в `finally` |
| `ExportImageToMemory` | `ЭкспортироватьИзображениеВПамять` | `image: Изображение`, `fileType: Строка` | `ДвоичныеДанные` | Копия `fileSize` байт; `MemFree` в `finally`; пустые данные при ошибке |
| `GetPixelDataSize` | `РазмерПиксельныхДанных` | `width: Число`, `height: Число`, `format: Число` | `Число` | Без ресурсов |
| `UpdateTextureRec` | `ОбновитьОбластьТекстуры` | `texture: Texture2D`, `rec: Rectangle`, `pixels: ДвоичныеДанные` | нет | Требует окна; буфер и прямоугольник должны соответствовать текстуре |

### Владение ресурсами и граничные случаи

- **Изображения**: вызывающий загружает/создаёт изображение, проверяет `ИзображениеГотово` и выгружает его ровно один раз через существующий `ВыгрузитьИзображение`. Мутаторы не выгружают старое и не создают новое изображение; они обновляют `ImageWrapper.Image`. При ошибке загрузки невалидное изображение не выгружается.
- **Маска**: `ImageAlphaMask` не выгружает и не изменяет маску; при передаче одного и того же объекта как изображения и маски поведение не гарантируется.
- **`Font`**: `ImageTextEx`/`ImageDrawTextEx` не выгружают и не изменяют шрифт; стандартный шрифт нельзя выгружать через `UnloadFont`; для кириллицы нужен шрифт с глифами.
- **Пиксельные массивы**: `LoadImageColors` возвращает копию `width × height` цветов (порядок строк — как в raylib), `LoadImagePalette` — копию палитры; нативная память освобождается сразу после копирования в `finally`. `UnloadImageColors`/`UnloadImagePalette` не публикуются, чтобы исключить двойное освобождение.
- **`ExportImageToMemory`**: возвращает `ДвоичныеДанные`; память, выделенная raylib, освобождается `MemFree` в `finally`; при нулевом указателе возвращаются пустые данные. Из-за объявления `Char*` в raylib-cs 6.0.0 байты читаются как `byte*` до `fileSize`, а не как UTF-16.
- **`UpdateTextureRec`**: требует инициализированного окна и загруженной текстуры; длина `pixels` должна покрывать `rec.width × rec.height × размер пикселя`, а `rec` — помещаться в текстуру. Обёртка не проверяет эти условия; нарушение может привести к чтению чужой памяти или некорректной отрисовке. Текстура не выгружается; владелец — вызывающий.
- **Pointer-only перегрузки**: `ImageDrawCircleLines` и `ImageDrawCircleLinesV` вызываются через локальную копию `Image` и `fixed (Image* ptr = &copy)`; указатель не покидает вызов. Остальные мутаторы используют `ref`-перегрузку (`Image&`).
- **`ImageDrawTextEx`**: ref-перегрузка принимает `fontSize` как `int` (в C API — `float`); контракт следует raylib-cs 6.0.0.
- **`GetImageAlphaBorder`**: для полностью прозрачного/непрозрачного изображения возвращается прямоугольник по правилам raylib; тест фиксирует фактическое значение.
- **Ошибки типов**: неверный тип аргумента даёт исключение OneScript при маршалинге; процесс не должен падать.

### Вне объёма и альтернативы

- **Отсутствуют в raylib-cs 6.0.0**: `ImageFromChannel`, `ImageKernelConvolution`, `ImageDrawTriangle`, `ImageDrawTriangleEx`, `ImageDrawTriangleLines`, `ImageDrawTriangleFan`, `ImageDrawTriangleStrip` — не оборачиваются. Нативная raylib 5.5 экспортирует эти символы, а в `Raylibos.cs` есть прецедент `DllImport`-фолбэка, но это отдельное решение (новый `DllImport`, тесты маршалинга, обновление контракта).
- **`GetPixelColor`/`SetPixelColor`**: требуют `void*` и формат пикселя; безопасного типа пиксельного буфера в текущем API нет. Не оборачиваются до появления такого типа. Чтение пикселя `Image` покрывается `GetImageColor` (006), запись — `ImageDrawPixel`/`ImageDrawPixelV` (006/015); при необходимости произвольного формата доступны `ImageFormat` + `LoadImageColors`/`ExportImageToMemory`.
- **Не дублируются**: базовая работа с `Image` (006) — `LoadImage`, `ExportImage`, `ImageCopy`, `ImageFromImage`, `ImageCrop`, `ImageResize*`, `ImageFlip*`, `ImageRotate*`, `ImageColor*`, `ImageDraw`, `ImageDrawText`, `GetImageColor`, `GenImage*`; текстуры и `UpdateTexture`/`SetTextureFilter`/`SetTextureWrap`/`GenTextureMipmaps` (007). `UnloadImageColors`/`UnloadImagePalette` — внутренние.

## Проверка контракта

- Наличие в биндинге: `grep -n "LoadImageRaw\|LoadImageAnim\|ImageAlpha\|ImageBlur\|ImageResizeCanvas\|ImageMipmaps\|ImageDither\|GetImageAlphaBorder\|ImageDraw\|LoadImageColors\|LoadImagePalette\|ExportImageToMemory\|GetPixelDataSize\|UpdateTextureRec" ~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`; отсутствие `ImageFromChannel`/`ImageKernelConvolution`/`ImageDrawTriangle*` подтверждается тем же поиском и рефлексией.
- До реализации: `grep -n` по `src/raylibos/Raylibos.cs` не находит планируемых имён и `ContextMethod` с ними.
- После реализации: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check` и запуск `src/testImageAlpha.os`, `src/testImageIo.os`, `src/testImageDrawEx.os`, `src/testImagePixels.os` (код 0, строки `...: OK`) и `src/testTextureUpdate.os` (с окном); `grep` подтверждает отсутствие вне-объёмных методов.
