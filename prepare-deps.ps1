param(
    [string]$GccDir = (Join-Path $env:ProgramFiles 'GIGABYTE\Control Center'),
    [string]$OutDir = (Join-Path $PSScriptRoot 'vendor')
)

$ErrorActionPreference = 'Stop'
$manifestPath = Join-Path $PSScriptRoot 'installer\deps-manifest.txt'
if (-not (Test-Path -LiteralPath $manifestPath)) {
    Write-Error "deps-manifest.txt not found: $manifestPath"
    exit 1
}
if ([string]::IsNullOrWhiteSpace($GccDir) -or -not (Test-Path -LiteralPath $GccDir)) {
    Write-Error "GCC directory not found: $GccDir`nPass -GccDir with the folder where you installed the vendor control center."
    exit 1
}

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$index = @{}
Get-ChildItem -LiteralPath $GccDir -Recurse -File -ErrorAction SilentlyContinue | ForEach-Object {
    $key = $_.Name.ToLowerInvariant()
    if (-not $index.ContainsKey($key)) { $index[$key] = New-Object System.Collections.ArrayList }
    [void]$index[$key].Add($_)
}

$missing = @()
$unverified = @()
$count = 0
foreach ($line in Get-Content -LiteralPath $manifestPath) {
    if ([string]::IsNullOrWhiteSpace($line)) { continue }
    $parts = $line.Split('|')
    if ($parts.Count -lt 3) { continue }
    $name = $parts[0]; $size = [int64]$parts[1]; $hash = $parts[2].ToLowerInvariant()
    $found = $null
    $key = $name.ToLowerInvariant()
    if ($index.ContainsKey($key)) {
        $candidates = $index[$key]
        foreach ($c in $candidates) {
            if ($c.Length -eq $size) {
                $h = (Get-FileHash -LiteralPath $c.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
                if ($h -eq $hash) { $found = $c; break }
            }
        }
        if (-not $found) { $found = $candidates[0]; $unverified += $name }
    }
    if ($found) {
        Copy-Item -LiteralPath $found.FullName -Destination (Join-Path $OutDir $name) -Force
        $count++
    } else {
        $missing += $name
    }
}

Write-Host "Copied $count runtime files from '$GccDir' to '$OutDir'."
if ($unverified.Count -gt 0) {
    Write-Host "Warning: $($unverified.Count) files matched by name only (version may differ):"
    Write-Host ("  " + ($unverified -join ', '))
}
if ($missing.Count -gt 0) {
    Write-Host "Missing $($missing.Count) files:"
    Write-Host ("  " + ($missing -join ', '))
    Write-Host "Install or update the vendor control-center software first, then re-run this script."
    exit 1
}
Write-Host "Dependencies are ready. Run .\build.ps1 next."
