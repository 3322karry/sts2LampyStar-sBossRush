# One-shot build: dotnet build -> pack pck -> verify package.
param(
    [switch]$SkipPack
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $root

dotnet build LampyStarBossRush.csproj -c Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

if (-not $SkipPack) {
    python -X utf8 tools/gen_tres.py
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    python -X utf8 tools/pack.py
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    python -X utf8 tools/verify.py
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Write-Host 'build ok'
