#requires -Version 7.3
[CmdletBinding()]
param([switch] $Provision)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$suite = (Get-Item (Join-Path $PSScriptRoot '..')).FullName
$pin = Select-String -Path "$suite/.github/workflows/framework.yml" -Pattern '^\s+ref: ([0-9a-f]{40})$'
if (@($pin).Count -ne 1) { throw 'Expected one pinned Framework revision.' }
$revision = $pin.Matches[0].Groups[1].Value
$base = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'vc/Gamer'
$framework = Join-Path $base "src/$($revision.Substring(0,12))"
$cli = Join-Path $framework 'tools/framework.py'

function Get-PinnedSource($Name, $Commit, $Path) {
    if (!(Test-Path -LiteralPath $Path)) {
        git init --quiet $Path
        git -C $Path config core.longpaths true
        git -C $Path config core.autocrlf false
        git -C $Path fetch --quiet --depth=1 "https://github.com/visionarycoder/$Name.git" $Commit
        git -C $Path checkout --quiet --detach $Commit
    }
    if ((git -C $Path rev-parse HEAD) -ne $Commit -or (git -C $Path status --porcelain)) {
        throw "Unexpected revision or local changes in $Path. Preserve and reconcile before retrying."
    }
}

if ($Provision) {
    if (!$env:VC_RUNTIME_HOME -or !$env:VC_RUNTIME_TOKEN) { throw 'Supply the protected runtime home and CEO credential.' }
    $grant = Get-Content -Raw -LiteralPath (Join-Path $env:VC_RUNTIME_HOME 'launch.json') | ConvertFrom-Json
    if ($grant.root -ne $suite -or $grant.harnessRevision -ne $revision) { throw 'Launch root or revision mismatch.' }
    python -I $cli provision --suite $suite --json
    return
}

if ($env:VC_RUNTIME_TOKEN -or $env:VC_RUNTIME_HOME) { throw 'Prepare sources in a shell without operator credentials.' }
Get-PinnedSource 'vc.Framework' $revision $framework
python -I $cli validate --suite $suite --json
$repos = (Get-Content -Raw "$framework/framework-lock.json" | ConvertFrom-Json).repositories
foreach ($component in $repos.PSObject.Properties) {
    Get-PinnedSource ($component.Value.repository.Split('/')[-1]) $component.Value.revision "$framework/upstream/$($component.Name)"
}
$previousTemp = $env:TMPDIR
Push-Location $framework
try {
    # Windows may expose TEMP through a short path. The host requires its canonical path.
    $env:TMPDIR = python -I -c "from pathlib import Path; import tempfile; print(Path(tempfile.gettempdir()).resolve())"
    python tools/smoke.py --checkouts upstream
    python tests/test_exercises.py
} finally {
    $env:TMPDIR = $previousTemp
    Pop-Location
}
[pscustomobject]@{
    root = $suite
    suiteId = (Get-Content -Raw "$suite/framework.json" | ConvertFrom-Json).suiteId
    framework = $cli
    harnessRevision = $revision
    governance = Join-Path $framework 'upstream/governance'
    validator = Join-Path $framework 'upstream/governance/tools/governance-validator/bin/Release/net8.0/GovernanceValidator.dll'
    delivery = Join-Path $framework 'upstream/agentic/samples/delivery/bin/Release/net10.0/Delivery.dll'
    provisioned = $false
}
