using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
class Setup{
 static readonly string[] payload={"GameMetrics.dll","MemoryWorker.exe","README.md","LICENSE","FrameShift.exe"};
 const string unkey=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\FrameShift801";
 static string Link80(){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"FrameShift 8.0.1 Preview.lnk");}
 static void Clear80(string dir){
 if(!Directory.Exists(dir))return;
 if((new DirectoryInfo(dir).Attributes&FileAttributes.ReparsePoint)!=0||(Directory.GetParent(dir).Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Unexpected link");
 foreach(string name in payload)File.Delete(Path.Combine(dir,name));
 File.Delete(Path.Combine(dir,"Uninstall.exe"));
 if(Directory.GetFileSystemEntries(dir).Length==0)Directory.Delete(dir,false);}
 static void Register80(string dir){
 string file=Path.Combine(dir,"Uninstall.exe");File.Copy(Assembly.GetExecutingAssembly().Location,file,false);
 using(var k=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(unkey)){
 k.SetValue("DisplayName","FrameShift 8.0.1 Preview");k.SetValue("DisplayVersion","8.0.1");k.SetValue("DisplayIcon",Path.Combine(dir,"FrameShift.exe"));k.SetValue("InstallLocation",dir);
 k.SetValue("UninstallString","\""+file+"\" --uninstall");}}
 static int Remove80(string dir,bool ru,bool relay){
 if(relay){
 string tmp=Path.Combine(Path.GetTempPath(),"FrameShift-"+Guid.NewGuid().ToString("N")+".exe");
 File.Copy(Assembly.GetExecutingAssembly().Location,tmp,false);System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tmp,"--remove"){UseShellExecute=false});return 0;}
 if(MessageBox.Show(ru?"Удалить FrameShift 8.0.1? Настройки и замеры останутся. Чтобы вернуть изменения Windows, сначала используйте раздел восстановления.":"Remove FrameShift 8.0.1? Settings and measurements remain. Use Recovery first to undo Windows changes.","FrameShift",MessageBoxButtons.YesNo)!=DialogResult.Yes)return 0;
 string exe=Path.Combine(dir,"FrameShift.exe");
 foreach(string name in new[]{"FrameShift","MemoryWorker"})foreach(var p in System.Diagnostics.Process.GetProcessesByName(name))using(p){if(!p.HasExited&&string.Equals(Path.GetDirectoryName(p.MainModule.FileName),dir,StringComparison.OrdinalIgnoreCase))throw new IOException(ru?"Выйдите из FrameShift через трей.":"Exit FrameShift from the tray first.");}
 using(var k=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true)){
 if(k!=null&&string.Equals(k.GetValue("GameModeLocal") as string,"\""+exe+"\" --tray",StringComparison.OrdinalIgnoreCase))k.DeleteValue("GameModeLocal",false);}
 Clear80(dir);
 if(File.Exists(Link80())){dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));dynamic link=shell.CreateShortcut(Link80());if(string.Equals((string)link.TargetPath,exe,StringComparison.OrdinalIgnoreCase))File.Delete(Link80());}
 Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(unkey,false);return 0;}
 [STAThread]static int Main(string[] args){
 bool test=args.Length==1&&args[0]=="--verify";
 bool ru=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ru";
 try{
 string dir=test?Path.Combine(Environment.CurrentDirectory,"verify-"+Guid.NewGuid().ToString("N")):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FrameShift","8.0.1-preview");
 if(args.Length==1&&(args[0]=="--uninstall"||args[0]=="--remove"))return Remove80(dir,ru,args[0]=="--uninstall");
 if(!Environment.Is64BitOperatingSystem||Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE")!="AMD64")throw new PlatformNotSupportedException("Windows x64 required");
 bool quiet=args.Length==1&&args[0]=="--install";
 if(!test&&!quiet&&MessageBox.Show((ru?"Установить FrameShift 8.0.1 и добавить ярлык на рабочий стол?\n":"Install FrameShift 8.0.1 and add a desktop shortcut?\n")+dir,"FrameShift",MessageBoxButtons.YesNo)!=DialogResult.Yes)return 0;
 Directory.CreateDirectory(dir);
 string[] files={"GameMetrics.dll","MemoryWorker.exe","README.md","LICENSE","FrameShift.exe"};
 foreach(var name in files){string target=Path.Combine(dir,name);if(File.Exists(target))throw new IOException(ru?"Версия уже установлена. Папка: "+dir:"Version already installed in "+dir);}
 foreach(var name in files)using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))using(var output=new FileStream(Path.Combine(dir,name),FileMode.CreateNew,FileAccess.Write)){data.CopyTo(output);}
 if(test){string sandbox=Path.Combine(dir,"verify-remove");Directory.CreateDirectory(sandbox);foreach(var file in payload)File.Copy(Path.Combine(dir,file),Path.Combine(sandbox,file));Clear80(sandbox);if(Directory.Exists(sandbox))return 2;return 0;}
 Register80(dir);
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic shortcut=shell.CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"FrameShift 8.0.1 Preview.lnk"));
 shortcut.TargetPath=Path.Combine(dir,"FrameShift.exe");shortcut.WorkingDirectory=dir;shortcut.Save();
 if(!quiet)MessageBox.Show(ru?"Готово. Запусти FrameShift 8.0.1 Preview с рабочего стола.":"Installed. Launch FrameShift 8.0.1 Preview from the desktop.","FrameShift");return 0;
 }catch(Exception ex){if(!test&&!Array.Exists(args,a=>a=="--install"))MessageBox.Show(ex.Message,"FrameShift");return 1;}}
}
