$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$s = "$root\build\setup"
$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$csc = "$root\build\roslyn\tasks\net472\csc.exe"

Get-Process 影匣安装程序 -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 600
$m = [regex]::Match((Get-Content "$s\setup.cs" -Raw), 'AppVer = "([0-9.]+)"')
$ver = $m.Groups[1].Value
Write-Host "ver=$ver"

$cand = @(
  "$fw\mscorlib.dll", "$fw\System.dll", "$fw\System.Core.dll", "$fw\System.Xml.dll",
  "$fw\System.Windows.Forms.dll", "$fw\System.Drawing.dll",
  "$fw\System.IO.Compression.dll", "$fw\System.IO.Compression.FileSystem.dll",
  "$fw\WPF\PresentationFramework.dll", "$fw\WPF\PresentationCore.dll", "$fw\WPF\WindowsBase.dll"
)
$refs = @()
foreach ($c in $cand) { if (Test-Path $c) { $refs += "/r:$c" } else { Write-Host "MISSING $c" } }

# 1) 小卸载器（14KB，安装时释放为 uninstall.exe）
& $csc /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /nostdlib+ `
  /out:"$s\uninst.exe" /win32icon:"$root\src\app.ico" `
  /r:"$fw\mscorlib.dll" /r:"$fw\System.dll" /r:"$fw\System.Core.dll" `
  /r:"$fw\System.Windows.Forms.dll" /r:"$fw\System.Drawing.dll" `
  /r:"$fw\WPF\PresentationFramework.dll" /r:"$fw\WPF\PresentationCore.dll" /r:"$fw\WPF\WindowsBase.dll" `
  "$s\uninst.cs"
if ($LASTEXITCODE -ne 0) { Write-Host "UNINST BUILD FAILED"; exit 1 }

# 2) 安装器（内嵌 payload.zip + setup.xaml + uninst.exe）
& $csc /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /nostdlib+ `
  /out:"$root\影匣安装程序 v$ver.exe" /win32icon:"$root\src\app.ico" `
  /resource:"$s\payload.zip,payload.zip" /resource:"$s\setup.xaml,setup.xaml" /resource:"$s\uninst.exe,uninst.exe" `
  @refs "$s\setup.cs"
Write-Host "EXITCODE=$LASTEXITCODE"
$f = Get-Item "$root\影匣安装程序 v$ver.exe"
Write-Host ("OUT {0}  {1:N2} MB" -f $f.Name, ($f.Length / 1MB))