$root = "D:\工具\视频库"
$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$csc = "$root\_build\roslyn\tasks\net472\csc.exe"

$cand = @(
  "$fw\mscorlib.dll", "$fw\System.dll", "$fw\System.Core.dll", "$fw\System.Xml.dll",
  "$fw\System.Data.dll", "$fw\System.Xaml.dll", "$fw\netstandard.dll",
  "$fw\System.Windows.Forms.dll", "$fw\System.Drawing.dll",
  "$fw\Microsoft.VisualBasic.dll", "$fw\Microsoft.CSharp.dll",
  "$fw\WPF\PresentationFramework.dll", "$fw\WPF\PresentationCore.dll", "$fw\WPF\WindowsBase.dll",
  "$fw\WPF\System.Printing.dll", "$fw\WPF\ReachFramework.dll",
  "$fw\WPF\UIAutomationClient.dll", "$fw\WPF\UIAutomationTypes.dll"
)
$refs = @()
foreach ($c in $cand) { if (Test-Path $c) { $refs += "/r:$c" } }

Get-Process -Name "_test", "视频库", "mpv" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 400

$a = @(
  "/nologo", "/target:winexe", "/platform:anycpu", "/optimize+", "/codepage:65001", "/nostdlib+",
  "/out:$root\_build\dist\影匣.exe", "/win32icon:$root\src\app.ico", "/win32manifest:$root\_build\dpi.manifest",
  "/resource:$root\src\ui.xaml,ui.xaml",
  
  "/resource:$root\src\py.dat,py.dat",
  
  "/resource:$root\src\wv2\Microsoft.Web.WebView2.Core.dll,Microsoft.Web.WebView2.Core.dll",
  "/resource:$root\src\wv2\Microsoft.Web.WebView2.Wpf.dll,Microsoft.Web.WebView2.Wpf.dll",
  "/resource:$root\src\wv2\WebView2Loader.dll,WebView2Loader.dll",
  "/resource:$root\_build\fonts\VLibSans-Light.otf,fonts/VLibSans-Light.otf",
  "/resource:$root\_build\fonts\VLibSans-Regular.otf,fonts/VLibSans-Regular.otf",
  "/resource:$root\_build\fonts\VLibSans-Medium.otf,fonts/VLibSans-Medium.otf",
  "/resource:$root\_build\fonts\VLibSans-Bold.otf,fonts/VLibSans-Bold.otf",
  "/resource:$root\_build\wall\01-snow-night.jpg,wall/01-snow-night.jpg",
  "/resource:$root\_build\wall\02-sakura-sea.jpg,wall/02-sakura-sea.jpg",
  "/resource:$root\_build\wall\03-sakura-path.jpg,wall/03-sakura-path.jpg",
  "/resource:$root\_build\wall\04-sakura-lane.jpg,wall/04-sakura-lane.jpg",
  "/resource:$root\_build\wall\05-alpine.jpg,wall/05-alpine.jpg",
  "/resource:$root\_build\wall\06-window.jpg,wall/06-window.jpg",
  "/resource:$root\_build\wall\07-autumn.jpg,wall/07-autumn.jpg",
  "/resource:$root\_build\wall\08-cloudsea.jpg,wall/08-cloudsea.jpg",
  "/resource:$root\_build\wall\09-neon.jpg,wall/09-neon.jpg",
  "/resource:$root\_build\wall\10-moon.jpg,wall/10-moon.jpg",
  "/resource:$root\_build\wall\11-cafe.jpg,wall/11-cafe.jpg"
) + $refs + @("/r:$root\src\wv2\Microsoft.Web.WebView2.Core.dll", "/r:$root\src\wv2\Microsoft.Web.WebView2.Wpf.dll") + @("$root\src\App.cs")

& $csc @a
"EXITCODE=$LASTEXITCODE"

