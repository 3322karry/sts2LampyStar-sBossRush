# Restore the RitsuLib install that existed before the 2026-12-05 0.6.16 upgrade.
# Default backup: D:\vibeprograms\temp\mods-hold\STS2-RitsuLib-0.6.12-backup-20261205-234614
param(
    [string]$GameDir = 'D:\SteamLibrary\steamapps\common\Slay the Spire 2',
    [string]$BackupDir = 'D:\vibeprograms\temp\mods-hold\STS2-RitsuLib-0.6.12-backup-20261205-234614'
)

$ErrorActionPreference = 'Stop'
$target = Join-Path $GameDir 'mods\STS2-RitsuLib'

if (-not (Test-Path (Join-Path $BackupDir 'mod_manifest.json'))) {
    throw "备份目录无效：$BackupDir"
}
if (Get-Process -Name SlayTheSpire2 -ErrorAction SilentlyContinue) {
    throw '请先关闭游戏'
}

Remove-Item "$target\*" -Recurse -Force
Copy-Item "$BackupDir\*" $target -Recurse -Force
$version = (Get-Content (Join-Path $target 'mod_manifest.json') -Raw | ConvertFrom-Json).version
Write-Host "已回滚 RitsuLib -> $target (version=$version)"
