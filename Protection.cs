using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;

partial class GamePanel {
 [DllImport("GameMetrics.dll")] static extern int Sessions72([Out]int[] ids,int cap,int flags);
 const string guardFile="protection72.ini";
 static readonly string[] voice72={"Teams","ms-teams","Slack","Zoom","Telegram","Viber","WhatsApp","MAX","ts3client_win64","ts3client_win32","TeamSpeak","Mumble","Guilded","Vesktop","Skype","Signal","Element","TeamSpeak3","Webex","CiscoCollabHost","SteamChat"};
 static readonly string[] helpers72={"EAAntiCheat.GameServiceLauncher","BEService_x64","vgtray","vgc","vgk","ACE-BASE","ACE-Service","ACE-GAME","SGuard64","SGuard32","PnkBstrA","PnkBstrB","mhyprot2","EQU8","XignCode","xhunter1","EasyAntiCheat","EasyAntiCheat_EOS","BEService","FACEIT","FACEITClient","FACEITService","AntiCheatExpert"};
 static readonly string[] windows72={"System","Registry","Idle","smss","csrss","wininit","winlogon","lsass","services","svchost","dwm","sihost","fontdrvhost","taskhostw","audiodg","WmiPrvSE","MsMpEng","SecurityHealthService","SecurityHealthSystray","spoolsv","SearchIndexer","StartMenuExperienceHost","ShellExperienceHost","RuntimeBroker","explorer","ctfmon","conhost","SystemSettings","FrameShift","MemoryWorker"};
 static readonly string[] extras72={"UbisoftConnect","UbisoftGameLauncher","UbisoftGameLauncher64","upc","RockstarService","SocialClubHelper","EpicWebHelper","steamwebhelper","GameOverlayUI","Origin","EAConnect_microsoft","EALauncher","EADesktop","Battle.net","Agent","RiotClientServices"};
 static readonly string[] desktop72={"Widgets","WidgetService","OneDrive","PhoneExperienceHost","YourPhone","CrossDeviceService","WindowsTerminal","PowerToys","msedgewebview2","GameBar","GameBarFTServer","Microsoft.SharePoint"};
 class Rules72 {
 public int flags=63,delay=30;
 public HashSet<string> added=new HashSet<string>(cmp);
 public bool Has(int bit){return (flags&bit)!=0;}
 public static string Clean(string s){
 s=s.Trim();if(s.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))s=s.Substring(0,s.Length-4).Trim();
 if(s.Length==0||s.Length>128||s.IndexOfAny(Path.GetInvalidFileNameChars())>=0||s=="."||s=="..")throw new FormatException("Имя EXE без пути / EXE name only");
 return s;}
 public string[] Lines(){return new[]{flags.ToString(),delay.ToString()}.Concat(added.OrderBy(x=>x,cmp)).ToArray();}
 public static Rules72 Parse(string[] a){
 var r=new Rules72();if(a.Length==0)return r;
 int flags,delay;if(a.Length<2||!int.TryParse(a[0],out flags)||flags<0||flags>63||!int.TryParse(a[1],out delay)||!new[]{0,15,30,60,120}.Contains(delay))throw new InvalidDataException();
 r.flags=flags;r.delay=delay;foreach(var n in a.Skip(2))r.added.Add(Clean(n));return r;}
 public int Kind(string n){
 if(added.Contains(n))return 1;
 if(windows72.Contains(n,cmp)||n.StartsWith("SecurityHealth",StringComparison.OrdinalIgnoreCase))return 2;
 if(helpers72.Any(h=>n.StartsWith(h,StringComparison.OrdinalIgnoreCase))||new[]{"anti-cheat","anticheat","battleye","easyanticheat","faceit","xigncode"}.Any(s=>n.IndexOf(s,StringComparison.OrdinalIgnoreCase)>=0))return 3;
 if(n.StartsWith("Discord",StringComparison.OrdinalIgnoreCase)||Has(4)&&voice72.Contains(n,cmp))return 4;
 if(Has(32)&&new[]{"guard","shield","antitamper","anti_tamper","anti_cheat","gameprotect","ace-","ace_","safengine","wellbia"}.Any(s=>n.IndexOf(s,StringComparison.OrdinalIgnoreCase)>=0))return 7;
 if(Has(8)&&extras72.Contains(n,cmp))return 5;
 if(Has(16)&&desktop72.Contains(n,cmp))return 6;
 return 0;}
 }
 Rules72 rules72=new Rules72();bool bad72;
 readonly Dictionary<string,DateTime> recent72=new Dictionary<string,DateTime>(cmp);
 void Load72(){try{var path=Data(guardFile);if(File.Exists(path))rules72=Rules72.Parse(File.ReadAllLines(path));}catch{bad72=true;}}
 void Store72(Rules72 fresh){
 var path=Data(guardFile);var tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
 try{File.WriteAllLines(tmp,fresh.Lines());if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);}
 finally{if(File.Exists(tmp))File.Delete(tmp);}
 rules72=fresh;bad72=false;recent72.Clear();next=DateTime.MinValue;
 if(altered.Count>0)UndoTasks(new HashSet<int>(),0);}
 static bool Related72(string a,string b){return a.StartsWith(b,StringComparison.OrdinalIgnoreCase)||b.StartsWith(a,StringComparison.OrdinalIgnoreCase);}
 static void Hold72(Dictionary<string,DateTime> recent,HashSet<string> active,DateTime now,int seconds){
 foreach(var name in recent.Keys.ToArray())if(recent[name]<=now)recent.Remove(name);
 if(seconds>0)foreach(var n in active)recent[n]=now.AddSeconds(seconds);active.UnionWith(recent.Keys);}
 HashSet<string> Sound72(bool force=false){
 if(bad72)return null;
 try{
 var result=new HashSet<string>(cmp);int mode=force?3:rules72.flags&3;
 if(mode!=0){
 int[] ids=new int[512];int count=Sessions72(ids,ids.Length,mode);if(count<0)return null;
 foreach(int pid in ids.Take(count).Where(id=>id>0).Distinct()){
 try{using(var a=Process.GetProcessById(pid))result.Add(a.ProcessName);}
 catch(ArgumentException){return null;}}
 }
 Hold72(recent72,result,DateTime.UtcNow,rules72.delay);return result;
 }catch{return null;}}
 bool Block72(string name){return bad72||rules72.Kind(name)!=0||names.Contains(name,cmp);}
 static bool System72(Process proc){
 try{var file=proc.MainModule.FileName;return string.IsNullOrEmpty(file)||file.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows)+@"\",StringComparison.OrdinalIgnoreCase);}
 catch{return true;}}
 partial class Shell{
 void Edit72(Action<Rules72> edit){
 var fresh=Rules72.Parse(e.rules72.Lines());edit(fresh);double pos=scroll.VerticalOffset;e.Store72(fresh);Go(26);scroll.ScrollToVerticalOffset(pos);}
 void Protect72(){
 var rule=e.rules72;
 if(e.bad72)T(body,L("Ошибка правил. Действия с фоном приостановлены. Сохраните настройки заново.","Cannot read protection rules. Background actions paused. Save the settings again."),14,white,true,6);
 var p=Box(body,15);
 T(p,L("Никогда не ограничивать","Always protect"),18,white,true,5);
 T(p,L("Игры, Discord, известные античиты и системные процессы Windows защищены постоянно. Дополнительные правила общие для всех игр.","Games, Discord, known anti-cheats and Windows system processes stay protected. Additional rules apply to all games."),14,muted,false,10);
 var ru=new[]{"Воспроизведение звука","Активный микрофон","Голосовые чаты","Помощники игровых клиентов","Компоненты рабочего стола","Дополнительная защита античитов"};
 var en=new[]{"Audio playback","Active microphone","Voice chat apps","Game client helpers","Desktop components","Extended anti-cheat protection"};
 var desc=english?new[]{"Active output session, including music","Active capture session, including calls","Teams, Zoom, Telegram, TeamSpeak, Slack and more, even idle","Steam WebHelper, Epic WebHelper, EA, Ubisoft and others","Widgets, OneDrive, Phone Link and others","Also skip names containing Guard, Shield, AntiTamper or similar terms"}:new[]{"Приложения с активным выводом звука, включая музыку","Приложения с активной записью звука, включая звонки","Teams, Zoom, Telegram, TeamSpeak, Slack и другие, даже без звонка","Steam WebHelper, Epic WebHelper, EA, Ubisoft и другие","Widgets, OneDrive, Связь с телефоном и другие","Пропускать также имена с Guard, Shield, AntiTamper и похожими словами"};
 for(int j=0;j<6;j++){
 int i=j,bit=1<<i;var row=new DockPanel{Margin=new Thickness(0,3,0,3)};p.Children.Add(row);
 bool on=rule.Has(bit);var button=Btn(row,on?L("✓  Вкл.","✓  On"):L("Выкл.","Off"),()=>Edit72(r=>r.flags^=bit),on,92);
 DockPanel.SetDock(button,System.Windows.Controls.Dock.Right);button.ToolTip=desc[i];System.Windows.Automation.AutomationProperties.SetName(button,(english?en:ru)[i]+" "+button.Content);
 var stack=new StackPanel();row.Children.Add(stack);T(stack,(english?en:ru)[i],15,white,true);T(stack,desc[i],13,muted);}
 var w=new WrapPanel{Margin=new Thickness(0,9,0,0)};p.Children.Add(w);
 T(w,L("После паузы в звуке   ","After audio stops   "),14,white,true).VerticalAlignment=VerticalAlignment.Center;
 foreach(int s in new[]{0,15,30,60,120})Btn(w,s+L(" с"," s"),()=>Edit72(r=>r.delay=s),rule.delay==s);
 var q=Box(body,15);T(q,L("Мои исключения","My exclusions"),18,white,true,5);
 T(q,L("Добавьте приложение по имени EXE. Правило действует на все процессы с этим именем.","Add an EXE name to protect all processes with that name."),14,muted,false,10);
 var r2=Row(q);var input=new TextBox{Width=214,MaxLength=132,FontSize=15,Padding=new Thickness(9,7,9,7),Margin=new Thickness(0,0,10,5),Background=B(ink),Foreground=B(white),CaretBrush=B(white),ToolTip="Spotify.exe"};
 r2.Children.Add(input);Btn(r2,L("Добавить","Add"),()=>Edit72(r=>r.added.Add(Rules72.Clean(input.Text))),true);
 Btn(r2,L("Выбрать EXE","Choose EXE"),()=>{var d=new Microsoft.Win32.OpenFileDialog{Filter="Applications (*.exe)|*.exe"};if(d.ShowDialog()==true)Edit72(r=>r.added.Add(Rules72.Clean(Path.GetFileName(d.FileName))));});
 var tags=new WrapPanel();q.Children.Add(tags);foreach(var name in rule.added.OrderBy(n=>n,cmp))Btn(tags,name+"   ×",()=>Edit72(r=>r.added.Remove(name)));
 var info=Box(body,15);var head=Row(info);T(head,L("Защита сейчас    ","Protection now    "),18,white,true);var lines=new StackPanel();info.Children.Add(lines);
 Action refresh=()=>{
 lines.Children.Clear();var active=e.Sound72();
 if(active==null){T(lines,L("Аудиосеансы недоступны. Действия с фоном приостановлены.","Audio sessions unavailable. Background actions paused."),14,mint,true);return;}
 var seen=new HashSet<string>(cmp);foreach(var proc in Process.GetProcesses())using(proc)try{if(proc.SessionId==session)seen.Add(proc.ProcessName);}catch{}
 string[] kinds=english?new[]{"Audio or cooldown","My exclusions","Windows","Anti-cheat","Voice chat","Game helpers","Desktop","Name match"}:new[]{"Звук или пауза","Мои исключения","Windows","Античиты","Голосовые чаты","Игровые клиенты","Рабочий стол","По имени"};
 for(int k=0;k<kinds.Length;k++){
 var names=seen.Where(n=>k==0?active.Any(a=>Related72(a,n)):rule.Kind(n)==k).OrderBy(n=>n,cmp).ToArray();
 if(names.Length>0)T(lines,kinds[k]+"    ·    "+string.Join(", ",names),14,k==0?mint:muted,false,5);}
 };
 Btn(head,L("Обновить","Refresh"),refresh);refresh();var nextRefresh=DateTime.UtcNow.AddSeconds(6);updates.Add(()=>{if(IsVisible&&WindowState!=System.Windows.WindowState.Minimized&&DateTime.UtcNow>=nextRefresh){nextRefresh=DateTime.UtcNow.AddSeconds(6);refresh();}});
 T(info,L("Правила защищают от закрытия окон, смены приоритета, переноса на другие ядра и обычной очистки ОЗУ. Глубокая и максимальная очистка действуют на всю систему. Отключение правила не снимает остальные исключения.","Covers window closing, priority changes, affinity and normal RAM cleanup. Deep and maximum cleanup operate system-wide. Other exclusions still apply when a rule is off."),13,muted,false,10);
 Btn(info,L("Вернуть стандартные правила","Restore default rules"),()=>Edit72(r=>{r.flags=63;r.delay=30;}));}
#if PREVIEW
 void Test72(){
 var r=new Rules72();r.added.Add(Rules72.Clean("My Audio.EXE"));r=Rules72.Parse(r.Lines());
 if(r.Kind("TestGuard")!=7||r.Kind("my audio")!=1||r.Kind("Telegram")!=4||r.Kind("steamwebhelper")!=5||r.Kind("Widgets")!=6)throw new Exception("rules");
 r.flags=0;if(r.Kind("TestGuard")!=0||r.Kind("Teams")!=0||r.Kind("Discord")!=4||r.Kind("lsass")!=2||r.Kind("EasyAntiCheat_EOS")!=3||r.Kind("BEService")!=3||r.Kind("vgc")!=3)throw new Exception("core rules");
 var dict=new Dictionary<string,DateTime>(cmp);var set=new HashSet<string>(cmp){"Music"};var now=DateTime.UtcNow;
 Hold72(dict,set,now,30);set.Clear();Hold72(dict,set,now.AddSeconds(29),30);if(!set.Contains("Music"))throw new Exception("hold");set.Clear();Hold72(dict,set,now.AddSeconds(31),30);if(set.Count!=0)throw new Exception("expiry");
 var old=e.rules72;try{e.rules72=r;if(!e.Locked("my audio")||e.Quiet("my audio")||!e.Block72("my audio")||!e.Block72("BEService")||!e.Block72("svchost"))throw new Exception("Protection gates");}finally{e.rules72=old;}
 var log=new List<string>();foreach(int i in new[]{1,2,3})log.Add(i+"="+Sessions72(new int[512],512,i));
 File.WriteAllText("protection-test.txt","Rules, persistence format, cooldown OK; session counts "+string.Join(", ",log));}
#endif
 }}

