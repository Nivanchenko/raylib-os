# Implementation Plan: Unicode, глифы и атласы шрифтов

**Branch**: `016-unicode-glyphs-font-atlas` | **Date**: 2026-12-17 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/016-unicode-glyphs-font-atlas/spec.md` (файл [spec.md](./spec.md)).

## Summary

Дополнить `Рейлиб`/`Raylib` методами `rtext` для Unicode и шрифтов: кодовые точки (подсчёт, декодирование, преобразования), метрики глифов и отрисовка кодовых точек, загрузка шрифта из `Image` и памяти, экспорт шрифта в код, а по потребности — низкоуровневые данные глифов с атласом и строковые утилиты `Text*`. US1 не требует шрифта и окна и даёт MVP; US2–US4 зависят от типа `Font` из 008; `Text*` работают с байтами/ASCII и в большинстве случаев заменяются OneScript. Сырые указатели не возвращаются: кодовые точки и глифы копируются, `LoadFontData` владеет памятью через контекст `ДанныеГлифов`, `Rectangle*` атласа освобождается обёрткой. Стандартный шрифт не гарантирует кириллицу; для демо нужен шрифт с явной лицензией.

## Technical Context

**Language/Version**: C# (net6.0) в `src/raylibos/raylibos.csproj`; примеры и проверки — OneScript 2.x.

**Primary Dependencies**: Raylib-cs 6.0.0 (нативная raylib 5.5 в `dependency/`), OneScript 2.0.0-rc.8, OneScript.CoreLib, OneScript.StandardLibrary; тип `Font` и базовые шрифты/текст — направление 008.

**Storage**: N/A — исходный код, примеры и документация; для кириллического демо переиспользуется TTF-ассет с явной лицензией из 008 (`resources/fonts/`), при отсутствии в нём кириллицы добавляется отдельный шрифт с лицензией.

**Testing**: автоматического фреймворка и CI нет. Проверки: `dotnet build`, `oscript -check`, логические скрипты без окна (`src/testCodepoints.os`, `src/testGlyphs.os`, `src/testFontAtlas.os`, `src/testTextStrings.os`), оконные демо (`src/testGlyphDraw.os`, `src/testUnicodeFont.os`), ручная приёмка по `specs/manual-checklist.md`.

**Target Platform**: настольные ОС (Windows/Linux/macOS) с OpenGL для рисования; кодовые точки, метрики глифов и генерация атласа работают без окна.

**Project Type**: библиотека (внешняя компонента OneScript) + логические и интерактивные примеры в `src/test*.os`.

**Performance Goals**: отдельные требования не выдвигаются; копирование кодовых точек/строк линейно по длине; генерация атласа — по возможностям raylib.

**Constraints**: не возвращать сырые указатели и out-параметры; не менять версии пакетов и `dependency/`; стандартный шрифт не выгружать; переданные изображения/шрифты не выгружать обёрткой; память глифов/атласа освобождается ровно один раз; не дублировать 008 и 006; `Text*` — по потребности и с байтовой семантикой.

**Scale/Scope**: 27 новых методов (7 кодовых точек, 5 глифов/отрисовки, 3 загрузки/экспорта, 3 низкоуровневых, 9 `Text*`), новый контекст `ДанныеГлифов`; шесть новых примеров (`src/testCodepoints.os`, `src/testGlyphs.os`, `src/testGlyphDraw.os`, `src/testUnicodeFont.os`, `src/testFontAtlas.os`, `src/testTextStrings.os`); TTF-ассет с лицензией (переиспользуется из 008, если содержит кириллицу); `README.md`; `specs/manual-checklist.md`; контракт.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **I. Публичный контракт OneScript неприкосновенен** — СОБЛЮДАЕТСЯ. Новые методы получают `[ContextMethod("РусскоеИмя", "EnglishName")]`; английские alias совпадают с raylib-cs; русские имена проверяются на занятость (кандидаты — в контракте). `Font` остаётся типом 008; многозначные результаты — `Структура`; `LoadFontData` — контекст `ДанныеГлифов`/`GlyphData`; out-параметры и указатели не попадают в API. `TextAppend` адаптирован к неизменяемым строкам OneScript и это явно зафиксировано.
- **II. Источник истины — биндинг, сборка и `Raylibos.cs`** — СОБЛЮДАЕТСЯ. Сверено по XML и рефлексии: 27 методов присутствуют; `GetCodepointNext`/`Previous` и `DrawTextCodepoints` только pointer-only; `LoadFontData` имеет 6 параметров (без выходного `glyphCount`, в отличие от `basic_api.md`); `LoadFontFromMemory`/`LoadFontFromImage`/`IsFontReady`/`UnloadFont` относятся к 008/уже есть в биндинге; `TextToFloat`, `TextToSnake`, `TextToCamel`, `TextRemoveSpaces`, `LoadTextLines`, `UnloadTextLines`, `GetTextBetween`, `TextReplace*Alloc`, `TextInsertAlloc`, `MeasureTextCodepoints` отсутствуют и вынесены вне объёма. Обновление зависимости не требуется.
- **III. Проверяемое изменение и честная приёмка** — СОБЛЮДАЕТСЯ. US1 проверяется логически без окна и шрифта (`GetCodepointCount("Привет") = 6`, а не 12 байт, Next/Previous, `Load*`); US2–US4 — логическими проверками метрик/атласа и оконными демо; кириллица проверяется реальным запуском, а не сборкой. Ручные пункты остаются открытыми без проверки.
- **IV. Управление ресурсами и границы изменений** — СОБЛЮДАЕТСЯ. Сырые указатели не возвращаются; `LoadCodepoints`/`LoadUTF8` копируют и освобождают; `LoadFontData` владеет `GlyphInfo*` через `ДанныеГлифов` и освобождается ровно один раз (`UnloadFontData`, повтор — no-op); `Rectangle*` атласа освобождается `MemFree`; стандартный шрифт и переданные изображения/шрифты не выгружаются обёрткой; используемый TTF имеет явную лицензию (ассет 008 или отдельный). `dependency/`, пакеты, 008 и 006 не изменяются.
- **V. Документация и статус — часть результата** — СОБЛЮДАЕТСЯ. `README.md` получает пары имён, примеры, ограничения (кириллица, владение, байтовая семантика); `tasks.md` и `Status` отражают фактическое состояние; непроверенные визуальные пункты остаются открытыми.
- **VI. Spec-Driven Development** — СОБЛЮДАЕТСЯ. Артефакты созданы; работа начинается с открытой задачи `- [ ] T###` и заканчивается проверками, документацией и отметкой `[x]`.

Отклонений, требующих `## Complexity Tracking`, нет.

## Project Structure

### Documentation (this feature)

```text
specs/016-unicode-glyphs-font-atlas/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/public-api.md
```

### Source Code (repository root)

```text
src/raylibos/Raylibos.cs          # [ContextMethod]-обёртки, Font/GlyphData, преобразования IValue
src/testCodepoints.os             # новый: кодовые точки без окна и шрифта
src/testGlyphs.os                 # новый: индекс/метрики/прямоугольник глифа (шрифт по умолчанию)
src/testGlyphDraw.os              # новый: оконная отрисовка кодовых точек
src/testUnicodeFont.os            # новый: оконное демо кириллицы загруженным шрифтом
src/testFontAtlas.os              # новый: LoadFontData/GenImageFontAtlas/UnloadFontData
src/testTextStrings.os              # новый: строковые утилиты (по потребности)
resources/fonts/                  # TTF-ассет 008 (проверить кириллицу) или отдельный шрифт с лицензией
src/test*.os                      # существующие примеры; должны остаться работоспособными
README.md                         # пользовательская документация
specs/manual-checklist.md         # ручная визуальная приёмка
```

**Structure Decision**: одиночный проект-библиотека с примерами в `src/test*.os`; добавляются новый контекст `ДанныеГлифов` в `Raylibos.cs` и (при необходимости) отдельный TTF с явной лицензией в `resources/fonts/`; при наличии подходящего ассета 008 он переиспользуется.

## Current Implementation State

Сверено с `src/raylibos/Raylibos.cs`, `raylibos.csproj`, `resources/` и raylib-cs 6.0.0 на 2026-12-17:

- **Не реализовано**: все 27 планируемых методов и тип `ДанныеГлифов` отсутствуют; в `Raylibos.cs` только `НарисоватьТекст` (`DrawText`), `ИзмеритьТекст` (`MeasureText`), `DrawFPS`. Типа `Font` и обёрток шрифтов ещё нет (008).
- **Сверка биндинга**: `GetCodepointCount`, `GetCodepoint`, `GetCodepointNext`/`Previous`, `CodepointToUTF8`, `LoadCodepoints`/`UnloadCodepoints`, `LoadUTF8`/`UnloadUTF8`, `GetGlyphIndex/Info/AtlasRec`, `DrawTextCodepoint(s)`, `LoadFontFromImage`, `LoadFontFromMemory`, `LoadFontData`, `GenImageFontAtlas`, `UnloadFontData`, `ExportFontAsCode`, все 9 `Text*` — есть. `GetCodepointNext`/`Previous`, `DrawTextCodepoints`, `LoadFontData`, `GenImageFontAtlas`, `UnloadFontData`, `ExportFontAsCode` и все `Text*` — только pointer-перегрузки. `IsFontValid` в биндинге отсутствует (есть `IsFontReady`, 008). `LoadFontData` в биндинге — 6 параметров без выходного `glyphCount`; `basic_api.md` показывает 7.
- **Поведение raylib 5.5 (сверено с `rtext.c`)**: `GetCodepointPrevious` читает назад от переданного указателя; `GetCodepoint`/`Next` возвращают `?` (`0x3F`) при ошибке; `LoadFontData` с пустым набором использует 95 символов (с 32); `GenImageFontAtlas` выделяет `Rectangle*` через `RL_MALLOC` (освобождать `MemFree`); `TextToUpper/Lower/Pascal`, `TextJoin`, `TextSubtext` используют статический буфер; `TextInsert`/`TextReplace` выделяют память (`RL_MALLOC`); `TextAppend` изменяет буфер; `UnloadFontData` освобождает вложенные изображения глифов и массив.
- **Ассеты**: на момент миграции в `resources/` нет `.ttf`; направление 008 планирует добавить TTF с явной лицензией в `resources/fonts/` (см. [008](../008-fonts-text/plan.md)). 016 переиспользует этот ассет, если он содержит кириллицу, иначе добавляет отдельный шрифт с лицензией.
- **Расхождения со старой карточкой**: карточка перечисляла `LoadCodepoints`/`UnloadCodepoints`, `LoadUTF8`/`UnloadUTF8` как требующие владения — владение реализуется внутри обёрток, публичные `Unload*` не создаются. Карточка указывала `Text*` есть в биндинге — подтверждено, но все они pointer-only; `TextReplace`/`TextSplit`/`TextSubtext`/`TextToInteger` относятся к 008, `TextFormat` в 008 явно вне объёма (небезопасная невариативная сигнатура), а `TextCopy` не входит в обязательный объём (по запросу; 008 его также не планирует). `GetCodepointNext`/`Previous` есть, но без строковых перегрузок — контракт использует байтовые позиции.

## Technical Decisions & Constraints

### Решения

- **Кодовые точки**: `GetCodepoint`, `GetCodepointNext`, `GetCodepointPrevious` возвращают `Структура` `{КодоваяТочка, Размер}`; `CodepointToUTF8` — `{Строка, Размер}`. Для Next/Previous строка кодируется в UTF-8, позиция — байтовое смещение; обёртка проверяет диапазон (`Next`: `0..len-1`; `Previous`: `1..len`) и бросает исключение до вызова raylib. `GetCodepoint` использует строковую перегрузку; для пустой строки сохраняется поведение raylib (`0`, размер `1`).
- **Массивы кодовых точек**: `LoadCodepoints` → `Массив` int; `LoadUTF8` принимает `Массив` int, длина = длине массива. Копирование и освобождение нативной памяти — внутри обёртки (`UnloadCodepoints`/`UnloadUTF8` в `finally` или проверенная управляемая перегрузка); публичные `Unload*` не создаются.
- **Глифы**: `GetGlyphInfo` → `Структура` `{Значение, СмещениеX, СмещениеY, ПродвижениеX}`; поле `Image` не переносится, так как данные глифа принадлежат шрифту; `GetGlyphAtlasRec` → `Rectangle`.
- **Отрисовка**: `DrawTextCodepoints` копирует `Массив` в `int[]`; оба метода требуют окна и валидного `Font`; пустой массив — no-op.
- **Шрифты**: `LoadFontFromImage(image, key, firstChar)` и `LoadFontFromMemory(fileType, fileData, fontSize, codepoints)` возвращают `Font` из 008; пустой массив кодовых точек → `null`/`0` (набор по умолчанию). `ExportFontAsCode` конвертирует путь в UTF-8 `SByte*`, возвращает `bool`. Исходное изображение и шрифт не выгружаются.
- **Низкоуровневый атлас**: новый `[ContextClass("ДанныеГлифов", "GlyphData")]` (`GlyphDataWrapper : AutoContext<GlyphDataWrapper>`) хранит `GlyphInfo*` и `Количество`; `LoadFontData` создаёт его (пустой массив → 95 глифов), `GenImageFontAtlas` вызывает raylib, копирует `Rectangle*` в `Массив` и освобождает его `MemFree`, возвращает `Структура` `{Изображение, Прямоугольники}`, `UnloadFontData` освобождает данные ровно один раз и обнуляет указатель (повтор — no-op); после выгрузки `GenImageFontAtlas` бросает исключение.
- **`Text*` (по потребности)**: строки OneScript → UTF-8; статические буферы копируются немедленно; `TextInsert` копируется и освобождается `MemFree`; `TextAppend` возвращает `Структура` `{Текст, Позиция}`; `TextLength`/`TextFindIndex` — байтовые; функции не Unicode-осознанны. Не входят в MVP.
- **Имена**: английские alias — как в raylib-cs; русские имена выбираются при реализации, кандидаты — в контракте.

### Ограничения (перенесены из исходной карточки и сверки)

- Стандартный шрифт может не содержать кириллицу; для отображения текста сначала загрузить `Font` с нужными глифами.
- `LoadCodepoints`/`UnloadCodepoints` и `LoadUTF8`/`UnloadUTF8` выделяют память; копировать массивы/строки до освобождения. Предпочитать штатные Unicode-строки OneScript, если достаточно их возможностей.
- `LoadFontFromImage`, `LoadFontFromMemory`, `LoadFontData`, `GenImageFontAtlas`, `UnloadFontData`, `ExportFontAsCode` требуют отдельных правил владения глифами, атласом и GPU-шрифтом. **Не выгружать стандартный шрифт через `UnloadFont`.**
- `TextIsEqual`, `TextLength`, `TextInsert`, `TextJoin`, `TextAppend`, `TextFindIndex`, `TextToUpper`, `TextToLower`, `TextToPascal` есть в биндинге, но в большинстве случаев уже заменяются OneScript; добавлять по конкретному запросу. Часть более новых `Text*` из `basic_api.md` отсутствует в биндинге.
- Не выгружать `Image`, переданный в `LoadFontFromImage`, и `Font`, переданный в `ExportFontAsCode`/`DrawTextCodepoint(s)`/`GetGlyph*`.
- `LoadFontData` в raylib-cs 6.0.0 не имеет выходного `glyphCount`; число глифов определяется входным массивом/значением по умолчанию (95). Не переносить вслепую 7-параметровую C-сигнатуру из `basic_api.md`.
- `GenImageFontAtlas` выделяет `Rectangle*`; без освобождения будет утечка. `UnloadFontData` освобождает вложенные изображения глифов — не выгружать их отдельно.
- `GetGlyphInfo` не переносит `Image`; для прямоугольника в атласе использовать `GetGlyphAtlasRec`.
- `DrawTextCodepoint(s)` требует окна; `GetCodepoint*`, `LoadCodepoints`/`LoadUTF8`, `LoadFontFromMemory`, `LoadFontData`, `GenImageFontAtlas` работают без окна.
- Не менять `dependency/`, версии пакетов и существующие публичные имена; ручные пункты не отмечать по `-check`.

## Verification

```bash
# 1. Сборка
dotnet build src/raylibos/raylibos.csproj

# 2. Синтаксис всех скриптов
for script in src/test*.os; do oscript -check "$script" || exit 1; done

# 3. Логические проверки без окна
oscript src/testCodepoints.os   # ожидается код 0 и "Codepoints: OK"
oscript src/testGlyphs.os       # ожидается код 0 и "Glyphs: OK" (после 008)
oscript src/testFontAtlas.os    # ожидается код 0 и "Font atlas: OK" (по потребности)
oscript src/testTextStrings.os    # ожидается код 0 и "Text strings: OK" (по потребности)

# 4. Оконные демо (нужен GUI; из корня репозитория)
oscript src/testGlyphDraw.os    # отрисовка кодовых точек
oscript src/testUnicodeFont.os  # кириллица загруженным шрифтом
# Ожидается: символы/кириллица на экране, корректное закрытие, выгрузка шрифта один раз

# 5. Отсутствие вне-объёмных и дублирующих 008 методов
grep -n "TextToFloat\|TextToSnake\|TextToCamel\|TextRemoveSpaces\|LoadTextLines\|MeasureTextCodepoints\|GetFontDefault\|LoadFontEx\|MeasureTextEx\|DrawTextEx" src/raylibos/Raylibos.cs
# Ожидается: нет совпадений (шрифты/текст 008 не дублируются)

# 6. Гигиена diff
git diff --check
```

`oscript -check` проверяет только синтаксис; US1 должен проверять именно количество символов, а не байтов; кириллическое демо требует реального запуска. При отсутствии GUI визуальная проверка явно отмечается невыполненной в отчёте и `specs/manual-checklist.md`.

## Out of Scope

- Отсутствующие в raylib-cs 6.0.0 `Text*`: `TextToFloat`, `TextToSnake`, `TextToCamel`, `TextRemoveSpaces`, `LoadTextLines`, `UnloadTextLines`, `GetTextBetween`, `TextReplaceAlloc`, `TextReplaceBetween`, `TextReplaceBetweenAlloc`, `TextInsertAlloc`, `MeasureTextCodepoints`.
- Базовые шрифты и текст (008): `GetFontDefault`, `LoadFont`, `LoadFontEx`, `UnloadFont`, `IsFontReady`, `MeasureTextEx`, `DrawTextEx`, `DrawTextPro`, `SetTextLineSpacing`, `TextSubtext`, `TextReplace`, `TextSplit`, `TextToInteger`; `TextFormat` и `TextToFloat` в 008 явно вне объёма (небезопасная невариативная сигнатура / отсутствие в биндинге); `TextCopy` — по конкретному запросу и вне 9 методов US4 (008 его также не планирует).
- `Image`-инфраструктура (006): `LoadImage`, `GenImage*`, `GetImageColor` и т.п.
- Публичные `UnloadCodepoints`/`UnloadUTF8` (владение внутри обёртки), `LoadFontEx` из памяти с GPU-текстурой (008).
- Новые `Text*` из более новых версий raylib, обновление зависимости, `DllImport`-фолбэки, автоматический CI.
- Собственные алгоритмы упаковки атласа/растеризации шрифтов (используется raylib).

## Risks

- **Зависимость от 008**: US2–US4 не могут быть завершены без типа `Font`, `UnloadFont`, `IsFontReady`; US1 остаётся независимым MVP. Митигация: контракт и задачи явно разделяют US1 и зависимые истории; не подменять `Font` заглушкой.
- **Кириллица в стандартном шрифте**: демо со стандартным шрифтом может не показать кириллицу. Митигация: TTF-ассет с явной лицензией (переиспользуется из 008 или добавляется отдельно) и проверка наличия глифов (`GetGlyphIndex`), явная отметка в отчёте.
- **Владение глифами/атласом**: `LoadFontData`/`GenImageFontAtlas`/`UnloadFontData` — самый рискованный участок (нативные массивы, вложенные изображения, `Rectangle*`). Митигация: контекст `ДанныеГлифов`, освобождение ровно один раз, no-op при повторе, исключение при генерации после выгрузки, отдельный логический тест и явная пометка «по потребности».
- **Расхождение сигнатур**: `LoadFontData` в биндинге без выходного `glyphCount`; `basic_api.md` содержит 7 параметров. Митигация: контракт следует биндингу; число глифов определяется входом/значением по умолчанию (95); тест фиксирует фактическое число.
- **Байтовые позиции `GetCodepointNext`/`Previous`**: непривычны для OneScript и легко перепутать с индексами символов. Митигация: явные имена параметров, документация, проверка диапазонов в обёртке, тесты на кириллице; для итерации рекомендуется `LoadCodepoints`.
- **`Text*` и статические буферы**: ограничение ~1024 байт, не-Unicode-семантика, выделяемые строки. Митигация: копировать немедленно, освобождать `MemFree` для `TextInsert`, документировать ограничения, держать историю необязательной.
- **Отсутствие GUI**: `DrawTextCodepoint(s)` и кириллическое демо нельзя подтвердить `-check`. Митигация: честная фиксация невыполненной визуальной проверки и ручной чеклист.
