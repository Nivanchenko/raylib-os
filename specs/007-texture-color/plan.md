# Implementation Plan: Текстуры, NPatch и Color

**Branch**: `007-texture-color` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/007-texture-color/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить контракт `Рейлиб`/`Raylib`: 18 методов работы с текстурами и цветом и вспомогательный конструктор `NPatchInfo`. Добавляются Color-утилиты (преобразования, тонирование, яркость, контраст, альфа-смешивание), проверка готовности текстуры, фильтры/обёртки, мипмапы, загрузка кубокарты, обновление пикселей (`UpdateTexture`), `DrawTextureV` и NPatch-отрисовка. Базовые текстуры, render texture, `Fade` и `ColorAlpha` уже реализованы и сохраняются; методы из более нового C API (`ColorIsEqual`, `ColorLerp`) вынесены вне объёма.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: N/A — новые ассеты не требуются: текстуры для демо генерируются существующими `GenImage*` или берутся из `resources/raylib_logo.png`.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build`, `oscript -check`, `src/testColorMath.os` (без окна), `src/testColorUtils.os`, `src/testTextureSettings.os`, `src/testTextureUpload.os`, `src/testNPatch.os`, существующие `src/testRenderTexture.os`, `src/testTexture.os`, `src/testTexturePro.os`, `src/testTextureGen.os`; ручная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС с OpenGL; цветовые утилиты работают без окна; текстуры, фильтры, мипмапы, кубокарты и NPatch требуют созданного окна.

**Project Type**: библиотека (внешняя компонента OneScript) + примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; утилиты цвета вызываются за O(1); настройка текстур — один вызов raylib; NPatch — один вызов отрисовки.

**Constraints**: enum-коды raylib-cs передаются числами и явно приводятся к типу (как `CameraMode`/`BlendMode`); сырые указатели не возвращаются; владение GPU-ресурсами не меняется; версии пакетов и `dependency/` не меняются; существующие имена сохраняются.

**Scale/Scope**: 18 новых методов + 1 вспомогательный конструктор `NPatchInfo` в `src/raylibos/Raylibos.cs`; 4 новых примера и расширение `src/testColorUtils.os`; разделы `README.md`; контракт `contracts/public-api.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Существующие пары (`ЗагрузитьТекстуру`, `НарисоватьТекстуру*`, `ВыгрузитьТекстуру`, `ЗагрузитьТекстуруРендера`, `ТекстураРендераГотова`, `ВыгрузитьТекстуруРендера`, `ЦветСПрозрачностью`/`Fade`, `АльфаЦвета`/`ColorAlpha`) сохраняются. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias равны именам raylib-cs; helper `NPatchInfo` фиксируется отдельно и не выдаётся за метод raylib-cs. Возврат `Vector3`/`Vector4` заменяется массивами чисел, так как геттеров компонент нет; это явно описано в контракте.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Наличие методов сверено по raylib-cs 6.0.0 (XML и рефлексия): `IsTextureReady`, `SetTextureFilter`, `SetTextureWrap`, `GenTextureMipmaps(ref Texture2D)`, `LoadTextureCubemap(Image, CubemapLayout) → Texture2D`, `UpdateTexture(Texture2D, void*)`, `DrawTextureNPatch`, Color-утилиты присутствуют. `ColorIsEqual`/`ColorLerp` отсутствуют. `UpdateTexture` оборачивается через `ДвоичныеДанные` (буфер пинится на время вызова, сырой указатель не возвращается); `UpdateTextureRec` и расширенное извлечение пикселей — в 015. Проверка готовности текстуры учитывает несовпадение имён `IsTextureReady`/`IsTextureValid` нативной raylib 5.5.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Утилиты цвета проверяются логически без окна (`testColorMath.os`), визуальные сценарии — оконными демо; мипмапы и фильтрация требуют визуальной проверки и не отмечаются без неё.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Правило «render texture выгружается один раз; цветовая текстура отдельно не выгружается» сохраняется; кубокарта выгружается через `ВыгрузитьТекстуру`; двойная выгрузка исключена. `UpdateTexture` не меняет владельца текстуры и не возвращает указателей; буфер пикселей — ответственность вызывающего. `resources/`, `dependency/` и пакеты не меняются; `UpdateTextureRec` и расширенные пиксельные буферы — в `015-advanced-image-pixel-buffers`.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется кодами enum, примерами и правилами владения; `tasks.md` и `Status` отражают фактическое состояние; расхождения карточки (готовность render texture уже реализована; `IsTextureReady` отсутствует) зафиксированы.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/007-texture-color/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, enum-приведения, NPatchInfo helper, IValueTo*
src/testColorMath.os              # логические проверки Color-утилит без окна (новый)
src/testColorUtils.os             # анимация прозрачности + новые утилиты (расширяется)
src/testTextureSettings.os        # готовность, фильтры, обёртки, мипмапы, кубокарта (новый, окно)
src/testTextureUpload.os          # обновление пикселей текстуры через UpdateTexture (новый, окно)
src/testNPatch.os                 # NPatch и DrawTextureV (новый, окно)
src/testTexture.os                # базовая загрузка/отрисовка текстуры (существует)
src/testTexturePro.os             # DrawTexturePro (существует)
src/testTextureGen.os             # процедурные текстуры (существует)
src/testRenderTexture.os          # render texture, scissor, blend (существует)
src/testModelTexture.os           # текстура модели (существует)
README.md                         # разделы «Работа с текстурами», «Утилиты цвета», списки тестов
specs/manual-checklist.md         # ручная визуальная приёмка
```

**Structure Decision**: одиночный проект-библиотека. Все обёртки и `NPatchInfo`-helper находятся в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; пользовательская документация — `README.md`; контракт и приёмка — в каталоге спецификации и `specs/manual-checklist.md`.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs`, `src/testColorUtils.os`, `src/testRenderTexture.os`, `src/testTexture*.os`, `README.md` и raylib-cs 6.0.0.

**Уже реализовано и подтверждено:**

- Базовые текстуры: `ЗагрузитьТекстуру`/`LoadTexture` (1422–1427), `НарисоватьТекстуру`/`DrawTexture` (1429–1433), `НарисоватьТекстуруПозиция`/`DrawTextureEx` (1435–1439), `НарисоватьТекстуруПрямоугольник`/`DrawTextureRec` (1441–1445), `НарисоватьТекстуруПро`/`DrawTexturePro` (1447–1451), `ВыгрузитьТекстуру`/`UnloadTexture` (1453–1457), `ТекстураШирина`/`TextureWidth` (1459–1463), `ТекстураВысота`/`TextureHeight` (1465–1469). Примеры: `src/testTexture.os`, `src/testTexturePro.os`, `src/testTextureGen.os`, `src/testModelTexture.os`.
- Render texture: `ЗагрузитьТекстуруРендера`/`LoadRenderTexture` (707–711), `ТекстураРендераГотова`/`IsRenderTextureReady` (713–729), `ЦветоваяТекстураРендера`/`RenderTextureColor` (731–735), `ВыгрузитьТекстуруРендера`/`UnloadRenderTexture` (737–741), `НачатьРисованиеВТекстуру`/`BeginTextureMode` (743–747), `ЗакончитьРисованиеВТекстуру`/`EndTextureMode` (749–753); пример `src/testRenderTexture.os`.
- Цвет: `НовыйЦвет`/`NewColor` (66–71), `ЦветСПрозрачностью`/`Fade` (73–77), `АльфаЦвета`/`ColorAlpha` (79–83); пример `src/testColorUtils.os` (3-секундная анимация прозрачности).
- `README.md`: разделы по текстурам и render texture (299–396), утилитам цвета (428–437), генераторам (417–426), список тестов (523–551).

**Открыто:** 18 методов: `LoadTextureCubemap`, `IsTextureReady`, `GenTextureMipmaps`, `SetTextureFilter`, `SetTextureWrap`, `UpdateTexture`, `DrawTextureV`, `DrawTextureNPatch`; `ColorToInt`, `ColorNormalize`, `ColorFromNormalized`, `ColorToHSV`, `ColorFromHSV`, `ColorTint`, `ColorBrightness`, `ColorContrast`, `ColorAlphaBlend`, `GetColor`; helper `NPatchInfo`; примеры `testColorMath.os`, `testTextureSettings.os`, `testTextureUpload.os`, `testNPatch.os`; документация.

**Расхождения и уточнения:**

- Карточка перечисляет `LoadRenderTexture`, `IsRenderTextureReady` и `UnloadRenderTexture` в разделе «Что реализовать», но все три уже обёрнуты в `src/raylibos/Raylibos.cs` (реализованы в направлении `004-screen-space-render-shaders`). Отсутствуют только `IsTextureReady`, `SetTextureFilter`, `SetTextureWrap`, `GenTextureMipmaps`, `LoadTextureCubemap`, `DrawTextureV`, `DrawTextureNPatch` и Color-утилиты; подсказка о том, что `IsRenderTextureReady` отсутствует, не подтвердилась.
- `UpdateTexture` есть в raylib-cs 6.0.0, но принимает `void*` на пиксели; карточка помечает его низким приоритетом. Он включён в объём как открытая задача US2: обёртка принимает `ДвоичныеДанные`, пинит байты на время вызова и не возвращает указатель. `UpdateTextureRec` и извлечение пиксельных буферов отнесены к `015-advanced-image-pixel-buffers` (в старой карточке 15 указано, что `UpdateTexture` планируется в 007).
- `ColorIsEqual` и `ColorLerp` в raylib-cs 6.0.0 отсутствуют — подтверждено.
- `LoadTextureCubemap` в raylib-cs 6.0.0 возвращает `Texture2D` (в C API — `TextureCubemap`) и принимает `CubemapLayout`; для OneScript это обычная текстура, выгружаемая через `ВыгрузитьТекстуру`.
- `IsTextureReady` в raylib-cs 6.0.0 объявлен; нативная raylib 5.5 использует имя `IsTextureValid` — обёртка должна повторить fallback-механизм, уже применённый для `IsRenderTextureReady`/`IsShaderReady`/`IsImageReady`/`IsSoundReady`.

## Technical Decisions & Constraints

1. **`RenderTexture2D` и владение.** `RenderTexture2D` уже передаётся через `IValueToRenderTexture2D`; цветовая текстура доступна через `ЦветоваяТекстураРендера`, отдельно её выгружать не нужно — `ВыгрузитьТекстуруРендера` вызывается ровно один раз (см. [004-screen-space-render-shaders](../004-screen-space-render-shaders/spec.md)). Эти правила не меняются.
2. **`NPatchInfo` — новый marshalable-тип.** Структура raylib-cs содержит `Source: Rectangle`, `Left`, `Top`, `Right`, `Bottom` (int, границы в пикселях) и `Layout: NPatchLayout`. Добавляется helper-конструктор по образцу `NewRectangle`/`NewCamera3D`: принимает `Rectangle source`, четыре целых границы и целочисленную раскладку, возвращает `IValue` через `COMWrapperContext.Create(new NPatchInfo { ... })`. Коды раскладки: `0` — NinePatch, `1` — ThreePatchVertical, `2` — ThreePatchHorizontal. Геттеров полей не добавляется: объект предназначен только для передачи в `DrawTextureNPatch`. Английское имя helper — `NewNPatchInfo` (не метод raylib-cs), русское выбирается при реализации (кандидат — `НовыйNPatch`); в контракте фиксируется отдельно от методов raylib-cs.
3. **`SetTextureFilter`/`SetTextureWrap`.** Принимают `int` и приводятся к `TextureFilter`/`TextureWrap` (как `CameraMode`/`CameraProjection`/`BlendMode`). Коды фильтра: `0` Point, `1` Bilinear, `2` Trilinear, `3` Anisotropic4X, `4` Anisotropic8X, `5` Anisotropic16X. Коды обёртки: `0` Repeat, `1` Clamp, `2` MirrorRepeat, `3` MirrorClamp. Коды вне диапазона не валидируются; поведение raylib. Фильтры с мипмапами (Trilinear и др.) зависят от `mipmaps > 1`: до `GenTextureMipmaps` raylib применяет их как фильтры без мипмапов.
4. **`IsTextureReady`.** raylib-cs 6.0.0 объявляет `IsTextureReady(Texture2D)`; по аналогии с существующими обёртками (`IsRenderTextureReady`, `IsShaderReady`, `IsImageReady`, `IsSoundReady`) реализуется попытка вызова `Raylib.IsTextureReady` с перехватом `EntryPointNotFoundException` и fallback на нативную `IsTextureValid` через `DllImport("raylib", EntryPoint = "IsTextureValid")`. Это учитывает несовпадение версий raylib-cs 6.0.0 и поставляемой нативной raylib 5.5.
5. **`GenTextureMipmaps`.** В raylib-cs 6.0.0 — `void GenTextureMipmaps(ref Texture2D texture)`: функция генерирует GPU-мипмапы и обновляет поле `mipmaps` структуры. Так как OneScript передаёт структуру по значению, обёртка вызывает `ref`-перегрузку для локальной копии и **возвращает обновлённую `Texture2D`**; вызывающий присваивает результат: `Текстура = Рейлиб.<Имя>(Текстура)`. Без присваивания GPU-мипмапы могут быть созданы, но объект текстуры в OneScript останется со старым числом мипмапов — это фиксируется в документации. Требуется созданное окно; для NPOT-текстур и драйверов без поддержки мипмапов поведение зависит от OpenGL.
6. **`LoadTextureCubemap`.** Принимает `Image` (через `ImageWrapper`) и `int layout` → `CubemapLayout`; возвращает `Texture2D` (в raylib-cs 6.0.0; в C API — `TextureCubemap`). Коды раскладки: `0` AutoDetect, `1` LineVertical (высота изображения = 6×ширина), `2` LineHorizontal (ширина = 6×высота), `3` CrossThreeByFour, `4` CrossFourByThree, `5` Panorama (в raylib 5.5 не реализована). Квадратное изображение auto-detect не распознаёт; при несоответствии размеров raylib может вернуть пустую текстуру с предупреждением. Кубокарта выгружается через `ВыгрузитьТекстуру`; изображение остаётся во владении вызывающего. Требуется окно.
7. **`ColorToInt`/`GetColor`.** `ColorToInt` в raylib-cs возвращает `int` (может быть отрицательным из-за старшего бита), а `GetColor` принимает `uint`. В OneScript цвет представляется беззнаковым целым 0..4294967295 (`0xRRGGBBAA`): обёртка возвращает `long` (беззнаковая интерпретация), а `GetColor` принимает `IValue`-целое 0..4294967295 и проверяет диапазон (отрицательное или > 4294967295 — ошибка OneScript). Точный обратный цикл `GetColor(ColorToInt(c)) == c` гарантируется.
8. **`ColorNormalize`/`ColorFromNormalized`.** `Vector4` в текущем API непрозрачен для OneScript: геттеров компонент нет (есть только `ВекторX`/`ВекторY` для `Vector2`). Поэтому `ColorNormalize` возвращает `Массив` из четырёх чисел `[r, g, b, a]` в 0..1, а `ColorFromNormalized` принимает `Массив` из четырёх чисел и собирает `Vector4`. Обратное преобразование может отличаться на 1 единицу из-за округления. Добавление геттеров `Vector4` выходит за рамки направления.
9. **`ColorToHSV`/`ColorFromHSV`.** `ColorToHSV` возвращает `Массив` из трёх чисел `[h, s, v]` (h — градусы 0..360, s и v — 0..1); `ColorFromHSV` принимает три дробных аргумента `(hue, saturation, value)` как в C-сигнатуре. Для чёрного цвета raylib возвращает `hue = NaN`, `s = 0`, `v = 0` — это документируется. Точное равенство при цикле Color→HSV→Color не гарантируется из-за округления.
10. **Цветовые преобразования.** `ColorTint` покомпонентно умножает RGBA на 255; `ColorBrightness` и `ColorContrast` ограничивают коэффициент диапазоном −1..1 внутри raylib; `ColorAlphaBlend(dst, src, tint)` сначала применяет tint к `src`, затем накладывает на `dst` (alpha 0 → `dst`, 255 → `src`). `Fade`/`ColorAlpha` остаются без изменений. Все операции возвращают новый `Color`.
11. **Владение текстурами.** `LoadTexture`, `LoadTextureFromImage`, `LoadTextureCubemap` → `ВыгрузитьТекстуру` ровно один раз; `LoadRenderTexture` → `ВыгрузитьТекстуруРендера` ровно один раз, цветовая текстура отдельно не выгружается; смена фильтра/обёртки/мипмапов и обновление пикселей владельца не меняют. Публичные методы не возвращают сырые указатели.
12. **`UpdateTexture` и пиксельные буферы.** В raylib-cs 6.0.0 — `UpdateTexture(Texture2D, void*)`. Обёртка принимает `Texture2D` и `ДвоичныеДанные` (сырые пиксели), пинит/копирует байты на время вызова и вызывает нативную перегрузку; сырой указатель не возвращается. Требуется созданное окно и валидная текстура. raylib не проверяет длину буфера: она должна равняться `ширина × высота × байт на пиксель` (для стандартных RGBA-изображений — 4 байта); несоответствие может привести к чтению чужой памяти и документируется как ответственность вызывающего. Владелец текстуры не меняется. Обновление прямоугольной области (`UpdateTextureRec`), `LoadImageColors`, `ExportImageToMemory` и остальные пиксельные буферы — в `015-advanced-image-pixel-buffers`; в старой карточке 15 `UpdateTexture` отнесён к 007, поэтому он остаётся здесь.
13. **Отложенные и отсутствующие методы.** `ColorIsEqual`, `ColorLerp` отсутствуют в raylib-cs 6.0.0. Остальные текстуры/шейдеры/изображения — в своих направлениях; `UpdateTextureRec` и расширенные пиксельные буферы — в `015`.
14. **Имена.** Существующие пары сохраняются; новые русские имена выбираются при реализации и проверяются на занятость; английские alias равны именам raylib-cs; helper `NPatchInfo` фиксируется отдельно. До реализации в контракте новые русские имена помечены как незафиксированные.
15. **Документация и приёмка.** `README.md` дополняется таблицами кодов, примерами и правилами владения; ручные сценарии — в `specs/manual-checklist.md`. `oscript -check` не заменяет визуальную проверку; при отсутствии GUI пункты остаются открытыми.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testColorMath.os
oscript -check src/testColorUtils.os
oscript -check src/testTextureSettings.os
oscript -check src/testTextureUpload.os
oscript -check src/testNPatch.os
oscript -check src/testRenderTexture.os
oscript -check src/testTexture.os
oscript -check src/testTexturePro.os
oscript -check src/testTextureGen.os
```

Ожидаемые результаты:

- `dotnet build` — без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого скрипта.
- `oscript src/testColorMath.os` — без окна, без исключений; точный цикл `GetColor(ColorToInt)`, допуски округления для normalize/HSV, крайние случаи blend/tint/brightness/contrast.
- `oscript src/testColorUtils.os` — окно закрывается через ~3 с; видны прозрачные и новые цветовые эффекты.
- `oscript src/testTextureSettings.os` — окно закрывается автоматически; текстура готова, фильтр/обёртка применены, мипмапы сгенерированы, кубокарта создана и выгружена.
- `oscript src/testTextureUpload.os` — окно закрывается автоматически; текстура 4×4 обновлена двоичным буфером через `UpdateTexture` и отрисована.
- `oscript src/testNPatch.os` — окно закрывается автоматически; видны NPatch-рамка и `DrawTextureV`.
- `oscript src/testRenderTexture.os` — прежнее поведение сохранено (render texture выгружается один раз).
- При отсутствии GUI фиксируется «визуальная проверка не выполнялась»; ручные пункты остаются открытыми.

## Out of Scope

- `ColorIsEqual`, `ColorLerp` — отсутствуют в raylib-cs 6.0.0.
- `UpdateTextureRec` (обновление прямоугольной области) и извлечение/формирование пиксельных буферов (`LoadImageColors`, `LoadImagePalette`, `ExportImageToMemory`, `GetPixelDataSize` и др.) — [015-advanced-image-pixel-buffers](../015-advanced-image-pixel-buffers/spec.md).
- Расширенная работа с пиксельными буферами и изображениями — `015-advanced-image-pixel-buffers` и [006-image-cpu](../006-image-cpu/spec.md).
- Пользовательские шрифты, текст и Unicode — [008-fonts-text](../008-fonts-text/spec.md), [016-unicode-glyphs-font-atlas](../016-unicode-glyphs-font-atlas/spec.md).
- Изменение версий пакетов, `dependency/`, `resources/`; новые ассеты не требуются.

## Risks

- Ошибка в приведении enum-кодов (`TextureFilter`, `TextureWrap`, `CubemapLayout`, `NPatchLayout`) даст неверный режим без исключения; коды фиксируются таблицами в контракте и проверяются визуально.
- Неверная длина/формат буфера `UpdateTexture` может привести к чтению чужой памяти или падению нативной библиотеки; требования к буферу документируются, пример использует корректный буфер 4×4 RGBA, «удобные» проверки, создающие ложное чувство безопасности, не добавляются.
- `IsTextureReady` может отсутствовать в нативной библиотеке под этим именем; без fallback на `IsTextureValid` возможен `EntryPointNotFoundException` — обязателен тот же механизм, что для render texture.
- `GenTextureMipmaps` без присваивания возвращённой текстуры оставит в OneScript старое число мипмапов; документация и пример должны явно показывать присваивание.
- Визуальные эффекты мипмапов и NPatch зависят от драйвера/OpenGL; без GUI они не подтверждаются.
- Возврат массивов вместо `Vector3`/`Vector4` — осознанное отклонение от прямого маппинга типов; оно должно быть одинаково описано в контракте, README и примерах, чтобы не возникло ожиданий `Vector3`/`Vector4`.
