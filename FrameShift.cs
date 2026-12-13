using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Net.NetworkInformation;
using F=System.Windows.Forms;
using P=System.IO.Path;
partial class GamePanel {
 static bool preview;
 [STAThread]static void Main(string[] args){
 if(args.Length==2&&args[0]=="--capture71"){Environment.ExitCode=Capture71(args[1]);return;}
 #if PREVIEW
 preview=args.Contains("--preview");
#else
 preview=false;
#endif
 if(!Environment.Is64BitOperatingSystem||Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE")!="AMD64"){MessageBox.Show("FrameShift requires Windows x64.");return;}
 bool first;using(var m=new System.Threading.Mutex(true,@"Local\GameModeDesktop"+(preview?"Preview":""),out first)){
 if(!preview){wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,@"Local\GameModeDesktopWake");if(!first){wake.Set();if(Process.GetProcessesByName("GameMode").Length>0)MessageBox.Show("Открыта предыдущая версия. Сохрани изменения и выйди из Game Mode перед запуском FrameShift.","FrameShift");return;}}
 F.Application.EnableVisualStyles();var app=new Application();var s=new Shell();app.Run(s);}
 }
 partial class Shell:Window{
 GamePanel e=new GamePanel();
 StackPanel left=new StackPanel(),body=new StackPanel();
 DockPanel root=new DockPanel(); ScrollViewer scroll=new ScrollViewer();
 System.Windows.Forms.Integration.WindowsFormsHost host=new System.Windows.Forms.Integration.WindowsFormsHost();
 string[] pages={"Главная","Библиотека","Оптимизация","Память","Мониторинг","Статистика","Сеть","Настройки"};
 string[] icons={"\uE80F","\uE7FC","\uE945","\uE950","\uE9D9","\uE9D2","\uE701","\uE713"};
 string[] themes={"Nebula","Glacier","Emerald","Inferno","Monochrome"};
 string[] colors={"#8957FF","#328BDB","#168263","#CD512C","#586476"};
 const string ink="#0B0D12",card="#151922",muted="#A8B1C6",white="#F6F7FF",mint="#57E4BB";
 string accent;int page=-1,embedded=-1,shown=-1;
 TextBlock status,info,network;Button launch;
 List<Action> updates=new List<Action>();
 List<double>[] data={new List<double>(),new List<double>(),new List<double>()};
 string[] val={"—","—","—"},detail={"","",""};
 int pid;DateTime since;string title,sample;double peak;int heat;
 static SolidColorBrush B(string s){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(Palette62(s)));}
 static TextBlock T(Panel p,string s,double size=15,string color=white,bool bold=false,int bottom=0){
 var x=new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,Margin=new Thickness(0,0,0,bottom),TextWrapping=TextWrapping.Wrap};p.Children.Add(x);return x;}
 static WrapPanel Row(Panel p){var x=new WrapPanel{};p.Children.Add(x);return x;}
 static StackPanel Box(Panel p,int pad=20,int gap=14){
 var x=new StackPanel();p.Children.Add(new Border{Background=B(card),CornerRadius=new CornerRadius(16),Padding=new Thickness(pad),Child=x,Margin=new Thickness(0,0,0,gap)});return x;}
 Button Btn(Panel p,string label,Action act,bool main=false,int w=0){
 var x=new Button{Content=label,FontSize=14,FontWeight=FontWeights.SemiBold,Foreground=B(white),Background=B(main?accent:"#262D3E"),Padding=new Thickness(17,11,17,11),Margin=new Thickness(0,0,8,8),Cursor=System.Windows.Input.Cursors.Hand,HorizontalAlignment=HorizontalAlignment.Left};
 if(main)x.Foreground=Brushes.White;if(w>0)x.Width=w;
 x.Template=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'><Border Background='{TemplateBinding Background}' CornerRadius='10' Padding='{TemplateBinding Padding}'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter Property='Opacity' Value='.78'/></Trigger><Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='.5'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
 if(tips6.ContainsKey(label))x.ToolTip=tips6[label];x.Click+=delegate{try{act();Sync();}catch(Exception ex){MessageBox.Show(this,ex.Message,"FrameShift");}};p.Children.Add(x);return x;}
 DockPanel frame56=new DockPanel();StackPanel logo56=new StackPanel{Orientation=Orientation.Horizontal};
 TextBlock mode56;Button max56;
 void Chrome56(){
 Content=frame56;frame56.Background=B(ink);
 System.Windows.Shell.WindowChrome.SetWindowChrome(this,new System.Windows.Shell.WindowChrome{CaptionHeight=52,ResizeBorderThickness=new Thickness(6),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false});
 var bar=new DockPanel{Height=52,Background=B("#10131B")};var edge=new Border{Child=bar,BorderBrush=B("#232839"),BorderThickness=new Thickness(0,0,0,1)};
 DockPanel.SetDock(edge,System.Windows.Controls.Dock.Top);frame56.Children.Add(edge);frame56.Children.Add(root);
 logo56.Margin=new Thickness(22,0,0,0);logo56.VerticalAlignment=VerticalAlignment.Center;bar.Children.Add(logo56);
 var mark=new System.Windows.Shapes.Path{Data=Geometry.Parse("M0,23 L9,1 29,1 26,7 14,7 12,12 22,12 19,18 10,18 8,23 Z"),Fill=B("#9875FF"),VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,9,0)};logo56.Children.Add(mark);
 T(logo56,"FrameShift",19,white,true);T(logo56,"8.1.9 Preview",12,muted,true).Margin=new Thickness(9,6,0,0);
 var buttons=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,6,0)};DockPanel.SetDock(buttons,System.Windows.Controls.Dock.Right);bar.Children.Add(buttons);
 Action toggle=()=>WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
 Func<string,string,Action,Button> button=(glyph,label,act)=>{
 var b=Btn(buttons,glyph,act,false,45);b.Height=36;b.Padding=new Thickness(0);b.Margin=new Thickness(1,0,1,0);b.Background=Brushes.Transparent;b.FontFamily=new FontFamily("Segoe MDL2 Assets");b.FontSize=12;b.FontWeight=FontWeights.Normal;b.ToolTip=label;
 System.Windows.Automation.AutomationProperties.SetName(b,label);
 System.Windows.Shell.WindowChrome.SetIsHitTestVisibleInChrome(b,true);
 b.MouseEnter+=delegate{b.Background=B(glyph=="\uE8BB"?"#D53650":"#343C51");};b.MouseLeave+=delegate{b.Background=Brushes.Transparent;};return b;};
 button("\uE921",L("Свернуть","Minimize"),()=>WindowState=WindowState.Minimized);
 max56=button("\uE922",L("Развернуть","Maximize"),toggle);button("\uE8BB",L("Закрыть","Close"),Close);
 StateChanged+=delegate{bool max=WindowState==WindowState.Maximized;max56.Content=max?"\uE923":"\uE922";max56.ToolTip=max?L("Восстановить","Restore"):L("Развернуть","Maximize");System.Windows.Automation.AutomationProperties.SetName(max56,(string)max56.ToolTip);frame56.Margin=max?SystemParameters.WindowResizeBorderThickness:new Thickness(0);};
 var dock=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,16,0)};
 bar.Children.Add(dock);T(dock,"●  ",12,mint);mode56=T(dock,"",13,muted,true);
 dock.Children.Add(new Border{Background=B("#323747"),Width=1,Height=19,Margin=new Thickness(22,0,0,0)});
 }
 DockPanel content81=new DockPanel();WrapPanel tabs81=new WrapPanel();
 public Shell(){
 using(var logo=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location)){Icon=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(logo.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());}
 black81=e.Read("light62.ini").FirstOrDefault()=="2";light=e.Read("light62.ini").FirstOrDefault()=="1";Title="FrameShift   /   8.1.9 Preview";Width=Math.Min(1250,SystemParameters.WorkArea.Width);Height=Math.Min(836,SystemParameters.WorkArea.Height);MinWidth=720;MinHeight=500;WindowStartupLocation=WindowStartupLocation.CenterScreen;Background=B(ink);FontFamily=new FontFamily("Segoe UI");UseLayoutRounding=true;
 Resources[typeof(System.Windows.Controls.Primitives.ScrollBar)]=(Style)System.Windows.Markup.XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='ScrollBar'><Style.Triggers><Trigger Property='Orientation' Value='Vertical'><Setter Property='Width' Value='12'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'><Grid Background='Transparent'><Track Name='PART_Track' IsDirectionReversed='True' Orientation='Vertical'><Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand' Opacity='0'/></Track.DecreaseRepeatButton><Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand' Opacity='0'/></Track.IncreaseRepeatButton><Track.Thumb><Thumb MinHeight='26'><Thumb.Template><ControlTemplate TargetType='Thumb'><Border Background='#777780' CornerRadius='4' Margin='3,2' Opacity='.72'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb></Track></Grid></ControlTemplate></Setter.Value></Setter></Trigger></Style.Triggers></Style>");
 Chrome56();SizeChanged+=delegate{scroll.HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled;};root.Background=B(ink);var side=new Border{Child=new ScrollViewer{Content=left,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},Background=B("#10131B"),Width=206,Padding=new Thickness(14,23,12,10)};DockPanel.SetDock(side,System.Windows.Controls.Dock.Left);root.Children.Add(side);
 scroll.VerticalScrollBarVisibility=ScrollBarVisibility.Auto;scroll.Content=body;scroll.HorizontalScrollBarVisibility=ScrollBarVisibility.Auto;body.MinWidth=728;body.Margin=new Thickness(24,12,24,18);var workspace=new Grid();root.Children.Add(workspace);workspace.Children.Add(content81);DockPanel.SetDock(tabs81,System.Windows.Controls.Dock.Top);content81.Children.Add(tabs81);content81.Children.Add(scroll);scroll.ClipToBounds=true;tabs81.SetBinding(VisibilityProperty,new System.Windows.Data.Binding("Visibility"){Source=scroll});workspace.Children.Add(host);host.Visibility=Visibility.Collapsed;
 e.TopLevel=false;e.FormBorderStyle=F.FormBorderStyle.None;e.Dock=F.DockStyle.Fill;
 var holder=new F.Panel();holder.Controls.Add(e);host.Child=holder;e.Show();var h=e.Handle;
 e.rail.Visible=false;e.sheet.Left=e.desk.Left=0;e.sheet.Top=0;e.ui=this;
 accent=colors[Math.Max(0,Array.IndexOf(themes,e.Read("style5.txt").FirstOrDefault()))];
 detail[0]=Convert.ToString(Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0","ProcessorNameString","CPU")).Trim();
 Init6();Load61();Init62();notices80=e.Read("notify80.ini").FirstOrDefault()!="0";Update80();Go(wizard?14:0);
 Loaded+=delegate{
 if(preview){Dispatcher.BeginInvoke(new Action(Preview));return;}
 Setup();if(!wizard&&e.automatic&&Environment.GetCommandLineArgs().Contains("--tray"))Hide();
 e.Check();Sync();
 System.Threading.Tasks.Task.Run(delegate{try{using(var q=new System.Management.ManagementObjectSearcher("SELECT Name FROM Win32_VideoController")){var g=q.Get().Cast<System.Management.ManagementObject>().Select(z=>z["Name"].ToString()).OrderByDescending(z=>z.Contains("NVIDIA")).FirstOrDefault();Dispatcher.BeginInvoke(new Action(()=>detail[1]=g));}}catch{}});};
 Closing+=(s,a)=>{if(traceBusy71){a.Cancel=true;Go(15);return;}if(e.phase>0)StopPair(L("Отменено","Cancelled"));if(e.measuring){a.Cancel=true;Go(5);return;}if(e.workerBusy){a.Cancel=true;if(e.layers.Count==0&&embedded!=2)Go(3);return;}if(e.automatic&&!e.quit&&!preview){a.Cancel=true;Hide();return;}e.quit=true;e.Close();};
 }
 public void Reveal(){Show();WindowState=WindowState.Normal;Activate();}
 public System.Drawing.Color Primary(){return System.Drawing.ColorTranslator.FromHtml(accent);}
 public void MemoryTab(){Go(3);}
 public void Embed(int tab){
 if(tab<0)Reveal();else{embedded=tab;e.ShowTools(tab);}
 scroll.Visibility=Visibility.Collapsed;host.Visibility=Visibility.Visible;host.UpdateLayout();e.PerformLayout();left.IsEnabled=tab>=0;}
 public void After(){left.IsEnabled=true;if(embedded<0)Dispatcher.BeginInvoke(new Action(()=>{if(e.layers.Count==0){if(page==8||page==3){host.Visibility=Visibility.Collapsed;scroll.Visibility=Visibility.Visible;}else Go(page);}}));}
 void Go(int k){if(e.phase!=0&&k!=18)return;listen81=-1;EndMouse();if(scan6!=null)scan6.Cancel();listening=false;
 body.MinWidth=k==1?220:430;scroll.HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled;page=k;shown=e.chosen;embedded=-1;host.Visibility=Visibility.Collapsed;scroll.Visibility=Visibility.Visible;scroll.ScrollToTop();e.Dashboard();
 updates.Clear();body.Children.Clear();left.Children.Clear();launch=null;network=null;info=null;
 mode56.Text=e.automatic?L("Автоматический режим","Automatic mode"):L("Ручной режим","Manual mode");((System.Windows.Shapes.Path)logo56.Children[0]).Fill=B(accent);
 Nav63(k);
 status=T(left,"",13,mint,true);
 MatchTheme();
 var top=new DockPanel();body.Children.Add(top);if(k==0){var chip=T(top,L("●   Обновление каждые 2,5 с","●   Refresh every 2.5 seconds"),13,mint,true,13);DockPanel.SetDock(chip,System.Windows.Controls.Dock.Right);chip.VerticalAlignment=VerticalAlignment.Center;}
 T(top,k==0?L("Состояние ПК","PC status"):Title61(k),28,white,true,k==0?16:4);if(k!=0)T(body,Hint61(k),14,muted,false,15);
 switch(k){case 0:HomeView();break;case 1:Library();break;case 2:Tools();break;case 3:Memory55(0);break;case 4:Overlay6();break;case 5:HistoryView();break;case 6:Net();break;case 7:Settings();break;case 9:Lab6();break;case 10:Reports6();break;case 11:Disk6();break;case 12:Boot6();break;case 13:Backups6();break;case 14:Start61();break;case 15:Latency61();break;case 16:Mouse61();break;case 17:Exchange61();break;case 18:CompareView();break;case 19:TracePage();break;case 20:HardwarePage();break;case 21:HelpPage();break;case 22:Scan63(true);break;case 23:Windows63();break;case 24:Scan63(false);break;case 25:Restore63();break;case 26:Protect72();break;case 27:Rules80();break;case 28:Auto80();break;case 29:Sessions80();break;case 30:Distribution80();break;case 31:Keys81();break;}
 info=T(body,"",13,muted);Sync();if(!preview)body.BeginAnimation(OpacityProperty,new DoubleAnimation(.55,1,TimeSpan.FromMilliseconds(165)));
 }
 Brush Cover(int i,bool tall){
 try{string path=tall?e.Read("cover-"+i+".txt").FirstOrDefault():null;
 if(!File.Exists(path)){var dir=P.Combine(SteamFolder(),"appcache","librarycache",i==6?"252950":i==7?"2497900":i==5?"none":e.targets[i]);path=(tall?new[]{"library_600x900.jpg","library_capsule.jpg","library_capsule.png","library_header.jpg"}:new[]{"library_hero.jpg"}).SelectMany(n=>Directory.GetFiles(dir,n,SearchOption.AllDirectories)).First();}var im=new BitmapImage();im.BeginInit();im.CacheOption=BitmapCacheOption.OnLoad;im.DecodePixelWidth=tall?350:1450;im.UriSource=new Uri(path);im.EndInit();return new ImageBrush(im){Stretch=tall?Stretch.Uniform:Stretch.UniformToFill};}catch{}
 if(tall){
 var art=new DrawingGroup();using(var dc=art.Open()){
 string hot=i==5?"#FF4659":i==6?"#51CCFF":"#B4C0A2";
 dc.DrawRectangle(new LinearGradientBrush(B(i==5?"#681B32":i==6?"#135CB3":"#869782").Color,B("#081324").Color,82),null,new Rect(0,0,200,300));
 if(i==5){for(int j=0;j<6;j++){dc.DrawGeometry(j==0?B(hot):null,new Pen(B(hot),1),Geometry.Parse("M 16,"+(47+j*9)+" l 98,100 h -41 l -57,-57 Z"));}dc.DrawGeometry(B(white),null,Geometry.Parse("M184,47 L184,91 146,129 104,129 Z"));}
 else if(i==6){for(int j=0;j<7;j++)dc.DrawLine(new Pen(B(j%2==0?hot:"#FF963C"),4),new Point(0,168+j*9),new Point(122,63+j*9));
 dc.DrawEllipse(B("#102847"),new Pen(B(white),5),new Point(123,90),51,51);dc.DrawGeometry(B(white),new Pen(B(white),3),Geometry.Parse("M123,66 l24,18 -9,28 h-30 l-9,-28 Z M123,66 V39 M147,84 L172,76 M138,112 L153,131 M108,112 L93,131 M99,84 L74,76"));}
 else{dc.DrawEllipse(B("#ECEDD5"),null,new Point(121,85),42,42);for(int j=0;j<20;j++){int x=j*9+10,y=30+(j*73)%143;for(int l=0;l<4;l++)dc.DrawGeometry(B("#101F22"),null,Geometry.Parse("M"+x+","+(y+l*20)+" l-10,52 h20 Z"));dc.DrawLine(new Pen(B("#101F22"),4),new Point(x,y+30),new Point(x,280));}dc.DrawRectangle(new LinearGradientBrush(B("#00101F22").Color,B("#101F22").Color,90),null,new Rect(0,165,200,135));}
 }return new DrawingBrush(art);}
 return new LinearGradientBrush(B(accent).Color,B("#182334").Color,45);}
 [System.Runtime.InteropServices.DllImport("GameMetrics.dll")] static extern void Extra([System.Runtime.InteropServices.Out]double[] a);
 string[] sensors={"—","—","—","—"};
 string cpuSource="";int cpuPeak;int gpuPeak;bool reading;DateTime retry;
 void ReadSensors(int gpu,int t){
 if(t>0&&gpu>=0)gpuPeak=Math.Max(t,gpuPeak);
 sensors[0]=t>0&&gpu>=0?t+" °C":"—";
 var ex=new double[3];if(gpu>=0)try{Extra(ex);}catch{}
 sensors[2]=ex[1]>0?string.Format(L("{0:F1} / {1:F1} ГБ","{0:F1} / {1:F1} GB"),ex[0],ex[1]):"—";
 sensors[3]=ex[2]>0?ex[2].ToString("F1")+L(" Вт"," W"):"—";
 if(reading||DateTime.UtcNow<retry)return;reading=true;
 System.Threading.Tasks.Task.Run(delegate{
 double temp=0;string src="";
 try{using(var query=new System.Management.ManagementObjectSearcher(@"root\wmi","SELECT * FROM AsusAtkWmi_WMNB WHERE Active=True"))
 foreach(System.Management.ManagementObject obj in query.Get()){
 using(var input=obj.GetMethodParameters("DSTS")){
 input["Device_ID"]=0x00120094u;
 using(var result=obj.InvokeMethod("DSTS",input,null)){
 long value=Convert.ToInt64(result["device_status"])-65536;
 if(value>0&&value<130){temp=value;src="ASUS WMI";break;}}}}}catch{}
 if(temp==0)foreach(string ns in new[]{"LibreHardwareMonitor","OpenHardwareMonitor"}){
 try{using(var q=new System.Management.ManagementObjectSearcher(@"root\"+ns,"SELECT * FROM Sensor WHERE SensorType='Temperature'"))
 foreach(System.Management.ManagementObject s in q.Get()){
 string name=(s["Name"]+"").ToLowerInvariant(),id=(s["Identifier"]+"").ToLowerInvariant();
 if(!id.Contains("cpu")||!(name.Contains("package")||name.Contains("tctl")||name.Contains("tdie")))continue;
 double value=Convert.ToDouble(s["Value"]);if(value>0&&value<130)temp=Math.Max(temp,value);}}catch{}
 if(temp>0){src=ns;break;}}
 Dispatcher.BeginInvoke(new Action(()=>{cpuSource=src;cpuPeak=Math.Max(cpuPeak,(int)temp);if(preview)File.AppendAllText("read541.txt",src+" "+temp+"\n");sensors[1]=temp>0?temp.ToString("F0")+" °C":"—";reading=false;retry=DateTime.UtcNow.AddSeconds(temp>0?2:60);}));
 });}
 void Dashboard54(){
  if(!reverse)Meters(false);
 var card54=Box(body,18);var row=new System.Windows.Controls.Primitives.UniformGrid{Columns=4};card54.Children.Add(row);
 for(int i=0;i<4;i++){int j=i;var col=new StackPanel();row.Children.Add(new Border{Child=col,BorderBrush=B("#2C3240"),BorderThickness=new Thickness(i==0?0:1,0,0,0),Padding=new Thickness(i==0?0:16,0,0,0)});
 T(col,new[]{L("Температура GPU","GPU temperature"),L("Температура CPU","CPU temperature"),L("Видеопамять","Video memory"),L("Мощность GPU","GPU power")}[j],14,muted,true,4);
 var n=T(col,"",23,i<=1?"#FFBB71":white,true,3);var d=T(col,"",12,muted);
 updates.Add(()=>{n.Text=sensors[j];d.Text=j==1&&sensors[1]!="—"?cpuSource+L("   ·   Пик ","   ·   Peak ")+cpuPeak+" °C":j==0&&gpuPeak>0?L("Пик с запуска  ","Peak since launch  ")+gpuPeak+" °C":sensors[j]=="—"?L("Датчик недоступен","Sensor unavailable"):new[]{L("Сейчас","Current"),L("Сейчас","Current"),L("Занято / всего","Used / total"),L("Сейчас","Current")}[j];});
 if(j==1)col.ToolTip="Источники температуры CPU — ASUS WMI, LibreHardwareMonitor или OpenHardwareMonitor.";
 }
 if(reverse)Meters(false);}
 void HomeView(){Home63();Dashboard54();if(compact){Basic61();return;}if(tier==0)Basic61();
 int k=e.chosen;
 var hero=new Border{CornerRadius=new CornerRadius(20),Background=Cover(k,false),Margin=new Thickness(0,0,0,20)};body.Children.Add(hero);
 var p=new StackPanel{Margin=new Thickness(26,17,12,17)};hero.Child=new Border{Child=p,CornerRadius=hero.CornerRadius,Background=new LinearGradientBrush(B("#FF10131F").Color,B("#00101320").Color,0)};
 if(k==5&&hero.Background is LinearGradientBrush){
 var art=new Grid{ClipToBounds=true};var layer=hero.Child;hero.Child=null;hero.Background=new LinearGradientBrush(B("#171B2A").Color,B("#682136").Color,0);hero.Child=art;
 var emblem=new System.Windows.Shapes.Path{Data=Geometry.Parse("M0,0 L140,144 72,144 0,68 Z M220,0 L220,68 174,116 108,116 Z"),Fill=B("#ED405A"),Stretch=Stretch.Fill,Width=217,Height=143,Margin=new Thickness(0,0,46,0),HorizontalAlignment=HorizontalAlignment.Right};
 art.Children.Add(emblem);art.Children.Add(layer);}
 T(p,e.shops[k].ToUpper()+"    /    "+(e.installed[k]?L("УСТАНОВЛЕНО","INSTALLED"):L("ПРОФИЛЬ","PROFILE")),12,mint,true,13);
 T(p,e.titles[k],30,white,true,6);T(p,(english?new[]{"Normal","Gaming","Maximum"}[e.levels[k].SelectedIndex]:e.levels[k].Text)+"    ·    "+(english?new[]{"Windows","Skip core 0","L3 A","L3 B","Skip CPU 0"}[e.choices[k].SelectedIndex]:e.choices[k].Text),15,white,false,14);
 foreach(var label in p.Children.OfType<TextBlock>())label.Foreground=Brushes.White;var r=Row(p);launch=Btn(r,L("Играть","Play"),()=>e.Launch(k),true,198);if(tier>0)Btn(r,L("Профиль игры","Game profile"),Profile);Btn(r,L("Сменить игру","Change game"),()=>Go(1));
 if(tier==0)return; r=Row(body);r.Margin=new Thickness(0,0,0,12);Btn(r,L("Замер FPS","FPS test"),()=>Go(5));Btn(r,L("Исключения для приложений","Keep apps open"),()=>e.Options(k));Btn(r,L("Очистка ОЗУ","Memory"),()=>Go(3));Btn(r,L("Диагностика","Diagnostics"),()=>Embed(8));
 var help=Box(body,14);var steps=Row(help);T(steps,L("С чего начать    ","Getting started    "),15,white,true).VerticalAlignment=VerticalAlignment.Center;Btn(steps,L("1. Выбрать игру","1. Choose game"),()=>Go(1));Btn(steps,L("2. Настроить профиль","2. Set profile"),Profile);Btn(steps,L("3. Измерить FPS","3. Test FPS"),()=>Go(5));
 }

 void Profile(){
 int k=e.chosen,back=page,mode=e.levels[k].SelectedIndex,cpu=e.choices[k].SelectedIndex;
 page=8;updates.Clear();body.Children.Clear();scroll.ScrollToTop();info=null;launch=null;
 var head=Row(body);head.Margin=new Thickness(0,0,0,18);
 head.Children.Add(new Border{Width=64,Height=96,CornerRadius=new CornerRadius(8),Background=Cover(k,true),Margin=new Thickness(0,0,20,0)});
 var title=new StackPanel{VerticalAlignment=VerticalAlignment.Center};head.Children.Add(title);
 T(title,L("ПРОФИЛЬ ИГРЫ","GAME PROFILE"),12,mint,true,4);T(title,e.titles[k],30,white,true);
 var p=Box(body);T(p,L("Режим работы","Mode"),18,white,true,12);
 var row=Row(p);var desc=T(p,"",15,muted);desc.Margin=new Thickness(0,10,0,0);
 Action<int> select=i=>{mode=i;for(int a=0;a<3;a++)((Button)row.Children[a]).Background=B(a==i?accent:"#262D3E");
 desc.Text=new[]{"Питание и фон остаются без изменений. Выбор ядер действует отдельно.","Применяет игровой профиль питания и оставляет приложения открытыми.","Перед запуском предложит закрыть лишние окна с твоего разрешения."}[i];};
 foreach(var name in new[]{L("Обычный","Normal"),L("Игровой","Gaming"),L("Максимальный","Maximum")}){int i=row.Children.Count;Btn(row,name,()=>select(i),false,185);}select(mode);
 if(tier==2&&masks[1]!=0){p=Box(body);T(p,L("Ядра процессора","CPU cores"),18,white,true,12);var cr=Row(p);
 Action<int> choose=i=>{cpu=i;for(int a=0;a<cr.Children.Count;a++)((Button)cr.Children[a]).Background=B(a==i?accent:"#262D3E");};
 foreach(var name in Options61()){int i=cr.Children.Count;Btn(cr,name,()=>choose(i),false,155);}choose(cpu);}
 p=Box(body);T(p,L("Для всех игр","All games"),18,white,true,8);
 Func<string,bool,Button> toggle=(label,on)=>{Button b=null;Action draw=()=>{b.Content=(on?L("●   Вкл","●   On"):L("○   Выкл","○   Off"));b.Background=B(on?"#176653":"#30384A");b.Tag=on;};var r=Row(p);r.Margin=new Thickness(0,6,0,0);b=Btn(r,"",()=>{on=!on;draw();},false,100);b.Padding=new Thickness(8,6,8,6);draw();T(r,label,15).VerticalAlignment=VerticalAlignment.Center;return b;};
 var priority=toggle("Снижать приоритет фоновых приложений",e.tune.Checked);
 var split=toggle("Переносить фон на другой L3 при выборе одного блока",e.split.Checked);
 if(tier!=2||!groups)((Panel)split.Parent).Visibility=Visibility.Collapsed;
 split.IsEnabled=(bool)priority.Tag;priority.Click+=delegate{split.IsEnabled=(bool)priority.Tag;};
 var trim=toggle("Очищать ОЗУ перед запуском из панели, если свободно меньше 2 ГБ",e.autoTrim);
 var actions=Row(body);Btn(actions,L("Сохранить профиль","Save profile"),()=>{
 File.WriteAllText(e.Data("trim-on-launch.txt"),(bool)trim.Tag?"yes":"no");e.autoTrim=(bool)trim.Tag;
 if(mode!=e.levels[k].SelectedIndex)e.asked[k]=false;
 e.busy=true;try{e.levels[k].SelectedIndex=mode;e.choices[k].SelectedIndex=cpu;e.tune.Checked=(bool)priority.Tag;e.split.Checked=groups&&(bool)split.Tag;}finally{e.busy=false;}
 e.Save();e.WriteModes();e.rollback=null;e.undo.Visible=false;e.next=DateTime.MinValue;Go(back);e.Check();},true);
 Btn(actions,L("Отмена","Cancel"),()=>Go(back));Btn(actions,L("Какие окна оставить?","Keep apps open"),()=>e.Options(k));
 }
 void Library(){
 T(body,L("Нажми на постер, чтобы выбрать игру. Правый клик меняет обложку.","Click a poster to select a game. Right-click to change its cover."),14,muted,false,16);var w=new WrapPanel();body.Children.Add(w);
 for(int i=0;i<8;i++){
 int k=i;var x=Box(w,11);((Border)x.Parent).Width=216;((Border)x.Parent).Margin=new Thickness(0,0,12,14);
 var b=new Border{Background=Cover(k,true),Height=291,CornerRadius=new CornerRadius(10),Margin=new Thickness(0,0,0,10),Cursor=System.Windows.Input.Cursors.Hand};x.Children.Add(b);b.ToolTip="Нажми для выбора игры. Правой кнопкой можно сменить обложку.";var menu=new ContextMenu();var change=new MenuItem{Header=L("Выбрать обложку…","Select cover…")};change.Click+=delegate{var d=new Microsoft.Win32.OpenFileDialog{Filter="Обложки|*.jpg;*.jpeg;*.png"};if(d.ShowDialog(this)==true){File.WriteAllText(e.Data("cover-"+k+".txt"),d.FileName);Go(1);}};menu.Items.Add(change);var reset=new MenuItem{Header=L("Вернуть стандартную","Reset cover")};reset.Click+=delegate{File.WriteAllText(e.Data("cover-"+k+".txt"),"");Go(1);};menu.Items.Add(reset);b.ContextMenu=menu;
 Action choose=()=>{e.SelectGame(k);Go(0);};b.MouseLeftButtonUp+=delegate{choose();};if(b.Background is DrawingBrush)b.Child=new TextBlock{Text=e.titles[k],TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center,Foreground=B(white),FontSize=23,FontWeight=FontWeights.Bold,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,0,0,33)};
 T(x,e.titles[k],17,white,true,4);var f=e.Records(k).FirstOrDefault();var mins=e.Read("time5-"+k).Select(z=>{double d;return double.TryParse(z,out d)?d:0;}).Sum();
 T(x,(f==null?e.shops[k]:f.fps.ToString("F0")+" FPS")+"   ·   "+mins.ToString("F0")+" мин",13,muted,false,10);
 var r=Row(x);Btn(r,L("Выбрать","Select"),choose);if(e.installed[k])Btn(r,L("Играть","Play"),()=>{choose();e.Launch(k);},true);}
 ExtraGames(body);var box=Box(body);T(box,L("Свои игры","Custom games"),19,white,true,5);T(box,L("Ярлыки для запуска без автоматического профиля и статистики.","Launch shortcuts without automatic profiles or statistics."),14,muted,false,12);
 var files=e.Read("custom5.txt").Where(z=>z.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)&&File.Exists(z)).Distinct(cmp).ToList();
 foreach(string file in files){var r=Row(box);var bt=Btn(r,P.GetFileName(file),()=>Process.Start(new ProcessStartInfo(file){WorkingDirectory=P.GetDirectoryName(file)}));bt.ToolTip=file;Btn(r,L("Убрать","Remove"),()=>{File.WriteAllLines(e.Data("custom5.txt"),files.Where(z=>z!=file));Go(1);});}
 Btn(box,L("+   Добавить EXE","+   Add EXE"),()=>{var d=new Microsoft.Win32.OpenFileDialog{Filter="Приложение|*.exe"};if(d.ShowDialog(this)==true){File.AppendAllText(e.Data("custom5.txt"),d.FileName+Environment.NewLine);Go(1);}},true);
 }
 void Tools(){
 var x=Box(body);T(x,e.titles[e.chosen],23,white,true,6);T(x,"Сначала создаётся копия настроек. При запуске игры панель снизит приоритет фона. При нехватке памяти возможна очистка ОЗУ.",15,muted,false,16);
 var r=Row(x);Btn(r,L("Ускорить перед игрой","Prepare for game"),()=>{if(pid==0&&!e.samplingRam)Snapshot();e.Optimize();if(e.layers.Count==0)Go(2);},true);Btn(r,L("Ядра и фоновые задачи","Cores and background apps"),Profile);if(e.rollback!=null)Btn(r,L("Отменить","Undo"),()=>{e.rollback();Go(2);});
 x=Box(body);T(x,L("Обслуживание Windows","Windows maintenance"),20,white,true,14);r=Row(x);Btn(r,L("Диагностика","Diagnostics"),()=>Embed(8));Btn(r,L("Файлы и диск","Storage"),()=>Go(11));Btn(r,L("Процессы","Processes"),()=>Embed(4));Btn(r,L("Службы","Services"),()=>Embed(5));}
 void Meters(bool big){
 var grid=new System.Windows.Controls.Primitives.UniformGrid{Columns=big?1:3,Margin=new Thickness(0,0,-12,0)};body.Children.Add(grid);
 for(int i=0;i<3;i++){int j=i;var p=Box(grid,17);((Border)p.Parent).Margin=new Thickness(0,0,12,15);
 string color=new[]{accent,"#5DB4FF",mint}[i];var r=Row(p);T(r,"●  ",12,color,true);T(r,new[]{L("ПРОЦЕССОР","CPU"),L("ВИДЕОКАРТА","GPU"),L("ПАМЯТЬ","MEMORY")}[i],12,muted,true);
 var num=T(p,val[i],30,white,true);var path=new Polyline{Stroke=B(color),StrokeThickness=2.2,StrokeLineJoin=PenLineJoin.Round};
 var c=new Canvas{Height=big?66:50,ClipToBounds=true,Margin=new Thickness(0,7,0,7)};var fill=new Polygon{Fill=new LinearGradientBrush(B("#55"+color.Substring(1)).Color,B("#00"+color.Substring(1)).Color,90)};for(int h=1;h<=3;h++)c.Children.Add(new Line{X2=4000,Y1=h*c.Height/4,Y2=h*c.Height/4,Stroke=B("#252B38"),StrokeThickness=1});c.Children.Add(fill);c.Children.Add(path);p.Children.Add(c);
 c.MouseMove+=(src,ev)=>{var a=data[j];if(a.Count>0&&c.ActualWidth>0){int index=Math.Min(a.Count-1,Math.Max(0,(int)Math.Round(ev.GetPosition(c).X*(a.Count-1)/c.ActualWidth)));c.ToolTip=a[index].ToString("F1")+" %   ·   −"+((a.Count-1-index)*2.5).ToString("F1")+" s";}};var text=T(p,"",13,muted);text.MaxHeight=big?44:36;
 Action draw=()=>{num.Text=val[j]+(big&&j==1?"     "+sensors[0]:"");text.Text=detail[j];var pts=new PointCollection();var a=data[j];for(int l=0;l<a.Count;l++)pts.Add(new Point(c.ActualWidth*l/Math.Max(1,a.Count-1),2+(c.Height-4)*(1-a[l]/100)));path.Points=pts;if(pts.Count>1){var poly=pts.Clone();poly.Add(new Point(pts.Last().X,c.Height));poly.Add(new Point(0,c.Height));fill.Points=poly;}};c.SizeChanged+=delegate{draw();};updates.Add(draw);}
 if(!big)Arrange62(grid);if(big){T(body,"До 60 последних показаний   ·   интервал 2,5 с",14,muted,false,12);Btn(body,L("Настроить и запустить замер FPS","Configure FPS test"),()=>Go(5),true);}}
 public void Tick(int cpu,int gpu,int t,double[] ram){
 double mem=ram[1]-ram[0];double[] v={cpu,gpu,ram[1]>0?mem/ram[1]*100:-1};
 for(int i=0;i<3;i++){val[i]=v[i]<0?"—":v[i].ToString("F0")+" %";if(v[i]>=0){data[i].Add(v[i]);if(data[i].Count>60)data[i].RemoveAt(0);}}
 ReadSensors(gpu,t);if(e.measuring){measureGpu=Math.Max(measureGpu,gpu);measureMem=Math.Max(measureMem,v[2]);measureTemp=Math.Max(measureTemp,t);}detail[2]=string.Format(L("{0:F1} из {1:F1} ГБ занято","{0:F1} of {1:F1} GB used"),mem,ram[1]);
 int k=Array.FindIndex(e.games,z=>z!=null);int nextId=k<0?0:e.games[k].Id;
 if(pid!=nextId){if(pid!=0)Notice80(title+L(" • Сессия завершена"," • Session ended"));Complete80();currentLog="";
 if(pid!=0){double minutes=(DateTime.UtcNow-since).TotalMinutes;
 try{File.AppendAllText(e.Data("time5-"+Array.IndexOf(e.titles,title)),minutes+Environment.NewLine);
 File.AppendAllText(e.Data("sessions5.txt"),DateTime.Now.ToString("dd.MM.yyyy  HH:mm")+"    "+title+"    ·    "+minutes.ToString("F1")+" мин|Пик ОЗУ системы  "+peak.ToString("F1")+" ГБ    ·    GPU  "+(heat>0?heat+" °C":"—")+"    ·    CPU  "+(sessionCPU>0?sessionCPU+" °C":"—")+"|"+sample+Environment.NewLine);}catch{}
 if(k<0&&e.layers.Count==0&&embedded<0&&IsVisible&&page==0)Go(recording?29:10);}
 pid=nextId;if(k>=0){title=e.titles[k];Notice80(title+" • "+e.levels[k].Text);since=DateTime.UtcNow;peak=heat=0;sessionCPU=0;sample="Замер FPS не выполнялся";}}
 CheckPair();if(pid!=0){peak=Math.Max(peak,mem);heat=Math.Max(heat,t);sessionCPU=Math.Max(sessionCPU,(int)Number6(sensors[1],@"(\d+)"));}
 }
 bool sparse813;
 public void Report(int id,string result,double[] frames,int n,double[] stats=null){if(e.phase!=0){PairResult(id,frames,n);return;}if(n>=30){if(page==5&&summary815!=null&&!preview)Last815(summary815,e.Read("benchmarks.log"));sparse813=stats!=null&&stats[5]>1;latest=frames.Take(n).ToArray();lastGame=measureTitle;labGame=Array.IndexOf(e.titles,lastGame);advice=Suggest();if(page==9&&embedded<0&&e.layers.Count==0)Go(9);}Finish(result);if(pid==id)sample=result+(n>=30?"    ·    Кадров дольше 50 мс: "+(sparse813?stats[2]:frames.Take(n).Count(ms=>ms>50)):"");}
 public void Sync(){
 if(page==0&&shown!=e.chosen&&embedded<0&&e.layers.Count==0){Go(0);return;}
 status.Text=pid==0?L("   Ожидание игры","   Waiting for game"):"   "+title;
 if(launch!=null){launch.Content=english?(e.pending==e.chosen?"Cancel wait":e.games[e.chosen]!=null?"Running":"▶   Play"):e.play.Text;launch.IsEnabled=e.play.Enabled;}
 if(info!=null)info.Text=e.measuring?L("Идёт замер FPS…","Recording FPS…"):(page==0||page==2||page==4||page==5?e.feedback.Text:"");if(info!=null&&info.Text.StartsWith("Discord и браузеры"))info.Text="";
 foreach(var f in updates)f();}
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int n);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int n,int value);
 bool manual813,running813,stopping813;
 int seconds=30,key=119,delay=3,target;bool bound,arming;
 IntPtr hwnd;Window hud;TextBlock hudLabel,clockText;
 Stopwatch watch=new Stopwatch();System.Windows.Threading.DispatcherTimer pulse=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
 int mods=6,slot=525;bool listening;
 string ConfigPath(){return preview?"preview53.ini":e.Data("fps53.txt");}
 string Combo(){return key==0?L("Выключено","Off"):((mods&2)!=0?"Ctrl + ":"")+((mods&1)!=0?"Alt + ":"")+((mods&4)!=0?"Shift + ":"")+((mods&8)!=0?"Win + ":"")+System.Windows.Input.KeyInterop.KeyFromVirtualKey(key);}
 bool SetKey(int vk,int mask){
 if(bound&&vk==key&&mask==mods)return true;
 int other=slot==525?526:525;
 if(vk!=0&&!RegisterHotKey(hwnd,other,(uint)(mask|0x4000),(uint)vk))return false;
 if(bound)UnregisterHotKey(hwnd,slot);
 slot=other;key=vk;mods=mask;bound=vk!=0;return true;}
 void LoadCapture(){
 var cfg=File.Exists(ConfigPath())?File.ReadAllLines(ConfigPath()):e.Read("fps52.txt");int v;
 if(cfg.Length>=3){
 if(int.TryParse(cfg[0],out v)&&v>=1&&v<=3600)seconds=v;
 manual813=cfg.Length>=5&&cfg[4]=="manual";
 if(int.TryParse(cfg[2],out v)&&v>=0&&v<=10)delay=v;
 if(cfg.Length==3&&int.TryParse(cfg[1],out v)&&(v==0||v>=7&&v<=10))key=v==0?0:111+v;
 int m;if(cfg.Length>=4&&int.TryParse(cfg[1],out v)&&v>=0&&v<=254&&int.TryParse(cfg[3],out m)&&m>=0&&m<=15){key=v;mods=m;}}}
 void Setup(){
 hwnd=new System.Windows.Interop.WindowInteropHelper(this).Handle;
 LoadCapture();System.Windows.Interop.HwndSource.FromHwnd(hwnd).AddHook(Hot);SetKey(key,mods);Init81();pulse.Tick+=delegate{Countdown();};
 Closed+=delegate{if(e.measuring)StopBench();foreach(int id in ids81)if(id!=0)UnregisterHotKey(hwnd,id);Complete80();EndMouse();pulse.Stop();if(bound)UnregisterHotKey(hwnd,slot);if(hud!=null)hud.Close();};
 }
 IntPtr Hot(IntPtr h,int msg,IntPtr wp,IntPtr lp,ref bool handled){
 if(msg==0x312){int j=Array.IndexOf(ids81,wp.ToInt32());if(listen81>=0||j>=0){handled=true;if(listen81>=0)Go(31);else if(!listening)try{Action81(j);}catch(Exception ex){e.Log(ex.Message);}return IntPtr.Zero;}}
 if(msg==255&&buffer61!=IntPtr.Zero)ReceiveMouse(lp);if(msg==0x312&&wp.ToInt32()==slot&&bound){handled=true;if(!listening)BeginCapture();else{listening=false;Go(5);}}return IntPtr.Zero;}
 void SaveCapture(){File.WriteAllLines(ConfigPath(),new[]{seconds.ToString(),key.ToString(),delay.ToString(),mods.ToString(),manual813?"manual":"timer"});}
 void Display(string text){
 if(hud==null){
 hud=new Window{WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ShowActivated=false,ShowInTaskbar=false,Topmost=true,Focusable=false,IsHitTestVisible=false,ResizeMode=ResizeMode.NoResize,SizeToContent=SizeToContent.WidthAndHeight,Left=SystemParameters.WorkArea.Left+20,Top=SystemParameters.WorkArea.Top+24};
 var p=new StackPanel();hud.Content=new Border{Child=p,Background=B("#EE101421"),CornerRadius=new CornerRadius(10),Padding=new Thickness(18,10,18,12)};
 T(p,"FRAMESHIFT    /    FPS",11,mint,true,3);hudLabel=T(p,"",19,white,true);hudLabel.MaxWidth=410;
 hud.SourceInitialized+=delegate{var handle=new System.Windows.Interop.WindowInteropHelper(hud).Handle;SetWindowLong(handle,-20,GetWindowLong(handle,-20)|0x080000A0);};}
 hudLabel.Text=text;if(!hud.IsVisible)hud.Show();Place81(hud,0);if(clockText!=null)clockText.Text=text;if(page==5)foreach(var a in updates)a();
 }
 void Finish(string text){arming=false;watch.Restart();Display(text);pulse.Start();}
 TextBox durationField812;
 void Commit812(){if(durationField812==null)return;int n=Duration812(durationField812.Text);if(n>0&&n!=seconds){seconds=n;SaveCapture();}}
 void BeginCapture(){if(traceBusy71)return;if(e.phase>0){StopPair(L("Остановлено","Cancelled"));return;}
 if(e.measuring){if(running813&&!stopping813){stopping813=true;StopBench();}return;}
 if(arming){Finish(L("Отменено","Cancelled"));return;}
 if(!manual813&&durationField812!=null&&durationField812.IsVisible){if(Duration812(durationField812.Text)==0)return;Commit812();}
 if(pid==0&&!preview)e.Check();
 if(pid==0){Finish(L("Сначала запусти поддерживаемую игру","Start a supported game first"));return;}
 arming=true;target=pid;watch.Restart();pulse.Start();Countdown();}
 void Countdown(){
 if(arming){
 int left=(e.phase>0?8:delay)-(int)watch.Elapsed.TotalSeconds;
 if(left>0){Display((e.phase==0?"":stepName71()+"   ")+L("Старт через   ","Starting in   ")+left+L(" с"," s"));return;}
 arming=false;
 if(e.phase>0&&(pid!=testPid||!e.games.Any(g=>g!=null&&!g.HasExited&&g.Id==target))){StopPair("Game closed");return;}if(pid!=target||!e.games.Any(g=>g!=null&&!g.HasExited&&g.Id==target)){Finish(L("Игра закрыта","Game closed"));return;}
 watch.Restart();measureMem=measureGpu=measureTemp=0;measureTitle=title;running813=manual813&&e.phase==0;stopping813=false;e.Sample(running813?0:seconds);
 if(!e.measuring){if(e.phase>0){StopPair("Game unavailable");return;}Finish(L("Игра недоступна","Game unavailable"));return;}}
 if(e.measuring&&running813&&e.phase==0){if(pid!=target&&!stopping813){stopping813=true;StopBench();}Display(stopping813?L("Расчёт FPS…","Calculating FPS…"):L("Запись   ","Recording   ")+((int)watch.Elapsed.TotalHours).ToString("00")+watch.Elapsed.ToString(@"\:mm\:ss")+"   ·   "+(bound?Combo():L("Стоп в приложении","Stop in app")));return;}
 if(e.measuring){int left=seconds-(int)watch.Elapsed.TotalSeconds;Display((e.phase==0?"":stepName71()+"   ")+(left>0?L("Запись   ","Recording   ")+Time812(left):L("Расчёт FPS…","Calculating FPS…")));}
 else if(watch.Elapsed.TotalSeconds>=4){pulse.Stop();hud.Hide();}}
 static int Duration812(string text){
 var parts=text.Trim().Split(':');int a,b=0;
 if(parts.Length>2||!int.TryParse(parts[0],out a)||a<0||a>3600)return 0;
 if(parts.Length==2){if(!int.TryParse(parts[1],out b)||b<0||b>59)return 0;a=a*60+b;}
 return a>=1&&a<=3600?a:0;}
 static string Time812(int n){return (n/60).ToString("00")+":"+(n%60).ToString("00");}
 StackPanel summary815;
 void Last815(StackPanel p,string[] rows){
 p.Children.Clear();
 T(p,L("Последний замер","Latest test"),18,white,true,6);
 string game="",duration="";double fps=0,low=0,prev=0,prevLow=0;string[] data=null;
 for(int i=rows.Length-1;i>0;i--){
 if(!rows[i].StartsWith("FPS "))continue;
 var parts=rows[i].Split(new[]{"   /   "},StringSplitOptions.None);
 var head=rows[i-1].Split(new[]{"  •  "},StringSplitOptions.None);
 if(parts.Length<2||head.Length<2)continue;
 int pos=head[0].IndexOf("   ");if(pos<0)continue;
 string name=head[0].Substring(pos+3).Trim();if(name==""||game!=""&&name!=game)continue;
 double f,l;var ci=System.Globalization.CultureInfo.InvariantCulture;var style=System.Globalization.NumberStyles.Float;
 if(!double.TryParse(parts[0].Substring(4).Replace(',','.'),style,ci,out f)||!double.TryParse(parts[1].Replace("1% Low ","").Replace(',','.'),style,ci,out l)||!(f>0&&l>0&&f<100000&&l<100000))continue;
 if(game!=""){prev=f;prevLow=l;break;}
 game=name;fps=f;low=l;int sec;duration=int.TryParse(head[1].Split(' ')[0],out sec)&&sec>=0?Time812(sec):head[1];
 if(i+1<rows.Length&&rows[i+1].StartsWith("@815 "))data=rows[i+1].Split(' ');
 }
 if(game==""){T(p,L("После первого замера здесь появятся FPS, 1% Low, график времени кадра и число длинных кадров.","Run a test to see FPS, 1% Low, frame times and slow frames."),15,muted,false,12);T(p,L("Повтори замер в той же игре для сравнения.","Test the same game again to compare."),14,mint);return;}
 T(p,game+"    ·    "+duration,15,mint,true,13);
 var grid=new Grid();p.Children.Add(grid);
 for(int j=0;j<3;j++){grid.ColumnDefinitions.Add(new ColumnDefinition());var cell=new StackPanel();System.Windows.Controls.Grid.SetColumn(cell,j);grid.Children.Add(cell);
 T(cell,new[]{L("Средний FPS","Avg FPS"),"1% Low",L("Кадры > 50 мс","Frames > 50 ms")}[j],13,muted,false,2);
 T(cell,j==2?(data!=null&&data.Length>1?data[1]:"—"):(j==0?fps:low).ToString("0.#"),22,j==2?"#FFBC69":white,true,8);}
 if(data!=null&&data.Length>4){
 var values=data.Skip(3).Take(120).Select(v=>{int n;return int.TryParse(v,out n)&&n>=0?n/10.0:0;}).ToArray();
 double max=Math.Max(1,values.Max());
 T(p,L("Время кадра","Frame time")+"  ·  "+(data[2]=="1"?L("выборка","sample"):L("пик","peak"))+" "+max.ToString("0.#")+L(" мс"," ms"),13,muted,false,4);
 var c=new Canvas{Width=360,Height=54};var line=new Polyline{Stroke=B(mint),StrokeThickness=1.8};var fill=new Polygon{Fill=B(mint),Opacity=.12};fill.Points.Add(new Point(0,54));
 for(int j=0;j<values.Length;j++){var pt=new Point(j*360.0/(values.Length-1),53-51*values[j]/max);line.Points.Add(pt);fill.Points.Add(pt);}
 fill.Points.Add(new Point(360,54));c.Children.Add(fill);c.Children.Add(line);p.Children.Add(new Viewbox{Child=c,Height=54,Stretch=Stretch.Fill});}
 else T(p,L("В старом замере нет данных по отдельным кадрам.","Frame data unavailable for older tests."),14,muted);
 T(p,prev==0?L("Первый замер в этой игре","First test for this game"):L("К прошлому замеру этой игры","Previous test in this game"),13,muted).Margin=new Thickness(0,10,0,2);
 if(prev>0)T(p,"FPS  "+(fps-prev).ToString("+0.#;-0.#;0")+"      1% Low  "+(low-prevLow).ToString("+0.#;-0.#;0"),15,white,true);
 }
 void CapturePanel(){
 var layout=new Grid();body.Children.Add(layout);layout.ColumnDefinitions.Add(new ColumnDefinition());layout.ColumnDefinitions.Add(new ColumnDefinition());layout.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});layout.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
 var left815=new StackPanel();var right815=new StackPanel();layout.Children.Add(left815);layout.Children.Add(right815);
 Action fit=()=>{bool wide=layout.ActualWidth>=790;layout.ColumnDefinitions[1].Width=new GridLength(wide?1:0,GridUnitType.Star);System.Windows.Controls.Grid.SetColumn(right815,wide?1:0);System.Windows.Controls.Grid.SetRow(right815,wide?0:1);right815.Margin=new Thickness(wide?14:0,0,0,0);};layout.SizeChanged+=delegate{fit();};fit();
 summary815=Box(right815,20);Last815(summary815,preview?new string[0]:e.Read("benchmarks.log"));
 var x=Box(left815,22);var options=new StackPanel();x.Children.Add(options);
 var mode=Row(options);Btn(mode,L("По таймеру","Timed"),()=>{manual813=false;SaveCapture();Go(5);},!manual813);Btn(mode,L("До остановки","Until stopped"),()=>{manual813=true;SaveCapture();Go(5);},manual813);
 if(manual813)T(options,bound?L("Нажмите ","Press ")+Combo()+L(" для старта и ещё раз для сохранения замера."," to start and again to save."):L("Назначьте клавишу или используйте кнопку ниже.","Set a shortcut or use the button below."),15,muted).Margin=new Thickness(0,14,0,0);
  var row=Row(options);row.Visibility=manual813?Visibility.Collapsed:Visibility.Visible;row.Margin=new Thickness(0,14,0,0);var title=T(row,L("Длительность","Duration"),16,white,true);title.VerticalAlignment=VerticalAlignment.Center;
 var field=new TextBox{Text=Time812(seconds),Width=115,FontSize=21,Padding=new Thickness(9,6,9,6),Margin=new Thickness(18,0,14,0),Foreground=B(white),CaretBrush=B(white),Background=B("#21293B"),BorderBrush=B(accent),TextAlignment=TextAlignment.Center,MaxLength=7};row.Children.Add(field);
 var hint=T(row,"",14,muted);hint.VerticalAlignment=VerticalAlignment.Center;
 var more=new StackPanel();var extra=new Expander{Header=L("Отсчёт перед стартом","Countdown"),Content=more,Foreground=B(muted),Margin=new Thickness(0,16,0,16)};options.Children.Add(extra);
 var choices=Row(more);choices.Margin=new Thickness(0,10,0,0);
 Action render=null;render=()=>{choices.Children.Clear();foreach(int n in new[]{0,3,5,10})Btn(choices,n+L(" с"," s"),()=>{delay=n;SaveCapture();render();},delay==n);extra.Header=L("Отсчёт    ·    ","Countdown    ·    ")+(delay==0?L("Без задержки","None"):delay+L(" с"," s"));};render();
 var actions=Row(x);var start=Btn(actions,L("Начать замер","Start test"),BeginCapture,true);
 var shortcut=Btn(actions,Combo(),()=>Go(31));shortcut.ToolTip=L("Изменить горячие клавиши","Change shortcuts");
 clockText=T(x,"",15,mint,true);
 Action update=()=>{bool busy=arming||e.measuring;options.IsEnabled=!busy;shortcut.IsEnabled=!busy;
 bool canStop=e.measuring&&running813&&e.phase==0&&!stopping813;start.IsEnabled=canStop||(!e.measuring&&(manual813||arming||Duration812(field.Text)>0));start.Content=canStop?L("Завершить и сохранить","Stop and save"):arming?L("Отменить отсчёт","Cancel"):e.measuring?L("Идёт запись","Recording"):L("Начать замер","Start test");};
 Action validate=()=>{int n=Duration812(field.Text);hint.Text=n==0?L("От 1 секунды до 60:00","1 second to 60:00"):L("мин:сек или секунды","mm:ss or seconds");hint.Foreground=B(n==0?"#FFBC69":muted);update();};
 durationField812=field;field.TextChanged+=delegate{validate();};field.LostKeyboardFocus+=delegate{if(Duration812(field.Text)>0){Commit812();field.Text=Time812(seconds);}};
 field.KeyDown+=(s,a)=>{if(a.Key==System.Windows.Input.Key.Enter){a.Handled=true;if(Duration812(field.Text)>0)start.Focus();}};
 validate();updates.Add(update);
 if(arming||e.measuring)clockText.Text=hudLabel.Text;else if(!bound&&key!=0)clockText.Text=L("Сочетание занято","Shortcut unavailable");
 }































 
public void ConfirmMemory(string title,string text,string yes,Action accept){
 var section=Box(body);T(section,title,20,white,true,10);T(section,text,15,muted,false,16);
 var line=Row(section);var border=(Border)section.Parent;
 var locked=body.Children.Cast<UIElement>().Where(x=>x!=border&&!(x is DockPanel)).ToArray();
 foreach(var x in locked)x.IsEnabled=false;
 Action dismiss=()=>{foreach(var x in locked)x.IsEnabled=true;body.Children.Remove(border);scroll.ScrollToTop();};
 Btn(line,L("Отмена","Cancel"),dismiss);Btn(line,yes,()=>{dismiss();accept();},true);
 scroll.UpdateLayout();scroll.ScrollToBottom();
 }
 void Memory55(int level){
 e.Route(2);if(level>0&&!e.samplingRam)e.SelectRam(level);
 var top=Box(body,19);var head=new DockPanel();top.Children.Add(head);
 var pct=T(head,"",29,mint,true);DockPanel.SetDock(pct,System.Windows.Controls.Dock.Right);
 var free=T(head,"",26,white,true,6);var line=T(top,"",14,muted);
 var c=new Canvas{Height=57,ClipToBounds=true,Margin=new Thickness(0,8,0,6)};top.Children.Add(c);
 var fill=new Polygon{Fill=new LinearGradientBrush(B("#6657E4BB").Color,B("#0057E4BB").Color,90)};
 var path=new Polyline{Stroke=B(mint),StrokeThickness=2};c.Children.Add(fill);c.Children.Add(path);
 var hint=T(top,"",14,muted);
 var modes=Row(body);modes.Margin=new Thickness(0,0,0,14);
 var list=Box(body,18);var desc=T(list,"",15,white,true,10);
 var rows=new StackPanel();list.Children.Add(new ScrollViewer{Content=rows,MaxHeight=145,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
 var warning=T(list,"",14,muted);warning.Margin=new Thickness(0,10,0,0);
 var report=T(body,"",14,mint,true,13);
 var actions=Row(body);
 Button run=Btn(actions,L("Освободить память","Free memory"),()=>{
 e.RefreshRamButton();if(!e.trimNow.Enabled)return;
 if(e.ramLevel>0){e.RequestSystem(e.ramLevel);return;}
 var selected=new HashSet<string>(e.ramList.Controls.OfType<F.CheckBox>().Where(q=>q.Checked).Select(q=>(string)q.Tag),cmp);
 if(selected.Count>0)e.Trim(selected);},true,212);
 var refresh=Btn(actions,L("Обновить","Refresh"),()=>{if(!e.samplingRam)e.SelectRam(e.ramLevel);});
 var details=Box(body);((Border)details.Parent).Margin=new Thickness(0,14,0,0);var note=T(details,"",14,muted);
 ((Border)details.Parent).Visibility=Visibility.Collapsed;
 Btn(actions,L("Отчёт","Report"),()=>{var b=(Border)details.Parent;note.Text=e.lastSystemDetails!=""?e.lastSystemDetails:e.ramMessage!=""?e.ramMessage:"Пока нет результатов очистки.";b.Visibility=b.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;});
 Btn(actions,L("Журнал","Log"),()=>Embed(7));
 for(int i=0;i<3;i++){int j=i;Btn(modes,e.ramLabels[j],()=>{if(!e.samplingRam)e.SelectRam(j);},false,205);}
 F.Control prev=null;int last=-1;
 Action draw=()=>{
 if(e.pageId!=2||e.ramList.IsDisposed)return;
 e.RefreshRamButton();free.Text=e.ramNumber.Text;pct.Text=val[2];line.Text=e.ramLine.Text+"    ·    Загрузка за минуту";hint.Text=e.ramHint.Text;
 var a=data[2].Reverse<double>().Take(24).Reverse().ToArray();var pts=new PointCollection();
 for(int i=0;i<a.Length;i++)pts.Add(new Point(c.ActualWidth*i/Math.Max(1,a.Length-1),2+(100-a[i])*.53));
 path.Points=pts;if(pts.Count>1){var poly=pts.Clone();poly.Add(new Point(c.ActualWidth,57));poly.Add(new Point(0,57));fill.Points=poly;}
 int n=e.ramLevel;for(int i=0;i<3;i++){var b=(Button)modes.Children[i];b.Background=B(i==n?accent:"#262D3E");b.IsEnabled=!e.samplingRam;}
 desc.Text=e.ramDescription.Text;warning.Text=e.ramWarning.Text;warning.Foreground=B(n==0?muted:"#FFC17F");
 report.Text=e.ramReport.Text;run.Content=e.trimNow.Text;run.IsEnabled=e.trimNow.Enabled;refresh.IsEnabled=!e.samplingRam;
 var children=e.ramList.Controls.Cast<F.Control>().ToArray();var first=children.FirstOrDefault();
 if(prev==first&&last==n)return;prev=first;last=n;rows.Children.Clear();
 if(n>0){T(rows,"Очистка памяти процессов, системного кэша и кэша реестра, запись буферов диска, освобождение резерва низкого приоритета и объединение одинаковых страниц.",14,muted,false,8);
 T(rows,n==2?"Дополнительно Windows запишет изменённые страницы на диск и очистит весь резерв.":"Основной резерв и изменённые страницы сохранятся.",14,n==2?"#FFBB71":mint);return;}
 if(!children.OfType<F.CheckBox>().Any())T(rows,"Нет неактивных приложений для очистки.",14,muted);
 foreach(var q in children.OfType<F.CheckBox>()){
 var row=new DockPanel{Margin=new Thickness(0,4,12,5)};rows.Children.Add(row);
 var labels=children.OfType<F.Label>().Where(l=>Math.Abs(l.Top-q.Top)<15).OrderBy(l=>l.Left).Select(l=>l.Text);
 var usage=T(row,string.Join("     ",labels),14,mint,true);DockPanel.SetDock(usage,System.Windows.Controls.Dock.Right);
 var check=new CheckBox{Content=q.Text.Trim(),IsChecked=q.Checked,Foreground=B(white),FontSize=15,VerticalContentAlignment=VerticalAlignment.Center,Cursor=System.Windows.Input.Cursors.Hand};
 check.Click+=delegate{if(!q.IsDisposed){q.Checked=check.IsChecked==true;e.RefreshRamButton();run.IsEnabled=e.trimNow.Enabled;report.Text=e.ramReport.Text;}};row.Children.Add(check);}
 };updates.Add(draw);c.SizeChanged+=delegate{draw();};draw();
 }
 void MatchTheme(){
 e.ink=System.Drawing.ColorTranslator.FromHtml(black81?"#000000":ink);e.surface=System.Drawing.ColorTranslator.FromHtml(black81?"#101010":card);e.muted=System.Drawing.ColorTranslator.FromHtml(muted);
 e.accent=e.mint=System.Drawing.ColorTranslator.FromHtml(mint);
 e.BackColor=e.sheet.BackColor=e.desk.BackColor=e.ink;
 }
 static DateTime Stamp(string s,bool sessions){
 DateTime t;var inv=System.Globalization.CultureInfo.InvariantCulture;
 string fmt=sessions?"dd.MM.yyyy  HH:mm":"dd.MM.yyyy HH:mm:ss";
 if(s.Length>=fmt.Length&&DateTime.TryParseExact(s.Substring(0,fmt.Length),fmt,inv,0,out t))return t;
 return DateTime.MinValue;}
 static void ReplaceLog(string file,string[] before,string[] after){
 if(!File.ReadAllLines(file).SequenceEqual(before))throw new IOException("История изменилась. Открой раздел заново.");
 var tmp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
 try{File.WriteAllLines(tmp,after);File.Replace(tmp,file,file+".previous",true);}finally{if(File.Exists(tmp))File.Delete(tmp);}}
 void Clean57(bool sessions,string result=""){
 page=57;body.Children.Clear();updates.Clear();clockText=null;info=null;scroll.ScrollToTop();
 var file=preview?"test57.log":e.Data(sessions?"sessions5.txt":"benchmarks.log");
 var lines=File.Exists(file)?File.ReadAllLines(file):new string[0];
 var top=Row(body);top.Margin=new Thickness(0,0,0,14);Btn(top,L("‹   Замер FPS","‹   FPS test"),()=>Go(5));T(top,L("Очистка истории","Clear history"),25,white,true);
 var p=Box(body);var tabs=Row(p);
 Btn(tabs,L("Замеры FPS","FPS tests"),()=>Clean57(false),!sessions);Btn(tabs,L("Отчёты об играх","Sessions"),()=>Clean57(true),sessions);
 T(p,sessions?"Сохранятся замеры FPS и общее время в играх.":"Сохранятся отчёты об играх, настройки и время в играх.",14,muted).Margin=new Thickness(0,12,0,14);
 var list=new StackPanel();var checks=new Dictionary<int,CheckBox>();var dates=new Dictionary<int,DateTime>();
 var count=T(p,"",15,mint,true,12);var options=new WrapPanel();p.Children.Add(options);
 var panel=Box(body,14);panel.Children.Add(new ScrollViewer{Content=list,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxHeight=256});
 var action=Box(body);var msg=T(action,result,14,mint,true,10);var actions=Row(action);
 Func<int[]> chosen=()=>checks.Where(z=>z.Value.IsChecked==true).Select(z=>z.Key).ToArray();
 Action refresh=null;bool batch=false;
 Action<int> select=days=>{batch=true;foreach(var pair in checks){var date=dates[pair.Key];pair.Value.IsChecked=days==0||days>0&&date!=DateTime.MinValue&&date<DateTime.Now.AddDays(-days);}batch=false;refresh();};
 foreach(int n in new[]{7,30,90})Btn(options,L("Старше ","Older than ")+n+L(" дн."," days"),()=>select(n));Btn(options,L("Все","All"),()=>select(0));Btn(options,L("Снять выбор","Clear selection"),()=>select(-1));
 for(int i=lines.Length-1;i>=0;i--){
 string line=lines[i];if(sessions?(!line.Contains("|")||Stamp(line,true)==DateTime.MinValue):(i+1>=lines.Length||!lines[i+1].StartsWith("FPS ")||!line.Contains("  •  ")))continue;
 dates[i]=Stamp(line,sessions);
 var cb=new CheckBox{Foreground=B(white),VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(5,6,0,10),Cursor=System.Windows.Input.Cursors.Hand};
 var label=new StackPanel{MaxWidth=625,Margin=new Thickness(10,0,0,0)};
 T(label,sessions?line.Split('|')[0]:line,14,white,true,4);T(label,sessions?line.Split('|').Last():lines[i+1],13,muted);
 cb.Content=label;checks[i]=cb;list.Children.Add(cb);cb.Checked+=delegate{if(!batch)refresh();};cb.Unchecked+=delegate{if(!batch)refresh();};}
 if(checks.Count==0)T(list,L("Записей пока нет.","No records yet."),15,muted);
 if(dates.Values.Contains(DateTime.MinValue))T(p,"В старых замерах нет года. Выбери их вручную или кнопкой «Все».",13,"#FFBF78").Margin=new Thickness(0,10,0,0);
 bool confirm=false;Button restore=null;
 var remove=Btn(actions,L("Удалить выбранные","Delete selected"),()=>{
 var ids=chosen();if(ids.Length==0)return;
 if(e.measuring||arming){msg.Text="Дождись завершения замера.";return;}
 if(!confirm){confirm=true;refresh();return;}
 var skip=new HashSet<int>(ids);if(!sessions)foreach(int id in ids){skip.Add(id+1);int end=id+2;if(end<lines.Length&&lines[end].StartsWith("@815 "))skip.Add(end++);if(end<lines.Length&&lines[end]=="")skip.Add(end);}
 if(!sessions)latest=new double[0];ReplaceLog(file,lines,lines.Where((z,i)=>!skip.Contains(i)).ToArray());Clean57(sessions,"Удалено записей: "+ids.Length+". Последнюю очистку можно отменить.");});
 var cancel=Btn(actions,L("Отмена","Cancel"),()=>{confirm=false;refresh();});
 refresh=()=>{var total=chosen().Length;count.Text="Выбрано "+total+" из "+checks.Count;remove.IsEnabled=total>0;remove.Background=B("#B83654");remove.Content=confirm?L("Подтвердить удаление","Confirm deletion"):L("Удалить выбранные","Delete selected");panel.IsEnabled=p.IsEnabled=!confirm;if(restore!=null)restore.IsEnabled=!confirm;cancel.Visibility=confirm?Visibility.Visible:Visibility.Collapsed;msg.Visibility=confirm||result!=""?Visibility.Visible:Visibility.Collapsed;msg.Text=confirm?"Удалить выбранные записи ("+total+")?":result;};refresh();
 if(preview&&result==""&&checks.Count>0)checks.Last().Value.IsChecked=true;
 if(File.Exists(file+".previous")&&File.Exists(file)){
 var backup=File.ReadAllLines(file+".previous");
 int index=0;foreach(string oldLine in backup)if(index<lines.Length&&lines[index]==oldLine)index++;
 if(index==lines.Length&&backup.Length>lines.Length){
 restore=Btn(actions,L("Отменить очистку","Undo"),()=>{if(!confirm&&!arming&&!e.measuring){ReplaceLog(file,lines,backup);Clean57(sessions,"История восстановлена.");}});
 restore.ToolTip="Доступно до появления новых записей в этом списке.";}}
 }
 void HistoryView(){
 CapturePanel();var x=Box(body);var history=new Expander{Header=L("Результаты и история","Results and history"),Foreground=B(white),FontSize=16};x.Children.Add(history);var links=new StackPanel{Margin=new Thickness(0,14,0,0)};history.Content=links;var r=Row(links);Btn(r,L("График и сравнение","Compare results"),()=>Go(9),true);Btn(r,L("Очистить историю","Clear history"),()=>Clean57(false));Btn(r,L("Журнал действий","Activity log"),()=>Embed(7));
 }
 void Settings(){Appearance62();Look6();
 var x=Box(body);T(x,L("Цвет интерфейса","Accent color"),20,white,true,14);var r=Row(x);
 for(int i=0;i<5;i++){int j=i;Btn(r,(accent==colors[i]?"✓  ":"")+themes[i],()=>{accent=colors[j];File.WriteAllText(e.Data("style5.txt"),themes[j]);custom="";Store6();}).Background=B(colors[i]);}


 Btn(body,L("Выйти из FrameShift","Exit FrameShift"),()=>{e.quit=true;Close();});}
 static System.Net.IPAddress Gateway(){
 foreach(var nic in NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up).OrderByDescending(n=>n.NetworkInterfaceType==NetworkInterfaceType.Wireless80211||n.NetworkInterfaceType==NetworkInterfaceType.Ethernet))
 try{foreach(var g in nic.GetIPProperties().GatewayAddresses){var a=g.Address;if(a.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork&&!a.Equals(System.Net.IPAddress.Any)&&!System.Net.IPAddress.IsLoopback(a))return a;}}catch{}
 return null;}
 void Net(){
 var x=Box(body);T(x,L("Соединение с роутером","Local router"),21,white,true,9);T(x,L("10 запросов до локального шлюза. Задержка до игрового сервера может отличаться. Некоторые роутеры не отвечают на ping.","Sends ten pings to the local gateway. This is not game server latency. Some routers block ping."),15,muted,false,18);
 var output=network=T(x,L("Готово к проверке","Ready"),18,mint,true,15);Button test=null;test=Btn(x,L("Проверить сеть","Check network"),async ()=>{
 test.IsEnabled=false;output.Text=L("Проверка…","Checking…");try{
 var ip=Gateway();if(ip==null){output.Text="Нет активного IPv4-шлюза. Проверь подключение.";return;}
 var a=new List<long>();using(var ping=new Ping())for(int i=1;i<=10;i++){var reply=await ping.SendPingAsync(ip,900);if(reply.Status==IPStatus.Success)a.Add(reply.RoundtripTime);output.Text=ip+"   ·   "+i+" / 10";await System.Threading.Tasks.Task.Delay(300);}
 if(a.Count>1){double jitter=a.Zip(a.Skip(1),(x1,x2)=>Math.Abs(x1-x2)).Average();T(x,L("Средняя разница соседних ответов: ","Mean difference between replies: ")+jitter.ToString("F1")+" ms",14,mint);Chart6(x,a.Select(q=>(double)q).ToArray(),"ms",accent);}output.Text=a.Count==0?L("Нет ответов","No replies"):ip+"    ·    В среднем "+a.Average().ToString("F1")+" мс    ·    Пик "+a.Max()+" мс    ·    Без ответа "+(10-a.Count)*10+" %";
 }catch(Exception ex){output.Text="Проверка прервана. "+ex.GetBaseException().Message;}finally{test.IsEnabled=true;}},true);}
 async void Preview(){
 e.Preferences();UpdateLayout();if(!host.IsVisible||e.layers.Count!=1)throw new Exception("Profile");e.Pop();await System.Threading.Tasks.Task.Delay(100);
 try{using(var q=new System.Management.ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))detail[1]=q.Get().Cast<System.Management.ManagementObject>().Select(z=>z["Name"].ToString()).OrderByDescending(z=>z.Contains("NVIDIA")).FirstOrDefault();}catch{}
 for(int l=0;l<10;l++){
 int t;double[] m=new double[2];int cpu=Stats(m);int gpu=Gpu(out t);Tick(cpu,gpu,t,m);await System.Threading.Tasks.Task.Delay(180);}
 max56.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await System.Threading.Tasks.Task.Delay(250);if(WindowState!=WindowState.Maximized)throw new Exception("max");max56.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await System.Threading.Tasks.Task.Delay(250);if(WindowState!=WindowState.Normal)throw new Exception("restore");tier=2;english=false;
#if PREVIEW
 Test63();Test70();
#endif
 #if PREVIEW
 Mock80();
 #endif
 foreach(int i in new[]{27,28,29,30,114,127,128}){if(i==114){light=true;Paint62();}if(i>=100){english=true;tier=0;}Go(i%100);UpdateLayout();await System.Threading.Tasks.Task.Delay(i%100==22?1300:i==15?1700:100);var bmp=new RenderTargetBitmap((int)frame56.ActualWidth,(int)frame56.ActualHeight,96,96,PixelFormats.Pbgra32);bmp.Render(frame56);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));using(var fs=File.Create("view"+i+".png"))png.Save(fs);}

 Go(18);var test=Process.GetCurrentProcess();e.games[0]=test;pid=test.Id;title="Synthetic";e.conflict=false;
 StartPair();if(e.phase!=1)throw new Exception("phase A");
 PairResult(pid,Enumerable.Repeat(10.0,100).ToArray(),100);if(e.phase!=2)throw new Exception("phase B");
 PairResult(pid,Enumerable.Repeat(8.0,100).ToArray(),100);if(e.phase!=0||!feedback62.Contains("125"))throw new Exception("compare");
 StartPair();StopPair("cancelled");if(e.phase!=0||arming)throw new Exception("cancel");
#if PREVIEW
 Test71();Test72();Test80();
#endif
 e.games[0]=null;pid=0;
 File.WriteAllText("pair-test.txt","A/B + cancel OK");pulse.Stop();if(hud!=null)hud.Close();Close();}
 }
}





