$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$src = Join-Path $root 'src\Program.cs'
$manifest = Join-Path $root 'src\app.manifest'
$vendor = Join-Path $root 'vendor'
$out = Join-Path $root 'build\AuroraRGB'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$icon = Join-Path $root 'assets\aurora-icon.ico'

if (-not (Test-Path -LiteralPath $csc)) { Write-Error "C# compiler not found: $csc"; exit 1 }
if (-not (Test-Path -LiteralPath $vendor)) { Write-Error "vendor folder missing. Run .\prepare-deps.ps1 first."; exit 1 }

$manifestFile = Join-Path $root 'installer\deps-manifest.txt'
$missing = @()
foreach ($line in Get-Content -LiteralPath $manifestFile) {
    if ([string]::IsNullOrWhiteSpace($line)) { continue }
    $name = $line.Split('|')[0]
    if (-not (Test-Path -LiteralPath (Join-Path $vendor $name))) { $missing += $name }
}
if ($missing.Count -gt 0) {
    Write-Error ("vendor is missing: " + ($missing -join ', ') + "`nRun .\prepare-deps.ps1 first.")
    exit 1
}

if (Test-Path -LiteralPath $out) { Remove-Item -LiteralPath $out -Recurse -Force }
New-Item -ItemType Directory -Force -Path $out | Out-Null
Copy-Item -Path (Join-Path $vendor '*') -Destination $out -Force
Copy-Item -LiteralPath (Join-Path $root 'README.md') -Destination $out -Force
Copy-Item -LiteralPath (Join-Path $root 'LICENSE') -Destination $out -Force

$mainExe = Join-Path $out 'AuroraRGB.exe'
$testExe = Join-Path $out 'AuroraRGBSelftest.exe'
& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 `
    /reference:System.Windows.Forms.dll /reference:System.Drawing.dll `
    /win32manifest:$manifest /win32icon:$icon "/out:$mainExe" $src
if ($LASTEXITCODE -ne 0) { Write-Error "compile failed ($LASTEXITCODE)"; exit $LASTEXITCODE }

& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 `
    /reference:System.Windows.Forms.dll /reference:System.Drawing.dll `
    /win32icon:$icon "/out:$testExe" $src
if ($LASTEXITCODE -ne 0) { Write-Error "selftest compile failed ($LASTEXITCODE)"; exit $LASTEXITCODE }

Write-Host "Built: $out\AuroraRGB.exe"
Write-Host "Optional installer: makensis /INPUTCHARSET UTF8 .\installer\AuroraRGB.nsi"
