# Implementation Plan: Работа с Image (CPU)

**Branch**: `006-image-cpu` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/006-image-cpu/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить контракт `Рейлиб`/`Raylib` методами работы с `Image` в CPU-памяти: экспорт, генерация цвета/текста, загрузка из памяти/текстуры/экрана, модификация изображения и рисование на нём. Загрузка из файла, проверка готовности, процедурные генераторы, `LoadTextureFromImage` и `UnloadImage` уже реализованы и сохраняются. Ключевая техническая особенность — мутаторы `Image *image` должны записывать изменённую структуру обратно в `ImageWrapper.Image`, а новые изображения — возвращаться отдельными `ImageWrapper` с контрактом владения.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary (в том числе тип `ДвоичныеДанные`).

**Storage**: файловая система для `LoadImage`/`ExportImage`; тестовые экспорты пишутся во временный каталог и удаляются. Новые ассеты не требуются: используется существующий `resources/raylib_logo.png`.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build`, `oscript -check`, `src/testImageLoad.os` и новый `src/testImageExport.os` (без окна), оконные `src/testImageSources.os`, `src/testImageManipulation.os`, `src/testImageDraw.os` с авто-закрытием, существующий `src/testTextureGen.os`; ручная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС с OpenGL для оконных демо; загрузка из файла, генерация, экспорт, модификация и рисование на изображении — без окна; `LoadImageFromTexture`/`LoadImageFromScreen` — после `ИнициализацияОкна`.

**Project Type**: библиотека (внешняя компонента OneScript) + примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; операции выполняются на CPU средствами raylib; размеры изображений в тестах — до 256×256 (для `testTextureGen.os` — 800×450, без изменений).

**Constraints**: не возвращать сырые указатели; мутаторы обязаны менять переданный объект `Изображение`; каждое изображение освобождается ровно один раз; версии пакетов и `dependency/` не меняются; существующие имена и `ImageWrapper` неприкосновенны.

**Scale/Scope**: 29 новых методов в `src/raylibos/Raylibos.cs` (загрузка/экспорт/создание, модификация, рисование); 4 новых примера; разделы `README.md`; контракт `contracts/public-api.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. `ImageWrapper` (`Изображение`/`Image`) с `Ширина`/`Высота`, `ЗагрузитьИзображение`/`LoadImage`, `ИзображениеГотово`/`IsImageReady`, `ВыгрузитьИзображение`/`UnloadImage`, `ЗагрузитьТекстуруИзИзображения`/`LoadTextureFromImage` и генераторы сохраняются. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английский alias равен имени raylib-cs; `Image` остаётся `ImageWrapper : AutoContext<ImageWrapper>`, а не `COMWrapperContext`. Мутаторы меняют объект вызывающего, новые изображения возвращаются отдельными обёртками.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Все 31 C-функция старой карточки присутствуют в raylib-cs 6.0.0 (проверено XML и рефлексией); мутаторы имеют перегрузки `ref Image`, `ExportImage` и `GenImageText` — управляемые перегрузки со `string`, `LoadImageFromMemory` — перегрузку `(string, byte[])`. Новых зависимостей не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Экспорт и модификация проверяются без окна (`testImageLoad`, `testImageExport`); визуальные сценарии — оконными демо с авто-закрытием; ручные пункты не отмечаются без запуска.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Контракт владения: каждое изображение — ровно одна выгрузка; копии независимы; неудачная загрузка не выгружается; например, двойная выгрузка в тестах исключена. `resources/`, `dependency/` и пакеты не меняются; расширенная обработка — в `015-advanced-image-pixel-buffers`.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется разделами и примерами; `tasks.md` и `Status` отражают фактическое состояние; расхождения карточки (отсутствие `testImageManipulation.os`, уточнение про `IsImageReady`/`IsImageValid`) зафиксированы.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/006-image-cpu/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # ImageWrapper, LoadImage/IsImageReady/UnloadImage, генераторы, новые методы Image
src/testImageLoad.os              # загрузка PNG, проверка размера и отсутствующего файла (существует)
src/testTextureGen.os             # 9 процедурных генераторов (существует)
src/testImageExport.os            # создание, экспорт и повторная загрузка без окна (новый)
src/testImageSources.os           # загрузка из памяти, текстуры и экрана (новый, окно)
src/testImageManipulation.os      # модификация, экспорт, текстура и отрисовка (новый, окно)
src/testImageDraw.os              # рисование на изображении и показ результата (новый, окно)
README.md                         # разделы по изображениям, генераторам и текстурам
specs/manual-checklist.md         # ручная визуальная приёмка
```

**Structure Decision**: одиночный проект-библиотека. `ImageWrapper` и все обёртки `Image` находятся в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; документация — в `README.md`; контракт и приёмка — в каталоге спецификации и `specs/manual-checklist.md`.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs` (строки 11–33, 1478–1571), `src/testImageLoad.os`, `src/testTextureGen.os`, `README.md` и raylib-cs 6.0.0.

**Уже реализовано и подтверждено:**

- `ImageWrapper` (`Изображение`/`Image`) со свойством `Image`, конструктором и `Ширина`/`Width`, `Высота`/`Height` — `src/raylibos/Raylibos.cs:11-33`.
- `ЗагрузитьИзображение`/`LoadImage` — `src/raylibos/Raylibos.cs:1478-1482`; `ИзображениеГотово`/`IsImageReady` — 1484–1500; `ВыгрузитьИзображение`/`UnloadImage` — 1566–1571; `ЗагрузитьТекстуруИзИзображения`/`LoadTextureFromImage` — 1558–1564.
- Генераторы: `ГенерироватьГрадиентЛинейный`/`GenImageGradientLinear`, `ГенерироватьГрадиентРадиальный`/`GenImageGradientRadial`, `ГенерироватьГрадиентКвадратный`/`GenImageGradientSquare`, `ГенерироватьШахматный`/`GenImageChecked`, `ГенерироватьБелыйШум`/`GenImageWhiteNoise`, `ГенерироватьШумПерлина`/`GenImagePerlinNoise`, `ГенерироватьКлеточный`/`GenImageCellular` — `src/raylibos/Raylibos.cs:1502-1556`.
- `src/testImageLoad.os`: загрузка `resources/raylib_logo.png`, проверка 256×256, отсутствующий файл и выгрузка; окно не требуется. `src/testTextureGen.os`: демонстрация генераторов, `LoadTextureFromImage`, выгрузка изображений и текстур.
- `README.md`: загрузка изображения в CPU-память и генераторы (строки 340–365, 417–426), список тестов (549).

**Открыто:** 29 методов из карточки (загрузка из памяти/текстуры/экрана, экспорт, `GenImageColor`/`GenImageText`, все модификаторы, `GetImageColor`, рисование на изображении); примеры `src/testImageSources.os`, `src/testImageManipulation.os`, `src/testImageDraw.os`; документация новых методов.

**Расхождения и уточнения:**

- Карточка упоминает `src/testImageManipulation.os` как отдельный шаг — файла пока нет, он создаётся в этой работе (T018).
- Карточка говорит, что нативная raylib 5.5 экспортирует `IsImageValid` вместо `IsImageReady`, а обёртка поддерживает оба имени. Фактически raylib-cs 6.0.0 объявляет `IsImageReady`, а обёртка при `EntryPointNotFoundException` вызывает нативную `IsImageValid` через `DllImport` (`src/raylibos/Raylibos.cs:48-58, 1484-1500`); поведение сохранено.
- `LoadImageFromScreen` в карточке отнесён к загрузке/экспорту; в примерах raylib он требует окна — это отражено в плане и тестах.
- Расширенная обработка альфы/RAW/анимации/палитр из карточки относится к [015-advanced-image-pixel-buffers](../015-advanced-image-pixel-buffers/spec.md); в задачах этой спецификации её нет.

## Technical Decisions & Constraints

1. **Мутаторы `Image *image`.** В raylib-cs 6.0.0 мутаторы (`ImageCrop`, `ImageResize`, `ImageResizeNN`, `ImageFlipVertical`, `ImageFlipHorizontal`, `ImageRotate`, `ImageRotateCW`, `ImageRotateCCW`, `ImageColorTint`, `ImageColorInvert`, `ImageColorGrayscale`, `ImageColorContrast`, `ImageColorBrightness`, `ImageColorReplace`, `ImageDraw*`) имеют перегрузки с `ref Image`. Они могут перераспределить `image.Data` и изменить `Width`/`Height`, поэтому недостаточно передать копию структуры. В обёртке извлекается `ImageWrapper` (как в `LoadTextureFromImage`/`UnloadImage`: `(ImageWrapper)COMWrapperContext.MarshalIValue(image)`), локальная копия `wrapper.Image` передаётся в `ref`-перегрузку, результат записывается обратно в `wrapper.Image`. Это гарантирует, что вызывающий видит изменение переданного объекта `Изображение`.
2. **Новые изображения.** `LoadImage`, `GenImageColor`, `GenImageText`, `LoadImageFromTexture`, `LoadImageFromScreen`, `LoadImageFromMemory`, `ImageCopy`, `ImageFromImage` возвращают новый `Image`; он оборачивается в `new ImageWrapper { Image = image }` (как в существующих `LoadImage`/генераторах/`GenImageGradientLinear`). `ImageCopy` создаёт новое изображение: его нельзя использовать вместо изменения исходного без освобождения старого ресурса.
3. **`ImageWrapper` и маршалинг.** `Image` передаётся через `ImageWrapper : AutoContext<ImageWrapper>`, а не через `COMWrapperContext.Create()`; остальные структуры (`Color`, `Vector2`, `Rectangle`, `Texture2D`) — существующими `IValueTo*`/`COMWrapperContext.Create`. `ImageWrapper.Image` — свойство; `Ширина`/`Высота` работают с ним.
4. **`LoadImageFromMemory`.** В raylib-cs 6.0.0 есть управляемая перегрузка `LoadImageFromMemory(string fileType, byte[] fileData)`; `fileType` — расширение с точкой (например, `.png`). Из OneScript принимается `ДвоичныеДанные` (`BinaryDataContext`): байты читаются через `OpenStreamForRead()` в `byte[]`. Метод не требует окна. Если передан несовместимый тип, выбрасывается ошибка типа OneScript. Приоритет внутри US1 — низкий; при технической необходимости допускается вынести его отдельным шагом, но он остаётся в объёме.
5. **`ExportImage`.** Принимает `ImageWrapper` и путь; возвращает `bool`; окно не требуется. Формат определяется расширением файла; при ошибке возвращается `Ложь`, изображение остаётся валидным. В тестах файл пишется во временный каталог и удаляется.
6. **`GenImageColor`/`GenImageText`.** `GenImageColor(int, int, Color)`; `GenImageText(int, int, string)` (управляемая перегрузка). Возвращают новые изображения; для текста используется встроенный шрифт raylib.
7. **`LoadImageFromTexture`/`LoadImageFromScreen`.** Требуют инициализированного окна и валидной текстуры/кадра; возвращают новое CPU-изображение, независимое от текстуры. После `LoadTextureFromImage` изображение можно выгрузить, не затрагивая текстуру.
8. **Повороты и геометрия.** `ImageRotate` осмыслен для значений 90/180/270; для 90 и 270 ширина и высота меняются местами; `ImageRotateCW`/`CCW` — повороты на 90°. `ImageCrop`/`ImageFromImage` требуют прямоугольник в границах; `ImageResize`/`ImageResizeNN` — положительные размеры; обёртка не валидирует геометрию, поведение определяется raylib. `GetImageColor` вне границ возвращает нулевой цвет (по реализации raylib).
9. **Рисование на изображении.** `ImageDrawPixel/Line/Circle/Rectangle` рисуют в переданное изображение; выход за границы обрезается/игнорируется raylib. `ImageDraw` копирует фрагмент `src` в `dst` с tint, источник не изменяется. `ImageDrawText` использует стандартный шрифт raylib; `ImageDrawTextEx` и остальные `ImageDraw*`-варианты в объём не входят.
10. **Владение ресурсами.** Каждое успешно созданное/загруженное изображение освобождается ровно один раз; копии и фрагменты независимы; неудачно загруженное изображение не выгружается (ресурс не создан). GPU-текстура, созданная из изображения, освобождается отдельно (`ВыгрузитьТекстуру`), изображение — отдельно (`ВыгрузитьИзображение`). Публичные методы не возвращают сырые указатели и не требуют освобождать промежуточные буферы.
11. **Отсутствующие/отложенные методы.** Все 31 C-функция карточки есть в raylib-cs 6.0.0; отсутствующих среди них нет. Расширенная обработка (альфа, RAW/анимация, палитры, блендинг, свёртки, `ImageFormat`, `ImageToPOT`, `ImageResizeCanvas`, `LoadImageColors`, `ExportImageAsCode/ToMemory`) — [015-advanced-image-pixel-buffers](../015-advanced-image-pixel-buffers/spec.md). Остальные `ImageDraw*`-варианты (`ImageDrawPixelV`, `ImageDrawLineV`, `ImageDrawCircleV`, `ImageDrawCircleLines`, `ImageDrawCircleLinesV`, `ImageDrawRectangleV/Rec/Lines`, `ImageDrawTextEx`) запланированы в [015-advanced-image-pixel-buffers](../015-advanced-image-pixel-buffers/spec.md) и в эту спецификацию не входят.
12. **Имена.** Существующие пары сохраняются; новые русские имена выбираются при реализации и проверяются на занятость; английские alias — имена raylib-cs. До реализации в контракте они помечены как незафиксированные.
13. **Документация и приёмка.** `README.md` обновляется вместе с реализацией; ручные сценарии — `specs/manual-checklist.md` (включая визуальную проверку G5 для генераторов и новых демо). `oscript -check` не считается проверкой поведения.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testImageLoad.os
oscript -check src/testImageExport.os
oscript -check src/testImageSources.os
oscript -check src/testImageManipulation.os
oscript -check src/testImageDraw.os
oscript -check src/testTextureGen.os
```

Ожидаемые результаты:

- `dotnet build` — без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого скрипта.
- `oscript src/testImageLoad.os` — без окна, без исключений (размер 256×256, отсутствующий файл отклонён).
- `oscript src/testImageExport.os` — без окна, без исключений; временный PNG создан, повторно загружен, удалён.
- `oscript src/testImageSources.os` — окно создаётся и закрывается автоматически; изображения из памяти, текстуры и экрана загружены и выгружены.
- `oscript src/testImageManipulation.os` и `oscript src/testImageDraw.os` — окна закрываются автоматически; визуальный результат проверяется по `specs/manual-checklist.md`.
- `oscript src/testTextureGen.os` — прежнее поведение сохранено.
- При отсутствии GUI фиксируется «визуальная проверка не выполнялась»; ручные пункты остаются открытыми.

## Out of Scope

- Расширенная обработка изображений из [015-advanced-image-pixel-buffers](../015-advanced-image-pixel-buffers/spec.md): альфа-канал, RAW/анимация, палитры, блендинг, свёртки, пиксельные буферы, `ImageFormat`, `ImageToPOT`, `ImageResizeCanvas`, `LoadImageColors`, `ExportImageAsCode`, `ExportImageToMemory`.
- Остальные `ImageDraw*`-варианты и `ImageDrawTextEx` — [015-advanced-image-pixel-buffers](../015-advanced-image-pixel-buffers/spec.md).
- Пользовательские шрифты и Unicode-глифы — [016-unicode-glyphs-font-atlas](../016-unicode-glyphs-font-atlas/spec.md) и [008-fonts-text](../008-fonts-text/spec.md).
- Изменение версий пакетов, `dependency/` и `resources/`; новые ассеты не требуются.

## Risks

- Ошибка записи результата `ref`-перегрузки обратно в `ImageWrapper.Image` приведёт к «потерянным» изменениям или утечке старого буфера — ключевой риск, покрывается `testImageManipulation.os` и `testImageDraw.os`.
- Двойная выгрузка или выгрузка неудачно загруженного изображения может повредить память; контракт и тесты должны явно разделять успешные и неуспешные пути.
- Поведение raylib при неверной геометрии (прямоугольник вне границ, нулевой размер, не-90° поворот) не детерминировано; в документации это ограничение, а не гарантия.
- `LoadImageFromMemory` зависит от корректного преобразования `ДвоичныеДанные` → `byte[]`; при проблемах с типом допустимо вынести метод отдельным шагом, не расширяя объём.
- Отказ от GUI оставляет визуальные пункты неподтверждёнными; это должно быть явно отражено в отчёте.
