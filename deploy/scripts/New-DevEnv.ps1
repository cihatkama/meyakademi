# deploy/.env dosyasini rastgele parolayla uretir. Var olan dosyanin uzerine yazmaz.
param(
    # SQL Server EULA kabulu; yalniz gelistirme ortami icin.
    [switch]$AcceptEula
)
$ErrorActionPreference = 'Stop'
if (-not $AcceptEula) { throw 'SQL Server EULA kabulu icin -AcceptEula verin.' }

$path = Join-Path (Split-Path $PSScriptRoot -Parent) '.env'
if (Test-Path $path) { Write-Host "Zaten var, degistirilmedi: $path"; return }

$chars = 'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789-_'
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$byte = New-Object byte[] 1
$limit = 256 - (256 % $chars.Length)   # modulo sapmasini onler
do {
    $password = ''
    while ($password.Length -lt 32) {
        $rng.GetBytes($byte)
        if ($byte[0] -lt $limit) { $password += $chars[$byte[0] % $chars.Length] }
    }
} until ($password -cmatch '[A-Z]' -and $password -cmatch '[a-z]' -and $password -match '[0-9]' -and $password -match '[-_]')

$lines = @('ACCEPT_EULA=Y', "MSSQL_SA_PASSWORD=$password", 'MSSQL_PORT=1433')
[System.IO.File]::WriteAllLines($path, $lines)
Write-Host "Olusturuldu: $path"
