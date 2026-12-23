# Implementation Plan: Расширенные Image и пиксельные буферы

**Branch**: `015-advanced-image-pixel-buffers` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/015-advanced-image-pixel-buffers/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить `Рейлиб`/`Raylib` методами `rtextures` для расширенной CPU-обработки `Image` (альфа-операции, RAW/анимации, текст, форматы, POT, размытие, canvas, мипмапы, дизеринг, граница альфы), рисования на `Image` и безопасной работы с пиксельными данными и обновлением области GPU-текстуры. Сырые указатели не возвращаются: `Color*` копируются в `Массив` цветов, `ExportImageToMemory` — в `ДвоичныеДанные`, нативная память освобождается в `finally`, `UpdateTextureRec` принимает `ДвоичныеДанные`. Методы, отсутствующие в raylib-cs 6.0.0 (`ImageFromChannel`, `ImageKernelConvolution`, `ImageDrawTriangle*`), не оборачиваются; `GetPixelColor`/`SetPixelColor` отложены из-за сырого `void*`. База Image — 006, текстуры — 007, `Font` — 008.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры и проверки — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A — только исходный код, примеры и временные файлы, удаляемые тестами; новые ассеты не требуются.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build src/raylibos/raylibos.csproj`, `oscript -check`, логические скрипты без окна (`src/testImageAlpha.os`, `src/testImageIo.os`, `src/testImageDrawEx.os`, `src/testImagePixels.os`), оконное демо `src/testTextureUpdate.os`, ручная визуальная приёмка по `specs/manual-checklist.md`.

**Target Platform**: настольные ОС (Windows/Linux/macOS) с OpenGL для `UpdateTextureRec`/демо; остальные операции CPU работают без окна.

**Project Type**: библиотека (внешняя компонента OneScript) + интерактивные и логические примеры в `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; копирование пикселей и палитр линейно по числу пикселей/цветов; большие изображения требуют памяти под массив цветов OneScript — это документируется.

**Constraints**: не возвращать сырые указатели; не менять версии пакетов и `dependency/`; существующие публичные имена неприкосновенны; каждое изображение/текстура/маска выгружаются ровно один раз; `UpdateTextureRec` требует окна и корректного буфера; `GetImageColor`, `ImageDraw`, `UpdateTexture` и прочие методы 006/007 не дублируются.

**Scale/Scope**: 31 новый метод в `src/raylibos/Raylibos.cs`; пять новых примеров (`src/testImageAlpha.os`, `src/testImageIo.os`, `src/testImageDrawEx.os`, `src/testImagePixels.os`, `src/testTextureUpdate.os`); `README.md`; при необходимости — `specs/manual-checklist.md`; контракт `contracts/public-api.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias совпадают с raylib-cs; русские имена проверяются на занятость (кандидаты — в контракте). `Image` остаётся `ImageWrapper`; `Vector2`/`Color`/`Rectangle`/`Texture2D` используют существующие преобразования; out-параметры и `void*` не попадают в публичный API (`LoadImageAnim` → `Структура`, `LoadImagePalette` → массив, `ExportImageToMemory` → `ДвоичныеДанные`).
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Сверено по XML и рефлексии: 31 планируемый метод присутствует; `ImageDrawCircleLines`/`ImageDrawCircleLinesV` имеют только pointer-перегрузку; `ImageDrawTextEx` в ref-перегрузке принимает `int fontSize`; `ExportImageToMemory` объявлен с `Char*`; `GetImageColor` есть в биндинге, но относится к 006; `ImageFromChannel`, `ImageKernelConvolution`, `ImageDrawTriangle*` отсутствуют и вынесены вне объёма. Обновление зависимости не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. CPU-операции проверяются логическими тестами без окна (размеры, пиксели, длины массивов, сигнатура PNG, освобождение ресурсов); `UpdateTextureRec` — оконным демо с ручной фиксацией. `-check` и сборка не выдаются за проверку поведения; визуальные пункты остаются открытыми без реального запуска.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. `Color*`/`unsigned char*` копируются и освобождаются в `finally` (`UnloadImageColors`, `UnloadImagePalette`, `MemFree`), сырые указатели не возвращаются; изображения/маски/шрифты/текстуры не выгружаются обёрткой; каждый ресурс выгружается в примерах ровно один раз. `dependency/`, пакеты и 006/007 не изменяются; `GetPixelColor`/`SetPixelColor` не оборачиваются, чтобы не тащить `void*`.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` получает пары имён, примеры, ограничения по памяти и владению; `tasks.md` и `Status` отражают фактическое состояние; ручные пункты не отмечаются без проверки.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Артефакты `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md` созданы; работа начинается с открытой задачи `- [ ] T###` и заканчивается проверками, документацией и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/015-advanced-image-pixel-buffers/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, ImageWrapper, преобразования IValue
src/testImageAlpha.os             # новый: логические проверки альфа-операций
src/testImageIo.os                # новый: RAW/анимация/текст/формат/POT/экспорт
src/testImageDrawEx.os              # новый: рисование и фильтры на Image
src/testImagePixels.os            # новый: цвета, палитра, экспорт в память, размер данных
src/testTextureUpdate.os          # новый: оконное демо UpdateTextureRec
src/test*.os                      # существующие примеры; должны остаться работоспособными
README.md                         # пользовательская документация
specs/manual-checklist.md         # ручная визуальная приёмка
```

**Structure Decision**: одиночный проект-библиотека с примерами в `src/test*.os` и артефактами Spec Kit в `specs/015-advanced-image-pixel-buffers/`; новых проектов и типов, кроме существующего `ImageWrapper`, не вводится.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs`, `raylibos.csproj` и raylib-cs 6.0.0 на 2026-12-17:

- **Не реализовано**: все 31 планируемый метод отсутствуют в `Raylibos.cs`; `ImageWrapper` содержит только `Ширина`/`Высота` и свойство `Image`; мутаторов и пиксельных операций нет.
- **Есть инфраструктура**: `ImageWrapper : AutoContext<ImageWrapper>`, `ЗагрузитьИзображение`, `ИзображениеГотово` (с `DllImport`-фолбэком на `IsImageValid`), генераторы `GenImageGradient*`/`GenImageChecked`/`GenImageWhiteNoise`/`GenImagePerlinNoise`/`GenImageCellular`, `ЗагрузитьТекстуруИзИзображения`, `ВыгрузитьИзображение`, `ЗагрузитьТекстуру`/`ВыгрузитьТекстуру`, `COMWrapperContext.Create`, `ArrayImpl` (пример — `GetDroppedFiles`).
- **Сверка биндинга**: `LoadImageRaw`, `LoadImageAnim`, `ImageText`, `ImageTextEx`, `ExportImageAsCode`, `ImageFormat`, `ImageToPOT`, `ImageAlphaCrop/Clear/Mask/Premultiply`, `ImageBlurGaussian`, `ImageResizeCanvas`, `ImageMipmaps`, `ImageDither`, `GetImageAlphaBorder`, все 10 `ImageDraw*` из объёма, `LoadImageColors`, `LoadImagePalette`, `ExportImageToMemory`, `GetPixelDataSize`, `UpdateTextureRec` — есть. `ImageFromChannel`, `ImageKernelConvolution`, `ImageDrawTriangle*` — отсутствуют. `GetPixelColor`/`SetPixelColor` есть, но только с `void*`. `GetImageColor` есть и относится к 006. `ImageDrawCircleLines`/`ImageDrawCircleLinesV` — только `Image*`; `ImageDrawTextEx` ref-перегрузка — `int fontSize`.
- **Зависимости**: `ImageTextEx`/`ImageDrawTextEx` требуют `Font` из 008; `GetImageColor` (для проверок рисования) — из 006; `UpdateTextureRec` требует окна и текстуры (базовые текстуры — 007/существующий `LoadTextureFromImage`).
- **Расхождения со старой карточкой**: карточка перечисляла `GetPixelColor`/`SetPixelColor` среди доступных; они есть в биндинге, но принимают `void*` и в объём не включены (обоснование — в контракте). `ImageDrawCircleLines`/`V` есть, но только pointer-перегрузка — это учтено в задачах. `ImageTextEx`/`ImageDrawTextEx` требуют `Font`, которого пока нет.

## Technical Decisions & Constraints

### Решения

- **Мутация Image**: локальная копия `Image image = wrapper.Image;` → вызов `Image&`-перегрузки (или pointer-перегрузки для `ImageDrawCircleLines*`) → `wrapper.Image = image;`. Если 006 уже добавит общий helper мутации, переиспользовать его; не дублировать.
- **Новые изображения**: `LoadImageRaw`, `LoadImageAnim`, `ImageText`, `ImageTextEx` возвращают новый `ImageWrapper`; вызывающий проверяет `ИзображениеГотово` и выгружает ровно один раз.
- **`LoadImageAnim`**: результат — `Структура` с полями `Изображение` (`ImageWrapper`) и `Кадров` (int); при ошибке — невалидное изображение и `0`. `LoadImageRaw` принимает `format` числом → `PixelFormat`, `headerSize` пробрасывается.
- **Массивы цветов**: `LoadImageColors` → `Массив` из `Color` длиной `width × height`; `LoadImagePalette` → `Массив` из `Color` длиной фактического `colorCount`. `UnloadImageColors`/`UnloadImagePalette` вызываются в `finally`; публичные обёртки для них не создаются.
- **Экспорт в память**: `ExportImageToMemory` → `ДвоичныеДанные`; `fileType` конвертируется в UTF-8 `SByte*`; результат `Char*` приводится к `byte*` и копируется `fileSize` байт; `MemFree` в `finally`; при нулевом указателе/нулевом размере — пустые данные. Ошибка/неверный тип файла — по поведению raylib.
- **`UpdateTextureRec`**: принимает `ДвоичныеДанные`, копирует/пинит байты и вызывает `UpdateTextureRec<byte>(texture, rec, bytes)` (или pointer-перегрузку); требует окна; не проверяет размер буфера и границы; не владеет текстурой.
- **Pointer-only методы**: `ImageDrawCircleLines`/`V` реализуются через `fixed (Image* ptr = &image)`; остальные мутаторы — через `ref`-перегрузки.
- **`ImageDrawTextEx`**: fontSize передаётся как `int` (как в ref-перегрузке raylib-cs); C API использует `float`, но контракт следует биндингу.
- **`GetPixelColor`/`SetPixelColor`**: не оборачиваются из-за `void*` и отсутствия безопасного пиксельного буфера; альтернативы — `GetImageColor` (006), `ImageDrawPixel`/`ImageDrawPixelV`, `ImageFormat` + `LoadImageColors`/`ExportImageToMemory`.
- **`GetImageColor`** не дублируется (006); `ImageDraw`, `ImageDrawText` и базовые не-V `ImageDraw*` — 006; `UpdateTexture`/фильтры/`GenTextureMipmaps` — 007.

### Ограничения (перенесены из исходной карточки и сверки)

- Методы, изменяющие `Image*`, должны обновлять `ImageWrapper.Image` после вызова `ref`; при возврате нового `Image` создавать отдельный `ImageWrapper`. Освобождать каждый реально выделенный буфер ровно один раз.
- `ImageFromChannel`, `ImageKernelConvolution`, некоторые `ImageDrawTriangle*` из `basic_api.md` не найдены в биндинге 6.0.0 — сначала сверить версию зависимости; обёртывать нельзя без отдельного решения.
- Для указателей/буферов определить длину, формат пикселя и способ копирования в `Массив`/двоичные данные OneScript до освобождения нативной памяти; **не возвращать сырые указатели**.
- GPU-методы (`UpdateTextureRec`) вызываются только после создания окна; `UpdateTexture` и фильтры уже запланированы в 007; здесь — получение/изменение пикселей и обновление прямоугольной области.
- `ImageAlphaMask` не должна выгружать маску; `ImageTextEx`/`ImageDrawTextEx` не должны выгружать шрифт; стандартный шрифт не выгружается.
- Текстура для `UpdateTextureRec` должна быть создана из изображения и жива на момент вызова; буфер пикселей должен соответствовать формату текстуры и размеру области.
- Новые ассеты не требуются: тест `ImageAlphaCrop` использует сгенерированное RGBA-изображение с прозрачной рамкой; `resources/raylib_logo.png` используется для `LoadImageAnim`/`ExportImageAsCode`.
- Не менять `dependency/`, версии пакетов и существующие публичные имена; ручные пункты не отмечать по `-check`.

## Verification

```bash
# 1. Сборка
dotnet build src/raylibos/raylibos.csproj

# 2. Синтаксис всех скриптов
for script in src/test*.os; do oscript -check "$script" || exit 1; done

# 3. Логические проверки без окна (из корня репозитория)
oscript src/testImageAlpha.os   # ожидается код 0 и "Image alpha: OK"
oscript src/testImageIo.os      # ожидается код 0 и "Image IO: OK"
oscript src/testImageDrawEx.os    # ожидается код 0 и "Image draw variants: OK"
oscript src/testImagePixels.os  # ожидается код 0 и "Image pixels: OK"

# 4. Оконное демо GPU-обновления (нужен GUI)
oscript src/testTextureUpdate.os
# Ожидается: окно с обновлённой областью текстуры, закрытие без исключений

# 5. Отсутствие вне-объёмных методов и дублей 006/007
grep -n "ImageFromChannel\|ImageKernelConvolution\|ImageDrawTriangle\|GetPixelColor\|SetPixelColor" src/raylibos/Raylibos.cs
# Ожидается: нет совпадений

# 6. Гигиена diff
git diff --check
```

`oscript -check` проверяет только синтаксис; логические тесты должны реально проверять размеры, значения пикселей/цветов, длины массивов и сигнатуру PNG, а не только отсутствие исключений. Визуальная приёмка `src/testTextureUpdate.os` фиксируется в `specs/manual-checklist.md` с ОС и командой; при отсутствии GUI явно указывается, что она не выполнялась.

## Out of Scope

- `ImageFromChannel`, `ImageKernelConvolution`, `ImageDrawTriangle`, `ImageDrawTriangleEx`, `ImageDrawTriangleLines`, `ImageDrawTriangleFan`, `ImageDrawTriangleStrip` — отсутствуют в raylib-cs 6.0.0.
- `GetPixelColor`/`SetPixelColor` — требуют сырого `void*`; отложены до появления безопасного типа пиксельного буфера.
- Базовая работа с `Image` (006): `LoadImage`, `ExportImage`, `ImageCopy`, `ImageFromImage`, `ImageCrop`, `ImageResize`, `ImageResizeNN`, `ImageFlip*`, `ImageRotate*`, `ImageColor*`, `ImageDraw`, `ImageDrawText`, базовые `ImageDraw*`, `GetImageColor`, `GenImage*`.
- Текстуры и их настройки (007): `UpdateTexture`, `SetTextureFilter`, `SetTextureWrap`, `GenTextureMipmaps`, `LoadTextureCubemap`, `DrawTexture*`.
- Новые ассеты, обновление raylib-cs/нативной raylib, `DllImport`-фолбэки, автоматический CI.
- Изменение существующих примеров и несвязанных модулей.

## Risks

- **Некорректное использование `UpdateTextureRec`**: неверный размер буфера/прямоугольник за границами может привести к чтению чужой памяти или падению нативной библиотеки. Митигация: документировать требования, демо с корректными данными, не добавлять «удобных» проверок, которые создают ложное чувство безопасности.
- **Утечки/двойное освобождение**: `Color*` и буфер экспорта должны освобождаться ровно один раз на всех путях, включая исключения. Митигация: `finally`, отказ от публичных `Unload*`, тесты с несколькими ресурсами.
- **Ошибки маршалинга указателей и `Char*`**: `ExportImageToMemory` в биндинге объявлен как `Char*`; неверное чтение как UTF-16 испортит данные. Митигация: чтение как `byte*` ровно `fileSize` байт и проверка сигнатуры PNG в тесте.
- **Поведение raylib на невалидных данных**: `ImageAlphaCrop`/`GetImageAlphaBorder` на полностью прозрачных/непрозрачных изображениях, `ImageMipmaps` на неквадратных, `LoadImageAnim` на статичных файлах. Митигация: тесты фиксируют фактические результаты, а не предположения.
- **Зависимости от 006/008**: `ImageTextEx`/`ImageDrawTextEx` не могут быть завершены до появления `Font`; проверки пикселей — до `GetImageColor`. Митигация: задачи и контракт явно отмечают зависимость, US1 остаётся доступным MVP.
- **Большие изображения**: массив `Color` на каждый пиксель и двоичные данные могут занимать много памяти в OneScript. Митигация: документировать, что копирование линейно по числу пикселей и требует памяти; не вводить искусственных лимитов без требования.
