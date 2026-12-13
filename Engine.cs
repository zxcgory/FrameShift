using System.ServiceProcess;using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
partial class GamePanel:Form { Shell ui;
 string[] titles={"Counter-Strike 2","Dota 2","PUBG","Apex Legends","Deadlock","VALORANT","Rocket League","DON'T SCREAM"};
 string[] names={"cs2","dota2","TslGame","r5apex_dx12","deadlock","VALORANT-Win64-Shipping","RocketLeague","DontScream-Win64-Shipping"};
 string[] targets={"730","570","578080","1172470","1422450",Path.Combine(Path.GetPathRoot(Environment.SystemDirectory),@"Riot Games\Riot Client\RiotClientServices.exe"),"com.epicgames.launcher://apps/Sugar?action=launch&silent=true",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Dont_Scream.exe")};
 static long[] masks=new long[5];
 ComboBox[] choices=new ComboBox[8]; Label[] states=new Label[8]; Button[] starts=new Button[8];
 Process[] games=new Process[8]; long[] original=new long[8],last=new long[8];
 Label mode,note; int pending=-1; DateTime until; bool busy;
 string config=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GameModeDesktop","profiles.txt");
 Color dark=Color.FromArgb(17,23,34),muted=Color.FromArgb(171,187,209),mint=Color.FromArgb(91,229,191);
 T Add<T>(string text,int x,int y,int w,int h) where T:Control,new(){
 var c=new T(); c.SetBounds(x,y,w,h); c.Text=text; c.ForeColor=ForeColor; Controls.Add(c);
 var b=c as Button;if(b!=null){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=Color.FromArgb(43,58,79);b.Cursor=Cursors.Hand;}
 var l=c as Label;if(l!=null)l.TextAlign=ContentAlignment.MiddleLeft;return c;
 }
 void Open(string path,string args){
 try{Process.Start(new ProcessStartInfo(path,args){UseShellExecute=true});}
 catch(Exception e){pending=-1;Tell("Не удалось выполнить действие",e.Message);}
 }
 

 [DllImport("GameMetrics.dll")] static extern int Stats([Out]double[] ram);
 [DllImport("GameMetrics.dll")] static extern int Gpu(out int temp);
 [DllImport("GameMetrics.dll")] static extern int Measure812(int pid,[Out] double[] gaps,out int used,int seconds,int cap);
 [DllImport("GameMetrics.dll")] static extern int Manual813(int pid,[Out] double[] gaps,out int used,int cap,[Out] double[] stats);
 [DllImport("powrprof.dll")]static extern uint PowerGetActiveScheme(IntPtr root,out IntPtr ptr);
 [DllImport("powrprof.dll")]static extern uint PowerSetActiveScheme(IntPtr root,ref Guid id);
 [DllImport("kernel32.dll")]static extern IntPtr LocalFree(IntPtr p);
 Guid turbo=Guid.Empty,previous=Guid.Empty;
 Guid Current(){IntPtr p;if(PowerGetActiveScheme(IntPtr.Zero,out p)!=0)return Guid.Empty;try{return (Guid)Marshal.PtrToStructure(p,typeof(Guid));}finally{LocalFree(p);}}
 string Power(bool need){
 var current=Current();
 if(!need&&previous!=Guid.Empty){if(current==turbo&&PowerSetActiveScheme(IntPtr.Zero,ref previous)!=0)return "Ошибка возврата питания";previous=Guid.Empty;try{File.Delete(Data("power-undo80.txt"));}catch{}current=Current();}
 if(turbo!=Guid.Empty&&need&&current!=turbo&&previous==Guid.Empty&&current!=Guid.Empty&&SystemInformation.PowerStatus.PowerLineStatus==PowerLineStatus.Online){
 try{Write80("power-undo80.txt",new[]{current.ToString(),turbo.ToString()});}catch{return "Ошибка журнала";}if(PowerSetActiveScheme(IntPtr.Zero,ref turbo)==0){previous=current;current=Current();}}
 return current==turbo&&turbo!=Guid.Empty?"Игровой план":current==Guid.Empty?"Нет данных":"Системный план";
 }
 ComboBox[] levels=new ComboBox[8];Button[] edit=new Button[8];
 HashSet<string>[] keep=new HashSet<string>[8];
 bool[] asked=new bool[8];bool measuring;
 Label monitor,scheme,feedback;Button measure;
 string file{get{return Path.Combine(Path.GetDirectoryName(config),"keep-modes.txt");}}
 void WriteModes(){if(busy)return;try{var lines=new string[8];for(int i=0;i<8;i++)lines[i]=levels[i].SelectedIndex+"|"+string.Join("|",keep[i]);File.WriteAllLines(file,lines);}catch(Exception e){Tell("Не удалось выполнить действие",e.Message);}}
 void Style(ComboBox c){
 c.DrawMode=DrawMode.OwnerDrawFixed;c.ItemHeight=23;c.DrawItem+=delegate(object sender,DrawItemEventArgs e){
 if(e.Index<0)return;var rect=e.Bounds;
 using(var brush=new SolidBrush((e.State&DrawItemState.Selected)!=0&&c.DroppedDown?Color.FromArgb(21,101,90):c.BackColor))e.Graphics.FillRectangle(brush,rect);
 rect.X+=4;TextRenderer.DrawText(e.Graphics,c.Items[e.Index].ToString(),c.Font,rect,Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis);};
 }
 void Row(int k,int y,string[] data){
 var c=levels[k]=Add<ComboBox>("",398,y+4,170,30);c.DropDownStyle=ComboBoxStyle.DropDownList;c.FlatStyle=FlatStyle.Flat;c.BackColor=Color.FromArgb(38,45,62);Style(c);
 c.Items.AddRange(new string[]{"Обычный","Игровой","Максимальный"});
 string[] x=k<data.Length?data[k].Split('|'):new string[]{"1"};int n;
 c.SelectedIndex=int.TryParse(x[0],out n)&&n>=0&&n<=2?n:1;
 keep[k]=new HashSet<string>(x.Skip(1).Where(item=>item.Length>0),cmp);
 edit[k]=Add<Button>("Фон",578,y,63,34);edit[k].Click+=delegate{Options(k);};
 c.SelectedIndexChanged+=delegate{asked[k]=false;next=DateTime.MinValue;WriteModes();if(!busy)Check();};
 }
 static readonly StringComparer cmp=StringComparer.OrdinalIgnoreCase;
 static readonly string[] safe={"GamePanel","CS2Launcher","CS2Affinity","explorer","steam","steamwebhelper","Discord","zen","chrome","msedge","firefox","opera","brave","browser","vivaldi","Happ","winws","winws2","EpicGamesLauncher","Battle.net","EADesktop","vgtray","NVIDIA Overlay","obs64","cmd","pwsh","powershell","WindowsTerminal","conhost","ApplicationFrameHost","TextInputHost","msedgewebview2","GameBar","GameBarFTServer","ShellExperienceHost","SearchHost","RuntimeBroker","Widgets","taskmgr","SystemSettings","Dont_Scream"};
 bool Locked(string n){
 return Block72(n)||safe.Contains(n,cmp)||names.Contains(n,cmp)||new[]{"discord","riot","faceit","easyanticheat","battleye","BEService","asus","armoury","nvidia","nvcontainer","codex","epicwebhelper","Attack Shark","AJAZZ","vgc","Razer","Ubisoft","GOG Galaxy","anticheat"}.Any(prefix=>n.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
 }
 bool Window(Process p){
 try{
 if(p.SessionId!=session||p.MainWindowHandle==IntPtr.Zero||p.ProcessName=="GamePanel"||p.ProcessName=="GamePanelRAM"||p.ProcessName=="GameStudio"||p.ProcessName=="GameHome"||p.ProcessName=="GameMode"||p.HasExited)return false;
 string path=p.MainModule.FileName;
 return !path.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows)+@"\",StringComparison.OrdinalIgnoreCase);
 }catch{return false;}
 }
 List<Process> Snapshot(){
 var result=new List<Process>();
 foreach(var p in Process.GetProcesses()){
 try{if(Window(p)){result.Add(p);continue;}}catch{}
 p.Dispose();
 }return result;
 }
 void Options(int k){
 var f=Layer(650,590);
 var head=new Label{Text="Оставить открытыми",Left=24,Top=17,Width=590,Height=40,Font=new Font("Segoe UI",18,FontStyle.Bold)};
 var desc=new Label{Text="Поставь галочки у нужных процессов. Остальным приложениям с окнами панель предложит закрыться после твоего подтверждения при запуске игры.",Left=26,Top=67,Width=598,Height=55};
 var list=new CheckedListBox{Left=26,Top=129,Width=598,Height=246,BackColor=Color.FromArgb(38,45,62),ForeColor=Color.White,BorderStyle=BorderStyle.None,CheckOnClick=true,Font=new Font("Segoe UI",12),HorizontalScrollbar=true};
 var info=new Label{Left=26,Top=416,Width=600,Height=99,ForeColor=mint,AutoEllipsis=true};
 var ok=new Button{Text="Сохранить",Left=455,Top=524,Width=169,Height=42,BackColor=mint,ForeColor=dark,FlatStyle=FlatStyle.Flat};
 var cancel=new Button{Text="Отмена",Left=306,Top=524,Width=132,Height=42,FlatStyle=FlatStyle.Flat};
 var reload=new Button{Text="Обновить список",Left=26,Top=524,Width=174,Height=42,FlatStyle=FlatStyle.Flat};
 var summary=new Label{Left=26,Top=376,Width=600,Height=35,ForeColor=muted};
 var draft=new HashSet<string>(keep[k],cmp);
 Action collect=delegate{for(int j=0;j<list.Items.Count;j++){string key=list.Items[j].ToString().Split('|')[0].Trim();if(list.GetItemChecked(j))draft.Add(key);else draft.Remove(key);}};
 Action refresh=delegate{
 collect();list.Items.Clear();
 var windows=Snapshot();var pinned=new List<string>();var present=new HashSet<string>(cmp);
 try{
 foreach(var g in windows.GroupBy(p=>p.ProcessName,cmp).OrderBy(g=>g.Key)){
 string n=g.Key;present.Add(n);
 if(Locked(n)||!Quiet(n)){pinned.Add(n);continue;}
 list.Items.Add(n+"   |   "+g.Count()+" окн.   ·   "+g.Sum(p=>p.WorkingSet64)/1048576+" МБ",draft.Contains(n));
 }
 foreach(var n in draft.Where(n=>!present.Contains(n)&&!Locked(n)).OrderBy(n=>n))list.Items.Add(n+"   |   сейчас не запущен",true);
 }catch{summary.Text="Список изменился. Нажми «Обновить список».";}
 finally{foreach(var p in windows)p.Dispose();}
 summary.Text=list.Items.Count==0?"Нет доступных окон. Открой приложение и обнови список.":"Список сохраняется для "+titles[k]+". Нажми на строку для выбора.";
 info.Text="Защищены: Discord, браузеры, игра, клиенты игр, звук и системные процессы. Безоконные процессы не завершаются."+(pinned.Count>0?"\nСейчас под защитой: "+string.Join(", ",pinned):"");
 };
 reload.Click+=delegate{refresh();};refresh();
 f.Controls.AddRange(new Control[]{head,desc,list,info,ok,cancel,reload,summary});cancel.Click+=delegate{Pop();};ok.Click+=delegate{collect();keep[k]=draft;WriteModes();asked[k]=false;Pop();Check();};
 }
 bool Quiet(string app){
 try{var sound=Sound72(LiveRule80(app)==5);if(sound==null||Block72(app)||sound.Any(s=>Related72(s,app)))return false;

 return true;}catch{return false;}
 }
 bool Eligible(Process p,int k){
 try{
 if(!Window(p))return false;
 string n=p.ProcessName;
 return AllowClose80(k,n)&&!Locked(n)&&!keep[k].Contains(n)&&!Enumerable.Range(0,8).Any(i=>games[i]!=null&&keep[i].Contains(n))&&Quiet(n);
 }catch{return false;}
 }
 void Offer(int k){
 asked[k]=true;
 var windows=Snapshot();var targets=windows.Where(p=>Eligible(p,k)).ToList();
 foreach(var p in windows)if(!targets.Contains(p))p.Dispose();
 if(targets.Count==0){feedback.Text="Все доступные окна сохранены или защищены.";return;}
 string msg="Закрыть эти приложения для "+titles[k]+"?\n\n"+string.Join("\n",targets.GroupBy(p=>p.ProcessName,cmp).Select(g=>"•  "+g.Key+"  ("+g.Count()+")"))+"\n\nСохраните работу. После игры окна не откроются заново.";
 Action release=delegate{foreach(var p in targets)p.Dispose();};
 var originalGame=games[k];
 Ask("Правила приложений",msg,"Закрыть окна",delegate{
 int sent=0;
 foreach(var p in targets)try{if(games[k]!=originalGame||originalGame.HasExited)break;if(Eligible(p,k)&&p.CloseMainWindow())sent++;}catch{}
 release();feedback.Text="Запросов на закрытие: "+sent;Log(feedback.Text);},release);
 }
 string Data(string name){return Path.Combine(Path.GetDirectoryName(config),name);}
 string[] Read(string name){try{return File.ReadAllLines(Data(name));}catch{return new string[0];}}
 void Log(string text){try{File.AppendAllText(Data("events.log"),DateTime.Now.ToString("dd.MM HH:mm:ss")+"   "+text+Environment.NewLine);}catch{}}
 static bool Exists(string n){var a=Process.GetProcessesByName(n);foreach(var p in a)p.Dispose();return a.Length>0;}
 bool Playing(){return pending>=0||names.Any(n=>Exists(n));}
 bool OtherManager(){return Exists("RazerCortex")||Exists("RazerCortex.Shell");}
 bool conflict;DateTime detect;Label alert;
 string[] svcNames={"WSearch","MapsBroker","WMPNetworkSvc","YandexBrowserService","Spooler"};
 string[] svcText={"Поиск файлов может замедлиться","Доступ к скачанным картам","Общий доступ к медиатеке Windows","Обновление Яндекс Браузера","Печать, включая PDF"};
 HashSet<string> opted=new HashSet<string>(),stopped=new HashSet<string>(),tried=new HashSet<string>();
 bool stayAwake,holding;
 [DllImport("kernel32.dll")]static extern uint SetThreadExecutionState(uint flags);
 void LoadTools(){
 var a=Read("windows-options.txt");chosen819=Choices819(a);load817=!a.Contains("always-stop");auto818=a.Contains("auto-search");opted.UnionWith(a.Intersect(svcNames));stayAwake=a.Contains("awake");
 stopped.UnionWith(Read("resume.txt").Intersect(svcNames));RestoreServices();
 }
 DateTime retry819;
 void StoreResume(){var file=Data("resume.txt");var tmp=file+"."+Guid.NewGuid().ToString("N");try{File.WriteAllLines(tmp,stopped);if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);}finally{if(File.Exists(tmp))File.Delete(tmp);}}
 void RestoreServices(){retry819=DateTime.UtcNow.AddSeconds(45);
 foreach(string n in stopped.ToArray())try{
 using(var s=new ServiceController(n)){
 if(s.Status==ServiceControllerStatus.StopPending)s.WaitForStatus(ServiceControllerStatus.Stopped,TimeSpan.FromSeconds(4));
 if(s.Status==ServiceControllerStatus.Stopped)s.Start();
 s.WaitForStatus(ServiceControllerStatus.Running,TimeSpan.FromSeconds(5));
 stopped.Remove(n);StoreResume();Log(n+"  •  служба снова запущена");}
 }catch(Exception e){Log(n+"  •  возврат не завершён: "+e.Message);}
 }
 bool wasMax,load817=true;
 bool auto818;
 int generation818;
 Label live818;
 string state818="Ожидание максимального профиля";
 Dictionary<string,int> high818=new Dictionary<string,int>();
 static bool Sustained818(Dictionary<string,int> prior,string name,Load817 value){
 int last;
 if(value==null||!value.Busy){prior.Remove(name);return false;}
 bool repeat=prior.TryGetValue(name,out last)&&last==value.id;
 prior[name]=value.id;return repeat;}
 static readonly string[] candidates819={"WSearch","MapsBroker","WMPNetworkSvc","Spooler"};
 string[] chosen819={"WSearch"};
 static string[] Choices819(string[] config){
 return config.Contains("rules819")?candidates819.Where(k=>config.Contains("watch:"+k)).ToArray():new[]{"WSearch"};}
 static bool Empty819(string scope,string sql){
 using(var query=new System.Management.ManagementObjectSearcher(scope,sql))
 using(var rows=query.Get())return rows.Count==0;}
 static bool Allowed819(string name,int pid){
 if(pid<=0||!candidates819.Contains(name))return false;
 try{
 int actual;if(!Hosts817(new[]{name}).TryGetValue(name,out actual)||actual!=pid)return false;
 string sys=Environment.SystemDirectory;
 string file=name=="MapsBroker"?"svchost.exe":name=="Spooler"?"spoolsv.exe":"SearchIndexer.exe";
 string expected=name=="WMPNetworkSvc"?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Windows Media Player","wmpnetwk.exe"):Path.Combine(sys,file);
 using(var p=Process.GetProcessById(pid)){
 if(!string.Equals(p.MainModule.FileName,expected,StringComparison.OrdinalIgnoreCase))return false;}
 if(name=="MapsBroker"){
 var dll=Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\MapsBroker\Parameters","ServiceDll",null) as string;
 return string.Equals(dll,Path.Combine(sys,"moshost.dll"),StringComparison.OrdinalIgnoreCase)&&!Exists("Maps")&&!Exists("WindowsMaps");}
 if(name=="WMPNetworkSvc")return !Exists("wmplayer")&&!Exists("Microsoft.Media.Player")&&
 Empty819(@"root\StandardCimv2","SELECT OwningProcess FROM MSFT_NetTCPConnection WHERE OwningProcess="+pid+" AND State<>2");
 if(name=="Spooler")return !Exists("PrintDialog")&&!Exists("PrintIsolationHost")&&!Exists("splwow64")&&
 Empty819(@"root\cimv2","SELECT Name FROM Win32_Printer WHERE Shared=True OR Network=True")&&
 Empty819(@"root\cimv2","SELECT Name FROM Win32_PrintJob");
 return name=="WSearch";
 }catch{return false;}}
 static bool Index818(string name,int pid){
 if(name!="WSearch"||pid<=0)return false;
 try{using(var p=Process.GetProcessById(pid)){
 return string.Equals(p.MainModule.FileName,Path.Combine(Environment.SystemDirectory,"SearchIndexer.exe"),StringComparison.OrdinalIgnoreCase);
 }}catch{return false;}}
 void Status818(string text){state818=text;if(live818!=null&&!live818.IsDisposed)live818.Text=text;}
 async void Watch818(string[] names,int generation){
 try{
 while(generation==generation818&&!IsDisposed){
 var readings=await System.Threading.Tasks.Task.Run(()=>Check817(names));
 if(generation!=generation818||IsDisposed||!wasMax||conflict)return;
 if(!games.Any(g=>g!=null&&!g.HasExited)||OtherManager()){high818.Clear();continue;}
 var messages=new List<string>();
 foreach(string name in names){
 if(stopped.Contains(name)){messages.Add(name+" · приостановлена");continue;}
 Load817 reading;readings.TryGetValue(name,out reading);
 bool sustained=Sustained818(high818,name,reading);
 if(reading==null){messages.Add(name+" · нет отдельного процесса или данных");continue;}
 messages.Add(name+string.Format("  {0:0.00}% CPU · {1:0.00} МБ/с",reading.cpu,reading.io)+(reading.Busy?" ↑":""));
 if(!sustained||tried.Contains(name))continue;
 if(auto818||name=="Spooler"){
 bool allowed=await System.Threading.Tasks.Task.Run(()=>Allowed819(name,-reading.id));
 if(generation!=generation818||IsDisposed||!wasMax||conflict||!games.Any(g=>g!=null&&!g.HasExited))return;
 if(!allowed){high818.Remove(name);messages.Add("Пропуск · занято или нет данных");continue;}}
 if(!auto818&&!opted.Contains(name))continue;
 Pause818(name);if(!stopped.Contains(name)&&tried.Contains(name))messages.Add("Пропуск · проверьте права и журнал");
 }
 Status818(string.Join("    ",messages));
 }
 }catch(Exception ex){if(generation==generation818&&!IsDisposed){Status818("Проверка служб прервана");Log("Службы · "+ex.Message);}}}
 void Pause818(string n){
 if(stopped.Contains(n)||tried.Contains(n))return;
 try{using(var s=new ServiceController(n)){
 if(s.Status!=ServiceControllerStatus.Running||!s.CanStop||s.DependentServices.Any(d=>d.Status!=ServiceControllerStatus.Stopped)||(n=="YandexBrowserService"&&Exists("browser")))return;
 tried.Add(n);stopped.Add(n);
 try{StoreResume();StopOne(s);}catch{stopped.Remove(n);StoreResume();throw;}
 Log(n+"  •  запрошена остановка до выхода из игры");
 }}catch(Exception ex){Log(n+"  •  "+ex.Message);}}
 class Load817{public int id;public double cpu,io;public bool Busy{get{return cpu>=1||io>=5;}}}
 static Dictionary<string,int> Hosts817(string[] names){
 var map=new Dictionary<string,int>();var seen=new HashSet<int>();
 using(var q=new System.Management.ManagementObjectSearcher("SELECT Name,ProcessId FROM Win32_Service WHERE State='Running'"))
 using(var rows=q.Get())foreach(System.Management.ManagementObject row in rows){
 int id=Convert.ToInt32(row["ProcessId"]);string name=(string)row["Name"];
 if(id<=0)continue;
 if(!seen.Add(id)){foreach(var key in map.Keys.Where(k=>map[k]==id).ToArray())map.Remove(key);continue;}
 if(names.Contains(name))map[name]=id;}
 return map;}
 [StructLayout(LayoutKind.Sequential)]struct Bytes817{public ulong reads,writes,other,input,output,extra;}
 [DllImport("kernel32.dll",EntryPoint="GetProcessIoCounters")]static extern bool Io817(IntPtr h,out Bytes817 counters);
 [DllImport("kernel32.dll",EntryPoint="OpenProcess")]static extern Microsoft.Win32.SafeHandles.SafeProcessHandle Query817(int access,bool inherit,int id);
 static Dictionary<string,Load817> Check817(string[] names){
 var result=new Dictionary<string,Load817>();
 try{
 var hosts=Hosts817(names);var watch=Stopwatch.StartNew();
 for(int step=0;step<2;step++){
 if(step==1){Thread.Sleep(6000);hosts=Hosts817(names);}
 foreach(var item in hosts)try{using(var proc=Process.GetProcessById(item.Value)){
 Bytes817 counts;using(var h=Query817(0x1000,false,item.Value))if(h.IsInvalid||!Io817(h.DangerousGetHandle(),out counts))continue;
 double cpu=proc.TotalProcessorTime.TotalSeconds,io=(counts.input+counts.output)/1048576.0;
 if(step==0)result[item.Key]=new Load817{id=item.Value,cpu=cpu,io=io};
 else{Load817 start;if(!result.TryGetValue(item.Key,out start)||start.id!=item.Value)continue;
 double dt=watch.Elapsed.TotalSeconds;
 start.cpu=100*(cpu-start.cpu)/dt/Environment.ProcessorCount;start.io=(io-start.io)/dt;start.id=-item.Value;}
 }}catch{}
 }
 return result.Where(x=>x.Value.id<0).ToDictionary(x=>x.Key,x=>x.Value);
 }catch{return new Dictionary<string,Load817>();}}

 void ApplyWindows(bool enabled,bool maximum){
 if(DateTime.Now>=detect){detect=DateTime.Now.AddSeconds(6);conflict=OtherManager();}
 bool hold=stayAwake&&enabled&&SystemInformation.PowerStatus.PowerLineStatus==PowerLineStatus.Online;
 if(holding!=hold&&SetThreadExecutionState(hold?0x80000001u:0x80000000u)!=0)holding=hold;
 bool act=maximum&&!conflict;
 if(!act&&wasMax){generation818++;high818.Clear();RestoreServices();tried.Clear();Status818("Ожидание максимального профиля");}
 if(!act&&stopped.Count>0&&DateTime.UtcNow>=retry819)RestoreServices();
 bool first818=act&&!wasMax;wasMax=act;
 if(first818){
 var names818=auto818?chosen819:opted.ToArray();
 if(names818.Length>0&&(auto818||load817)){Status818("Идёт проверка нагрузки…");Watch818(names818,++generation818);}
 else foreach(var n in names818)if(n!="Spooler")Pause818(n);
 }
 alert.Text=stopped.Count>0&&!act?"Проверь восстановление служб в разделе «Система»":conflict?"смена плана и остановка служб заблокированы":holding?"Сон Windows отложен на время игры":"Игровые профили";
 alert.ForeColor=conflict||stopped.Count>0&&!act?Color.FromArgb(255,199,112):muted;
 }
 void EndTools(){
 generation818++;wasMax=false;
 if(holding)SetThreadExecutionState(0x80000000u);
 RestoreServices();if(stopped.Count>0)MessageBox.Show("Не удалось восстановить: "+string.Join(", ",stopped)+". Повтор при следующем запуске панели.");
 }
 static string Graph815(double[] a,int n,double[] stats){
 int size=Math.Min(n,120);var peaks=new int[size];bool sparse=stats[5]>1;long slow=0;
 for(int i=0;i<n;i++){int j=(int)((long)i*size/n);peaks[j]=Math.Max(peaks[j],(int)Math.Min(int.MaxValue,Math.Round(a[i]*10)));if(a[i]>50)slow++;}
 return "@815 "+(sparse?(long)stats[2]:slow)+" "+(sparse?"1":"0")+" "+string.Join(" ",peaks);}
 void Sample(int seconds=30){
 int ix=Array.FindIndex(games,g=>g!=null&&!g.HasExited);if(ix<0||measuring)return;
 cancelled81=false;ResetBench();int testing=phase;int id=games[ix].Id;string profile=titles[ix]+"  •  "+seconds+" с  •  "+choices[ix].Text+"  •  "+levels[ix].Text+(tune.Checked?"  •  фон ↓":"")+(split.Checked?"  •  L3":"");
 measuring=true;measure.Enabled=false;measure.Text="Запись FPS…";
 new Thread(new ThreadStart(delegate{
 var stats=new double[6];var elapsed813=System.Diagnostics.Stopwatch.StartNew();
  int n=0,f=-1;var a=new double[Math.Max(1200000,seconds*1200)];try{f=seconds==0?Manual813(id,a,out n,a.Length,stats):Measure812(id,a,out n,seconds,a.Length);}catch{}
 if(seconds==0)profile=profile.Replace("•  0 с  •","•  "+(int)elapsed813.Elapsed.TotalSeconds+" с  •");
 if(cancelled81)n=0;
 string result=cancelled81?"Отменено":f==-812?"Буфер заполнен. Сократите замер.":f<0?"Счётчик недоступен":n<30?"Мало кадров DXGI для оценки":Summary(a,n);
 if(seconds==0&&f>=0&&n>=30){if(stats[5]>1)result=string.Format("FPS {0:F1}   /   1% Low {1:F1}   /   кадр {2:F2} мс   /   P99 {3:F2} мс",1000*stats[0]/stats[1],1000/stats[4],stats[1]/stats[0],stats[3]);}
 if(testing==0&&!preview&&n>=30)try{File.AppendAllText(Data("benchmarks.log"),DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")+"   "+profile+"\r\n"+result+"\r\n"+Graph815(a,n,stats)+"\r\n\r\n");}catch{result+="  •  запись не удалась";}
 try{BeginInvoke((Action)delegate{measuring=false;if(ui!=null&&!cancelled81)ui.Report(id,result,a,n,stats);measure.Text="Замер FPS";feedback.Text=result;if(pageId==6&&layers.Count==0)Route(6);});}catch{}
 })).Start();
 }
 static string Summary(double[] a,int n){
 var v=a.Take(n).OrderByDescending(x=>x).ToArray();
 return string.Format("FPS {0:F1}   /   1% Low {1:F1}   /   кадр {2:F2} мс   /   P99 {3:F2} мс",1000/v.Average(),1000/v.Take((n+99)/100).Average(),v.Average(),v[n/100]);
 }
 
 Button Btn(Control parent,string label,int x,int y,int w,Action run){
 var b=new Button{Text=label,Left=x,Top=y,Width=w,Height=38,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(38,45,62),ForeColor=Color.White,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;Round(b,19);b.Font=new Font("Segoe UI Semibold",10);
 b.Click+=delegate{try{run();}catch(Exception e){Tell("Не удалось выполнить действие",e.Message);}};parent.Controls.Add(b);return b;
 }
 Label Caption(Control c,string text,int y,int height){
 var l=new Label{Text=text,Left=24,Top=y,Width=908,Height=height,ForeColor=muted,TextAlign=ContentAlignment.MiddleLeft};c.Controls.Add(l);return l;
 }
 ListView Grid(Control c,int y,int height,bool checks,params string[] cols){
 var v=new ListView{Left=24,Top=y,Width=900,Height=height,View=View.Details,FullRowSelect=true,GridLines=false,BackColor=Color.FromArgb(38,45,62),ForeColor=Color.White,CheckBoxes=checks,BorderStyle=BorderStyle.None,ShowItemToolTips=true,HideSelection=false};
 foreach(string col in cols){var p=col.Split('|');v.Columns.Add(p[0],int.Parse(p[1]));}c.Controls.Add(v);return v;
 }
 Panel sheet;
 List<Entry> scan=new List<Entry>();
 HashSet<Entry> selectedFiles=new HashSet<Entry>();
 string[] sections={"Временные файлы","Старые журналы","Отчёты о сбоях"};
 string[] hints={"Файлы программ старше 7 дней и Windows старше 14 дней.","Записи Steam, Discord, Epic и npm старше 14 дней.","Старше 30 дней. Сохраните их для диагностики ошибок."};
 static string VolumeText(long size){
 return size>=1073741824? (size/1073741824.0).ToString("0.#")+" ГБ":size>=1048576?(size/1048576.0).ToString("0.#")+" МБ":size>0?Math.Ceiling(size/1024.0)+" КБ":"0 МБ";
 }
 static int Bucket(Entry e){return e.mask==".tmp"?0:e.mask==".dmp"?2:1;}
 Label Txt(Control parent,string s,int x,int y,int w,int h,int pt,Color color,bool bold=false){
 var l=new Label{Text=s,Left=x,Top=y,Width=w,Height=h,ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Segoe UI",pt,bold?FontStyle.Bold:FontStyle.Regular),AutoEllipsis=true};parent.Controls.Add(l);return l;
 }
 Panel Tile(Control parent,int x,int y,int w,int h){
 var p=new Smooth{Left=x,Top=y,Width=w,Height=h,BackColor=surface};parent.Controls.Add(p);Round(p,24);return p;
 }
 Button ActionBtn(Control parent,string text,int x,int y,int width,Action run,bool primary=false){
 var b=Btn(parent,text,x,y,width,run);b.BackColor=primary&&ui!=null?ui.Primary():Color.FromArgb(38,45,62);b.ForeColor=Color.White;b.Font=new Font("Segoe UI",10,FontStyle.Bold);return b;
 }
 void ToolsUI(){ShowTools(0);}
 
 class Smooth:Panel{public Smooth(){DoubleBuffered=true;ResizeRedraw=true;}}
 Panel desk,rail;Button[] nav=new Button[6];int pageId=-1;
 Color ink=Color.FromArgb(12,16,24),blue=Color.FromArgb(130,159,255);
 Label[] metrics=new Label[3];Panel[] meters=new Panel[3];double[] values=new double[3];
 void Round(Control c,int rad=14){
 Action apply=delegate{
 if(c.Width<=rad||c.Height<=rad)return;
 using(var pp=new System.Drawing.Drawing2D.GraphicsPath()){
 int w=c.Width,h=c.Height;pp.AddArc(0,0,rad,rad,180,90);pp.AddArc(w-rad,0,rad,rad,270,90);pp.AddArc(w-rad,h-rad,rad,rad,0,90);pp.AddArc(0,h-rad,rad,rad,90,90);pp.CloseFigure();
 var prev=c.Region;c.Region=new Region(pp);if(prev!=null)prev.Dispose();}
 };apply();c.SizeChanged+=delegate{apply();};
 }
 void MarkPage(int id){
 pageId=id;
 desk.Visible=id==-1;sheet.Visible=id!=-1;
 int[] links={-1,2,1,6,0,8};
 for(int i=0;i<nav.Length;i++)if(nav[i]!=null){
 bool current=id==links[i]||i==4&&(id==3||id==4||id==5||id==7);
 nav[i].BackColor=current?Color.FromArgb(32,59,61):rail.BackColor;nav[i].ForeColor=current?accent:Color.FromArgb(179,191,209);}
 }
 void Dashboard(){MarkPage(-1);UpdateHome();}
 Panel Layer(int width,int height){if(ui!=null)ui.Embed(-1);
 var mask=new Panel{Bounds=new Rectangle(0,0,ClientSize.Width,ClientSize.Height),BackColor=ink,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom,AutoScroll=true};
 Controls.Add(mask);mask.BringToFront();
 var box=Tile(mask,Math.Max(12,(mask.Width-width)/2),Math.Max(12,(mask.Height-height)/2),width,height);
 mask.Tag=box;layers.Push(mask);mask.TabIndex=0;
 foreach(Control c in Controls)if(c!=mask)c.Enabled=false;
 return box;
 }
 Stack<Panel> layers=new Stack<Panel>();
 void Pop(){
 if(layers.Count==0)return;
 var layer=layers.Pop();layer.Dispose();if(layers.Count==0&&ui!=null)ui.After();
 if(layers.Count>0)layers.Peek().Enabled=true;
 else foreach(Control c in Controls)if(c==rail||c==desk||c==sheet)c.Enabled=true;
 }
 void Ask(string title,string message,string yes,Action accept,Action decline=null){
 var f=Layer(690,408);
 Txt(f,title,30,17,630,56,17,Color.White,true);
 f.Controls.Add(new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,Text=message.Replace("\r","").Replace("\n","\r\n"),BackColor=surface,ForeColor=Color.White,Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.None,Left=32,Top=92,Width=628,Height=213});
 ActionBtn(f,"Отмена",246,338,164,delegate{Pop();if(decline!=null)decline();});
 ActionBtn(f,yes,426,338,230,delegate{Pop();accept();},true);
 }
 void Tell(string title,string message){
 var f=Layer(640,266);Txt(f,title,29,18,582,57,17,Color.White,true);Txt(f,message,30,75,578,111,11,muted);
 ActionBtn(f,"Понятно",420,198,181,Pop,true);
 }
 void ShowTools(int tab){if(tab==0||tab==1){scan=Inventory();selectedFiles.Clear();}Route(tab);}
 void ReadMeters(int cpu,int gpu,int temp,double[] m){
 if(metrics[0]==null)return;
 samples.Enqueue(m[1]>0?1-m[0]/m[1]:0);while(samples.Count>24)samples.Dequeue();if(chart!=null&&!chart.IsDisposed)chart.Invalidate();
 double used=m[1]-m[0];values[0]=cpu;values[1]=Math.Max(0,gpu);values[2]=m[1]>0?100*used/m[1]:0;
 metrics[0].Text=cpu+" %";metrics[1].Text=gpu<0?"Нет данных":gpu+" %    "+temp+" °C";metrics[2].Text=used.ToString("F1")+" / "+m[1].ToString("F1")+" ГБ";
 foreach(var b in meters)b.Invalidate();if(pageId==2)UpdateMemory(m);
 }
 void BuildHome(int initial){
 rail=new Smooth{BackColor=Color.FromArgb(17,23,34),Width=225,Height=704};Controls.Add(rail);
 desk=new Smooth{Left=225,Width=950,Height=704,BackColor=ink};Controls.Add(desk);
 sheet=new Smooth{Left=225,Top=13,Width=950,Height=675,BackColor=ink,Visible=false};Controls.Add(sheet);
 var logo=Txt(rail,"G",17,21,39,39,18,ink,true);logo.BackColor=accent;logo.TextAlign=ContentAlignment.MiddleCenter;Round(logo,18);
 Txt(rail,"FrameShift",65,17,156,46,16,Color.White,true);var themeBtn=Btn(desk,"Тема",788,31,116,Themes);
 string[] pages={"Главная","Память","Очистка диска","История FPS","Система","Диагностика"};
 string[] symbols={"\uE80F","\uE950","\uEDA2","\uE9D9","\uE713","\uE9D2"};
 int[] links={-1,2,1,6,0,8};
 for(int i=0;i<6;i++){
 int k=i;var b=nav[i]=Btn(rail,"      "+pages[i],12,71+i*39,201,delegate{if(k==0)Dashboard();else ShowTools(links[k]);});
 b.TextAlign=ContentAlignment.MiddleLeft;b.Font=new Font("Segoe UI Semibold",11);b.Padding=new Padding(8,0,0,0);
 b.Paint+=delegate(object o,PaintEventArgs e){using(var font=new Font("Segoe MDL2 Assets",12))TextRenderer.DrawText(e.Graphics,symbols[k],font,new Point(9,10),b.ForeColor);};
 }
 libraryStatus=Txt(rail,"",17,314,63,29,10,muted,true);var all=Btn(rail,"Все игры",79,309,128,delegate{showAll=!showAll;ArrangeGames();});all.Click+=delegate{all.Text=showAll?"Установленные":"Все игры";};
 for(int i=0;i<8;i++){
 int k=i;var b=library[i]=Btn(rail,"       "+titles[i],12,356+i*40,201,delegate{SelectGame(k);Dashboard();});
 b.TextAlign=ContentAlignment.MiddleLeft;b.Font=new Font("Segoe UI Semibold",10);b.Padding=new Padding(9,0,0,0);
 b.Paint+=delegate(object o,PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var br=new SolidBrush(k==chosen?accent:Color.FromArgb(78,93,119)))g.FillEllipse(br,16,15,8,8);};
 }
 banner=new Smooth{Bounds=new Rectangle(26,23,898,259)};desk.Controls.Add(banner);Round(banner,28);banner.Paint+=DrawArt;themeBtn.Parent=banner;themeBtn.Left=753;themeBtn.Top=17;themeBtn.BringToFront();
 gameStatus=Txt(banner,"",30,29,682,29,10,accent,true);titleGame=Txt(banner,"",26,61,835,76,31,Color.White,true);
 gameStatus.BackColor=titleGame.BackColor=Color.Transparent;
 play=ActionBtn(banner,"Играть",32,174,208,delegate{Launch(chosen);},true);play.Font=new Font("Segoe UI",13,FontStyle.Bold);play.Height=52;
 settingsBtn=ActionBtn(banner,"Оптимизировать",254,174,203,Optimize);settingsBtn.Height=52;
 string[] tags={"ПРОЦЕССОР","ВИДЕОКАРТА","ЗАНЯТО ОЗУ"};
 Color[] colors={accent,blue,Color.FromArgb(201,157,255)};
 for(int i=0;i<3;i++){
 int k=i;var card=Tile(desk,26+i*304,301,290,111);
 Txt(card,tags[i],19,10,251,26,9,muted,true);
 metrics[i]=Txt(card,"—",18,34,260,47,19,Color.White,true);
 var bar=meters[i]=new Smooth{Left=20,Top=88,Width=250,Height=6,BackColor=Color.FromArgb(49,60,78)};card.Controls.Add(bar);
 bar.Paint+=delegate(object o,PaintEventArgs e){using(var b=new SolidBrush(colors[k]))e.Graphics.FillRectangle(b,0,0,(int)(bar.Width*Math.Min(1,values[k]/100)),bar.Height);};
 }
 var section=Tile(desk,26,431,441,151);
 summaryLine=Txt(section,"",19,12,399,36,14,Color.White,true);
 infoLine=Txt(section,"",20,48,397,59,10,muted);
 var configBtn=Btn(section,"Параметры   ›",18,108,151,Preferences);configBtn.BackColor=surface;configBtn.ForeColor=accent;configBtn.TextAlign=ContentAlignment.MiddleLeft;
 var automation=Tile(desk,483,431,441,151);
 Txt(automation,"Автозапуск",20,12,376,36,14,Color.White,true);
 autoHelp=Txt(automation,"",20,48,399,59,10,muted);
 autoBtn=Btn(automation,"",19,106,155,delegate{SaveAutomation(!automatic);});
 powerLine=Txt(desk,"",27,592,885,32,10,muted);
 liveLine=new Label();ramButton=new Button();
 measureButton=Btn(desk,"Замер FPS",758,636,166,delegate{if(!measuring&&!measure.Enabled)ShowTools(6);else Sample();UpdateHome();});
 undo=Btn(desk,"Отменить",592,636,147,delegate{if(rollback!=null)rollback();});undo.Visible=false;feedback=Txt(desk,"Discord и браузеры остаются открыты.",28,627,546,60,10,accent);
 DetectGames();showAll=!installed.Any(v=>v);if(initial<0||initial>=8||!installed[initial])initial=Math.Max(0,Array.FindIndex(installed,v=>v));SelectGame(initial);ArrangeGames();Dashboard();
 }

 void ScanNow(){ShowTools(0);}
 void Route(int tab){
 MarkPage(tab);sheet.SuspendLayout();
 try{
 while(sheet.Controls.Count>0)sheet.Controls[0].Dispose();
 if(tab==0){Overview();return;}
 string[] captions={"","Очистка диска","Оперативная память","Дополнительно","Программы и память","Службы Windows","История FPS","Журнал действий","Диагностика"};
 ActionBtn(sheet,tab<=3?"‹   Обзор":"‹   Назад",24,20,127,()=>{if(tab<=3)ScanNow();else Route(3);});
 Txt(sheet,captions[tab],173,10,724,57,20,Color.White,true);
 var page=Tile(sheet,0,72,950,578);page.BackColor=ink;
 if(tab==1)ChooseFiles(page);
 if(tab==2)MemoryPage(page);
 if(tab==3)More(page);
 if(tab==4)ProcessPage(page);
 if(tab==5)ServicesPage(page);
 if(tab==6)Compare(page,historyGame<0?chosen:historyGame);if(tab==7)History(page,false);if(tab==8)Diagnose(page);
 }finally{sheet.ResumeLayout(true);}
 }
 void Overview(){
 Txt(sheet,"Система и очистка",28,16,623,49,22,Color.White,true);
 Txt(sheet,"Проверка завершена. Удаление только после подтверждения.",30,65,694,34,11,muted);
 ActionBtn(sheet,"Проверить снова",730,36,191,ScanNow);
 var left=Tile(sheet,30,122,435,289);var right=Tile(sheet,484,122,437,289);
 long total=scan.Sum(e=>e.size);
 Txt(left,"МЕСТО НА ДИСКЕ",22,18,390,29,10,accent,true);
 Txt(left,VolumeText(total),19,50,390,60,27,Color.White,true);
 Txt(left,total>0?"Можно освободить, если удалить все найденные файлы.":"Старых временных файлов и отчётов в проверенных папках нет.",22,111,390,84,12,muted);
 ActionBtn(left,"Выбрать файлы",22,221,214,()=>Route(1),true).Enabled=total>0;
 double[] m=new double[2];Stats(m);
 Txt(right,"ОПЕРАТИВНАЯ ПАМЯТЬ",22,18,399,29,10,accent,true);
 Txt(right,m[0].ToString("0.0")+" ГБ свободно",19,50,404,60,23,Color.White,true);
 Txt(right,"Всего "+m[1].ToString("0.0")+" ГБ. Если игра работает плавно, очищать память не нужно.",22,111,389,84,12,muted);
 ActionBtn(right,"Проверить память",22,221,221,()=>ui.MemoryTab());
 var safeBox=Tile(sheet,30,434,891,94);
 Txt(safeBox,"Что останется на месте",20,8,833,32,12,Color.White,true);
 Txt(safeBox,"Документы, загрузки, сохранения игр, повторы, данные браузеров и кэш шейдеров.",20,41,847,38,11,muted);
 Txt(sheet,"Программы, службы, история FPS и журнал действий",31,550,636,55,11,muted);
 ActionBtn(sheet,"Дополнительно   ›",698,558,223,()=>Route(3));
 }
 void More(Control page){
 string[] sub={"Программы и память","Службы Windows","История FPS","Журнал действий"};
 string[] desc={"Посмотри, какие приложения занимают больше памяти.","Необязательные настройки максимального режима.","Сравни результаты в одной игре при разных настройках.","Проверь, что изменяла программа."};
 for(int i=0;i<4;i++){int j=i;var box=Tile(page,25,11+123*i,900,108);
 Txt(box,sub[i],19,9,626,38,13,Color.White,true);Txt(box,desc[i],19,50,655,44,11,muted);
 ActionBtn(box,"Открыть   ›",714,35,162,()=>Route(4+j));}
 }

 Queue<double> samples=new Queue<double>();Panel chart;
 Label ramNumber,ramHint,ramReport,ramLine;Panel ring;double pressure;
 Panel ramList;Button trimNow;bool samplingRam;string ramMessage="";long priorRam;DateTime lastTrim=DateTime.MinValue;
 HashSet<string> skipped=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 void UpdateMemory(double[] m){
 if(ring==null||ring.IsDisposed)return;pressure=m[1]>0?1-m[0]/m[1]:0;
 ramNumber.Text=m[0].ToString("F1")+" ГБ доступно";
 ramLine.Text="Занято "+(m[1]-m[0]).ToString("F1")+" из "+m[1].ToString("F1")+" ГБ";
 ring.Invalidate();
 ramHint.Text=games.Any(g=>g!=null)||pending>=0?"Во время игры очистка приостановлена.":m[0]<1?"Памяти осталось мало. Проверьте список ниже.":"Если игра идёт плавно, очистка не нужна.";
 RefreshRamButton();
 }

 int ramLevel;Button[] modes=new Button[3];Label ramDescription,ramWarning;
 string[] ramLabels={"Обычная","Глубокая","Максимальная"};
 string[] steps={"Память процессов","Файловый кэш системы","Резерв низкого приоритета","Весь резерв памяти","Изменённые страницы","Объединение одинаковых страниц","Кэш реестра","Запись буферов системного тома"};
 string lastSystemDetails="";bool workerBusy;
 void SelectRam(int index){
 if(samplingRam&&index!=ramLevel)return;
 if(!samplingRam&&ramLevel!=index)ramMessage="";ramLevel=index;
 for(int i=0;i<3;i++){
 modes[i].BackColor=i==index?(i==2?Color.FromArgb(255,191,119):accent):surface;
 modes[i].ForeColor=i==index?ink:Color.White;
 }
 ramDescription.Text=index==0?"Только отмеченные фоновые приложения. Учитываются правила защиты приложений.":index==1?"Шесть операций для всей Windows. Приложения останутся открыты, возможны задержки.":"Восемь операций для всей Windows. Возможны краткие зависания и активная запись на диск.";
 ramWarning.Text=index==0?"Автоматически доступен только этот режим. Фоновые процессы до 16 МБ пропускаются.":"Только вручную, с правами администратора. Закройте игры и сохраните работу.";
 if(index==0){FillMemory();return;}
 ramList.SuspendLayout();while(ramList.Controls.Count>0)ramList.Controls[0].Dispose();
 Txt(ramList,"Общие действия",16,3,226,32,10,accent,true);
 Txt(ramList,"Память процессов, файловый кэш и кэш реестра, запись буферов диска,",212,3,665,32,10,Color.White);
 Txt(ramList,"резерв низкого приоритета и объединение одинаковых страниц.",212,31,665,30,10,Color.White);
 Txt(ramList,index==2?"Дополнительно":"Сохраняются",16,64,193,35,10,index==2?Color.Orange:accent,true);
 Txt(ramList,index==2?"Запись изменённых страниц и очистка всего резерва памяти.":"Основной резерв памяти и список изменённых страниц.",212,64,674,35,10,Color.White);
 ramList.ResumeLayout();RefreshRamButton();
 }
 void RefreshRamButton(){
 if(trimNow==null||trimNow.IsDisposed||ramList==null||ramList.IsDisposed)return;
 double cooldown=30-(DateTime.UtcNow-lastTrim).TotalSeconds;
 bool idle=pending<0&&!games.Any(g=>g!=null);
 bool ready=ramLevel>0||ramList.Controls.OfType<CheckBox>().Any(c=>c.Checked);
 trimNow.Enabled=!samplingRam&&cooldown<=0&&idle&&ready;
 trimNow.Text=workerBusy?"Очистка…":samplingRam?"Идёт замер…":cooldown>0?"Пауза "+Math.Ceiling(cooldown)+" с":ramLevel==0?"Освободить память":"Продолжить   ›";
 foreach(var b in modes)if(b!=null&&!b.IsDisposed)b.Enabled=!samplingRam;
 ramReport.Text=ramMessage!=""?ramMessage:ramLevel>0?"Системная очистка затрагивает все приложения, включая Discord и браузеры. Исключения не действуют.":!ready?"Нет выбранных процессов. Обновите список или отметьте приложение.":"Показано текущее потребление. Изменение доступной памяти измеряется через 5 секунд.";
 }
 string WorkerPath(){
 string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"MemoryWorker.exe");
 using(var file=File.OpenRead(path))using(var sha=System.Security.Cryptography.SHA256.Create()){
 if(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","")!="59917404F3533C09FA3B82A33418BF032EDBD981CAC8D537102360ACF03DDCB8")throw new InvalidDataException("Проверка MemoryWorker.exe не пройдена. Распакуйте архив заново.");
 }
 return path;
 }
 void RequestSystem(int level){
 if(level<1||level>2||Playing()||samplingRam)return;
 string msg="Будет затронута вся система, в том числе браузер и Discord. Приложения не закрываются. Сохраните работу и не запускайте игру до окончания замера.\n\n";
 msg+=level==2?"Полная очистка резерва и запись изменённых страниц могут вызвать зависание, нагрузку на диск и задержки при возврате к приложениям.":"Повторное чтение данных с диска может на время замедлить приложения.";
 msg+="\n\nПонадобятся права администратора. Отмена запроса Windows отменит очистку.";
 if(ui!=null){ui.ConfirmMemory(ramLabels[level]+" очистка",msg,"Запустить вручную",delegate{StartSystem(level);});return;} Ask(ramLabels[level]+" очистка",msg,"Запустить вручную",delegate{StartSystem(level);});
 }
 void RamFail(string msg){
 samplingRam=workerBusy=false;ramMessage=feedback.Text=msg;Log(msg);RefreshRamButton();
 }
 void StartSystem(int level){
 if(samplingRam)return;if(level<1||level>2||Playing()||(DateTime.UtcNow-lastTrim).TotalSeconds<30){RamFail("Очистка пропущена. Проверьте, что игры закрыты.");return;}
 try{
 lastSystemDetails="";string path=WorkerPath();
 samplingRam=workerBusy=true;priorRam=Available();ramMessage="Запрос системной очистки…";lastSystemDetails="";RefreshRamButton();
 var info=new ProcessStartInfo(path,level==1?"--deep":"--maximum"){WorkingDirectory=Path.GetDirectoryName(path),UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden};
 var worker=Process.Start(info);if(worker==null){RamFail("Windows не запустила очистку.");return;}
 ramMessage="Выполняется системная очистка. Дождитесь результата.";RefreshRamButton();
 new Thread(new ThreadStart(delegate{int code=-1;try{using(worker){worker.WaitForExit();code=worker.ExitCode;}}catch{}
 try{BeginInvoke((Action)delegate{FinishSystem(level,code);});}catch{}
 })){IsBackground=true}.Start();
 }catch(System.ComponentModel.Win32Exception e){RamFail(e.NativeErrorCode==1223?"Очистка отменена.":"Не удалось начать очистку: "+e.Message);}
 catch(Exception e){RamFail("Системная очистка недоступна: "+e.Message);}
 }
 void FinishSystem(int level,int code){
 workerBusy=false;
 if(code==0x202){RamFail("Обнаружена игра или не удалось проверить процессы. Очистка пропущена.");return;}
 if(code<0||((code&~255)!=256&&(code&~255)!=1024)){RamFail("Windows не выполнила очистку. Код "+code);return;}
 int mask=level==1?231:255,ok=0,total=0;
 var details=new List<string>();
 for(int i=0;i<steps.Length;i++)if((mask&(1<<i))!=0){
 bool done=(code&(1<<i))!=0;total++;if(done)ok++;
 details.Add((done?"Выполнено   •   ":"Пропущено   •   ")+steps[i]);}
 string prefix=ramLabels[level]+": "+ok+" из "+total+". ";
 if((code&1024)!=0)prefix+="Прервано при запуске игры. ";
 lastSystemDetails=prefix+"\n\n"+string.Join("\n",details);
 Log(lastSystemDetails.Replace("\n"," "));if(ok==0){RamFail(prefix+"Нет доступных операций. Проверьте права.");return;}
 lastTrim=DateTime.UtcNow;samplingRam=true;
 ramMessage=prefix+"Проверяем доступную память через 5 секунд…";RefreshRamButton();
 var delay=new System.Windows.Forms.Timer{Interval=5000};delay.Tick+=delegate{
 delay.Stop();delay.Dispose();long after=Available();samplingRam=false;
 ramMessage=prefix+"Доступно "+priorRam+" → "+after+" МБ ("+(after-priorRam).ToString("+0;-0;0")+" МБ). Изменение по всей системе.";
 feedback.Text=ramMessage;Log(ramMessage);lastSystemDetails+="\n\n"+ramMessage;RefreshRamButton();
 };delay.Start();
 }
 void FillMemory(){
 if(ramList==null||ramList.IsDisposed)return;
 var map=new Dictionary<string,long>(cmp);var counts=new Dictionary<string,int>(cmp);
 foreach(var p in Candidates(true))using(p)try{
 if(p.WorkingSet64<16*1024*1024)continue;string n=p.ProcessName;
 if(!map.ContainsKey(n)){map[n]=0;counts[n]=0;}map[n]+=p.WorkingSet64;counts[n]++;
 }catch{}
 ramList.SuspendLayout();while(ramList.Controls.Count>0)ramList.Controls[0].Dispose();int y=0;
 foreach(var pair in map.OrderByDescending(g=>g.Value)){
 string label=pair.Key=="steamwebhelper"?"Steam · веб-интерфейс":pair.Key;
 var row=new CheckBox{Left=12,Top=y+4,Width=517,Height=37,Tag=pair.Key,Text="   "+label,ForeColor=Color.White,Font=new Font("Segoe UI Semibold",11),Checked=!skipped.Contains(pair.Key),Cursor=Cursors.Hand};
 ramList.Controls.Add(row);Txt(ramList,"Процессов: "+counts[pair.Key],544,y,184,45,10,muted);Txt(ramList,VolumeText(pair.Value),745,y,119,45,11,accent,true);
 row.CheckedChanged+=delegate{if(row.Checked)skipped.Remove((string)row.Tag);else skipped.Add((string)row.Tag);RefreshRamButton();};y+=45;
 }
 if(y==0)Txt(ramList,"Нет неактивных приложений для очистки.",20,6,820,38,11,muted);ramList.ResumeLayout();RefreshRamButton();
 }
 void MemoryPage(Control page){
 var box=Tile(page,25,5,900,165);
 ring=new Smooth{Left=20,Top=14,Width=137,Height=137,BackColor=surface};box.Controls.Add(ring);
 ring.Paint+=delegate(object o,PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var track=new Pen(Color.FromArgb(51,66,85),11))using(var fill=new Pen(pressure>0.9?Color.Orange:accent,11)){
 g.DrawEllipse(track,12,12,112,112);fill.StartCap=fill.EndCap=System.Drawing.Drawing2D.LineCap.Round;g.DrawArc(fill,12,12,112,112,-90,(float)(360*pressure));}
 using(var ft=new Font("Segoe UI",18,FontStyle.Bold))TextRenderer.DrawText(g,pressure.ToString("P0"),ft,ring.ClientRectangle,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);};
 ramNumber=Txt(box,"",185,16,400,52,22,Color.White,true);
 ramLine=Txt(box,"",187,68,420,32,12,accent);
 var trend=new Smooth{Left=586,Top=22,Width=284,Height=64,BackColor=surface};box.Controls.Add(trend);
 trend.Paint+=delegate(object o,PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var pen=new Pen(Color.FromArgb(52,68,91)))for(int j=0;j<4;j++)g.DrawLine(pen,0,1+j*20,283,1+j*20);
 if(samples.Count<2)return;var points=samples.Select((v,i)=>new PointF(282-(samples.Count-1-i)*12,60-(float)v*56)).ToArray();using(var pen=new Pen(accent,2))g.DrawLines(pen,points);};chart=trend;
 Txt(box,"Использование ОЗУ за минуту",589,92,300,30,9,muted);
 ramHint=Txt(box,"",187,101,388,57,11,muted);

 for(int i=0;i<3;i++){int j=i;modes[i]=ActionBtn(page,ramLabels[i],25+305*i,183,290,delegate{SelectRam(j);});}
 ramDescription=Txt(page,"",25,224,898,43,10,muted);
 ramList=Tile(page,25,271,900,108);ramList.AutoScroll=true;
 ramReport=Txt(page,"",25,385,900,58,11,accent,true);
 trimNow=ActionBtn(page,"Освободить память",25,452,259,delegate{
 if(ramLevel>0){RequestSystem(ramLevel);return;}
 var chosenApps=new HashSet<string>(ramList.Controls.OfType<CheckBox>().Where(c=>c.Checked).Select(row=>(string)row.Tag),cmp);
 if(chosenApps.Count>0)Trim(chosenApps);},true);
 ActionBtn(page,"Обновить",302,452,166,delegate{if(!samplingRam)SelectRam(ramLevel);});
 ActionBtn(page,"Отчёт",485,452,151,delegate{if(lastSystemDetails==""){Tell("Отчёт",ramMessage==""?"Сначала запустите очистку.":ramMessage);return;}
 var f=Layer(695,500);Txt(f,"Системная очистка",25,15,643,50,17,Color.White,true);Txt(f,lastSystemDetails,26,68,642,351,10,muted);ActionBtn(f,"Закрыть",462,431,198,Pop,true);});
 ActionBtn(page,"Журнал",653,452,188,delegate{Route(7);});
 ramWarning=Txt(page,"",25,499,900,41,10,muted);
 Txt(page,"Для игр рекомендуем обычный режим. Дополнительная свободная память не гарантирует рост FPS.",25,541,900,35,10,muted);
 SelectRam(samplingRam?ramLevel:0);double[] m=new double[2];Stats(m);UpdateMemory(m);
 }
 void Trim(HashSet<string> filter=null){
 if(Playing()||samplingRam||(DateTime.UtcNow-lastTrim).TotalSeconds<30){feedback.Text="Очистка доступна перед игрой, не чаще раза в 30 секунд.";return;}
 lastSystemDetails="";var candidates=Candidates(true);priorRam=Available();int count=0,skips=0;long sum=0;
 foreach(var p in candidates)using(p)try{
 p.Refresh();long size=p.WorkingSet64;if(size<16*1024*1024||p.HasExited||filter!=null&&!filter.Contains(p.ProcessName)||skipped.Contains(p.ProcessName))continue;
 if(!Quiet(p.ProcessName)||p.MainWindowHandle!=IntPtr.Zero&&!IsIconic(p.MainWindowHandle)){skips++;continue;}
 IntPtr h=OpenProcess(0x0500,false,p.Id);if(h==IntPtr.Zero){skips++;continue;}
 try{if(!p.HasExited&&EmptyWorkingSet(h)){p.Refresh();sum+=Math.Max(0,size-p.WorkingSet64);count++;}else skips++;}finally{CloseHandle(h);}
 }catch{skips++;}
 if(count==0){ramMessage=feedback.Text="Не удалось освободить память. Доступных процессов нет или они заняты.";if(pageId==2&&ramLevel==0)FillMemory();return;}
 lastTrim=DateTime.UtcNow;samplingRam=true;
 ramMessage=feedback.Text="Обработано процессов: "+count+". Проверяем доступную память через 5 секунд…";RefreshRamButton();
 var delay=new System.Windows.Forms.Timer{Interval=5000};delay.Tick+=delegate{
 delay.Stop();delay.Dispose();long after=Available();samplingRam=false;
 ramMessage="Доступно: "+priorRam+" → "+after+" МБ ("+(after-priorRam).ToString("+0;-0;0")+" МБ за 5 с). Влияние других программ тоже учитывается.";
 feedback.Text=ramMessage;Log(ramMessage+" Сокращение рабочих наборов: "+VolumeText(sum)+". Успешно: "+count+". Пропущено: "+skips);
 if(pageId==2){if(ramLevel==0)FillMemory();else RefreshRamButton();}
 };delay.Start();
 }
 void ChooseFiles(Control page){
 Txt(page,"Отметьте категории целиком или выберите отдельные файлы в списке.",25,0,899,46,11,muted);
 var caption=Txt(page,"",26,412,865,45,13,accent,true);
 var review=ActionBtn(page,"Проверить выбор   ›",656,488,269,Review,true);
 Action update=delegate{caption.Text="Выбрано файлов: "+selectedFiles.Count+"     •     "+VolumeText(selectedFiles.Sum(e=>e.size));review.Enabled=selectedFiles.Count>0;};
 for(int i=0;i<3;i++){
 int k=i;var items=scan.Where(e=>Bucket(e)==k).ToList();var box=Tile(page,25,55+i*115,900,105);
 var cb=new CheckBox{Left=20,Top=15,Width=506,Height=35,Text="  "+sections[k],Font=new Font("Segoe UI",13,FontStyle.Bold),Enabled=items.Count>0};
 int picked=items.Count(selectedFiles.Contains);cb.CheckState=picked==0?CheckState.Unchecked:picked==items.Count?CheckState.Checked:CheckState.Indeterminate;box.Controls.Add(cb);
 var size=Txt(box,VolumeText(items.Sum(e=>e.size)),546,15,175,35,12,accent,true);
 Txt(box,hints[k],38,51,669,44,10,muted);
 Action render=delegate{size.Text=VolumeText(items.Sum(e=>e.size))+"   ·   "+items.Count(selectedFiles.Contains)+"/"+items.Count;};render();
 cb.CheckStateChanged+=delegate{if(cb.Checked)selectedFiles.UnionWith(items);else selectedFiles.ExceptWith(items);update();render();};
 ActionBtn(box,"Список",731,32,146,()=>Details(k,items)).Enabled=items.Count>0;
 }
 Txt(page,"До подтверждения файлы останутся на диске.",26,480,593,52,11,muted);update();
 }
 void Details(int k,List<Entry> items){
 var f=Layer(946,534);
 var info=Txt(f,"Выберите строку, чтобы увидеть полный путь.",24,371,897,77,10,muted);
 var v=Grid(f,22,345,true,"Имя файла|422","Источник|212","Размер|121","Изменён|118");
 foreach(var e in items)v.Items.Add(new ListViewItem(new[]{Path.GetFileName(e.path),e.group,VolumeText(e.size),e.stamp.ToLocalTime().ToString("dd.MM.yyyy")}){Tag=e,Checked=selectedFiles.Contains(e),ToolTipText=e.path});
 v.SelectedIndexChanged+=delegate{if(v.SelectedItems.Count>0)info.Text=((Entry)v.SelectedItems[0].Tag).path;};
 ActionBtn(f,"Отмена",505,465,170,Pop);
 ActionBtn(f,"Применить выбор",690,465,233,delegate{selectedFiles.ExceptWith(items);selectedFiles.UnionWith(v.CheckedItems.Cast<ListViewItem>().Select(row=>(Entry)row.Tag));Pop();Route(1);},true);
 
 }
 void Review(){
 if(selectedFiles.Count==0)return;
 var files=selectedFiles.ToList();
 var text=string.Join("\n",files.GroupBy(Bucket).Select(g=>sections[g.Key]+" — "+g.Count()+" шт., "+VolumeText(g.Sum(e=>e.size))));
 if(Playing()){Tell("Игра запущена","Закройте игру перед очисткой диска.");return;}
 Ask("Удаление • "+VolumeText(files.Sum(e=>e.size)),text+"\n\nУдалить выбранные файлы без корзины? Отменить удаление нельзя.","Удалить",delegate{if(Playing()){Tell("Игра запущена","Удаление отменено.");return;}
 var deleted=files.Where(DeleteChecked).ToList();string msg="Удалено файлов: "+deleted.Count+". Объём: "+VolumeText(deleted.Sum(e=>e.size))+". Пропущено: "+(files.Count-deleted.Count)+".";
 Log(msg);ScanNow();Tell("Результат очистки",msg);});
 }
 static string SteamFolder(){
 var s=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
 return !string.IsNullOrEmpty(s)&&Path.IsPathRooted(s)&&Directory.Exists(s)?Path.GetFullPath(s):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
 }
 [DllImport("kernel32.dll")]static extern bool GetLogicalProcessorInformationEx(int rel,[Out]byte[] buf,ref int size);
 static bool groups=CheckGroups();
 void LocalSetup(){
 Directory.CreateDirectory(Path.GetDirectoryName(config));
 if(!groups)turbo=Guid.Empty;
 foreach(int i in new[]{5,7}){
 var p=Read("launcher-"+i+".txt").FirstOrDefault();if(!string.IsNullOrEmpty(p)&&File.Exists(p)&&string.Equals(Path.GetFileName(targets[i]),Path.GetFileName(p),StringComparison.OrdinalIgnoreCase))targets[i]=p;
 }
 }
 bool FindLauncher(int i){
 if((i!=5&&i!=7)||File.Exists(targets[i]))return true;
 using(var picker=new System.Windows.Forms.OpenFileDialog{Title="Укажи установленный файл "+Path.GetFileName(targets[i]),Filter="Программа|"+Path.GetFileName(targets[i]),CheckFileExists=true}){
 if(picker.ShowDialog(this)!=DialogResult.OK||!string.Equals(Path.GetFileName(picker.FileName),Path.GetFileName(targets[i]),StringComparison.OrdinalIgnoreCase))return false;
 targets[i]=picker.FileName;File.WriteAllText(Data("launcher-"+i+".txt"),targets[i]);return true;}
 }
 void History(Control c,bool fps){
 Caption(c,fps?"Замер по вызовам DXGI. 1% Low рассчитан по среднему времени 1% самых медленных кадров. Сравнивай одинаковые сцены.":"Журнал действий панели на этом ПК.",0,65);
 var box=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.FromArgb(38,45,62),ForeColor=mint,BorderStyle=BorderStyle.None,Left=24,Top=75,Width=900,Height=410};c.Controls.Add(box);
 Action refresh=delegate{var rows=Read(fps?"benchmarks.log":"events.log").Where(z=>!z.StartsWith("@815 ")).Select(CleanText).ToArray();box.Text=rows.Length==0?(fps?"В игре нажми «Замер FPS» в основном окне.":"Пока нет записей."):string.Join(Environment.NewLine,rows.Skip(Math.Max(0,rows.Length-300)));box.SelectionStart=box.TextLength;box.ScrollToCaret();};refresh();Btn(c,"Обновить",24,505,160,refresh);
 }
 void ProcessPage(Control c){
 Caption(c,"Память процессов текущего сеанса, сгруппированных по имени. Выбор приложений для каждой игры — «Профиль игры» → «Максимальный» → «Какие окна оставить?».",0,52);
 var grid=Grid(c,64,425,false,"Процесс|190","Копий|72","Память, МБ|115","Правило|232","Описание файла|255");
 Action refresh=delegate{
 var descriptions=new Dictionary<string,string>(cmp);var rows=new List<Tuple<string,long>>();foreach(var p in Process.GetProcesses())using(p)try{if(p.SessionId==session){rows.Add(Tuple.Create(p.ProcessName,p.WorkingSet64));if(!descriptions.ContainsKey(p.ProcessName))descriptions[p.ProcessName]=p.MainModule.FileVersionInfo.FileDescription??"";}}catch{}
 grid.BeginUpdate();grid.Items.Clear();
 foreach(var g in rows.GroupBy(x=>x.Item1).OrderByDescending(g=>g.Sum(x=>x.Item2))){
 string rule=Locked(g.Key)||g.Key=="GamePanelRAM"||g.Key=="GameStudio"||g.Key=="GameHome"||g.Key=="GameMode"?"Защищён":backgroundNames.Contains(g.Key,cmp)?"Проверка фона и звука":"Только наблюдение";
 grid.Items.Add(new ListViewItem(new[]{g.Key,g.Count().ToString(),(g.Sum(x=>x.Item2)/1048576.0).ToString("F1"),rule,descriptions.ContainsKey(g.Key)?descriptions[g.Key]:"—"}));}
 grid.EndUpdate();};refresh();Btn(c,"Обновить",24,505,160,refresh);
 }
 [DllImport("advapi32.dll",SetLastError=true)]static extern bool ControlService(IntPtr h,int control,[Out]byte[] status);
 static void StopOne(ServiceController svc){using(var handle=svc.ServiceHandle){if(!ControlService(handle.DangerousGetHandle(),1,new byte[28]))throw new System.ComponentModel.Win32Exception();}}
 void ServicesPage(Control c){
 var automatic818=new CheckBox{Left=24,Top=0,Width=900,Height=32,Text="Автоподбор для максимального профиля · разрешённые службы",Checked=auto818};c.Controls.Add(automatic818);
 Caption(c,"Ручной список сохраняется отдельно. После игры службы восстанавливаются. Тип запуска не меняется.",34,40);
 var grid=Grid(c,77,180,true,"Служба|218","Состояние|150","Назначение|502");
 for(int i=0;i<svcNames.Length;i++){if(svcNames[i]=="Spooler")continue;
 var n=svcNames[i];string status="Нет доступа";try{using(var s=new ServiceController(n))status=s.Status==ServiceControllerStatus.Running?"Работает":s.Status==ServiceControllerStatus.Stopped?"Остановлена":s.Status.ToString();}catch{}
 grid.Items.Add(new ListViewItem(new[]{n,status,svcText[i]}){Checked=opted.Contains(n)});
 }
 var awake=new CheckBox{Left=24,Top=269,Width=890,Height=34,Text="Не давать Windows уснуть во время игры при питании от сети",Checked=stayAwake};c.Controls.Add(awake);
 var auto817=new CheckBox{Left=24,Top=307,Width=900,Height=32,Checked=load817,Text="Следить всю игру · два замера подряд по 6 с от 1% CPU или 5 МБ/с ввода-вывода"};c.Controls.Add(auto817);
 bool manualLoad818=load817;
 var boxes819=new List<CheckBox>();
 var descriptions819=new[]{"Поиск Windows   •   поиск файлов может замедлиться","Офлайн-карты   •   доступ к скачанным картам может прерваться","Медиатека Windows Media Player   •   общий доступ по сети может прерваться","Печать и PDF   •   только при пустой очереди, без общих и сетевых принтеров"};
 for(int j=0;j<candidates819.Length;j++){var box=new CheckBox{Left=24,Top=78+43*j,Width=900,Height=40,Text=descriptions819[j],Checked=chosen819.Contains(candidates819[j]),Tag=candidates819[j]};boxes819.Add(box);c.Controls.Add(box);}
 Action sync818=()=>{grid.Visible=auto817.Enabled=!automatic818.Checked;foreach(var box in boxes819)box.Visible=automatic818.Checked;auto817.Checked=automatic818.Checked||manualLoad818;};
 automatic818.CheckedChanged+=delegate{if(automatic818.Checked)manualLoad818=auto817.Checked;sync818();};sync818();
 Caption(c,"Печать доступна для паузы только в автоподборе. Для остановки нужны права на управление службой.",340,36);
 live818=Caption(c,state818,376,54);live818.ForeColor=mint;
 var statusText=Caption(c,OtherManager()?"Конфликт управления службами.":"Изменения вступят в силу со следующей игры.",430,64);
 Button probe817=null;probe817=Btn(c,"Проверить нагрузку",390,497,220,async delegate{
 probe817.Enabled=false;statusText.Text="Проверяю нагрузку за 6 секунд… Службы продолжат работу.";
 var loads=await System.Threading.Tasks.Task.Run(()=>Check817(svcNames));
 if(probe817.IsDisposed)return;probe817.Enabled=true;
 statusText.Text=loads.Count==0?"Нет доступных отдельных процессов служб.":string.Join("    ",loads.Select(x=>x.Key+string.Format("  {0:0.00}% CPU · {1:0.00} МБ/с",x.Value.cpu,x.Value.io)+(x.Value.Busy?" ↑":"")));});
  Btn(c,"Сохранить",24,497,155,delegate{
 if(Playing()){statusText.Text="Сохрани выбор после выхода из игры.";return;}
 var selected=grid.CheckedItems.Cast<ListViewItem>().Select(row=>row.Text).ToList();if(awake.Checked)selected.Add("awake");
 var selection819=boxes819.Where(b=>b.Checked).Select(b=>(string)b.Tag).ToArray();
 selected.Add("rules819");selected.AddRange(selection819.Select(k=>"watch:"+k));
 if(automatic818.Checked)selected.Add("auto-search");bool check818=automatic818.Checked?manualLoad818:auto817.Checked;
 if(!check818)selected.Add("always-stop");File.WriteAllLines(Data("windows-options.txt"),selected);chosen819=selection819;load817=check818;auto818=automatic818.Checked;opted=new HashSet<string>(selected.Intersect(svcNames));stayAwake=awake.Checked;statusText.Text=auto818?"Сохранено · автоматический подбор":"Ручной список сохранён: "+opted.Count;
 });
 Btn(c,"Вернуть службы",190,497,190,delegate{if(wasMax){statusText.Text="Сначала заверши максимальный режим.";return;}RestoreServices();statusText.Text=stopped.Count==0?"Нет служб, ожидающих восстановления.":"Проверь журнал. Не восстановлено: "+stopped.Count;});
 Btn(c,"Параметры Windows",690,497,234,()=>Open("ms-settings:gaming-gamemode",""));
 }
 class Entry {public string path,group,mask;public long size;public DateTime stamp;public int age;}
 static bool Plain(string directory){
 for(var d=new DirectoryInfo(directory);d!=null;d=d.Parent)if(!d.Exists||(d.Attributes&FileAttributes.ReparsePoint)!=0)return false;return true;
 }
 static bool Accept(FileInfo f,string mask,int age){
 return f.Exists&&(f.Attributes&(FileAttributes.ReadOnly|FileAttributes.System|FileAttributes.ReparsePoint|FileAttributes.Hidden))==0&&f.Length>0&&f.LastWriteTimeUtc<DateTime.UtcNow.AddDays(-age)&&f.Name.EndsWith(mask,StringComparison.OrdinalIgnoreCase);
 }
 static void Collect(List<Entry> rows,string folder,string mask,string group,int age){
 try{
 if(!Plain(folder))return;
 foreach(var f in new DirectoryInfo(folder).EnumerateFiles("*"+mask,SearchOption.TopDirectoryOnly))try{
 if(Accept(f,mask,age))rows.Add(new Entry{path=f.FullName,size=f.Length,stamp=f.LastWriteTimeUtc,group=group,mask=mask,age=age});
 }catch{}
 }catch{}
 }
 static List<Entry> Inventory(){
 var rows=new List<Entry>();string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
 string steam=SteamFolder();
 Collect(rows,Path.Combine(local,"Temp"),".tmp","Temp пользователя",7);
 Collect(rows,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Temp"),".tmp","Windows Temp",14);
 Collect(rows,Path.Combine(local,"CrashDumps"),".dmp","Дампы сбоев",30);
 Collect(rows,Path.Combine(steam,"logs"),".previous.txt","Архивы Steam",14);
 Collect(rows,Path.Combine(steam,"dumps"),".dmp","Дампы Steam",30);
 Collect(rows,Path.Combine(local,"npm-cache","_logs"),".log","Журналы npm",14);
 Collect(rows,Path.Combine(local,"Discord","logs"),".log","Журналы Discord",14);
 Collect(rows,Path.Combine(local,"EpicGamesLauncher","Saved","Logs"),".log","Журналы Epic",14);
 return rows.OrderByDescending(r=>r.size).ToList();
 }
 static bool DeleteChecked(Entry e){
 try{
 var f=new FileInfo(e.path);if(!Plain(f.DirectoryName)||!Accept(f,e.mask,e.age)||f.Length!=e.size||f.LastWriteTimeUtc!=e.stamp)return false;
 using(var stream=new FileStream(e.path,FileMode.Open,FileAccess.Read,FileShare.None)){}
 f.Delete();return !File.Exists(e.path);
 }catch{return false;}
 }
 [DllImport("kernel32.dll")]static extern IntPtr OpenProcess(uint rights,bool inherit,int id);
 [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr h);
 [DllImport("psapi.dll")]static extern bool EmptyWorkingSet(IntPtr h);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr window,out int pid);
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr hwnd);
 static string[] backgroundNames={"steamwebhelper","Widgets","EpicWebHelper","AdobeCollabSync","Creative Cloud","CCXProcess","AdobeIPCBroker","OneDrive","Teams","ms-teams","Slack","Telegram","Notion","ChatGPT","MAX","WhatsApp","Viber","Zoom","Spotify","Yandex Music"};
 class Changed {
 public Process proc;public long mask;public bool lowered;
 public Changed(Process p){proc=p;}
 }
 Dictionary<int,Changed> altered=new Dictionary<int,Changed>();
 Button clean;Label workload;CheckBox tune,split;DateTime next=DateTime.MinValue;
 string prefs{get{return Path.Combine(Path.GetDirectoryName(config),"resources.txt");}}
 static long Available(){double[] memory=new double[2];Stats(memory);return (long)(memory[0]*1024);}
 HashSet<string> Exclude(){
 var excluded=new HashSet<string>(cmp);
 try{
 int id;GetWindowThreadProcessId(GetForegroundWindow(),out id);
 if(id>0)using(var f=Process.GetProcessById(id))excluded.Add(f.ProcessName);
 var sound=Sound72();if(sound==null)return null;excluded.UnionWith(sound);

 if(excluded.Contains("steam")||excluded.Contains("GameOverlayUI"))excluded.Add("steamwebhelper");
 if(excluded.Contains("EpicGamesLauncher"))excluded.Add("EpicWebHelper");
 return excluded;
 }catch{return null;}
 }
 List<Process> Candidates(bool manual){
 var found=new List<Process>();var blocked=Exclude();if(blocked==null)return found;
 foreach(int i in Enumerable.Range(0,8))if(manual||games[i]!=null)blocked.UnionWith(keep[i]);
 foreach(var name in Pool80(manual)){
 if(Skip80(name,manual)||(!manual&&LiveRule80(name)==5&&!Quiet(name))||blocked.Any(b=>b.StartsWith(name,StringComparison.OrdinalIgnoreCase)||name.StartsWith(b,StringComparison.OrdinalIgnoreCase)))continue;
 var group=Process.GetProcessesByName(name);bool visible=false;
 foreach(var p in group)try{if(p.SessionId!=session||p.MainWindowHandle!=IntPtr.Zero&&!IsIconic(p.MainWindowHandle))visible=true;}catch{visible=true;}
 foreach(var p in group){
 try{if(!visible&&!p.HasExited&&!System72(p)&&(p.PriorityClass==ProcessPriorityClass.Normal||altered.ContainsKey(p.Id))){found.Add(p);continue;}}catch{}
 p.Dispose();
 }
 }return found;
 }
 void UndoTasks(HashSet<int> retain,long desired){
 foreach(var item in altered.ToArray()){
 var change=item.Value;var p=change.proc;bool done=!retain.Contains(item.Key);
 try{if(p.HasExited)done=true;
 else{
 p.Refresh();
 if(change.mask!=0&&(done||desired!=change.mask)){
 if(p.ProcessorAffinity.ToInt64()==change.mask)p.ProcessorAffinity=new IntPtr(masks[0]);
 change.mask=0;
 }
 if(done&&change.lowered&&p.PriorityClass==ProcessPriorityClass.BelowNormal)p.PriorityClass=ProcessPriorityClass.Normal;
 }}catch{continue;}
 if(done){Forget80(p);p.Dispose();altered.Remove(item.Key);}
 }
 }
 void Balance(bool active){
 if(conflict||phase==3||phase==1||(phase==0&&(!active||(!tune.Checked&&!rules80.Values.Any(a=>a==2||a==3))))){if(altered.Count>0)UndoTasks(new HashSet<int>(),0);workload.Text=active?"Управление фоном выключено":"Нет активной игры";return;}
 if(DateTime.UtcNow<next)return;next=DateTime.UtcNow.AddSeconds(6);
 long opposite=0;
 var live=Enumerable.Range(0,8).Where(i=>games[i]!=null).ToArray();
 if(phase==0&&groups&&(split.Checked||rules80.Values.Contains(3))&&live.Length==1)try{
 int i=live[0];games[i].Refresh();long m=games[i].ProcessorAffinity.ToInt64();
 if(choices[i].SelectedIndex==2&&m==masks[2])opposite=masks[3];
 if(choices[i].SelectedIndex==3&&m==masks[3])opposite=masks[2];
 }catch{}
 var pool=Candidates(false);
 UndoTasks(new HashSet<int>(pool.Select(p=>p.Id)),opposite);
 foreach(var p in pool){
 bool owned=false;
 try{
 Changed c;
 if(!altered.TryGetValue(p.Id,out c)){
 if(p.PriorityClass!=ProcessPriorityClass.Normal)continue;
 if(!Track80(p,0,0,true))continue;c=new Changed(p);p.PriorityClass=ProcessPriorityClass.BelowNormal;c.lowered=true;altered.Add(p.Id,c);owned=true;
 }
 if(opposite!=0&&(LiveRule80(p.ProcessName)==3||split.Checked&&LiveRule80(p.ProcessName)!=2)&&c.mask==0&&p.ProcessorAffinity.ToInt64()==masks[0]){
 if(Track80(p,masks[0],opposite,true)){p.ProcessorAffinity=new IntPtr(opposite);c.mask=opposite;}}
 }catch{}finally{if(!owned)p.Dispose();}
 }
 workload.Text="Ниже приоритет: "+altered.Count+"   /   Другой L3: "+altered.Values.Count(c=>c.mask!=0);
 }
 void ResourcesUI(){
 var saved=File.Exists(prefs)?File.ReadAllText(prefs):"10";
 clean=Add<Button>("Очистить ОЗУ",28,695,169,38);
 clean.Click+=delegate{Trim();};
 tune=Add<CheckBox>("Снижать приоритет фона",218,695,231,38);tune.Checked=saved.StartsWith("1");
 split=Add<CheckBox>("Фон на другой L3",453,695,191,38);split.Checked=saved.EndsWith("1");split.Enabled=tune.Checked;
 workload=Add<Label>("",650,695,345,38);workload.ForeColor=mint;
 EventHandler save=delegate{split.Enabled=tune.Checked;try{File.WriteAllText(prefs,(tune.Checked?"1":"0")+(split.Checked?"1":"0"));}catch(Exception e){Tell("Не удалось выполнить действие",e.Message);}next=DateTime.MinValue;Check();};
 tune.CheckedChanged+=save;split.CheckedChanged+=save;
 Add<Label>("ОЗУ очищается вручную до игры. Разделение по L3 работает при выборе L3 1 или L3 2 для одной игры.",28,738,968,31).ForeColor=muted;
 }

 void RefreshSession(){
 bool turboNeeded=false,playing=false;
 for(int i=0;i<8;i++){if(games[i]==null){asked[i]=false;continue;}playing=true;
 if(levels[i].SelectedIndex>0)turboNeeded=true;
 if(!conflict&&(levels[i].SelectedIndex==2||levels[i].SelectedIndex==1&&rules80.Any(x=>x.Key.StartsWith(i+"|")&&x.Value==4))&&!asked[i]&&layers.Count==0){if(!Visible)BringBack();Offer(i);}}
 ApplyWindows(turboNeeded,Enumerable.Range(0,8).Any(k=>games[k]!=null&&levels[k].SelectedIndex==2));scheme.Text="Питание   /   "+Power(turboNeeded&&!conflict);
 clean.Enabled=!playing&&pending<0;Balance(turboNeeded);measure.Enabled=playing&&!measuring;
 if(ui!=null&&ui.Skip80())return;
 double[] ram=new double[2];int cpu=Stats(ram),t;int gpu=Gpu(out t);
 if(ui!=null)ui.Tick(cpu,gpu,t,ram);ReadMeters(cpu,gpu,t,ram);monitor.Text=String.Format("CPU   {0}%       /       GPU   {1}       /       Свободно   {2:F1} из {3:F1} ГБ",cpu,gpu<0?"—":gpu+"%   "+t+" °C",ram[0],ram[1]);
 }

 int chosen,focusedGame=-1;
 bool quit,automatic,launchedHere,autoTrim;
 const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static EventWaitHandle wake;
 NotifyIcon tray;Button play,autoBtn,settingsBtn,ramButton,measureButton;
 Button[] library=new Button[8];
 Panel banner;Label titleGame,gameStatus,summaryLine,infoLine,powerLine,autoHelp,liveLine;
 Color surface=Color.FromArgb(26,34,49),accent=Color.FromArgb(105,236,190);
 Image art;
 string[] tags={"CS","D2","PB","AP","DL","VA","RL","DS"};
 string[] shops={"Steam","Steam","Steam","Steam","Steam","Riot Games","Epic Games","Локальная игра"};
 void BringBack(){if(ui!=null)ui.Reveal();}
 void SaveAutomation(bool enable){
 try{
 using(var key=Registry.CurrentUser.CreateSubKey(RunKey)){
 if(enable)key.SetValue("GameModeLocal","\""+Application.ExecutablePath+"\" --tray");else key.DeleteValue("GameModeLocal",false);
 }
 automatic=enable;tray.Visible=enable;UpdateHome();
 }catch(Exception e){Tell("Автозапуск",e.Message);}
 }
 void SelectGame(int index){
 chosen=index;historyGame=index;
 try{File.WriteAllText(Data("last-game.txt"),index.ToString());}catch{}
 if(art!=null){art.Dispose();art=null;}
 if(index<5)try{
 string root=Path.Combine(SteamFolder(),"appcache","librarycache",targets[index]);
 var path=Directory.GetFiles(root,"library_hero.jpg",SearchOption.AllDirectories).FirstOrDefault();
 if(path!=null)using(var originalImage=Image.FromFile(path))art=new Bitmap(originalImage);
 }catch{}
 banner.Invalidate();titleGame.Text=titles[index];
 for(int i=0;i<8;i++){library[i].BackColor=i==index?Color.FromArgb(35,67,69):rail.BackColor;library[i].ForeColor=i==index?accent:Color.FromArgb(212,222,235);}
 UpdateHome();
 }
 void DrawArt(object sender,PaintEventArgs e){
 var r=banner.ClientRectangle;if(r.Width<=0||r.Height<=0)return;
 var g=e.Graphics;g.Clear(Color.FromArgb(30,78,87));
 if(art!=null){
 float scale=Math.Max((float)r.Width/art.Width,(float)r.Height/art.Height);
 g.DrawImage(art,(r.Width-art.Width*scale)/2,(r.Height-art.Height*scale)/2,art.Width*scale,art.Height*scale);
 }else{
 using(var brush=new SolidBrush(Color.FromArgb(52,137,143)))using(var font=new Font("Segoe UI",83,FontStyle.Bold))g.DrawString(tags[chosen],font,brush,r.Width-225,16);
 }
 using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(r,Color.FromArgb(250,14,22,32),Color.FromArgb(26,14,22,32),0f))g.FillRectangle(brush,r);
 }
 void UpdateHome(){
 if(play==null)return;
 var k=chosen;bool active=games[k]!=null;
 bool waiting=pending==k&&!active;
 play.Text=active?"Игра запущена":waiting?"Отменить ожидание":"▶   Играть";
 play.Enabled=!workerBusy&&!samplingRam&&!active&&(pending<0||waiting);
 settingsBtn.Enabled=!active&&pending<0;gameStatus.Text=shops[k].ToUpperInvariant()+"     /     "+(active?"В ИГРЕ":waiting?"ЗАПУСК":installed[k]?"УСТАНОВЛЕНО":"УСТАНОВКА НЕ НАЙДЕНА");
 summaryLine.Text=new[]{"Обычный режим","Игровой режим","Максимальный режим"}[levels[k].SelectedIndex];
 infoLine.Text=levels[k].SelectedIndex==0?"План питания и приоритет фона не меняются.":levels[k].SelectedIndex==2?"Предложит закрыть лишние окна. Discord и браузер останутся.":tune.Checked?"Снижает приоритет фона и сохраняет окна.":"Применяет настройки процессора и питания без закрытия окон.";
 autoBtn.Text=automatic?"✓  Включено":"Включить";
 autoBtn.BackColor=automatic?accent:Color.FromArgb(49,67,88);autoBtn.ForeColor=automatic?dark:Color.White;
 autoHelp.Text=automatic?"Можно запускать игры как обычно. При закрытии панель уйдёт в трей.":"Запускай игры через эту панель или оставь её открытой.";
 powerLine.Text=conflict?"Панель не меняет питание и службы.":"После игры панель вернёт исходные настройки питания и процессора.";
 powerLine.ForeColor=conflict?Color.FromArgb(252,199,119):muted;
 int live=Array.FindIndex(games,p=>p!=null);
 liveLine.Text=live<0?monitor.Text:titles[live]+"   •   CPU: "+states[live].Text+"   •   "+workload.Text;
 measureButton.Enabled=true;measureButton.Text=measuring?"Запись FPS…":measure.Enabled?"Замер FPS":"История FPS";
 ramButton.Enabled=clean.Enabled;
 tray.Text=live>=0?"FrameShift   •   "+titles[live]:"FrameShift   •   Ожидание игры";
 }

 bool[] installed=new bool[8];bool showAll;Label libraryStatus;
 static string Field(string path,string key){
 try{foreach(var line in File.ReadLines(path)){
 var parts=line.Split('"');if(parts.Length>=4&&parts[1].Equals(key,StringComparison.OrdinalIgnoreCase))return parts[3].Replace(@"\\",@"\");
 }}catch{}return "";
 }
 void DetectGames(){
 Array.Clear(installed,0,8);
 var roots=new HashSet<string>(cmp){SteamFolder()};
 try{foreach(var line in File.ReadLines(Path.Combine(SteamFolder(),"steamapps","libraryfolders.vdf"))){
 var p=line.Split('"');if(p.Length>=4&&p[1]=="path"&&p[3].Length>2&&p[3][1]==':')roots.Add(p[3].Replace(@"\\",@"\"));
 }}catch{}
 foreach(string root in roots)try{
 for(int i=0;i<5;i++){
 string path=Path.Combine(root,"steamapps","appmanifest_"+targets[i]+".acf");
 if(!File.Exists(path))continue;
 string folder=Field(path,"installdir");
 if(folder.Length>0&&Directory.Exists(Path.Combine(root,"steamapps","common",folder)))installed[i]=true;
 }
 }catch{}
 installed[5]=File.Exists(targets[5])&&Directory.Exists(Path.Combine(Path.GetDirectoryName(targets[5]),@"..\VALORANT\live"));
 installed[7]=File.Exists(targets[7]);
 try{
 var epic=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),@"Epic\EpicGamesLauncher\Data\Manifests");
 foreach(string p in Directory.EnumerateFiles(epic,"*.item"))if(Field(p,"AppName")=="Sugar"&&Directory.Exists(Field(p,"InstallLocation")))installed[6]=true;
 }catch{}
 for(int i=0;i<8;i++)if(games[i]!=null)installed[i]=true;
 }
 void ArrangeGames(){
 int row=0;
 for(int i=0;i<8;i++){
 bool display=showAll||installed[i]||i==chosen;
 library[i].Visible=display;
 if(display)library[i].Top=359+row++*40;
 }
 libraryStatus.Text=installed.Count(v=>v)+" / 8";
 }
 int theme;
 Color[] highlights={Color.FromArgb(105,236,190),Color.FromArgb(142,196,255),Color.FromArgb(227,172,255)};
 Color[] sheets={Color.FromArgb(26,34,49),Color.FromArgb(28,44,72),Color.FromArgb(49,34,66)};
 Color[] grounds={Color.FromArgb(12,16,24),Color.FromArgb(10,21,39),Color.FromArgb(25,15,37)};
 Color[] sideColors={Color.FromArgb(17,23,34),Color.FromArgb(17,33,54),Color.FromArgb(33,22,47)};
 void PaintPalette(Control c,Color a,Color b,Color d,Color sidebar){
 if(c.ForeColor==a)c.ForeColor=accent;
 if(c.BackColor==a)c.BackColor=accent;else if(c.BackColor==b)c.BackColor=surface;else if(c.BackColor==d)c.BackColor=ink;else if(c.BackColor==sidebar)c.BackColor=sideColors[theme];
 foreach(Control child in c.Controls)PaintPalette(child,a,b,d,sidebar);
 }
 void Theme(int index){
 Color a=accent,b=surface,d=ink,sidebar=sideColors[theme];
 theme=index;accent=mint=highlights[index];surface=sheets[index];ink=grounds[index];
 if(rail!=null){PaintPalette(this,a,b,d,sidebar);MarkPage(pageId);Invalidate(true);}
 }
 void Themes(){
 var f=Layer(636,275);
 Txt(f,"Цветовая тема",26,15,590,52,18,Color.White,true);
 Txt(f,"Изменения сохраняются на этом устройстве.",28,67,575,35,11,muted);
 string[] labels={"Мята","Океан","Сирень"};
 for(int i=0;i<3;i++){int j=i;var b=ActionBtn(f,(i==theme?"✓  ":"")+labels[i],26+i*198,125,183,delegate{File.WriteAllText(Data("palette.txt"),j.ToString());Pop();Theme(j);});b.BackColor=highlights[i];b.ForeColor=grounds[i];}
 ActionBtn(f,"Назад",428,206,176,Pop);
 }
 void Diagnose(Control c){
 double[] m=new double[2];Stats(m);string disk="Нет данных";double free=0;
 try{var d=new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));free=d.AvailableFreeSpace/1073741824.0;disk=free.ToString("F1")+" ГБ свободно";}catch{}
 var apps=Candidates(true);int count=0;foreach(var p in apps)using(p)try{if(p.WorkingSet64>=16777216)count++;}catch{}
 DetectGames();ArrangeGames();
 string[] labels={"Оперативная память","Нагрузка","Системный диск","Установленные игры"};
 string[] data={m[0].ToString("F1")+" ГБ доступно","CPU "+values[0].ToString("F0")+"%    ·    GPU "+(metrics[1].Text=="Нет данных"?"—":values[1].ToString("F0")+"%"),disk,installed.Count(v=>v)+" из 8 поддерживаемых"};
 string[] help={m[0]<2?"Памяти мало. Подходящих фоновых процессов: "+count+".":"Память в запасе. Принудительная очистка не нужна.",values[1]>=95?"В игре сравните FPS при меньшем разрешении.":values[0]>=85?"Проверьте, какие приложения работают в фоне.":"Показания за один замер. Для оценки игры сравните FPS.",free>0&&free<15?"Проверьте временные файлы перед установкой обновлений.":"Файлы не удаляются автоматически.", "Проверены папки игр и библиотеки Steam и Epic Games."};
 for(int i=0;i<4;i++){var box=Tile(c,25,10+i*106,899,95);
 Txt(box,labels[i],19,7,395,37,13,Color.White,true);Txt(box,data[i],466,7,420,37,12,accent,true);
 Txt(box,help[i],19,45,855,39,10,muted);}
 ActionBtn(c,"Обновить",25,465,170,()=>Route(8));
 ActionBtn(c,"Тема",214,465,146,Themes);
 ActionBtn(c,"Подготовить к игре",646,465,277,Optimize,true);
 Txt(c,"Подготовка применяет игровой профиль для "+titles[chosen]+". Программы и файлы останутся на месте.",25,519,897,49,10,muted);
 }
 void Optimize(){
 if(samplingRam)return;if(Playing()){Tell("Игра запущена","Подготовку можно выполнить перед запуском игры.");return;}
 int k=chosen;
 var oldLevel=levels[k].SelectedIndex;bool oldTune=tune.Checked;
 busy=true;try{levels[k].SelectedIndex=1;tune.Checked=true;}finally{busy=false;}
 WriteModes();Dashboard();Check();string msg="Игровой режим сохранён. Приоритет фона снизится во время игры.";
 if(Available()<2048&&!OtherManager()&&(DateTime.UtcNow-lastTrim).TotalSeconds>=30){Trim();msg=feedback.Text;}
 else if(Available()>=2048)msg="Профиль готов. Доступно больше 2 ГБ, очистка не нужна.";
 feedback.Text=msg;Log(titles[k]+" • "+msg);
 if(oldLevel!=1||!oldTune){
 rollback=delegate{busy=true;try{levels[k].SelectedIndex=oldLevel;tune.Checked=oldTune;}finally{busy=false;}WriteModes();Check();feedback.Text="Предыдущий профиль возвращён.";undo.Visible=false;rollback=null;};
 undo.Visible=true;}
 }
 Button undo;Action rollback;
 class Result{public string label;public double fps,low;public override string ToString(){return label;}}
 List<Result> Records(int k){
 var items=new List<Result>();var rows=Read("benchmarks.log");
 for(int i=1;i<rows.Length;i++){
 if(!rows[i-1].Contains("   "+titles[k]+"  •  ")||!rows[i].StartsWith("FPS "))continue;
 var parts=rows[i].Split(new[]{"   /   "},StringSplitOptions.None);if(parts.Length<2)continue;
 double f,l;if(!double.TryParse(parts[0].Substring(4).Replace(',','.'),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out f)||!double.TryParse(parts[1].Replace("1% Low ","").Replace(',','.'),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out l)||!(f>0&&l>0&&f<100000&&l<100000))continue;
 items.Add(new Result{label=CleanText(rows[i-1]).Replace("   "+titles[k]+"  •  ","    "),fps=f,low=l});
 }items.Reverse();return items;
 }
 static string CleanText(string value){return System.Text.RegularExpressions.Regex.Replace(value,@"(?i)(?:Razer\s*)?Cort[e]x","внешний режим");}
 void Compare(Control c,int k){
 var pick=new ComboBox{Left=25,Top=15,Width=302,DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=surface};Style(pick);pick.Items.AddRange(titles);pick.SelectedIndex=k;c.Controls.Add(pick);
 pick.SelectedIndexChanged+=delegate{int ix=pick.SelectedIndex;BeginInvoke((Action)delegate{if(pageId==6){historyGame=ix;Route(6);}});};
 ActionBtn(c,"Обновить",753,12,170,()=>Route(6));
 var list=Records(k);
 Txt(c,"Сравнивайте одну и ту же сцену. Используйте одинаковую длительность. Чем выше 1% Low, тем плавнее самые медленные кадры.",25,61,895,57,11,muted);
 if(list.Count==0){
 var empty=Tile(c,25,135,898,210);
 Txt(empty,"Пока нет замеров",24,23,830,49,18,Color.White,true);
 Txt(empty,"Запустите игру, вернитесь на главную и нажмите «Замер FPS». Переключитесь обратно в игру. Повторите после изменения настроек.",25,78,810,91,12,muted);
 ActionBtn(c,"На главную",25,375,213,Dashboard,true);return;}
 var view=Tile(c,25,237,898,248);view.BackColor=surface;
 ComboBox[] select=new ComboBox[2];
 Action plot=delegate{view.Invalidate();};
 for(int i=0;i<2;i++){
 Txt(c,i==0?"До":"После",25,122+i*51,108,38,12,i==0?blue:accent,true);
 var cb=select[i]=new ComboBox{Left=137,Top=127+i*51,Width=785,DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=surface};Style(cb);cb.Items.AddRange(list.ToArray());c.Controls.Add(cb);
 if(i==0||list.Count>1)cb.SelectedIndex=i==0?Math.Min(1,list.Count-1):0;cb.SelectedIndexChanged+=delegate{plot();};
 }
 view.Paint+=delegate(object o,PaintEventArgs e){
 var a=select[0].SelectedItem as Result;var b=select[1].SelectedItem as Result;
 if(a==null)return;var g=e.Graphics;
 for(int i=0;i<2;i++){
 double first=i==0?a.fps:a.low,second=b==null?0:i==0?b.fps:b.low,scale=620/Math.Max(1,Math.Max(first,second));
 int y=15+i*113;
 TextRenderer.DrawText(g,i==0?"Средний FPS":"1% Low",Font,new Point(19,y),Color.White);
 if(second>0)TextRenderer.DrawText(g,((second/first-1)*100).ToString("+0.0;-0.0;0")+" %",Font,new Point(752,y),second>=first?accent:Color.Salmon);
 for(int j=0;j<(second>0?2:1);j++){
 var val=j==0?first:second;using(var pen=new SolidBrush(j==0?blue:accent))g.FillRectangle(pen,26,y+34+j*29,(int)(val*scale),14);
 TextRenderer.DrawText(g,val.ToString("F1"),Font,new Point(662,y+29+j*29),Color.White);
 }}};
 Txt(c,list.Count==1?"Нужен ещё один замер для сравнения.":"Синий — до изменения, цвет темы — после. По умолчанию выбраны два последних замера.",25,493,898,53,11,muted);
 }
 int historyGame=-1;

 void Home(){
 int initial;int.TryParse(Read("last-game.txt").FirstOrDefault(),out initial);
 autoTrim=Read("trim-on-launch.txt").FirstOrDefault()=="yes";
 using(var key=Registry.CurrentUser.OpenSubKey(RunKey))automatic=key!=null&&string.Equals(key.GetValue("GameModeLocal") as string,"\""+Application.ExecutablePath+"\" --tray",StringComparison.OrdinalIgnoreCase);
 Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 tray=new NotifyIcon{Icon=Icon,Text="FrameShift",Visible=automatic};
 var menu=new ContextMenuStrip();menu.Items.Add("Открыть FrameShift",null,delegate{BringBack();});menu.Items.Add("Выйти",null,delegate{quit=true;ui.Close();});tray.ContextMenuStrip=menu;tray.DoubleClick+=delegate{BringBack();};
 BuildHome(initial);
 }
 void Launch(int k){
 if(workerBusy||samplingRam){feedback.Text="Дождитесь окончания замера памяти.";return;}if(pending==k){launchedHere=false;pending=-1;Check();return;}
 if(pending>=0||games[k]!=null)return;
 if(!FindLauncher(k))return;if(autoTrim&&Available()<2048&&levels[k].SelectedIndex>0&&!Playing()&&!OtherManager())Trim();
 launchedHere=true;pending=k;until=DateTime.Now.AddMinutes(5);
 Open(k<5?"steam://rungameid/"+targets[k]:targets[k],k==5?"--launch-product=valorant --launch-patchline=live":"");Check();
 }
 void Preferences(){
 int k=chosen;
 var f=Layer(678,608);
 Func<string,int,int,Label> line=(s,y,h)=>{var l=Caption(f,s,y,h);l.Width=628;return l;};
 line(titles[k],11,49).Font=new Font("Segoe UI",18,FontStyle.Bold);
 var profile=new ComboBox{Left=24,Top=71,Width=290,DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=surface};Style(profile);profile.Items.AddRange(new string[]{"Обычный","Игровой  ·  рекомендуется","Максимальный"});profile.SelectedIndex=levels[k].SelectedIndex;f.Controls.Add(profile);
 var explain=line("",111,56);
 var keepBtn=Btn(f,"Какие окна оставить?",353,67,276,delegate{Options(k);});
 Action update=delegate{keepBtn.Enabled=profile.SelectedIndex==2;explain.Text=new[]{"Оставляет план питания и фон без изменений. Настройка процессора ниже действует отдельно.","Применяет игровой профиль без закрытия окон. Настройки питания зависят от компьютера.","Покажет список лишних окон. Закрытие только с разрешения. Выбор окон сохраняется сразу."}[profile.SelectedIndex];};profile.SelectedIndexChanged+=delegate{update();};update();
 line("Процессор для этой игры",176,33).ForeColor=accent;
 var processor=new ComboBox{Left=24,Top=218,Width=604,DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=surface};Style(processor);processor.Items.AddRange(Options61());processor.Enabled=masks[1]!=0;processor.SelectedIndex=choices[k].SelectedIndex;f.Controls.Add(processor);
 line("Общие настройки для всех игр",267,36).ForeColor=accent;
 Func<string,int,bool,CheckBox> box=(s,y,on)=>{var b=new CheckBox{Left=24,Top=y,Width=626,Height=35,Text=s,Checked=on};f.Controls.Add(b);return b;};
 var priority=box("Снижать приоритет неактивных приложений",311,tune.Checked);
 var separate=box("Переносить фон на другой блок ядер при выборе одного L3",352,split.Checked);separate.Enabled=priority.Checked;priority.CheckedChanged+=delegate{separate.Enabled=priority.Checked;};
 if(!groups){separate.Visible=false;separate.Checked=false;}var trim=box("Очищать ОЗУ перед игрой, если доступно меньше 2 ГБ",393,autoTrim);
 line("Очистка ОЗУ пропускается при запуске извне и при конфликте профилей. Файлы автоматически не удаляются.",439,58);
 Btn(f,"Отмена",285,536,151,Pop);
 Btn(f,"Сохранить",448,536,181,delegate{
 bool changed=levels[k].SelectedIndex!=profile.SelectedIndex;
 File.WriteAllText(Data("trim-on-launch.txt"),trim.Checked?"yes":"no");autoTrim=trim.Checked;
 busy=true;try{levels[k].SelectedIndex=profile.SelectedIndex;choices[k].SelectedIndex=processor.SelectedIndex;tune.Checked=priority.Checked;split.Checked=separate.Checked;}finally{busy=false;}
 Save();WriteModes();rollback=null;undo.Visible=false;if(changed)asked[k]=false;next=DateTime.MinValue;Pop();Check();});

 }

 GamePanel(){
 LocalSetup();Load72();Load80();int savedTheme;int.TryParse(Read("palette.txt").FirstOrDefault(),out savedTheme);Theme(Math.Max(0,Math.Min(2,savedTheme)));Text="FrameShift";DoubleBuffered=true;BackColor=ink;ForeColor=Color.White;
 Font=new Font("Segoe UI",10);var area=Screen.PrimaryScreen.WorkingArea;ClientSize=new Size(Math.Min(1175,area.Width-45),Math.Min(704,area.Height-65));StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.Dpi;AutoScroll=true;
 mode=new Label();scheme=new Label();alert=new Label();monitor=new Label();string[] settings=File.Exists(file)?File.ReadAllLines(file):new string[0];
 string[] saved=File.Exists(config)?File.ReadAllLines(config):new string[0];
 for(int i=0;i<8;i++){
 int k=i,y=185+i*49;Row(i,y,settings);Add<Label>(titles[i],28,y,179,34);
 var c=choices[i]=Add<ComboBox>("",210,y+4,178,32);c.DropDownStyle=ComboBoxStyle.DropDownList;c.FlatStyle=FlatStyle.Flat;c.BackColor=Color.FromArgb(38,45,62);Style(c);
 c.Items.AddRange(Options61());
 int v;c.SelectedIndex=i<saved.Length&&int.TryParse(saved[i],out v)&&v>=0&&v<Options61().Length?v:0;
 c.SelectedIndexChanged+=delegate{if(!busy){next=DateTime.MinValue;Save();Check();}};
 states[i]=Add<Label>("",657,y,196,34);
 starts[i]=new Button();}ResourcesUI();note=new Label();measure=new Button();foreach(Control ctl in Controls)ctl.Visible=false;Home(); LoadTools();var timer=new System.Windows.Forms.Timer(){Interval=2500};timer.Tick+=delegate{if(wake!=null&&wake.WaitOne(0))BringBack();Check();if(ui!=null&&!ui.Idle80())ui.Sync();};if(!preview)timer.Start();
 FormClosing+=delegate(object sender,FormClosingEventArgs e){if(workerBusy&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;ShowTools(2);return;}if(automatic&&!quit&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();return;}tray.Visible=false;tray.Dispose();timer.Stop();EndTools();UndoTasks(new HashSet<int>(),0);if(Power(false).StartsWith("Ошибка"))MessageBox.Show("Не удалось вернуть план питания. Проверь параметры Windows.");for(int i=0;i<8;i++)try{Restore(i);}catch{}};
 }
 void Save(){try{File.WriteAllLines(config,Array.ConvertAll(choices,c=>c.SelectedIndex.ToString()));}catch(Exception e){Tell("Не удалось выполнить действие",e.Message);}}
 void Restore(int i){
 var p=games[i];if(p==null||last[i]==0||p.HasExited)return;
 p.Refresh();if(p.ProcessorAffinity.ToInt64()==last[i])p.ProcessorAffinity=new IntPtr(original[i]);last[i]=0;Forget80(p);
 }
 bool OldLauncher(){var list=Process.GetProcessesByName("CS2Launcher");foreach(var p in list)p.Dispose();return list.Length>0;}
 void Check(){if(preview||busy||clean==null)return;
 bool on=Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar","AutoGameModeEnabled",0))==1;
 mode.Text="Игровой режим Windows   •   "+(on?"Включён":"Выключен");mode.ForeColor=on?mint:muted;
 if(pending>=0&&DateTime.Now>until){launchedHere=false;pending=-1;feedback.Text="Игра не обнаружена. Проверь клиент запуска."; }
 bool running=false,expired=false;
 for(int i=0;i<8;i++){
 var s=states[i];s.ForeColor=muted;s.Text="Не запущена";
 try{
 var p=games[i];
 if(p!=null&&p.HasExited){Forget80(p);p.Dispose();games[i]=p=null;last[i]=original[i]=0;expired=true;}
 if(p==null){
 foreach(var f in Process.GetProcessesByName(names[i])){if(f.SessionId==session&&p==null)games[i]=p=f;else f.Dispose();}
 }
 starts[i].Enabled=p==null&&(pending<0||pending==i);
 starts[i].Text=pending==i&&p==null?"Отменить":"Играть";
 if(p==null){if(i==pending)s.Text="Ожидание запуска";continue;}
 running=true;if(i==pending)pending=-1;
 if(phase==3){s.Text="CPU test";continue;}
 int index=choices[i].SelectedIndex;
 if(i==0&&OldLauncher()){s.Text="Старый ярлык CS2";continue;}
 if(index==0){Restore(i);s.Text="Настройки игры";s.ForeColor=mint;continue;}
 p.Refresh();long current=p.ProcessorAffinity.ToInt64();
 if(original[i]==0||last[i]==0)original[i]=current;
 long mask=original[i]&masks[index];
 if(mask==0){s.Text="Недоступно";continue;}
 if(current!=mask){if(!Track80(p,original[i],mask,false))continue;p.ProcessorAffinity=new IntPtr(mask);last[i]=mask;p.Refresh();}
 if(p.ProcessorAffinity.ToInt64()!=mask){s.Text="Не применён";continue;}
 s.Text="Применён";s.ForeColor=mint;
 }catch(Exception){s.Text="Нет доступа";s.ForeColor=Color.Orange;}
 }
 RefreshSession();
 note.Text=pending>=0?"Ожидание игры до 5 минут. Отмена прекращает только ожидание.":"Выбери профиль и нажми «Играть». После выхода из последней игры панель закроется сама.";
 int live=Array.FindIndex(games,g=>g!=null);if(live>=0&&live!=focusedGame&&layers.Count==0){installed[live]=true;SelectGame(live);ArrangeGames();}focusedGame=live;if(expired&&!running){feedback.Text="Игра закрыта. Профиль завершён.";Log("Игра закрыта. Завершение профиля.");launchedHere=false;}UpdateHome();
 }
 static int session=Process.GetCurrentProcess().SessionId;
 [STAThread]static void LegacyMain(){bool first;using(var m=new Mutex(true,@"Local\GameModeDesktop",out first)){wake=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\GameModeDesktopWake");if(!first){wake.Set();return;}Application.EnableVisualStyles();Application.Run(new GamePanel());}}
}















