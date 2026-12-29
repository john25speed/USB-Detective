using System;
using System.Linq;
using System.Collections.Generic;
namespace Soschen{
class Test{
 static void Check(bool state,string note){if(!state)throw new Exception(note);Console.WriteLine("OK "+note);}
 static void Main(){
  var devs=Usb.Scan();Console.WriteLine("USB "+devs.Count);
  string err;var logs=History.Read(out err);Console.WriteLine("Windows "+logs.Count+" missing:"+err);
  var a=new Device{Id="A",Name="Mouse",Model="A",Port="Хаб 1 / порт 1",Service="hidusb"};
  var b=new Device{Id="B",Name="Pad",Model="B",Port="Хаб 1 / порт 2",Service="hidusb"};
  var both=new[]{a,b}.ToDictionary(x=>x.Id);var one=new[]{a}.ToDictionary(x=>x.Id);var none=new Dictionary<string,Device>();
  var e=new Detector();var t=DateTime.Now;
  e.Apply(both,t);e.Apply(both,t);Check(e.Rows.Count==0,"no startup events");
  e.Apply(one,t);Check(e.Count(b,t)==1&&e.Count(a,t)==0,"single loss");
  e.Apply(both,t.AddSeconds(1));Check(e.Rows[0].Kind=="Возврат","return");
  e.Pulses.Add("A");e.Apply(both,t.AddSeconds(2));Check(e.Count(a,t)==1,"brief disconnect");
  t=t.AddSeconds(5);e.Apply(none,t);Check(e.Incident(t).Kind=="Группа"&&e.Incident(t).What.Contains("Хаб 1"),"hub burst");
  e.QuietUntil=t.AddSeconds(15);e.Apply(both,t);e.Apply(one,t);Check(e.Count(b,t)==2,"sleep filtered");
  t=t.AddHours(2);
  Check(e.Count(a,t)==0&&e.Count(b,t)==0,"hourly window expires");
  b.Port="Хаб 3 / порт 2";
  e.Apply(both,t);e.Apply(none,t);
  Check(e.Incident(t).Kind=="Группа"&&!e.Incident(t).Why.Contains("общей ветке"),"different hubs");
  var row=e.Incident(t);
  Check(row.Line().Split('\t').Length==5,"journal format");
  var d=new Detector();
  d.Apply(one,t);d.Pulses.Add("A");d.Apply(none,t);
  Check(d.Count(a,t)==1,"do not count duplicate notification and snapshot twice");
  d.Apply(one,t.AddSeconds(3));
  Check(d.Rows[0].Why.Contains("3"),"offline interval");
  Check(Lang.Russian==(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ru"),"Windows UI language");
  Lang.Russian=false;
  Check(Lang.T("Журнал USB")=="USB log" && Lang.Display(d.Rows[0].Why)=="Device returned 3 seconds after the disconnect was detected.","English history");
  Check(Lang.Display("Хаб 1 / порт 2")=="Hub 1 / port 2" && d.Count(a,t)==1,"port and legacy counter");
  Lang.Russian=true;
  Check(Lang.T("Журнал USB")=="Журнал USB" && Lang.Display(d.Rows[0].Why)==d.Rows[0].Why,"Russian history");
  Check(Usb.InterfaceId(@"\\?\usb#vid_1234&pid_5678#abc#{def}")==@"USB\VID_1234&PID_5678\ABC","interface path");
 }
}}


