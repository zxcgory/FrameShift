using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
partial class GamePanel {
 const string rulesFile80="app-rules80.ini";
 Dictionary<string,int> rules80=new Dictionary<string,int>(cmp);
 bool bad80;
 static Dictionary<string,int> Parse80(string[] rows){
 var d=new Dictionary<string,int>(cmp);
 foreach(var row in rows){var s=row.Split('|');int g,a;
 if(s.Length!=3||!int.TryParse(s[0],out g)||g<0||g>=8||!int.TryParse(s[2],out a)||a<1||a>5)throw new InvalidDataException();
 d.Add(g+"|"+Rules72.Clean(s[1]),a);}
 return d;}
 void Load80(){try{if(File.Exists(Data(rulesFile80)))rules80=Parse80(File.ReadAllLines(Data(rulesFile80)));}catch{bad80=true;}
 if(!preview)Recover80();}
 void Write80(string file,string[] data){
 string dst=Data(file),tmp=dst+"."+Guid.NewGuid().ToString("N")+".tmp";
 try{File.WriteAllLines(tmp,data);if(File.Exists(dst))File.Replace(tmp,dst,null);else File.Move(tmp,dst);}
 finally{if(File.Exists(tmp))File.Delete(tmp);}}
 int Rule80(int k,string n){int a;return rules80.TryGetValue(k+"|"+n,out a)?a:0;}
 int LiveRule80(string n){
 var active=Enumerable.Range(0,8).Where(i=>games[i]!=null).ToArray();
 if(active.Length!=1)return active.Any(i=>Rule80(i,n)!=0)?1:0;
 return Rule80(active[0],n);}
 bool AllowClose80(int k,string n){
 int a=Rule80(k,n);return !bad80&&LiveRule80(n)!=1&&(a==4||(a==0||a==5)&&levels[k].SelectedIndex==2);}
 IEnumerable<string> Pool80(bool manual){
 if(manual)return backgroundNames;
 return backgroundNames.Concat(rules80.Keys.Select(key=>key.Substring(2)).Where(n=>LiveRule80(n)==2||LiveRule80(n)==3)).Distinct(cmp);}
 bool Skip80(string n,bool manual){
 if(bad80||Block72(n))return true;
 if(manual)return Enumerable.Range(0,8).Any(i=>Rule80(i,n)==1);
 int a=LiveRule80(n);
 if(a!=0&&a!=5&&Locked(n))return true;
 return a==1||a==4||((a==0||a==5)&&phase==0&&!tune.Checked);}
 string Journal80(Process p){return "undo80-"+p.Id+".txt";}
 bool Track80(Process p,long source,long target,bool priority){
 if(preview)return true;
 try{Write80(Journal80(p),new[]{p.ProcessName,p.StartTime.ToUniversalTime().Ticks.ToString(),source.ToString(),target.ToString(),priority?"1":"0"});return true;}catch{return false;}}
 void Forget80(Process p){if(!preview)try{File.Delete(Data(Journal80(p)));}catch{}}
 string recovery80="";
 void Recover80(){
 int restored=0,failed=0;
 var power=Data("power-undo80.txt");
 if(File.Exists(power))try{
 var a=File.ReadAllLines(power);Guid old=Guid.Parse(a[0]),target=Guid.Parse(a[1]);var now=Current();
 if(now==Guid.Empty)throw new IOException();
 if(now==target){if(PowerSetActiveScheme(IntPtr.Zero,ref old)!=0)throw new IOException();restored++;}
 File.Delete(power);}catch{failed++;}
 foreach(var path in Directory.GetFiles(Path.GetDirectoryName(config),"undo80-*.txt"))try{
 int id=int.Parse(Path.GetFileNameWithoutExtension(path).Substring(7));var a=File.ReadAllLines(path);
 Process proc;try{proc=Process.GetProcessById(id);}catch(ArgumentException){File.Delete(path);continue;}
 using(var p=proc){
 if(p.SessionId==session&&p.StartTime.ToUniversalTime().Ticks.ToString()==a[1]&&cmp.Equals(p.ProcessName,a[0])&&!System72(p)){
 long orig=long.Parse(a[2]),applied=long.Parse(a[3]);bool game=names.Contains(a[0],cmp);
 if(!game&&(!backgroundNames.Contains(a[0],cmp)&&(Locked(a[0])||!rules80.Keys.Any(k=>cmp.Equals(k.Substring(2),a[0]))))){failed++;continue;}
 if(orig!=0&&orig!=applied&&p.ProcessorAffinity.ToInt64()==applied&&(orig&masks[0])==orig){p.ProcessorAffinity=new IntPtr(orig);restored++;}
 if(!game&&a[4]=="1"&&p.PriorityClass==ProcessPriorityClass.BelowNormal){p.PriorityClass=ProcessPriorityClass.Normal;restored++;}}}
 File.Delete(path);}catch{failed++;}
 recovery80=restored+" / "+failed;
 if(restored+failed>0)Log("Recovery • "+recovery80);}
 partial class Shell{
 int game80=-1;string app80="";bool notices80;
 void Rules80(){
 if(game80<0){game80=e.chosen;app80="Spotify";}
 var p=Box(body,15);T(p,L("Выберите игру","Select game"),17,white,true,8);var w=new WrapPanel();p.Children.Add(w);
 for(int j=0;j<e.titles.Length;j++){int k=j;Btn(w,e.titles[k],()=>{game80=k;app80="";Go(27);},game80==k);}
 var q=Box(body,15);T(q,L("Приложения • настройки сохраняются сразу","Apps • changes save immediately"),17,white,true,8);
 var tags=new WrapPanel();q.Children.Add(tags);
 foreach(var n in e.rules80.Keys.Where(x=>x.StartsWith(game80+"|")).Select(x=>x.Substring(2)).Concat(new[]{"Telegram","Spotify","OneDrive","Notion","ChatGPT"}).Distinct(cmp)){
 string key=n;Btn(tags,key,()=>{app80=key;Go(27);},cmp.Equals(key,app80));}
 Btn(tags,L("+ Выбрать EXE","+ Choose EXE"),()=>{var d=new Microsoft.Win32.OpenFileDialog{Filter="Applications (*.exe)|*.exe"};if(d.ShowDialog()==true){app80=Rules72.Clean(Path.GetFileName(d.FileName));Go(27);}});
 if(app80!=""){
 var item=Box(body);T(item,app80+"    ·    "+e.titles[game80],18,mint,true,8);
 bool locked=e.Locked(app80)||e.keep[game80].Contains(app80);
 if(locked)T(item,L("Приложение уже защищено. Правило не отменяет защиту и исключения.","Already protected. Rules never override protections or exclusions."),14,white,true,8);
 var opts=english?new[]{"Default","Protect","Lower priority","Lower + other L3","Ask to close","Protect during audio"}:new[]{"По умолчанию","Не трогать","Снизить приоритет","Приоритет + другой L3","Спросить о закрытии","Беречь при звуке"};
 var row=new WrapPanel();item.Children.Add(row);
 for(int j=0;j<opts.Length;j++){int a=j;var b=Btn(row,opts[a],()=>{
 var copy=new Dictionary<string,int>(e.rules80,cmp);string key=game80+"|"+app80;
 if(a==0)copy.Remove(key);else copy[key]=a;
 e.Write80(rulesFile80,copy.Select(x=>x.Key+"|"+x.Value).ToArray());e.rules80=copy;e.bad80=false;e.next=DateTime.MinValue;Go(27);},a==e.Rule80(game80,app80));b.IsEnabled=pid==0&&!e.measuring&&!arming&&(a<=1||!locked)&&(a!=3||groups);}
 }
 T(q,L("Настраивайте до запуска игры. В игровом и максимальном режимах ограничения действуют на свёрнутые и фоновые процессы. Второй L3 доступен при закреплении игры за одним блоком. Закрытие требует подтверждения, окна не открываются заново.","Edit before launch. Gaming and Maximum affect minimized and background apps. Other L3 requires a single L3 game assignment. Closing needs approval and windows will not reopen."),14,muted,false,8);
 Btn(q,Title61(26),()=>Go(26));}
 void Auto80(){
 var p=Box(body);T(p,L("Когда игра запускается","When a game starts"),18,white,true,8);
 T(p,L("Открытая панель распознаёт поддерживаемые игры из любого лаунчера. Автозапуск включает работу в трее после входа в Windows.","A running panel detects supported games from any launcher. Startup runs FrameShift in the tray after Windows sign-in."),14,muted,false,10);
 Btn(p,(e.automatic?"✓  ":"○  ")+L("Запускать с Windows","Start with Windows"),()=>{e.SaveAutomation(!e.automatic);Go(28);},e.automatic);
 Btn(p,(recording?"✓  ":"○  ")+L("Записывать игровые сессии","Record game sessions"),()=>{if(pid!=0)return;recording=!recording;File.WriteAllText(e.Data("trace62.ini"),recording?"1":"0");Go(28);},recording).IsEnabled=pid==0;
 Btn(p,(notices80?"✓  ":"○  ")+L("Уведомления в режиме трея","Tray notifications"),()=>{notices80=!notices80;File.WriteAllText(e.Data("notify80.ini"),notices80?"1":"0");Go(28);},notices80);
 T(p,L("Запись сохраняет локальные CSV. При выключенной записи доступна только базовая история. Уведомления требуют активного значка в трее.","Recording writes local CSVs. Only basic history is available without recording. Notifications require the tray icon."),14,muted,false,12);
 var row=Row(p);Btn(row,Title61(27),()=>Go(27));Btn(row,Title61(29),()=>Go(29));Btn(row,Title61(26),()=>Go(26));
 var q=Box(body);T(q,L("Восстановление после сбоя","Crash recovery"),18,white,true,8);
 T(q,L("При запуске проверяем оставшиеся изменения приоритетов, ядер и плана питания. Восстановлено / ошибок при последней проверке    ","At startup we check pending priority, affinity and power changes. Restored / errors at last check    ")+e.recovery80,14,muted,false,8);
 Btn(q,Title61(25),()=>Go(25));}
 void Notice80(string msg){if(notices80&&e.automatic&&!preview)try{e.tray.ShowBalloonTip(3500,"FrameShift",msg,System.Windows.Forms.ToolTipIcon.Info);}catch{}}

 class Frames80 {
 public long n,slow;public double total;readonly Dictionary<int,int> bins=new Dictionary<int,int>();
 public void Add(double[] frames,int size){
 for(int i=0;i<size;i++){double ms=frames[i];if(ms<=0||ms>60000||double.IsNaN(ms))continue;
 int key=(int)Math.Max(1,Math.Round(ms*100));int old;bins.TryGetValue(key,out old);bins[key]=old+1;n++;total+=ms;if(ms>50)slow++;}}
 public double Low(int percent){if(n<percent)return 0;long need=(n+percent-1)/percent,remain=need;double sum=0;
 foreach(var x in bins.OrderByDescending(x=>x.Key)){long take=Math.Min(x.Value,remain);sum+=take*x.Key;remain-=take;if(remain==0)break;}
 return 100000*need/sum;}
 public double Fps{get{return n==0?0:1000*n/total;}}}
 Frames80 session80=new Frames80();int lost80;double[] buffer80=new double[32768];
 void Complete80(){
 if(!preview&&pid!=0&&currentLog!="")try{
 if(reader!=null&&livePid==pid){int n=Sample62(buffer80,buffer80.Length);if(n>=0)session80.Add(buffer80,n);else lost80++;}
 var z=session80;if(z.n==0){session80=new Frames80();lost80=0;return;}
 File.WriteAllLines(currentLog+".summary",new[]{title,DateTime.Now.ToString("s"),z.n.ToString(),z.Fps.ToString("F2",CultureInfo.InvariantCulture),z.Low(100).ToString("F2",CultureInfo.InvariantCulture),z.Low(1000).ToString("F2",CultureInfo.InvariantCulture),z.slow.ToString(),lost80.ToString()});
 }catch{traceIssue=L("Отчёт не сохранён","Report not saved");}
 session80=new Frames80();lost80=0;}
 string report80="";
 void Sessions80(){
 var logs=Logs().Where(f=>File.Exists(f+".summary")).Take(200).ToArray();
 if(!logs.Contains(report80))report80=logs.FirstOrDefault();
 var top=Row(body);Btn(top,L("Настроить запись","Recording options"),()=>Go(28));Btn(top,L("Подробнее","Details"),()=>{lastLog=report80??"";Go(19);});Btn(top,L("Обновить","Refresh"),()=>Go(29));
 if(report80==null){T(Box(body),L("Для отчёта включите запись сессий, запустите игру и завершите её. Требуются кадры DXGI.","Enable recording, play and exit a game. Reports require DXGI frames."),16,white,true);return;}
 var buttons=new WrapPanel();body.Children.Add(buttons);foreach(var file in logs.Take(8))Btn(buttons,File.GetCreationTime(file).ToString("dd.MM HH:mm"),()=>{report80=file;Go(29);},file==report80);
 try{
 var x=File.ReadAllLines(report80+".summary");var p=Box(body,16);T(p,x[0]+"    ·    "+x[1].Replace('T',' '),18,white,true,6);
 T(p,x[3]+" FPS      1% Low   "+(x[4]=="0.00"?"—":x[4])+"       0.1% Low   "+(x[5]=="0.00"?"—":x[5]),21,mint,true,6);
 T(p,L("Кадры > 50 мс    ","Frames > 50 ms    ")+x[6]+" / "+x[2]+L("    ·    Пропущено интервалов    ","    ·    Dropped intervals    ")+x[7],14,muted,false,6);
 foreach(var prev in logs.SkipWhile(f=>f!=report80).Skip(1)){var y=File.ReadAllLines(prev+".summary");if(y.Length<8||y[0]!=x[0])continue;
 T(p,L("Предыдущая сессия этой игры    ","Previous session for this game    ")+y[3]+" FPS    ·    1% Low   "+y[4]+L("    Сцены могут отличаться.","    Scenes may differ."),14,white,false,5);break;}
 var rows=File.ReadLines(report80).Skip(1).Select(a=>a.Split(';')).Where(a=>a.Length>=11).ToArray();
 if(rows.Length==0)return;
 var problem=rows.Where(a=>Number6(a[4],@"(\d+)")>0).ToArray();
 T(p,problem.Length==0?L("В интервалах нет кадров дольше 50 мс.","No frames over 50 ms in sampled intervals."):problem.Any(a=>Number6(a[6],@"(\d+)")>=95)?L("При просадках GPU достигал 95%. Сравните ту же сцену с меньшей нагрузкой на графику.","GPU reached 95% during drops. Try lower graphics load in the same scene."):L("Сопоставьте просадки с фоновыми приложениями и отчётом ETW.","Compare stalls with other apps and ETW data."),14,white,true);
 foreach(int idx in new[]{2,5,6,8,9}){
 var series=rows.Where(a=>a[idx].Any(char.IsDigit)).Select(a=>Number6(a[idx],@"([\d.,]+)")).ToArray();if(series.Length==0)continue;
 var card=Box(body,12);string unit=idx==2?"FPS":(idx==5||idx==8?"CPU":"GPU")+(idx<8?" %":" °C");
 T(card,unit+L("   ·   Пик ","   ·   Peak ")+series.Max().ToString("F1"),15,white,true);
 Chart6(card,series.Where((d,i)=>i%Math.Max(1,(series.Length+479)/480)==0).ToArray(),unit,idx>=8?mint:accent);}
 }catch{T(body,L("Ошибка чтения отчёта","Report read error"));}}
 public bool Idle80(){return !IsVisible||WindowState==System.Windows.WindowState.Minimized;}
 DateTime sensor80;
 public bool Skip80(){
 if(!Idle80()||e.measuring||arming||e.phase>0||e.layers.Count>0||desktop||pid!=0||e.games.Any(g=>g!=null))return false;
 if(DateTime.UtcNow<sensor80)return true;sensor80=DateTime.UtcNow.AddSeconds(12);return false;}

 const string Publisher801="zxcgory/FrameShift",Key801="0XofnmmcUJiDmU2LgwNj6OwCxW5AdJ6Um8nl/SWhi2+y0fGY9sxQa9It+itr17N1lb7IXVK06L+BMrlb49GoVQ4UZDcg7uOA4eUL8PE+MgwldMaz4P+LGkphz00bvvq7WyTqfBY9gW24WMJB8pp6lNbUvApjX/Ukq4TJ71K1k30AAQTbGozfHzdD+FIJAjT+Y/LosVS81RjXA/4PHnr2mARDMZmzzu/SKV13P8Q0UVC5pwa5n6kzGlzfeJ35+Y+lKzvIAG+VdZQ3MXeSGJYjShSGL+oj2QkaLl7nD4vzzIKkJM1uFdNDo9Rpk0C0P5GwcuW/B0fm44UYXfHkv2v3aPW/uwnnByB+yr2ThRCKEQviHCPdCc9pMT/mxBimC0YUOBunmRRsc3TTJCNAnBkpCPDklIVFFGwgP6kBVS3TgIqjjvZ80cIUJAD1WZk6SGtvk8QN/8U6RA4Lgxv3+cLySEkl6PfnHkIv6P1hmM1lol8rr7A098LKcMmeDnoM8+Bx";
 const string trust80="updates80.ini";bool checking80;string news80="";
 static bool Verify80(byte[] file,byte[] sig,string key){
 using(var rsa=new System.Security.Cryptography.RSACryptoServiceProvider()){
 rsa.PersistKeyInCsp=false;var modulus=Convert.FromBase64String(key);if(modulus.Length<256||modulus.Length>512)return false;
 rsa.ImportParameters(new System.Security.Cryptography.RSAParameters{Modulus=modulus,Exponent=new byte[]{1,0,1}});
 return rsa.VerifyData(file,System.Security.Cryptography.CryptoConfig.MapNameToOID("SHA256"),sig);}}
 static bool Slug80(string s){return System.Text.RegularExpressions.Regex.IsMatch(s,@"\A[A-Za-z0-9_-]+/[A-Za-z0-9_-][A-Za-z0-9_.-]*\z");}
 async void Update80(){
 var opt=e.Read(trust80);if(preview||checking80||opt.Length!=2||!Slug80(opt[0]))return;
 checking80=true;news80=L("Проверяем релиз…","Checking release…");
 try{
 using(var client=new System.Net.WebClient()){
 client.Headers["User-Agent"]="FrameShift/8.1.9";
 string url="https://github.com/"+opt[0]+"/releases/latest/download/";
 string tag=null;
 if(cmp.Equals(opt[0],Publisher801)){
 if(opt[1]!=Key801)throw new InvalidDataException();
 var list=await client.DownloadStringTaskAsync(new Uri("https://api.github.com/repos/"+Publisher801+"/releases?per_page=20"));
 var match=System.Text.RegularExpressions.Regex.Match(list,"\"tag_name\"\\s*:\\s*\"v([0-9]+\\.[0-9]+\\.[0-9]+)-preview\"");
 if(!match.Success)throw new InvalidDataException();
 tag=match.Groups[1].Value;
 url="https://github.com/"+Publisher801+"/releases/download/v"+tag+"-preview/";}
 var msg=await client.DownloadDataTaskAsync(new Uri(url+"release.txt"));
 var sig=await client.DownloadDataTaskAsync(new Uri(url+"release.sig"));
 if(!Verify80(msg,sig,opt[1]))throw new InvalidDataException();
 var meta=System.Text.Encoding.ASCII.GetString(msg).Trim().Split('|');Version ver;
 if(meta.Length!=2||!Version.TryParse(meta[0],out ver)||!System.Text.RegularExpressions.Regex.IsMatch(meta[1],"^[a-fA-F0-9]{64}$"))throw new InvalidDataException();
 if(tag!=null&&ver.ToString()!=tag)throw new InvalidDataException();
 if(ver<=new Version("8.1.9")){news80=L("Новых версий нет","Up to date");return;}
 var exe=await client.DownloadDataTaskAsync(new Uri(url+"FrameShift-Setup.exe"));
 using(var sha=System.Security.Cryptography.SHA256.Create())if(!cmp.Equals(BitConverter.ToString(sha.ComputeHash(exe)).Replace("-",""),meta[1]))throw new InvalidDataException();
 var dst=e.Data("FrameShift-"+ver+"-Setup.exe");if(!File.Exists(dst))using(var stream=new FileStream(dst,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(exe,0,exe.Length);
 using(var sha=System.Security.Cryptography.SHA256.Create())if(!cmp.Equals(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(dst))).Replace("-",""),meta[1]))throw new InvalidDataException();
 news80=L("Проверенное обновление • ","Verified update • ")+dst;Notice80(news80);}}
 catch{news80=L("Релиз недоступен или проверка подписи не пройдена.","Release unavailable or verification failed.");}
 finally{checking80=false;}}
 void Distribution80(){
 var p=Box(body);T(p,L("Перенос настроек","Transfer settings"),18,white,true,6);
 T(p,L("Профили, исключения, горячие клавиши, вид и запись. Службы, пути запуска, ключ доверия и автозагрузка привязаны к ПК. При импорте панель сохранит копию и закроется. Используйте только доверенные файлы.","Profiles, exclusions, hotkeys, display and recording. Services, launch paths, trust and startup stay local. Import saves a backup and exits. Use only trusted files."),14,muted,false,8);
 var row=Row(p);
 Btn(row,L("Экспорт","Export"),()=>{var d=new Microsoft.Win32.SaveFileDialog{Filter="FrameShift (*.fs8)|*.fs8",FileName="FrameShift.fs8"};if(d.ShowDialog()==true)File.WriteAllLines(d.FileName,Export80());},true);
 Btn(row,L("Импорт…","Import…"),()=>{
 if(pid!=0||e.measuring||e.workerBusy||e.samplingRam||arming||traceBusy71||e.pending>=0||checking80)throw new IOException("Busy");
 var d=new Microsoft.Win32.OpenFileDialog{Filter="FrameShift (*.fs8)|*.fs8"};if(d.ShowDialog()!=true)return;
 if(new FileInfo(d.FileName).Length>1048576)throw new InvalidDataException();
 var map=Read80(File.ReadAllLines(d.FileName));
 if(MessageBox.Show(L("Заменить переносимые настройки и закрыть FrameShift?","Replace portable settings and exit FrameShift?"),"FrameShift",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
 var snapshot=Snapshot();try{foreach(var item in map){if(item.Value==null)File.Delete(e.Data(item.Key));else File.WriteAllBytes(e.Data(item.Key),item.Value);}}
 catch{Restore6(snapshot);throw;}e.quit=true;Close();});
 Btn(row,Title61(13),()=>Go(13));
 var q=Box(body);T(q,L("Подписанные обновления GitHub","Signed GitHub updates"),18,white,true,6);
 T(q,L("Официальный канал Preview • zxcgory/FrameShift. При запуске проверяем подпись и скачиваем новые версии. Установщик запускаете вы после выхода из FrameShift.","Official Preview channel • zxcgory/FrameShift. Startup checks the signature and downloads newer versions. Run the installer yourself after exiting FrameShift."),14,muted,false,8);
 Btn(q,L("Включить обновления Preview","Enable Preview updates"),()=>{if(checking80)return;e.Write80(trust80,new[]{Publisher801,Key801});Go(30);Update80();},true);
 var advanced=new StackPanel();var advancedBox=new Expander{Header=L("Другой издатель","Custom publisher"),Foreground=B(white),Content=advanced};q.Children.Add(advancedBox);
 var saved=e.Read(trust80);var repo=new TextBox{Text=saved.FirstOrDefault()??"",Padding=new Thickness(7),MaxLength=150,ToolTip="owner/repo"};
 var key=new TextBox{Text=saved.Skip(1).FirstOrDefault()??"",Padding=new Thickness(7),MaxLength=700,ToolTip="Base64 RSA modulus"};
 T(advanced,L("Репозиторий   owner/repo","Repository   owner/repo"),13,muted);advanced.Children.Add(repo);T(advanced,L("Открытый ключ • модуль Base64","Public key • Base64 modulus"),13,muted);advanced.Children.Add(key);
 var buttons=Row(q);Btn(advanced,L("Включить и проверить","Enable and check"),()=>{if(checking80)return;var m=Convert.FromBase64String(key.Text.Trim());if(m.Length<256||m.Length>512||!Slug80(repo.Text.Trim())||cmp.Equals(repo.Text.Trim(),Publisher801)&&key.Text.Trim()!=Key801)throw new InvalidDataException();e.Write80(trust80,new[]{repo.Text.Trim(),key.Text.Trim()});Update80();});
 Btn(buttons,L("Отключить","Disable"),()=>{if(!checking80){File.Delete(e.Data(trust80));news80="";Go(30);}});
 var state=T(q,"",14,mint,true);updates.Add(()=>state.Text=news80!=""?news80:File.Exists(e.Data(trust80))?L("Включено","Enabled"):L("Выключено","Off"));}
 IEnumerable<string> Portable80(){return files6.Where(x=>x!="windows-options.txt"&&x!="power62.txt");}
 byte[] PortableData80(string name){
 if(name!="display6.ini")return File.ReadAllBytes(e.Data(name));
 var a=e.Read(name);if(a.Length>6)a[6]="";return System.Text.Encoding.UTF8.GetBytes(string.Join("\n",a)+"\n");}
 string[] Export80(){
 return new[]{"FrameShift8|"+string.Join(",",masks)}.Concat(Portable80().Select(n=>n+"|"+(File.Exists(e.Data(n))?Convert.ToBase64String(PortableData80(n)):"-"))).ToArray();}
 Dictionary<string,byte[]> Read80(string[] rows){
 if(rows.Length!=Portable80().Count()+1||!rows[0].StartsWith("FrameShift8|"))throw new InvalidDataException();
 var map=new Dictionary<string,byte[]>();foreach(var row in rows.Skip(1)){
 var f=row.Split('|');if(f.Length!=2||!Portable80().Contains(f[0]))throw new InvalidDataException();
 var bytes=f[1]=="-"?null:Convert.FromBase64String(f[1]);map.Add(f[0],bytes);
 if(bytes==null)continue;var content=System.Text.Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
 var lines=content.TrimEnd('\r','\n').Split(new[]{"\r\n","\n"},StringSplitOptions.None);
 if(f[0]=="display6.ini"){
 var values=content.Replace("\r","").Split('\n');if(values.Length>=8){values[6]=e.Read("display6.ini").Skip(6).FirstOrDefault()??"";map[f[0]]=System.Text.Encoding.UTF8.GetBytes(string.Join("\n",values));}}
 if(f[0]==rulesFile80&&content.Length>0)Parse80(lines);
 if(f[0]==guardFile)Rules72.Parse(lines);
 if(f[0]=="profiles.txt"&&rows[0]!="FrameShift8|"+string.Join(",",masks))map[f[0]]=null;
 if(f[0]=="keep-modes.txt"&&(lines.Length!=8||lines.Any(s=>!System.Text.RegularExpressions.Regex.IsMatch(s,@"^[012]\|"))))throw new InvalidDataException();
 }return map;}
 void Reset80(){
 if(e.games.Any(x=>x!=null)||e.pending>=0||e.workerBusy||e.measuring||arming||traceBusy71||e.samplingRam)throw new IOException("Busy");
 var todo=new List<int>();
 for(int i=0;i<keys63.Length;i++){string f=Backup63(i);if(!File.Exists(f))continue;var b=File.ReadAllBytes(f);if(b.Length!=1||b[0]>1||Read63(i)<0)throw new InvalidDataException();if(Read63(i)!=b[0])todo.Add(i);}
 if(MessageBox.Show(L("Вернуть сохранённые значения Windows и отключить автозапуск FrameShift? Профили останутся.","Restore saved Windows values and disable FrameShift startup? Profiles will stay.")+"\n"+string.Join("\n",todo.Select(Label63)),"FrameShift",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
 foreach(int i in todo){int old=1-File.ReadAllBytes(Backup63(i))[0];using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(paths63[i],true))Change63(Backup63(i),old,1-old,true,()=>Read63(i),v=>key.SetValue(keys63[i],v,Microsoft.Win32.RegistryValueKind.DWord));}
 if(e.automatic)e.SaveAutomation(false);e.RestoreServices();e.Power(false);Go(25);}
#if PREVIEW
 void Mock80(){
 string dir=Path.Combine(Environment.CurrentDirectory,"demo80");Directory.CreateDirectory(dir);e.config=Path.Combine(dir,"profiles.txt");e.recovery80="0 / 0";
 var path=e.Data("trace62-demo.csv");var rows=new List<string>{"test"};
 for(int j=0;j<90;j++){int cpu=32+(int)(Math.Sin(j*0.25)*8),gpu=78+(int)(Math.Cos(j*0.27)*14);
 rows.Add("Demo;2026-01-01T10:00:00;"+(j==43?107:215+cpu)+";165;"+(j==43?"1":"0")+";"+cpu+" %;"+gpu+" %;50 %;"+(60+cpu/3)+" °C;"+(51+gpu/5)+" °C;500;7;");}
 File.WriteAllLines(path,rows);File.WriteAllLines(path+".summary",new[]{"Demo • Тестовые данные","2026-01-01 10:00","44000","244.44","161.85","83.12","1","0"});
 using(var proc=Process.GetCurrentProcess()){
 var name=proc.ProcessName;var oldNames=e.names;var before=proc.ProcessorAffinity.ToInt64();var target=before&(before-1);
 try{
 e.names=new[]{name};proc.ProcessorAffinity=new IntPtr(target);
 e.Write80(e.Journal80(proc),new[]{name,proc.StartTime.ToUniversalTime().Ticks.ToString(),before.ToString(),target.ToString(),"0"});
 e.Recover80();proc.Refresh();if(proc.ProcessorAffinity.ToInt64()!=before)throw new Exception("Recovery");
 e.Write80(e.Journal80(proc),new[]{name,"0",target.ToString(),before.ToString(),"0"});
 e.Recover80();proc.Refresh();if(proc.ProcessorAffinity.ToInt64()!=before)throw new Exception("PID reuse");
 File.WriteAllText("recovery-test.txt","Real process affinity recovery and stale identity OK");
 }finally{proc.ProcessorAffinity=new IntPtr(before);e.names=oldNames;}}}
 void Test80(){
 var savedRules=e.rules80;var game=e.games[0];var prevPhase=e.phase;
 try{e.games[0]=Process.GetCurrentProcess();e.rules80=Parse80(new[]{"0|Notion|1","1|Notion|4","0|SampleTools|2","0|AnotherApp|4","0|Spotify|5"});
 if(e.LiveRule80("Notion")!=1||!e.Skip80("Notion",false)||!e.Pool80(false).Contains("SampleTools")||!e.AllowClose80(0,"AnotherApp")||e.AllowClose80(0,"SampleTools"))throw new Exception("precedence");
 }finally{e.rules80=savedRules;e.games[0]=game;e.phase=prevPhase;}
 var f=new Frames80();f.Add(Enumerable.Repeat(10.0,999).Concat(new[]{100.0}).ToArray(),1000);
 if(f.slow!=1||Math.Abs(f.Low(1000)-10)>0.001||Math.Abs(f.Low(100)-1000.0/19)>0.001)throw new Exception("low");
 if(Parse80(new[]{"1|Music.exe|3"})["1|Music"]!=3)throw new Exception("rule");
 Read80(Export80());var rows=Export80();rows[1]="../outside|-";try{Read80(rows);throw new Exception("path");}catch(InvalidDataException){}
 using(var key=new System.Security.Cryptography.RSACryptoServiceProvider(2048)){
 key.PersistKeyInCsp=false;var bytes=new byte[]{1,2,3};string pub=Convert.ToBase64String(key.ExportParameters(false).Modulus);
 byte[] sig=key.SignData(bytes,System.Security.Cryptography.CryptoConfig.MapNameToOID("SHA256"));
 if(!Verify80(bytes,sig,pub))throw new Exception("signature");bytes[0]=0;if(Verify80(bytes,sig,pub))throw new Exception("tamper");}
 File.WriteAllText("release-test.txt","Rules, frame lows, settings round trip, traversal blocked, RSA valid and tampered OK");}
#endif
 }}

