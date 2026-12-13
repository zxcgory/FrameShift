using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
partial class GamePanel {
 partial class Shell {
 string Name63(int i){if(i==31)return L("Горячие клавиши","Shortcuts");if(i>=27)return (english?new[]{"App rules","Automation","Sessions","Transfer & updates"}:new[]{"Правила приложений","Автоматизация","Сессии","Перенос и обновления"})[i-27];if(i==26)return L("Защита приложений","App protection");return (english?new[]{"PC check","Windows","Registry","Undo changes"}:new[]{"Проверка ПК","Windows","Реестр","Откат изменений"})[i-22];}
 string Hint63(int i){if(i==31)return L("Работают и в трее","Also active in the tray");if(i>=27)return (english?new[]{"Per-game background actions","Startup, recording and recovery","Recorded DXGI frames • lows use 0.01 ms bins","Local files and trusted releases"}:new[]{"Отдельные действия для каждой игры","Запуск, запись и восстановление","Кадры DXGI • для Low время округляется до 0,01 мс","Локальные файлы и доверенные релизы"})[i-27];if(i==26)return L("Для всех игр • Настройки сохраняются сразу","All games • Changes save immediately");return (english?new[]{"Read-only • This account","Review one preference at a time","Check startup entries and uninstall commands","Original values saved before changes"}:new[]{"Только чтение  •  Текущая учётная запись","Выберите параметр для просмотра изменений","Проверка автозагрузки и команд удаления программ","Исходные значения сохранены перед изменением"})[i-22];}
 void Nav63(int k){
 var groups=new[]{new[]{0,22,21},new[]{1,2,27},new[]{23,26,24,20,12,15,16},new[]{3,11},new[]{5,29,18,9,19,10,4,6},new[]{25,13},new[]{28,31,7,30,14,17}};
 var names=english?new[]{"Home","Games","Optimization","Cleanup","Monitoring","Recovery","Settings"}:new[]{"Главная","Игры","Оптимизация","Очистка","Мониторинг","Восстановление","Настройки"};
 var tabs=tabs81;tabs.Children.Clear();tabs.Margin=new Thickness(24,14,12,0);
 for(int i=0;i<groups.Length;i++){
 var g=groups[i];bool on=g.Contains(k);var b=Btn(left,"",()=>Go(g[0]),on,174);
 b.Padding=new Thickness(6,11,6,11);if(!on)b.Background=Brushes.Transparent;
 var row=new StackPanel{Width=154,Orientation=Orientation.Horizontal};var color=on?"#FFFFFF":muted;
 var icon=T(row,"\uE80F\uE7FC\uE945\uE74D\uE9D2\uE777\uE713"[i].ToString(),16,color);icon.FontFamily=new FontFamily("Segoe MDL2 Assets");icon.Width=26;
 T(row,names[i],13,color,true);b.Content=row;System.Windows.Automation.AutomationProperties.SetName(b,names[i]);
 if(on)foreach(int j in g){var tab=Btn(tabs,j==7?L("Вид","Theme"):j==30?L("Обновления","Updates"):j==17?L("Обмен","Share"):Title61(j),()=>Go(j),false);tab.ToolTip=Hint61(j);tab.Padding=new Thickness(10,7,10,7);tab.Margin=new Thickness(0,0,5,4);if(j!=k){tab.Background=Brushes.Transparent;tab.Foreground=B(muted);}else tab.Foreground=B(mint);}
 }}
 void Home63(){var r=Row(body);Btn(r,L("Проверить компьютер","Check PC"),()=>Go(22),true);T(r,L("   Windows и автозагрузка  ·  Без изменений","   Windows and startup  ·  Read only"),14,muted).VerticalAlignment=VerticalAlignment.Center;}
 static readonly string[] paths63={@"Software\Microsoft\GameBar",@"Software\Microsoft\Windows\CurrentVersion\GameDVR",@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"};
 static readonly string[] keys63={"AutoGameModeEnabled","HistoricalCaptureEnabled","EnableTransparency"};
 string Label63(int i){return (english?new[]{"Game Mode","Background recording","Transparency effects"}:new[]{"Игровой режим","Фоновая запись игр","Эффекты прозрачности"})[i];}
 string Value63(int v){return v==0?L("Выкл.","Off"):v==1?L("Вкл.","On"):L("Нет данных","Unknown");}
 int Read63(int i){
 try{using(var key=Registry.CurrentUser.OpenSubKey(paths63[i])){
 object v=key.GetValue(keys63[i]);if(v is int&&((int)v==0||(int)v==1))return (int)v;}}catch{}return -1;}
 string Backup63(int i){return e.Data("windows-"+keys63[i]+".undo");}
 static void Change63(string file,int old,int target,bool undo,Func<int> read,Action<int> write){
 if(old<0||old>1||target!=1-old||read()!=old)throw new InvalidOperationException("Value changed / Значение изменилось");
 if(!undo){using(var f=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.WriteByte((byte)old);f.Flush(true);}}
 else if(!File.ReadAllBytes(file).SequenceEqual(new byte[]{(byte)target}))throw new InvalidDataException();
 if(read()!=old)throw new InvalidOperationException();
 write(target);if(read()!=target)throw new IOException("Verification failed / Ошибка проверки");
 if(undo)File.Delete(file);
 }
 void Confirm63(int i,int old,bool undo){
 if(e.phase!=0)return;
 body.Children.Clear();var p=Box(body,22);T(p,Label63(i),22,white,true,10);
 T(p,Value63(old)+"    →    "+Value63(1-old),19,mint,true,10);
 T(p,@"HKCU\"+paths63[i]+"\n"+keys63[i]+"   ·   DWORD",13,muted,false,16);
 T(p,L("Закройте игру. Изменение действует для текущей учётной записи. Для обновления интерфейса может потребоваться повторный вход в Windows.","Close your game. This affects the current account. You may need to sign out and back in."),14,white,false,12);
 T(p,undo?L("После проверки восстановления копия будет удалена.","The backup is removed after verified recovery."):L("Перед записью сохраним исходное значение в разделе «Восстановление».","The original value will be saved in Recovery before writing."),14,muted,false,14);
 var row=Row(p);Btn(row,undo?L("Восстановить","Restore"):L("Сохранить копию и применить","Back up and apply"),()=>{
 if(e.phase!=0||e.games.Any(g=>g!=null))throw new InvalidOperationException(L("Сначала закройте игру","Close your game first"));
 using(var key=Registry.CurrentUser.OpenSubKey(paths63[i],true)){
 if(key==null)throw new IOException();
 Change63(Backup63(i),old,1-old,undo,()=>Read63(i),v=>key.SetValue(keys63[i],v,RegistryValueKind.DWord));}
 Go(25);T(body,Label63(i)+"   ·   "+Value63(1-old),15,mint,true);
 },true);Btn(row,L("Отмена","Cancel"),()=>Go(page));}
 void Link63(Panel p,string label,string uri){Btn(p,label,()=>Process.Start(new ProcessStartInfo(uri){UseShellExecute=true}));}
 void Windows63(){
 foreach(int i in new[]{0,1,2}){
 var p=Box(body,14);int v=Read63(i);T(p,Label63(i)+"   ·   "+Value63(v),17,white,true,5);
 T(p,(english?new[]{"Try Game Mode and compare frame times.","Turning this off stops saving recent gameplay in the background.","Visual preference only. No FPS gain assumed."}:new[]{"Сравните время кадра с игровым режимом и без него.","При отключении нельзя будет сохранить последние секунды игры из фоновой записи.","Меняет оформление Windows. Прирост FPS не гарантирован."})[i],14,muted,false,10);
 var r=Row(p);if(File.Exists(Backup63(i)))Btn(r,L("К откату","Recovery"),()=>Go(25));else if(v>=0)Btn(r,L("Просмотр","Preview")+"  →  "+Value63(1-v),()=>Confirm63(i,v,false),true);
 Link63(r,L("Открыть в Windows","Open in Windows"),"ms-settings:"+new[]{"gaming-gamemode","gaming-gamedvr","colors"}[i]);}
 var q=Box(body);T(q,L("Выбор GPU, планирование GPU и оконные игры","GPU selection, scheduling and windowed games"),17,white,true,8);
 T(q,L("Доступность зависит от Windows и драйвера. Изменения в системных окнах не входят в откат FrameShift.","Availability varies by OS and driver. External changes are outside FrameShift recovery."),14,muted,false,10);
 Link63(q,L("Параметры графики","Graphics settings"),"ms-settings:display-advancedgraphics");}
 void Restore63(){
 Btn(body,L("Вернуть изменения Windows…","Revert Windows changes…"),Reset80);
 var top=Row(body);Btn(top,L("Настройки Windows","Windows options"),()=>Go(23));Link63(top,L("Защита системы","System protection"),Path.Combine(Environment.SystemDirectory,"SystemPropertiesProtection.exe"));
 T(body,L("Точку восстановления можно создать вручную в «Защите системы».","Create a restore point manually in System Protection."),14,muted,false,12);
 int count=0;foreach(int i in new[]{0,1,2}){
 var f=Backup63(i);if(!File.Exists(f))continue;count++;
 var p=Box(body);T(p,Label63(i),17,white,true,6);try{
 var bytes=File.ReadAllBytes(f);if(bytes.Length!=1||bytes[0]>1)throw new InvalidDataException();
 int v=Read63(i),original=bytes[0];T(p,L("Сейчас  ","Now  ")+Value63(v)+L("    /    До изменения  ","    /    Original  ")+Value63(original),15,muted,false,10);
 if(v==1-original)Btn(p,L("Просмотреть откат","Preview restore"),()=>Confirm63(i,v,true),true);
 else if(v==original)Btn(p,L("Уже восстановлено • убрать копию","Already restored • dismiss backup"),()=>{if(Read63(i)==original)File.Delete(f);Go(25);});
 }catch{T(p,L("Копия недоступна","Backup unavailable"));}}
 if(count==0)T(Box(body),L("Нет изменений Windows для отката","No Windows changes to undo"),16,white,true);}

 static bool Missing63(string command,ref int checkedCount){
 if(String.IsNullOrWhiteSpace(command))return false;
 var m=System.Text.RegularExpressions.Regex.Match(command.Trim(),@"^(?:""([A-Za-z]:\\[^""]+\.exe)""|([A-Za-z]:\\[^\s""]+\.exe))(?:\s|$)",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
 if(!m.Success)return false;var path=m.Groups[1].Success?m.Groups[1].Value:m.Groups[2].Value;
 if(!path.StartsWith(Path.GetPathRoot(Environment.SystemDirectory),StringComparison.OrdinalIgnoreCase)||path.Contains("%")||!Directory.Exists(Path.GetDirectoryName(path)))return false;
 try{File.GetAttributes(path);checkedCount++;return false;}catch(FileNotFoundException){checkedCount++;return true;}}
 async void Scan63(bool summary){
 if(summary){Advice70();var q=Box(body);foreach(int i in new[]{0,1,2})T(q,Label63(i)+"    ·    "+Value63(Read63(i)),16,white,true,8);
 Btn(q,L("Настроить Windows","Review Windows"),()=>Go(23),true);}
 var p=Box(body);T(p,L("Автозагрузка и удаление программ","Startup and uninstall entries"),18,white,true,8);
 var note=T(p,L("Идёт проверка…","Checking…"),14,mint,true,10);
 int total=0,checkedCount=0,errors=0;var hits=new List<string>();
 await System.Threading.Tasks.Task.Run(()=>{
 foreach(bool run in new[]{true,false})try{
 using(var root=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\"+(run?"Run":"Uninstall"))){
 if(root==null)continue;foreach(var n in run?root.GetValueNames():root.GetSubKeyNames())try{
 total++;string command;if(run)command=root.GetValue(n) as string;else using(var sub=root.OpenSubKey(n))command=sub.GetValue("UninstallString") as string;
 if(Missing63(command,ref checkedCount))hits.Add((run?"Run":"Uninstall")+"   /   "+n);
 }catch{errors++;}}}catch{errors++;}});
 note.Text=L("Проверено путей  ","Paths verified  ")+checkedCount+" / "+total+L("     Не найдено файлов  ","     Missing files  ")+hits.Count+L("     Ошибки  ","     Errors  ")+errors;
 T(p,L("Проверяются прямые пути к EXE на системном диске. Сложные команды и недоступные каталоги пропускаются. Отсутствие файла не доказывает, что запись лишняя.","Only direct EXE paths on the system drive are checked. Complex commands and inaccessible folders are skipped. A missing file does not prove an entry is obsolete."),14,muted,false,12);
 foreach(var hit in hits)T(p,hit,14,white,true,6);
 var r=Row(p);Btn(r,L("Перепроверить","Rescan"),()=>Go(page));Btn(r,L("Автозагрузка","Startup"),()=>Go(12));Link63(r,L("Приложения Windows","Installed apps"),"ms-settings:appsfeatures");}
#if PREVIEW
 void Test63(){
 var f=Path.GetRandomFileName();int x=0;Change63(f,0,1,false,()=>x,v=>x=v);
 if(x!=1||File.ReadAllBytes(f)[0]!=0)throw new Exception();
 try{Change63(f,1,0,true,()=>0,v=>x=v);throw new Exception();}catch(InvalidOperationException){}
 Change63(f,1,0,true,()=>x,v=>x=v);if(x!=0||File.Exists(f))throw new Exception();
 int n=0;if(!Missing63("\""+Path.Combine(Environment.SystemDirectory,Guid.NewGuid()+".exe")+"\" /a",ref n)||Missing63("cmd /c echo",ref n)||n!=1)throw new Exception();
 File.WriteAllText("system-test.txt","Backup, stale value, undo, missing file OK");}
#endif
 }}

