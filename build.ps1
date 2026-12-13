Set-Location $PSScriptRoot
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /target:winexe /win32icon:FrameShift.ico /platform:x64 /optimize+ /out:FrameShift.exe /lib:"$fw\WPF" /r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,WindowsFormsIntegration.dll,System.ServiceProcess.dll,System.Management.dll Engine.cs FrameShift.cs Features.cs Public.cs Next.cs System63.cs Advisor.cs Tuning.cs Protection.cs Automation.cs Controls81.cs


exit $LASTEXITCODE

