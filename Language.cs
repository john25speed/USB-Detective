using System.Globalization;
using System.Linq;
using System.Collections.Generic;
namespace Soschen {
 static class Lang {
  public static bool Russian = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ru";
  static readonly Dictionary<string,string> English=new Dictionary<string,string>{
   {"Хаб ","Hub "},
   {" / порт "," / port "},
   {"Порт не указан","Unknown port"},
   {"Список USB недоступен","USB list unavailable"},
   {"Состав USB меняется","USB list changing"},
   {"Контроллер","Controller"},
   {"Ошибка контроллера USB xHCI","USB xHCI controller error"},
   {"Bluetooth-устройство не ответило","Bluetooth device did not respond"},
   {"Windows сообщила об ошибке USB-контроллера (USBXHCI, 50). Сравните время с обрывами нескольких устройств и выходом из сна. По одной записи определить виновника нельзя.","Windows reported a USB controller error (USBXHCI, 50). Compare the time with simultaneous disconnects or waking from sleep. One event cannot identify the cause."},
   {"Windows потеряла ответ от Bluetooth HID (HidBth, 2). Это может быть геймпад, мышь или клавиатура. Если USB-адаптер в это время оставался на месте, проверьте заряд, расстояние и режим сна устройства. Запись сама по себе не доказывает обрыв USB.","A Bluetooth HID device stopped responding (HidBth, 2). If the USB adapter stayed connected, check the battery, range and sleep settings of your controller, mouse or keyboard. This event alone does not confirm a USB disconnect."},
   {"Обрыв","Disconnect"},
   {"Изменение рядом со сном или пробуждением. В счётчик обрывов не включено.","Change near sleep or wake. Excluded from the disconnect count."},
   {"Windows перестала видеть устройство. Если вы его не отключали, проверьте штекер и кабель, затем по одному меняйте порт и кабель. Сравните число обрывов за одинаковое время.","Windows lost sight of the device. If you did not unplug it, check the connector. Try another port, then another cable. Compare disconnect counts over equal periods."},
   {"Повторное отключение за час. ","Repeated disconnect within an hour. "},
   {" Исчез сам концентратор. Начните с его питания и кабеля до компьютера."," The hub itself disappeared. Check its power and upstream cable first."},
   {"Сначала сохраните данные. Не извлекайте накопитель во время записи. ","Save your work first. Never unplug storage while it is writing. "},
   {"Сон","Sleep"},
   {"Windows обнаружила устройство. Номер порта относится к схеме Windows, а не к маркировке корпуса.","Windows detected the device. Port numbers refer to the Windows USB layout and may differ from the labels on your case."},
   {"Устройство вернулось до следующего опроса. Windows прислала уведомление об удалении.","The device returned before the next scan. Windows sent a removal notification."},
   {"Устройство снова видно через ","Device returned "},
   {" с после обнаружения обрыва."," seconds after the disconnect was detected."},
   {"Возврат","Reconnected"},
   {"Подключено","Connected"},
   {"Ошибка","Error"},
   {"Код устройства Windows ","Windows device code "},
   {". Откройте его свойства в диспетчере устройств. Ошибка драйвера или запуска не всегда означает повреждение кабеля.",". Check the device properties in Device Manager. A driver or startup error does not necessarily mean a bad cable."},
   {"Группа","Group"},
   {"Отключились вместе — ","Devices lost together — "},
   {" шт.",""},
   {"Устройства на общей ветке. Проверьте общий хаб, его кабель и питание. Если это встроенный хаб, попробуйте другой контроллер.","These devices share a USB branch. Check the hub, its cable and power. For a built-in hub, try a different controller."},
   {"Одновременно исчезли несколько устройств. Сравните время со сном, отключением док-станции и ошибками контроллера.","Several devices disappeared together. Check for sleep, dock removal or controller errors at the same time."},
   {" Совпадение по времени — подсказка, а не доказательство. "," Timing is a clue, not proof. "},
   {"Устройства","Devices"},
   {"Журнал USB","USB log"},
   {"События Windows","Windows events"},
   {"Сохранить отчёт","Save report"},
   {"В трей","Hide to tray"},
   {"Открыть USB Detective","Open USB Detective"},
   {"Сохранить отчёт…","Save report…"},
   {"Уведомления об обрывах","Disconnect notifications"},
   {"Запуск при входе в Windows","Start at sign-in"},
   {"Купите мне кофе · Boosty","Buy me a coffee · Boosty"},
   {"Выход","Exit"},
   {"USB Detective · отключение","USB Detective · disconnected"},
   {"\nНажмите, чтобы открыть журнал.","\nClick to open the USB log."},
   {"●   Наблюдение активно    /    ","●   Monitoring    /    "},
   {"●   Повторное чтение списка USB","●   Retrying USB scan"},
   {" на USB      •      Отключений за час: "," USB devices      •      Disconnects in 1h: "},
   {"USB Detective  •  Устройств: ","USB Detective  •  Devices: "},
   {"  •  Обрывов за час: ","  •  Drops in 1h: "},
   {"Не удалось сохранить журнал. ","Could not save log. "},
   {"Резервный опрос. ","Polling mode. "},
   {"Недоступно:","Unavailable:"},
   {"За 7 дней  •  До 80 записей каждого типа  •  Эти сообщения не входят в счётчик USB.","Last 7 days  •  Up to 80 events per type  •  Excluded from USB disconnect counts."},
   {"Порт указан по схеме Windows. Отключения вручную тоже попадают в журнал. Крестик сворачивает в трей.","Windows port numbers shown. Manual removals are logged too. Closing the window hides it to the tray."},
   {"Устройство","Device"},
   {"Подключение","Connection"},
   {"За час","Last hour"},
   {"Состояние","Status"},
   {"Дата и время","Date and time"},
   {"Тип","Type"},
   {"Что произошло","Event"},
   {"Код ","Code "},
   {"Был обрыв","Dropped"},
   {"На связи","Online"},
   {"Журнал Windows","Windows log"},
   {"Нет USB-устройств","No USB devices"},
   {"Пока нет событий","No events yet"},
   {"Здесь отображаются сообщения Bluetooth HID и USB xHCI.","Bluetooth HID and USB xHCI messages appear here."},
   {"Оставьте программу в трее. Выберите строку в журнале, чтобы увидеть объяснение.","Leave the app in the tray. Select a log entry to see what happened."},
   {"Windows сообщает код ","Windows reports code "},
   {". Проверьте свойства устройства. ",". Check the device properties. "},
   {"За время наблюдения в сохранённом журнале отключений на этом порту нет. ","No disconnects recorded on this port during monitoring. "},
   {"Последнее отключение ","Last disconnect at "},
   {"Текстовый отчёт|*.txt","Text report|*.txt"},
   {"\r\n\r\nУстройства сейчас\r\n","\r\n\r\nCurrent devices\r\n"},
   {"   /   за час: ","   /   last hour: "},
   {"\r\nWindows · отдельно от отключений USB","\r\nWindows events · separate from USB disconnects"},
   {"\r\nНаблюдения USB","\r\nUSB activity"},
  };
  static readonly KeyValuePair<string,string>[] Fragments=English.Where(p=>p.Key.Length>2).OrderByDescending(p=>p.Key.Length).ToArray();
  public static string T(string key){return Russian?key:English[key];}
  // Keep the 0.1.1 on-disk vocabulary so existing tags and counters still match.
  public static string Display(string value){
   if(Russian || string.IsNullOrEmpty(value))return value;
   string exact;
   if(English.TryGetValue(value,out exact))return exact;
   foreach(var pair in Fragments)
    if(value.Contains(pair.Key))value=value.Replace(pair.Key,pair.Value);
   return value;
  }
 }
}

