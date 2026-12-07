$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
function Invoke-Step([scriptblock]$Step) { & $Step; if ($LASTEXITCODE -ne 0) { throw "A verification command failed ($LASTEXITCODE)." } }
Invoke-Step { dotnet --info }
Invoke-Step { dotnet tool restore }
Invoke-Step { dotnet restore CampusEvents.slnx }
Invoke-Step { dotnet build CampusEvents.slnx -c Release --no-restore }
Invoke-Step { dotnet test CampusEvents.slnx -c Release --no-build --logger 'trx;LogFileName=CemsLocal.trx' --results-directory test-results }
Invoke-Step { dotnet publish src/CampusEvents -c Release --no-build -o artifacts/Release }
Write-Host 'Local commands completed. Record observed results in RTM.MD; this does not verify Azure.'
