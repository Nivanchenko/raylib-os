# Public API Contract: Бинарные файлы, каталоги и колбэки

**Спецификация**: [spec.md](../spec.md)
**План**: [plan.md](../plan.md)
**Направление**: `017-low-level-io-callbacks`
**Дата сверки**: 2026-12-17

## Источник истины и версия биндинга

- **Пакет**: Raylib-cs 6.0.0 (`src/raylibos/raylibos.csproj`), нативная raylib 5.5 из `dependency/`.
- **Проверка**: `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, рефлексия по `Raylib-cs.dll`, экспорты `dependency/MacOS/libraylib.5.5.0.dylib` (`nm`), поведение — по исходникам raylib 5.5 (`utils.c`, `rcore.c`). Окончательно — `dotnet build src/raylibos/Raylibos.csproj`.
- **Текущее состояние `src/raylibos/Raylibos.cs`**: ни один из планируемых методов не обёрнут; реализованы только `ФайлПеретащен` (`IsFileDropped`) и `ПолучитьПеретащенныеФайлы` (`GetDroppedFiles`) — образец копирования `FilePathList` и выгрузки в `finally`.
- **C-сигнатуры** приведены дословно по `basic_api.md`; отличия raylib-cs 6.0.0 и raylib 5.5 отмечены в таблицах.

## C-сигнатуры и статус

Обозначения: **planned** — входит в объём 017; **internal** — используется обёрткой, но не публикуется; **out-of-scope** — не оборачивается; **012** — относится к [012](../../012-file-system-encoding-automation/spec.md).

### Бинарные и текстовые файлы

```c
unsigned char *LoadFileData(const char *fileName, int *dataSize); // Load file data as byte array (read)
void UnloadFileData(unsigned char *data);                     // Unload file data allocated by LoadFileData()
bool SaveFileData(const char *fileName, void *data, int dataSize); // Save data to file from byte array (write), returns true on success
bool ExportDataAsCode(const unsigned char *data, int dataSize, const char *fileName); // Export data to code (.h), returns true on success
char *LoadFileText(const char *fileName);                     // Load text data from file (read), returns a '\0' terminated string
void UnloadFileText(char *text);                              // Unload file text data allocated by LoadFileText()
bool SaveFileText(const char *fileName, const char *text);    // Save text data to file (write), string must be '\0' terminated, returns true on success
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `LoadFileData` | есть | `Byte* LoadFileData(SByte*, UInt32*)` и `Byte* LoadFileData(string, out uint bytesRead)` | **planned** |
| `UnloadFileData` | есть | `Void UnloadFileData(Byte*)` | **internal** |
| `SaveFileData` | есть | **только pointer-перегрузка**: `CBool SaveFileData(SByte* fileName, Void* data, UInt32 bytesToWrite)` | **planned** |
| `ExportDataAsCode` | есть | **только pointer-перегрузка**: `CBool ExportDataAsCode(Byte* data, UInt32 size, SByte* fileName)` | **planned** |
| `LoadFileText` | есть | **только `SByte*`**: `SByte* LoadFileText(SByte* fileName)` (в старой карточке ошибочно считался отсутствующим) | **planned** |
| `UnloadFileText` | есть | **только `SByte*`**: `Void UnloadFileText(SByte* text)` | **internal** |
| `SaveFileText` | есть | **только `SByte*`**: `CBool SaveFileText(SByte* fileName, SByte* text)` | **planned** |

### Каталоги и свойства файлов

```c
int GetFileLength(const char *fileName);                      // Get file length in bytes (NOTE: GetFileSize() conflicts with windows.h)
long GetFileModTime(const char *fileName);                    // Get file modification time (last write time)
const char *GetPrevDirectoryPath(const char *dirPath);        // Get previous directory path for a given path (uses static string)
bool ChangeDirectory(const char *dirPath);                    // Change working directory, return true on success
bool IsPathFile(const char *path);                            // Check if a given path is a file or a directory
FilePathList LoadDirectoryFiles(const char *dirPath);         // Load directory filepaths, files and directories, no subdirs scan
FilePathList LoadDirectoryFilesEx(const char *basePath, const char *filter, bool scanSubdirs); // Load directory filepaths with extension filtering and subdir scan; some filters available: "*.*", "FILES*", "DIRS*"
void UnloadDirectoryFiles(FilePathList files);                // Unload filepaths
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `GetFileLength` | есть | **только `SByte*`**: `Int32 GetFileLength(SByte*)` | **planned** |
| `GetFileModTime` | есть | `Int64 GetFileModTime(SByte*)` и `Int64 GetFileModTime(string)` | **planned** |
| `GetPrevDirectoryPath` | есть | **только `SByte*`**: `SByte* GetPrevDirectoryPath(SByte*)` | **planned** |
| `ChangeDirectory` | есть | **только `SByte*`**: `CBool ChangeDirectory(SByte*)` | **planned** |
| `IsPathFile` | есть | **только `SByte*`**: `CBool IsPathFile(SByte*)` | **planned** |
| `LoadDirectoryFiles` | есть | `FilePathList LoadDirectoryFiles(SByte* dirPath, Int32* count)` (отличие от C API: дополнительный `int* count`) | **planned** |
| `LoadDirectoryFilesEx` | есть | `FilePathList LoadDirectoryFilesEx(SByte* basePath, SByte* filter, CBool scanSubdirs)` | **planned** |
| `UnloadDirectoryFiles` | есть | `Void UnloadDirectoryFiles(FilePathList files)` | **internal** |
| `MakeDirectory`, `IsFileNameValid`, `GetDirectoryFileCount`, `GetDirectoryFileCountEx` | нет | — | **out-of-scope**: отсутствуют в биндинге 6.0.0 (часть есть в нативной raylib 5.5) |

### Сжатие данных

```c
unsigned char *CompressData(const unsigned char *data, int dataSize, int *compDataSize);        // Compress data (DEFLATE algorithm), memory must be MemFree()
unsigned char *DecompressData(const unsigned char *compData, int compDataSize, int *dataSize);  // Decompress data (DEFLATE algorithm), memory must be MemFree()
```

| Метод C API | В raylib-cs 6.0.0 | C#-особенность | Статус |
|---|---|---|---|
| `CompressData` | есть | `Byte* CompressData(Byte* data, Int32 dataSize, Int32* compDataSize)` | **planned** |
| `DecompressData` | есть | `Byte* DecompressData(Byte* compData, Int32 compDataSize, Int32* dataSize)` | **planned** |

### Отсутствующие файловые/hash-функции

```c
int FileRename(const char *fileName, const char *fileRename);
int FileRemove(const char *fileName);
int FileCopy(const char *srcPath, const char *dstPath);
int FileMove(const char *srcPath, const char *dstPath);
int FileTextReplace(const char *fileName, const char *search, const char *replacement);
int FileTextFindIndex(const char *fileName, const char *search);
unsigned int ComputeCRC32(unsigned char *data, int dataSize);
unsigned int *ComputeMD5(unsigned char *data, int dataSize);
unsigned int *ComputeSHA1(unsigned char *data, int dataSize);
unsigned int *ComputeSHA256(unsigned char *data, int dataSize);
```

| Метод C API | В raylib-cs 6.0.0 | В нативной raylib 5.5 | Статус |
|---|---|---|---|
| `FileRename`, `FileRemove`, `FileCopy`, `FileMove`, `FileTextReplace`, `FileTextFindIndex` | нет | нет | **out-of-scope** |
| `GetDirectoryFileCount`, `GetDirectoryFileCountEx` | нет | нет | **out-of-scope** |
| `ComputeSHA256` | нет | нет | **out-of-scope** |
| `ComputeCRC32`, `ComputeMD5`, `ComputeSHA1` | нет | есть | **out-of-scope** до отдельного решения (`DllImport` или обновление зависимости) |
| `MakeDirectory`, `IsFileNameValid` | нет | есть | **out-of-scope** до отдельного решения |
| `FileExists`, `DirectoryExists`, `IsFileExtension`, `GetFileExtension`, `GetFileName`, `GetFileNameWithoutExt`, `GetDirectoryPath`, `GetWorkingDirectory`, `GetApplicationDirectory`, `EncodeDataBase64`, `DecodeDataBase64`, `SetTraceLogLevel`, `TraceLog`, `IsFileDropped`, `GetDroppedFiles` | есть | есть | **012** (не дублировать) |

### Колбэки и ручная нативная память (анализ, вне объёма)

```c
void SetLoadFileDataCallback(LoadFileDataCallback callback);
void SetSaveFileDataCallback(SaveFileDataCallback callback);
void SetLoadFileTextCallback(LoadFileTextCallback callback);
void SetSaveFileTextCallback(SaveFileTextCallback callback);
void SetTraceLogCallback(TraceLogCallback callback);
void *MemAlloc(unsigned int size);
void *MemRealloc(void *ptr, unsigned int size);
void MemFree(void *ptr);
```

| Метод C API | В raylib-cs 6.0.0 | Решение |
|---|---|---|
| `SetLoadFileDataCallback` | есть (`Byte*(SByte*, UInt32*)` делегат) | **out-of-scope** (по потребности; нужен ABI-контракт) |
| `SetSaveFileDataCallback` | есть (`CBool(SByte*, Void*, UInt32)` делегат) | **out-of-scope** |
| `SetLoadFileTextCallback` | есть (`SByte*(SByte*)` делегат) | **out-of-scope** |
| `SetSaveFileTextCallback` | есть (`CBool(SByte*, SByte*)` делегат) | **out-of-scope** |
| `SetTraceLogCallback` | есть (`Void(Int32, SByte*, SByte*)` делегат) | **out-of-scope**; базовое логирование — `SetTraceLogLevel`/`TraceLog` из 012 |
| `MemAlloc`, `MemRealloc`, `MemFree` | есть | **out-of-scope** как публичные методы: `MemFree` используется только внутри обёрток; возвращать/принимать `void*` в OneScript запрещено |

**Почему отложено**: делегат должен быть закреплён (GC-root) на всё время регистрации в нативной библиотеке; вызовы происходят из нативного кода (поток исполнения и реентерабельность не гарантированы); буферы, передаваемые в callback и возвращаемые из него, имеют нативное владение и время жизни, а OneScript не имеет безопасного типа для сырого указателя. Для каждого колбэка потребуется отдельный контракт владения, тест на отсутствие сборки мусора делегата и проверка поведения при ошибках. Базовый сценарий логирования покрывается `SetTraceLogLevel`/`TraceLog` (012) без callback. При появлении конкретного сценария — отдельная спецификация.

## Контракт OneScript

### Общие правила

- Планируемые методы объявляются в `src/raylibos/Raylibos.cs` через `[ContextMethod("РусскоеИмя", "EnglishName")]`; **English alias** совпадает с именем raylib-cs.
- **Русское имя** выбирается при реализации и проверяется на занятость; ниже — кандидаты-предложения.
- Строки путей и текста преобразуются в UTF-8; строки из нативных буферов копируются немедленно (`Marshal.PtrToStringUTF8` / UTF-8 декодирование).
- Бинарные данные — `ДвоичныеДанные` OneScript; они копируются из/в нативную память, сырые указатели не возвращаются и не принимаются.
- Публичные `UnloadFileData`, `UnloadFileText`, `UnloadDirectoryFiles` не создаются; освобождение — в `finally` внутри `Load*`.

### Планируемые методы

| C API / English alias | Предлагаемое русское имя | Аргументы OneScript | Результат | Примечания |
|---|---|---|---|---|
| `LoadFileData` | `ЗагрузитьДанныеФайла` | `fileName: Строка` | `ДвоичныеДанные` | Пустые данные при ошибке; `UnloadFileData` в `finally`; первый небольшой шаг |
| `SaveFileData` | `СохранитьДанныеФайла` | `fileName: Строка`, `data: ДвоичныеДанные` | `Булево` | Путь и данные закрепляются на время вызова; пустые данные передаются с размером 0 |
| `ExportDataAsCode` | `ЭкспортироватьДанныеВКод` | `data: ДвоичныеДанные`, `fileName: Строка` | `Булево` | Пустые данные → `Ложь` без нативного вызова |
| `LoadFileText` | `ЗагрузитьТекстФайла` | `fileName: Строка` | `Строка` | Пустая строка при ошибке; `UnloadFileText` в `finally`; текстовый режим |
| `SaveFileText` | `СохранитьТекстФайла` | `fileName: Строка`, `text: Строка` | `Булево` | UTF-8 без BOM; текстовый режим |
| `LoadDirectoryFiles` | `ЗагрузитьФайлыКаталога` | `dirPath: Строка` | `Массив` строк | Файлы и каталоги, без рекурсии, без `.`/`..`; `UnloadDirectoryFiles` в `finally` |
| `LoadDirectoryFilesEx` | `ЗагрузитьФайлыКаталогаРасширенный` | `basePath: Строка`, `filter: Строка`, `scanSubdirs: Булево` | `Массив` строк | Фильтр `*.*`/`FILES*`/`DIRS*`/расширения; рекурсия ограничена ёмкостью raylib |
| `GetFileLength` | `ДлинаФайла` | `fileName: Строка` | `Число` | Байты; `0` для отсутствующего/пустого файла; ограничение `INT_MAX` |
| `GetFileModTime` | `ВремяИзмененияФайла` | `fileName: Строка` | `Число` | Unix-время (секунды); `0`, если файла нет |
| `GetPrevDirectoryPath` | `РодительскийКаталог` | `dirPath: Строка` | `Строка` | Копия статического буфера; результат определяется raylib |
| `ChangeDirectory` | `СменитьКаталог` | `dirPath: Строка` | `Булево` | Глобально меняет рабочий каталог процесса |
| `IsPathFile` | `ЭтоФайл` | `path: Строка` | `Булево` | `Истина` только для существующего обычного файла |
| `CompressData` | `СжатьДанные` | `data: ДвоичныеДанные` | `ДвоичныеДанные` | DEFLATE; `MemFree` в `finally` |
| `DecompressData` | `РаспаковатьДанные` | `data: ДвоичныеДанные` | `ДвоичныеДанные` | `MemFree` в `finally`; ограничение `MAX_DECOMPRESSION_SIZE`; повреждённые данные не гарантируют результат |

### Владение ресурсами и граничные случаи

- **`LoadFileData`**: `UnloadFileData` вызывается в `finally` только для ненулевого указателя; байты копируются до освобождения. Пустой файл, отсутствующий путь или каталог → пустые `ДвоичныеДанные` (`dataSize = 0`) без исключения. Файлы больше `INT_MAX` не поддерживаются raylib; обёртка ограничение документирует.
- **`SaveFileData`**: данные OneScript закрепляются (pinned) на время вызова; путь — UTF-8 null-terminated. Недоступный путь → `Ложь`. Пустые данные передаются с `bytesToWrite = 0` и валидным указателем; результат определяется raylib (ожидается создание пустого файла).
- **`ExportDataAsCode`**: при пустых данных нативный экспорт не вызывается и возвращается `Ложь` (в raylib 5.5 `data[dataSize - 1]` при нулевом размере небезопасен). Большие данные требуют памяти порядка `6 × размер`; ограничение документируется.
- **`LoadFileText`/`SaveFileText`**: в raylib-cs 6.0.0 только pointer-перегрузки; путь и текст преобразуются в UTF-8. `LoadFileText` возвращает пустую строку при отсутствии/ошибке; `UnloadFileText` вызывается в `finally` для ненулевого указателя. Текстовый режим C может преобразовывать окончания строк; для точного побайтового обмена использовать `LoadFileData`/`SaveFileData`. Кодировка — UTF-8 без BOM; другие кодировки не гарантируются.
- **`LoadDirectoryFiles`/`LoadDirectoryFilesEx`**: `FilePathList` содержит нативные строки; копировать `files.Count` путей через `Marshal.PtrToStringUTF8`, затем `UnloadDirectoryFiles` в `finally`. `count` из binding-перегрузки `LoadDirectoryFiles(SByte*, Int32*)` может использоваться как проверка, но источник истины — `files.Count`. Отсутствующий каталог → пустой `Массив`. `LoadDirectoryFilesEx`: `filter` передаётся как UTF-8; примеры — `*.*`, `FILES*`, `DIRS*`; рекурсивный обход ограничен `MAX_FILEPATH_CAPACITY` raylib. `.` и `..` не включаются. `UnloadDirectoryFiles` не сбрасывает `count` в нативном коде — обёртка не использует список после выгрузки.
- **`GetFileLength`/`GetFileModTime`**: для отсутствующего файла `0`; длина в байтах, время — Unix-секунды; файлы больше `INT_MAX` могут дать неточную длину.
- **`GetPrevDirectoryPath`**: возвращает строку из статического буфера raylib — копировать немедленно; пустой/корневой путь обрабатывается по правилам raylib.
- **`ChangeDirectory`**: глобальный побочный эффект для процесса и всех последующих относительных путей; при ошибке возвращает `Ложь`. Примеры и тесты обязаны восстанавливать исходный каталог; в тесте сохранить каталог штатными средствами OneScript или `GetWorkingDirectory` из 012.
- **`IsPathFile`**: `Истина` только для существующего обычного файла; каталог/отсутствующий путь — `Ложь`.
- **`CompressData`/`DecompressData`**: результат выделяется raylib и освобождается `MemFree` в `finally` после копирования; при нулевом указателе или нулевом размере возвращаются пустые `ДвоичныеДанные`. `DecompressData` в raylib 5.5 выделяет буфер `MAX_DECOMPRESSION_SIZE` МБ и не проверяет целостность DEFLATE-потока: повреждённые данные могут дать неожиданный размер/содержимое; обёртка не бросает исключение и не проверяет контрольную сумму. Пустые входные данные обрабатываются по поведению raylib.
- **Ошибки типов**: неверный тип аргумента даёт исключение OneScript при маршалинге; процесс не должен падать.

### Вне объёма

- Отсутствующие в raylib-cs 6.0.0: `FileRename`, `FileRemove`, `FileCopy`, `FileMove`, `FileTextReplace`, `FileTextFindIndex`, `MakeDirectory`, `IsFileNameValid`, `GetDirectoryFileCount`, `GetDirectoryFileCountEx`, `ComputeCRC32`, `ComputeMD5`, `ComputeSHA1`, `ComputeSHA256`.
- Публичные `UnloadFileData`, `UnloadFileText`, `UnloadDirectoryFiles` (владение внутри обёрток).
- `SetLoadFileDataCallback`, `SetSaveFileDataCallback`, `SetLoadFileTextCallback`, `SetSaveFileTextCallback`, `SetTraceLogCallback`, `MemAlloc`, `MemRealloc`, `MemFree` как публичные методы.
- Методы 012: `FileExists`, `DirectoryExists`, `IsFileExtension`, `GetFileExtension`, `GetFileName`, `GetFileNameWithoutExt`, `GetDirectoryPath`, `GetWorkingDirectory`, `GetApplicationDirectory`, `EncodeDataBase64`, `DecodeDataBase64`, `SetTraceLogLevel`, `TraceLog`, `IsFileDropped`, `GetDroppedFiles`.
- Обновление raylib-cs/нативной raylib, `DllImport`-фолбэки, автоматический CI.

## Проверка контракта

- Наличие/отсутствие в биндинге: `grep -n "LoadFileData\|SaveFileData\|ExportDataAsCode\|LoadFileText\|SaveFileText\|LoadDirectoryFiles\|GetFileLength\|GetFileModTime\|GetPrevDirectoryPath\|ChangeDirectory\|IsPathFile\|CompressData\|DecompressData\|FileRename\|ComputeCRC32\|SetLoadFileDataCallback\|MemAlloc" ~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml` и рефлексия; список отсутствующих подтверждается также `nm` по нативной библиотеке.
- До реализации: `grep` по `src/raylibos/Raylibos.cs` не находит планируемых `ContextMethod` (кроме существующих `IsFileDropped`/`GetDroppedFiles`).
- После реализации: `dotnet build src/raylibos/raylibos.csproj`; `oscript -check`; запуск `src/testFileData.os` (`File data: OK`), `src/testFileWrite.os` (`File write: OK`), `src/testDirectories.os` (`Directories: OK`), `src/testCompression.os` (`Compression: OK`); `grep` подтверждает отсутствие `FileRename`/`Set*Callback`/`MemAlloc` и дублей 012.
