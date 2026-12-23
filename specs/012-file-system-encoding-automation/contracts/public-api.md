# Public API Contract: Файловая система, кодирование и automation events

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, таблице методов `Raylib-cs.dll` (monodis), экспортам `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0` и коду raylib 5.5 (`rcore.c`); окончательная проверка — `dotnet build src/raylibos/raylibos.csproj` и запуск примеров.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы `IsFileDropped`/`GetDroppedFiles` (drag&drop); файловые утилиты, логирование и Base64 открыты; automation events и `ComputeCRC32` отсутствуют в биндинге и вынесены вне объёма.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления. Отличия raylib-cs 6.0.0 / нативной raylib 5.5 отмечены комментариями.

### Файлы, специфичные для raylib-приложений (drag&drop)

```c
bool IsFileDropped(void);
FilePathList LoadDroppedFiles(void);
void UnloadDroppedFiles(FilePathList files);
```

Все три функции есть в raylib-cs 6.0.0 и нативной raylib 5.5. Публично обёрнуты `IsFileDropped` и `GetDroppedFiles`; `LoadDroppedFiles`/`UnloadDroppedFiles` вызываются внутри `GetDroppedFiles` и отдельно не публикуются.

### Общая работа с файлами

```c
bool FileExists(const char *fileName);
bool DirectoryExists(const char *dirPath);
bool IsFileExtension(const char *fileName, const char *ext);
const char *GetFileExtension(const char *fileName);
const char *GetFileName(const char *filePath);
const char *GetFileNameWithoutExt(const char *filePath);
const char *GetDirectoryPath(const char *filePath);
const char *GetWorkingDirectory(void);
const char *GetApplicationDirectory(void);
```

Отличия raylib-cs 6.0.0: `FileExists`/`DirectoryExists`/`GetFileExtension`/`GetFileName`/`GetFileNameWithoutExt`/`GetDirectoryPath`/`GetWorkingDirectory`/`GetApplicationDirectory` есть только с `sbyte*` (без `string`-перегрузок; `FileExists`/`DirectoryExists` не документированы в XML, но присутствуют в таблице методов). `IsFileExtension` имеет `string`-перегрузку. Все функции есть и в нативной raylib 5.5.

### Логирование

```c
void SetTraceLogLevel(int logLevel);
void TraceLog(int logLevel, const char *text);
```

В raylib-cs 6.0.0: `SetTraceLogLevel(TraceLogLevel)` и `TraceLog(TraceLogLevel, string)`; также есть `TraceLog(TraceLogLevel, sbyte*)`. `SetTraceLogCallback` присутствует, но принимает неуправляемый указатель функции и относится к [017-low-level-io-callbacks](../../017-low-level-io-callbacks/spec.md).

### Сжатие/кодирование

```c
char *EncodeDataBase64(const unsigned char *data, int dataSize, int *outputSize);
unsigned char *DecodeDataBase64(const char *text, int *outputSize);
// ComputeCRC32 из более нового C API отсутствует в raylib-cs 6.0.0
```

Оба метода Base64 есть в raylib-cs 6.0.0 (только pointer-формы) и нативной raylib 5.5; результаты выделяются через `RL_MALLOC` и освобождаются `MemFree` (есть в биндинге и нативной 5.5). `ComputeCRC32` в raylib-cs 6.0.0 **отсутствует**; при этом нативная raylib 5.5 экспортирует `ComputeCRC32`.

### Automation events

Следующие методы есть в `basic_api.md` и нативной raylib 5.5, но **отсутствуют в raylib-cs 6.0.0** (нет типов `AutomationEvent`, `AutomationEventList` и методов в `Raylib_cs.Raylib`); не планировать обёртку без обновления зависимости:

```c
AutomationEventList LoadAutomationEventList(const char *fileName);
void UnloadAutomationEventList(AutomationEventList list);
void SetAutomationEventList(AutomationEventList *list);
void StartAutomationEventRecording(void);
void StopAutomationEventRecording(void);
void PlayAutomationEvent(AutomationEvent event);
```

В нативной raylib 5.5 экспортируются также `SetAutomationEventBaseFrame` и `ExportAutomationEventList`; в биндинге их нет.

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod("РусскоеИмя", "EnglishName")]` в `src/raylibos/Raylibos.cs`. Имена и поведение не меняются.

| C-функция (English alias) | Русское имя | Строка `Raylibos.cs` | Аргументы → результат | Примечание |
|---|---|---|---|---|
| `IsFileDropped` | `ФайлПеретащен` | 1627–1631 | `()` → `Булево` | есть ли новые перетащенные файлы; проверять в кадре после `ИнициализацияОкна` |
| `GetDroppedFiles` (внутри `LoadDroppedFiles` + `UnloadDroppedFiles`) | `ПолучитьПеретащенныеФайлы` | 1633–1648 | `()` → `Массив` строк | копирует UTF-8 пути в `ArrayImpl`, освобождает `FilePathList` в `finally`; пустой список → пустой `Массив` |

`LoadDroppedFiles` и `UnloadDroppedFiles` отдельными публичными методами не публикуются: возврат `FilePathList` в OneScript означал бы сырой нативный ресурс.

## Контракт OneScript: планируемые методы

Русское имя для планируемых методов **выбирается при реализации** по действующим правилам и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. Кандидаты в таблицах — предложения, а не зафиксированные имена.

### Файловые утилиты (по запросу)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `FileExists` | по запросу | выбирается при реализации (кандидат — `ФайлСуществует`) | `(string fileName)` → `Булево`; в биндинге только `sbyte*`, путь маршалится в UTF-8 |
| `DirectoryExists` | по запросу | выбирается при реализации (кандидат — `КаталогСуществует`) | `(string dirPath)` → `Булево`; только `sbyte*` |
| `IsFileExtension` | по запросу | выбирается при реализации | `(string fileName, string ext)` → `Булево`; используется `string`-перегрузка биндинга |
| `GetFileExtension` | по запросу | выбирается при реализации | `(string fileName)` → `Строка`; указатель внутрь входа копируется немедленно; может быть пустая строка/NULL → пустая строка |
| `GetFileName` | по запросу | выбирается при реализации | `(string filePath)` → `Строка`; копируется немедленно |
| `GetFileNameWithoutExt` | по запросу | выбирается при реализации | `(string filePath)` → `Строка`; статический буфер raylib копируется немедленно |
| `GetDirectoryPath` | по запросу | выбирается при реализации | `(string filePath)` → `Строка`; статический буфер копируется немедленно |
| `GetWorkingDirectory` | по запросу | выбирается при реализации | `()` → `Строка`; статический буфер копируется немедленно |
| `GetApplicationDirectory` | по запросу | выбирается при реализации | `()` → `Строка`; статический буфер копируется немедленно |

### Логирование (по запросу)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `SetTraceLogLevel` | по запросу | выбирается при реализации | `(int logLevel)` → `void`; число приводится к `TraceLogLevel` (All…None) |
| `TraceLog` | по запросу | выбирается при реализации | `(int logLevel, string text)` → `void`; используется `string`-перегрузка |

### Base64 (по запросу)

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `EncodeDataBase64` | по запросу | выбирается при реализации | `(ДвоичныеДанные data)` → `Строка`; при невозможности маршалинга типа — `Массив` чисел (байты) |
| `DecodeDataBase64` | по запросу | выбирается при реализации | `(string text)` → `ДвоичныеДанные`; при невозможности маршалинга — `Массив` чисел (байты); некорректный вход не валидируется |

### Automation events и CRC32

Не являются планируемыми: в raylib-cs 6.0.0 отсутствуют типы/методы. Задач на них нет; см. «Вне объёма».

## Преобразования аргументов и результата

- Пути (`fileName`, `dirPath`, `filePath`) принимаются как `string`. Для pointer-only функций биндинга путь кодируется в UTF-8 с нулевым терминатором во временном неуправляемом буфере, который освобождается в `finally`; для `GetFileExtension`/`GetFileName`/`GetFileNameWithoutExt`/`GetDirectoryPath` входная строка должна оставаться живой до копирования результата.
- Возвращаемые `sbyte*` копируются в управляемую `string` немедленно через `Marshal.PtrToStringUTF8` (при `NULL` — пустая строка); наружу сырой указатель не возвращается.
- Булевы результаты (`FileExists`, `DirectoryExists`, `IsFileExtension`, `IsFileDropped`) возвращаются как `Булево`; `IsFileExtension` использует `string`-перегрузку.
- `GetDroppedFiles`: `files.Count` → цикл по `files.Paths[i]` → `Marshal.PtrToStringUTF8` → `ArrayImpl.Add(ValueFactory.Create(...))`; результат — `Массив` строк.
- Логирование: `int` → `(TraceLogLevel)logLevel`; `TraceLog` — `string`-перегрузка; коды уровней — значения enum `TraceLogLevel` (`All`, `Trace`, `Debug`, `Info`, `Warning`, `Error`, `Fatal`, `None`).
- Base64: `EncodeDataBase64`: байты `ДвоичныеДанные` → `byte[]`/указатель + длина → `outputSize`; результат (ASCII) копируется в `string`; память освобождается `MemFree`. `DecodeDataBase64`: строка → UTF-8 с нулевым терминатором → `outputSize` → копия в `byte[]`/`ДвоичныеДанные`; память освобождается `MemFree`. Копирование выполняется до освобождения.
- Запасной вариант для Base64 — `Массив` чисел (значения 0..255) вместо `ДвоичныеДанные`; выбор фиксируется при реализации в этой таблице и в `README.md`.

## Владение ресурсами

- **`FilePathList`**: нативный список путей принадлежит raylib; `LoadDroppedFiles` возвращает внутренние указатели, `UnloadDroppedFiles` освобождает пути и массив. `GetDroppedFiles` копирует строки и освобождает список в `finally`; повторное освобождение невозможно, строки `Массива` остаются валидными.
- **`GetFileExtension`/`GetFileName`**: возвращают указатель внутрь входной строки — копируется немедленно, входной буфер живёт до конца вызова.
- **`GetFileNameWithoutExt`/`GetDirectoryPath`/`GetWorkingDirectory`/`GetApplicationDirectory`**: возвращают статический буфер raylib — копируется немедленно, до следующего вызова; в OneScript статический буфер не удерживается.
- **`EncodeDataBase64`/`DecodeDataBase64`**: результат выделен raylib через `RL_MALLOC`; обёртка копирует данные и освобождает память через `Raylib.MemFree` (не `Marshal.FreeHGlobal`) в `finally`; пустой/нулевой указатель не освобождается.
- **Логирование**: не создаёт ресурсов; строки копируются/передаются в raylib на время вызова.
- **Drag&drop**: нативный список освобождается внутри `ПолучитьПеретащенныеФайлы`; вызывающий не должен пытаться освободить его повторно (доступа к нему нет).

## Граничные случаи

- **Пустой список drag&drop**: `ФайлПеретащен` = `Ложь`, `ПолучитьПеретащенныеФайлы` = пустой `Массив`; `Неопределено` не возвращается. Повторный вызов без нового перетаскивания — снова пустой `Массив`.
- **Кириллица/пробелы в путях**: UTF-8 на входе и выходе; некорректная UTF-8-последовательность не должна ронять процесс.
- **Отсутствующий файл/каталог**: `FileExists`/`DirectoryExists` возвращают `Ложь`, не исключение.
- **Путь без расширения, без каталога, пустая строка**: результат определяется raylib; обёртка не валидирует и не падает. Для `GetFileExtension` без расширения возможна пустая строка (в C — `NULL`).
- **Разделители пути**: raylib распознаёт `/` и `\` в `GetFileName`; конкретный результат для смешанных разделителей фиксируется тестом.
- **Статический буфер**: если сохранить результат до следующего вызова raylib без копирования — данные будут перезаписаны; обёртка копирует сразу, в OneScript такой проблемы нет.
- **`TraceLog`**: при уровне выше порога сообщение может не выводиться; исключение не бросается. Уровень вне enum не валидируется; формат лога — ответственность raylib.
- **Base64, пустой вход**: `EncodeDataBase64` с пустыми данными → пустая строка (outputSize 0); `DecodeDataBase64` с пустой строкой → пустые данные; проверить фактическое поведение raylib 5.5 тестом.
- **Base64, некорректный вход**: raylib не валидирует строку; возможны некорректный размер/байты, но обёртка не должна падать; память освобождается.
- **Automation events / CRC32**: методов и типов нет в raylib-cs 6.0.0; вызов невозможен без DllImport-решения, которое вне объёма.
- **Окно**: drag&drop требует инициализированного окна и графического окружения; файловые утилиты, логирование и Base64 работают без окна.

## Вне объёма

- **Automation events**: `LoadAutomationEventList`, `UnloadAutomationEventList`, `SetAutomationEventList`, `StartAutomationEventRecording`, `StopAutomationEventRecording`, `PlayAutomationEvent` (плюс нативные `SetAutomationEventBaseFrame`, `ExportAutomationEventList`) — типов/методов нет в raylib-cs 6.0.0; обновление зависимости или DllImport-решение — отдельно.
- **`ComputeCRC32`** — есть в нативной raylib 5.5, отсутствует в raylib-cs 6.0.0; вне объёма.
- **`SetTraceLogCallback`** (неуправляемый указатель) и прочие колбэки; **`LoadFileData`/`UnloadFileData`/`SaveFileData`/`ExportDataAsCode`**, **`LoadFileText`/`SaveFileText`**, **`LoadDirectoryFiles*`**, **`CompressData`/`DecompressData`**, **`MemAlloc`/`MemFree`/`MemRealloc`** как публичный API — [017-low-level-io-callbacks](../../017-low-level-io-callbacks/spec.md).
- **`TakeScreenshot`** и скриншоты — [002-timing-cursor-misc](../../002-timing-cursor-misc/spec.md).
- **`GetFileModTime`**, **`GetFileLength`**, **`IsPathFile`**, **`GetPrevDirectoryPath`**, **`ChangeDirectory`** и прочие не входившие в карточку методы — по отдельному запросу.
- **Публичные `LoadDroppedFiles`/`UnloadDroppedFiles`** с сырым `FilePathList` — не публикуются.
- Обновление raylib-cs/нативной raylib, изменение `dependency/` и `.csproj`.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная приёмка (D1 и сценарий `src/testFileUtils.os`).
- [002-timing-cursor-misc](../../002-timing-cursor-misc/spec.md), [017-low-level-io-callbacks](../../017-low-level-io-callbacks/spec.md) — смежные направления.
