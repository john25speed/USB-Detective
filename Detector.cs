using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
namespace Soschen {
class Entry{
 public DateTime At;
 public string Kind,What,Why,Tag;
 public Entry(DateTime t,string kind,string what,string why,string tag=""){At=t;Kind=kind;What=what;Why=why;Tag=tag;}
 public string Line(){return string.Join("\t",new[]{At.ToString("o"),Kind,What,Why,Tag}.Select(s=>s.Replace("\t"," ").Replace("\r"," ").Replace("\n"," ")));}
}
class History {
 public static List<Entry> Read(out string unavailable){
  var rows=new List<Entry>();unavailable="";
  foreach(bool usb in new[]{true,false}){
   string log=usb?"Microsoft-Windows-USB-USBXHCI-Operational":"System";
   string clause=usb?"EventID=50":"Provider[@Name='HidBth'] and EventID=2";
   string query="*[System["+clause+" and TimeCreated[timediff(@SystemTime) <= 604800000]]]";
   try{
    using(var reader=new EventLogReader(new EventLogQuery(log,PathType.LogName,query){ReverseDirection=true})){
     for(int i=0;i<80;i++){
      using(var e=reader.ReadEvent()){
       if(e==null)break;
       rows.Add(new Entry(e.TimeCreated.Value.ToLocalTime(),usb?"Контроллер":"Bluetooth",usb?"Ошибка контроллера USB xHCI":"Bluetooth-устройство не ответило",
        usb?"Windows сообщила об ошибке USB-контроллера (USBXHCI, 50). Сравните время с обрывами нескольких устройств и выходом из сна. По одной записи определить виновника нельзя.":"Windows потеряла ответ от Bluetooth HID (HidBth, 2). Это может быть геймпад, мышь или клавиатура. Если USB-адаптер в это время оставался на месте, проверьте заряд, расстояние и режим сна устройства. Запись сама по себе не доказывает обрыв USB.","log"+e.RecordId));
      }
     }
    }
   }catch(Exception){unavailable+=usb?" USBXHCI":" HidBth";}
  }
  return rows;
 }
}
class Detector{
 public Dictionary<string,Device> Current=new Dictionary<string,Device>();
 public List<Entry> Rows=new List<Entry>();
 public Dictionary<string,DateTime> Lost=new Dictionary<string,DateTime>();
 public HashSet<string> Pulses=new HashSet<string>();
 public DateTime QuietUntil=DateTime.MinValue;
 public bool Started;
 public Action<Entry> Added=null;
 public void Add(Entry e){Rows.Insert(0,e);if(Rows.Count>1000)Rows.RemoveAt(Rows.Count-1);if(Added!=null)Added(e);}
 public static string Tag(Device d){return d.Model+" "+d.Port;}
 public int Count(Device d,DateTime now){return Rows.Count(x=>x.Kind=="Обрыв"&&x.Tag==Tag(d)&&x.At>now.AddHours(-1));}
 public void Apply(Dictionary<string,Device> next,DateTime now){
  if(!Started){Started=true;Current=next;Pulses.Clear();return;}
  bool sleep=now<QuietUntil;
  var gone=Current.Values.Where(d=>!next.ContainsKey(d.Id)||Pulses.Contains(d.Id)||next[d.Id].Port!=d.Port).ToArray();
  var back=next.Values.Where(d=>!Current.ContainsKey(d.Id)||Pulses.Contains(d.Id)||Current[d.Id].Port!=d.Port).ToArray();
  Pulses.Clear();
  foreach(var d in gone){
   Lost[d.Id]=now;
   string why=sleep?"Изменение рядом со сном или пробуждением. В счётчик обрывов не включено.":
    "Windows перестала видеть устройство. Если вы его не отключали, проверьте штекер и кабель, затем по одному меняйте порт и кабель. Сравните число обрывов за одинаковое время.";
   if(!sleep&&Count(d,now)>0)why="Повторное отключение за час. "+why;
   if(d.Hub)why+=" Исчез сам концентратор. Начните с его питания и кабеля до компьютера.";
   if(d.Service.IndexOf("stor",StringComparison.OrdinalIgnoreCase)>=0)why="Сначала сохраните данные. Не извлекайте накопитель во время записи. "+why;
   Add(new Entry(now,sleep?"Сон":"Обрыв",d.Label,why,Tag(d)));
  }
  foreach(var d in back){
   DateTime last;bool restored=Lost.TryGetValue(d.Id,out last);
   string why="Windows обнаружила устройство. Номер порта относится к схеме Windows, а не к маркировке корпуса.";
   if(restored){
    var t=(now-last).TotalSeconds;
    why=t<.05?"Устройство вернулось до следующего опроса. Windows прислала уведомление об удалении.":"Устройство снова видно через "+t.ToString("0.#")+" с после обнаружения обрыва.";
    Lost.Remove(d.Id);
   }
   Add(new Entry(now,sleep?"Сон":restored?"Возврат":"Подключено",d.Label,why,Tag(d)));
  }
  foreach(var d in next.Values)if(d.Problem!=0&&(!Current.ContainsKey(d.Id)||Current[d.Id].Problem!=d.Problem))
   Add(new Entry(now,"Ошибка",d.Label,"Код устройства Windows "+d.Problem+". Откройте его свойства в диспетчере устройств. Ошибка драйвера или запуска не всегда означает повреждение кабеля.",Tag(d)));
  Current=next;
 }
 public Entry Incident(DateTime from){
  var lost=Rows.Where(x=>x.At>=from&&x.Kind=="Обрыв").ToList();
  if(lost.Count==0)return null;
  var groups=lost.GroupBy(x=>x.Tag).ToList();
  if(groups.Count==1)return lost[0];
  var hubs=lost.Select(x=>x.What.Split('·').Last().Split('/')[0].Trim()).Distinct().ToList();
  bool shared=hubs.Count==1&&hubs[0].StartsWith("Хаб");
  return new Entry(lost[0].At.AddMilliseconds(1),"Группа","Отключились вместе — "+groups.Count+" шт."+(shared?"  ·  "+hubs[0]:""),
    (shared?"Устройства на общей ветке. Проверьте общий хаб, его кабель и питание. Если это встроенный хаб, попробуйте другой контроллер.":"Одновременно исчезли несколько устройств. Сравните время со сном, отключением док-станции и ошибками контроллера.")+" Совпадение по времени — подсказка, а не доказательство. "+string.Join(" • ",groups.Select(x=>x.First().What)));
 }
}
}
