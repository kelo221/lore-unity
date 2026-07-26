param(
    [Parameter(Mandatory = $true)]
    [string] $LoreVersion,

    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[0-9a-f]{40}$')]
    [string] $LoreDotnetCommit
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$work = Join-Path $root ".tmp/update-lore"
$sdk = Join-Path $work "lore-dotnet"
$windows = Join-Path $work "windows"
$linux = Join-Path $work "linux"
$tag = "v$LoreVersion"
$releaseBase = "https://github.com/EpicGames/lore/releases/download/$tag"

if (Test-Path -LiteralPath $work) {
    Get-ChildItem -LiteralPath $work -Recurse -Force -File |
        ForEach-Object { $_.IsReadOnly = $false }
    [System.IO.Directory]::Delete($work, $true)
}
New-Item -ItemType Directory -Force -Path $work, $windows, $linux | Out-Null

function Get-AndExpandZip([string] $url, [string] $destination) {
    $archive = "$destination.zip"
    Invoke-WebRequest $url -OutFile $archive
    Expand-Archive $archive $destination
}

function Get-AndExpandTar([string] $url, [string] $destination) {
    $archive = "$destination.tar.gz"
    Invoke-WebRequest $url -OutFile $archive
    tar -xzf $archive -C $destination
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to expand $archive"
    }
}

Get-AndExpandZip `
    "$releaseBase/liblore-$tag-x86_64-pc-windows-msvc.zip" $windows
Get-AndExpandTar `
    "$releaseBase/liblore-$tag-x86_64-unknown-linux-gnu.tar.gz" $linux

git clone https://github.com/EpicGames/lore-dotnet.git $sdk
git -C $sdk checkout --detach $LoreDotnetCommit
if ($LASTEXITCODE -ne 0) {
    throw "Could not check out lore-dotnet commit $LoreDotnetCommit"
}

Push-Location $sdk
try {
    dotnet new tool-manifest
    dotnet tool install csharpier

    $env:LORE_BUILD_PATH = $windows
    uv run python find_lorelib.py
    uv run python generator/generate.py
}
finally {
    Pop-Location
    Remove-Item Env:LORE_BUILD_PATH -ErrorAction SilentlyContinue
}

$generated = Join-Path $root "Editor/Generated"
if (Test-Path -LiteralPath $generated) {
    [System.IO.Directory]::Delete($generated, $true)
}
New-Item -ItemType Directory -Force -Path $generated | Out-Null
Copy-Item (Join-Path $sdk "LoreVcs/lore.cs") $generated
Copy-Item (Join-Path $sdk "LoreVcs/interop") $generated -Recurse
Copy-Item (Join-Path $sdk "LoreVcs/types") $generated -Recurse
& (Join-Path $PSScriptRoot "Convert-ToUnity.ps1") -GeneratedPath $generated

$winPlugin = Join-Path $root "Plugins/Windows/x86_64"
$linuxPlugin = Join-Path $root "Plugins/Linux/x86_64"
$notices = Join-Path $root "Plugins/Notices"
New-Item -ItemType Directory -Force `
    -Path $winPlugin, $linuxPlugin, $notices | Out-Null
Copy-Item (Join-Path $windows "lore.dll") `
    (Join-Path $winPlugin "lorelib.dll") -Force
Copy-Item (Join-Path $linux "liblore.so") `
    (Join-Path $linuxPlugin "liblorelib.so") -Force
Copy-Item (Join-Path $windows "LICENSE.txt") $notices -Force
Copy-Item (Join-Path $windows "THIRD-PARTY-NOTICES.txt") $notices -Force

$provenance = [ordered]@{
    loreVersion = $LoreVersion
    loreRelease = "https://github.com/EpicGames/lore/releases/tag/$tag"
    loreDotnetRepository = "https://github.com/EpicGames/lore-dotnet"
    loreDotnetCommit = $LoreDotnetCommit
    generatedAtUtc = [DateTime]::UtcNow.ToString("o")
    platforms = @("win-x64", "linux-x64")
    artifacts = [ordered]@{
        windowsSha256 = (
            Get-FileHash (Join-Path $winPlugin "lorelib.dll") -Algorithm SHA256
        ).Hash.ToLowerInvariant()
        linuxSha256 = (
            Get-FileHash (Join-Path $linuxPlugin "liblorelib.so") -Algorithm SHA256
        ).Hash.ToLowerInvariant()
    }
}
$provenance | ConvertTo-Json -Depth 4 |
    Set-Content (Join-Path $root "provenance.json")

& (Join-Path $PSScriptRoot "Test-Package.ps1")
Write-Host "Lore $LoreVersion bindings regenerated successfully."
