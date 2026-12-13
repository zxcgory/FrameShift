# Run in a Visual Studio x64 Native Tools terminal with the Windows SDK.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
& cl.exe /nologo /EHsc /O2 /MT /LD /FeGameMetrics.dll PanelNative.cpp ole32.lib user32.lib uuid.lib
if($LASTEXITCODE){throw 'Metrics build failed'}
& cl.exe /nologo /EHsc /O2 /MT /FeMemoryWorker.exe MemoryWorker.cpp advapi32.lib /link /SUBSYSTEM:WINDOWS
if($LASTEXITCODE){throw 'Memory helper build failed'}
$hash=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash([IO.File]::ReadAllBytes((Join-Path $PSScriptRoot "MemoryWorker.exe")))).Replace("-","")
$src=Get-Content Engine.cs -Raw -Encoding UTF8
if($src -notmatch '!="[0-9A-F]{64}"'){throw 'Missing SHA256 pin'}
$src -replace '!="[0-9A-F]{64}"',('!="'+$hash+'"') | Set-Content Engine.cs -Encoding UTF8
& powershell.exe -NoProfile -File .\build.ps1
if($LASTEXITCODE){throw 'UI build failed'}
& .\Package.ps1

