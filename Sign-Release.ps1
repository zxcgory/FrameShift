param([Parameter(Mandatory=$true)][Version]$Version,[Parameter(Mandatory=$true)][string]$Thumbprint)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$cert=Get-Item -LiteralPath "Cert:\CurrentUser\My\$Thumbprint"
$rsa=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($cert)
try {
 if(!$rsa -or $rsa.KeySize -lt 2048 -or $rsa.KeySize -gt 4096){throw 'Use RSA 2048-4096 with a private key.'}
 $pub=$rsa.ExportParameters($false)
 if([Convert]::ToBase64String($pub.Exponent) -ne 'AQAB'){throw 'Use RSA exponent 65537'}
 $hash=(Get-FileHash -LiteralPath .\FrameShift-Setup.exe -Algorithm SHA256).Hash
 $message=[Text.Encoding]::ASCII.GetBytes("$Version|$hash")
 $signature=$rsa.SignData($message,[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pkcs1)
 [IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'release.txt'),$message)
 [IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'release.sig'),$signature)
 [Convert]::ToBase64String($pub.Modulus)
} finally {if($rsa){$rsa.Dispose()}}
