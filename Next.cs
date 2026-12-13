using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Globalization;
using Microsoft.Win32;
partial class GamePanel {
 int phase;
 partial class Shell{
 int testPid,length,affected;bool invalidRun,compact,recording,desktop;string feedback62="",currentLog="",lastLog="";double[] baseline;
 string[] extraRu={"Ядра и A/B","Запись игры","Устройства","Помощь"};
 string[] extraEn={"CPU & A/B","Session trace","Hardware","Help"};
 string[] helpRu={"Подбор ядер и сравнение приоритетов","История кадров и нагрузки","Питание, накопители и драйверы","Первые шаги и диагностика"};
 string[] helpEn={"Test CPU affinity and background priorities","Frame and load history","Power plans, drives and drivers","First steps and troubleshooting"};
 static double[] Calc(double[] a,int n){var sorted=a.Take(n).OrderByDescending(z=>z).ToArray();return new[]{1000/sorted.Average(),1000/sorted.Take((n+99)/100).Average(),sorted[n/100],(double)sorted.Count(z=>z>50)};}
 string Compare62(double[] a,double[] b){
 var labels=new[]{"FPS","1% Low","P99 (ms)",L("Кадры > 50 мс","Frames > 50 ms")};
 string text="";for(int i=0;i<4;i++)text+=string.Format("{0}     {1:0.##}    →    {2:0.##}      ({3:+0.##;-0.##;0})\n",labels[i],a[i],b[i],b[i]-a[i]);
 return text+(affected==0?L("Нет подходящих процессов. Разницу нельзя приписать настройке.","No eligible apps. The setting cannot explain the difference."):
 Decision70(a,b));}

 void CompareView(){
 CpuPanel71();
 var p=Box(body);T(p,L("Как проверить результат","How to compare"),19,white,true,6);
 T(p,L("Открой одну игру и выбери повторяемую сцену. В A панель вернёт обычные приоритеты, в B понизит приоритет подходящих фоновых программ. Файлы, ядра игры и план питания тест не меняет. Между прогонами 8 секунд. После теста вернётся исходный режим.","Use one running game and a repeatable scene. A suspends background priority changes. B lowers eligible app priorities. There is an 8 second gap. Your usual mode resumes after the test."),15,muted,false,12);
 var state=T(p,"",16,mint,true,10);var r=Row(p);
 var start=Btn(r,L("Начать A/B","Start A/B"),StartPair,true);var stop=Btn(r,L("Отменить тест","Cancel test"),()=>StopPair(L("Остановлено. Текущий замер завершится без сравнения.","Cancelled. The current sample will finish without comparison.")));
 var cfg=Btn(r,L("Изменить время","Change duration"),()=>Go(5));
 var result=Box(body);T(result,L("Последнее сравнение","Latest comparison"),19,white,true,8);
 var note=T(result,"",15,white,false,10);
 updates.Add(()=>{bool busy=e.phase!=0;state.Text=(pid==0?L("Запусти поддерживаемую игру","Start a supported game"):title)+"    ·    "+(busy?stepName71()+"    "+(hudLabel==null?"":hudLabel.Text):"2 × "+seconds+" s");start.IsEnabled=!traceBusy71&&!busy&&!e.measuring&&!arming&&pid!=0;stop.IsEnabled=busy&&e.phase!=3;cfg.IsEnabled=!busy&&!arming&&!e.measuring;note.Text=feedback62!=""?feedback62:e.Read("comparison62.txt").DefaultIfEmpty("—").Aggregate((a,b)=>a+"\n"+b);});
 Btn(result,L("Сравнить профили","Compare profiles"),()=>Go(9));}
 void StartPair(){
 if(traceBusy71||e.phase!=0||e.measuring||arming||pid==0)return;
 if(e.conflict||e.games.Count(g=>g!=null)!=1||e.workerBusy||e.samplingRam||e.layers.Count!=0){feedback62=L("Заверши другие игры, очистку и сторонние оптимизаторы.","Close other games and optimization tools first.");return;}
 winner71=-1;length=seconds;testPid=pid;affected=0;baseline=null;feedback62="";e.phase=1;invalidRun=false;left.IsEnabled=false;
 try{if(!preview)e.Balance(false);if(e.altered.Count!=0){StopPair(L("Не удалось вернуть приоритеты.","Could not reset priorities."));return;}PairWait();}catch(Exception ex){StopPair(ex.Message);}}
 void PairWait(){target=testPid;arming=true;watch.Restart();pulse.Start();Countdown();}
 void StopPair(string reason){
 if(e.phase==0)return;
 if(e.phase==3)reason+=Restore71();
 e.phase=0;left.IsEnabled=true;arming=false;e.next=DateTime.MinValue;feedback62=reason;
 try{if(!preview)e.RefreshSession();}catch{feedback62+=L("\nПроверь восстановление фоновых задач.","\nCheck background priorities.");}
 if(!e.measuring)Finish(L("Тест окончен • До и после","Test ended • A/B test"));Sync();}
 void CheckPair(){
 if(e.phase==0)return;
 if(e.conflict||pid!=testPid||e.games.Count(z=>z!=null)!=1||seconds!=length||e.layers.Count>0){StopPair(L("Изменились условия. Сравнение отменено.","Conditions changed. Test cancelled."));return;}
 if(e.phase==3&&!Match71()){StopPair("CPU affinity changed");return;}
 if(e.phase==2)affected=Math.Max(affected,e.altered.Count);}
 void PairResult(int id,double[] frames,int n){
 if(id!=testPid||pid!=id||n<30||invalidRun||!e.games.Any(g=>g!=null&&!g.HasExited&&g.Id==id)){StopPair(L("Недостаточно данных DXGI или игра закрыта.","Insufficient DXGI data or game closed."));return;}
 try{if(e.phase==3){Score71(frames,n);return;}if(e.phase==1){baseline=Calc(frames,n);e.phase=2;e.next=DateTime.MinValue;if(!preview)e.Balance(true);affected=e.altered.Count;PairWait();return;}
 string text=title+"    "+DateTime.Now.ToString("g")+"    ·    2 × "+length+" s    ·    "+L("Изменено процессов: ","Processes affected: ")+affected+"\n"+Compare62(baseline,Calc(frames,n));
 StopPair(text);if(!preview)File.WriteAllText(e.Data("comparison62.txt"),text);}catch(Exception ex){StopPair(ex.Message);}}
 [DllImport("GameMetrics.dll")]static extern int Sample62([Out]double[] values,int cap);
 int skipped62;DateTime nextLog;
 async void Trace62(){if(busy70)return;
 if(!recording||pid==0||livePid!=pid||reader==null||DateTime.UtcNow<nextLog)return;
 nextLog=DateTime.UtcNow.AddSeconds(2);
 if(currentLog==""){currentLog=e.Data("trace62-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".csv");lastLog=currentLog;}
 try{
 if(!File.Exists(currentLog))File.WriteAllText(currentLog,"game;time;fps;low1;over50ms;cpu;gpu;ram;cpuC;gpuC;frames;maxMs;otherCPU\r\n");
 double[] a=buffer80;int n=Sample62(a,a.Length);if(n<0){skipped62++;lost80++;return;}session80.Add(a,n);
 var m=n>=2?Calc(a,n):null;
 var path70=currentLog;int id70=pid;string other="";var fields=string.Join(";",new[]{title,DateTime.Now.ToString("s"),m==null?"":m[0].ToString("F1",CultureInfo.InvariantCulture),m==null?"":m[1].ToString("F1",CultureInfo.InvariantCulture),m==null?"":m[3].ToString(),val[0],val[1],val[2],sensors[1],sensors[0],n.ToString(),n>0?a.Take(n).Max().ToString("F1",CultureInfo.InvariantCulture):""});
 if(include70){busy70=true;try{other=await Task.Run(()=>Other70(id70));}finally{busy70=false;}}
 if(currentLog==path70&&recording)File.AppendAllText(path70,fields+";"+(include70?other:"")+"\r\n");
 }catch{recording=false;traceIssue=L("Запись остановлена. Проверь место на диске.","Recording stopped. Check storage.");}}
 string traceIssue="";
 string[] Logs(){try{return Directory.GetFiles(System.IO.Path.GetDirectoryName(e.config),"trace62-*.csv").OrderByDescending(f=>f).ToArray();}catch{return new string[0];}}
 void TracePage(){
 var p=Box(body);T(p,L("Запись показателей","Record metrics"),19,white,true,6);
 T(p,L("Сохраняет локальный CSV каждые 2 секунды, пока открыта поддерживаемая игра. Без видео и звука. Данные DXGI могут приходить с задержкой. Долгий кадр — свыше 50 мс.","Writes a local CSV every 2 seconds during supported games. No video or audio. DXGI delivery can lag. Slow frames exceed 50 ms."),14,muted,false,12);
 Btn(p,(include70?"✓  ":"○  ")+L("Записывать имя самого активного стороннего процесса в CSV","Include busiest other process name in local CSV"),()=>{include70=!include70;Go(19);},include70);
 var r=Row(p);Btn(r,recording?L("Остановить запись","Stop recording"):L("Включить запись","Enable recording"),()=>{if(recording)Complete80();recording=!recording;traceIssue="";currentLog="";liveFailed=false;File.WriteAllText(e.Data("trace62.ini"),recording?"1":"0");Go(19);},true);Btn(r,L("Обновить отчёт","Refresh report"),()=>Go(19));var state=T(p,"",14,mint);state.Margin=new Thickness(0,8,0,0);
 updates.Add(()=>state.Text=traceIssue!=""?traceIssue:!recording?L("Запись выключена","Recording off"):pid==0?L("Ожидание игры","Waiting for a game"):liveFailed?L("DXGI недоступен","DXGI unavailable"):title+"   ·   "+liveText);
 var logs=Logs();if(logs.Length==0)return;
 if(!logs.Contains(lastLog))lastLog=logs[0];
 var w=new WrapPanel();body.Children.Add(w);
 foreach(var name in logs.Take(6)){var f=name;Btn(w,File.GetCreationTime(name).ToString("dd.MM HH:mm"),()=>{lastLog=f;Go(19);},lastLog==name).Margin=new Thickness(0,0,7,10);}
 var selected=lastLog;var rows=File.ReadLines(selected).Skip(1).Select(z=>z.Split(';')).Where(a=>(a.Length==11||a.Length==13)&&a[1].Length>=19&&a[2]!="").ToArray();
 p=Box(body);Btn(p,L("Показать CSV в папке","Show CSV in folder"),()=>Process.Start("explorer.exe","/select,\""+selected+"\""));
 if(rows.Length==0){T(p,L("Нет данных кадров. Обнови отчёт позже.","No frames available yet. Refresh later."),15,muted);return;}
 Detail70(p,rows);
 var drops=rows.Where(a=>Number6(a[4],@"(\d+)")>0).ToArray();double count=rows.Sum(a=>Number6(a[4],@"(\d+)"));
 T(p,rows[0][0]+"     "+rows[0][1]+"   →   "+rows.Last()[1].Substring(11),16,white,true,8);
 T(p,L("Долгих кадров: ","Slow frames: ")+count+L("    ·    Интервалов с просадками: ","    ·    Affected intervals: ")+drops.Length,16,mint,true,5);
 Chart6(p,rows.Select(a=>Number6(a[2],@"([\d.]+)")).ToArray(),"FPS",accent);
 if(drops.Length==0)return;
 int high=drops.Count(a=>Number6(a[6],@"(\d+)")>=95),cpu=drops.Count(a=>Number6(a[5],@"(\d+)")>=85);
 T(p,L("Совпадения с высокой нагрузкой по интервалам","Intervals with high load")+"    GPU ≥ 95%: "+high+"    CPU ≥ 85%: "+cpu,14,muted,false,8);
 T(p,high>0?L("Повтори сцену с меньшей нагрузкой на GPU.","Repeat with lighter graphics settings."):cpu>0?L("Сравни результат с пониженным приоритетом фона.","Compare with lower background priority."):L("Явной связи с общей загрузкой нет.","No clear match with overall load."),14,white,false,8);
 T(p,L("Совпадение по времени не устанавливает причину.","Timing alone does not establish the cause."),14,muted,false,10);
 foreach(var a in drops.Reverse().Take(8))T(p,a[1].Substring(11)+"    "+a[4]+" > 50 ms    CPU "+a[5]+"    GPU "+a[6]+"    RAM "+a[7],14,muted,false,4);}
 
 void HardwarePage(){
 var p=Box(body);T(p,L("Питание во время игры","Gaming power plan"),18,white,true,6);
 T(p,L("Выбранный план применяется только к игровому и максимальному режимам при питании от сети. При штатном выходе из игры восстанавливается предыдущий план. Вручную изменённый план сохраняется.","Applies to Gaming and Maximum modes on AC power. Normal game exit restores the previous plan unless you changed it manually."),14,muted,false,12);
 var list=new WrapPanel();p.Children.Add(list);
 Btn(list,L("Оставить системный","Keep system plan"),()=>SetPlan(Guid.Empty),e.turbo==Guid.Empty);
 var storage=Box(body);T(storage,L("Накопители","Drives"),18,white,true,8);var disk=T(storage,"…",14,muted);
 var drivers=Box(body);T(drivers,L("Драйверы","Drivers"),18,white,true,6);var driver=T(drivers,"…",14,muted,false,10);
 var w=new WrapPanel();drivers.Children.Add(w);
 foreach(string vendor in new[]{"NVIDIA","AMD","Intel","Windows Update"}){
 string url=vendor=="NVIDIA"?"https://www.nvidia.com/Download/index.aspx":vendor=="AMD"?"https://www.amd.com/en/support/download/drivers.html":vendor=="Intel"?"https://www.intel.com/content/www/us/en/download-center/home.html":"ms-settings:windowsupdate";
 Btn(w,vendor,()=>Process.Start(new ProcessStartInfo(url){UseShellExecute=true}));}
 ReadHardware(list,disk,driver);}
 void SetPlan(Guid id){
 if(pid!=0||e.pending>=0||e.previous!=Guid.Empty){MessageBox.Show(L("Сначала выйди из игры.","Exit the game first."));return;}
 File.WriteAllText(e.Data("power62.txt"),id.ToString());e.turbo=id;Go(20);}
 async void ReadHardware(Panel list,TextBlock disk,TextBlock driver){
 var plans=new Dictionary<Guid,string>();var drives=new List<string>();var devices=new List<string>();
 var plansJob=Task.Run(delegate{
 try{using(var q=new ManagementObjectSearcher(@"root\cimv2\power","SELECT * FROM Win32_PowerPlan"))foreach(ManagementObject x in q.Get()){
 string s=x["InstanceID"].ToString();Guid id;if(Guid.TryParse(s.Substring(s.IndexOf('{')),out id))plans[id]=x["ElementName"].ToString();}}catch{}
 });var diskJob=Task.Run(delegate{
 var smart=new Dictionary<string,string>();
 try{using(var q=new ManagementObjectSearcher(@"root\Microsoft\Windows\Storage","SELECT * FROM MSFT_StorageReliabilityCounter"))foreach(ManagementObject x in q.Get()){
 string fields="";foreach(string field in new[]{"Temperature","Wear","PowerOnHours","ReadErrorsUncorrected","WriteErrorsUncorrected"})if(x[field]!=null)fields+="  ·  "+field+" "+x[field]+(field=="Temperature"?" °C":field=="Wear"?"%":"");smart[x["DeviceId"].ToString()]=fields;}}catch{}
 try{using(var q=new ManagementObjectSearcher(@"root\Microsoft\Windows\Storage","SELECT * FROM MSFT_PhysicalDisk"))foreach(ManagementObject x in q.Get()){
 string id=x["DeviceId"].ToString();int health=Convert.ToInt32(x["HealthStatus"]);
 drives.Add(x["FriendlyName"]+"   ·   "+(Convert.ToInt32(x["MediaType"])==4?"SSD":"Disk")+"  ·  "+(health==0?"OK":health==1?"Warning":health==2?"Unhealthy":"—")+(smart.ContainsKey(id)?smart[id]:"  ·  SMART —"));}}catch{}
 });var driverJob=Task.Run(delegate{
 try{using(var q=new ManagementObjectSearcher("SELECT DeviceName,DriverVersion,DeviceClass,DeviceID FROM Win32_PnPSignedDriver WHERE DeviceClass='DISPLAY' OR DeviceClass='NET' OR DeviceClass='SCSIADAPTER'"))foreach(ManagementObject x in q.Get()){
 if(Convert.ToString(x["DeviceID"]).StartsWith("PCI\\"))devices.Add(x["DeviceName"]+"    ·    "+x["DriverVersion"]);}}catch{}
 });
 await plansJob;foreach(var pair in plans){Guid id=pair.Key;Btn(list,pair.Value,()=>SetPlan(id),e.turbo==id);}
 await diskJob;disk.Text=drives.Count==0?L("Windows не предоставила данные о дисках.","Drive information unavailable."):string.Join("\n",drives);await driverJob;driver.Text=devices.Count==0?"—":string.Join("\n",devices);if(preview)File.WriteAllText("hw-test.txt",plans.Count+" plans, "+drives.Count+" drives, "+devices.Count+" drivers");}
 async void ExtraGames(Panel parent){
 var section=Box(parent);T(section,L("Другие игры из лаунчеров","Other launcher games"),18,white,true,6);
 var count=T(section,L("Поиск…","Looking for games…"),14,muted,false,8);var buttons=new WrapPanel();section.Children.Add(buttons);
 var games=new Dictionary<string,string>();
 await Task.Run(delegate{
 var roots=new HashSet<string>(cmp){SteamFolder()};
 try{foreach(string s in File.ReadLines(System.IO.Path.Combine(SteamFolder(),"steamapps","libraryfolders.vdf"))){var a=s.Split('"');if(a.Length>3&&a[1]=="path"&&a[3].Length>2&&a[3][1]==':')roots.Add(a[3].Replace(@"\\",@"\"));}}catch{}
 foreach(var dir in roots)try{foreach(var path in Directory.EnumerateFiles(System.IO.Path.Combine(dir,"steamapps"),"appmanifest_*.acf")){
 string id=Field(path,"appid"),name=Field(path,"name");uint number;
 if(name.Length>0&&uint.TryParse(id,out number)&&!e.targets.Take(5).Contains(id)&&id!="228980"&&Directory.Exists(System.IO.Path.Combine(dir,"steamapps","common",Field(path,"installdir"))))games["steam://rungameid/"+number]=name;}}catch{}
 try{string dir=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),@"Epic\EpicGamesLauncher\Data\Manifests");
 foreach(string path in Directory.EnumerateFiles(dir,"*.item")){var app=Field(path,"AppName");string name=Field(path,"DisplayName");
 if(app!="Sugar"&&name.Length>0&&System.Text.RegularExpressions.Regex.IsMatch(app,"^[a-zA-Z0-9_-]+$")&&Directory.Exists(Field(path,"InstallLocation")))games["com.epicgames.launcher://apps/"+app+"?action=launch&silent=true"]=name;}}catch{}
 });
 if(page!=1)return;count.Text=games.Count==0?L("Другие установки Steam и Epic не найдены.","No additional Steam or Epic installations found."):L("Только запуск через клиент. Автопрофили и измерения не применяются.","Launch only. No automatic profiles or metrics.");
 foreach(var pair in games.OrderBy(z=>z.Value)){string uri=pair.Key;Btn(buttons,"▶  "+pair.Value,()=>Process.Start(new ProcessStartInfo(uri){UseShellExecute=true})).Margin=new Thickness(0,0,6,6);}}
 void HelpPage(){
 var p=Box(body);T(p,L("Что нужно сделать?","What would you like to do?"),19,white,true,12);
 foreach(int i in new[]{1,5,18,19,4,11,13,14}){if(tier==0&&(i==11||i==13))continue;int j=i;var r=Row(p);r.Margin=new Thickness(0,0,0,7);Btn(r,Title61(j),()=>Go(j),false,185);T(r,Hint61(j),14,muted).VerticalAlignment=VerticalAlignment.Center;}
 p=Box(body);T(p,L("Сообщить об ошибке","Report an issue"),19,white,true,10);
 var data="FrameShift 8.1.9 Preview\nOS "+Environment.OSVersion.Version+"\n"+Topology()+"\nDXGI unavailable: "+liveFailed+"\nGPU counters: "+(val[1]!="—")+"\nTemperature sensor: "+(sensors[1]!="—");
 T(p,data,14,muted,false,8);var row=Row(p);Btn(row,L("Сохранить TXT","Save TXT"),()=>{var d=new SaveFileDialog{FileName="FrameShift-report.txt",Filter="Text|*.txt"};if(d.ShowDialog(this)==true)File.WriteAllText(d.FileName,data);});
 Btn(row,L("Открыть GitHub Issues","Open GitHub Issues"),()=>{var slug=e.Read("github61.txt").FirstOrDefault()??"";if(!System.Text.RegularExpressions.Regex.IsMatch(slug,@"^[a-zA-Z0-9_-]+/[a-zA-Z0-9_-][a-zA-Z0-9_.-]*$")){Go(17);return;}Process.Start(new ProcessStartInfo("https://github.com/"+slug+"/issues/new"){UseShellExecute=true});});
 T(p,L("Отчёт содержит только данные выше. Ничего не отправляется автоматически. Репозиторий задаётся в «Обмен и версии».","Only the fields above are exported. No automatic uploads. Set a repository under Share & updates."),13,muted).Margin=new Thickness(0,10,0,0);}
 bool showRam=true,showLoad=true,showFrame=true;
 string DisplayText62(bool active,bool hot,bool demo=false){
 if(demo)return (showFrame?"244 FPS     1% Low  176     4.1 ms\n":"")+(showLoad?"CPU  34%    65 °C\nGPU  81%    72 °C":"")+(showRam?"\nRAM  52%":"");
 return (hot?L("Порог температуры ","Temperature threshold ")+threshold+" °C\n":"")+(active&&showFrame?liveText+"\n":"")+
 (showLoad||hot?"CPU  "+val[0]+"    "+sensors[1]+"\nGPU  "+val[1]+"    "+sensors[0]:"")+(showRam?(showLoad||hot?"\nRAM  ":"RAM  ")+val[2]:"");}
 void EditOverlay62(Panel p){
 var r=Row(p);
 // Metric toggles
 for(int i=0;i<3;i++){int j=i;Btn(r,new[]{"FPS","CPU / GPU","RAM"}[i],()=>{if(j==0)showFrame=!showFrame;if(j==1)showLoad=!showLoad;if(j==2)showRam=!showRam;if(!showFrame&&!showLoad&&!showRam)showFrame=true;File.WriteAllText(e.Data("overlay62.txt"),(showFrame?"1":"0")+(showLoad?"1":"0")+(showRam?"1":"0"));Go(4);},new[]{showFrame,showLoad,showRam}[i]);}
 Btn(r,small81?L("Полный вид","Full"):L("Компактный вид","Compact"),()=>Action81(2));}
  static bool light,black81;
 static string Palette62(string s){
 if(black81){switch(s){case ink:case "#10131B":case "#101622":return "#000000";case card:return "#101010";case "#262D3E":case "#21293B":return "#222222";case "#323747":return "#303030";case muted:return "#BEBEBE";case white:return "#FFFFFF";}}
 if(!light)return s;
 switch(s){case ink:return "#F2F4F9";case card:return "#FFFFFF";case white:return "#152238";case muted:return "#52647D";case mint:return "#087965";case "#10131B":return "#E8EDF6";case "#262D3E":return "#DDE5F2";case "#21293B":return "#F1F4FB";case "#FFBB71":case "#FFC575":case "#FFBF78":case "#FFC17F":return "#944200";case "#5DB4FF":return "#126DC5";case "#252B38":return "#E5EAF3";default:return s;}}
 int[] order62={0,1,2};
 void Arrange62(Panel grid){
 var widgets=grid.Children.Cast<UIElement>().ToArray();grid.Children.Clear();
 foreach(int index in order62){int id=index;var item=(Border)widgets[id];grid.Children.Add(item);item.AllowDrop=true;item.ToolTip=L("Перетащи карточку на другую, чтобы поменять их местами.","Drag onto another widget to swap positions.");
 item.MouseMove+=(s,a)=>{if(a.LeftButton==System.Windows.Input.MouseButtonState.Pressed)System.Windows.DragDrop.DoDragDrop(item,new DataObject("FrameShift.Widget",id.ToString()),DragDropEffects.Move);};
 item.Drop+=(s,a)=>{int other;if(!int.TryParse(a.Data.GetData("FrameShift.Widget") as string,out other)||other<0||other>2||other==id)return;
 int first=Array.IndexOf(order62,other),second=Array.IndexOf(order62,id);order62[first]=id;order62[second]=other;try{File.WriteAllText(e.Data("order62.txt"),string.Join(",",order62));}catch{}Dispatcher.BeginInvoke(new Action(()=>Go(0)));};}}
 void Paint62(){Background=frame56.Background=B(ink);var bar=(DockPanel)((Border)frame56.Children[0]).Child;bar.Background=B("#10131B");foreach(var t in logo56.Children.OfType<TextBlock>())t.Foreground=B(white);mode56.Foreground=B(muted);foreach(var b in bar.Children.OfType<StackPanel>().SelectMany(z=>z.Children.OfType<Button>()))b.Foreground=B(white);((Border)root.Children[0]).Background=B("#10131B");ApplyLook();}
 void Appearance62(){
 var p=Box(body);T(p,L("Внешний вид","Appearance"),18,white,true,6);T(p,L("Перетаскивай карточки загрузки на главной. Компактный режим скрывает лишние блоки.","Drag usage cards on the dashboard. Compact mode hides secondary blocks."),14,muted,false,12);
 var r=Row(p);foreach(int i in new[]{0,1,2})Btn(r,i==2?"Full Black":i==1?L("Светлая","Light"):L("Тёмная","Dark"),()=>{light=i==1;black81=i==2;File.WriteAllText(e.Data("light62.ini"),i.ToString());Paint62();Go(7);},i==(black81?2:light?1:0));


 Btn(r,compact?L("Полная главная","Full dashboard"):L("Компактная главная","Compact dashboard"),()=>{compact=!compact;File.WriteAllText(e.Data("compact62.ini"),compact?"1":"0");Go(0);});}
 void Init62(){
 compact=e.Read("compact62.ini").FirstOrDefault()=="1";string seq=e.Read("order62.txt").FirstOrDefault();
 if(seq!=null&&System.Text.RegularExpressions.Regex.IsMatch(seq,"^[0-2],[0-2],[0-2]$")&&seq.Distinct().Count()==4)order62=seq.Split(',').Select(int.Parse).ToArray();
 recording=e.Read("trace62.ini").FirstOrDefault()=="1";var f=e.Read("overlay62.txt").FirstOrDefault();if(f!=null&&f.Length==3){showFrame=f[0]=='1';showLoad=f[1]=='1';showRam=f[2]=='1';}
 Guid id;if(Guid.TryParse(e.Read("power62.txt").FirstOrDefault(),out id))e.turbo=id;}
 }
}
