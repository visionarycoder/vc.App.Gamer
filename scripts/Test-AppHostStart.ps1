#requires -Version 7
<#
.SYNOPSIS
  Proves the Aspire AppHost builds, the web client resource starts and answers, then stops everything (GAM-TR-003, INT-09).
.DESCRIPTION
  Builds the AppHost, starts it on a private dashboard port, waits for the web resource's /health and home page, then stops
  the AppHost (which stops the DCP processes and the web client it started). Exits non-zero on failure.
#>
[CmdletBinding()]
param(
    [string] $Configuration = 'Release',
    [int] $DashboardPort = 15180,
    [int] $OtlpPort = 15181,
    [int] $WebPort = 5180,
    [int] $TimeoutSeconds = 180
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\hosting\vc.Gamer.Hosting.AppHost\vc.Gamer.Hosting.AppHost.csproj'
$exe = Join-Path $root "src\hosting\vc.Gamer.Hosting.AppHost\bin\$Configuration\net11.0\vc.Gamer.Hosting.AppHost.exe"
$log = Join-Path $root 'artifacts\apphost-start.log'
New-Item -ItemType Directory -Force (Split-Path $log) | Out-Null

dotnet build $project -c $Configuration --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'AppHost build failed' }

$env:ASPNETCORE_URLS = "http://localhost:$DashboardPort"
$env:ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL = "http://localhost:$OtlpPort"
$env:ASPIRE_ALLOW_UNSECURED_TRANSPORT = 'true'
$env:ASPNETCORE_ENVIRONMENT = 'Development'

$apphost = Start-Process $exe -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$ok = $false
try {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline -and -not $apphost.HasExited) {
        try {
            $health = Invoke-WebRequest "http://localhost:$WebPort/health" -UseBasicParsing -TimeoutSec 5
            $page = Invoke-WebRequest "http://localhost:$WebPort/" -UseBasicParsing -TimeoutSec 10
            if ($health.StatusCode -eq 200 -and $page.StatusCode -eq 200 -and $page.Content -cmatch '<base href="/">') { $ok = $true; break }
        }
        catch { Start-Sleep -Seconds 2 }
    }
}
finally {
    if (-not $apphost.HasExited) { Stop-Process -Id $apphost.Id }
    $apphost.WaitForExit(30000) | Out-Null
}

Start-Sleep -Seconds 5
$stillUp = $false
try { Invoke-WebRequest "http://localhost:$WebPort/health" -UseBasicParsing -TimeoutSec 3 | Out-Null; $stillUp = $true } catch { }

if (-not $ok) { Write-Error "Web client did not answer within $TimeoutSeconds s. See $log"; exit 1 }
if ($stillUp) { Write-Error 'Web client is still running after the AppHost stopped.'; exit 1 }
Write-Host 'AppHost OK: web client answered /health and the home page; everything stopped.'
