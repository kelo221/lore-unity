param(
    [Parameter(Mandatory = $true)]
    [string] $GeneratedPath
)

$ErrorActionPreference = "Stop"
$files = Get-ChildItem -LiteralPath $GeneratedPath -Recurse -Filter "*.cs"

foreach ($file in $files) {
    $content = Get-Content -Raw -LiteralPath $file.FullName
    $namespaceMatch = [regex]::Match(
        $content,
        '(?m)^namespace (?<name>[A-Za-z0-9_.]+);\r?$'
    )
    if (-not $namespaceMatch.Success) {
        throw "Expected one file-scoped namespace in $($file.FullName)"
    }

    $content = $content.Remove(
        $namespaceMatch.Index,
        $namespaceMatch.Length
    ).Insert(
        $namespaceMatch.Index,
        "namespace $($namespaceMatch.Groups['name'].Value)`r`n{"
    )
    $content = $content.TrimEnd() + "`r`n}`r`n"
    $content = $content.Replace(
        "(ulong)(nuint)GCHandle.ToIntPtr(callbackHandle)",
        "unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64())"
    )
    Set-Content -LiteralPath $file.FullName -Value $content -NoNewline
}

$typesPath = Join-Path $GeneratedPath "types/types.cs"
$types = Get-Content -Raw -LiteralPath $typesPath
$new = @'
[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreHashArray : IDisposable
{
    public LoreHash parent0;
    private LoreHash parent1;

    public LoreHash this[int index]
    {
        get
        {
            if (index == 0)
                return parent0;
            if (index == 1)
                return parent1;
            throw new IndexOutOfRangeException();
        }
        set
        {
            if (index == 0)
            {
                parent0 = value;
                return;
            }
            if (index == 1)
            {
                parent1 = value;
                return;
            }
            throw new IndexOutOfRangeException();
        }
    }
'@
$pattern = '(?m)^\[InlineArray\(2\)\]\r?\n' +
    'public unsafe struct LoreHashArray : IDisposable\r?\n' +
    '\{\r?\n    public LoreHash parent0;'
if (-not [regex]::IsMatch($types, $pattern)) {
    throw "Expected LoreHashArray InlineArray declaration was not found."
}
$types = [regex]::Replace($types, $pattern, $new, 1)
Set-Content -LiteralPath $typesPath -Value $types -NoNewline

Write-Host "Converted generated bindings to Unity C# 9 compatibility."
