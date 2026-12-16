# M-11 (ADR-003): test disi dosyalarda SQL sunucu sertifikasini dogrulamayi kapatan ayar varsa hatti durdurur.
# Kapsam: git'in izledigi ve yok saymadigi dosyalar. Haric: docs/, *.md, tests/, *.Tests/, *.Testing/.
# Eslesen satirin icerigi yazilmaz (baglanti dizesi parola icerebilir).
param([Parameter(Mandatory)][string]$Root)
$ErrorActionPreference = 'Stop'

$pattern = 'trust\s*server\s*certificate["'']?\s*[=:]\s*["'']?(true|yes|1)\b'
$excluded = '^(docs|tests)/|\.md$|(^|/)[^/]+\.(Tests|Testing)/'

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$files = & git -C $Root -c core.quotepath=off ls-files --cached --others --exclude-standard
if ($LASTEXITCODE -ne 0) { throw 'git ls-files basarisiz.' }

$scanned = 0
$findings = @()
foreach ($file in $files) {
    if ($file -match $excluded) { continue }
    $path = Join-Path $Root $file
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }  # silinmis ama henuz islenmemis
    $scanned++
    $findings += @(Select-String -LiteralPath $path -Pattern $pattern |
        ForEach-Object { "$($file):$($_.LineNumber)" })
}

if ($scanned -eq 0) { throw 'Taranacak dosya bulunamadi; denetim gecersiz.' }
if ($findings.Count -gt 0) {
    $findings | ForEach-Object { Write-Host "M-11 ihlali: $_" }
    throw "M-11: test disi $($findings.Count) satirda sunucu sertifikasi dogrulamasi kapatilmis."
}
Write-Host "M-11: $scanned dosya tarandi, ihlal yok."
