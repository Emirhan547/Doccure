[CmdletBinding()]
param(
    [int]$HealthTimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$ProjectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $ProjectRoot

if (-not (Test-Path (Join-Path $ProjectRoot '.env'))) { throw 'Project root .env was not found.' }
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) { throw 'Docker CLI was not found. Start Docker Desktop first.' }

Write-Host ''
Write-Host 'DOCCURE - CLEAN AND RESEED LOCAL DATASET' -ForegroundColor Cyan
Write-Host 'This removes local application users (except roles), patient/appointment/prescription/order/queue data, products, medicines, branch/doctor/review records, caches and search index.' -ForegroundColor Yellow
Write-Host 'SQL databases are backed up to .\backups first; Mongo collections are copied to a timestamped backup database.' -ForegroundColor Yellow
Write-Host 'Docker volumes and EF migration history are NOT deleted.' -ForegroundColor Green
$confirmation = Read-Host "To continue, type exactly RESET DOCCURE DATA"
if ($confirmation -cne 'RESET DOCCURE DATA') { throw 'Reset cancelled. No data was changed.' }

$ComposeArgs = @('compose', '--env-file', '.env', '-f', 'compose.yaml', '-f', 'compose.demo-seed.override.yaml')
$Stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$BackupDir = Join-Path $ProjectRoot ("backups\doccure-clean-reset-$Stamp")
New-Item -ItemType Directory -Path $BackupDir -Force | Out-Null

function Invoke-Compose {
    param([Parameter(Mandatory=$true)][string[]]$Arguments)
    $all = $ComposeArgs + $Arguments
    & docker @all
    if ($LASTEXITCODE -ne 0) { throw "Docker Compose operation failed (exit $LASTEXITCODE). Arguments were suppressed to avoid leaking secrets." }
}

function Invoke-ComposeCapture {
    param([Parameter(Mandatory=$true)][string[]]$Arguments)
    $all = $ComposeArgs + $Arguments
    $result = & docker @all
    if ($LASTEXITCODE -ne 0) { throw "Docker Compose query failed (exit $LASTEXITCODE)." }
    return $result
}

function Get-EnvValue {
    param([string]$Name)
    $line = Get-Content (Join-Path $ProjectRoot '.env') | Where-Object { $_ -match "^\s*$([regex]::Escape($Name))\s*=" } | Select-Object -First 1
    if (-not $line) { return $null }
    $value = ($line -split '=', 2)[1].Trim()
    if (($value.StartsWith('"') -and $value.EndsWith('"')) -or ($value.StartsWith("'") -and $value.EndsWith("'"))) { $value = $value.Substring(1, $value.Length - 2) }
    return $value
}

function Get-ContainerId {
    param([string]$ServiceName)
    $ids = Invoke-ComposeCapture -Arguments @('ps', '-q', $ServiceName)
    $id = $ids | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) } | Select-Object -First 1
    if ([string]::IsNullOrWhiteSpace([string]$id)) {
        $ids = Invoke-ComposeCapture -Arguments @('ps', '-a', '-q', $ServiceName)
        $id = $ids | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) } | Select-Object -First 1
    }
    if ([string]::IsNullOrWhiteSpace([string]$id)) { throw "Could not find Compose container for service '$ServiceName'." }
    return ([string]$id).Trim()
}

function Wait-ServiceHealthy {
    param([string]$ServiceName, [int]$TimeoutSeconds)
    $id = Get-ContainerId -ServiceName $ServiceName
    $timer = [Diagnostics.Stopwatch]::StartNew()
    do {
        $state = & docker inspect --format '{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}' $id 2>$null
        if ($LASTEXITCODE -eq 0) {
            $health = ([string]($state | Select-Object -First 1)).Trim()
            if ($health -eq 'healthy' -or $health -eq 'running') { Write-Host "  [OK] $ServiceName ($health)" -ForegroundColor Green; return }
            if ($health -eq 'exited' -or $health -eq 'dead') { throw "Service '$ServiceName' stopped unexpectedly. Check docker compose logs $ServiceName." }
        }
        Start-Sleep -Seconds 3
    } while ($timer.Elapsed.TotalSeconds -lt $TimeoutSeconds)
    throw "Timed out waiting for service '$ServiceName'."
}

function Copy-FileToContainer {
    param([string]$ServiceName, [string]$LocalPath, [string]$ContainerPath)
    $id = Get-ContainerId -ServiceName $ServiceName
    & docker cp $LocalPath ("{0}:{1}" -f $id, $ContainerPath)
    if ($LASTEXITCODE -ne 0) { throw "Could not copy $LocalPath to service $ServiceName." }
}

$saPassword = Get-EnvValue -Name 'MSSQL_SA_PASSWORD'
if ([string]::IsNullOrWhiteSpace($saPassword)) { throw 'MSSQL_SA_PASSWORD is missing from .env.' }

Write-Host '[1/9] Building updated seed-enabled services...' -ForegroundColor Cyan
Invoke-Compose -Arguments @('build', 'identity-service', 'patient-service', 'branch-service', 'doctor-service', 'search-service')

Write-Host '[2/9] Stopping application services; database and infrastructure containers remain running...' -ForegroundColor Cyan
$appServices = @('gateway','appointment-service','branch-service','doctor-service','identity-service','market-service','order-service','patient-service','pharmacy-service','prescription-service','queue-service','review-service','search-service')
Invoke-Compose -Arguments (@('stop') + $appServices)

Write-Host '[3/9] Creating SQL Server backups...' -ForegroundColor Cyan
$sqlId = Get-ContainerId -ServiceName 'sqlserver'
$dbNames = @('DoccureIdentityDb','DoccurePatientDb','DoccureAppointmentDb','DoccurePrescriptionDb','PharmacyDb','DoccureMarketDb','DoccureOrderDb','DoccureQueueDb','DoccureSearchDb')
$backupSql = New-Object System.Collections.Generic.List[string]
foreach ($dbName in $dbNames) {
    $backupFile = "doccure-$dbName-$Stamp.bak"
    $backupSql.Add("BACKUP DATABASE [$dbName] TO DISK = N'/var/opt/mssql/data/$backupFile' WITH COPY_ONLY, INIT, STATS=5;")
}
$backupSqlPath = Join-Path $BackupDir 'backup-databases.sql'
[System.IO.File]::WriteAllLines($backupSqlPath, $backupSql, [System.Text.UTF8Encoding]::new($false))
Copy-FileToContainer -ServiceName 'sqlserver' -LocalPath $backupSqlPath -ContainerPath '/tmp/backup-databases.sql'
Invoke-Compose -Arguments @('exec','-T','sqlserver','/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-P',$saPassword,'-C','-b','-i','/tmp/backup-databases.sql')
foreach ($dbName in $dbNames) {
    $backupFile = "doccure-$dbName-$Stamp.bak"
    & docker cp ("{0}:/var/opt/mssql/data/{1}" -f $sqlId, $backupFile) (Join-Path $BackupDir $backupFile)
    if ($LASTEXITCODE -ne 0) { throw "SQL backup '$dbName' was created but could not be copied to $BackupDir." }
}

Write-Host '[4/9] Backing up MongoDB collections, then resetting local search/cache/broker state...' -ForegroundColor Cyan
$mongoScriptPath = Join-Path $ProjectRoot 'Database/DemoData/reset-mongo.js'
$mongoText = Get-Content $mongoScriptPath -Raw
$mongoBackupName = "DoccureBackup_$Stamp" -replace '[^A-Za-z0-9_]', '_'
$mongoText = $mongoText.Replace('__BACKUP_DATABASE_NAME__', $mongoBackupName)
$tempMongoScript = Join-Path $BackupDir 'reset-mongo.js'
[System.IO.File]::WriteAllText($tempMongoScript, $mongoText, [System.Text.UTF8Encoding]::new($false))
Copy-FileToContainer -ServiceName 'mongodb' -LocalPath $tempMongoScript -ContainerPath '/tmp/reset-mongo.js'
Invoke-Compose -Arguments @('exec','-T','mongodb','mongosh','--quiet','--file','/tmp/reset-mongo.js')
Invoke-Compose -Arguments @('exec','-T','redis','redis-cli','FLUSHDB')

# Purge old integration events so stale appointment/order events cannot repopulate freshly reset read models.
# Some RabbitMQ CLI versions emit the column label `name` even when the vhost has no queues.
# Treat that header (and empty output) as an empty queue list rather than trying to purge a queue literally named `name`.
$queueNames = @(Invoke-ComposeCapture -Arguments @('exec','-T','rabbitmq','rabbitmqctl','list_queues','-q','name'))
$purgedQueueCount = 0
foreach ($queueName in $queueNames) {
    $q = ([string]$queueName).Trim()
    if ([string]::IsNullOrWhiteSpace($q) -or $q -ieq 'name') { continue }

    Invoke-Compose -Arguments @('exec','-T','rabbitmq','rabbitmqctl','purge_queue',$q)
    $purgedQueueCount++
}
if ($purgedQueueCount -eq 0) {
    Write-Host '  [INFO] RabbitMQ returned no application queues to purge; continuing.' -ForegroundColor Yellow
} else {
    Write-Host "  [OK] Purged $purgedQueueCount RabbitMQ queues." -ForegroundColor Green
}
try {
    Invoke-WebRequest -Uri 'http://localhost:9200/doctors-v2' -Method Delete -UseBasicParsing -ErrorAction Stop | Out-Null
    Write-Host '  [OK] Elasticsearch doctors-v2 index removed.' -ForegroundColor Green
} catch {
    Write-Host '  [INFO] Elasticsearch index did not exist or was unavailable; SearchService will rebuild it.' -ForegroundColor Yellow
}

Write-Host '[5/9] Resetting SQL business records and Identity accounts...' -ForegroundColor Cyan
$resetSqlPath = Join-Path $ProjectRoot 'Database/DemoData/reset-demo-data.sql'
Copy-FileToContainer -ServiceName 'sqlserver' -LocalPath $resetSqlPath -ContainerPath '/tmp/reset-demo-data.sql'
Invoke-Compose -Arguments @('exec','-T','sqlserver','/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-P',$saPassword,'-C','-b','-i','/tmp/reset-demo-data.sql')

Write-Host '[6/9] Starting the full stack with fresh seeders enabled...' -ForegroundColor Cyan
Invoke-Compose -Arguments @('up','-d')
$services = @('sqlserver','mongodb','redis','rabbitmq','elasticsearch','seq','identity-service','patient-service','branch-service','doctor-service','appointment-service','prescription-service','pharmacy-service','market-service','order-service','queue-service','review-service','search-service','gateway')
foreach ($service in $services) { Wait-ServiceHealthy -ServiceName $service -TimeoutSeconds $HealthTimeoutSeconds }

Write-Host '[7/9] Seeding relational records and MongoDB reviews...' -ForegroundColor Cyan
$sqlSeedPath = Join-Path $ProjectRoot 'Database/DemoData/seed-demo-data.sql'
Copy-FileToContainer -ServiceName 'sqlserver' -LocalPath $sqlSeedPath -ContainerPath '/tmp/seed-demo-data.sql'
Invoke-Compose -Arguments @('exec','-T','sqlserver','/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-P',$saPassword,'-C','-b','-i','/tmp/seed-demo-data.sql')
$reviewSeedPath = Join-Path $ProjectRoot 'Database/DemoData/seed-reviews.js'
Copy-FileToContainer -ServiceName 'mongodb' -LocalPath $reviewSeedPath -ContainerPath '/tmp/seed-reviews.js'
Invoke-Compose -Arguments @('exec','-T','mongodb','mongosh','--quiet','--file','/tmp/seed-reviews.js')
$mongoVerifyPath = Join-Path $ProjectRoot 'Database/DemoData/verify-mongo.js'
Copy-FileToContainer -ServiceName 'mongodb' -LocalPath $mongoVerifyPath -ContainerPath '/tmp/verify-mongo.js'
Invoke-Compose -Arguments @('exec','-T','mongodb','mongosh','--quiet','--file','/tmp/verify-mongo.js')

Write-Host '[8/9] Seeding realistic patient shopping carts in Redis...' -ForegroundColor Cyan
$cartSeedPath = Join-Path $ProjectRoot 'Database/DemoData/seed-carts.sql'
Copy-FileToContainer -ServiceName 'sqlserver' -LocalPath $cartSeedPath -ContainerPath '/tmp/seed-carts.sql'
$cartRows = Invoke-ComposeCapture -Arguments @('exec','-T','sqlserver','/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-P',$saPassword,'-C','-b','-h','-1','-W','-s','|','-i','/tmp/seed-carts.sql')
$cartGroups = @{}
$cartLines = @($cartRows | ForEach-Object { ([string]$_) -split "`r?`n" })
foreach ($cartLine in $cartLines) {
    $line = ([string]$cartLine).Trim()
    if ([string]::IsNullOrWhiteSpace($line) -or $line -notmatch '^\d+\|') { continue }
    $parts = $line.Split('|')
    if ($parts.Length -ne 5) { throw "Unexpected cart seed row: $line" }
    $patientId = [int]$parts[0]
    if (-not $cartGroups.ContainsKey($patientId)) {
        $cartGroups[$patientId] = New-Object 'System.Collections.Generic.List[object]'
    }
    $cartGroups[$patientId].Add([pscustomobject][ordered]@{
        ProductId = [int]$parts[1]
        ProductName = $parts[2]
        Price = [decimal]::Parse($parts[3], [System.Globalization.CultureInfo]::InvariantCulture)
        Quantity = [int]$parts[4]
    })
}
if ($cartGroups.Count -ne 15) { throw "Expected 15 patient carts, but only $($cartGroups.Count) were resolved." }
$cartItemCount = 0
foreach ($items in $cartGroups.Values) { $cartItemCount += $items.Count }
if ($cartItemCount -lt 45) { throw "Expected at least 45 cart items, but only $cartItemCount were resolved." }
foreach ($patientId in $cartGroups.Keys) {
    $cartJson = ConvertTo-Json -InputObject @($cartGroups[$patientId].ToArray()) -Depth 4 -Compress
    Invoke-Compose -Arguments @('exec','-T','redis','redis-cli','SET',"cart:$patientId",$cartJson)
    Invoke-Compose -Arguments @('exec','-T','redis','redis-cli','SET',"cart-version:$patientId",'1')
}
Write-Host "  [OK] $($cartGroups.Count) patient carts seeded with $cartItemCount cart items." -ForegroundColor Green

Write-Host '[9/9] Verifying seeded SQL records...' -ForegroundColor Cyan
$verifyPath = Join-Path $ProjectRoot 'Database/DemoData/verify-demo-data.sql'
Copy-FileToContainer -ServiceName 'sqlserver' -LocalPath $verifyPath -ContainerPath '/tmp/verify-demo-data.sql'
Invoke-Compose -Arguments @('exec','-T','sqlserver','/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-P',$saPassword,'-C','-b','-i','/tmp/verify-demo-data.sql')
try {
    $elasticCount = Invoke-RestMethod -Uri 'http://localhost:9200/doctors-v2/_count' -Method Get -TimeoutSec 20
    if ([int]$elasticCount.count -lt 15) { throw "Elasticsearch index contains only $($elasticCount.count) doctor documents." }
    Write-Host "  [OK] Elasticsearch doctors-v2 contains $($elasticCount.count) documents." -ForegroundColor Green
} catch {
    throw "Elasticsearch doctor index verification failed: $($_.Exception.Message)"
}

Write-Host ''
Write-Host 'CLEAN RESEED COMPLETED.' -ForegroundColor Green
Write-Host "SQL backups: $BackupDir" -ForegroundColor Green
Write-Host "Mongo logical backup database: $mongoBackupName (same Mongo volume)." -ForegroundColor Green
Write-Host '10 branches, 15 doctors, 15 patients, 45 appointments, 18 prescriptions, 20 pharmacy items, 20 shop products, 15 orders, 15 queue entries, 15 Redis carts (45 items) and 30 reviews are expected.' -ForegroundColor Green
Write-Host 'Demo accounts are recreated by IdentityService. Passwords are configured in .env or the local demo override.' -ForegroundColor Yellow
Write-Host 'All clinical content is fictional test content and must not be used for real patient care.' -ForegroundColor Yellow
