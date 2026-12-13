# FrameShift 8.1.9 Preview

Изменения с 8.0.1 для Windows 10 и 11 x64. Требуется .NET Framework 4.8.

## Замеры и оверлей

- В «Мониторинг → Замер FPS» появился режим «До остановки». Нажмите Ctrl + Shift + F8 для старта и повторно для сохранения. Во время обратного отсчёта повторное нажатие отменяет старт. Для отмены записи используйте Ctrl + Shift + F4.
- Таймер принимает секунды или минуты и секунды от 00:01 до 60:00. В режиме «До остановки» лимита по времени нет.
- Карточка последнего замера показывает средний FPS, 1% Low, длительность, число кадров дольше 50 мс и разницу с предыдущим замером той же игры. Старые записи не содержат графика. При очень длинных записях график строится по выборке, итог учитывает всю запись.
- Оверлей получил предпросмотр, компактный вид, выбор метрик, цвета и масштаба. Он скрывается при переключении на другое окно. Для полноэкранной игры выберите режим без рамки. Эксклюзивный режим может скрывать оверлей. RTSS и Game Bar не требуются.
- Все шесть горячих клавиш можно переназначить или отключить. Добавлена проверка конфликтов сочетаний.

## Службы Windows

В разделе «Оптимизация → Службы» можно включить автоподбор для максимального профиля. Ручной список хранится отдельно. Выберите, какие службы разрешено временно останавливать. Доступны поиск Windows, офлайн-карты, общий доступ к медиатеке Windows Media Player и печать, включая PDF.

FrameShift проверяет нагрузку всю игру. Для остановки нужны два последовательных замера по 6 секунд с нагрузкой от 1% общей мощности процессора или 5 МБ/с ввода-вывода. Учитываются зависимости и отдельный процесс службы. Для печати дополнительно проверяются очередь и наличие общих или сетевых принтеров.

Разрешайте только функции, которые не понадобятся во время игры. Проверки могут не обнаружить использование службы. Для остановки и запуска могут потребоваться дополнительные права. Тип запуска не меняется. При выходе из максимального профиля программа пытается вернуть остановленные ею службы. При ошибке повторяет попытку вне этого профиля через 45 секунд и при следующем запуске. Перед установкой закройте старую версию через «Выйти из FrameShift».

## Интерфейс и установка

- Добавлена тема Full Black. Обновлены навигация, настройки и расположение элементов в узких окнах.
- Новая иконка приложения, панели задач и трея. Установщик обновляет ярлыки FrameShift на рабочем столе и в меню «Пуск» без номера версии.

## Загрузка

Скачайте FrameShift-Setup.exe или распакуйте FrameShift-Portable.zip целиком. Сверьте SHA-256 с SHA256SUMS.txt. Файлы release.txt и release.sig нужны встроенной проверке обновлений. Подпись RSA защищает манифест с хешем установщика. Файлы EXE не подписаны Windows Authenticode.

## English

Changes since 8.0.1 include manual FPS recording (Ctrl + Shift + F8 to start and save), timed runs up to one hour, same-game comparisons, a frame-time chart, six configurable shortcuts, overlay preview, Full Black and stable desktop and Start menu shortcuts. Use borderless fullscreen for the overlay. Exclusive fullscreen may hide it.

Maximum mode can optionally monitor selected Windows services throughout gameplay. Two consecutive six-second samples must reach 1% total CPU or 5 MB/s of I/O. Search, offline maps, media sharing and printing may become unavailable if selected. FrameShift attempts to restore services it stopped and retries after failures. Additional permissions may be required.

Exit the previous version before installing. Use the installer or fully extract the portable ZIP. Check SHA256SUMS.txt. The update manifest is RSA-signed. Windows executables are not Authenticode signed.
