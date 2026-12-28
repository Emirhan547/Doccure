[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$solutionRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location $solutionRoot

function Invoke-DotNet {
    param(
        [Parameter(Mandatory = $true)]
        [string[]] $Arguments,
        [Parameter(Mandatory = $true)]
        [string] $Step
    )

    Write-Host "`n== $Step ==" -ForegroundColor Cyan
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Command failed (exit code $LASTEXITCODE): dotnet $($Arguments -join ' ')"
    }
}

$envFile = Join-Path $solutionRoot '.env'
if (-not (Test-Path $envFile)) {
    throw 'Solution root .env was not found. Copy .env.example to .env and fill the required values first.'
}

$sqlPassword = $null
foreach ($line in Get-Content -Path $envFile) {
    if ($line -match '^\s*MSSQL_SA_PASSWORD\s*=(.*)$') {
        $sqlPassword = $Matches[1].Trim()
        if (($sqlPassword.StartsWith('"') -and $sqlPassword.EndsWith('"')) -or
            ($sqlPassword.StartsWith("'") -and $sqlPassword.EndsWith("'"))) {
            $sqlPassword = $sqlPassword.Substring(1, $sqlPassword.Length - 2)
        }
        break
    }
}

if ([string]::IsNullOrWhiteSpace($sqlPassword) -or $sqlPassword.StartsWith('CHANGE_ME')) {
    throw 'MSSQL_SA_PASSWORD is missing or still contains a CHANGE_ME placeholder in .env.'
}

# The design-time factories use this only to configure UseSqlServer while EF
# generates migration source files. No database connection is opened here.
$env:MSSQL_SA_PASSWORD = $sqlPassword
$env:DOCCURE_SQLSERVER_HOST = 'localhost,14330'

$sdkList = (& dotnet --list-sdks) -join "`n"
if ($LASTEXITCODE -ne 0 -or $sdkList -notmatch '(^|\n)11\.') {
    throw 'The .NET 11 SDK is required because Doccure projects target net11.0.'
}

Invoke-DotNet -Arguments @('tool', 'restore') -Step 'Restore local .NET tools'
Invoke-DotNet -Arguments @('restore', '.\Doccure.slnx') -Step 'Restore solution NuGet packages'

$migrations = @(
    [pscustomobject]@{
        Name = 'AppointmentDbContext'
        Project = '.\Services\Appointment\Doccure.Appointment.Infrastructure\Doccure.Appointment.Infrastructure.csproj'
        Startup = '.\Services\Appointment\Doccure.AppointmentService\Doccure.AppointmentService.csproj'
        Context = 'Doccure.Appointment.Infrastructure.Persistence.AppointmentDbContext'
        Output = 'Persistence/Migrations'
    },
    [pscustomobject]@{
        Name = 'DoccureContext'
        Project = '.\Services\Identity\Doccure.IdentityService\Doccure.IdentityService.csproj'
        Startup = '.\Services\Identity\Doccure.IdentityService\Doccure.IdentityService.csproj'
        Context = 'Doccure.IdentityService.Context.DoccureContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'MarketContext'
        Project = '.\Services\Market\Doccure.MarketService\Doccure.MarketService.csproj'
        Startup = '.\Services\Market\Doccure.MarketService\Doccure.MarketService.csproj'
        Context = 'Doccure.MarketService.Context.MarketContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'OrderContext'
        Project = '.\Services\Order\Doccure.OrderService\Doccure.OrderService.csproj'
        Startup = '.\Services\Order\Doccure.OrderService\Doccure.OrderService.csproj'
        Context = 'Doccure.OrderService.Context.OrderContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'PatientContext'
        Project = '.\Services\Patient\Doccure.PatientService\Doccure.PatientService.csproj'
        Startup = '.\Services\Patient\Doccure.PatientService\Doccure.PatientService.csproj'
        Context = 'Doccure.PatientService.Context.PatientContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'PharmacyContext'
        Project = '.\Services\Pharmacy\Doccure.PharmacyService\Doccure.PharmacyService.csproj'
        Startup = '.\Services\Pharmacy\Doccure.PharmacyService\Doccure.PharmacyService.csproj'
        Context = 'Doccure.PharmacyService.Context.PharmacyContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'PrescriptionContext'
        Project = '.\Services\Prescription\Doccure.PrescriptionService\Doccure.PrescriptionService.csproj'
        Startup = '.\Services\Prescription\Doccure.PrescriptionService\Doccure.PrescriptionService.csproj'
        Context = 'Doccure.PrescriptionService.Context.PrescriptionContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'QueueContext'
        Project = '.\Services\Queue\Doccure.QueueService\Doccure.QueueService.csproj'
        Startup = '.\Services\Queue\Doccure.QueueService\Doccure.QueueService.csproj'
        Context = 'Doccure.QueueService.Context.QueueContext'
        Output = 'Migrations'
    },
    [pscustomobject]@{
        Name = 'SearchDbContext'
        Project = '.\Services\Search\Doccure.SearchService\Doccure.SearchService.csproj'
        Startup = '.\Services\Search\Doccure.SearchService\Doccure.SearchService.csproj'
        Context = 'Doccure.SearchService.Context.SearchDbContext'
        Output = 'Migrations'
    }
)

$created = 0
$skipped = 0
foreach ($migration in $migrations) {
    $projectDirectory = Split-Path -Parent $migration.Project
    $migrationDirectory = Join-Path $projectDirectory $migration.Output

    if (Test-Path $migrationDirectory) {
        $existingMigrationFiles = @(Get-ChildItem -Path $migrationDirectory -Filter '*.cs' -File -ErrorAction SilentlyContinue)
        if ($existingMigrationFiles.Count -gt 0) {
            Write-Host "Skipping $($migration.Name): migration source files already exist in $migrationDirectory" -ForegroundColor Yellow
            $skipped++
            continue
        }
    }

    $arguments = @(
        'ef', 'migrations', 'add', 'InitialCreate',
        '--project', $migration.Project,
        '--startup-project', $migration.Startup,
        '--context', $migration.Context,
        '--output-dir', $migration.Output
    )

    Invoke-DotNet -Arguments $arguments -Step "Create InitialCreate for $($migration.Name)"
    $created++
}

Write-Host "`nMigration generation complete. Created: $created; skipped because source migrations already existed: $skipped." -ForegroundColor Green
Write-Host 'Review and keep the generated Migrations folders in source control. Do not delete them when clearing Docker containers or database volumes.' -ForegroundColor Yellow
