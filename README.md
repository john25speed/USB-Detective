# USB Detective

[Скачать для Windows x64](https://github.com/john25speed/USB-Detective/releases/latest/download/USB-Detective.exe) · [Установщик и контрольные суммы](https://github.com/john25speed/USB-Detective/releases/latest) · [English guide](#english-guide)

Слышите звук отключения USB, но всё вроде работает? Оставьте USB Detective в трее. Когда звук повторится, посмотрите, какое устройство исчезло и через сколько секунд вернулось.
Локальный монитор для Windows 10/11. Запустите USB-Detective.exe. Один клик по лупе в трее открывает окно, правый — меню. Крестик, сворачивание и «В трей» оставляют монитор работать. Второй запуск открывает журнал уже работающего экземпляра. Выход через меню трея.

При запуске выбирается язык интерфейса Windows. Для русского используется русский, для остальных языков — английский. Для ручного выбора завершите приложение через трей и запустите с --en или --ru.

## Проверка обрыва

1. Посмотрите, какие устройства видны на вкладке «Устройства». Номера хабов и портов назначает Windows, они не подписаны на корпусе. Устройство с несколькими функциями, например Bluetooth и Wi-Fi на одном адаптере, показано одной строкой.
2. Когда услышите звук отключения, откройте «Журнал USB». Сопоставьте время с тем, что перестало работать. Отдельно показан возврат на тот же экземпляр USB. Если изменился идентификатор устройства на новом порту, это может выглядеть как новое подключение.
3. При одновременных обрывах смотрите строку «Группа». Если пропадает одна ветка, начните с общего кабеля или хаба. При обрывах одного устройства попробуйте один другой кабель, затем другой порт. Сравните равные периоды при одинаковой нагрузке. Не извлекайте работающие накопители.
4. «События Windows» показывает отдельно до 80 последних событий каждого типа за 7 дней. HidBth 2 сообщает о потере ответа беспроводной периферии. USBXHCI 50 — сообщение об ошибке контроллера. Они не добавляются к числу обрывов USB и не устанавливают точную причину.
5. Пункт автозапуска по умолчанию выключен. Для включения оставьте EXE в постоянной папке и выберите «Запуск при входе в Windows» в меню трея. Перед перемещением отключите этот пункт.

## Как это работает

Программа слушает уведомления Windows о физических USB-устройствах и хабах и сверяет список подключений каждые три секунды. При недоступности подписки резервный опрос идёт раз в секунду. Снимок на старте не считается подключением. Изменения в течение 15 секунд после системного сигнала пробуждения не учитываются в счётчике обрывов. События примерно за две секунды группируются. Всплывающие уведомления ограничены по частоте и зависят от настроек Windows.

Отключение вручную, сброс драйвера и физический обрыв могут выглядеть одинаково. Часть очень кратких сбоев, ошибки отдельных функций составного устройства и сбои на уровне приложений могут не проявиться в USB-списке. Счётчик использует сохранённые события по модели и порту за последний час, а не время работы устройства. Программа не меняет драйверы и настройки питания.

Файл журнала — %LOCALAPPDATA%\Soschen\USB Detective\events.tsv. При превышении примерно 1,5 МБ сохраняется до 1000 последних строк. В окне доступны до 1000 записей. Сохраняются время, событие, название, модель USB и порт. Сырые идентификаторы экземпляров и серийные номера отдельно не сохраняются. Перед отправкой отчёта проверьте названия устройств. Сетевой отправки нет.

## Сборка

На Windows x64 с .NET Framework 4.8 запустите build.cmd. Для компиляции используются csc.exe из Framework64 и включённые иконки. Tests.exe проверяет логику на искусственных снимках и выводит число устройств и событий, прочитанных из Windows. Устройства не отключаются. Ключ --tray запускает монитор без окна.

Для установщика запустите ISCC.exe Setup.iss из Inno Setup 6 после сборки. Перед удалением отключите автозапуск и выберите «Выход». Локальный журнал останется в папке профиля.

## English guide

Hearing the Windows disconnect chime with no obvious cause? USB Detective logs USB arrivals and removals locally. It can help narrow down which device to test. The app uses the Windows display language at launch. Russian is used for Russian Windows, English for all other languages. To override, exit the running instance and launch with --en or --ru.

1. [Download the portable EXE](https://github.com/john25speed/USB-Detective/releases/latest/download/USB-Detective.exe) or use the [installer](https://github.com/john25speed/USB-Detective/releases/latest) on Windows 10/11 x64 with .NET Framework 4.8. Both builds are unsigned. SHA256SUMS.txt is included with the release.
2. Run the app before the next chime. Close the window to keep monitoring. Click the magnifying glass in the system tray to reopen it.
3. Check **USB log** at the time of the sound. Look for a removal followed by a return. **Devices** lists current devices. **Windows events** shows selected Windows events separately.
4. If several devices disappear together, check their shared hub or cable. Change one thing at a time. Never unplug active storage. A matching timestamp is a clue, not proof. Brief resets can be missed. A blank log does not rule out a USB problem.
5. Right-click the tray icon for **Exit** or **Start at sign-in** (off by default). Turn off startup before moving or uninstalling the app.

Logs stay in %LOCALAPPDATA%\Soschen\USB Detective\events.tsv. Review device names before sharing. No telemetry. The optional support link opens Boosty in your browser when clicked.

## Поддержать разработку

[☕ Купите мне кофе / Buy me a coffee](https://boosty.to/js25/donate) · MIT

