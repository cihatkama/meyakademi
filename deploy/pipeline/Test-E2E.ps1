# Uctan uca testler (Playwright, tests/e2e). Arayuz ve Host yayimlanir, testler kurulu tarayiciyla calisir.
# Tarayici indirilmez. Dosya ASCII tutulur.
# SQL Server: E2E_SQL_PASSWORD veya deploy/.env varsa o sunucu kullanilir; yoksa (CI) ya da
# -DisposableSql verilirse atilabilir bir konteyner acilir ve sonunda kimligiyle silinir.
param(
    [Parameter(Mandatory)][string]$Root,
    [switch]$DisposableSql,
    # SQL Server imaji yerelde yoksa indirilmesine izin verir.
    [switch]$AllowImagePull,
    [string]$Image = 'mcr.microsoft.com/mssql/server:2025-latest'
)
$ErrorActionPreference = 'Stop'

$e2e = Join-Path $Root 'tests/e2e'
$frontend = Join-Path $Root 'src/frontend'
$publish = Join-Path $e2e '.publish'

function Invoke-Tool([string]$Tool, [string[]]$Arguments) {
    Write-Host "> $Tool $Arguments"
    & $Tool @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Tool $($Arguments[0]) basarisiz (cikis kodu $LASTEXITCODE)." }
}

function New-Password {
    $bytes = New-Object byte[] 24
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
    # Buyuk, kucuk harf, rakam ve sembol kosulu sabit ekle saglanir.
    return ([BitConverter]::ToString($bytes) -replace '-', '') + 'aZ-9'
}

# Parola komut satirina yazilmaz: sqlcmd konteynerdeki degiskeni okur.
$sqlcmd = 'SQLCMDPASSWORD=$MSSQL_SA_PASSWORD /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -l 3'

function Start-DisposableSql {
    $pull = if ($AllowImagePull) { 'missing' } else { 'never' }
    $password = New-Password
    $env:MSSQL_SA_PASSWORD = $password
    try {
        # ACCEPT_EULA: test ve CI konteynerleri icin urun sahibi onayi 17.12.2026 (canli ortam haric).
        $id = & docker run -d "--pull=$pull" -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD -e MSSQL_PID=DeveloperStandard `
            -e MSSQL_COLLATION=Latin1_General_100_CI_AS_SC -e MSSQL_MEMORY_LIMIT_MB=2048 `
            -p 127.0.0.1::1433 -v "$(Join-Path $Root 'deploy/sql'):/opt/mey/sql:ro" $Image
        if ($LASTEXITCODE -ne 0) { throw 'Atilabilir SQL Server konteyneri baslatilamadi.' }
    }
    finally { Remove-Item Env:MSSQL_SA_PASSWORD }
    return @{ Id = "$id".Trim(); Password = $password }
}

function Initialize-DisposableSql([string]$Id) {
    # Hazir olana kadar zaman asimli yoklama. Hazir degilken stderr beklenir.
    $deadline = (Get-Date).AddSeconds(150)
    while ($true) {
        $previous = $ErrorActionPreference
        $ErrorActionPreference = 'Continue'
        & docker exec $Id sh -c "$sqlcmd -Q 'SELECT 1'" *> $null
        $ready = $LASTEXITCODE -eq 0
        $ErrorActionPreference = $previous
        if ($ready) { break }
        if ((Get-Date) -gt $deadline) { throw 'SQL Server 150 sn icinde hazir olmadi.' }
        Start-Sleep -Seconds 2  # yoklama araligi
    }
    & docker exec $Id sh -c "$sqlcmd -I -f 65001 -v DbName=MeyAkademi -i /opt/mey/sql/init-database.sql"
    if ($LASTEXITCODE -ne 0) { throw 'Veri tabani olusturulamadi.' }
}

$container = $null
$saved = @{ Password = $env:E2E_SQL_PASSWORD; Server = $env:E2E_SQL_SERVER }
try {
    # Arayuz: kuruluysa yeniden kurulmaz (CI'da her zaman kurulur).
    Push-Location $frontend
    try {
        if (-not (Test-Path 'node_modules')) { Invoke-Tool npm @('ci') }
    }
    finally { Pop-Location }

    # Yayin: Host + arayuz derlemesi ayni klasorde (ADR-009). Kaynak agacindaki wwwroot'a yazilmaz.
    if (Test-Path $publish) { Remove-Item -Recurse -Force $publish }
    Invoke-Tool dotnet @('publish', (Join-Path $Root 'src/backend/Host/MeyAkademi.Host'),
        '--configuration', 'Release', '--output', $publish)
    Push-Location $frontend
    try {
        Invoke-Tool npm @('run', 'build', '--', '--outDir', (Join-Path $publish 'wwwroot'), '--emptyOutDir')
    }
    finally { Pop-Location }

    if ($DisposableSql -or (-not $env:E2E_SQL_PASSWORD -and -not (Test-Path (Join-Path $Root 'deploy/.env')))) {
        $container = Start-DisposableSql
        Initialize-DisposableSql $container.Id
        $mapping = @(& docker port $container.Id 1433/tcp)[0]
        if ($LASTEXITCODE -ne 0 -or -not $mapping) { throw 'Konteyner portu okunamadi.' }
        $env:E2E_SQL_SERVER = "127.0.0.1,$($mapping.Split(':')[-1])"
        $env:E2E_SQL_PASSWORD = $container.Password
        Write-Host "Atilabilir SQL Server: $($container.Id.Substring(0, 12)) ($($env:E2E_SQL_SERVER))"
    }

    Push-Location $e2e
    try {
        Invoke-Tool npm @('ci')
        Invoke-Tool npm @('test')
    }
    finally { Pop-Location }
}
finally {
    $env:E2E_SQL_PASSWORD = $saved.Password
    $env:E2E_SQL_SERVER = $saved.Server
    if ($container) {
        & docker rm -f -v $container.Id | Out-Null
        Write-Host "Atilabilir SQL Server silindi: $($container.Id.Substring(0, 12))"
    }
}
