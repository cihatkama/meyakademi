# Sir taramasi (ADR-011): gitleaks CLI varsa o, yoksa konteyner imaji. Git gecmisinin tamami taranir;
# islenmemis dosyalar taranmaz. CI'da depo tam gecmisle (sig olmayan) alinmalidir.
param(
    [Parameter(Mandatory)][string]$Root,
    [switch]$AllowImagePull,
    # Surum yukseltmesi bilincli yapilir.
    [string]$Image = 'ghcr.io/gitleaks/gitleaks:v8.30.0'
)
$ErrorActionPreference = 'Stop'

$shallow = & git -C $Root rev-parse --is-shallow-repository
if ($LASTEXITCODE -ne 0) { throw 'git deposu okunamadi.' }
if ($shallow -eq 'true') { throw 'Sig klon: sir taramasi icin tam gecmis gerekir.' }

if (Get-Command gitleaks -ErrorAction SilentlyContinue) {
    & gitleaks git --redact --no-banner $Root
}
else {
    $pull = if ($AllowImagePull) { 'missing' } else { 'never' }
    & docker run --rm "--pull=$pull" -v "$($Root):/repo:ro" $Image git --redact --no-banner /repo
}
if ($LASTEXITCODE -ne 0) { throw "Sir taramasi basarisiz (cikis kodu $LASTEXITCODE): bulgu var veya gitleaks calisamadi." }
