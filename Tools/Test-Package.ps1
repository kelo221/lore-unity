$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

$required = @(
    "package.json",
    "provenance.json",
    "Editor/LoreVcs.Unity.Editor.asmdef",
    "Editor/UI/LoreVcs.Unity.Editor.UI.asmdef",
    "Editor/UI/Resources/LoreManagementWindow.uxml",
    "Editor/UI/Resources/LoreManagementWindow.uss",
    "Editor/Generated/lore.cs",
    "Editor/Generated/interop/native.cs",
    "Editor/Dependencies/System.Threading.Channels.dll",
    "Plugins/Windows/x86_64/lorelib.dll",
    "Plugins/Linux/x86_64/liblorelib.so"
)

foreach ($relative in $required) {
    $path = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required package file is missing: $relative"
    }
}

$asmdef = Get-Content -Raw (Join-Path $root "Editor/LoreVcs.Unity.Editor.asmdef") |
    ConvertFrom-Json
if ($asmdef.includePlatforms.Count -ne 1 -or
    $asmdef.includePlatforms[0] -ne "Editor") {
    throw "LoreVcs.Unity.Editor must be Editor-only."
}
if (-not $asmdef.allowUnsafeCode) {
    throw "Generated Lore interop requires allowUnsafeCode."
}
if ($asmdef.autoReferenced) {
    throw "LoreVcs.Unity.Editor must require an explicit assembly reference."
}
if (-not $asmdef.noEngineReferences) {
    throw "LoreVcs.Unity.Editor must remain engine-free."
}

$uiAsmdef = Get-Content -Raw (
    Join-Path $root "Editor/UI/LoreVcs.Unity.Editor.UI.asmdef"
) | ConvertFrom-Json
if ($uiAsmdef.includePlatforms.Count -ne 1 -or
    $uiAsmdef.includePlatforms[0] -ne "Editor") {
    throw "LoreVcs.Unity.Editor.UI must be Editor-only."
}
if (-not $uiAsmdef.autoReferenced) {
    throw "The Lore management window assembly must auto-load in the Editor."
}
if ($uiAsmdef.references -notcontains "LoreVcs.Unity.Editor") {
    throw "The Lore UI assembly must reference the binding assembly."
}

$native = Get-Content -Raw (
    Join-Path $root "Editor/Generated/interop/native.cs"
)
if ($native -notmatch 'LORELIB\s*=\s*"lorelib"') {
    throw "Generated bindings no longer import the expected lorelib basename."
}
if ($native -match 'namespace\s+[\w.]+;') {
    throw "Generated bindings still contain C# 10 file-scoped namespaces."
}

$types = Get-Content -Raw (Join-Path $root "Editor/Generated/types/types.cs")
if ($types -match '\[InlineArray\(') {
    throw "Generated bindings still require the .NET 8 InlineArray attribute."
}

Write-Host "Package structure and Editor isolation are valid."
