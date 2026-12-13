using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using P=System.IO.Path;
using Task=System.Threading.Tasks.Task;
partial class GamePanel {
 partial class Shell{
 Dictionary<string,string> tips6=new Dictionary<string,string>{{"Профиль игры","Выбор режима, ядер процессора и правил для фоновых программ."},{"Исключения для приложений","Укажи приложения, которые должны остаться открытыми в максимальном режиме."},{"Очистка ОЗУ","Открывает выбор уровня очистки. Ничего не запускает сразу."},{"Диагностика","Проверить текущую нагрузку, память и свободное место."},{"Замер FPS","Задать длительность и клавиши для измерения в игре."},{"Включить игровой режим","Применяет игровой профиль и снижает приоритет фона. При нехватке ОЗУ возможна очистка."},{"Выбрать","Выбрать игру на главной странице без запуска."},{"Играть","Открыть игру через её клиент."},{"Очистить историю","Отметить замеры для удаления и проверить выбор."},{"Процессы","Посмотреть потребление памяти программами."},{"Службы","Настроить временную остановку выбранных служб во время игры."}};
 double measureMem;int measureGpu,measureTemp;string measureTitle="",advice="";
 string Suggest(){var a=new List<string>();if(measureGpu>=95)a.Add("Загрузка GPU достигала "+measureGpu+" %. Проверь ту же сцену с более низким качеством теней.");
 if(measureMem>=90)a.Add("Занято более 90 % памяти. Проверь фоновые приложения перед повтором.");
 if(measureTemp>=threshold)a.Add("GPU достиг выбранного порога температуры. Сравни результат после охлаждения.");
 return string.Join(" ",a);}
 
 [DllImport("GameMetrics.dll")]static extern int Live6(int pid);
 [DllImport("GameMetrics.dll")]static extern void EndLive();
 [DllImport("GameMetrics.dll")]static extern void PrepareLive();
 [DllImport("GameMetrics.dll")]static extern int ReadLive([Out]double[] a,int n);
 bool overlay,alerts,reverse,liveFailed;int anchor,threshold=90,opacity=90,livePid,sessionCPU,labGame=-1,days=7;
 string wallpaper="",custom="",liveText="Нет кадров",lastGame="";double[] latest=new double[0];System.Threading.Tasks.Task<int> reader;
 DateTime alarm;Window floating;TextBlock floatText;Polyline mini;int lastPid;
 string[] sections6={"Главная","Игры","Профили игр","Очистка ОЗУ","Оверлей","Замер FPS","Проверка сети","Настройки","","Анализ FPS","Отчёты","Файлы и диск","Автозагрузка","Копии настроек"};
 string[] hints={"Загрузка и температура компьютера","Выбор игры и запуск","Режим работы и выделение ядер","Выбор программ и режима очистки","Показатели в игре и предупреждения","Горячая клавиша и длительность","Проверка связи с роутером","Оформление и запуск панели","","Время кадра и сравнение профилей","Игровое время за 7 и 30 дней","Поиск больших файлов и очистка","Программы при входе в Windows","Сохранение и возврат профилей"};
 void Init6(){
 var o=e.Read("display6.ini");int v;
 if(o.Length>=8){overlay=o[0]=="1";alerts=o[1]=="1";reverse=o[2]=="1";if(int.TryParse(o[3],out v)&&v>=0&&v<4)anchor=v;
 if(int.TryParse(o[4],out v)&&v>=60&&v<=110)threshold=v;if(int.TryParse(o[5],out v)&&v>=55&&v<=100)opacity=v;
 wallpaper=o[6];custom=o[7];}
 ApplyLook();if(preview)return;
 var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};timer.Tick+=delegate{LiveTick();};timer.Start();
 Closed+=delegate{timer.Stop();if(floating!=null)floating.Close();if(scan6!=null)scan6.Cancel();if(reader!=null){EndLive();try{reader.Wait(1800);}catch{}}};
 }
 void ApplyLook(){
 if(System.Text.RegularExpressions.Regex.IsMatch(custom,"^#[a-fA-F0-9]{6}$"))accent=custom;
 root.Background=B(ink);
 if(!black81&&File.Exists(wallpaper))try{var bmp=new System.Windows.Media.Imaging.BitmapImage();bmp.BeginInit();bmp.DecodePixelWidth=1600;bmp.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;bmp.UriSource=new Uri(wallpaper);bmp.EndInit();root.Background=new ImageBrush(bmp){Stretch=Stretch.UniformToFill,Opacity=.28};}catch{}
 }
 void Store6(){File.WriteAllLines(e.Data("display6.ini"),new[]{overlay?"1":"0",alerts?"1":"0",reverse?"1":"0",anchor.ToString(),threshold.ToString(),opacity.ToString(),wallpaper,custom});ApplyLook();Go(page);}
 static bool Visible814(bool enabled,int game,int foreground,bool test,bool warning){
 return test||warning||(enabled&&game>0&&game==foreground);}
 bool GameFront814(){
 int foreground;GetWindowThreadProcessId(GetForegroundWindow(),out foreground);
 return Visible814(overlay,pid,foreground,false,false);}
 void LiveTick(){
 if(floating!=null&&floating.IsVisible&&!desktop&&!alerts&&!GameFront814())floating.Hide();
 if(Idle80()&&reader==null&&!desktop&&!alerts&&(!overlay&&!recording||pid==0))return;
 bool active=(overlay||recording)&&pid!=0;
 if(lastPid!=pid){lastPid=pid;liveFailed=false;liveText="Ожидание кадров";}
 if(reader!=null){
 if(!active||pid!=livePid)EndLive();
 if(reader.IsCompleted){liveFailed=reader.IsFaulted||reader.Result<0;reader=null;}
 }
 if(active&&!liveFailed&&reader==null){int id=livePid=pid;PrepareLive();reader=Task.Run(()=>Live6(id));}
 bool hot=alerts&&sensors.Take(2).Any(t=>{double d;return double.TryParse(t.Split(' ')[0],out d)&&d>=threshold;});
 if(hot&&e.automatic&&DateTime.UtcNow>=alarm){alarm=DateTime.UtcNow.AddMinutes(2);e.tray.ShowBalloonTip(5000,"FrameShift • Температура","CPU "+sensors[1]+"   GPU "+sensors[0],System.Windows.Forms.ToolTipIcon.Warning);}
 Trace62();if(!GameFront814()&&!hot&&!desktop){if(floating!=null)floating.Hide();return;}
 if(floating==null){
 floating=new Window{WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ShowActivated=false,ShowInTaskbar=false,Topmost=true,Focusable=false,IsHitTestVisible=false,ResizeMode=ResizeMode.NoResize,Width=322,Height=159};
 floating.Content=Panel813(out floatText,out mini);
 floating.SnapsToDevicePixels=true;
 floating.SourceInitialized+=delegate{var h=new System.Windows.Interop.WindowInteropHelper(floating).Handle;SetWindowLong(h,-20,GetWindowLong(h,-20)|0x080000A0);};}
 floating.Width=350*size81/100.0;((Border)floating.Content).LayoutTransform=new ScaleTransform(size81/100.0,size81/100.0);floating.SizeToContent=SizeToContent.Height;floating.Opacity=opacity/100.0;
 var a=new double[4096];int n=active&&livePid==pid?ReadLive(a,a.Length):0;
 if(n>=10){var z=a.Take(n).OrderByDescending(t=>t).ToArray();liveText=string.Format("{0:F0} FPS     1% Low  {1:F0}     {2:F1} мс",1000/z.Average(),1000/z.Take((n+99)/100).Average(),z.Average());}else liveText=liveFailed?"DXGI недоступен":"Ожидание кадров DXGI";
 Paint813(floatText,mini,desktop&&!active&&!hot?L("Пример  ·  ","Preview  ·  ")+DisplayText62(true,false,true):DisplayText62(active,hot),hot);
 var pts=new PointCollection();for(int i=0;i<Math.Min(n,250);i++)pts.Add(new Point(286-i*1.14,35-Math.Min(34,a[i]*.85)));if(desktop&&!active&&!hot)Demo813(pts);mini.Points=pts;
 if(!floating.IsVisible)floating.Show();floating.UpdateLayout();Place81(floating,anchor);
 }
 Border Panel813(out TextBlock label,out Polyline graph){
 var stack=new StackPanel();var box=new Border{Child=stack,Background=B("#101622"),CornerRadius=new CornerRadius(14),Padding=new Thickness(15,10,15,8)};
 label=T(stack,"",14,mint,true,6);graph=new Polyline{StrokeThickness=1.5};var canvas=new Canvas{Height=36,ClipToBounds=true};canvas.Children.Add(graph);stack.Children.Add(canvas);return box;}
 void Paint813(TextBlock label,Polyline graph,string text,bool hot){
 label.Foreground=graph.Stroke=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hot?"#FFB461":colors81[color81]));
 label.Text=small81&&!hot?string.Join("   ",text.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(line=>line.Trim().Split(new[]{"  "},StringSplitOptions.RemoveEmptyEntries)).Select(parts=>parts.Length>1&&(parts[0]=="CPU"||parts[0]=="GPU"||parts[0]=="RAM")?parts[0]+" "+parts[1]:parts.FirstOrDefault())):text;
 label.TextWrapping=TextWrapping.Wrap;((Canvas)graph.Parent).Visibility=showFrame&&!small81?Visibility.Visible:Visibility.Collapsed;}
 void Preview813(Panel p){
 TextBlock label;Polyline graph;var panel=Panel813(out label,out graph);panel.Width=350;panel.LayoutTransform=new ScaleTransform(size81/100.0,size81/100.0);panel.Opacity=opacity/100.0;
 panel.HorizontalAlignment=anchor%2==0?HorizontalAlignment.Left:HorizontalAlignment.Right;panel.VerticalAlignment=anchor<2?VerticalAlignment.Top:VerticalAlignment.Bottom;
 var scene=new Border{Background=new LinearGradientBrush(Color.FromRgb(43,54,78),Color.FromRgb(74,58,98),30),Child=panel,Padding=new Thickness(12),CornerRadius=new CornerRadius(12),MinHeight=206,Margin=new Thickness(0,12,0,14)};p.Children.Add(scene);
 Paint813(label,graph,DisplayText62(true,false,true),false);
 Demo813(graph.Points);}
 void Demo813(PointCollection points){for(int j=0;j<250;j++)points.Add(new Point(286-j*1.14,27-2*Math.Sin(j*.4)-(j%61==0?16:j%17==0?6:0)));}
 void Overlay6(){
 var p=Box(body,18);var r=Row(p);Btn(r,overlay?L("Выключить оверлей","Disable overlay"):L("Включить оверлей","Enable overlay"),()=>Action81(0),true);
 Btn(r,desktop?L("Скрыть с рабочего стола","Hide desktop panel"):L("Проверить на экране","Test on desktop"),()=>{desktop=!desktop;LiveTick();Go(4);});
 Btn(r,Title61(31),()=>Go(31));
 T(p,L("Автоматический оверлей  ·  пример данных","Automatic overlay  ·  sample values"),15,muted,true).Margin=new Thickness(0,14,0,0);Preview813(p);EditOverlay62(p);
 T(p,L("Оверлей появляется, когда игра активна, и скрывается при Alt+Tab. Для полного экрана выберите «Без рамки».","Shown while the game is active. Alt+Tab hides it. Use borderless fullscreen."),14,muted).Margin=new Thickness(0,12,0,0);
 Style81();
 // Placement and transparency
 p=Box(body);T(p,L("Угол экрана","Position"),17,white,true,10);r=Row(p);
 foreach(int i in new[]{0,1,2,3})Btn(r,new[]{L("Слева вверху","Top left"),L("Справа вверху","Top right"),L("Слева внизу","Bottom left"),L("Справа внизу","Bottom right")}[i],()=>{anchor=i;Store6();},i==anchor);
 r=Row(p);r.Margin=new Thickness(0,14,0,0);T(r,L("Непрозрачность    ","Opacity    "),15,muted).VerticalAlignment=VerticalAlignment.Center;
 foreach(int i in new[]{60,75,90,100})Btn(r,i+" %",()=>{opacity=i;Store6();},i==opacity);
 p=Box(body);T(p,L("Предупреждение о нагреве CPU или GPU","CPU or GPU temperature alerts"),18,white,true,6);T(p,L("При достижении выбранного порога появится уведомление на экране, даже вне игры. Работает только с доступными датчиками.","Shows an alert when a supported sensor reaches the threshold, even outside games."),14,muted,false,12);r=Row(p);
 Btn(r,alerts?L("Отключить","Disable"):L("Включить","Enable"),()=>{alerts=!alerts;Store6();},alerts);
 foreach(int i in new[]{80,85,90,95,100})Btn(r,i+" °C",()=>{threshold=i;Store6();},threshold==i);
 }
 void Look6(){
 var p=Box(body);T(p,L("Вид главной страницы","Dashboard layout"),18,white,true,10);var r=Row(p);
 Btn(r,reverse?L("Сначала нагрузка","Show usage first"):L("Сначала температуры","Temperatures first"),()=>{reverse=!reverse;Store6();});if(!black81)Btn(r,L("Фоновое изображение","Wallpaper"),()=>{var d=new OpenFileDialog{Filter="Изображение|*.jpg;*.png;*.jpeg"};if(d.ShowDialog(this)==true){wallpaper=d.FileName;Store6();}});if(!black81&&File.Exists(wallpaper))Btn(r,L("Убрать фон","Clear wallpaper"),()=>{wallpaper="";Store6();});
 r=Row(p);r.Margin=new Thickness(0,12,0,0);Btn(r,L("Свой цвет кнопок","Custom color"),()=>{using(var dialog=new System.Windows.Forms.ColorDialog()){dialog.FullOpen=true;if(dialog.ShowDialog()==System.Windows.Forms.DialogResult.OK){var c=dialog.Color;custom=string.Format("#{0:X2}{1:X2}{2:X2}",c.R,c.G,c.B);Store6();}}});Btn(r,L("Настроить оверлей","Set up overlay"),()=>Go(4));}
 
 void Chart6(Panel p,double[] series,string units,string color){
 var c=new Canvas{Height=112,ClipToBounds=true,Margin=new Thickness(0,10,0,10)};p.Children.Add(c);
 if(series.Length==0)return;
 double max=Math.Max(.01,series.Max());var path=new Polyline{Stroke=B(color),StrokeThickness=1.8};c.Children.Add(path);c.MouseMove+=(sender,args)=>{if(c.ActualWidth>0){int i=Math.Min(series.Length-1,Math.Max(0,(int)Math.Round(args.GetPosition(c).X*(series.Length-1)/c.ActualWidth)));c.ToolTip="#"+(i+1)+"   "+series[i].ToString("F2")+" "+units;}};
 c.SizeChanged+=delegate{var pts=new PointCollection();for(int i=0;i<series.Length;i++)pts.Add(new Point(i*(c.ActualWidth-2)/Math.Max(1,series.Length-1),108-101*series[i]/max));path.Points=pts;};
 T(p,string.Format("Слева направо по времени    ·    минимум {0:F1}    ·    максимум {1:F1} {2}",series.Min(),max,units),13,muted,false,8);}
 void Lab6(){
 var p=Box(body);T(p,L("Время кадра","Frame time"),20,white,true,6);
 if(latest.Length<30){T(p,L("График появится после успешного замера в этом запуске FrameShift. Для сравнения профилей ниже используется сохранённая история.","The graph appears after a successful test in this app session. Profile comparisons use saved history."),14,muted,false,12);Btn(p,L("Перейти к замеру","Start an FPS test"),()=>Go(5),true);}
 else{
 if(sparse813)T(p,L("График и показатели ниже рассчитаны по выборке. Итог за всю запись сохранён в истории.","Graph and values below are sampled. Full-session totals are in history."),14,muted);
 var sorted=latest.OrderBy(z=>z).ToArray();double median=sorted[sorted.Length/2],tail=sorted[(int)(.99*sorted.Length)];
 int slow=latest.Count(z=>z>50);T(p,string.Format("{0}    ·    медиана {1:F2} мс    ·    P99 {2:F2} мс    ·    дольше 50 мс — {3}",lastGame,median,tail,slow),15,mint,true);
 int step=(latest.Length+599)/600;var peaks=new double[(latest.Length+step-1)/step];for(int i=0;i<latest.Length;i++)peaks[i/step]=Math.Max(peaks[i/step],latest[i]);
 Chart6(p,peaks,"мс","#65DABC");if(advice!="")T(p,advice,14,"#FFBC6B",false,10);
 T(p,"Каждая точка показывает самый долгий кадр из группы до "+step+" кадров. "+(slow>0||tail>median*2?"Есть скачки времени кадра. Повтори ту же сцену без фоновых загрузок и сравни 1% Low. По одному графику причину определить нельзя.":"Заметных скачков по критериям P99 > 2 медиан или кадр > 50 мс нет."),14,muted);}
 p=Box(body);T(p,L("Сравнить профили процессора","Compare CPU profiles"),19,white,true,7);
 T(p,L("Выбери игру. Сравнивай одинаковую сцену и настройки графики. В расчёт входят только профили с двумя и более замерами одной длительности. Программа ничего не переключает сама.","Choose a game and repeat the same scene with identical graphics. Recommendations require two runs of equal duration per profile. No automatic changes."),14,muted,false,14);
 var w=new WrapPanel();p.Children.Add(w);if(labGame<0)labGame=e.chosen;
 for(int i=0;i<8;i++){int j=i;if(j==labGame||e.Records(j).Count>0||e.installed[j])Btn(w,e.titles[i],()=>{labGame=j;Go(9);},j==labGame).Margin=new Thickness(0,0,7,7);}
 var list=e.Records(labGame);var ranked=list.Select(item=>new{r=item,parts=System.Text.RegularExpressions.Regex.Replace(item.label,@"^\d{2}\.\d{2}(?:\.\d{4})? \d{2}:\d{2}:\d{2}\s+","date • ").Split('•').Select(z=>z.Trim()).ToArray()}).Where(a=>a.parts.Length>=4&&System.Text.RegularExpressions.Regex.IsMatch(a.parts[1],@"^\d+ с$")).GroupBy(a=>a.parts[1]).ToList();
 bool found=false;foreach(var group in ranked){
 var values=group.GroupBy(a=>string.Join(" · ",a.parts.Skip(2))).Select(g=>new{profile=g.Key,count=g.Count(),low=g.Average(a=>a.r.low),fps=g.Average(a=>a.r.fps)}).OrderByDescending(a=>a.low).ToList();
 T(p,L("Длительность ","Duration ")+group.Key,16,white,true,6);
 foreach(var v in values.Take(8))T(p,string.Format("{0}    ·    {1}×    ·    {2:F0} FPS    ·    1% Low {3:F1}",v.profile,v.count,v.fps,v.low),14,muted,false,6);
 var qualified=values.Where(a=>a.count>=2).ToList();if(qualified.Count>=2){found=true;T(p,"Лучшее среднее 1% Low в этих замерах — "+qualified[0].profile,15,mint,true,10);}}
 if(!found)T(p,L("Пока недостаточно повторных замеров для рекомендации.","More repeated tests are needed for a recommendation."),14,"#FFC575",false,10);
 var r=Row(p);if(tier>0)Btn(r,L("Открыть профиль игры","Open profile"),()=>{e.SelectGame(labGame);Profile();});Btn(r,L("Все замеры","All tests"),()=>{e.historyGame=labGame;Embed(6);});Btn(r,L("Очистить историю","Clear history"),()=>Clean57(false));}
 static double Number6(string text,string pattern){var m=System.Text.RegularExpressions.Regex.Match(text,pattern);double v;return m.Success&&double.TryParse(m.Groups[1].Value.Replace(',','.'),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out v)?v:0;}
 void Reports6(){
 var p=Box(body);var r=Row(p);foreach(int i in new[]{7,30})Btn(r,"За "+i+" дней",()=>{days=i;Go(10);},days==i);Btn(r,L("Удалить отчёты","Delete reports"),()=>Clean57(true));
 var rows=e.Read("sessions5.txt").Where(s=>Stamp(s,true)>=DateTime.Today.AddDays(1-days)&&s.Contains("|")).Reverse().ToArray();
 T(p,"Завершённых сессий за период — "+rows.Length,15,muted).Margin=new Thickness(0,12,0,0);
 foreach(string game in e.titles){var g=rows.Where(z=>z.Contains("    "+game+"    ")).Reverse().ToArray();if(g.Length==0)continue;
 var fps=g.Select(z=>Number6(z,@"FPS ([\d.,]+)")).Where(z=>z>0).ToArray();
 var temps=g.Select(z=>Number6(z,@"GPU  (\d+)")).Where(z=>z>0).ToArray();
 var cpus=g.Select(z=>Number6(z,@"CPU  (\d+)")).Where(z=>z>0).ToArray();
 p=Box(body);T(p,game+"    ·    "+g.Sum(z=>Number6(z,@"([\d.,]+) мин")).ToString("F0")+" мин",19,white,true,7);
 T(p,"Среднее по последним замерам сессий   "+(fps.Length==0?"—":fps.Average().ToString("F1")+" FPS")+"     ·     Пик GPU  "+(temps.Length==0?"—":temps.Max()+" °C")+"     ·     Пик CPU  "+(cpus.Length==0?"—":cpus.Max()+" °C"),14,mint,true,6);
 if(fps.Length>1){T(p,"FPS по сессиям",14);Chart6(p,fps,"FPS",accent);}
 if(temps.Length>1){T(p,"Пиковая температура GPU по сессиям",14);Chart6(p,temps,"°C","#FFB871");}
 if(cpus.Length>1){T(p,"Пиковая температура CPU по сессиям",14);Chart6(p,cpus,"°C","#FFB871");}}
 T(body,L("Последние игровые сессии","Recent sessions"),19,white,true,12);if(rows.Length==0)T(body,"Оставь панель открытой до выхода из игры, чтобы получить отчёт.",15,muted);
 foreach(string line in rows.Take(30)){var x=Box(body);int i=0;foreach(string part in line.Split('|')){T(x,part,i==0?17:14,i==0?white:muted,i==0,6);i++;}}}
 
 System.Threading.CancellationTokenSource scan6;
 void Disk6(){
 var p=Box(body);T(p,"Очистка диска",19,white,true,6);T(p,"Проверить временные файлы и старые журналы. Удаление выполняется только после выбора и подтверждения.",14,muted,false,12);
 Btn(p,"Проверить временные файлы",()=>Embed(0),true);
 p=Box(body);T(p,"Найти крупные файлы",19,white,true,6);T(p,"Покажем до 30 самых больших файлов от 100 МБ в выбранной папке и подпапках. Недоступные каталоги и ссылки пропускаются. Поиск ничего не удаляет.",14,muted,false,14);
 var row=Row(p);var state=T(p,"",14,mint);state.Margin=new Thickness(0,12,0,0);var results=new StackPanel();body.Children.Add(results);
 Button start=null,stop=null;start=Btn(row,"Выбрать папку",async ()=>{
 using(var d=new System.Windows.Forms.FolderBrowserDialog{ShowNewFolderButton=false,Description="Где искать большие файлы?"}){
 if(d.ShowDialog()!=System.Windows.Forms.DialogResult.OK)return;
 var rootPath=d.SelectedPath;var token=scan6=new System.Threading.CancellationTokenSource();start.IsEnabled=false;stop.IsEnabled=true;results.Children.Clear();state.Text="Поиск в "+rootPath;
 int skips=0,total=0;try{
 var files=await Task.Run(()=>{var pending=new Stack<string>();pending.Push(rootPath);var hits=new List<Tuple<string,long>>();
 while(pending.Count>0&&!token.IsCancellationRequested){string dir=pending.Pop();
 try{foreach(var f in new DirectoryInfo(dir).EnumerateFileSystemInfos()){if(token.IsCancellationRequested)break;
 try{var attr=f.Attributes;if((attr&FileAttributes.ReparsePoint)!=0)continue;
 if((attr&FileAttributes.Directory)!=0){pending.Push(f.FullName);continue;}
 long size=((FileInfo)f).Length;if(size>=104857600){total++;hits.Add(Tuple.Create(f.FullName,size));if(hits.Count>=100)hits=hits.OrderByDescending(t=>t.Item2).Take(30).ToList();}}catch{skips++;}}}catch{skips++;}}
 return hits.OrderByDescending(t=>t.Item2).Take(30);});
 state.Text=(token.IsCancellationRequested?"Поиск остановлен. ":"")+"Найдено "+total+"   ·   Ошибок доступа "+skips;
 foreach(var f in files){var x=Box(results,13);T(x,VolumeText(f.Item2)+"    "+P.GetFileName(f.Item1),16,white,true,4);T(x,f.Item1,13,muted,false,7);
 Btn(x,"Показать в проводнике",()=>System.Diagnostics.Process.Start("explorer.exe","/select,\""+f.Item1+"\""));}}
 catch(Exception ex){state.Text=ex.Message;}finally{start.IsEnabled=true;stop.IsEnabled=false;}}},true);
 stop=Btn(row,"Остановить поиск",()=>{if(scan6!=null)scan6.Cancel();});stop.IsEnabled=false;}
 void Boot6(){
 var p=Box(body);T(p,"FrameShift при входе в Windows",19,white,true,5);T(p,"В автоматическом режиме панель запускается в трее и отслеживает поддерживаемые игры.",14,muted,false,12);
 Btn(p,e.automatic?"Отключить запуск FrameShift":"Включить запуск FrameShift",()=>{e.SaveAutomation(!e.automatic);Go(12);},true);
 p=Box(body);T(p,"Другие приложения",19,white,true,6);
 T(p,"Здесь перечислены записи Run для пользователя и компьютера. Они могут быть отключены. Статус и переключатели всех поддерживаемых приложений доступны в параметрах Windows.",14,muted,false,12);
 Btn(p,"Открыть автозагрузку Windows",()=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("ms-settings:startupapps"){UseShellExecute=true}),true);
 foreach(var hive in new[]{Registry.CurrentUser,Registry.LocalMachine}){
 using(var key=hive.OpenSubKey(RunKey)){if(key==null)continue;var x=Box(body);T(x,hive==Registry.CurrentUser?"Для меня":"Для всех пользователей",17,white,true,10);
 foreach(var name in key.GetValueNames().OrderBy(z=>z))T(x,name,14,muted,false,5);}}}
 string[] files6={"profiles.txt","controls81.ini",rulesFile80,"notify80.ini","palette.txt","protection72.ini","keep-modes.txt","resources.txt","trim-on-launch.txt","windows-options.txt","last-game.txt","style5.txt","display6.ini","fps52.txt","fps53.txt","overlay62.txt","power62.txt","trace62.ini","preferences61.txt","compact62.ini","order62.txt","light62.ini"};
 string dir6{get{return e.Data("backups6");}}
 string Snapshot(){
 string path=P.Combine(dir6,DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss-fff")+" "+Guid.NewGuid().ToString("N").Substring(0,5));Directory.CreateDirectory(path);
 foreach(var f in files6)if(File.Exists(e.Data(f)))File.Copy(e.Data(f),P.Combine(path,f));
 File.WriteAllText(P.Combine(path,"complete"),"6");return path;}
 void Restore6(string path){
 if(pid!=0||e.measuring||e.samplingRam||e.workerBusy||arming||e.pending>=0)throw new IOException("Сначала заверши игру и все операции.");
 string backup=Snapshot();try{foreach(var name in files6){string src=P.Combine(path,name);if(File.Exists(src))File.Copy(src,e.Data(name),true);else if(File.Exists(e.Data(name)))File.Delete(e.Data(name));}}
 catch{foreach(var f in files6){var from=P.Combine(backup,f);if(File.Exists(from))File.Copy(from,e.Data(f),true);else if(File.Exists(e.Data(f)))File.Delete(e.Data(f));}throw;}
 if(!preview){e.quit=true;Close();}}
 void Backups6(){
 var p=Box(body);T(p,"Локальные копии",19,white,true,8);
 T(p,"Сохраняются профили, исключения, параметры оптимизации, оформления и замера FPS. История, файлы игр и автозагрузка Windows остаются без изменений.",14,muted,false,12);
 Btn(p,"Сохранить текущие настройки",()=>{Snapshot();Go(13);},true);
 if(!Directory.Exists(dir6))return;
 foreach(var dir in Directory.GetDirectories(dir6).Where(s=>File.Exists(P.Combine(s,"complete"))).OrderByDescending(s=>s)){
 var x=Box(body);T(x,P.GetFileName(dir),17,white,true,10);var r=Row(x);
 Btn(r,"Восстановить…",()=>{r.Children.Clear();T(x,"Текущие параметры сохранятся отдельной копией. После восстановления панель закроется. Открой её снова с рабочего стола.",14,"#FFD08A",false,10);var options=Row(x);
 Btn(options,L("Отмена","Cancel"),()=>Go(13));Btn(options,"Восстановить и закрыть",()=>Restore6(dir),true);});}}
 void Nav6(int current){
 int[] order={0,1,2,4,5,9,10,3,11,12,6,7,13};
 foreach(int j in order){
 if(j==0||j==4||j==3||j==7){var group=T(left,j==0?"    ИГРЫ":j==4?"    ПРОИЗВОДИТЕЛЬНОСТЬ":j==3?"    WINDOWS":"    ПАНЕЛЬ",10,muted,true,6);group.Margin=new Thickness(0,j==0?0:12,0,7);}
 var b=Btn(left,"",()=>Go(j),j==current,180);b.Padding=new Thickness(10,8,10,8);b.Margin=new Thickness(0,0,0,3);b.ToolTip=hints[j];
 if(j!=current)b.Background=Brushes.Transparent;
 var row=new StackPanel{Width=154,Orientation=Orientation.Horizontal};
 string glyph=j<8?icons[j]:j==9?"\uE9D2":j==10?"\uE8A1":j==11?"\uEDA2":j==12?"\uE7E8":"\uE74E";
 var icon=T(row,glyph,16,j==current?white:muted);icon.FontFamily=new FontFamily("Segoe MDL2 Assets");icon.Width=27;icon.VerticalAlignment=VerticalAlignment.Center;
 T(row,sections6[j],14,j==current?white:muted,true);b.Content=row;System.Windows.Automation.AutomationProperties.SetName(b,sections6[j]);}}
 }
}
