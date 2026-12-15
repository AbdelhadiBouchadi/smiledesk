$ErrorActionPreference = "Stop"

$root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$zip = Join-Path (Split-Path $root -Parent) "SmileDesk_submission.zip"
$temp = Join-Path $env:TEMP "SmileDesk_submission"

if (Test-Path $zip) { Remove-Item $zip -Force }
if (Test-Path $temp) { Remove-Item $temp -Recurse -Force }

# build output, IDE state, git, the local database and the agent kit stay out of the upload
robocopy $root $temp /E /XD bin obj .vs .git .claude docs prompt_material /XF *.db *.user AGENTS.md CLAUDE.md /NFL /NDL /NJH /NJS /NP | Out-Null
# robocopy returns 1 when it copied files; only 8 and above is a failure
if ($LASTEXITCODE -ge 8) { Write-Error "Copy failed (robocopy exit code $LASTEXITCODE)." }

Compress-Archive -Path (Join-Path $temp "*") -DestinationPath $zip
Remove-Item $temp -Recurse -Force

$sizeKb = [math]::Round((Get-Item $zip).Length / 1KB)
Write-Host "Package: $zip ($sizeKb KB)"
exit 0
