<p align="center"><img src="docs/frameshift.svg" width="100%" alt="FrameShift"></p>

<h1 align="center">FrameShift 8.0.1 Preview</h1>
<p align="center">Игровые профили, анализ плавности и управление фоновыми приложениями для Windows.</p>
<p align="center"><strong>Windows 10 / 11 x64</strong> · .NET Framework 4.8 · Русский / English · <a href="LICENSE">MIT</a></p>

<p align="center"><a href="https://github.com/zxcgory/FrameShift/releases/download/v8.0.1-preview/FrameShift-Setup.exe"><strong>Скачать установщик</strong></a>　·　<a href="https://github.com/zxcgory/FrameShift/releases/download/v8.0.1-preview/FrameShift-Portable.zip"><strong>Portable ZIP</strong></a>　·　<a href="https://github.com/zxcgory/FrameShift/releases/tag/v8.0.1-preview">Релиз и SHA-256</a>　·　<a href="#english">English</a></p>

## Как проверить плавность игры

1. **Запустите FrameShift.** Установите программу для текущего пользователя или полностью распакуйте Portable. Перед обновлением закройте старую версию через трей.
2. **Оставьте нужные приложения.** В разделе «Игры → Правила приложений» выберите игру и EXE. Проверьте общую защиту звука и звонков в «Оптимизация → Защита приложений».
3. **Запишите сессию.** В «Настройки → Автоматизация» включите запись и запустите поддерживаемую игру. После выхода откройте «Мониторинг → Сессии».
4. **Сравните результаты.** Повторите одну сцену в «Мониторинг → Ядра и A/B». Смотрите на 1% Low и число кадров дольше 50 мс. Перепроверьте результат перед сохранением профиля.

![Отчёт по сессии с графиками FPS и загрузки процессора на тестовых данных](docs/sessions.png)

| Задача | Где искать |
| --- | --- |
| Сохранить музыку и голосовой чат | Оптимизация → Защита приложений |
| Сравнить разные варианты ядер | Мониторинг → Ядра и A/B |
| Проверить драйверы через ETW | Оптимизация → Задержка ввода |
| Вернуть сохранённые значения Windows | Восстановление → Откат изменений |
| Перенести профили на другой ПК | Настройки → Перенос и обновления |

<details>
<summary><strong>Правила для приложений · скриншот</strong></summary>

![Правила фоновых приложений для отдельной игры](docs/rules.png)

</details>

## Обновления Preview

Начиная с 8.0.1 откройте **Настройки → Перенос и обновления → Включить обновления Preview**. При запуске FrameShift проверяет GitHub, сверяет подпись описания выпуска со встроенным открытым ключом и проверяет SHA-256 нового установщика. Вы сами запускаете установку после выхода из программы. Для перехода с 8.0 скачайте 8.0.1 вручную.

<details>
<summary><strong>Где включить обновления · скриншот</strong></summary>

![Экран переноса настроек и официального канала обновлений](docs/updates.png)

</details>

> [!IMPORTANT]
> Это тестовая версия. Файлы EXE не имеют подписи Windows Authenticode. Подпись RSA относится к манифесту обновлений. Перед первой установкой сравните SHA-256 с файлом SHA256SUMS.txt из релиза. Производительность зависит от игры и оборудования.

### Ограничения и данные

- Поддержка счётчиков зависит от драйвера и DXGI. Для диагностики ETW нужны Windows Performance Toolkit и подтверждение Windows. Долгий вызов драйвера сам по себе не доказывает причину фриза.
- Закрытые приложения не открываются автоматически. Глубокая и максимальная очистка памяти затрагивают всю систему и могут вызвать задержки. Перед изменениями сохраните работу.
- Настройки и журналы остаются в `%LOCALAPPDATA%\GameModeDesktop`. Установленная и переносная версии используют одну папку данных. Проверяйте содержимое отчётов перед публикацией.
- Перед удалением при необходимости верните изменения через «Восстановление» и выйдите из трея. Установленную версию удаляйте через параметры Windows. Для Portable отключите автозапуск и удалите распакованные файлы.

## English

FrameShift is a Windows x64 desktop tool for comparing frame times and managing per-game CPU and background app settings. Install the [Preview release](https://github.com/zxcgory/FrameShift/releases/tag/v8.0.1-preview) or fully extract the portable archive. Check the SHA-256 file before use. Windows binaries are not Authenticode signed.

- **Games → App rules** protects voice calls and music or adjusts eligible background processes. Closing windows requires confirmation.
- **Settings → Automation** enables local recording. **Monitoring → Sessions** shows mean FPS, 1% and 0.1% lows, slow frames and available sensor graphs. The screenshot above uses synthetic data.
- **Monitoring → CPU & A/B** compares supported configurations. Loop the same scene and repeat before saving. ETW analysis requires Windows Performance Toolkit.
- **Settings → Transfer & updates** enables optional Preview downloads. The app verifies the RSA-signed manifest and SHA-256 of the installer. Installation remains manual.
- Use Recovery before uninstalling to undo saved Windows changes. Local settings and logs remain in `%LOCALAPPDATA%\GameModeDesktop`.

## Build and release

Run `Build-All.ps1` from an x64 Visual Studio Native Tools terminal with MSVC, Windows SDK and .NET Framework 4.8. The build refreshes the memory helper hash in Engine.cs. Check the changes before committing. Test the installer with `FrameShift-Setup.exe --verify`.

Maintainers sign the exact installer with `Sign-Release.ps1 -Version 8.0.1 -Thumbprint YOUR_RSA_CERT_THUMBPRINT`. The RSA certificate lives in CurrentUser/My. Publish release.txt, release.sig and FrameShift-Setup.exe together under the matching vX.Y.Z-preview tag. Keep the signing key private. Forks must replace the publisher and public key before distributing their own updates.


