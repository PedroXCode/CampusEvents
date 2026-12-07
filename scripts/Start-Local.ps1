# Run from an ordinary PowerShell session after installing .NET 10 and SQL Server LocalDB.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
$project = 'src/CampusEvents'
function Check-Exit { if ($LASTEXITCODE -ne 0) { throw "Command failed ($LASTEXITCODE). See console output." } }
dotnet --info; Check-Exit
sqllocaldb start MSSQLLocalDB; Check-Exit
dotnet dev-certs https --trust; Check-Exit
dotnet tool restore; Check-Exit
dotnet restore CampusEvents.slnx; Check-Exit
dotnet build CampusEvents.slnx --no-restore; Check-Exit
Write-Host 'Use new fictional email accounts. Passwords need 8+ characters, upper/lowercase and digits.'
$organizer = Read-Host 'Organizer email (example: organizer@example.test)'
$admin = Read-Host 'Administrator email (example: admin@example.test)'
if (-not $organizer -or -not $admin -or $organizer -eq $admin) { throw 'Two different emails are required.' }
function Read-Private([string]$Prompt) {
    $secure = Read-Host $Prompt -AsSecureString
    $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) } finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
}
$organizerPassword = Read-Private 'Organizer private password'
$adminPassword = Read-Private 'Administrator private password'
try {
    $settings = @{
        'SeedAccounts:Enabled' = 'true'
        'SeedAccounts:Organizer:Email' = $organizer
        'SeedAccounts:Organizer:Password' = $organizerPassword
        'SeedAccounts:Administrator:Email' = $admin
        'SeedAccounts:Administrator:Password' = $adminPassword
    } | ConvertTo-Json -Compress
    $settings | dotnet user-secrets set --project $project; Check-Exit
} finally { Remove-Variable organizerPassword,adminPassword,settings -ErrorAction SilentlyContinue }
Write-Host 'Applying reviewed migrations to configured Development database only. Confirm this is your authorized disposable local database.'
$confirm = Read-Host 'Type LOCAL to proceed'
if ($confirm -cne 'LOCAL') { throw 'Stopped before schema update.' }
dotnet ef database update --project $project --startup-project $project -- --environment Development; Check-Exit
dotnet run --project $project
