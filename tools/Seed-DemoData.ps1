[CmdletBinding()]
param(
    [int]$HealthTimeoutSeconds = 240
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$ProjectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $ProjectRoot

if (-not (Test-Path (Join-Path $ProjectRoot '.env'))) {
    throw 'Project root .env file was not found. Create/configure .env before running demo seeding.'
}
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    throw 'Docker CLI was not found. Start Docker Desktop and ensure docker is available in PATH.'
}

$ComposeArgs = @(
    'compose', '--env-file', '.env',
    '-f', 'compose.yaml',
    '-f', 'compose.demo-seed.override.yaml'
)

function Invoke-DockerCompose {
    param([Parameter(Mandatory = $true)][string[]]$CommandArguments)

    $allArguments = $ComposeArgs + $CommandArguments
    & docker @allArguments
    if ($LASTEXITCODE -ne 0) {
        throw "Docker Compose command failed: docker compose $($CommandArguments -join ' ')"
    }
}

function Get-EnvValue {
    param([Parameter(Mandatory = $true)][string]$Name)

    $line = Get-Content (Join-Path $ProjectRoot '.env') |
        Where-Object { $_ -match "^\s*$([regex]::Escape($Name))\s*=" } |
        Select-Object -First 1

    if (-not $line) { return $null }

    $value = ($line -split '=', 2)[1].Trim()
    if (($value.StartsWith('"') -and $value.EndsWith('"')) -or
        ($value.StartsWith("'") -and $value.EndsWith("'"))) {
        $value = $value.Substring(1, $value.Length - 2)
    }

    return $value
}

function Get-ComposeContainerId {
    param([Parameter(Mandatory = $true)][string]$ServiceName)

    # Windows PowerShell 5.1 can mishandle positional arguments appended after
    # array splatting. Build the complete argument list before invoking Docker.
    $composePsArguments = $ComposeArgs + @('ps', '-q', $ServiceName)
    $composePsOutput = & docker @composePsArguments 2>$null
    $composeExitCode = $LASTEXITCODE
    $containerId = $null

    if ($composeExitCode -eq 0) {
        $containerId = $composePsOutput |
            Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) } |
            Select-Object -First 1
    }

    # Include stopped containers so the health-wait function can report their
    # actual state instead of failing with a misleading "container not found".
    if ([string]::IsNullOrWhiteSpace([string]$containerId)) {
        $composePsAllArguments = $ComposeArgs + @('ps', '-a', '-q', $ServiceName)
        $composePsAllOutput = & docker @composePsAllArguments 2>$null
        if ($LASTEXITCODE -eq 0) {
            $containerId = $composePsAllOutput |
                Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) } |
                Select-Object -First 1
        }
    }

    # Last-resort lookup through Compose labels. This also handles Compose CLI
    # differences where `compose ps -q` returns no ID despite an existing stack.
    if ([string]::IsNullOrWhiteSpace([string]$containerId)) {
        $labelFilter = "label=com.docker.compose.service=$ServiceName"
        $dockerPsOutput = & docker ps -aq --filter $labelFilter 2>$null
        if ($LASTEXITCODE -eq 0) {
            $containerId = $dockerPsOutput |
                Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) } |
                Select-Object -First 1
        }
    }

    if ([string]::IsNullOrWhiteSpace([string]$containerId)) {
        Write-Host "Could not resolve container for Compose service '$ServiceName'. Current Compose containers:" -ForegroundColor Red
        $psListArguments = $ComposeArgs + @('ps', '-a')
        & docker @psListArguments
        throw "Could not find a container for Compose service '$ServiceName'. Check the service name and Docker Compose project."
    }

    return ([string]$containerId).Trim()
}

function Wait-ComposeServiceHealthy {
    param(
        [Parameter(Mandatory = $true)][string]$ServiceName,
        [int]$TimeoutSeconds = 240
    )

    $containerId = Get-ComposeContainerId -ServiceName $ServiceName
    $timer = [Diagnostics.Stopwatch]::StartNew()

    do {
        $healthOutput = & docker inspect --format '{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}' $containerId 2>$null
        if ($LASTEXITCODE -eq 0) {
            $health = ([string]($healthOutput | Select-Object -First 1)).Trim()
            if ($health -eq 'healthy') {
                Write-Host "  [OK] $ServiceName is healthy" -ForegroundColor Green
                return
            }
            if ($health -eq 'running') {
                # All current services expose health checks, but this keeps the
                # runner compatible with a future service without one.
                Start-Sleep -Seconds 5
                $secondOutput = & docker inspect --format '{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}' $containerId 2>$null
                $secondHealth = ([string]($secondOutput | Select-Object -First 1)).Trim()
                if ($secondHealth -eq 'running') {
                    Write-Host "  [OK] $ServiceName is running" -ForegroundColor Green
                    return
                }
            }
        }
        Start-Sleep -Seconds 3
    } while ($timer.Elapsed.TotalSeconds -lt $TimeoutSeconds)

    throw "Timed out waiting for '$ServiceName'. Last container state: $health"
}

Write-Host ''
Write-Host 'DOCCURE - SYNTHETIC DEMO DATA SEED' -ForegroundColor Cyan
Write-Host 'This operation adds fictional demo records. It does not delete or reset existing data.' -ForegroundColor Yellow
Write-Host ''

$saPassword = Get-EnvValue -Name 'MSSQL_SA_PASSWORD'
if ([string]::IsNullOrWhiteSpace($saPassword)) {
    throw 'MSSQL_SA_PASSWORD is missing from .env.'
}

Write-Host '[1/6] Building services with demo account/profile seeders...' -ForegroundColor Cyan
Invoke-DockerCompose -CommandArguments @('build', 'identity-service', 'patient-service', 'branch-service', 'doctor-service', 'search-service')

Write-Host '[2/6] Starting the complete stack with demo seeding enabled...' -ForegroundColor Cyan
Invoke-DockerCompose -CommandArguments @('up', '-d')

Write-Host '[3/6] Waiting for infrastructure and application services...' -ForegroundColor Cyan
$servicesToWait = @(
    'sqlserver', 'mongodb', 'redis', 'rabbitmq', 'elasticsearch', 'seq',
    'identity-service', 'patient-service', 'branch-service', 'doctor-service',
    'appointment-service', 'prescription-service', 'pharmacy-service',
    'market-service', 'order-service', 'queue-service', 'review-service', 'search-service'
)
foreach ($service in $servicesToWait) {
    Wait-ComposeServiceHealthy -ServiceName $service -TimeoutSeconds $HealthTimeoutSeconds
}

Write-Host '[4/6] Running relational demo dataset (appointments, prescriptions, inventory, shop, orders and queues)...' -ForegroundColor Cyan
$sqlContainerId = Get-ComposeContainerId -ServiceName 'sqlserver'
$sqlSeedPath = Join-Path $ProjectRoot 'Database/DemoData/seed-demo-data.sql'
if (-not (Test-Path $sqlSeedPath)) { throw "SQL seed script not found: $sqlSeedPath" }
& docker cp $sqlSeedPath (('{0}:/tmp/seed-demo-data.sql' -f $sqlContainerId))
if ($LASTEXITCODE -ne 0) { throw 'Could not copy SQL demo seed file into SQL Server container.' }
Invoke-DockerCompose -CommandArguments @(
    'exec', '-T', 'sqlserver',
    '/opt/mssql-tools18/bin/sqlcmd', '-S', 'localhost', '-U', 'sa', '-P', $saPassword,
    '-C', '-b', '-i', '/tmp/seed-demo-data.sql'
)

Write-Host '[5/6] Seeding fictional doctor reviews into MongoDB...' -ForegroundColor Cyan
$mongoContainerId = Get-ComposeContainerId -ServiceName 'mongodb'
$reviewSeedPath = Join-Path $ProjectRoot 'Database/DemoData/seed-reviews.js'
if (-not (Test-Path $reviewSeedPath)) { throw "Mongo review seed file not found: $reviewSeedPath" }
& docker cp $reviewSeedPath (('{0}:/tmp/seed-reviews.js' -f $mongoContainerId))
if ($LASTEXITCODE -ne 0) { throw 'Could not copy MongoDB review seed file into MongoDB container.' }
Invoke-DockerCompose -CommandArguments @('exec', '-T', 'mongodb', 'mongosh', '--quiet', '--file', '/tmp/seed-reviews.js')

Write-Host '[6/6] Demo data seeding completed.' -ForegroundColor Cyan
Write-Host ''
Write-Host 'Seeded dataset:' -ForegroundColor Green
Write-Host '  - 5 branches and 10 doctor profiles (existing seeders; existing records preserved)'
Write-Host '  - 10 Doctor Identity accounts (existing accounts/passwords preserved)'
Write-Host '  - 15 additional Patient accounts and Patient profiles'
Write-Host '  - 39 appointments with details and doctor schedule records'
Write-Host '  - 15 demo prescription records for completed appointments'
Write-Host '  - 20 pharmacy inventory items and 20 patient-shop products'
Write-Host '  - 7 patient orders with 14 order lines'
Write-Host '  - 8 clinic queue entries plus appointment read-model projections'
Write-Host '  - 24 fictional doctor reviews'
Write-Host ''
Write-Host 'New demo account passwords are listed in Database/DemoData/README.md.' -ForegroundColor Yellow
Write-Host 'Existing users (including Mert and Ahmet) keep their current passwords.' -ForegroundColor Yellow
Write-Host 'No database, volume, existing user, or existing appointment was reset.' -ForegroundColor Green
