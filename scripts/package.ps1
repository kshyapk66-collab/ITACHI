# Makes dist\release\ONE-EYE-GOD-Setup-<version>.exe: the whole program in one file, for PCs without .NET.
# The large models are not inside; ONE EYE GOD downloads them itself if the user wants them. Needs the .NET 10 SDK.
$ErrorActionPreference = 'Stop'; $root = Split-Path $PSScriptRoot; $stage = Join-Path $root 'dist\stage'; $out = Join-Path $root 'dist\release'; $version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props'))).Project.PropertyGroup.Version

# Code signing (optional): Windows trusts a signed program far more than an unsigned one, so SmartScreen
# and Defender stop treating every new build as unknown. No certificate configured = build still works,
# just unsigned, and says so plainly. See SIGNING.md for the free SignPath route for open-source projects.
# To sign with your own certificate, set ONE of these before running:
#   $env:ONE_EYE_GOD_SIGN_PFX = 'C:\path\cert.pfx'; $env:ONE_EYE_GOD_SIGN_PASSWORD = '...'   (password only in env, never in the repo)
#   $env:ONE_EYE_GOD_SIGN_THUMBPRINT = '<certificate thumbprint in the Windows certificate store>'
function Find-SignTool {
    $cmd = Get-Command signtool.exe -ErrorAction SilentlyContinue; if ($cmd) { return $cmd.Source }
    $kits = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\bin'
    if (Test-Path $kits) { $found = Get-ChildItem $kits -Recurse -Filter signtool.exe -ErrorAction SilentlyContinue | Where-Object { $_.FullName -match '\\x64\\' } | Sort-Object FullName -Descending | Select-Object -First 1; if ($found) { return $found.FullName } }
    return $null
}
$script:SignTool = Find-SignTool
$script:CanSign = [bool]($script:SignTool -and ($env:ONE_EYE_GOD_SIGN_PFX -or $env:ONE_EYE_GOD_SIGN_THUMBPRINT))
function Sign-OneEyeGod([string]$file) {
    if (-not $script:CanSign) { return }
    $signArgs = @('sign', '/fd', 'SHA256', '/tr', 'http://timestamp.digicert.com', '/td', 'SHA256', '/d', 'ONE EYE GOD')
    if ($env:ONE_EYE_GOD_SIGN_PFX) { $signArgs += @('/f', $env:ONE_EYE_GOD_SIGN_PFX); if ($env:ONE_EYE_GOD_SIGN_PASSWORD) { $signArgs += @('/p', $env:ONE_EYE_GOD_SIGN_PASSWORD) } }
    else { $signArgs += @('/sha1', $env:ONE_EYE_GOD_SIGN_THUMBPRINT) }
    & $script:SignTool @args $file; if ($LASTEXITCODE) { throw "Signing failed for $file" }
    & $script:SignTool verify /pa $file | Out-Null; if ($LASTEXITCODE) { throw "Signature verify failed for $file" }
    Write-Host "Signed: $file"
}
if (-not $script:CanSign) { Write-Host 'NOTE: no signing certificate configured, so this build is UNSIGNED. Windows SmartScreen may warn on first run (More info, then Run anyway). See SIGNING.md.' }

if (Test-Path $stage) { Remove-Item -Recurse -Force $stage }; New-Item -ItemType Directory -Force $stage, $out | Out-Null
# The settings window comes last: its WindowsBase.dll is the complete one, and the others get by with it.
foreach ($p in 'OneEyeGod.Service', 'OneEyeGod.Cli', 'OneEyeGod.Spatial', 'OneEyeGod.Control') { dotnet publish (Join-Path $root "src\$p") -c Release -r win-x64 --self-contained true -v q --nologo -p:DebugType=none -p:GenerateDocumentationFile=false -o (Join-Path $stage 'app'); if ($LASTEXITCODE) { throw "Publishing $p failed." } }

# Beside the program: fonts and sounds, the three small voice models (21 MB), the guides.
New-Item -ItemType Directory -Force (Join-Path $stage 'assets'), (Join-Path $stage 'docs'), (Join-Path $stage 'models\audio') | Out-Null
Copy-Item (Join-Path $root 'assets\cues.json'), (Join-Path $root 'assets\one-eye-god.ico') (Join-Path $stage 'assets'); Copy-Item -Recurse (Join-Path $root 'assets\fonts') (Join-Path $stage 'assets'); New-Item -ItemType Directory (Join-Path $stage 'assets\sounds') | Out-Null; Copy-Item -Recurse (Join-Path $root 'assets\sounds\v2') (Join-Path $stage 'assets\sounds')
$small = Join-Path $root 'models\audio'; $kws = 'sherpa-onnx-kws-zipformer-gigaspeech-3.3M-2024-01-01'; if (-not (Test-Path (Join-Path $small 'silero_vad.onnx'))) { throw 'The small voice models are missing. Run: bash scripts/get-models.sh small' }
Copy-Item (Join-Path $small 'silero_vad.onnx'), (Join-Path $small 'gtcrn_simple.onnx') (Join-Path $stage 'models\audio'); New-Item -ItemType Directory (Join-Path $stage "models\audio\$kws") | Out-Null
$speech = Get-Content (Join-Path $root 'src\OneEyeGod.Service\Voice\Speech.cs') -Raw; foreach ($f in ([regex]::Matches($speech, 'Where\.Kws\("([^"]+)"\)') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)) { Copy-Item (Join-Path $small "$kws\$f") (Join-Path $stage "models\audio\$kws") }
foreach ($f in 'INTEGRATIONS.md', 'SECURITY.md', 'THIRD_PARTY_LICENSES.md') { Copy-Item (Join-Path $root "docs\$f") (Join-Path $stage 'docs') }; Copy-Item (Join-Path $root 'LICENSE'), (Join-Path $root 'NOTICE.md') $stage; Copy-Item -Recurse (Join-Path $root 'extension'), (Join-Path $root 'cloud') $stage
# The owner's skill library (595 SKILL.md playbooks, about 6 MB): ONE EYE GOD searches and loads them itself.
if (Test-Path (Join-Path $root 'skills')) { Copy-Item -Recurse (Join-Path $root 'skills') $stage }
# Hand control engine (webcam + MediaPipe gestures). Python packages and the hand model download on first use.
if (Test-Path (Join-Path $root 'gesture')) { Copy-Item -Recurse (Join-Path $root 'gesture') $stage }

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'; $src = Join-Path $root 'src\OneEyeGod.Setup\Setup.cs'; $icon = Join-Path $root 'assets\one-eye-god.ico'; $manifest = Join-Path $root 'src\OneEyeGod.Setup\app.manifest'
$refs = '/r:System.IO.Compression.dll', '/r:System.IO.Compression.FileSystem.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', '/r:System.Core.dll'
& $csc /nologo /target:winexe /optimize+ /platform:x64 "/win32icon:$icon" "/win32manifest:$manifest" $refs "/out:$(Join-Path $stage 'Uninstall.exe')" $src; if ($LASTEXITCODE) { throw 'Building the uninstaller failed.' }
Get-ChildItem (Join-Path $stage 'app') -Filter *.exe | ForEach-Object { Sign-OneEyeGod $_.FullName }; Sign-OneEyeGod (Join-Path $stage 'Uninstall.exe')
$zip = Join-Path $root 'dist\payload.zip'; if (Test-Path $zip) { Remove-Item $zip }; Add-Type -AssemblyName System.IO.Compression.FileSystem; [IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip, 'SmallestSize', $false)
$exe = Join-Path $out "ONE-EYE-GOD-Setup-$version.exe"; & $csc /nologo /target:winexe /optimize+ /platform:x64 "/win32icon:$icon" "/win32manifest:$manifest" $refs "/resource:$zip,payload.zip" "/out:$exe" $src; if ($LASTEXITCODE) { throw 'Building the installer failed.' }; Remove-Item $zip; Sign-OneEyeGod $exe
"{0}  {1:0} MB, installed {2:0} MB" -f $exe, ((Get-Item $exe).Length / 1MB), ((Get-ChildItem -Recurse $stage | Measure-Object Length -Sum).Sum / 1MB)
