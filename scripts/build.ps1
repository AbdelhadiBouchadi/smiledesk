$ErrorActionPreference = "Stop"

$solution = Join-Path $PSScriptRoot "..\SmileDesk.sln"
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
# -all also finds an install the VS Installer marks incomplete (pending update or repair)
if (-not $msbuild) {
    $msbuild = & $vswhere -latest -all -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
}
if (-not $msbuild) { Write-Error "MSBuild not found. Is Visual Studio installed?" }

$warningsLog = Join-Path $env:TEMP "smiledesk-build-warnings.log"
$errorsLog = Join-Path $env:TEMP "smiledesk-build-errors.log"

& $msbuild $solution /restore /p:Configuration=Debug /v:minimal /nologo `
    "/flp1:warningsonly;logfile=$warningsLog" "/flp2:errorsonly;logfile=$errorsLog"
$exitCode = $LASTEXITCODE

# msbuild repeats each warning in its summary, so count unique lines
$warnings = @(Get-Content $warningsLog | Where-Object { $_ -match "warning" } | Sort-Object -Unique)
$errors = @(Get-Content $errorsLog | Where-Object { $_ -match "error" } | Sort-Object -Unique)

Write-Host ""
Write-Host "Build: $($errors.Count) errors, $($warnings.Count) warnings"
if ($errors.Count -gt 0 -or $warnings.Count -gt 0 -or $exitCode -ne 0) { exit 1 }
exit 0
