# Copy reference assemblies from the local game install and a RitsuLib bundle.
param(
    [string]$GameDir = 'D:\SteamLibrary\steamapps\common\Slay the Spire 2',
    [string]$RitsuLibSource = 'D:\vibeprograms\sts2MeloettaMod\libs\ritsu-0.114.0'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$gameLib = Join-Path $GameDir 'data_sts2_windows_x86_64'
$targetGame = Join-Path $root 'libs\game\0.114.0'
$targetRitsu = Join-Path $root 'libs\ritsu-0.114.0'

New-Item -ItemType Directory -Force -Path $targetGame | Out-Null
foreach ($name in 'sts2.dll', '0Harmony.dll', 'GodotSharp.dll', 'SmartFormat.dll') {
    $source = Join-Path $gameLib $name
    if (-not (Test-Path $source)) { throw "缺少游戏程序集：$source" }
    Copy-Item $source (Join-Path $targetGame $name) -Force
}

if (-not (Test-Path (Join-Path $RitsuLibSource 'compat\0.114.0\STS2-RitsuLib.dll'))) {
    throw "RitsuLib 源缺少 compat\0.114.0：$RitsuLibSource"
}
if (Test-Path $targetRitsu) { Remove-Item $targetRitsu -Recurse -Force }
Copy-Item $RitsuLibSource $targetRitsu -Recurse -Force

Write-Host "libs ready: $targetGame ; $targetRitsu"
