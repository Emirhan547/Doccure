[CmdletBinding()]
param(
    [switch] $Build
)

$ErrorActionPreference = 'Stop'
$solutionRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location $solutionRoot

if (-not (Test-Path '.env')) {
    throw 'Solution root .env was not found. Copy .env.example to .env and fill required values.'
}

$requiredMigrations = @(
    '.\Services\Appointment\Doccure.Appointment.Infrastructure\Persistence\Migrations',
    '.\Services\Identity\Doccure.IdentityService\Migrations',
    '.\Services\Market\Doccure.MarketService\Migrations',
    '.\Services\Order\Doccure.OrderService\Migrations',
    '.\Services\Patient\Doccure.PatientService\Migrations',
    '.\Services\Pharmacy\Doccure.PharmacyService\Migrations',
    '.\Services\Prescription\Doccure.PrescriptionService\Migrations',
    '.\Services\Queue\Doccure.QueueService\Migrations',
    '.\Services\Search\Doccure.SearchService\Migrations'
)

$missing = @()
foreach ($directory in $requiredMigrations) {
    $hasMigration = (Test-Path $directory) -and
        (@(Get-ChildItem -Path $directory -Filter '*_InitialCreate.cs' -File -ErrorAction SilentlyContinue).Count -gt 0)
    if (-not $hasMigration) {
        $missing += $directory
    }
}

if ($missing.Count -gt 0) {
    Write-Host 'Initial migrations are missing. Generate them first:' -ForegroundColor Yellow
    Write-Host '  .\tools\Generate-InitialMigrations.ps1'
    $missing | ForEach-Object { Write-Host "  - $_" }
    throw 'Docker startup was cancelled because DatabaseInitialization__Mode is Migrate.'
}

$identitySeedRoles = $false
foreach ($line in Get-Content '.env') {
    if ($line -match '^\s*IDENTITY_SEED_ROLES\s*=\s*(true|false)\s*$') {
        $identitySeedRoles = ($Matches[1] -eq 'true')
    }
}
if (-not $identitySeedRoles) {
    Write-Warning 'IDENTITY_SEED_ROLES is not true in .env. Admin, Doctor and Patient roles will not be seeded on first startup.'
}

Write-Host 'Validating Docker Compose configuration...' -ForegroundColor Cyan
& docker compose --env-file .env config --quiet
if ($LASTEXITCODE -ne 0) { throw 'Docker Compose configuration validation failed.' }

$upArguments = @('compose', '--env-file', '.env', 'up', '-d')
if ($Build) { $upArguments += '--build' }

Write-Host 'Starting Doccure infrastructure, microservices and Gateway...' -ForegroundColor Cyan
& docker @upArguments
if ($LASTEXITCODE -ne 0) { throw 'Docker Compose could not start the Doccure stack.' }

Write-Host "`nCurrent container status:" -ForegroundColor Green
& docker compose --env-file .env ps
