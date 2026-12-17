# Public API Contract: Работа с Image (CPU)

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы и `ImageWrapper`) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и рефлексии сборки; окончательная проверка — `dotnet build src/raylibos/Raylibos.csproj`.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы `ImageWrapper`, `LoadImage`, `IsImageReady`, процедурные генераторы, `LoadTextureFromImage`, `UnloadImage`; 29 методов из списка карточки открыты. Русские имена новых методов выбираются при реализации; английские alias равны именам raylib-cs.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления и сгруппированы как в карточке. Все перечисленные функции присутствуют в raylib-cs 6.0.0; для C-мутаторов с `Image *image` биндинг предоставляет перегрузки `ref Image`.

### Загрузка/экспорт (высокий приоритет внутри этой задачи)

```c
Image LoadImage(const char *fileName);
Image LoadImageFromMemory(const char *fileType, const unsigned char *fileData, int dataSize); // низкий приоритет — нужен доступ к байтам из OneScript
Image LoadImageFromTexture(Texture2D texture);
Image LoadImageFromScreen(void);
bool IsImageReady(Image image); // имя метода raylib-cs 6.0.0
bool ExportImage(Image image, const char *fileName);
Image GenImageColor(int width, int height, Color color);
Image GenImageText(int width, int height, const char *text);
```

### Модификация (среднее)

```c
Image ImageCopy(Image image);
Image ImageFromImage(Image image, Rectangle rec);
void ImageCrop(Image *image, Rectangle crop);
void ImageResize(Image *image, int newWidth, int newHeight);
void ImageResizeNN(Image *image, int newWidth, int newHeight);
void ImageFlipVertical(Image *image);
void ImageFlipHorizontal(Image *image);
void ImageRotate(Image *image, int degrees);
void ImageRotateCW(Image *image);
void ImageRotateCCW(Image *image);
void ImageColorTint(Image *image, Color color);
void ImageColorInvert(Image *image);
void ImageColorGrayscale(Image *image);
void ImageColorContrast(Image *image, float contrast);
void ImageColorBrightness(Image *image, int brightness);
void ImageColorReplace(Image *image, Color color, Color replace);
Color GetImageColor(Image image, int x, int y);
```

### Рисование на изображении (низкое, по запросу)

```c
void ImageDrawPixel(Image *dst, int posX, int posY, Color color);
void ImageDrawLine(Image *dst, int startPosX, int startPosY, int endPosX, int endPosY, Color color);
void ImageDrawCircle(Image *dst, int centerX, int centerY, int radius, Color color);
void ImageDrawRectangle(Image *dst, int posX, int posY, int width, int height, Color color);
void ImageDraw(Image *dst, Image src, Rectangle srcRec, Rectangle dstRec, Color tint);
void ImageDrawText(Image *dst, const char *text, int posX, int posY, int fontSize, Color color);
```

Остальные `ImageDraw*`-варианты и `ImageDrawTextEx` в объём этой спецификации не входят и запланированы в [015-advanced-image-pixel-buffers](../../015-advanced-image-pixel-buffers/spec.md); там же — расширенная обработка альфы, RAW/анимированных Image и палитр. Эти методы также пока не обёрнуты.

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod]`/`[ContextClass]` в `src/raylibos/Raylibos.cs`; они не переименовываются.

### Тип изображения

| Элемент | Русское имя | Английское имя | Примечание |
|---|---|---|---|
| Класс | `Изображение` | `Image` | `ImageWrapper : AutoContext<ImageWrapper>`, свойство `Image` |
| Свойство/метод | `Ширина()` | `Width` | ширина в пикселях |
| Свойство/метод | `Высота()` | `Height` | высота в пикселях |

### Загрузка, генерация и освобождение (реализованы)

| C-функция (English alias) | Русское имя | Аргументы → результат |
|---|---|---|
| `LoadImage` | `ЗагрузитьИзображение` | `(string fileName)` → `Изображение` (`ImageWrapper`); окно не требуется |
| `IsImageReady` | `ИзображениеГотово` | `(Изображение)` → `Булево`; fallback на нативную `IsImageValid` |
| `GenImageGradientLinear` | `ГенерироватьГрадиентЛинейный` | `(width, height, direction, Color top, Color bottom)` → `Изображение` |
| `GenImageGradientRadial` | `ГенерироватьГрадиентРадиальный` | `(width, height, spread, Color inner, Color outer)` → `Изображение` |
| `GenImageGradientSquare` | `ГенерироватьГрадиентКвадратный` | `(width, height, direction, Color inner, Color outer)` → `Изображение` |
| `GenImageChecked` | `ГенерироватьШахматный` | `(width, height, checksX, checksY, Color col1, Color col2)` → `Изображение` |
| `GenImageWhiteNoise` | `ГенерироватьБелыйШум` | `(width, height, factor)` → `Изображение` |
| `GenImagePerlinNoise` | `ГенерироватьШумПерлина` | `(width, height, offsetX, offsetY, scale)` → `Изображение` |
| `GenImageCellular` | `ГенерироватьКлеточный` | `(width, height, tileSize)` → `Изображение` |
| `LoadTextureFromImage` | `ЗагрузитьТекстуруИзИзображения` | `(Изображение)` → `Texture2D` (GPU); окно требуется |
| `UnloadImage` | `ВыгрузитьИзображение` | `(Изображение)` → `void`; освобождает CPU-ресурс |

## Контракт OneScript: планируемые методы

Русское имя **выбирается при реализации** и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. После выбора пары вносятся в эту таблицу и в `README.md`.

### Загрузка, создание и экспорт

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `LoadImageFromMemory` | планируется | выбирается при реализации | `(string fileType, ДвоичныеДанные fileData)` → `Изображение`; `fileType` — расширение с точкой (например, `.png`); окно не требуется |
| `LoadImageFromTexture` | планируется | выбирается при реализации | `(Texture2D texture)` → `Изображение`; требует окно и валидную текстуру |
| `LoadImageFromScreen` | планируется | выбирается при реализации | `()` → `Изображение`; требует окно |
| `ExportImage` | планируется | выбирается при реализации | `(Изображение image, string fileName)` → `Булево`; окно не требуется |
| `GenImageColor` | планируется | выбирается при реализации | `(int width, int height, Color color)` → `Изображение` |
| `GenImageText` | планируется | выбирается при реализации | `(int width, int height, string text)` → `Изображение` |

### Модификация

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `ImageCopy` | планируется | выбирается при реализации | `(Изображение image)` → новое `Изображение` |
| `ImageFromImage` | планируется | выбирается при реализации | `(Изображение image, Rectangle rec)` → новое `Изображение` |
| `ImageCrop` | планируется | выбирается при реализации | `(Изображение image, Rectangle crop)` → `void`; изменяет переданное изображение |
| `ImageResize` | планируется | выбирается при реализации | `(Изображение image, int newWidth, int newHeight)` → `void`; изменяет переданное изображение |
| `ImageResizeNN` | планируется | выбирается при реализации | `(Изображение image, int newWidth, int newHeight)` → `void`; изменяет переданное изображение |
| `ImageFlipVertical` | планируется | выбирается при реализации | `(Изображение image)` → `void` |
| `ImageFlipHorizontal` | планируется | выбирается при реализации | `(Изображение image)` → `void` |
| `ImageRotate` | планируется | выбирается при реализации | `(Изображение image, int degrees)` → `void`; осмысленны 90/180/270 |
| `ImageRotateCW` | планируется | выбирается при реализации | `(Изображение image)` → `void` |
| `ImageRotateCCW` | планируется | выбирается при реализации | `(Изображение image)` → `void` |
| `ImageColorTint` | планируется | выбирается при реализации | `(Изображение image, Color color)` → `void` |
| `ImageColorInvert` | планируется | выбирается при реализации | `(Изображение image)` → `void` |
| `ImageColorGrayscale` | планируется | выбирается при реализации | `(Изображение image)` → `void` |
| `ImageColorContrast` | планируется | выбирается при реализации | `(Изображение image, float contrast)` → `void` |
| `ImageColorBrightness` | планируется | выбирается при реализации | `(Изображение image, int brightness)` → `void` |
| `ImageColorReplace` | планируется | выбирается при реализации | `(Изображение image, Color color, Color replace)` → `void` |
| `GetImageColor` | планируется | выбирается при реализации | `(Изображение image, int x, int y)` → `Color`; вне границ — нулевой цвет |

### Рисование на изображении

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `ImageDrawPixel` | планируется | выбирается при реализации | `(Изображение dst, int posX, int posY, Color color)` → `void` |
| `ImageDrawLine` | планируется | выбирается при реализации | `(Изображение dst, int startX, int startY, int endX, int endY, Color color)` → `void` |
| `ImageDrawCircle` | планируется | выбирается при реализации | `(Изображение dst, int centerX, int centerY, int radius, Color color)` → `void` |
| `ImageDrawRectangle` | планируется | выбирается при реализации | `(Изображение dst, int posX, int posY, int width, int height, Color color)` → `void` |
| `ImageDraw` | планируется | выбирается при реализации | `(Изображение dst, Изображение src, Rectangle srcRec, Rectangle dstRec, Color tint)` → `void`; `src` не изменяется |
| `ImageDrawText` | планируется | выбирается при реализации | `(Изображение dst, string text, int posX, int posY, int fontSize, Color color)` → `void`; стандартный шрифт |

## Преобразования аргументов и результата

- `Image` во всех публичных методах передаётся как `Изображение` (`ImageWrapper`): обёртка получается через `(ImageWrapper)COMWrapperContext.MarshalIValue(image)` — так уже сделано в `LoadTextureFromImage` и `UnloadImage`.
- **Мутаторы** (`ImageCrop`, `ImageResize`, `ImageResizeNN`, отражения, повороты, цветовые операции, `ImageDraw*`): локальная копия `wrapper.Image` передаётся в `ref`-перегрузку raylib-cs, после вызова результат присваивается обратно в `wrapper.Image`. Это обязательно, потому что raylib может перераспределить буфер пикселей и изменить ширину/высоту; без записи обратно вызывающий не увидит изменений, а старый буфер может утечь или остаться невалидным.
- **Новые изображения** (`LoadImage`, `LoadImageFromMemory`, `LoadImageFromTexture`, `LoadImageFromScreen`, `GenImageColor`, `GenImageText`, `ImageCopy`, `ImageFromImage`): возвращаются как `new ImageWrapper { Image = image }`; для `GenImageColor`/`GenImageText`/`ImageCopy`/`ImageFromImage` это новые независимые буферы.
- `Color`, `Vector2`, `Rectangle`, `Texture2D` преобразуются существующими `IValueTo*`-методами; дробные аргументы (`contrast`) — через `IValueToFloat`, целые (`newWidth`, `degrees`, `brightness`, координаты) — `int`.
- `LoadImageFromMemory`: `ДвоичныеДанные` (`BinaryDataContext`) читаются через `OpenStreamForRead()` в `byte[]`; вызывается управляемая перегрузка `LoadImageFromMemory(string fileType, byte[] fileData)`. Некорректный тип аргумента — ошибка типа OneScript.
- `ExportImage` возвращает `bool` → `Булево`; `GetImageColor` возвращает `Color` через `COMWrapperContext.Create`.
- `ImageDraw` принимает два `Изображение`: `dst` изменяется, `src` только читается; `tint` применяется к копируемому фрагменту.

## Владение ресурсами

- Каждое успешно созданное или загруженное изображение освобождается вызывающим ровно один раз через `ВыгрузитьИзображение`/`UnloadImage`.
- `ImageCopy` и `ImageFromImage` создают **новое** изображение с собственным буфером; его нельзя использовать вместо изменения исходного без освобождения старого ресурса. Изменение копии не влияет на оригинал; выгрузка одного не выгружает другое.
- `ImageCrop`/`ImageResize`/повороты/цветовые операции/`ImageDraw*` освобождают старый внутренний буфер в raylib и заменяют его новым; отдельно освобождать промежуточные буферы не нужно — достаточно один раз выгрузить итоговое изображение.
- Неудачная загрузка (`IsImageReady` вернул `Ложь`) не создала нативный ресурс: такое изображение не выгружается.
- `LoadTextureFromImage` создаёт независимый GPU-ресурс; после этого CPU-изображение можно выгрузить, не затрагивая текстуру. Текстура выгружается отдельно через `ВыгрузитьТекстуру`.
- Публичные методы не возвращают сырые указатели и не требуют ручного освобождения массивов/буферов.

## Граничные случаи

- `ExportImage` при недоступном пути/неподдерживаемом формате возвращает `Ложь`; исходное изображение остаётся валидным.
- `ImageCrop`/`ImageFromImage` с прямоугольником вне границ, `ImageResize`/`ImageResizeNN` с нулевым или отрицательным размером — поведение raylib, обёртка не валидирует; передавайте корректные значения.
- `ImageRotate`: поддерживаются 90/180/270; для 90 и 270 ширина и высота меняются местами; для остальных значений поведение raylib не гарантируется. `ImageRotateCW`/`CCW` эквивалентны повороту на 90°.
- `GetImageColor` вне границ возвращает нулевой цвет `(0, 0, 0, 0)` без исключения.
- `ImageDraw*` за пределами изображения: выход за границы обрезается/игнорируется raylib; исключение не бросается.
- `ImageDrawText` использует стандартный шрифт raylib; `ImageDrawTextEx` и пользовательские шрифты — вне объёма.
- `LoadImageFromTexture` требует валидную текстуру и окно; `LoadImageFromScreen` — окно; при отсутствии окна поведение raylib не поддерживается.
- `LoadImageFromMemory`: `fileType` передаётся с точкой (`.png`); неверный формат/повреждённые данные дают изображение, для которого `IsImageReady` вернёт `Ложь`; такое изображение не выгружается.

## Вне объёма

- Расширенная обработка изображений: `ImageAlphaCrop`, `ImageAlphaClear`, `ImageAlphaMask`, `ImageAlphaPremultiply`, `ImageBlend`, `ImageBlurGaussian`, `ImageKernelConvolution`, `ImageFormat`, `ImageToPOT`, `ImageResizeCanvas`, `LoadImageRaw`, `LoadImageAnim`, `LoadImageSvg`, `LoadImagePalette`, `LoadImageColors`, `ExportImageAsCode`, `ExportImageToMemory` и др. — [015-advanced-image-pixel-buffers](../../015-advanced-image-pixel-buffers/spec.md).
- Остальные `ImageDraw*`-варианты (`ImageDrawPixelV`, `ImageDrawLineV`, `ImageDrawCircleV`, `ImageDrawCircleLines`, `ImageDrawCircleLinesV`, `ImageDrawRectangleV`, `ImageDrawRectangleRec`, `ImageDrawRectangleLines`, `ImageDrawTextEx`) — [015-advanced-image-pixel-buffers](../../015-advanced-image-pixel-buffers/spec.md).
- Пользовательские шрифты и Unicode-глифы — [008-fonts-text](../../008-fonts-text/spec.md) и [016-unicode-glyphs-font-atlas](../../016-unicode-glyphs-font-atlas/spec.md).
- Среди 31 C-функции старой карточки отсутствующих в raylib-cs 6.0.0 нет; обновление зависимости не требуется.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная визуальная приёмка.
