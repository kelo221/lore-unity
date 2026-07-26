$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$current = (Get-Content -Raw (Join-Path $root "provenance.json") |
    ConvertFrom-Json).loreVersion
$latest = (Invoke-RestMethod `
    "https://api.github.com/repos/EpicGames/lore/releases/latest").tag_name `
    -replace '^v', ''

if ($latest -ne $current) {
    throw "Lore $latest is available; package currently pins $current. Run Update-Lore.ps1 and open an update PR."
}

Write-Host "Lore $current is current."
