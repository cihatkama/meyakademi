# CI adimlari. Platforma bagli degildir; yerelde ve her CI urununde ayni betik calisir.
# Windows PowerShell 5.1 ve PowerShell 7 ile calisir. Dosya ASCII tutulur.
#   powershell -NoProfile -ExecutionPolicy Bypass -File deploy/pipeline/ci.ps1 -Step All
param(
    [ValidateSet('All', 'Transport', 'Restore', 'Format', 'Build', 'Vulnerabilities', 'Test', 'Frontend', 'E2E', 'Secrets')]
    [string[]]$Step = 'All',
    # Secrets ve E2E adimlari: imaj (gitleaks, SQL Server) yerelde yoksa indirilmesine izin verir.
    [switch]$AllowImagePull,
    # Yalniz E2E adimi: deploy/.env olsa da atilabilir SQL Server konteyneri kullanilir.
    [switch]$DisposableSql
)
$ErrorActionPreference = 'Stop'

$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$solution = 'MeyAkademi.slnx'

function Invoke-Dotnet {
    Write-Host "> dotnet $args"
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($args[0]) basarisiz (cikis kodu $LASTEXITCODE)." }
}

if ($Step -contains 'All') {
    $Step = 'Transport', 'Restore', 'Format', 'Build', 'Vulnerabilities', 'Test', 'Frontend', 'E2E', 'Secrets'
}

# global.json (SDK ve test kosucusu) calisma dizininden okunur.
Push-Location $root
try {
    foreach ($current in $Step) {
        Write-Host "=== $current"
        switch ($current) {
            'Transport' { & (Join-Path $PSScriptRoot 'Test-SqlTransport.ps1') -Root $root }
            'Restore' { Invoke-Dotnet restore $solution }
            'Format' { Invoke-Dotnet format $solution --verify-no-changes --no-restore }
            'Build' { Invoke-Dotnet build $solution --configuration Release --no-restore -warnaserror }
            'Vulnerabilities' { & (Join-Path $PSScriptRoot 'Test-VulnerablePackages.ps1') -Solution $solution }
            # Build adimindan sonra calisir. Testcontainers icin Docker gerekir.
            'Test' { Invoke-Dotnet test --solution $solution --configuration Release --no-build }
            # Node.js 26 ve npm gerekir.
            'Frontend' {
                Push-Location (Join-Path $root 'src/frontend')
                try {
                    foreach ($command in 'ci', 'run lint', 'run typecheck', 'test', 'run build', 'audit --audit-level=high') {
                        Write-Host "> npm $command"
                        & npm $command.Split(' ')
                        if ($LASTEXITCODE -ne 0) { throw "npm $command basarisiz (cikis kodu $LASTEXITCODE)." }
                    }
                }
                finally { Pop-Location }
            }
            # Node.js 26, .NET SDK, kurulu Microsoft Edge ve SQL Server (Docker) gerekir.
            'E2E' {
                & (Join-Path $PSScriptRoot 'Test-E2E.ps1') -Root $root -DisposableSql:$DisposableSql -AllowImagePull:$AllowImagePull
            }
            'Secrets' { & (Join-Path $PSScriptRoot 'Test-Secrets.ps1') -Root $root -AllowImagePull:$AllowImagePull }
        }
    }
}
finally {
    Pop-Location
}
