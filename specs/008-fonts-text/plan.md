# Implementation Plan: Шрифты, текст и строковые утилиты

**Branch**: `008-fonts-text` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/008-fonts-text/spec.md` (файл [spec.md](./spec.md)).

## Summary

Добавить в контракт `Рейлиб`/`Raylib` тип `Font` и 13 методов rtext: `GetFontDefault`, `LoadFont`, `LoadFontEx`, `IsFontReady`, `UnloadFont`, `DrawTextEx`, `DrawTextPro`, `MeasureTextEx`, `SetTextLineSpacing`, `TextSubtext`, `TextReplace`, `TextSplit`, `TextToInteger`. Существующие `DrawText`, `MeasureText`, `DrawFPS` сохраняются. Стандартный шрифт не выгружается; пользовательский TTF загружается и выгружается ровно один раз. `TextFormat` (небезопасная невариативная сигнатура в raylib-cs 6.0.0) и `TextToFloat` (отсутствует) вне объёма.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary.

**Storage**: файл TTF в `resources/fonts/` (новый тестовый ассет с явной лицензией); новых бинарных зависимостей в `src/raylibos` нет.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build`, `oscript -check`, расширенный `src/testMeasureText.os` (стандартный шрифт), новый `src/testFonts.os` (TTF), новый `src/testTextUtils.os` (без окна), существующие `src/test.os` и `src/testRectPro.os`; ручная приёмка — `specs/manual-checklist.md`.

**Target Platform**: настольные ОС с OpenGL для шрифтов и текста (шрифт включает GPU-атлас); строковые утилиты работают без окна.

**Project Type**: библиотека (внешняя компонента OneScript) + примеры `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; отрисовка/измерение — один вызов raylib; строковые утилиты O(n) с копированием результата.

**Constraints**: `Font` — новый marshalable-тип; стандартный шрифт не выгружается; `TextReplace` освобождает нативную память внутри обёртки; статические буферы raylib копируются сразу; сырые указатели не возвращаются; версии пакетов и `dependency/` не меняются.

**Scale/Scope**: 13 новых методов + `IValueToFont` + fallback `IsFontValid` в `src/raylibos/Raylibos.cs`; 1 новый TTF-ассет; расширение `src/testMeasureText.os` и 2 новых примера; `README.md`; контракт.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. `НарисоватьТекст`/`DrawText`, `ИзмеритьТекст`/`MeasureText`, `ПоказатьFPS`/`DrawFPS` сохраняются. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias равны именам raylib-cs; `Font` — marshalable-тип (`COMWrapperContext`), а не самодельный контекст-класс; `TextFormat` не оборачивается и не маскируется под безопасный.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Наличие методов сверено по raylib-cs 6.0.0 (XML и рефлексия): `GetFontDefault`, `LoadFont`, `LoadFontEx(string,int,int[],int)`, `IsFontReady`, `UnloadFont`, `DrawTextEx`, `DrawTextPro`, `MeasureTextEx`, `SetTextLineSpacing`, `TextSubtext`, `TextReplace`, `TextSplit`, `TextToInteger` присутствуют. `TextToFloat` отсутствует; `TextFormat` доступен только как `SByte* TextFormat(SByte*)` без вариативных аргументов — оба вне объёма. Нативная raylib 5.5 экспортирует `IsFontValid` — предусмотрен fallback.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. Строковые утилиты проверяются без окна (`testTextUtils.os`); стандартный шрифт — расширенным `testMeasureText.os`; пользовательский TTF — `testFonts.os`; визуальные пункты не отмечаются без реального запуска.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Стандартный шрифт не выгружается; пользовательский — ровно один раз; `TextReplace` освобождает память через `MemFree`; статические буферы копируются; `resources/` пополняется только TTF с явной лицензией; `dependency/` и пакеты не меняются; Unicode/глифы — в `016-unicode-glyphs-font-atlas`.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` дополняется парами имён, примерами, лицензией TTF и ограничениями; `tasks.md` и `Status` отражают фактическое состояние; расхождения карточки (`TextToFloat`, `TextFormat`, отсутствие TTF и `testFonts.os`) зафиксированы.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Направление описано в `spec.md`, `plan.md`, `tasks.md`, `contracts/public-api.md`; работа начинается с открытой задачи и заканчивается проверками и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/008-fonts-text/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, IValueToFont, IsFontValid fallback, строковые утилиты
src/testMeasureText.os            # стандартный шрифт: MeasureText + MeasureTextEx/LineSpacing/DrawTextEx/Pro (расширяется)
src/testFonts.os                  # пользовательский TTF: LoadFont/LoadFontEx/IsFontReady/DrawTextEx/UnloadFont (новый, окно)
src/testTextUtils.os              # TextSubtext/TextReplace/TextSplit/TextToInteger без окна (новый)
src/test.os                       # существующий базовый пример (сохраняется)
src/testRectPro.os                # существующий пример с DrawFPS (сохраняется)
resources/fonts/                  # новый тестовый TTF с явной лицензией
README.md                         # разделы о тексте, шрифтах, строковых утилитах, лицензия TTF, список тестов
specs/manual-checklist.md         # ручная визуальная приёмка
```

**Structure Decision**: одиночный проект-библиотека. Все обёртки, `IValueToFont` и строковые функции находятся в `src/raylibos/Raylibos.cs`; примеры — в `src/test*.os`; тестовый TTF — в `resources/fonts/`; документация — `README.md`; контракт и приёмка — в каталоге спецификации и `specs/manual-checklist.md`.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs`, `src/test.os`, `src/testMeasureText.os`, `src/testRectPro.os`, `README.md`, `resources/` и raylib-cs 6.0.0.

**Уже реализовано и подтверждено:**

- `НарисоватьТекст`/`DrawText` — `src/raylibos/Raylibos.cs:430-434`; `ИзмеритьТекст`/`MeasureText` — 436–440; `ПоказатьFPS`/`DrawFPS` (значения по умолчанию 10, 10) — 1410–1414.
- `src/testMeasureText.os`: проверка ширины `MeasureText` и центрирование надписи, окно закрывается через 2 с. `src/test.os` использует `DrawText`/`MeasureText`; `src/testRectPro.os` использует `ПоказатьFPS`.
- `README.md`: разделы о тексте (249–259), список тестов (522, 551).
- В `resources/` TTF-файлов нет; `resources/fonts/` отсутствует; `src/testFonts.os` отсутствует.

**Открыто:** 13 методов (`GetFontDefault`, `LoadFont`, `LoadFontEx`, `IsFontReady`, `UnloadFont`, `DrawTextEx`, `DrawTextPro`, `MeasureTextEx`, `SetTextLineSpacing`, `TextSubtext`, `TextReplace`, `TextSplit`, `TextToInteger`), тип `Font` и `IValueToFont`, TTF-ассет, примеры `testFonts.os` и `testTextUtils.os`, расширение `testMeasureText.os`, документация.

**Расхождения и уточнения:**

- `TextToFloat` из карточки отсутствует в raylib-cs 6.0.0 (подтверждено XML и рефлексией) — вне объёма.
- `TextFormat` в raylib-cs 6.0.0 представлен только сигнатурой `SByte* TextFormat(SByte*)` без вариативных аргументов; в C API это `TextFormat(const char *text, ...)`. Вызов с `%`-спецификаторами без аргументов небезопасен, поэтому метод не оборачивается; для форматирования используется OneScript.
- `IsFontReady` в raylib-cs 6.0.0 объявлен; нативная raylib 5.5 экспортирует `IsFontValid` (подтверждено символами `dependency/`), поэтому нужен fallback по образцу `IsRenderTextureReady`/`IsImageReady`.
- Карточка упоминает `LoadFontEx` через C API с указателями, но в raylib-cs 6.0.0 есть управляемая перегрузка `LoadFontEx(string, int, int[], int)` — используется она.
- В карточке указано, что TTF-файла в `resources/` нет; это подтверждено. Задача добавления тестового шрифта с явной лицензией включена в план.

## Technical Decisions & Constraints

1. **`Font` как новый marshalable-тип.** `Font` в raylib-cs — структура с атласом глифов и GPU-текстурой. Обёртка возвращает её через `COMWrapperContext.Create(font)` (как `Texture2D`/`Camera3D`), принимает через новый приватный `IValueToFont` (по образцу `IValueToTexture2D`). Отдельный контекст-класс наподобие `ImageWrapper` не нужен. Методы с `Font`: `DrawTextEx`, `DrawTextPro`, `MeasureTextEx`, `IsFontReady`, `UnloadFont`; `GetFontDefault`, `LoadFont`, `LoadFontEx` возвращают `IValue`.
2. **Стандартный шрифт и защита `UnloadFont`.** `GetFontDefault` возвращает общий статический шрифт raylib; его нельзя выгружать (это же зафиксировано в `016-unicode-glyphs-font-atlas`, где `UnloadFont` из 008 обязан защищать стандартный шрифт). `UnloadFont` проверяет, совпадает ли переданный шрифт со стандартным (например, по указателю глифов/идентификатору атласа `GetFontDefault`); для стандартного шрифта вызов не передаёт его нативному `UnloadFont` (безопасный no-op), для пользовательского — выгружает ровно один раз. Примеры и документация явно разделяют «стандартный шрифт не выгружаем» и «пользовательский выгружаем ровно один раз». Шрифты (включая стандартный) требуют созданного окна, так как включают GPU-текстуру атласа; `MeasureText`/`MeasureTextEx` также вызываются после `ИнициализацияОкна`.
3. **`IsFontReady`.** В raylib-cs 6.0.0 — `IsFontReady(Font)`; нативная raylib 5.5 экспортирует `IsFontValid`. Реализуется по существующему образцу: попытка `Raylib.IsFontReady`, при `EntryPointNotFoundException` — `DllImport("raylib", EntryPoint = "IsFontValid")`.
4. **`LoadFontEx`.** Используется управляемая перегрузка `LoadFontEx(string fileName, int fontSize, int[] codepoints, int codepointCount)`. В OneScript: `(string fileName, int fontSize, IValue codepoints, int codepointCount)`, где `codepoints` — `Массив` целых кодпоинтов или `Неопределено` (набор по умолчанию: передаются `null` и `0`). Если передан массив: `count = codepointCount > 0 ? min(codepointCount, chars.Length) : chars.Length`; иной тип — ошибка OneScript. `LoadFont` — обычная загрузка набора по умолчанию.
5. **Отрисовка и измерение.** `DrawTextEx` принимает шрифт, строку, позицию `Vector2`, размер и межбуквенный интервал (`float`), цвет; `DrawTextPro` дополнительно — origin `Vector2`, поворот в градусах. `MeasureTextEx` возвращает `Vector2` (читается через `ВекторX`/`ВекторY`). `SetTextLineSpacing(int)` — глобальная настройка raylib, влияет на многострочные текст/измерение; обёртка её не сбрасывает. `MeasureText` остаётся измерением стандартного шрифта по целому размеру.
6. **Строковые утилиты и владение буферами.**
   - `TextSubtext("text", position, length)` → строка: результат в статическом буфере raylib, копируется немедленно; позиция/длина — в байтах UTF-8, не в символах; при позиции за концом raylib возвращает пустую строку.
   - `TextReplace(text, search, replacement)` → строка: raylib выделяет результат через `RL_MALLOC`; обёртка копирует UTF-8 в управляемую строку и вызывает `Raylib.MemFree(ptr)` в `finally`; при `NULL` (например, пустой поиск) возвращается пустая строка, освобождать нечего.
   - `TextSplit(text, delimiter, count)` → `Массив` строк: raylib использует статические буферы (примерно 1024 байта текста, до 128 частей); обёртка копирует `count` строк и возвращает `Массив`; разделитель — односимвольная ASCII-строка (байт), не-ASCII не поддерживается; иная длина — ошибка; память освобождать не нужно.
   - `TextToInteger(text)` → целое: правила raylib (знак, остановка на нецифре, пустая строка → 0), без исключений.
   - `TextFormat` не оборачивается: в raylib-cs 6.0.0 есть только невариативная `TextFormat(SByte*)`, вызов с `%`-спецификаторами небезопасен; `TextToFloat` отсутствует. Направление [016-unicode-glyphs-font-atlas](../016-unicode-glyphs-font-atlas/spec.md) относит `TextFormat` к 008, поэтому здесь он явно зафиксирован как вне объёма до появления безопасной перегрузки/обновления биндинга и в 016 не дублируется. Остальные `Text*` (`TextToUpper/Lower/Pascal`, `TextLength`, `TextFindIndex`, `TextInsert`, `TextJoin`, `TextAppend`, `TextCopy`) в эту спецификацию не входят — по запросу или в рамках `016`.
7. **TTF-ассет.** Для `src/testFonts.os` добавляется открытый TTF (например, Roboto, Apache 2.0, или DejaVu Sans, Bitstream Vera) в `resources/fonts/`; источник и лицензия фиксируются в `README.md` (и рядом с файлом, если принято в проекте). Без ассета задачи загрузки пользовательского шрифта не закрываются; демо может использовать только стандартный шрифт. Кириллица/Unicode в стандартном шрифте не гарантируются; кодпоинты и глифы — в `016-unicode-glyphs-font-atlas`.
8. **Владение ресурсами.** Пользовательский шрифт — GPU-ресурс: выгружается ровно один раз через `UnloadFont`; стандартный шрифт не выгружается, а `UnloadFont` для него является безопасным no-op; неудачно загруженный шрифт не выгружается. Измерение и отрисовка владельца шрифта не меняют. Временная память `TextReplace` освобождается внутри обёртки; сырые указатели в OneScript не возвращаются.
9. **Имена.** Существующие `НарисоватьТекст`, `ИзмеритьТекст`, `ПоказатьFPS` сохраняются; новые русские имена выбираются при реализации и проверяются на занятость; английские alias равны именам raylib-cs. `Font` получает русское имя типа по правилам проекта (например, `Шрифт`/`Font`) — фиксируется при реализации в контракте и README.
10. **Документация и приёмка.** `README.md` дополняется разделами о шрифтах, отрисовке/измерении и строковых утилитах, лицензией TTF и ограничениями; ручные сценарии — `specs/manual-checklist.md`. `oscript -check` не заменяет визуальную проверку.

## Verification

Из корня репозитория после реализации:

```bash
dotnet build src/raylibos/raylibos.csproj
oscript -check src/testMeasureText.os
oscript -check src/testFonts.os
oscript -check src/testTextUtils.os
oscript -check src/test.os
oscript -check src/testRectPro.os
```

Ожидаемые результаты:

- `dotnet build` — без ошибок (код возврата 0).
- `oscript -check` — код возврата 0 для каждого скрипта.
- `oscript src/testTextUtils.os` — без окна, без исключений; проверены подстрока, замена, разбиение и целое.
- `oscript src/testMeasureText.os` — окно закрывается через ~2 с; `MeasureTextEx` > 0, межстрочный интервал меняет высоту, `DrawTextEx`/`DrawTextPro` отрисованы, стандартный шрифт не выгружался.
- `oscript src/testFonts.os` — окно закрывается автоматически; TTF загружен, `IsFontReady` = Истина, текст нарисован/измерен, пользовательский шрифт выгружен один раз.
- `oscript src/test.os` и `oscript src/testRectPro.os` — прежнее поведение (визуально при наличии GUI).
- При отсутствии GUI фиксируется «визуальная проверка не выполнялась»; ручные пункты остаются открытыми.

## Out of Scope

- `TextFormat` (невариативная сигнатура raylib-cs 6.0.0, небезопасное форматирование) и `TextToFloat` (отсутствует в биндинге).
- Остальные `Text*`-функции, не перечисленные в карточке (`TextToUpper/Lower/Pascal`, `TextLength`, `TextFindIndex`, `TextInsert`, `TextJoin`, `TextAppend`, `TextCopy`).
- Unicode-кодпоинты, глифы, атласы, `LoadFontFromMemory`/`FromImage`/`LoadFontData`, `DrawTextCodepoint(s)`, `GetCodepoint*`, `GenImageFontAtlas`, `ExportFontAsCode` — [016-unicode-glyphs-font-atlas](../016-unicode-glyphs-font-atlas/spec.md).
- Работа с изображениями и текстурами — [006-image-cpu](../006-image-cpu/spec.md), [007-texture-color](../007-texture-color/spec.md).
- Изменение версий пакетов, `dependency/`; сторонние шрифты без явной лицензии.

## Risks

- Без TTF-ассета загрузка пользовательского шрифта остаётся неподтверждённой; задача добавления ассета должна быть закрыта до отметки `[x]` у методов `LoadFont`/`LoadFontEx`.
- Ошибочная выгрузка стандартного шрифта может сломать последующую отрисовку текста во всём процессе; контракт и примеры явно запрещают это, а `UnloadFont` защищает стандартный шрифт no-op'ом; защита проверяется в `src/testFonts.os`.
- Утечка памяти в `TextReplace` при отсутствии `MemFree` или при исключении до освобождения; освобождение — в `finally`.
- Статические буферы `TextSubtext`/`TextSplit` перезаписываются следующими вызовами; копирование должно выполняться до любого другого вызова raylib.
- Байтовые позиции/разделители не совпадают с символьными представлениями OneScript; ограничения должны быть в README, чтобы не возникало ложных ожиданий.
- `IsFontReady` может отсутствовать в нативной библиотеке под этим именем; без fallback на `IsFontValid` — `EntryPointNotFoundException`.
- Визуальная проверка текста и шрифтов невозможна без GUI; пункты остаются открытыми.
