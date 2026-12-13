using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
partial class GamePanel {
 partial class Shell {
 int ci71,step71,chosen71=-1,winner71=-1;
 long before71,expected71;Process game71;
 List<int> variants71=new List<int>();List<double[]> scores71=new List<double[]>();
 string label71(int i){return english?new[]{"Windows","Skip physical core 0","L3 A","L3 B","Skip CPU 0"}[i]:Options61()[i];}
 string stepName71(){return e.phase==3?"CPU "+(step71+1)+"/"+variants71.Count+"  "+label71(variants71[step71]):e.phase==1?"A":"B";}
 void CpuPanel71(){
 var p=Box(body,16);T(p,L("Автоподбор ядер","CPU affinity test"),19,white,true,6);
 T(p,L("Запустите одну игру и зациклите одинаковую сцену. Между прогонами 8 с. Без ядра 0 исключает и его потоки, без CPU 0 — только один поток. Тест временно меняет доступные игре ядра и отключает управление фоном. После теста вернётся исходный профиль.","Loop the same scene in one game. Each run has an 8 s countdown. Core 0 excludes sibling threads, CPU 0 excludes one logical processor. Testing temporarily changes game affinity and suspends background balancing. The previous profile resumes afterwards."),14,muted,false,8);
 T(p,string.Join("   /   ",Enumerable.Range(0,Options61().Length).Select(label71))+"    ·    "+seconds+L(" с на вариант"," s per run"),14,mint,true,8);
 var r=Row(p);var start=Btn(r,L("Подобрать ядра","Test CPU modes"),Start71,true);
 var stop=Btn(r,L("Остановить","Stop"),()=>StopPair(L("Подбор отменён","Test cancelled")));
 var save=Btn(r,L("Сохранить в профиль","Save to profile"),()=>{
 if(winner71<0||chosen71<0||e.measuring||e.phase!=0||e.conflict||e.games.Any(g=>g!=null&&g.Id!=testPid))return;
 Snapshot();e.choices[chosen71].SelectedIndex=winner71;winner71=-1;feedback62+=L("\nПрофиль обновлён.","\nProfile updated.");});
 var msg=T(p,"",14,white,true,4);
 updates.Add(()=>{start.IsEnabled=e.phase==0&&!arming&&!e.measuring&&pid!=0&&masks[1]!=0&&!traceBusy71;
 stop.Visibility=e.phase==3?Visibility.Visible:Visibility.Collapsed;
 save.Visibility=winner71>=0&&e.phase==0?Visibility.Visible:Visibility.Collapsed;
 save.IsEnabled=!e.measuring&&!arming&&!e.conflict&&(pid==0||pid==testPid);
 msg.Text=e.phase==3?stepName71()+"   "+(hudLabel==null?"":hudLabel.Text):masks[1]==0?L("Топология не поддерживается","Unsupported CPU topology"):pid==0?L("Ожидание игры","Waiting for a game"):"";});}
 void Start71(){
 if(e.phase!=0||e.measuring||arming||pid==0||traceBusy71)return;
 if(e.conflict||e.games.Count(g=>g!=null)!=1||e.workerBusy||e.samplingRam||e.layers.Count!=0){feedback62=L("Закройте другие игры и оптимизаторы.","Close other games and optimization tools.");return;}
 winner71=-1;ci71=Array.FindIndex(e.games,g=>g!=null&&g.Id==pid);if(ci71<0)return;
 try{
 game71=e.games[ci71];game71.Refresh();before71=expected71=game71.ProcessorAffinity.ToInt64();
 if((ci71==0&&!preview&&e.OldLauncher())||masks[1]==0||(e.last[ci71]!=0&&before71!=e.last[ci71])||(e.last[ci71]==0?before71:e.original[ci71])!=masks[0])throw new Exception(L("Есть внешние ограничения CPU. Подбор недоступен.","Existing CPU restrictions. Test unavailable."));
 variants71.Clear();scores71.Clear();step71=0;foreach(int i in Enumerable.Range(0,Options61().Length))if(masks[i]!=0&&!variants71.Any(j=>masks[j]==masks[i]))variants71.Add(i);
 if(variants71.Count<2)throw new Exception("CPU topology");
 testPid=pid;length=seconds;invalidRun=false;feedback62="";e.phase=3;left.IsEnabled=false;
 if(!preview)e.Balance(false);if(e.altered.Count>0)throw new Exception(L("Не удалось вернуть приоритеты","Priority reset failed"));
 Next71();
 }catch(Exception ex){if(e.phase==3)StopPair(ex.Message);else feedback62=ex.Message;}}
 bool Match71(){try{if(game71==null||game71.HasExited||e.games[ci71]!=game71)return false;game71.Refresh();return game71.ProcessorAffinity.ToInt64()==expected71;}catch{return false;}}
 void Next71(){
 if(!Match71())throw new Exception(L("Условия изменились","Conditions changed"));
 long mask=masks[variants71[step71]];if(mask!=expected71&&!preview&&!e.Track80(game71,e.last[ci71]!=0?e.original[ci71]:before71,mask,false))throw new IOException();if(mask!=expected71)game71.ProcessorAffinity=new IntPtr(mask);expected71=mask;
 if(!Match71())throw new Exception("CPU affinity");
 PairWait();}
 string Restore71(){
 try{if(game71.HasExited)return "";
 if(!Match71())return L("\nМаска изменилась извне. Проверьте профиль.","\nExternal change. Check affinity.");
 if(before71!=expected71)game71.ProcessorAffinity=new IntPtr(before71);
 expected71=before71;if(!Match71())throw new Exception();if(e.last[ci71]==0)e.Forget80(game71);else e.Track80(game71,e.original[ci71],before71,false);return "";}
 catch{return L("\nНе удалось подтвердить откат. Перезапустите игру.","\nCould not confirm reset. Restart your game.");}}
 static int Best71(List<double[]> scores){
 int best=0;for(int i=1;i<scores.Count;i++){
 var a=scores[0];var b=scores[i];
 if(b[1]>=a[1]*1.05&&b[0]>=a[0]*0.98&&b[2]<=a[2]&&b[3]<=a[3]&&b[1]>scores[best][1])best=i;}
 return best;}
 void Score71(double[] a,int n){
 if(!Match71()||n<100||a.Take(n).Any(x=>x<=0||double.IsNaN(x)||double.IsInfinity(x))){StopPair(L("Недостаточно данных или изменилась маска CPU","Insufficient data or CPU mask changed"));return;}
 scores71.Add(Calc(a,n));if(step71+1<variants71.Count){step71++;Next71();return;}
 int best=Best71(scores71);
 int previous=variants71.FindIndex(i=>masks[i]==before71);
 bool offer=best>0;
 if(best==0&&previous>0&&Best71(new List<double[]>{scores71[previous],scores71[0]})==1)offer=true;
 string result=title+"   ·   "+DateTime.Now.ToString("g")+"\n";
 for(int i=0;i<scores71.Count;i++){var s=scores71[i];result+=string.Format("{0}    {1:F1} FPS    1% Low {2:F1}    P99 {3:F2} ms    >50 ms  {4}\n",label71(variants71[i]),s[0],s[1],s[2],s[3]);}
 result+=!offer?L("Нет уверенного прироста относительно Windows. Профиль сохранён без изменений.","No clear improvement over Windows. Profile unchanged."):L("Кандидат • ","Candidate • ")+label71(variants71[best])+L(". Повторите в той же сцене.",". Repeat in the same scene.");
 StopPair(result);
 if(feedback62==result&&offer&&best!=previous){chosen71=ci71;winner71=variants71[best];}
 if(!preview)File.WriteAllText(e.Data("comparison62.txt"),feedback62);}

 bool traceBusy71;string report71="",state71="",session71="";
 void Drivers71(){
 if(!traceBusy71&&state71=="")try{
 var previous=Directory.GetFiles(Path.GetDirectoryName(e.config),"DPC-*.txt").Where(f=>Regex.IsMatch(Path.GetFileName(f),@"^DPC-[a-f0-9]{32}\.txt$")).OrderByDescending(f=>File.GetLastWriteTimeUtc(f)).FirstOrDefault();
 if(previous!=null){report71=previous;state71=L("Последний отчёт • ","Last report • ")+File.GetLastWriteTime(previous).ToString("g")+L("   •   пик и вызовы >128 мкс / всего","   •   peak and calls >128 µs / total");session71=Ranking71(File.ReadLines(previous).Take(100000).ToArray(),english);}
 }catch{}
 var p=Box(body,16);T(p,L("Драйверы • ETW","Drivers • ETW"),19,white,true,6);
 T(p,L("После подтверждения Windows воспроизведите рывок в течение 15 с. WPR записывает системные события, включая процессы и файлы. Обработка локальная. Запись может влиять на FPS. Отчёт показывает активность драйверов, совпадение не доказывает неисправность.","After UAC approval reproduce the issue for 15 s. WPR captures system events including process and file activity. Local processing may affect FPS. Driver activity alone does not establish fault."),14,muted,false,8);
 if(!File.Exists(Xperf71())){T(p,L("Установите Windows Performance Toolkit из Windows ADK для анализа ETW.","Install Windows Performance Toolkit from Windows ADK for ETW analysis."),14,white,true,6);Link63(p,L("Сайт Microsoft","Microsoft"),"https://learn.microsoft.com/windows-hardware/get-started/adk-install");return;}
 var r=Row(p);var b=Btn(r,L("Записать 15 с","Capture 15 s"),()=>Analyze71(null),true);
 var open=Btn(r,L("Открыть ETL","Open ETL"),()=>{var d=new Microsoft.Win32.OpenFileDialog{Filter="ETW (*.etl)|*.etl"};if(d.ShowDialog()==true)Analyze71(d.FileName);});
 var show=Btn(r,L("Полный отчёт","Full report"),()=>Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"notepad.exe"),"\""+report71+"\""){UseShellExecute=false}));
 var status=T(p,"",14,mint,true,6);var details=T(p,"",13,muted,false,4);
 updates.Add(()=>{open.IsEnabled=b.IsEnabled=!traceBusy71&&!e.measuring&&!arming&&e.phase==0;show.Visibility=File.Exists(report71)?Visibility.Visible:Visibility.Collapsed;status.Text=state71;details.Text=session71;});}
 static string Xperf71(){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),@"Windows Kits\10\Windows Performance Toolkit\xperf.exe");}
 class Driver71{public string name;public int peak;public long count,slow,tail;}
 static string Ranking71(string[] lines,bool en){
 var list=new List<Driver71>();string type="";Driver71 current=null;
 var head=new Regex(@"^Total\s*=\s*(\d+)\s+for module\s+(.+\.sys)$",RegexOptions.IgnoreCase);
 var bucket=new Regex(@"^Elapsed Time,\s*>\s*(\d+)\s+usecs AND <=\s*(\d+)\s+usecs,\s*(\d+)");
 foreach(var raw in lines){
 var line=raw.Trim();if(line=="DPC Info"||line=="Interrupt Info"){type=line=="DPC Info"?"DPC":"ISR";current=null;continue;}
 if(line.StartsWith("Total =")){current=null;var h=head.Match(line);long total;
 if(h.Success&&long.TryParse(h.Groups[1].Value,out total)){current=new Driver71{name=h.Groups[2].Value+"   "+type,count=total};list.Add(current);}continue;}
 if(current==null||!line.StartsWith("Elapsed"))continue;
 var m=bucket.Match(line);int lo,hi;long n;
 if(!m.Success||!int.TryParse(m.Groups[1].Value,out lo)||!int.TryParse(m.Groups[2].Value,out hi)||!long.TryParse(m.Groups[3].Value,out n)||n<=0)continue;
 if(lo>=128)current.slow+=n;
 if(hi>current.peak){current.peak=hi;current.tail=n;}
 }
 return string.Join("\n",list.Where(x=>x.peak>0).OrderByDescending(x=>x.peak).ThenByDescending(x=>x.slow).ThenByDescending(x=>x.tail).Take(6).Select(x=>x.name+"    "+(x.peak/2)+"–"+x.peak+(en?" µs":" мкс")+"    >128 "+(en?"µs":"мкс")+"   "+x.slow+" / "+x.count));}
 static string Modules71(string[] lines){
 var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var result=new List<string>();
 foreach(var line in lines){
 var match=Regex.Match(line,@"(?i)[\w.-]+\.sys\b");
 if(match.Success&&names.Add(match.Value)){result.Add(match.Value);if(result.Count==12)break;}}
 return string.Join("   ·   ",result);}
 async void Analyze71(string input){
 if(traceBusy71||e.phase!=0||e.measuring||arming)return;
 traceBusy71=true;session71="";report71="";bool own=input==null;var id=Guid.NewGuid().ToString("N");var etl=input??File71(id);
 string output=e.Data("DPC-"+id+".txt");
 try{
 if(own){
 state71=L("Подтвердите запрос Windows. Сбор 15 с и сохранение трассы…","Approve UAC. Capturing 15 s and saving trace…");Sync();
 int exit=await Task.Run(()=>{using(var proc=Process.Start(new ProcessStartInfo(System.Reflection.Assembly.GetExecutingAssembly().Location,"--capture71 "+id){UseShellExecute=true,Verb="runas",WorkingDirectory=Environment.SystemDirectory,WindowStyle=ProcessWindowStyle.Hidden})){proc.WaitForExit();return proc.ExitCode;}});
 if(exit!=0||!File.Exists(etl))throw new IOException(L("Не удалось записать ETW. Проверьте права, место на диске и активные сеансы WPR. Код ","ETW capture failed. Check permissions, storage and active WPR sessions. Code ")+exit);}
 state71=L("Анализ DPC и ISR…","Analyzing DPC and ISR…");Sync();
 string modules=await Task.Run(()=>{
 var start=new ProcessStartInfo(Xperf71(),"-i \""+etl+"\" -o \""+output+"\" -a dpcisr -summary"){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Path.GetDirectoryName(Xperf71())};
 start.EnvironmentVariables["_NT_SYMBOL_PATH"]="";start.EnvironmentVariables["_NT_ALT_SYMBOL_PATH"]="";
 using(var proc=Process.Start(start)){if(!proc.WaitForExit(120000)){proc.Kill();proc.WaitForExit();throw new TimeoutException();}if(proc.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length==0)throw new IOException("Xperf "+proc.ExitCode);}
 return Ranking71(File.ReadLines(output).Take(100000).ToArray(),english);});
 report71=output;state71=modules==""?L("Нет данных по длительности. Проверьте полный отчёт.","No duration data. Check full report."):L("Модуль • диапазон пика • дольше 128 мкс / всего","Module • peak bucket • over 128 µs / total");
 session71=modules+"\n"+L("Сравните длительности и число долгих обработчиков с записью без рывков. Отчёт сохранён локально.","Compare durations and long calls against a smooth run. Report saved locally.");}
 catch(System.ComponentModel.Win32Exception ex){state71=ex.NativeErrorCode==1223?L("Запрос отменён","Cancelled"):ex.Message;}
 catch(Exception ex){state71=ex.Message;}
 finally{if(own)try{File.Delete(etl);}catch{session71+="\n"+L("Не удалось удалить временный файл ","Could not remove temporary file ")+etl;}
 traceBusy71=false;Sync();}}
#if PREVIEW
 void Test71(){
 var temp71=Path.GetRandomFileName();
 try{Copy71("README.md",temp71);if(!File.ReadAllBytes(temp71).SequenceEqual(File.ReadAllBytes("README.md")))throw new Exception("Staging");}finally{File.Delete(temp71);}
 var sample=new[]{"Interrupt Info","Total = 4 for module sample.sys","Elapsed Time, >      128 usecs AND <=      256 usecs,      1, or 25%"};
 if(!Ranking71(sample,true).Contains("1 / 4"))throw new Exception("ETW histogram");
 if(File.Exists("summary-test.txt"))File.WriteAllText("ranking-test.txt",Ranking71(File.ReadAllLines("summary-test.txt"),false));
 var g=e.games[0];long mask=g.ProcessorAffinity.ToInt64();
 Start71();if(e.phase!=3)throw new Exception(feedback62);
 PairResult(pid,Enumerable.Repeat(10.0,200).ToArray(),200);
 if(e.phase!=3||expected71==mask)throw new Exception("CPU change");StopPair("cancel");g.Refresh();if(g.ProcessorAffinity.ToInt64()!=mask)throw new Exception("Restore");
 Start71();for(int j=0;j<variants71.Count&&e.phase==3;j++)PairResult(pid,Enumerable.Repeat(j==1?8.0:10.0,200).ToArray(),200);
 g.Refresh();if(g.ProcessorAffinity.ToInt64()!=mask||winner71!=1||e.phase!=0)throw new Exception("winner");
 File.WriteAllText("cpu-test.txt",feedback62+"\nRestore + cancel OK");}
#endif
 }
 static string File71(string id){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Temp","FrameShift-"+id+".etl");}
 static int Wpr71(string args){using(var p=Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"wpr.exe"),args){WorkingDirectory=Environment.SystemDirectory,UseShellExecute=false,CreateNoWindow=true})){p.WaitForExit();return p.ExitCode;}}
 static int Capture71(string id){
 if(!Regex.IsMatch(id,@"\A[a-f0-9]{32}\z"))return 1;
 var suffix=" -instancename FrameShift"+id;bool active=false;
 var raw=File71(Guid.NewGuid().ToString("N"));
 try{
 if(File.Exists(File71(id)))return 2;
 int rc=Wpr71("-start GeneralProfile.Light"+suffix);if(rc!=0)return rc;
 active=true;System.Threading.Thread.Sleep(15000);
 rc=Wpr71("-stop \""+raw+"\""+suffix);active=rc!=0;if(rc!=0)return rc;
 Copy71(raw,File71(id));return 0;
 }catch{return 3;}finally{try{File.Delete(raw);}catch{}if(active)try{Wpr71("-cancel"+suffix);}catch{}}}
 static void Copy71(string raw,string dest){
 var access=new System.Security.AccessControl.FileSecurity();
 access.SetAccessRuleProtection(true,false);
 access.AddAccessRule(new System.Security.AccessControl.FileSystemAccessRule(System.Security.Principal.WindowsIdentity.GetCurrent().User,System.Security.AccessControl.FileSystemRights.FullControl,System.Security.AccessControl.AccessControlType.Allow));
 using(var src=File.OpenRead(raw))
 using(var dst=new FileStream(dest,FileMode.CreateNew,System.Security.AccessControl.FileSystemRights.Write,FileShare.None,65536,FileOptions.SequentialScan,access))src.CopyTo(dst);
 }

}

