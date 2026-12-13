using System.Windows.Media;
using System;
using System.IO;
using F=System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using Microsoft.Win32;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
partial class GamePanel {
 static int cores,classes,clusters;
 static bool CheckGroups(){
 try{
 int n=Environment.ProcessorCount;if(n<4||n>64||IntPtr.Size!=8)return false;
 long all=n==64?-1L:(1L<<n)-1;long coverage=0,firstCore=0;
 var cache=new HashSet<long>();var types=new HashSet<byte>();
 foreach(int rel in new[]{0,2}){
 int length=262144;var raw=new byte[length];if(!GetLogicalProcessorInformationEx(rel,raw,ref length))return false;
 for(int pos=0;pos<length;){
 int size=BitConverter.ToInt32(raw,pos+4);int offset=rel==0?32:40;
 if(size<offset+16||size>length-pos||BitConverter.ToUInt16(raw,pos+offset+8)!=0)return false;
 long bits=BitConverter.ToInt64(raw,pos+offset);
 if(rel==0){if((bits&coverage)!=0||bits==0)return false;coverage|=bits;cores++;types.Add(raw[pos+9]);if((bits&1)!=0)firstCore=bits;}
 else if(raw[pos+8]==3)cache.Add(bits);
 pos+=size;}}
 classes=types.Count;clusters=cache.Count;
 if(coverage!=all||firstCore==0||cores<4)return false;
 masks[0]=all;masks[1]=all&~firstCore;
 var pair=cache.OrderByDescending(x=>x&1).ToArray();
 if(pair.Length==2&&(pair[0]|pair[1])==all&&(pair[0]&pair[1])==0&&pair.All(x=>x!=0)){
 masks[2]=pair[0];masks[3]=pair[1];if(firstCore!=1)masks[4]=all&~1L;return true;}
 }catch{}return false;}
 static string[] Options61(){return groups&&masks[4]!=0?new[]{"Windows","Без ядра 0","Группа L3 A","Группа L3 B","Без CPU 0"}:groups?new[]{"Windows","Без ядра 0","Группа L3 A","Группа L3 B"}:masks[1]!=0?new[]{"Windows","Без ядра 0"}:new[]{"Windows"};}
 partial class Shell{
 bool english;int tier;bool wizard;string L(string ru,string en){return english?en:ru;}
 string[] Read61(){return e.Read("preferences61.txt");}
 void Load61(){var lines=Read61();wizard=lines.Length<2;english=wizard?System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="ru":lines[0]=="en";
 if(!wizard)int.TryParse(lines[1],out tier);if(tier<0||tier>2)tier=0;}
 void Save61(){File.WriteAllLines(e.Data("preferences61.txt"),new[]{english?"en":"ru",tier.ToString()});}
 void Start61(){
 var p=Box(body);T(p,L("Язык и сложность","Language and controls"),19,white,true,10);var r=Row(p);
 Btn(r,"Русский",()=>{english=false;Save61();Go(14);},!english);
 Btn(r,"English",()=>{english=true;Save61();Go(14);},english);
 T(p,L("Уровень меняет доступные разделы. Настройки Windows не меняются.","This controls visible tools. Windows settings are unchanged."),14,muted).Margin=new Thickness(0,12,0,10);
 r=Row(p);foreach(int i in new[]{0,1,2})Btn(r,english?new[]{"Basic","Advanced","Expert"}[i]:new[]{"Базовый","Расширенный","Эксперт"}[i],()=>{tier=i;Save61();Go(14);},tier==i);
 T(p,english?new[]{"Games, monitoring, measurements and recommendations.","Adds profile editing, memory tools, files and backup.","Adds manual CPU affinity and service controls. Save a backup first."}[tier]:new[]{"Игры, показатели, замеры и рекомендации.","Добавляет настройку профилей, память, диск и резервные копии.","Добавляет ручной выбор ядер и управление службами. Сначала создай копию настроек."}[tier],14,mint).Margin=new Thickness(0,12,0,0);
 p=Box(body);T(p,L("Совместимость","Compatibility"),19,white,true,10);
 T(p,detail[0],15,white,true,6);T(p,Topology(),14,muted,false,8);
 T(p,L("Видеокарты определяются через Windows. Для показаний NVIDIA нужен NVML. Не все датчики доступны на каждом ПК.","Windows detects display adapters. NVIDIA metrics require NVML. Sensors vary by machine."),14,muted,false,14);
 T(p,L("Данные сохраняются на этом ПК. Обновления проверяются после подключения источника.","Data stays on this PC. Update checks require an opted-in source."),14,muted,false,12);
 if(english)T(p,"English preview. Some advanced dialogs, diagnostics and legacy tools are still in Russian.",14,"#FFBF78",false,10);
 Btn(p,L("Настроить автоматизацию","Set up automation"),()=>{Save61();wizard=false;Go(28);});
 r=Row(p);Btn(r,L("Перейти на главную","Open dashboard"),()=>{Save61();wizard=false;Go(0);},true);Btn(r,L("Проверить задержки","Check latency"),()=>Go(15));Btn(r,L("Обмен профилями","Transfer profiles"),()=>Go(17));
 }
 string Topology(){return L("Ядер: ","Cores: ")+(cores==0?"—":cores.ToString())+L("   •   Потоков: ","   •   Threads: ")+Environment.ProcessorCount+L("   •   Классов ядер: ","   •   Core classes: ")+(classes==0?"—":classes.ToString())+L("   •   Групп L3: ","   •   L3 groups: ")+(clusters==0?"—":clusters.ToString());}
 static List<string> Inspect61(bool en){
 var rows=new List<string>();
 try{using(var q=new ManagementObjectSearcher("SELECT Name,CurrentHorizontalResolution,CurrentVerticalResolution,CurrentRefreshRate FROM Win32_VideoController"))
 foreach(ManagementObject x in q.Get())rows.Add(x["Name"]+(x["CurrentHorizontalResolution"]==null?"":"   ·   "+x["CurrentHorizontalResolution"]+" × "+x["CurrentVerticalResolution"]+"   ·   "+x["CurrentRefreshRate"]+" Hz"));}catch{}
 rows.Add(en?"MSI registry configuration • read only":"Параметры MSI в реестре • только чтение");
 try{using(var q=new ManagementObjectSearcher("SELECT Name,PNPDeviceID,PNPClass FROM Win32_PnPEntity WHERE PNPClass='Display' OR PNPClass='Net' OR PNPClass='SCSIAdapter'"))
 foreach(ManagementObject x in q.Get()){
 string id=x["PNPDeviceID"] as string;if(id==null||!id.StartsWith("PCI\\"))continue;
 var v=Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Enum\"+id+@"\Device Parameters\Interrupt Management\MessageSignaledInterruptProperties","MSISupported",null);
 rows.Add(x["Name"]+"   ·   MSISupported = "+(v==null?"—":v.ToString()));}}catch{}
 return rows;}
 int checkId;async void InspectView61(TextBlock output){
 int id=++checkId;var items=await Task.Run(()=>Inspect61(english));if(id!=checkId)return;
 output.Text=string.Join("\n",items);
 }
 void Latency61(){
 var p=Box(body);T(p,L("Задержка ввода","Input latency"),19,white,true,6);
 T(p,L("Это диагностика факторов задержки. Для замера от нажатия до изображения нужен внешний датчик. Время кадра и задержка ввода различаются.","These are latency indicators. Click-to-photon timing requires a sensor. Frame time and input latency differ."),14,muted,false,12);
 var r=Row(p);Btn(r,L("Тест мыши","Mouse test"),()=>Go(16),true);Btn(r,L("Замер FPS","FPS test"),()=>Go(5));Btn(r,L("Анализ FPS","Analysis"),()=>Go(9));
 Guide70();Drivers71();if(tier<2)return;
 p=Box(body);T(p,L("Обработка прерываний • 10 секунд","Interrupt activity • 10 seconds"),18,white,true,6);
 var state=T(p,L("Средняя и пиковая доля времени CPU на DPC и ISR. Эта проверка не определяет конкретный драйвер или точную задержку в мкс.","Average and peak CPU time spent on DPC and ISR. This does not identify a driver or measure delay in µs."),14,muted,false,10);
 Button b=null;b=Btn(p,L("Проверить DPC и ISR","Sample DPC and ISR"),async ()=>{
 b.IsEnabled=false;var a=new List<double>();var z=new List<double>();try{for(int i=0;i<10&&page==15;i++){state.Text=(i+1)+" / 10";await Task.Delay(1000);
 var v=await Task.Run(()=>{using(var q=new ManagementObjectSearcher("SELECT PercentDPCTime,PercentInterruptTime FROM Win32_PerfFormattedData_PerfOS_Processor WHERE Name='_Total'")){var o=q.Get().Cast<ManagementObject>().First();return new[]{Convert.ToDouble(o["PercentDPCTime"]),Convert.ToDouble(o["PercentInterruptTime"])};}});a.Add(v[0]);z.Add(v[1]);}
 if(a.Count>0)state.Text=string.Format(L("Среднее / пик","Mean / peak")+"    DPC {0:F1} / {1:F1} %     ISR {2:F1} / {3:F1} %",a.Average(),a.Max(),z.Average(),z.Max());}
 catch{state.Text=L("Счётчики недоступны","Counters unavailable");}finally{b.IsEnabled=true;}});
 p=Box(body);T(p,Topology(),15,white,true,8);Limit61(p);var output=T(p,L("Читаем устройства…","Reading devices…"),14,muted,false,12);InspectView61(output);
 T(p,L("Значение 1 отражает настройку драйвера, а не фактический тип прерываний. Прочерк означает отсутствие данных.","1 indicates a driver setting, not a confirmed interrupt type. A dash means no data."),14,muted);
 }
 
 [StructLayout(LayoutKind.Sequential)]struct Raw{public ushort page,use;public uint flags;public IntPtr window;}
 [DllImport("user32.dll")]static extern bool RegisterRawInputDevices(Raw[] devices,uint count,uint size);
 [DllImport("user32.dll")]static extern uint GetRawInputData(IntPtr raw,uint command,IntPtr data,ref uint length,uint header);
 IntPtr buffer61,mouse61;Stopwatch mouseTimer=new Stopwatch();List<double> intervals=new List<double>();long prev61;
 System.Windows.Threading.DispatcherTimer mousePulse;
 void EndMouse(){
 if(buffer61==IntPtr.Zero)return;mousePulse.Stop();mouseTimer.Stop();
 RegisterRawInputDevices(new[]{new Raw{page=1,use=2,flags=1}},1,(uint)Marshal.SizeOf(typeof(Raw)));
 Marshal.FreeHGlobal(buffer61);buffer61=IntPtr.Zero;}
 void ReceiveMouse(IntPtr lp){
 if(buffer61==IntPtr.Zero||mouseTimer.ElapsedMilliseconds>=5000)return;
 uint n=128;if(GetRawInputData(lp,0x10000003,buffer61,ref n,24)!=48||Marshal.ReadInt32(buffer61)!=0)return;
 if(Marshal.ReadInt32(buffer61,36)==0&&Marshal.ReadInt32(buffer61,40)==0)return;
 IntPtr h=Marshal.ReadIntPtr(buffer61,8);if(h==IntPtr.Zero)return;if(mouse61==IntPtr.Zero)mouse61=h;if(h!=mouse61)return;
 long tick=mouseTimer.ElapsedTicks;if(prev61!=0&&tick>prev61)intervals.Add((tick-prev61)*1000.0/Stopwatch.Frequency);prev61=tick;}
 void Mouse61(){
 var p=Box(body);T(p,L("Частота событий мыши","Mouse event rate"),20,white,true,6);
 T(p,L("Нажми «Начать» и непрерывно двигай мышь кругами в этом окне 5 секунд. Измеряется поступление событий Windows от первого устройства, а не аппаратная частота USB или задержка клика.","Click Start and move one mouse in circles over this window for 5 seconds. This measures Windows movement events, not USB polling or click latency."),15,muted,false,12);
 var result=T(p,"—",18,mint,true,12);Button start=null;
 start=Btn(p,L("Начать","Start"),()=>{
 if(!RegisterRawInputDevices(new[]{new Raw{page=1,use=2,window=hwnd}},1,(uint)Marshal.SizeOf(typeof(Raw)))){result.Text=L("Raw Input недоступен","Raw Input unavailable");return;}
 buffer61=Marshal.AllocHGlobal(128);intervals.Clear();mouse61=IntPtr.Zero;prev61=0;mouseTimer.Restart();start.IsEnabled=false;
 mousePulse=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(150)};
 mousePulse.Tick+=delegate{double sec=mouseTimer.Elapsed.TotalSeconds;result.Text=Math.Max(0,5-sec).ToString("F1")+" s   ·   "+intervals.Count;
 if(sec<5)return;EndMouse();start.IsEnabled=true;var a=intervals.OrderBy(t=>t).ToArray();
 if(a.Length<50||a.Sum()<3000){result.Text=L("Мало движения. Повтори тест.","Keep moving throughout the test and retry.");return;}
 result.Text=string.Format("≈ {0:F0} Hz   ·   P50 {1:F2} ms   ·   P95 {2:F2} ms   ·   Max {3:F2} ms",1000/a.Average(),a[a.Length/2],a[(int)(a.Length*.95)],a.Last());};mousePulse.Start();},true);
 var area=Box(body,50);T(area,L("Двигай мышь здесь","Move the mouse here"),23,muted,true).HorizontalAlignment=HorizontalAlignment.Center;}
 void Exchange61(){
 var p=Box(body);T(p,L("Игровые профили","Game profiles"),20,white,true,8);
 T(p,L("Переносятся только режимы и выбор групп CPU для восьми игр. Пути, программы, исключения и службы не экспортируются. На другом CPU выбор ядер сбрасывается.","Only game modes and CPU selections for the eight profiles are included. Paths, applications, exclusions and services are omitted. CPU choices reset on different hardware."),14,muted,false,10);
 var r=Row(p);var msg=T(p,"",14,mint);msg.Margin=new Thickness(0,12,0,0);
 var confirm=Row(p);
 string signature=detail[0]+"|"+string.Join(",",masks.Take(4));
 Btn(r,L("Экспорт","Export"),()=>{var d=new SaveFileDialog{Filter="FrameShift|*.fsprofile",FileName="FrameShift.fsprofile"};if(d.ShowDialog(this)!=true)return;
 File.WriteAllLines(d.FileName,new[]{"FrameShift/1",signature}.Concat(Enumerable.Range(0,8).Select(i=>e.levels[i].SelectedIndex+","+e.choices[i].SelectedIndex)));msg.Text=L("Профили экспортированы","Export complete");},true);
 Btn(r,L("Импорт…","Import…"),()=>{confirm.Children.Clear();var d=new OpenFileDialog{Filter="FrameShift|*.fsprofile"};if(d.ShowDialog(this)!=true)return;
 if(new FileInfo(d.FileName).Length>4096)throw new InvalidDataException("Profile too large");var lines=File.ReadAllLines(d.FileName);
 if(lines.Length!=10||lines[0]!="FrameShift/1"||!lines.Skip(2).All(t=>System.Text.RegularExpressions.Regex.IsMatch(t,"^[0-2],[0-4]$")))throw new InvalidDataException("Invalid profile");
 msg.Text=L("Будут заменены режимы восьми игр. Сначала сохранится резервная копия.","All eight profiles will be replaced after creating a backup.")+"\n"+string.Join("\n",Enumerable.Range(0,8).Select(i=>e.titles[i]+"   ·   "+lines[2+i][0]+"   ·   CPU "+(signature==lines[1]?lines[2+i][2]:'0')))+"\n"+L("0 — обычный, 1 — игровой, 2 — максимальный.","0 normal, 1 gaming, 2 maximum.");
 Btn(confirm,L("Подтвердить импорт","Confirm import"),()=>{if(pid!=0||e.pending>=0||e.samplingRam||e.measuring||arming)throw new IOException("Busy");Snapshot();e.busy=true;try{for(int i=0;i<8;i++){e.levels[i].SelectedIndex=lines[i+2][0]-'0';int index=lines[i+2][2]-'0';e.choices[i].SelectedIndex=signature==lines[1]&&index<Options61().Length?index:0;}}finally{e.busy=false;}e.Save();e.WriteModes();confirm.Children.Clear();msg.Text=L("Импорт завершён","Imported");});Btn(confirm,L("Отмена","Cancel"),()=>Go(17));});
 Btn(body,Title61(30),()=>Go(30));p=Box(body);T(p,L("Ручная проверка GitHub","Manual GitHub check"),19,white,true,8);
 T(p,L("Укажи публичный репозиторий проекта в формате владелец/репозиторий. Проверка вручную, без скачивания и запуска кода.","Enter the public owner/repository. Checks only on request. No automatic download or execution."),14,muted,false,10);
 var box=new TextBox{Text=e.Read("github61.txt").FirstOrDefault()??"",FontSize=15,Padding=new Thickness(8),MaxLength=150,Margin=new Thickness(0,0,0,8)};p.Children.Add(box);
 var status61=T(p,"",14,mint,false,6);Btn(p,L("Проверить версию","Check version"),async ()=>{
 string slug=box.Text.Trim();if(!System.Text.RegularExpressions.Regex.IsMatch(slug,@"^[a-zA-Z0-9_-]+/[a-zA-Z0-9_-][a-zA-Z0-9_.-]*$")){status61.Text=L("Введи владельца и имя проекта","Enter owner/repository");return;}
 try{File.WriteAllText(e.Data("github61.txt"),slug);using(var client=new System.Net.WebClient()){client.Headers["User-Agent"]="FrameShift/8.0.1";
 var json=await client.DownloadStringTaskAsync(new Uri("https://api.github.com/repos/"+slug+"/releases/latest"));
 var match=System.Text.RegularExpressions.Regex.Match(json,"\"tag_name\"\\s*:\\s*\"([a-zA-Z0-9._-]{1,60})\"");
 status61.Text=match.Success?"GitHub: "+match.Groups[1].Value+"    ·    FrameShift 8.0.1-preview":L("Релиз не найден","No release found");}}
 catch{status61.Text=L("Проверь сеть и наличие опубликованного релиза.","Check the network and published releases.");}});}
 
 string[] menu61={"Главная","Игры","Профили игр","Очистка ОЗУ","Оверлей","Замер FPS","Проверка сети","Настройки","","Анализ FPS","Отчёты","Файлы и диск","Автозагрузка","Копии настроек","Начало работы","Задержка ввода","Тест мыши","Обмен и версии"};
 string[] names61={"Dashboard","Games","Game profiles","Memory","Overlay","FPS test","Network","Settings","","FPS analysis","Reports","Disk space","Startup apps","Backups","Get started","Input latency","Mouse test","Share & updates"};
 string Title61(int i){if(i>=22)return Name63(i);if(i>=18)return (english?extraEn:extraRu)[i-18];return english?names61[i]:menu61[i];}
 string Hint61(int i){if(i>=22)return Hint63(i);if(i>=18)return (english?helpEn:helpRu)[i-18];return english?new[]{"System metrics","Choose a game to launch","Power, cores and background apps","Choose an operation","On-screen metrics and alerts","Shortcut and duration","Check your router","Appearance and startup","","Frame time and profiles","Sessions over 7 or 30 days","Find large files","Manage sign-in apps","Restore your settings","Choose your language and controls","Hardware and interrupts","Test movement events","Profile files and GitHub"}[i]:i<14?hints[i]:new[]{"Язык и доступные инструменты","Оборудование и прерывания","Проверка событий движения","Профили и GitHub"}[i-14];}
 void Navigate61(int current){
 var order=new[]{0,1,2,15,16,5,18,9,19,10,4,3,11,12,6,20,7,13,17,14,21};
 foreach(int j in order){
 if(tier==0&&new[]{2,3,11,12,13}.Contains(j))continue;
 if(j==0||j==15||j==(tier==0?6:3)||j==7){var t=T(left,j==0?L("   ОБЗОР","   OVERVIEW"):j==15?L("   ИЗМЕРЕНИЯ","   MEASUREMENTS"):j==7?L("   ПАНЕЛЬ","   APP"):"   WINDOWS",10,muted,true,4);t.Margin=new Thickness(0,j==0?0:8,0,4);}
 var b=Btn(left,"",()=>Go(j),j==current,174);b.Padding=new Thickness(6,5,6,5);b.Margin=new Thickness(0,0,0,1);b.ToolTip=Hint61(j);if(j!=current)b.Background=Brushes.Transparent;
 var row=new StackPanel{Width=154,Orientation=Orientation.Horizontal};
 string glyph=j>=18?new[]{"\uE8AB","\uE7C8","\uE7F4","\uE897"}[j-18]:j<8?icons[j]:new[]{"","\uE9D2","\uE8A1","\uEDA2","\uE7E8","\uE74E","\uE8BC","\uE945","\uE962","\uE72D"}[j-8];
 var icon=T(row,glyph,15,j==current?"#FFFFFF":muted);icon.FontFamily=new FontFamily("Segoe MDL2 Assets");icon.Width=25;icon.VerticalAlignment=VerticalAlignment.Center;
 T(row,Title61(j),13,j==current?"#FFFFFF":muted,true);b.Content=row;System.Windows.Automation.AutomationProperties.SetName(b,Title61(j));}}
 void Basic61(){
 var p=Box(body);T(p,L("Быстрый старт","Quick start"),19,white,true,6);T(p,L("Выбери игру, проверь мышь и сравни результаты в одной сцене. Диагностика не меняет драйверы и реестр.","Choose a game, test your mouse and compare runs in the same scene. Diagnostics leave drivers and registry unchanged."),14,muted,false,12);
 var row=Row(p);Btn(row,L("Выбрать игру","Choose game"),()=>Go(1),true);Btn(row,Title61(15),()=>Go(15));Btn(row,Title61(16),()=>Go(16));Btn(row,Title61(5),()=>Go(5));}
 void Limit61(Panel p){
 var records=e.Records(e.chosen).Take(5).ToArray();
 T(p,L("Лимит FPS • ","FPS cap • ")+e.titles[e.chosen],17,white,true,6);
 if(records.Length<2){T(p,L("Сначала выполни два замера в одной сцене.","Run two tests in the same scene first."),14,muted,false,10);return;}
 int cap=(int)(records.Average(x=>x.fps)*.9);
 T(p,L("Для сравнения попробуй ","As a comparison, try ")+cap+L(" FPS и без лимита. Это 90 % среднего FPS последних замеров, ориентир для теста, а не измерение задержки."," FPS vs uncapped. This is 90% of recent average FPS, a test baseline rather than measured latency."),14,muted,false,10);}
 }
}
