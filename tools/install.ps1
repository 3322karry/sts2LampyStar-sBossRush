# Install dist/LampyStarBossRush into the local game's mods folder, with backup.
param(
    [string]$GameDir = 'D:\SteamLibrary\steamapps\common\Slay the Spire 2'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$dist = Join-Path $root 'dist\LampyStarBossRush'
$target = Join-Path $GameDir 'mods\LampyStarBossRush'

if (-not (Test-Path (Join-Path $dist 'LampyStarBossRush.dll'))) {
    throw "missing dist: $dist (run tools/pack.py first)"
}
if (Get-Process -Name SlayTheSpire2 -ErrorAction SilentlyContinue) {
    throw '请先关闭游戏（dll 被占用会复制失败）'
}

$ritsuManifest = Join-Path $GameDir 'mods\STS2-RitsuLib\mod_manifest.json'
if (-not (Test-Path $ritsuManifest)) {
    throw '未安装 STS2-RitsuLib'
}
$ritsuVersion = (Get-Content $ritsuManifest -Raw | ConvertFrom-Json).version
if ([version]$ritsuVersion -lt [version]'0.6.16') {
    Write-Warning "本机 RitsuLib 为 $ritsuVersion，模组按 0.6.16 编译；请先升级 mods\STS2-RitsuLib。"
}

if (Test-Path $target) {
    $backup = Join-Path $root ('build\backup-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    New-Item -ItemType Directory -Force -Path $backup | Out-Null
    Copy-Item "$target\*" $backup -Recurse -Force
    Write-Host "已备份旧版本 -> $backup"
}

New-Item -ItemType Directory -Force -Path $target | Out-Null
Copy-Item "$dist\*" $target -Force
Write-Host "已安装 -> $target"
Write-Host "文件：$((Get-ChildItem $target | Select-Object -ExpandProperty Name) -join ', ')"
