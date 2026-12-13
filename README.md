<p align="center"><img src="docs/frameshift.svg" width="100%" alt="FrameShift"></p>

<h1 align="center">FrameShift 8.1.9 Preview</h1>
<p align="center">Выясните, когда игра подтормаживает, и сравните настройки на своём ПК.</p>
<p align="center"><strong>Windows 10 / 11 x64</strong> · .NET Framework 4.8 · Русский / English · <a href="LICENSE">MIT</a></p>

<p align="center"><a href="https://github.com/zxcgory/FrameShift/releases/download/v8.1.9-preview/FrameShift-Setup.exe"><strong>Скачать установщик</strong></a>　·　<a href="https://github.com/zxcgory/FrameShift/releases/download/v8.1.9-preview/FrameShift-Portable.zip"><strong>Portable ZIP</strong></a>　·　<a href="https://github.com/zxcgory/FrameShift/releases/tag/v8.1.9-preview">Релиз и SHA-256</a>　·　<a href="#english">English</a></p>

<p align="center"><a href="#галерея">Галерея</a> · <a href="#как-проверить-плавность-игры">Быстрый старт</a> · <a href="#обновления-preview">Обновления</a></p>

[Что нового в 8.1.9 Preview](CHANGELOG.md) · Замеры до остановки, сравнение FPS, предпросмотр оверлея, Full Black и контроль служб во время игры.

## Горячие клавиши

В настройках можно изменить или отключить каждое сочетание. Удерживайте Ctrl + Shift и нажмите F4 для отмены замера, F5 для окна программы, F6 для компактного вида, F7 для оверлея, F8 для замера FPS или F9 для записи сессий. Для полноэкранного вывода используйте режим без рамки. Эксклюзивный вывод может скрыть панель.

## Что делает FrameShift

**FrameShift помогает проверить, почему игра дёргается даже при высоком FPS.** Программа показывает, сколько времени занимает каждый кадр, и помогает сравнить одну и ту же игровую сцену с разными настройками Windows.

- **При запуске игры** FrameShift распознаёт поддерживаемую игру и применяет её профиль. Можно выбрать ядра процессора, план питания и приложения, которым разрешено снижать приоритет. Discord и музыку можно оставить без ограничений.
- **Во время игры** оверлей показывает FPS, загрузку и доступные температуры процессора и видеокарты. По горячей клавише можно запустить замер на выбранное время.
- **После выхода** FrameShift возвращает временные настройки. Если запись была включена, в отчёте можно увидеть просадки FPS, число кадров дольше 50 мс и загрузку системы в эти моменты.

Например, если в CS2 короткие зависания портят игру при среднем FPS выше 250, запустите **«Мониторинг → Ядра и A/B»** и повторите одну сцену. Сравните 1% Low и число долгих кадров. Так вы проверите, помогает ли конкретная настройка на вашем ПК, прежде чем сохранить её.

[![Главная FrameShift с графиками CPU, GPU и памяти и профилем Counter-Strike 2](docs/dashboard.png)](docs/dashboard.png)

*Интерфейс 8.0.1 Preview с демонстрационными данными. Нажмите на снимок, чтобы открыть его в полном размере.*

## Как проверить плавность игры

1. **Запустите FrameShift.** Установите программу для текущего пользователя или полностью распакуйте Portable. Перед обновлением закройте старую версию через трей.
2. **Оставьте нужные приложения.** В разделе «Игры → Правила приложений» выберите игру и EXE. Проверьте общую защиту звука и звонков в «Оптимизация → Защита приложений».
3. **Запишите сессию.** В «Настройки → Автоматизация» включите запись и запустите поддерживаемую игру. После выхода откройте «Мониторинг → Сессии».
4. **Сравните результаты.** Повторите одну сцену в «Мониторинг → Ядра и A/B». Смотрите на 1% Low и число кадров дольше 50 мс. Перепроверьте результат перед сохранением профиля.

## Галерея

### Замеры и графики

Задайте длительность теста и горячую клавишу. После игры сравните график времени кадра с нагрузкой на процессор.

<table>
<tr>
<td width="50%" valign="top"><strong>Таймер и горячая клавиша</strong><br><br><a href="docs/fps-test.png"><img src="docs/fps-test.png" width="100%" alt="Таймер и горячая клавиша"></a></td>
<td width="50%" valign="top"><strong>Показатели поверх игры</strong><br><br><a href="docs/overlay.png"><img src="docs/overlay.png" width="100%" alt="Показатели поверх игры"></a></td>
</tr>
<tr>
<td width="50%" valign="top"><strong>FPS и нагрузка за сессию</strong><br><br><a href="docs/sessions.png"><img src="docs/sessions.png" width="100%" alt="FPS и нагрузка за сессию"></a></td>
<td width="50%" valign="top"><strong>Скачки времени кадра</strong><br><br><a href="docs/frame-times.png"><img src="docs/frame-times.png" width="100%" alt="Скачки времени кадра"></a></td>
</tr>
</table>

### Проверка плавности

Повторите одну сцену с разными настройками ядер. Если рывки сохраняются, запишите короткую трассу ETW.

<table>
<tr>
<td width="50%" valign="top"><strong>Подбор ядер и сравнение A/B</strong><br><br><a href="docs/cores.png"><img src="docs/cores.png" width="100%" alt="Подбор ядер и сравнение A/B"></a></td>
<td width="50%" valign="top"><strong>Диагностика задержек и драйверов</strong><br><br><a href="docs/latency.png"><img src="docs/latency.png" width="100%" alt="Диагностика задержек и драйверов"></a></td>
</tr>
</table>

### Фоновые приложения и автоматизация

Общая защита действует во всех играх. Для отдельных приложений можно выбрать своё правило и сохранить его в игровом профиле.

<table>
<tr>
<td width="50%" valign="top"><strong>Правило для Spotify в Counter-Strike 2</strong><br><br><a href="docs/rules.png"><img src="docs/rules.png" width="100%" alt="Правило для Spotify в Counter-Strike 2"></a></td>
<td width="50%" valign="top"><strong>Защита звука, микрофона и чатов</strong><br><br><a href="docs/protection.png"><img src="docs/protection.png" width="100%" alt="Защита звука, микрофона и чатов"></a></td>
</tr>
<tr>
<td width="50%" valign="top"><strong>Автозапуск и запись сессий</strong><br><br><a href="docs/automation.png"><img src="docs/automation.png" width="100%" alt="Автозапуск и запись сессий"></a></td>
<td width="50%" valign="top"><strong>Перенос настроек и обновления</strong><br><br><a href="docs/updates.png"><img src="docs/updates.png" width="100%" alt="Перенос настроек и обновления"></a></td>
</tr>
</table>

## Обновления Preview

Начиная с 8.0.1 откройте **Настройки → Перенос и обновления → Включить обновления Preview**. При запуске FrameShift проверяет GitHub, сверяет подпись описания выпуска со встроенным открытым ключом и проверяет SHA-256 нового установщика. Вы сами запускаете установку после выхода из программы. Для перехода с 8.0 скачайте 8.0.1 вручную.

> [!IMPORTANT]
> Это тестовая версия. Файлы EXE не имеют подписи Windows Authenticode. Подпись RSA относится к манифесту обновлений. Перед первой установкой сравните SHA-256 с файлом SHA256SUMS.txt из релиза. Производительность зависит от игры и оборудования.

### Ограничения и данные

- Поддержка счётчиков зависит от драйвера и DXGI. Для диагностики ETW нужны Windows Performance Toolkit и подтверждение Windows. Долгий вызов драйвера сам по себе не доказывает причину фриза.
- Закрытые приложения не открываются автоматически. Глубокая и максимальная очистка памяти затрагивают всю систему и могут вызвать задержки. Перед изменениями сохраните работу.
- Настройки и журналы остаются в `%LOCALAPPDATA%\GameModeDesktop`. Установленная и переносная версии используют одну папку данных. Проверяйте содержимое отчётов перед публикацией.
- Перед удалением при необходимости верните изменения через «Восстановление» и выйдите из трея. Установленную версию удаляйте через параметры Windows. Для Portable отключите автозапуск и удалите распакованные файлы.

## English

FrameShift is a Windows x64 desktop tool for comparing frame times and managing per-game CPU and background app settings. Install the [Preview release](https://github.com/zxcgory/FrameShift/releases/tag/v8.1.9-preview) or fully extract the portable archive. Check the SHA-256 file before use. Windows binaries are not Authenticode signed.

- **Games → App rules** protects voice calls and music or adjusts eligible background processes. Closing windows requires confirmation.
- **Settings → Automation** enables local recording. **Monitoring → Sessions** shows mean FPS, 1% and 0.1% lows, slow frames and available sensor graphs. The screenshots use demo data.
- **Monitoring → CPU & A/B** compares supported configurations. Loop the same scene and repeat before saving. ETW analysis requires Windows Performance Toolkit.
- **Settings → Transfer & updates** enables optional Preview downloads. The app verifies the RSA-signed manifest and SHA-256 of the installer. Installation remains manual.
- Use Recovery before uninstalling to undo saved Windows changes. Local settings and logs remain in `%LOCALAPPDATA%\GameModeDesktop`.

### Light theme

[![FrameShift in English with the light theme, system graphs and a game profile](docs/dashboard-light.png)](docs/dashboard-light.png)

## Build and release

Run `Build-All.ps1` from an x64 Visual Studio Native Tools terminal with MSVC, Windows SDK and .NET Framework 4.8. The build refreshes the memory helper hash in Engine.cs. Check the changes before committing. Test the installer with `FrameShift-Setup.exe --verify`.

Maintainers sign the exact installer with `Sign-Release.ps1 -Version 8.1.9 -Thumbprint YOUR_RSA_CERT_THUMBPRINT`. The RSA certificate lives in CurrentUser/My. Publish release.txt, release.sig and FrameShift-Setup.exe together under the matching vX.Y.Z-preview tag. Keep the signing key private. Forks must replace the publisher and public key before distributing their own updates.


