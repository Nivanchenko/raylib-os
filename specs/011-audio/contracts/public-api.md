# Public API Contract: Звук, музыка и аудиопотоки

**Spec**: [spec.md](../spec.md) | **Plan**: [plan.md](../plan.md)

**Источник истины**: `src/raylibos/Raylibos.cs` (фактически опубликованные методы) и установленный биндинг **raylib-cs 6.0.0** (нативная raylib 5.5). Сигнатуры проверены по `~/.nuget/packages/raylib-cs/6.0.0/lib/net6.0/Raylib-cs.xml`, таблице методов `Raylib-cs.dll` (monodis), экспортам `dependency/MacOS/libraylib.dylib`, `dependency/Linux/libraylib.so.5.5.0` и коду raylib 5.5 (`raudio.c`); окончательная проверка — `dotnet build src/raylibos/raylibos.csproj` и запуск с аудиоустройством.

**Состояние на 2026-12-17**: `Partially Implemented` — реализованы аудиоустройство и базовый `Sound` (`InitAudioDevice`, `IsAudioDeviceReady`, `CloseAudioDevice`, `LoadSound`, `IsSoundReady`, `PlaySound`, `UnloadSound`), а также fallback `IsSoundReady` → `IsSoundValid`. Открыты общая громкость, управление `Sound`, `Music`, `Wave`, `AudioStream` и callback/processor API.

## C-сигнатуры (из старой карточки)

Сигнатуры сохранены дословно из исходного описания направления. Отличия raylib-cs 6.0.0 и нативной raylib 5.5 отмечены комментариями.

### Устройство

```c
void InitAudioDevice(void);
void CloseAudioDevice(void);
bool IsAudioDeviceReady(void);
void SetMasterVolume(float volume);
float GetMasterVolume(void);
```

### Sound (короткие эффекты)

```c
Sound LoadSound(const char *fileName);
bool IsSoundReady(Sound sound); // имя метода raylib-cs 6.0.0; нативная raylib 5.5 экспортирует IsSoundValid
void UnloadSound(Sound sound);
void PlaySound(Sound sound);
void StopSound(Sound sound);
void PauseSound(Sound sound);
void ResumeSound(Sound sound);
bool IsSoundPlaying(Sound sound);
void SetSoundVolume(Sound sound, float volume);
void SetSoundPitch(Sound sound, float pitch);
void SetSoundPan(Sound sound, float pan);
```

### Music (потоковая музыка)

```c
Music LoadMusicStream(const char *fileName);
bool IsMusicReady(Music music); // имя метода raylib-cs 6.0.0; нативная raylib 5.5 экспортирует IsMusicValid
void UnloadMusicStream(Music music);
void PlayMusicStream(Music music);
bool IsMusicStreamPlaying(Music music);
void UpdateMusicStream(Music music); // обязательно вызывать каждый кадр игрового цикла
void StopMusicStream(Music music);
void PauseMusicStream(Music music);
void ResumeMusicStream(Music music);
void SetMusicVolume(Music music, float volume);
float GetMusicTimeLength(Music music);
float GetMusicTimePlayed(Music music);
```

### AudioStream (низкоуровневый PCM-поток)

```c
AudioStream LoadAudioStream(unsigned int sampleRate, unsigned int sampleSize, unsigned int channels);
void UnloadAudioStream(AudioStream stream);
void PlayAudioStream(AudioStream stream);
bool IsAudioStreamPlaying(AudioStream stream);
void StopAudioStream(AudioStream stream);
```

### Wave (низкоуровневая работа с сэмплами)

```c
Wave LoadWave(const char *fileName);
Sound LoadSoundFromWave(Wave wave);
void UnloadWave(Wave wave);
```

## Дополнительные методы, перечисленные в старой карточке

В карточке они названы, но C-сигнатуры не приводились; ниже — наличие по raylib-cs 6.0.0 и статус.

| Метод | Наличие в raylib-cs 6.0.0 | Статус в спецификации |
|---|---|---|
| `LoadSoundAlias`, `UnloadSoundAlias` | есть (`Sound LoadSoundAlias(Sound source);`, `void UnloadSoundAlias(Sound alias);`) | планируются (US3) |
| `UpdateSound` | есть (`void UpdateSound(Sound sound, void* data, int sampleCount);`) | вне объёма: нужен контракт PCM-буфера |
| `SeekMusicStream`, `SetMusicPitch`, `SetMusicPan` | есть (`void SeekMusicStream(Music, float);`, `void SetMusicPitch(Music, float);`, `void SetMusicPan(Music, float);`) | планируются (US2) |
| `LoadMusicStreamFromMemory` | есть (`Music LoadMusicStreamFromMemory(...)`; string + `byte[]`) | вне объёма: нужен контракт двоичных данных |
| `UpdateAudioStream` | есть (`void UpdateAudioStream(AudioStream stream, void* data, int frameCount);`) | планируется (US3), `float32`-массив |
| `IsAudioStreamProcessed` | есть | планируется (US3) |
| `PauseAudioStream`, `ResumeAudioStream` | есть | планируются (US3) |
| `SetAudioStreamVolume`, `SetAudioStreamPitch`, `SetAudioStreamPan` | есть | планируются (US3) |
| `SetAudioStreamBufferSizeDefault` | есть (`void SetAudioStreamBufferSizeDefault(int size);`) | планируется (US3) |
| `SetAudioStreamCallback` | есть (неуправляемый указатель функции) | требует контракта (US3, исследование T022) |
| `AttachAudioStreamProcessor`, `DetachAudioStreamProcessor` | есть (неуправляемые указатели функций) | требует контракта (US3, T022) |
| `AttachAudioMixedProcessor`, `DetachAudioMixedProcessor` | есть (неуправляемые указатели функций) | требует контракта (US3, T022) |
| `LoadWaveFromMemory`, `ExportWave`, `ExportWaveAsCode`, `WaveCopy`, `WaveCrop`, `WaveFormat`, `LoadWaveSamples`, `UnloadWaveSamples` | все есть в биндинге 6.0.0 | вне объёма (расширенный `Wave`) |
| `IsWaveValid` | **отсутствует в raylib-cs 6.0.0**; имя проверки в биндинге — `IsWaveReady`, нативная raylib 5.5 экспортирует `IsWaveValid` | публичный alias не вводится; `IsWaveReady` с fallback |

## Контракт OneScript: реализованные методы

Пары взяты дословно из `[ContextMethod("РусскоеИмя", "EnglishName")]` в `src/raylibos/Raylibos.cs`. Имена и поведение не меняются; новые методы не должны их дублировать.

| C-функция (English alias) | Русское имя | Строка `Raylibos.cs` | Аргументы → результат | Примечание |
|---|---|---|---|---|
| `InitAudioDevice` | `ИнициализироватьЗвук` | 1573–1577 | `()` → `void` | до загрузки звуков |
| `IsAudioDeviceReady` | `ЗвуковоеУстройствоГотово` | 1579–1583 | `()` → `Булево` | проверка доступности |
| `CloseAudioDevice` | `ЗакрытьЗвуковоеУстройство` | 1585–1589 | `()` → `void` | после выгрузки всех ресурсов |
| `LoadSound` | `ЗагрузитьЗвук` | 1591–1595 | `(string fileName)` → `Sound` | после инициализации устройства; принимает `string`-перегрузку биндинга |
| `IsSoundReady` | `ЗвукГотов` | 1597–1613 | `(Sound sound)` → `Булево` | fallback: `IsSoundReady` → нативный `IsSoundValid` (`_useNewSoundName`, `IsSoundValidNative`) |
| `PlaySound` | `ВоспроизвестиЗвук` | 1615–1619 | `(Sound sound)` → `void` | |
| `UnloadSound` | `ВыгрузитьЗвук` | 1621–1625 | `(Sound sound)` → `void` | ровно один раз, до закрытия устройства |

## Контракт OneScript: планируемые методы

Русское имя для планируемых методов **выбирается при реализации** по действующим правилам и не должно совпадать с занятыми; английский alias фиксирован и равен имени raylib-cs 6.0.0. Кандидаты из старой карточки: `ЗагрузитьМузыку`, `ВоспроизвестиМузыку`, `ОбновитьПотокМузыки`. Уже занятые имена перечислены выше и не переименовываются.

### Устройство

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `SetMasterVolume` | планируется | выбирается при реализации | `(float volume)` → `void`; обычно 0..1 |
| `GetMasterVolume` | планируется | выбирается при реализации | `()` → число |

### Sound: управление и алиасы

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `StopSound` | планируется | выбирается при реализации | `(Sound sound)` → `void` |
| `PauseSound` | планируется | выбирается при реализации | `(Sound sound)` → `void` |
| `ResumeSound` | планируется | выбирается при реализации | `(Sound sound)` → `void` |
| `IsSoundPlaying` | планируется | выбирается при реализации | `(Sound sound)` → `Булево` |
| `SetSoundVolume` | планируется | выбирается при реализации | `(Sound sound, float volume)` → `void` |
| `SetSoundPitch` | планируется | выбирается при реализации | `(Sound sound, float pitch)` → `void`; 1.0 — базовый |
| `SetSoundPan` | планируется | выбирается при реализации | `(Sound sound, float pan)` → `void`; −1..1 |
| `LoadSoundAlias` | планируется | выбирается при реализации | `(Sound source)` → `Sound`; разделяет сэмплы с источником |
| `UnloadSoundAlias` | планируется | выбирается при реализации | `(Sound alias)` → `void`; до `UnloadSound` источника |

### Music

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `LoadMusicStream` | планируется | выбирается при реализации | `(string fileName)` → `Music`; `string`-перегрузка биндинга |
| `IsMusicReady` | планируется | выбирается при реализации | `(Music music)` → `Булево`; fallback на `IsMusicValid` |
| `UnloadMusicStream` | планируется | выбирается при реализации | `(Music music)` → `void`; до закрытия устройства |
| `PlayMusicStream` | планируется | выбирается при реализации | `(Music music)` → `void` |
| `IsMusicStreamPlaying` | планируется | выбирается при реализации | `(Music music)` → `Булево` |
| `UpdateMusicStream` | планируется | выбирается при реализации; кандидат — `ОбновитьПотокМузыки` | `(Music music)` → `void`; **обязателен в каждом кадре** |
| `StopMusicStream` | планируется | выбирается при реализации | `(Music music)` → `void` |
| `PauseMusicStream` | планируется | выбирается при реализации | `(Music music)` → `void` |
| `ResumeMusicStream` | планируется | выбирается при реализации | `(Music music)` → `void` |
| `SetMusicVolume` | планируется | выбирается при реализации | `(Music music, float volume)` → `void` |
| `GetMusicTimeLength` | планируется | выбирается при реализации | `(Music music)` → число (секунды) |
| `GetMusicTimePlayed` | планируется | выбирается при реализации | `(Music music)` → число (секунды) |
| `SeekMusicStream` | планируется | выбирается при реализации | `(Music music, float position)` → `void`; позиция в секундах |
| `SetMusicPitch` | планируется | выбирается при реализации | `(Music music, float pitch)` → `void` |
| `SetMusicPan` | планируется | выбирается при реализации | `(Music music, float pan)` → `void` |

### Wave

| C-функция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `LoadWave` | планируется | выбирается при реализации | `(string fileName)` → `Wave`; `string`-перегрузка биндинга |
| `IsWaveReady` | планируется | выбирается при реализации | `(Wave wave)` → `Булево`; fallback на `IsWaveValid` |
| `LoadSoundFromWave` | планируется | выбирается при реализации | `(Wave wave)` → `Sound`; данные копируются, `Wave` остаётся у вызывающего |
| `UnloadWave` | планируется | выбирается при реализации | `(Wave wave)` → `void`; отдельно от `Sound` |

### AudioStream

| C-функция / операция (English alias) | Статус | Русское имя | Аргументы → результат |
|---|---|---|---|
| `LoadAudioStream` | планируется | выбирается при реализации | `(int sampleRate, int sampleSize, int channels)` → `AudioStream`; целые → `uint` |
| `IsAudioStreamReady` | планируется | выбирается при реализации | `(AudioStream stream)` → `Булево`; fallback на `IsAudioStreamValid` |
| `UnloadAudioStream` | планируется | выбирается при реализации | `(AudioStream stream)` → `void`; до закрытия устройства |
| `PlayAudioStream` | планируется | выбирается при реализации | `(AudioStream stream)` → `void` |
| `StopAudioStream` | планируется | выбирается при реализации | `(AudioStream stream)` → `void` |
| `PauseAudioStream` | планируется | выбирается при реализации | `(AudioStream stream)` → `void` |
| `ResumeAudioStream` | планируется | выбирается при реализации | `(AudioStream stream)` → `void` |
| `IsAudioStreamPlaying` | планируется | выбирается при реализации | `(AudioStream stream)` → `Булево` |
| `IsAudioStreamProcessed` | планируется | выбирается при реализации | `(AudioStream stream)` → `Булево`; готовность суббуфера |
| `UpdateAudioStream` | планируется | выбирается при реализации | `(AudioStream stream, Массив чисел samples)` → `void`; `float32`-сэмплы (`sampleSize = 32`), кадры = длина массива / channels; данные копируются |
| `SetAudioStreamVolume` | планируется | выбирается при реализации | `(AudioStream stream, float volume)` → `void` |
| `SetAudioStreamPitch` | планируется | выбирается при реализации | `(AudioStream stream, float pitch)` → `void` |
| `SetAudioStreamPan` | планируется | выбирается при реализации | `(AudioStream stream, float pan)` → `void` |
| `SetAudioStreamBufferSizeDefault` | планируется | выбирается при реализации | `(int size)` → `void`; влияет на потоки, созданные после вызова |

### Callback / processor API (контракт не зафиксирован)

Методы присутствуют в raylib-cs 6.0.0, но принимают неуправляемые указатели функций (`delegate* unmanaged[Cdecl]<void*, uint, void>`): `SetAudioStreamCallback`, `AttachAudioStreamProcessor`, `DetachAudioStreamProcessor`, `AttachAudioMixedProcessor`, `DetachAudioMixedProcessor`. OneScript не передаёт такие указатели, а возврат/приём сырых адресов запрещён. Контракт (T022) выбирается между:

- ограниченным набором встроенных C#-обработчиков с параметрами (OneScript задаёт режим/параметры, тело обработчика — в C#); или
- отказом от публичного API до появления реального сценария.

В любом варианте: делегат статический/закреплённый на всё время подключения, исполняется в аудиопотоке, не вызывает OneScript и не обращается к освобождённым данным; отключение — до выгрузки потока/устройства. До фиксации контракта методы не публикуются и в задачах реализации не отмечаются выполненными.

## Преобразования аргументов и результата

- `Sound` уже принимается через `IValueToSound` (`COMWrapperContext.MarshalIValue`). Для `Music`, `AudioStream`, `Wave` добавляются `IValueToMusic`, `IValueToAudioStream`, `IValueToWave`; результаты `Load*` возвращаются через `COMWrapperContext.Create`.
- Строковые пути (`fileName`) передаются как `string`; биндинг имеет `string`-перегрузки `LoadSound`, `LoadMusicStream`, `LoadWave` (и `LoadWaveFromMemory` вне объёма).
- Дробные аргументы (`volume`, `pitch`, `pan`, `position`) принимаются как `IValue` и приводятся `IValueToFloat`; целые (`sampleRate`, `sampleSize`, `channels`, `size`) — `int`; для `LoadAudioStream` приводятся к `uint`.
- `GetMasterVolume`, `GetMusicTimeLength`, `GetMusicTimePlayed` возвращают число (`float` → decimal/число OneScript).
- `UpdateAudioStream`: входной `Массив` чисел читается по одному значению на сэмпл, преобразуется в `float32`-буфер; `frameCount = длина массива / channels`; данные копируются во внутренний буфер raylib (`memcpy` в обработанный суббуфер). Для `sampleSize ≠ 32` формат не совпадает — такие потоки вне минимального объёма.
- `IsSoundReady`, `IsWaveReady`, `IsMusicReady`, `IsAudioStreamReady`: при `EntryPointNotFoundException` выполняется вызов нативного `DllImport` с именем `IsSoundValid`/`IsWaveValid`/`IsMusicValid`/`IsAudioStreamValid`; результат `byte != 0` → `Булево`.
- Callback/processor: никакие указатели и делегаты OneScript в публичный контракт не попадают; форма зависит от решения T022.

## Владение ресурсами

- **Устройство**: `InitAudioDevice` до загрузки ресурсов; `CloseAudioDevice` после выгрузки всех `Sound`/`Music`/`AudioStream`/`Wave` и отключения callback/processor. Закрытие устройства при живых ресурсах не поддерживается.
- **`Sound`**: `LoadSound` создаёт буфер; `UnloadSound` освобождает его ровно один раз. `LoadSoundFromWave` создаёт собственный буфер и не забирает `Wave`: волна выгружается отдельно (`UnloadWave`) после создания звука.
- **Алиасы `Sound`**: `LoadSoundAlias` разделяет сэмпловые данные с источником; `UnloadSoundAlias` освобождает только обёртку алиаса; общие данные освобождает `UnloadSound` источника. Порядок: сначала все алиасы (`UnloadSoundAlias`), затем источник (`UnloadSound`); использовать алиас после выгрузки источника нельзя.
- **`Music`**: `LoadMusicStream` владеет потоком/декодером; `UnloadMusicStream` освобождает его ровно один раз. Без `UpdateMusicStream` в кадре поток не проигрывается. `UnloadMusicStream` до `CloseAudioDevice`.
- **`Wave`**: `LoadWave` выделяет сэмпловые данные; `UnloadWave` освобождает их ровно один раз; `Wave` не является владельцем `Sound` и наоборот.
- **`AudioStream`**: `LoadAudioStream` создаёт поток и буферы; `UnloadAudioStream` освобождает их ровно один раз. `UpdateAudioStream` копирует входные сэмплы и не удерживает массив OneScript; вызывающий может изменить/освободить его после возврата.
- **Callback/processor**: `SetAudioStreamCallback`/`Attach*` не забирают владение потоком; цепочка процессоров создаётся/освобождается raylib при `Attach*`/`Detach*`. Все обработчики отключаются до `UnloadAudioStream`/`CloseAudioDevice`; делегаты живут всё время подключения.
- **Ошибки загрузки**: `LoadSound`/`LoadMusicStream`/`LoadWave` могут вернуть неготовый ресурс; `Is*Ready` даёт `Ложь`. Выгружается только реально созданный/готовый ресурс; двойная выгрузка не допускается.

## Граничные случаи

- **Нативные имена проверок**: на raylib 5.5 `IsWaveReady`/`IsMusicReady`/`IsAudioStreamReady` без fallback дают `EntryPointNotFoundException`; `IsSoundReady` уже имеет fallback. Проверять запуском.
- **Отсутствующий/неподдерживаемый файл**: ресурс не готов, исключение не бросается; `Is*Ready` = `Ложь`; повторная загрузка после ошибки не должна освобождать чужой ресурс.
- **Устройство недоступно**: `IsAudioDeviceReady` = `Ложь`; примеры завершаются с понятной ошибкой, освобождая созданное.
- **`UpdateMusicStream` не вызван**: музыка не проигрывается/заикается; это ошибка использования, документируется.
- **`LoadSoundFromWave`**: `Wave` и `Sound` независимы; выгрузка волны до `LoadSoundFromWave` недопустима; после создания звука волну можно выгрузить, звук продолжает владеть своей копией.
- **Алиас**: `UnloadSound` источника до `UnloadSoundAlias` или использование алиаса после выгрузки источника — use-after-free; запрещено. `UnloadSoundAlias` не освобождает общие данные.
- **`UpdateAudioStream`**: при `IsAudioStreamProcessed = Ложь` или слишком большом числе кадров raylib не копирует данные (предупреждение в лог); обёртка не бросает исключение. Нулевой/пустой массив и отрицательные значения не валидируются.
- **`sampleSize ≠ 32`** для `UpdateAudioStream` в минимальном объёме: массив чисел трактуется как `float32`; для 8/16-битного PCM нужен двоичный контракт (вне объёма).
- **`SetAudioStreamBufferSizeDefault`** влияет только на потоки, созданные после вызова.
- **Колбэк/процессор**: собран GC, вызван из OneScript, обратился к освобождённым данным или не отключён до выгрузки — аварийный сценарий; контракт должен исключать такие сценарии.
- **Диапазоны параметров** (громкость 0..1, тон 1.0 — базовый, панорама −1..1, позиция перемотки в секундах): обёртка не валидирует; ответственность на вызывающем.
- **Короткий WAV**: `GetMusicTimeLength`/`GetMusicTimePlayed` для `resources/test_tone.wav` могут быть очень малы; тест проверяет положительность/рост, а не конкретные секунды.
- **Окно**: аудиоустройство можно использовать без окна, но примеры запускают окно и закрывают его после выгрузки звука; вызовы аудио до `InitAudioDevice` не поддерживаются.

## Вне объёма

- `LoadMusicStreamFromMemory`, `LoadWaveFromMemory` — нужен контракт двоичных данных в OneScript (смежно с [017-low-level-io-callbacks](../../017-low-level-io-callbacks/spec.md)).
- Расширенный `Wave`: `ExportWave`, `ExportWaveAsCode`, `WaveCopy`, `WaveCrop`, `WaveFormat`, `LoadWaveSamples`, `UnloadWaveSamples` (в биндинге есть, но не входят в минимальный объём).
- `UpdateSound` — обновление PCM-буфера `Sound`; нужен двоичный/сэмпловый контракт.
- Публичный alias `IsWaveValid` (в биндинге отсутствует; `IsWaveReady` + fallback), а также публичные `IsMusicValid`/`IsAudioStreamValid`.
- Публичный callback/processor API до фиксации контракта T022; `SetTraceLogCallback` — [017](../../017-low-level-io-callbacks/spec.md).
- Обновление raylib-cs/нативной raylib, изменение `dependency/` и `.csproj`, сторонние аудиоассеты без явной лицензии.

## Связанные документы

- [spec.md](../spec.md) — пользовательские сценарии, требования и критерии успеха.
- [plan.md](../plan.md) — технические решения, текущее состояние, проверки.
- [README.md](../../../README.md) — пользовательская документация.
- [manual-checklist.md](../../manual-checklist.md) — ручная приёмка (A1 и новые сценарии).
- [010-meshes-materials-animations](../../010-meshes-materials-animations/spec.md), [017-low-level-io-callbacks](../../017-low-level-io-callbacks/spec.md) — смежные направления.
