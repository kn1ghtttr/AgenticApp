param(
    [string]$Root = ".",
    [switch]$NormalizeEncoding,
    [switch]$FailOnMatches
)

$utf8NoBom = [System.Text.UTF8Encoding]::new($false)
$extensions = @("*.cs", "*.md", "*.ps1", "*.json", "*.csproj")
$commentPattern = '^(\s*//|\s*///|\s*#).*[^\u0000-\u007F]'

function Get-TargetFiles {
    param([string]$BasePath)

    Get-ChildItem -Path $BasePath -Recurse -File -Include $extensions |
        Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\' }
}

function Normalize-FileToUtf8 {
    param([string]$Path)

    $content = [System.IO.File]::ReadAllText($Path)
    [System.IO.File]::WriteAllText($Path, $content, $utf8NoBom)
}

$files = Get-TargetFiles -BasePath $Root
$matches = @()

foreach ($file in $files) {
    if ($NormalizeEncoding) {
        Normalize-FileToUtf8 -Path $file.FullName
    }

    $lines = Get-Content -Path $file.FullName
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match $commentPattern) {
            $matches += [PSCustomObject]@{
                Path = $file.FullName
                Line = $i + 1
                Text = $lines[$i].Trim()
            }
        }
    }
}

if ($matches.Count -eq 0) {
    Write-Host "No non-ASCII comments were found."
    exit 0
}

$matches | ForEach-Object {
    Write-Host ("{0}:{1}: {2}" -f $_.Path, $_.Line, $_.Text)
}

if ($FailOnMatches) {
    exit 1
}
