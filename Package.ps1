$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$files='GameMetrics.dll','MemoryWorker.exe','README.md','LICENSE','FrameShift.exe'
$resources=foreach($name in $files){"/resource:$name,$name"}
& "$fw\csc.exe" /nologo /target:winexe /win32icon:FrameShift.ico /platform:x64 /out:FrameShift-Setup.exe /r:Microsoft.CSharp.dll Setup.cs @resources
if($LASTEXITCODE){throw 'Installer compilation failed'}
Add-Type -AssemblyName System.IO.Compression,System.IO.Compression.FileSystem
$stream=[IO.File]::Create((Join-Path $PSScriptRoot 'FrameShift-Portable.zip'))
$zip=[IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Create)
try{foreach($file in $files){[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Join-Path $PSScriptRoot $file),$file) | Out-Null}}finally{$zip.Dispose();$stream.Dispose()}


