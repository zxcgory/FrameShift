using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Input;
partial class GamePanel {
 [DllImport("GameMetrics.dll")]static extern void ResetBench();
 [DllImport("GameMetrics.dll")]static extern void StopBench();
 volatile bool cancelled81;
 partial class Shell{
 int[] keys81={118,120,117,116,115},mods81={6,6,6,6,6},ids81=new int[5];
 int size81=100,color81,listen81=-1;bool small81;
 string[] colors81={"#57E4BB","#FFFFFF","#77BFFF","#FFC36B","#C6A7FF"};
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
 [DllImport("user32.dll")]static extern IntPtr GetWindow(IntPtr window,uint command);
 [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr window,out Rect813 bounds);
 [StructLayout(LayoutKind.Sequential)]struct Rect813{public int left,top,right,bottom;}
 void Place81(Window w,int corner){
 var target=GetForegroundWindow();int id;GetWindowThreadProcessId(target,out id);
 if(pid!=0&&id!=pid)try{target=e.games.First(g=>g!=null&&g.Id==pid).MainWindowHandle;}catch{}
 var area=System.Windows.Forms.Screen.FromHandle(target).Bounds;
 var handle=new WindowInteropHelper(w).Handle;
 var source=HwndSource.FromHwnd(handle);if(source==null)return;
 var scale=source.CompositionTarget.TransformToDevice;
 int x=corner%2==0?area.Left+16:area.Right-16-(int)(w.ActualWidth*scale.M11);
 int y=corner<2?area.Top+16:area.Bottom-16-(int)(w.ActualHeight*scale.M22);
 if(corner==0&&w==floating&&hud!=null&&hud.IsVisible)y+=(int)(hud.ActualHeight*scale.M22)+8;
 // Reassert the topmost band only when a fullscreen game has moved above this panel.
 Rect813 rect;
 if(id==pid&&pid!=0&&GetWindowRect(target,out rect)&&rect.left<=area.Left&&rect.top<=area.Top&&rect.right>=area.Right&&rect.bottom>=area.Bottom){
 int remaining=128;for(IntPtr above=GetWindow(handle,3);above!=IntPtr.Zero&&remaining-->0;above=GetWindow(above,3)){
 if(above==target){SetWindowPos(handle,new IntPtr(-2),0,0,0,0,0x213);break;}}}
 SetWindowPos(handle,new IntPtr(-1),x,y,0,0,0x211);}
 bool Assign81(int i,int k,int m){
 if(i==5){if(!SetKey(k,m))return false;SaveCapture();return true;}
 if(ids81[i]!=0&&keys81[i]==k&&mods81[i]==m)return true;
 int next=ids81[i]==700+i?710+i:700+i;
 if(k!=0&&!RegisterHotKey(hwnd,next,(uint)(m|0x4000),(uint)k))return false;
 if(ids81[i]!=0)UnregisterHotKey(hwnd,ids81[i]);
 ids81[i]=k==0?0:next;keys81[i]=k;mods81[i]=m;return true;}
 void Save81(){if(!preview)e.Write80("controls81.ini",keys81.Concat(mods81).Concat(new[]{size81,color81,small81?1:0}).Select(x=>x.ToString()).ToArray());}
 void Init81(){
 var values=e.Read("controls81.ini");if(values.Length==13)try{
 var a=values.Select(int.Parse).ToArray();
 if(a.Take(5).All(x=>x>=0&&x<255)&&a.Skip(5).Take(5).All(x=>x>=0&&x<=15)&&a[10]>=80&&a[10]<=150&&a[11]>=0&&a[11]<5){
 keys81=a.Take(5).ToArray();mods81=a.Skip(5).Take(5).ToArray();size81=a[10];color81=a[11];small81=a[12]==1;}}catch{}
 for(int i=0;i<5;i++)Assign81(i,keys81[i],mods81[i]);}
 void Keys81(){
 var p=Box(body);T(p,L("Выберите сочетание и нажмите новые клавиши. Esc отменяет ввод.","Select a shortcut and press new keys. Esc cancels."),14,muted,false,12);
 var msg=T(p,"",14,mint,true,8);
 foreach(int i in new[]{0,5,1,2,3,4}){
 int k=i==5?key:keys81[i],m=i==5?mods:mods81[i];
 var group=new StackPanel{Margin=new Thickness(0,0,0,8)};p.Children.Add(group);var row=Row(group);
 T(group,(english?new[]{"Overlay","Session recording","Compact overlay","FrameShift window","Cancel benchmark","FPS benchmark"}:new[]{"Показать / скрыть оверлей","Запись сессии","Компактный оверлей","Окно FrameShift","Отменить тест FPS или A/B","Замер FPS"})[i],14,white,true,6);
 string text=i==5?Combo():k==0?L("Выкл.","Off"):((m&2)>0?"Ctrl + ":"")+((m&1)>0?"Alt + ":"")+((m&4)>0?"Shift + ":"")+((m&8)>0?"Win + ":"")+KeyInterop.KeyFromVirtualKey(k);
 Action<int,int> set=(vk,mask)=>{if(!Assign81(i,vk,mask)){msg.Text=L("Сочетание занято. Попробуйте другое.","Shortcut in use. Try another.");return;}Save81();Go(31);};
 Button b=null;b=Btn(row,text,()=>{listen81=i;b.Content="…";b.Focus();},true,195);
 b.LostKeyboardFocus+=delegate{if(listen81==i){listen81=-1;b.Content=text;}};
 b.PreviewKeyDown+=(s,a)=>{if(listen81!=i)return;a.Handled=true;
 int v=KeyInterop.VirtualKeyFromKey(a.Key==Key.System?a.SystemKey:a.Key);
 if(v==27){listen81=-1;b.Content=text;return;}
 if(v<1||v>=160&&v<=165||v>=16&&v<=18||v==91||v==92||a.IsRepeat)return;
 int mask=(int)Keyboard.Modifiers;if(mask==0&&(v<112||v>135)){msg.Text=L("Добавьте Ctrl, Shift или Alt","Add Ctrl, Shift or Alt");return;}set(v,mask);};
 Btn(row,L("Сброс","Reset"),()=>set(new[]{118,120,117,116,115,119}[i],6));Btn(row,L("Выкл.","Off"),()=>set(0,0));
 if(k!=0&&(i==5?!bound:ids81[i]==0))T(p,L("Комбинация занята","Shortcut unavailable"),13,"#FFBC69");}
 Btn(p,Title61(4),()=>Go(4));}
 void Action81(int i){
 if(i==3){if(IsVisible&&WindowState!=WindowState.Minimized){e.tray.Visible=true;Hide();}else{Reveal();if(!e.automatic)e.tray.Visible=false;}return;}
 if(i==4){if(e.measuring){e.cancelled81=true;StopBench();}if(e.phase>0)StopPair(L("Тест отменён","Cancelled"));else if(arming||e.measuring)Finish(L("Тест отменён","Cancelled"));return;}
 string note;
 if(i==0){overlay=!overlay;liveFailed=false;Store6();if(!overlay&&floating!=null&&!desktop)floating.Hide();note=overlay?L("Оверлей включён","Overlay on"):L("Оверлей выключен","Overlay off");}
 else if(i==1){if(recording)Complete80();currentLog="";traceIssue="";recording=!recording;liveFailed=false;if(!preview)e.Write80("trace62.ini",new[]{recording?"1":"0"});note=recording?L("Запись включена","Recording enabled"):L("Запись выключена","Recording off");}
 else{small81=!small81;Save81();note=small81?L("Компактный вид","Compact"):L("Полный вид","Full");}
 if(!arming&&!e.measuring&&e.phase==0)Finish(note);
 if(page==4||page==19||page==28)Go(page);}
 void Style81(){
 var p=Box(body,18);WrapPanel r;
 r=Row(p);T(r,L("Размер","Scale"),14,muted,true).Width=92;foreach(int z in new[]{80,100,125,150})Btn(r,z+"%",()=>{size81=z;Save81();Go(4);},size81==z);
 var line=Row(p);line.Margin=new Thickness(0,12,0,0);T(line,L("Цвет","Color"),14,muted,true).Width=92;for(int j=0;j<5;j++){int k=j;var c=Btn(line,color81==k?"✓":"●",()=>{color81=k;Save81();Go(4);});c.FontSize=18;c.Padding=new Thickness(13,6,13,6);c.ToolTip=colors81[k];c.Foreground=new SolidColorBrush((Color)ColorConverter.ConvertFromString(colors81[k]));}}
 }}
