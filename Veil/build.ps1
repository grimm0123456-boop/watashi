$ErrorActionPreference='Stop'
if($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted'){throw 'Hosted Windows runner only'}
Set-Location $PSScriptRoot
New-Item -ItemType Directory out | Out-Null
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$refs=@("/r:$fw\WPF\PresentationFramework.dll","/r:$fw\WPF\PresentationCore.dll","/r:$fw\WPF\WindowsBase.dll","/r:$fw\System.Xaml.dll")
Add-Type -AssemblyName System.Drawing
$bitmap=[Drawing.Bitmap]::new(64,64)
$g=[Drawing.Graphics]::FromImage($bitmap)
$g.SmoothingMode='AntiAlias'
$g.Clear([Drawing.Color]::FromArgb(85,49,240))
$g.FillPolygon([Drawing.Brushes]::White,[Drawing.Point[]]@('7,9','21,16','32,42','43,16','57,9','32,58'))
$g.FillPolygon([Drawing.Brushes]::Aquamarine,[Drawing.Point[]]@('32,7','38,16','32,31','26,16'))
$ico=[Drawing.Icon]::FromHandle($bitmap.GetHicon())
$stream=[IO.File]::Create("$PSScriptRoot\Veil.ico")
$ico.Save($stream)
$stream.Dispose()
& "$fw\csc.exe" /nologo /target:winexe /codepage:65001 /optimize+ /win32icon:Veil.ico /resource:Veil.xaml,Veil.xaml @refs Veil.cs
if($LASTEXITCODE){throw 'App compilation failed'}
$nsis=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'NSIS\makensis.exe'
if(!(Test-Path $nsis)){choco install nsis -y --no-progress}
& $nsis /V2 Setup.nsi
if($LASTEXITCODE){throw 'Installer compilation failed'}
$root="$env:LOCALAPPDATA\Programs\Veil"
$exe="$root\Veil.exe"
$shortcut=Join-Path ([Environment]::GetFolderPath('Programs')) 'Veil.lnk'
$p=Start-Process .\out\Veil-Setup.exe -ArgumentList '/S' -Wait -PassThru
if($p.ExitCode -or !(Test-Path $exe) -or !(Test-Path $shortcut)){throw 'Installation failed'}
if((Get-FileHash $exe).Hash -ne (Get-FileHash Veil.exe).Hash){throw 'Installed binary mismatch'}
& "$fw\csc.exe" /nologo /target:exe /codepage:65001 "/r:$exe" "/out:$root\Check.exe" @refs Check.cs
if($LASTEXITCODE){throw 'Test compilation failed'}
& "$root\Check.exe" | Tee-Object out\checks.txt
if($LASTEXITCODE){throw 'WPF tests failed'}
$p=Start-Process $exe -PassThru
if(!$p.WaitForInputIdle(15000)){throw 'Application failed to start'}
Start-Sleep -Seconds 2
$p.Refresh()
if($p.MainWindowTitle -notlike 'Veil*'){throw "Unexpected window $($p.MainWindowTitle)"}
[void]$p.CloseMainWindow()
if(!$p.WaitForExit(8000) -or $p.ExitCode){throw 'Application failed to close'}
Remove-Item -LiteralPath "$root\Check.exe"
$p=Start-Process "$root\Uninstall.exe" -ArgumentList '/S' -Wait -PassThru
Start-Sleep -Seconds 2
if((Test-Path $exe) -or (Test-Path $shortcut) -or !(Test-Path "$env:LOCALAPPDATA\Veil\plan.xml")){throw 'Uninstall check failed'}
'PASS install, launch, close, uninstall and retain data' | Add-Content out\checks.txt
(Get-FileHash out\Veil-Setup.exe).Hash | Tee-Object out\SHA256.txt