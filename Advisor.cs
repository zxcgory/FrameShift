using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Controls;
using System.Globalization;
partial class GamePanel {partial class Shell {
 [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="EnumDisplaySettingsW",ExactSpelling=true)]
 static extern bool Mode70(string device,int index,IntPtr mode);
 static int[] Display70(){
 var ptr=Marshal.AllocHGlobal(220);
 try{
 var result=new int[2];int w=0,h=0,b=0;
 for(int i=-1;i<4096;i++){
 Marshal.Copy(new byte[220],0,ptr,220);Marshal.WriteInt16(ptr,68,220);
 if(!Mode70(null,i,ptr))break;
 int x=Marshal.ReadInt32(ptr,172),y=Marshal.ReadInt32(ptr,176),bits=Marshal.ReadInt32(ptr,168),hz=Marshal.ReadInt32(ptr,184);
 if(i==-1){w=x;h=y;b=bits;result[0]=hz;}
 if(w==x&&h==y&&b==bits&&(Marshal.ReadInt32(ptr,180)&2)==0)result[1]=Math.Max(hz,result[1]);
 }return result;
 }finally{Marshal.FreeHGlobal(ptr);}}
 void Guide70(){
 var panel=Box(body,16);T(panel,L("Как найти причину рывков","Investigate stutters"),19,white,true,6);
 T(panel,L("1. Включите запись и повторите проблемную сцену в игре.\n2. Откройте отчёт. Найдите кадры дольше 50 мс и проверьте нагрузку в тот же момент.\n3. Если заметна фоновая нагрузка, сравните приоритеты в тесте A/B.","1. Enable recording and replay the problem scene.\n2. Check frames over 50 ms against load in the same interval.\n3. If other apps are busy, compare priorities with the A/B test."),15,muted,false,12);
 var r=Row(panel);Btn(r,recording?L("Открыть отчёт","Open report"):L("К записи игры","Session recording"),()=>Go(19),true);Btn(r,L("Сравнить A/B","Compare A/B"),()=>Go(18));Btn(r,L("Проверить ПК","Check PC"),()=>Go(22));}
 async void Advice70(){
 var p=Box(body,16);T(p,L("Рекомендации","Recommendations"),19,white,true,8);
 var note=T(p,L("Проверяем основной экран…","Checking primary display…"),15,mint,true,8);
 try{
 var modes=await System.Threading.Tasks.Task.Run(()=>Display70());
 if(modes[0]<=1)throw new InvalidOperationException();
 note.Text=L("Основной экран    ","Primary display    ")+modes[0]+L(" Гц"," Hz");
 if(modes[1]>modes[0]){T(p,L("При текущем разрешении Windows также предлагает ","Windows also lists at this resolution: ")+modes[1]+L(" Гц. Проверьте доступные режимы экрана."," Hz. Check available display modes."),14,white,false,6);
 Link63(p,L("Частота экрана","Display refresh rate"),"ms-settings:display-advanced");}
 }catch{note.Text=L("Частота экрана недоступна","Refresh rate unavailable");}
 var names=new List<string>();
 foreach(var n in new[]{"RTSS","GameBar","NVIDIA Share","NVIDIA Overlay","GameOverlayUI","Overwolf","Discord","obs64"}){
 try{var list=Process.GetProcessesByName(n);if(list.Length>0)names.Add(n);foreach(var pr in list)pr.Dispose();}catch{}}
 if(names.Count>0){
 T(p,L("Программы с функцией записи или оверлея","Apps with recording or overlay support"),16,white,true,3);
 T(p,string.Join("   ·   ",names),14,mint,true,6);
 T(p,L("Найден запущенный процесс. Сам оверлей может быть выключен. Для сравнения отключайте по одному оверлею в настройках приложения.","Running processes do not confirm active overlays. Try disabling one overlay at a time in its app."),14,muted,false,10);}
 if(e.conflict)T(p,L("Обнаружен конфликт оптимизации. Проверьте активные профили.","Optimization conflict detected. Check active profiles."),15,white,true,8);
 if(Read63(1)==1)T(p,L("Включена фоновая запись. Если не сохраняете клипы, сравните FPS без записи.","Background capture is on. If you do not save clips, try a run without capture."),15,white,false,8);
 var r=Row(p);Btn(r,L("Проверить плавность","Check smoothness"),()=>Go(19),true);Btn(r,L("Сравнить режимы","Compare modes"),()=>Go(18));Btn(r,L("Повторить","Rescan"),()=>Go(22));}
 Dictionary<int,Tuple<long,long>> cpu70=new Dictionary<int,Tuple<long,long>>();
 long clock70;int game70;
 bool busy70,include70;
 string Other70(int pid){
 long now=Stopwatch.GetTimestamp();double ms=(now-clock70)*1000.0/Stopwatch.Frequency;
 var next=new Dictionary<int,Tuple<long,long>>();string top="";double max=0;
 foreach(var proc in Process.GetProcesses())using(proc)try{
 int id=proc.Id;if(id<=4||id==pid)continue;
 long start=proc.StartTime.Ticks,t=proc.TotalProcessorTime.Ticks;
 next[id]=Tuple.Create(start,t);Tuple<long,long> prev;
 if(game70!=pid||ms<500||ms>6000||!cpu70.TryGetValue(id,out prev)||prev.Item1!=start)continue;
 double percent=(t-prev.Item2)/100.0/ms/Environment.ProcessorCount;
 if(percent>max&&percent>=1&&percent<=100){
 string name=System.Text.RegularExpressions.Regex.Replace(proc.ProcessName,@"[^\p{L}\d._ -]","_");
 top="app "+name+" "+percent.ToString("F1",CultureInfo.InvariantCulture)+"%";max=percent;}
 }catch{}
 clock70=now;game70=pid;cpu70=next;return top;}
 static string Verdict70(double[] a,double[] b){
 if(a[0]<=0||a[1]<=0||a[2]<=0||b[0]<=0||b[1]<=0||b[2]<=0)return "?";
 if(b[1]<a[1]*0.95||b[3]>a[3]||b[2]>a[2]*1.05||b[0]<a[0]*0.95)return "A";
 if(b[1]>=a[1]*1.05&&b[0]>=a[0]*0.98&&b[2]<=a[2]&&b[3]<=a[3])return "B";
 return "?";}
 string Decision70(double[] a,double[] b){
 var pick=Verdict70(a,b);
 return pick=="B"?L("Кандидат B • 1% Low вырос минимум на 5%. Повторите тест в той же сцене до смены профиля.","Candidate B • 1% Low rose at least 5%. Repeat the scene before switching profiles."):
 pick=="A"?L("Оставьте A • один из показателей ухудшился. Повторите тест.","Keep A • a metric regressed. Repeat the test."):
 L("Явного победителя нет. Повторите тест в той же сцене.","No clear winner. Repeat the test in the same scene.");}
 void Detail70(Panel p,string[][] rows){
 var worst=rows.Where(x=>x.Length>=13).OrderByDescending(x=>Number6(x[11],@"([\d.]+)")).FirstOrDefault();
 if(worst==null)return;
 T(p,L("Самый долгий кадр   ","Longest frame   ")+worst[11]+" ms   ·   "+worst[1].Substring(11),17,mint,true,7);
 var events70=rows.Where(x=>x.Length>=13&&Number6(x[4],@"(\d+)")>0).OrderByDescending(x=>Number6(x[11],@"([\d.]+)")).Take(5).ToList();
 if(events70.Count==0){T(p,L("Кадров дольше 50 мс в доступных данных нет.","No frames over 50 ms in available samples."),14,white,false,10);return;}
 T(p,L("Пики и самый активный сторонний процесс за интервал","Peaks and busiest other process per interval"),15,white,true,6);
 foreach(var x in events70)T(p,x[1].Substring(11)+"    "+x[11]+" ms   ·   CPU "+x[5]+"   GPU "+x[6]+"    "+x[12],14,muted,false,4);
 T(p,L("Учитываются доступные процессы от 1% CPU. Совпадение по времени не доказывает причину фриза.","Accessible processes using at least 1% CPU. Timing does not establish cause."),14,muted,false,10);}
#if PREVIEW
 void Test70(){
 double[] a={200,100,10,1};
 if(Verdict70(a,new double[]{201,110,9,0})!="B"||Verdict70(a,a)!="?"||Verdict70(a,new double[]{210,90,11,2})!="A")throw new Exception("A/B");
 File.WriteAllText("advisor.txt",string.Join("/",Display70())+" A/B OK");}
#endif
}}

