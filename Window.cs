using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Win32;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Reflection;
[assembly:AssemblyVersion("0.1.2.0")]
[assembly:AssemblyProduct("USB Detective")]
namespace Soschen{
class MainWindow:Form{
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr RegisterDeviceNotification(IntPtr hwnd,IntPtr data,int flags);
 [DllImport("user32.dll")]static extern bool UnregisterDeviceNotification(IntPtr h);
 static readonly Color dark=Color.FromArgb(15,33,45),mint=Color.FromArgb(104,235,194),slate=Color.FromArgb(65,91,106),paper=Color.FromArgb(242,246,248);
 readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Soschen","USB Detective");
 string journal;bool saveOK=true,quit=false,dirty=true,registered=false,scanOK=true,reading=false;string missing="";
 DateTime nextScan,burst=DateTime.MaxValue,nextLogs,lastTick=DateTime.Now,lastAlert=DateTime.MinValue,since=DateTime.Now;
 Detector core=new Detector();
 List<Entry> windows=new List<Entry>();
 Label status,caption,detail,health,counts;
 ListView table=new ListView();Button[] modes=new Button[3];int mode;NotifyIcon tray;
 System.Windows.Forms.Timer clock=new System.Windows.Forms.Timer();
 Icon ok,warn;List<IntPtr> handles=new List<IntPtr>();ToolStripMenuItem alerts;
 const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static Font Face(float n,bool bold=false){return new Font("Segoe UI",n,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
 Label L(string s,int x,int y,int w,int h,int size,Color c,bool bold=false){
  var l=new Label{Text=s,Bounds=new Rectangle(x,y,w,h),ForeColor=c,Font=Face(size,bold),TextAlign=ContentAlignment.MiddleLeft,BackColor=Color.Transparent};Controls.Add(l);return l;
 }
 Button B(string s,int x,int y,int w,EventHandler click){
  var b=new Button{Text=s,Bounds=new Rectangle(x,y,w,36),FlatStyle=FlatStyle.Flat,Font=Face(14,true),ForeColor=dark,BackColor=Color.White,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;b.Click+=click;Controls.Add(b);return b;
 }
 public MainWindow(){
  Text="USB Detective";ClientSize=new Size(966,668);MinimumSize=new Size(938,620);AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;
  BackColor=paper;Font=Face(15);DoubleBuffered=true;
  ok=new Icon(Assembly.GetExecutingAssembly().GetManifestResourceStream("ok"));
  warn=new Icon(Assembly.GetExecutingAssembly().GetManifestResourceStream("warn"));Icon=ok;
  journal=Path.Combine(folder,"events.tsv");LoadEvents();
  L("USB Detective",24,12,270,42,29,Color.White,true).BackColor=dark;
  status=L("",26,54,500,24,14,mint,true);status.BackColor=dark;
  counts=L("",520,18,420,48,17,Color.White,true);counts.TextAlign=ContentAlignment.MiddleRight;counts.BackColor=dark;counts.Anchor=AnchorStyles.Top|AnchorStyles.Right;
  string[] names={Lang.T("Устройства"),Lang.T("Журнал USB"),Lang.T("События Windows")};
  for(int j=0;j<3;j++){int i=j;modes[i]=B(names[i],24+170*i,109,163,delegate{mode=i;RefreshView(true);});}
  B(Lang.T("Сохранить отчёт"),650,109,162,delegate{Export();}).Anchor=AnchorStyles.Top|AnchorStyles.Right;
  B(Lang.T("В трей"),821,109,121,delegate{Hide();}).Anchor=AnchorStyles.Top|AnchorStyles.Right;
  table.Bounds=new Rectangle(24,160,918,307);table.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
  table.View=View.Details;table.FullRowSelect=true;table.MultiSelect=false;table.HideSelection=false;table.BorderStyle=BorderStyle.None;table.Font=Face(15);table.HeaderStyle=ColumnHeaderStyle.Nonclickable;
  var height=new ImageList{ImageSize=new Size(1,32)};table.SmallImageList=height;
  table.SelectedIndexChanged+=delegate{Describe();};Controls.Add(table);
  caption=L("",26,483,914,31,18,dark,true);detail=L("",26,515,914,94,15,slate);detail.TextAlign=ContentAlignment.TopLeft;
  health=L("",26,618,914,36,13,slate);
  foreach(var l in new[]{caption,detail,health})l.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom;
  Resize+=delegate{Columns();};
  var menu=new ContextMenuStrip();
  menu.Items.Add(Lang.T("Открыть USB Detective"),null,delegate{Open(0);});
  menu.Items.Add(Lang.T("Журнал USB"),null,delegate{Open(1);});
  menu.Items.Add(Lang.T("События Windows"),null,delegate{Open(2);});
  menu.Items.Add(Lang.T("Сохранить отчёт…"),null,delegate{Open(1);Export();});
  menu.Items.Add(new ToolStripSeparator());
  alerts=new ToolStripMenuItem(Lang.T("Уведомления об обрывах")){CheckOnClick=true,Checked=!File.Exists(Path.Combine(folder,"silent"))};
  alerts.CheckedChanged+=delegate{try{string f=Path.Combine(folder,"silent");if(alerts.Checked)File.Delete(f);else File.WriteAllText(f,"off");}catch{saveOK=false;}};
  menu.Items.Add(alerts);
  var auto=new ToolStripMenuItem(Lang.T("Запуск при входе в Windows"));
  using(var key=Registry.CurrentUser.OpenSubKey(RunKey))auto.Checked=key!=null&&key.GetValue("SoschenUsbDetective")!=null;
  auto.Click+=delegate{try{using(var key=Registry.CurrentUser.CreateSubKey(RunKey)){
   if(auto.Checked)key.DeleteValue("SoschenUsbDetective",false);
   else key.SetValue("SoschenUsbDetective","\""+Application.ExecutablePath+"\" --tray");auto.Checked=!auto.Checked;
  }}catch(Exception ex){MessageBox.Show(ex.Message);}};
  menu.Items.Add(auto);menu.Items.Add(Lang.T("Купите мне кофе · Boosty"),null,delegate{try{System.Diagnostics.Process.Start("https://boosty.to/js25/donate");}catch(Exception ex){MessageBox.Show(ex.Message);}});menu.Items.Add(Lang.T("Выход"),null,delegate{quit=true;Close();Application.ExitThread();});
  tray=new NotifyIcon{Visible=true,Icon=ok,Text="USB Detective",ContextMenuStrip=menu};
  tray.MouseClick+=delegate(object src,MouseEventArgs e){if(e.Button==MouseButtons.Left)Open(mode);};
  tray.BalloonTipClicked+=delegate{Open(1);};
  core.Added=Added;
  Register();Scan();LoadWindows();RefreshView(true);
  clock.Interval=200;clock.Tick+=Tick;clock.Start();
 }
 protected override void OnPaintBackground(PaintEventArgs e){
  base.OnPaintBackground(e);using(var brush=new SolidBrush(dark))e.Graphics.FillRectangle(brush,0,0,Width,92);
 }
 protected override void OnResize(EventArgs e){base.OnResize(e);if(WindowState==FormWindowState.Minimized&&tray!=null)Hide();}
 void Register(){
  foreach(string id in new[]{"a5dcbf10-6530-11d2-901f-00c04fb951ed","f18a0e88-c30c-11d0-8815-00a0c906bed8"}){
   IntPtr p=Marshal.AllocHGlobal(32);
   try{Marshal.Copy(new byte[32],0,p,32);Marshal.WriteInt32(p,32);Marshal.WriteInt32(p,4,5);Marshal.Copy(new Guid(id).ToByteArray(),0,IntPtr.Add(p,12),16);
    IntPtr h=RegisterDeviceNotification(Handle,p,0);if(h!=IntPtr.Zero)handles.Add(h);
   }finally{Marshal.FreeHGlobal(p);}
  }
  registered=handles.Count==2;
 }
 void LoadEvents(){
  try{
   Directory.CreateDirectory(folder);
   if(File.Exists(journal))foreach(var line in File.ReadLines(journal).Reverse().Take(1000)){
    var a=line.Split('\t');DateTime t;
    if(a.Length==5&&DateTime.TryParse(a[0],null,DateTimeStyles.RoundtripKind,out t))core.Rows.Add(new Entry(t,a[1],a[2],a[3],a[4]));
   }
  }catch{saveOK=false;}
 }
 void Added(Entry e){
  dirty=true;
  if(e.Kind=="Обрыв"&&burst==DateTime.MaxValue)burst=e.At;
  try{
   if(File.Exists(journal)&&new FileInfo(journal).Length>1500000){
    var tmp=journal+".new";File.WriteAllLines(tmp,core.Rows.AsEnumerable().Reverse().Select(a=>a.Line()),Encoding.UTF8);File.Replace(tmp,journal,null);
   }else File.AppendAllText(journal,e.Line()+Environment.NewLine,Encoding.UTF8);
  }catch{saveOK=false;}
 }
 void Scan(){
  try{var next=Usb.Scan();if(!scanOK||!core.Started)dirty=true;scanOK=true;
   core.Apply(next,DateTime.Now);
   nextScan=DateTime.Now.AddSeconds(registered?3:1);
  }catch{scanOK=false;dirty=true;nextScan=DateTime.Now.AddSeconds(1);}
 }
 void LoadWindows(){
  if(reading)return;reading=true;nextLogs=DateTime.Now.AddSeconds(45);
  ThreadPool.QueueUserWorkItem(delegate{
   string err;var logs=History.Read(out err);
   try{BeginInvoke((Action)delegate{windows=logs.OrderByDescending(e=>e.At).ToList();missing=err;reading=false;if(mode==2)dirty=true;});}catch(InvalidOperationException){}
  });
 }
 void Tick(object src,EventArgs e){
  var now=DateTime.Now;
  if(now-lastTick>TimeSpan.FromSeconds(15))core.QuietUntil=now.AddSeconds(12);lastTick=now;
  if(now>=nextScan)Scan();
  if(now>=nextLogs)LoadWindows();
  if(burst!=DateTime.MaxValue&&(now-burst).TotalSeconds>1.8){
   var incident=core.Incident(burst);burst=DateTime.MaxValue;
   if(incident!=null){
    if(!Visible)mode=1;
    if(incident.Kind=="Группа")core.Add(incident);
    if(alerts.Checked&&(now-lastAlert).TotalSeconds>12){
     tray.ShowBalloonTip(4500,Lang.T("USB Detective · отключение"),Lang.Display(incident.What)+Lang.T("\nНажмите, чтобы открыть журнал."),ToolTipIcon.Warning);lastAlert=now;
    }
   }
  }
  if(now.Minute!=since.Minute&&Visible&&mode==0)dirty=true;
  if(dirty||now.Second!=since.Second){if(dirty)RefreshView(false);else Summary();since=now;}
 }
 protected override void WndProc(ref Message msg){
  if(msg.Msg==0x219&&core!=null){
   if(msg.WParam.ToInt64()==0x8004&&msg.LParam!=IntPtr.Zero&&Marshal.ReadInt32(msg.LParam,4)==5){
    int bytes=Marshal.ReadInt32(msg.LParam);
    if(bytes>28&&bytes<8192){
     string path=Marshal.PtrToStringUni(IntPtr.Add(msg.LParam,28),(bytes-28)/2);
     string id=Usb.InterfaceId(path);if(core.Current.ContainsKey(id))core.Pulses.Add(id);
    }
   }
   nextScan=DateTime.Now;
  }
  if(msg.Msg==0x218&&core!=null){
   int code=msg.WParam.ToInt32();
   if(code==4||code==7||code==18){core.QuietUntil=DateTime.Now.AddSeconds(15);nextScan=DateTime.Now;}
  }
  base.WndProc(ref msg);
 }
 void Summary(){
  int n=core.Rows.Count(a=>a.Kind=="Обрыв"&&a.At>DateTime.Now.AddHours(-1));
  status.Text=scanOK?Lang.T("●   Наблюдение активно    /    ")+DateTime.Now.ToString("HH:mm:ss"):Lang.T("●   Повторное чтение списка USB");
  counts.Text=core.Current.Count+Lang.T(" на USB      •      Отключений за час: ")+n;
  string hint=Lang.T("USB Detective  •  Устройств: ")+core.Current.Count+Lang.T("  •  Обрывов за час: ")+n;if(tray.Text!=hint)tray.Text=hint;
  var ico=n>0||!scanOK?warn:ok;if(tray.Icon!=ico)tray.Icon=ico;
  health.Text=(!saveOK?Lang.T("Не удалось сохранить журнал. "):"")+(!registered?Lang.T("Резервный опрос. "):"")+(missing!=""?Lang.T("Недоступно:")+missing+". ":"")+
    (mode==2?Lang.T("За 7 дней  •  До 80 записей каждого типа  •  Эти сообщения не входят в счётчик USB."):Lang.T("Порт указан по схеме Windows. Отключения вручную тоже попадают в журнал. Крестик сворачивает в трей."));
 }
 void Columns(){
  if(table.Columns.Count<4)return;
  int[] widths=mode==0?new[]{0,185,110,122}:new[]{157,137,0,45};
  int fill=mode==0?0:2;widths[fill]=Math.Max(160,table.ClientSize.Width-24-widths.Sum());
  for(int i=0;i<4;i++)table.Columns[i].Width=widths[i];
 }
 void Row(object data,string[] v,bool alert){
  var row=new ListViewItem(v){Tag=data,ForeColor=alert?Color.FromArgb(163,61,23):dark,BackColor=table.Items.Count%2==0?Color.White:Color.FromArgb(247,250,251)};
  table.Items.Add(row);
 }
 void RefreshView(bool reset){
  dirty=false;Summary();
  for(int i=0;i<3;i++){modes[i].BackColor=i==mode?mint:Color.White;}
  object old=reset||table.SelectedItems.Count==0?null:table.SelectedItems[0].Tag;
  table.BeginUpdate();table.Clear();
  foreach(string t in mode==0?new[]{Lang.T("Устройство"),Lang.T("Подключение"),Lang.T("За час"),Lang.T("Состояние")}:new[]{Lang.T("Дата и время"),Lang.T("Тип"),Lang.T("Что произошло"),""})table.Columns.Add(t);
  Columns();
  if(mode==0){
   foreach(var d in core.Current.Values.OrderByDescending(x=>core.Count(x,DateTime.Now)).ThenBy(x=>x.Name)){
    int n=core.Count(d,DateTime.Now);Row(d,new[]{d.Name,Lang.Display(d.Port),n.ToString(),d.Problem!=0?Lang.T("Код ")+d.Problem:n>0?Lang.T("Был обрыв"):Lang.T("На связи")},n>0||d.Problem!=0);
   }
  }else foreach(var a in mode==1?core.Rows:windows)Row(a,new[]{a.At.ToString("dd.MM   HH:mm:ss"),Lang.Display(a.Kind),Lang.Display(a.What),""},a.Kind=="Обрыв"||a.Kind=="Ошибка"||a.Kind=="Группа");
  table.EndUpdate();
  if(table.Items.Count>0){
   var sel=table.Items.Cast<ListViewItem>().FirstOrDefault(i=>old!=null&&((i.Tag is Device&&old is Device&&((Device)i.Tag).Id==((Device)old).Id)||(i.Tag is Entry&&old is Entry&&((Entry)i.Tag).Line()==((Entry)old).Line())));
   (sel??table.Items[0]).Selected=true;
  }
  Describe();
 }
 void Describe(){
  if(table.SelectedItems.Count==0){caption.Text=mode==2?Lang.T("Журнал Windows"):mode==0?Lang.T("Нет USB-устройств"):Lang.T("Пока нет событий");
   detail.Text=mode==2?Lang.T("Здесь отображаются сообщения Bluetooth HID и USB xHCI."): Lang.T("Оставьте программу в трее. Выберите строку в журнале, чтобы увидеть объяснение.");return;}
  var item=table.SelectedItems[0].Tag;var d=item as Device;
  if(d!=null){
   caption.Text=Lang.Display(d.Label);
   var e=core.Rows.FirstOrDefault(x=>x.Tag==Detector.Tag(d)&&x.Kind=="Обрыв");
   detail.Text=(d.Problem!=0?Lang.T("Windows сообщает код ")+d.Problem+Lang.T(". Проверьте свойства устройства. "):e==null?Lang.T("За время наблюдения в сохранённом журнале отключений на этом порту нет. "):Lang.T("Последнее отключение ")+e.At.ToString("dd.MM HH:mm:ss")+". "+Lang.Display(e.Why))+"\r\n"+d.Model.Replace("&"," / ")+"     •     "+d.Service;
  }else{var e=(Entry)item;caption.Text=Lang.Display(e.What);detail.Text=Lang.Display(e.Why);}
 }
 void Export(){
  using(var f=new SaveFileDialog{FileName="USB-Detective-"+DateTime.Now.ToString("yyyyMMdd-HHmm")+".txt",Filter=Lang.T("Текстовый отчёт|*.txt")}){
   if(f.ShowDialog(this)!=DialogResult.OK)return;
   try{File.WriteAllText(f.FileName,Report(),Encoding.UTF8);}catch(Exception ex){MessageBox.Show(ex.Message);}
  }
 }
 public string Report(){
  var text=new StringBuilder("USB Detective    "+DateTime.Now+Lang.T("\r\n\r\nУстройства сейчас\r\n"));
  foreach(var d in core.Current.Values)text.AppendLine(Lang.Display(d.Label)+"   /   "+d.Model+Lang.T("   /   за час: ")+core.Count(d,DateTime.Now));
  foreach(var set in new[]{core.Rows,windows}){
   text.AppendLine(set==windows?Lang.T("\r\nWindows · отдельно от отключений USB"):Lang.T("\r\nНаблюдения USB"));
   foreach(var a in set)text.AppendLine(a.At+"  "+Lang.Display(a.Kind)+"  "+Lang.Display(a.What)+"\r\n"+Lang.Display(a.Why));
  }
  return text.ToString();
 }
 public void Open(int tab){mode=tab;Show();WindowState=FormWindowState.Normal;Activate();RefreshView(true);if(tab==2)LoadWindows();}
 protected override void OnFormClosing(FormClosingEventArgs e){if(!quit&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();return;}base.OnFormClosing(e);}
 protected override void Dispose(bool disposing){
  if(disposing){clock.Dispose();foreach(var h in handles)UnregisterDeviceNotification(h);if(tray!=null)tray.Dispose();ok.Dispose();warn.Dispose();}
  base.Dispose(disposing);
 }
 [STAThread]static void Main(string[] args){
  if(args.Contains("--en"))Lang.Russian=false;
  if(args.Contains("--ru"))Lang.Russian=true;
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  bool created;
  using(var m=new Mutex(true,@"Local\SoschenUsbDetective",out created))
  using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\SoschenUsbShow")){
   if(!created){if(!args.Contains("--tray"))signal.Set();return;}
   using(var form=new MainWindow()){
    var waiter=ThreadPool.RegisterWaitForSingleObject(signal,delegate(object o,bool t){try{form.BeginInvoke((Action)delegate{form.Open(1);});}catch(InvalidOperationException){}},null,-1,false);
    if(!args.Contains("--tray"))form.Open(args.Contains("--logs")?2:0);
    if(args.Contains("--smoke")){
     var tick=new System.Windows.Forms.Timer{Interval=1800};
     tick.Tick+=delegate{tick.Stop();for(int i=0;i<3;i++){form.mode=i;form.RefreshView(true);}form.Report();Environment.ExitCode=form.registered&&form.scanOK?0:1;form.quit=true;form.Close();Application.ExitThread();};
     tick.Start();
    }
    Application.Run();waiter.Unregister(null);
   }
  }
 }
}
}

