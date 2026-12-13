# FrameShift 8.0 Preview

Windows x64 gaming dashboard with per-game profiles, frame-time analysis and reversible background controls. Requires .NET Framework 4.8.

[Download 8.0 Preview](https://github.com/zxcgory/FrameShift/releases/tag/v8.0.0-preview) · [MIT license](LICENSE)

**Скачать для Windows** — [установщик](https://github.com/zxcgory/FrameShift/releases/download/v8.0.0-preview/FrameShift-Setup.exe) или [Portable](https://github.com/zxcgory/FrameShift/releases/download/v8.0.0-preview/FrameShift-Portable.zip). Распакуйте Portable целиком. Предварительная версия без цифровой подписи. Сравните результаты в одной игровой сцене перед сохранением профиля.

**Preview** · Unsigned Windows binaries. Check SHA256SUMS.txt before use. Review profile changes before applying them. Hardware support varies.


## Changes in 8.0

- Games → App rules. Select an executable for each game. Active protections have priority. Closing an app requires confirmation and is not reversible.
- Settings → Automation. Opt in to Windows startup, tray notifications and local recording. Idle sensor polling slows while game detection stays active. Recovery checks process identity and the last applied value. Review any recovery failures in Automation.
- Monitoring → Sessions. Sampled DXGI frame intervals feed mean FPS, slow-frame counts and low FPS statistics. Lows use the mean duration of the slowest 1% and 0.1%, rounded to 0.01 ms. Sessions may omit intervals. Comparisons are not controlled experiments.
- Settings → Transfer & updates. Import trusted .fs8 files only. Local machine paths, service choices, power GUID, startup and update trust remain local. The Recovery command reverts saved Windows values and disables startup. Changes made outside FrameShift and closed apps cannot be restored.
- Per-user Setup adds an uninstaller in Windows Settings. Exit from the tray first. Portable does not register an uninstaller.

## Что изменилось в 8.0

Игры → Правила приложений. Выберите игру и EXE. Защита имеет приоритет. Закрытие требует подтверждения. Настройки → Автоматизация включает автозапуск, локальную запись и уведомления. Мониторинг → Сессии показывает графики и сравнение с прошлой записью той же игры. Показатели Low вычисляются по длительности самых медленных кадров, без подстановки пропусков. Файлы .fs8 переносите только из доверенного источника. Привязанные к устройству параметры не переносятся.

## Signed releases

Optional, off by default. After Build-All.ps1 run Sign-Release.ps1 -Version 8.0.0 -Thumbprint YOUR_RSA_CERT_THUMBPRINT with a private signing certificate in CurrentUser/My. Publish release.txt, release.sig and FrameShift-Setup.exe as assets of the same stable GitHub release. Share the printed public modulus independently through a trusted channel. Never distribute private keys. The opt-in client verifies the manifest signature and installer hash, downloads a newer installer locally and leaves execution to the user. This does not provide Authenticode signing. No publisher is preconfigured.

## Earlier features

Optimization → App protection. Global rules apply to window closing, normal RAM trim, background priority and affinity. Active audio sessions are checked locally without recording audio. Background balancing checks every six seconds. The hold timer starts at the last observed active session. Known anti-cheats, Discord and core processes remain protected. Extended name matching may protect unrelated programs. Personal exclusions use process names, not paths. System-wide memory operations and separately selected services are outside these rules.

Оптимизация → Защита приложений. Общие правила действуют при закрытии окон, обычной очистке ОЗУ, изменении приоритета и доступных ядер фоновых процессов. Содержимое звука не записывается. Проверка при управлении фоном проходит раз в шесть секунд. Задержка считается от последнего обнаружения активного звука. Критические процессы, известные античиты и Discord защищены постоянно. Дополнительная проверка имён может охватить другие программы. Исключения по имени действуют для всех одноимённых процессов. Системные операции с памятью и отдельно выбранные службы не входят в защиту.

Monitoring → CPU & A/B compares eligible CPU masks on a single running game. Loop the same scene. Duration follows FPS settings plus 8 seconds per countdown. Each candidate needs at least 100 frames. The heuristic requires 5% better 1% Low, at most 2% lower average FPS, no worse P99 and no additional frames over 50 ms. Repeat before saving. Unsupported or restricted games may reject changes. Cancel or finish normally to restore affinity.

Optimization → Input latency runs a named WPR GeneralProfile.Light session for 15 seconds with elevation or opens an existing ETL. Requires Windows Performance Toolkit (xperf at the standard x86 Program Files path). Trace data may include process and file activity. Temporary ETLs are removed after processing. Local DPC-*.txt reports are retained in %LOCALAPPDATA%\GameModeDesktop. Peak ranges are xperf histogram bins. The 128 µs filter is a display threshold, not a fault criterion.

Мониторинг → Ядра и A/B. Запустите повторяемую сцену одной игры. Длительность берётся из настроек FPS, перед каждым прогоном 8 секунд отсчёта. Нужны минимум 100 кадров. Критерии рекомендации — рост 1% Low от 5%, снижение среднего FPS до 2%, без ухудшения P99 и роста числа кадров дольше 50 мс. Перепроверьте результат перед сохранением. При штатном завершении или отмене исходная маска возвращается.

Оптимизация → Задержка ввода. Нужен Windows Performance Toolkit. Запись WPR длится 15 секунд и требует повышения прав. Временная системная трасса содержит сведения о процессах и файлах. После анализа сохраняется локальный текстовый отчёт. Пиковое время показано диапазоном. Порог 128 мкс служит для сравнения записей.

PC check includes primary display modes and potential overlay apps. Expert mode exposes DPC/ISR. Session traces include longest frame and optionally one other process name per interval. Process names are local, off by default. Review CSV files before sharing. A/B advice is heuristic and never applies a profile.

Проверка ПК показывает режимы основного экрана и приложения с оверлеями. DPC/ISR доступны в экспертном режиме. Запись имён процессов в CSV выключена по умолчанию. Проверьте CSV перед публикацией. Рекомендации A/B приблизительные, профиль автоматически не применяется.

Local Windows gaming dashboard. Windows 10/11 x64, .NET Framework 4.8. Unsigned preview. Tested on one AMD/NVIDIA laptop. Other hardware is unverified. No game assets or user data are included.

## 6.3 Preview

Home > Check PC reads current-user settings and direct EXE paths under Run and Uninstall on the system drive. No entries are deleted. Optimization > Windows supports existing binary DWORDs for Game Mode, background recording and transparency. Review each change first. Recovery stores one original value per option until restored. External changes are outside this backup. Create system restore points manually.

Главная → Проверить компьютер. Сканирование не меняет реестр. Проверяются прямые пути к EXE на системном диске в Run и Uninstall текущего пользователя. Оптимизация → Windows позволяет менять только существующие параметры с известными значениями. Восстановление хранит одну копию на параметр до отката. Изменения через системные окна в копию не входят. Точки восстановления создаются вручную.

## Earlier features

- До и после. Запусти одну поддерживаемую игру в повторяемой сцене. Длительность одного прогона задаётся в «Замер FPS». Через 8 секунд запускается A с обычным фоном, затем после 8 секунд подготовки B с понижением приоритета подходящих программ. Панель возвращается к настройкам профиля. При отмене уже запущенный замер завершается без сравнения. Отчёт сохраняется в comparison62.txt. Повтори тест несколько раз. Тест не измеряет полную задержку от клика до изображения.
- Запись игры. Только по выбору пользователя, сохраняется между запусками. Данные в trace62-*.csv в папке настроек. Содержат название игры, время, показатели датчиков и DXGI. Удалять вручную после остановки записи. Возможны пропуски на старте и в конце сессии, интервалы событий и датчиков могут различаться. 50 мс — порог анализа, не универсальная мера плавности.
- Устройства. При выборе плана питания он применяется в игровом и максимальном режимах от сети. При штатном завершении возвращается предыдущий план. После сбоя проверь план Windows вручную. Информация о дисках и драйверах зависит от оборудования и прав. Ссылки открывают сайт производителя или параметры Windows. Установка драйверов не выполняется.
- Сеть показывает локальную связь с роутером. Пропущенный ответ не обязательно означает потерю игрового пакета. Для справки и сохранения диагностического текста открой «Помощь». Не публикуй исходные журналы без проверки.
- Оформление. Поменяй тему в настройках. Перетаскивай карточки загрузки CPU, GPU и ОЗУ. Мини-панель включается в разделе оверлея. Поддержка светлой темы и английского языка частичная.
- A/B test temporarily changes eligible background priorities. Repeat the same scene. A running measurement may finish after cancellation. Normal profile behavior resumes when done. Session tracing is opt-in. The local CSV contains game name, timestamps and sampled hardware and frame metrics. Delete trace62-*.csv manually after stopping. Missing samples and event timing differences are possible. Correlation is not proof of cause.
- Hardware lists Windows power plans, SSD health and driver versions as available. An optional plan runs on AC in gaming profiles. Check your Windows plan manually after a crash. Help exports a diagnostic summary locally. No report is sent. Light theme and English support are partial.

## Getting started

1. Close older FrameShift versions, including any tray icon. Run the per-user setup or extract the entire portable ZIP into its own folder. Start FrameShift.exe as a standard user. Keep both helpers beside it.
2. Select your language and controls in Get started. Basic is the initial view. All seven sections remain accessible. Expert adds manual CPU placement where supported. Switching views does not undo previously saved profiles. Some older dialogs and tools are still in Russian.
3. Choose a supported game. Custom EXE shortcuts launch only. FPS test defaults to Ctrl + Shift + F8. Use a borderless window on the primary display for the overlay. If DXGI events are unavailable, frame metrics may be missing. Do not disable anti-cheat or security protections.
4. Input latency reports indicators only. Mouse test counts Windows movement events over five seconds. Interrupt activity is CPU time, not driver latency. MSI registry entries are read only. L3 cache groups are not necessarily CCDs. FPS caps are experimental comparison points. Test the same scene twice per profile.
5. Export your profiles before changing them. Check the mode numbers on import. Expert features can affect performance. Memory cleanup can cause stalls. Review file selections before deletion, which bypasses the Recycle Bin. System-wide memory operations require explicit elevation and use version-dependent Windows calls. Never accept elevation for an untrusted file.
6. Share & updates accepts a public GitHub owner/repository. The check is manual and only displays the latest published release tag. The app does not download updates. No analytics. Network checks send local gateway pings. Opening games may use third-party launchers.

Both versions share %LOCALAPPDATA%\GameModeDesktop. Undo Windows changes in Recovery first, then exit the tray. Uninstall the installed app through Windows Settings. For Portable, disable startup before exiting and remove only the extracted program files. Settings and logs remain.

## Начало работы

Windows 10/11 x64 и .NET Framework 4.8. Это тестовая сборка без цифровой подписи. Совместимость проверялась на одном ноутбуке. Закрой предыдущую версию, в том числе в трее. Установи программу для текущего пользователя или полностью распакуй ZIP. Запускай FrameShift.exe без повышения прав.

- В разделе «Начало работы» выбери язык и уровень. Уровень меняет доступность инструментов, но не отключает ранее сохранённые профили.
- «Задержка ввода» показывает параметры устройств и нагрузку от прерываний. Тест мыши измеряет события движения Windows. Эти показатели не измеряют задержку от клика до изображения. Группы L3 могут отличаться от CCD.
- «Замер FPS» по умолчанию использует Ctrl + Shift + F8. Для оверлея подходит оконный режим без рамки. Показания зависят от драйвера, игры и доступности DXGI. Для собственных EXE доступен только запуск.
- «Обмен и версии» переносит режимы игр и совместимые настройки CPU. Проверка GitHub выполняется только по кнопке после ввода адреса вида владелец/репозиторий. Перед импортом создаётся копия.
- Очистка памяти может вызвать задержки, системные операции требуют отдельного подтверждения UAC. Удаление выбранных временных файлов выполняется без корзины.
- Данные хранятся в %LOCALAPPDATA%\GameModeDesktop. При необходимости верните изменения через «Восстановление», затем выйдите через трей и удалите программу через параметры Windows. У portable отключите автозапуск перед выходом и удалите распакованные файлы. Настройки и история сохраняются.

## Building the source

Use a Visual Studio x64 Native Tools terminal with MSVC, Windows SDK and .NET Framework 4.8. Run Build-All.ps1 in a writable checkout. It rebuilds the native components, refreshes the SHA-256 pin for the memory helper in Engine.cs, compiles the WPF app and creates FrameShift-Setup.exe and FrameShift-Portable.zip. Check changes before committing. Build and sign releases in a trusted environment. Do not include local logs, settings, game artwork or private files. Source license: MIT.


