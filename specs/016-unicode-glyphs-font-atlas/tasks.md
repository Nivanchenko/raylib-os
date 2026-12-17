---
description: "Задачи направления 016: Unicode, глифы и атласы шрифтов"
---

# Tasks: Unicode, глифы и атласы шрифтов

**Input**: Design documents from `/specs/016-unicode-glyphs-font-atlas/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), contracts/public-api.md; для US2–US4 — `Font`/`UnloadFont`/`IsFontReady` из `specs/008-fonts-text/`; для проверок `Image` — `specs/006-image-cpu/`.

**Tests**: тестовый фреймворк не используется, но конституция требует проверяемого изменения: создаются логические `src/test*.os` и оконные демо; `-check` и сборка не заменяют проверку значений, владения ресурсами и визуальную приёмку.

**Organization**: задачи сгруппированы по пользовательским сценариям; US4 явно помечены как «по потребности» и не входят в MVP. Все задачи открыты (`[ ]`), реализация не начата. Задачи, изменяющие `src/raylibos/Raylibos.cs`, выполняются последовательно.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: можно выполнять параллельно (разные файлы, нет зависимостей)
- **[Story]**: привязка к пользовательскому сценарию (`US1`–`US4`)
- В описании указаны конкретные методы и точные пути файлов

## Path Conventions

- **Single project**: `src/raylibos/Raylibos.cs` — обёртки; `src/test*.os` — примеры; `resources/` — ассеты; `README.md` — документация; `specs/016-unicode-glyphs-font-atlas/` — артефакты Spec Kit; `specs/manual-checklist.md` — ручная приёмка.

## Phase 1: Setup

**Purpose**: подтвердить исходное состояние, сигнатуры и границы объёма

- [ ] T001 [P] Проверить `git status --short`, выполнить `dotnet build src/raylibos/raylibos.csproj` и убедиться, что в `src/raylibos/Raylibos.cs` нет планируемых методов и типов: `grep -n "GetCodepoint\|CodepointToUTF8\|LoadUTF8\|GetGlyph\|DrawTextCodepoint\|LoadFontFromImage\|LoadFontFromMemory\|LoadFontData\|GenImageFontAtlas\|UnloadFontData\|ExportFontAsCode\|TextIsEqual\|TextLength\|TextInsert\|TextJoin\|TextAppend\|TextFindIndex\|TextToUpper\|TextToLower\|TextToPascal\|ДанныеГлифов\|GlyphData" src/raylibos/Raylibos.cs` не даёт совпадений.
- [ ] T002 [P] Перепроверить по `Raylib-cs.xml` и рефлексии: pointer-only `GetCodepointNext`/`Previous`/`DrawTextCodepoints`/`LoadFontData`/`GenImageFontAtlas`/`UnloadFontData`/`ExportFontAsCode`/`Text*`; 6 параметров `LoadFontData` без выходного `glyphCount`; отсутствие `IsFontValid`; наличие `IsFontReady`/`UnloadFont` (008); `GlyphInfo` = `Value/OffsetX/OffsetY/AdvanceX/Image`; список отсутствующих `Text*`; при расхождении обновить `specs/016-unicode-glyphs-font-atlas/contracts/public-api.md`.

## Phase 2: Foundational

**Purpose**: общие приёмы работы с UTF-8, структурами и нативными буферами

- [ ] T003 Проверить/добавить в `src/raylibos/Raylibos.cs` приватные помощники преобразования `string` ↔ UTF-8 (`sbyte*`/`byte*`) с закреплением массива и проверкой байтовых позиций; переиспользовать существующие помощники, если они появились в других направлениях, и не раскрывать указатели.
- [ ] T004 Проверить/добавить в `src/raylibos/Raylibos.cs` приватные помощники создания `Структура` OneScript для многозначных результатов, немедленного копирования строк из статических буферов и освобождения выделенных строк/массивов (`MemFree`, `UnloadCodepoints`, `UnloadUTF8`) в `finally`.
- [ ] T005 [P] Проверить наличие типа `Font`, `UnloadFont` и `IsFontReady` из `specs/008-fonts-text/` и `Image`-инфраструктуры из `specs/006-image-cpu/`; если их ещё нет, зафиксировать зависимость в `plan.md` и оставить задачи US2–US4 с `Font`/`Image` заблокированными, не подменяя типы заглушками; US1 от них не зависит.

**Checkpoint**: инфраструктура и зависимости подтверждены; можно начинать US1

---

## Phase 3: User Story 1 - Кодовые точки Unicode без шрифта и окна (Priority: P1) 🎯 MVP

**Goal**: подсчёт и преобразование кодовых точек работают без окна и шрифта, с корректной обработкой границ.

**Independent Test**: `oscript src/testCodepoints.os` — код 0 и `Codepoints: OK`; `GetCodepointCount("Привет") = 6`, а не 12 байт.

- [ ] T006 [US1] Создать `src/testCodepoints.os`: без окна и шрифта проверить `GetCodepointCount` для `"Привет"` (6), `"Hello"` (5), пустой строки (0); `GetCodepoint("Привет")` → `{1055, 2}`; `GetCodepointNext` с позиций 0 и 2; `GetCodepointPrevious` с позиций 12 и 2; `CodepointToUTF8(1055)` → `"П"`, размер 2; `LoadCodepoints("Привет")` → `[1055, 1088, 1080, 1074, 1077, 1090]`; `LoadUTF8([1055, 1088])` → `"Пр"`; недопустимые позиции дают исключение; невалидный UTF-8 даёт `?`; вывести `Codepoints: OK`.
- [ ] T007 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `GetCodepointCount` (кандидат — `КоличествоКодовыхТочек`), `GetCodepoint` (кандидат — `ПолучитьКодовуюТочку`, `Структура` `{КодоваяТочка, Размер}`) и `CodepointToUTF8` (кандидат — `КодоваяТочкаВUTF8`, `Структура` `{Строка, Размер}`); это первый небольшой шаг направления.
- [ ] T008 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `GetCodepointNext` и `GetCodepointPrevious` (кандидаты — `СледующаяКодоваяТочка`, `ПредыдущаяКодоваяТочка`) с байтовой позицией, проверкой диапазона до нативного вызова и возвратом `Структура` `{КодоваяТочка, Размер}`.
- [ ] T009 [US1] Добавить в `src/raylibos/Raylibos.cs` обёртки `LoadCodepoints` (кандидат — `ЗагрузитьКодовыеТочки`, возврат `Массив` int) и `LoadUTF8` (кандидат — `ЗагрузитьUTF8`, длина из массива): копирование данных, освобождение нативной памяти в `finally`, без публичных `UnloadCodepoints`/`UnloadUTF8`.
- [ ] T010 [US1] Собрать компонент, выполнить `oscript src/testCodepoints.os`; дополнительно проверить 4-байтовую кодовую точку (например, эмодзи), пустые входы и отсутствие утечек/двойного освобождения; зафиксировать фактические значения raylib для пустой строки и невалидного UTF-8.

**Checkpoint**: US1 — готовый MVP, не зависящий от 008 и окна

---

## Phase 4: User Story 2 - Метрики глифов и отрисовка кодовых точек (Priority: P2)

**Goal**: индекс, метрики и прямоугольник глифа доступны для `Font`; кодовые точки рисуются в окне.

**Independent Test**: `oscript src/testGlyphs.os` (без окна, `Glyphs: OK`) и `oscript src/testGlyphDraw.os` (окно); визуальная приёмка — `specs/manual-checklist.md`.

- [ ] T011 [US2] Создать `src/testGlyphs.os`: получить шрифт по умолчанию через 008, проверить `GetGlyphIndex`, `GetGlyphInfo` (поля `Значение`, `СмещениеX`, `СмещениеY`, `ПродвижениеX`, отсутствие `Image`) и `GetGlyphAtlasRec` для `'A'` и отсутствующей кодовой точки (fallback `?`), вывести `Glyphs: OK`.
- [ ] T012 [US2] Создать `src/testGlyphDraw.os`: окно, шрифт по умолчанию из 008, `DrawTextCodepoint` и `DrawTextCodepoints` (ASCII-кодовые точки, позиция, размер, интервал, цвет), пустой массив как no-op, автоматическое закрытие окна.
- [ ] T013 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `GetGlyphIndex` (кандидат — `ИндексГлифа`), `GetGlyphInfo` (кандидат — `ИнформацияОГлифе`, `Структура` без `Image`) и `GetGlyphAtlasRec` (кандидат — `ПрямоугольникГлифаВАтласе`, `Rectangle`).
- [ ] T014 [US2] Добавить в `src/raylibos/Raylibos.cs` обёртки `DrawTextCodepoint` (кандидат — `НарисоватьКодовуюТочку`) и `DrawTextCodepoints` (кандидат — `НарисоватьКодовыеТочки`; `Массив` → `int[]`, пустой массив — no-op).
- [ ] T015 [US2] Собрать компонент, выполнить `oscript src/testGlyphs.os`, проверить `oscript -check src/testGlyphDraw.os`, запустить демо при наличии GUI и зафиксировать результат в `specs/manual-checklist.md`; при отсутствии GUI явно отметить, что визуальная проверка не выполнялась.

**Checkpoint**: US2 работает после 008; US1 не затронут

---

## Phase 5: User Story 3 - Шрифт из Image/памяти, кириллица и экспорт (Priority: P2)

**Goal**: загрузка пользовательского шрифта с кириллицей, отрисовка кириллицы и экспорт шрифта в код.

**Independent Test**: `oscript src/testUnicodeFont.os` (окно, кириллица) и проверка `ExportFontAsCode` во временный файл; визуальная приёмка — `specs/manual-checklist.md`.

- [ ] T016 [US3] Проверить TTF-ассет из 008 (`resources/fonts/`): содержит ли он кириллицу (`П`, `ё`); если да — переиспользовать его и зафиксировать источник/лицензию в `README.md`; если нет или ассет ещё не добавлен — добавить отдельный свободный шрифт с кириллицей и явной лицензией в `resources/fonts/` (не добавлять ассет без лицензии).
- [ ] T017 [US3] Создать `src/testUnicodeFont.os`: окно, загрузка шрифта с кириллицей из файла через `ДвоичныеДанные` и `LoadFontFromMemory`, проверка `GetGlyphIndex` для `П`/`ё`, отрисовка кириллицы через `DrawTextCodepoint(s)` (и/или `DrawTextEx` из 008), выгрузка шрифта ровно один раз; при доступном шрифте проверить `ExportFontAsCode` во временный файл и удалить его.
- [ ] T018 [US3] Добавить в `src/raylibos/Raylibos.cs` обёртки `LoadFontFromImage` (кандидат — `ЗагрузитьШрифтИзИзображения`), `LoadFontFromMemory` (кандидат — `ЗагрузитьШрифтИзПамяти`; `ДвоичныеДанные` + `Массив` кодовых точек) и `ExportFontAsCode` (кандидат — `ЭкспортироватьШрифтВКод`; путь → UTF-8 `SByte*`, возврат `bool`).
- [ ] T019 [US3] Собрать компонент, проверить `oscript -check src/testUnicodeFont.os`, запустить демо при наличии GUI, зафиксировать ручную проверку кириллицы в `specs/manual-checklist.md`; убедиться, что стандартный шрифт и исходное изображение не выгружаются обёрткой, а шрифт выгружается один раз.

**Checkpoint**: кириллица отображается загруженным шрифтом; экспорт в код не ломает шрифт

---

## Phase 6: User Story 4 - Низкоуровневый атлас и строковые утилиты raylib (по потребности) (Priority: P3)

**Goal**: безопасный контекст `ДанныеГлифов`, генерация атласа и однократное освобождение нативной памяти; девять `Text*` работают с корректным владением и байтовой семантикой. Необязательная история: её части независимы друг от друга и от MVP.

**Independent Test**: `oscript src/testFontAtlas.os` — код 0 и `Font atlas: OK`; `oscript src/testTextStrings.os` — код 0 и `Text strings: OK`; для кириллицы регистр не гарантируется.

- [ ] T020 [US4] Создать `src/testFontAtlas.os`: загрузить TTF-данные, вызвать `LoadFontData` с массивом кодовых точек (и с пустым массивом для проверки 95 глифов), проверить `Количество`, вызвать `GenImageFontAtlas`, проверить длину `Прямоугольники` и размеры `Изображение`, выгрузить `Изображение`, вызвать `UnloadFontData` дважды (второй раз — no-op), проверить исключение при `GenImageFontAtlas` после выгрузки; вывести `Font atlas: OK`.
- [ ] T021 [US4] Добавить в `src/raylibos/Raylibos.cs` контекст `[ContextClass("ДанныеГлифов", "GlyphData")] GlyphDataWrapper : AutoContext<GlyphDataWrapper>` (скрытый `GlyphInfo*`, `Количество`/`Count`) и обёртки `LoadFontData` (кандидат — `ЗагрузитьДанныеШрифта`; пустой массив → 95 глифов) и `UnloadFontData` (кандидат — `ВыгрузитьДанныеШрифта`; идемпотентная выгрузка).
- [ ] T022 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртку `GenImageFontAtlas` (кандидат — `СгенерироватьАтласШрифта`): проверка валидности данных глифов, вызов raylib, копирование `Rectangle*` в `Массив`, `MemFree` массива прямоугольников, возврат `Структура` `{Изображение, Прямоугольники}`.
- [ ] T023 [US4] Собрать компонент, выполнить `oscript src/testFontAtlas.os`; проверить отсутствие утечек/двойного освобождения и корректность исключений; обновить `contracts/public-api.md` при уточнении поведения.
- [ ] T024 [US4] Создать `src/testTextStrings.os`: проверить `TextIsEqual`, `TextLength` (байты: `"Привет"` → 12, `"Hello"` → 5), `TextFindIndex` (байтовый индекс и `-1`), `TextInsert` (`"Hello"` + `"!"` в 5 → `"Hello!"`), `TextJoin` (`["a","b","c"]` + `","` → `"a,b,c"`), `TextAppend` (структура `{Текст: "abcdef", Позиция: 6}`), `TextToUpper`/`TextToLower`/`TextToPascal`; вывести `Text strings: OK`.
- [ ] T025 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртки `TextIsEqual` (кандидат — `ТекстРавен`), `TextLength` (`ДлинаТекста`), `TextFindIndex` (`НайтиТекст`), `TextToUpper` (`ТекстВВерхнийРегистр`), `TextToLower` (`ТекстВНижнийРегистр`), `TextToPascal` (`ТекстВPascalCase`); строки из статических буферов копировать немедленно.
- [ ] T026 [US4] Добавить в `src/raylibos/Raylibos.cs` обёртки `TextInsert` (`ВставитьТекст`; результат выделяется raylib — копировать и освободить `MemFree`), `TextJoin` (`ОбъединитьТекст`; массив строк → `SByte**`, копировать результат) и `TextAppend` (`ДописатьТекст`; возврат `Структура` `{Текст, Позиция}`).
- [ ] T027 [US4] Собрать компонент, выполнить `oscript src/testTextStrings.os`; проверить отсутствие утечек и корректность байтовой семантики; зафиксировать ограничение по длине строк/кириллице в `README.md`.

**Checkpoint**: US4 (необязательная) работает независимо; MVP не требует её выполнения

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: документация, проверка границ объёма и итоговые проверки

- [ ] T028 [P] Обновить `README.md`: русские имена и английские alias, примеры для кодовых точек/глифов/загрузки шрифта/кириллицы, ограничения (стандартный шрифт, владение `Font`/`ДанныеГлифов`, байтовая семантика `Text*`, лицензия шрифта).
- [ ] T029 [P] Добавить в `specs/manual-checklist.md` пункты визуальной проверки `src/testGlyphDraw.os` и `src/testUnicodeFont.os` со ссылкой на `specs/016-unicode-glyphs-font-atlas/spec.md` (если они ещё не добавлены).
- [ ] T030 [P] Проверить отсутствие вне-объёмных и дублирующих 008 методов: `grep -n "TextToFloat\|TextToSnake\|TextToCamel\|TextRemoveSpaces\|LoadTextLines\|MeasureTextCodepoints\|GetFontDefault\|LoadFontEx\|MeasureTextEx\|DrawTextEx" src/raylibos/Raylibos.cs` не даёт совпадений; `GetCodepoint*`/`Load*` не дублируют 008.
- [ ] T031 Финальная проверка: `dotnet build src/raylibos/raylibos.csproj`; `for script in src/test*.os; do oscript -check "$script" || exit 1; done`; запуск логических тестов и оконных демо; `git diff --check`; после выполнения задач обновить `Status` в `specs/016-unicode-glyphs-font-atlas/spec.md` и строку 016 в `specs/README.md`.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: без зависимостей.
- **Foundational (Phase 2)**: зависит от Setup; блокирует US1–US4 (T005 — только US2–US4).
- **User Stories (Phase 3–6)**: зависят от Foundational; US1 не зависит от 008 и окна; US2–US4 зависят от `Font` из 008; US4 необязательны.
- **Polish (Phase 7)**: зависит от завершения нужных сценариев.

### User Story Dependencies

- **US1 (P1)**: после Foundational; не зависит от 008/окна; даёт MVP.
- **US2 (P2)**: после Foundational и 008 (`Font`); отрисовка требует окна; не зависит от US3/US4.
- **US3 (P2)**: после Foundational и 008; использует TTF-ассет 008 (или отдельный шрифт с лицензией при отсутствии кириллицы); использует `ДвоичныеДанные` и `Image`-инфраструктуру (006), но не зависит от US2.
- **US4 (P3, по потребности)**: после Foundational; часть с атласом зависит от 008 (`Font`/TTF-ассет), часть `Text*` не зависит от шрифтов и окна; не зависит от US2/US3.

### Within Each User Story

- Сначала тестовый скрипт, затем реализация в `src/raylibos/Raylibos.cs`, затем сборка и проверка.
- Задачи с изменением `src/raylibos/Raylibos.cs` выполняются последовательно.
- Нативные буферы освобождаются ровно один раз в `finally`; строки из статических буферов копируются немедленно.

### Parallel Opportunities

- T001 и T002 — независимые проверки; T005 — отдельная проверка зависимостей.
- T028, T029 и T030 — разные файлы/проверки, могут выполняться параллельно после кода.
- Часть `Text*` истории US4 может выполняться параллельно US2/US3 другим исполнителем, так как не пересекается по зависимостям, но изменение `Raylibos.cs` сериализуется.

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Выполнить Setup и Foundational.
2. Реализовать US1: `src/testCodepoints.os` и 7 методов кодовых точек.
3. **Остановиться и проверить**: `dotnet build`, `oscript src/testCodepoints.os` (код 0, `Codepoints: OK`).
4. US1 не требует 008, шрифта или окна — это самостоятельный MVP.

### Incremental Delivery

1. US1 → кодовые точки → MVP.
2. US2 → глифы и отрисовка кодовых точек (после 008) → логический тест + оконное демо.
3. US3 → шрифт из памяти/Image, кириллица, экспорт → оконное демо + ручная проверка.
4. US4 → низкоуровневый атлас и строковые утилиты (по потребности) → два логических теста.
6. Polish → README, ручной чеклист, финальные проверки и статус.

### Parallel Team Strategy

1. Один исполнитель ведёт `src/raylibos/Raylibos.cs` и общие UTF-8/Structure-помощники.
2. После стабилизации контракта другие могут параллельно проверять/готовить TTF-ассет и лицензию, `README.md`, `specs/manual-checklist.md` и независимые проверки.

---

## Notes

- `[P]` — только задачи с разными файлами; изменение `src/raylibos/Raylibos.cs` не помечается `[P]` вместе с другой задачей по этому файлу.
- `[US1]`–`[US4]` связывают задачи со `spec.md`; Setup/Foundational/Polish меток историй не имеют.
- Все задачи открыты (`[ ]`): направление в статусе `Not Started`.
- US4 — пункты «по потребности», они не входят в обязательный MVP.
- Не создавать задачи для отсутствующих в биндинге `TextToFloat`/`TextToSnake`/`TextToCamel`/`TextRemoveSpaces`/`LoadTextLines`/`UnloadTextLines`/`GetTextBetween`/`TextReplace*Alloc`/`TextInsertAlloc`/`MeasureTextCodepoints` и для методов 008/006.
- `oscript -check` проверяет только синтаксис; US1 должен проверять именно число символов, а не байтов; кириллица требует реального запуска с GUI.
- Ручные пункты отмечаются только после реальной проверки; непроверенные остаются открытыми в `specs/manual-checklist.md`.
