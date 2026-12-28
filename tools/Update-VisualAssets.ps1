[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$EnvPath = Join-Path $ProjectRoot '.env'
$SqlPath = Join-Path $ProjectRoot 'Database/DemoData/update-product-image-paths.sql'

if (-not (Test-Path $EnvPath)) {
    throw "Project .env file was not found: $EnvPath"
}
if (-not (Test-Path $SqlPath)) {
    throw "Product image path SQL was not found: $SqlPath"
}

Push-Location $ProjectRoot
try {
    $composePrefix = @(
        '--env-file', '.env',
        '-f', 'compose.yaml',
        '-f', 'compose.demo-seed.override.yaml'
    )

    $dockerComposePrefix = @('compose') + $composePrefix

    Write-Host '[1/4] Building Branch, Doctor and Search services with demo image refresh enabled...' -ForegroundColor Cyan
    $buildArgs = $dockerComposePrefix + @('build', 'branch-service', 'doctor-service', 'search-service')
    & docker @buildArgs
    if ($LASTEXITCODE -ne 0) { throw 'Docker Compose build failed. No database records were changed by this step.' }

    Write-Host '[2/4] Recreating image-seeding services...' -ForegroundColor Cyan
    $upArgs = $dockerComposePrefix + @('up', '-d', '--force-recreate', 'branch-service', 'doctor-service', 'search-service', 'market-service')
    & docker @upArgs
    if ($LASTEXITCODE -ne 0) { throw 'Docker Compose service recreation failed. Check service logs before continuing.' }

    Write-Host '[3/4] Updating only product ImageUrl values in DoccureMarketDb...' -ForegroundColor Cyan
    $passwordLine = Get-Content $EnvPath | Where-Object { $_ -match '^\s*MSSQL_SA_PASSWORD=' } | Select-Object -First 1
    if (-not $passwordLine) { throw 'MSSQL_SA_PASSWORD was not found in .env.' }
    $saPassword = ($passwordLine -split '=', 2)[1].Trim().Trim('"').Trim("'")
    if ([string]::IsNullOrWhiteSpace($saPassword) -or $saPassword -eq 'CHANGE_ME') {
        throw 'MSSQL_SA_PASSWORD is empty or still uses the CHANGE_ME placeholder.'
    }

    $psArgs = $dockerComposePrefix + @('ps', '-q', 'sqlserver')
    $sqlContainer = (& docker @psArgs | Select-Object -First 1)
    if ([string]::IsNullOrWhiteSpace($sqlContainer)) {
        throw 'SQL Server container is not running. Start the SQL Server service and rerun this script.'
    }

    & docker cp $SqlPath "${sqlContainer}:/tmp/update-product-image-paths.sql"
    if ($LASTEXITCODE -ne 0) { throw 'Could not copy the product image SQL file into the SQL Server container.' }

    $sqlArgs = @(
        'exec', '-T', 'sqlserver',
        '/opt/mssql-tools18/bin/sqlcmd',
        '-S', 'localhost', '-U', 'sa', '-P', $saPassword,
        '-C', '-d', 'master', '-i', '/tmp/update-product-image-paths.sql', '-b'
    )
    $execArgs = $dockerComposePrefix + $sqlArgs
    & docker @execArgs
    if ($LASTEXITCODE -ne 0) { throw 'Product image path update failed. Product rows were not intentionally deleted or recreated.' }

    Write-Host '[4/4] Invalidating only MarketService product cache keys...' -ForegroundColor Cyan
    $redisPsArgs = $dockerComposePrefix + @('ps', '-q', 'redis')
    $redisContainer = (& docker @redisPsArgs | Select-Object -First 1)
    if (-not [string]::IsNullOrWhiteSpace($redisContainer)) {
        $productCacheKeys = @(& docker exec $redisContainer redis-cli --scan --pattern 'market:products:*')
        if ($LASTEXITCODE -ne 0) { throw 'Could not scan Redis product cache keys.' }
        if ($productCacheKeys.Count -gt 0) {
            & docker exec $redisContainer redis-cli DEL @productCacheKeys | Out-Null
            if ($LASTEXITCODE -ne 0) { throw 'Could not invalidate Redis product cache keys.' }
        }
    }

    Write-Host '[Done] Rebuild/restart Doccure.WebUI in Visual Studio and hard-refresh the browser (Ctrl+F5).' -ForegroundColor Green
    Write-Host 'No users, appointments, prescriptions, orders, inventory or product IDs were deleted.' -ForegroundColor Green
}
finally {
    $saPassword = $null
    Pop-Location
}
