# M-16 (ADR-011): dogrudan veya gecisli, bilinen acikli NuGet paketi varsa hatti durdurur.
# "dotnet list package --vulnerable" acik bulsa da 0 dondurur; bu nedenle JSON ciktisi okunur.
# Once restore yapilmis olmalidir.
param(
    [string]$Solution = 'MeyAkademi.slnx',
    # Betigi sinamak icin: dotnet yerine hazir JSON dosyasi okunur.
    [string]$InputFile
)
$ErrorActionPreference = 'Stop'

if ($InputFile) {
    $json = Get-Content -LiteralPath $InputFile -Raw
}
else {
    $json = (& dotnet list $Solution package --vulnerable --include-transitive --format json) -join "`n"
    if ($LASTEXITCODE -ne 0) { Write-Host $json; throw "dotnet list package basarisiz (cikis kodu $LASTEXITCODE)." }
}

$report = $json | ConvertFrom-Json

$errors = @($report.problems | Where-Object { $_.level -eq 'error' })
if ($errors.Count -gt 0) {
    $errors | ForEach-Object { Write-Host $_.text }
    throw 'Acik denetimi tamamlanamadi.'
}

$projects = @($report.projects)
if (-not $report.projects -or $projects.Count -eq 0) { throw 'Raporda proje yok; denetim gecersiz.' }

$findings = @(foreach ($project in $projects) {
        foreach ($framework in $project.frameworks) {
            foreach ($package in @($framework.topLevelPackages) + @($framework.transitivePackages)) {
                foreach ($vulnerability in $package.vulnerabilities) {
                    "$($package.id) $($package.resolvedVersion) [$($vulnerability.severity)] $($vulnerability.advisoryurl)"
                }
            }
        }
    })

if ($findings.Count -gt 0) {
    $findings | Sort-Object -Unique | ForEach-Object { Write-Host $_ }
    throw 'Bilinen acikli paket var.'
}
Write-Host "Acik denetimi: $($projects.Count) proje, bilinen acikli paket yok."
