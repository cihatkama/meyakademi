# CI hattı, sürümleme ve geri alma

A3 · 17.12.2026 · Durum: hat tanımı yazıldı, **henüz hiçbir CI platformunda çalıştırılmadı**. Depoda uzak depo yok, platform onaylanmadı; GitHub Actions varsayımdır.

Dosyalar: `.github/workflows/ci.yml` (yalnız tetikleme, SDK kurulumu, adım sırası), `deploy/pipeline/` (adımların mantığı). Başka platforma geçişte yalnız iş akışı dosyası yeniden yazılır.

## 1. Adımlar

Pull request'te ve `main` dalına gönderimde çalışır. Üç iş birbirinden bağımsızdır.

| İş | Adım (`-Step`) | Ne yapar | Kırılma koşulu |
|---|---|---|---|
| Derleme ve test | `Transport` | M-11 denetimi | Test dışı dosyada sunucu sertifikası doğrulaması kapatılmış (`Test-SqlTransport.ps1`) |
| | `Restore` | `dotnet restore` | Geri yükleme hatası, NuGetAudit uyarısı |
| | `Format` | `dotnet format --verify-no-changes` | Biçim veya analizör farkı |
| | `Build` | Release derleme, `-warnaserror` | Herhangi bir uyarı |
| | `Vulnerabilities` | `dotnet list package --vulnerable --include-transitive` | Bilinen açıklı paket veya tamamlanamayan denetim |
| | `Test` | `dotnet test --solution MeyAkademi.slnx` (mimari, birim, entegrasyon birlikte) | Kalan test |
| Uçtan uca | `E2E` | Host ve arayüzü yayımlar, Playwright testlerini çalıştırır (Bölüm 3) | Kalan test, yayın veya SQL Server hatası |
| Sır taraması | `Secrets` | gitleaks, git geçmişinin tamamı | Bulgu veya aracın çalışamaması |

M-11 denetimi `docs/`, `*.md`, `tests/`, `*.Tests/`, `*.Testing/` dışındaki, git'in yok saymadığı tüm dosyaları tarar. `Development` yapılandırması da kapsamdadır; geliştirmede gereken ayar depoya değil kullanıcı sırlarına veya ortam değişkenine yazılır.

Arayüz adımı (`ci.ps1 -Step Frontend`, Node.js 26): `npm ci`, lint, tip denetimi, Vitest, derleme,
`npm audit --audit-level=high`. `ci.yml` içinde "Derleme ve test" işinin sonundadır.

## 2. Yerelde çalıştırma

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File deploy/pipeline/ci.ps1 -Step All
```

- `Test` için Docker çalışmalıdır. Testcontainers eksik imajı kendiliğinden indirir.
- `Secrets` için `gitleaks` CLI veya `ghcr.io/gitleaks/gitleaks:v8.30.0` imajı gerekir. İmaj yoksa betik indirmez ve hata verir; indirme için `-AllowImagePull` verilir (önce onay alın).
- Sır taraması yalnız işlenmiş (commit edilmiş) içeriği tarar. ADR-011'deki commit öncesi tarama henüz kurulmadı.

## 3. Uçtan uca testler

`ci.ps1 -Step E2E` (`deploy/pipeline/Test-E2E.ps1`), testler `tests/e2e`. Gerekenler: .NET SDK, Node.js 26, Microsoft Edge, Docker.

1. Host `dotnet publish` ile, arayüz `vite build` ile `tests/e2e/.publish` klasörüne (`wwwroot`) yayımlanır. Kaynak ağacındaki `wwwroot` kullanılmaz.
2. Playwright iki Host süreci başlatır ve kapatır: biri SQL Server'a, diğeri dinlenmeyen bir adrese bağlıdır ("veri tabanı hazır değil" durumu). Portlar boş portlardan seçilir.
3. Projeler: `masaustu` ve `telefon` (360 x 740, dokunmatik). `retries: 0`, `forbidOnly: true`. Erişilebilirlik axe ile WCAG 2.1 A/AA etiketlerine göre denetlenir; bu, elle denetimin yerini tutmaz.

**Tarayıcı.** Tarayıcı indirilmez (`playwright install` çalıştırılmaz). Yerelde ve CI'da kurulu Microsoft Edge kullanılır (`channel: msedge`). `ci.yml` içinde `E2E_BROWSER_CHANNEL: msedge` ayarlıdır; `ubuntu-24.04` çalıştırıcısında Edge'in hazır geldiği bilgisi **doğrulanmadı**, "Tarayıcı denetimi" adımı yoksa işi baştan düşürür. Edge sürümü sabit değildir, çalıştırıcı güncellendikçe değişir. Başka tarayıcı için değişkene kurulu bir Chromium kanalı (ör. `chrome`) verilir.

**SQL Server.**

| Durum | Kullanılan sunucu |
|---|---|
| `deploy/.env` veya `E2E_SQL_PASSWORD` var | Çalışan sunucu (yerelde geliştirme konteyneri, `MeyAkademi` veri tabanı önceden oluşturulmuş olmalı). Adres: `E2E_SQL_SERVER`, yoksa `127.0.0.1,MSSQL_PORT` |
| İkisi de yok (CI) veya `-DisposableSql` | Atılabilir konteyner: rastgele port ve çalışma anında üretilen parola, `init-database.sql`, iş sonunda kimliğiyle silinir. İmaj yoksa yalnız `-AllowImagePull` ile indirilir |

Parola Host'a yalnız ortam değişkeniyle verilir. Testler veri yazmaz (iskelette tablo yoktur).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File deploy/pipeline/ci.ps1 -Step E2E                 # geliştirme konteyneri
powershell -NoProfile -ExecutionPolicy Bypass -File deploy/pipeline/ci.ps1 -Step E2E -DisposableSql  # CI ile aynı yol
```

Yayın bir kez yapıldıktan sonra `tests/e2e` içinde `npx playwright test` de çalışır. CI'da hata olursa rapor ve izler `playwright` artefaktı olarak 7 gün saklanır.

## 4. Sırlar

CI işleri sır kullanmaz; testler ve atılabilir SQL Server parolalarını çalışma anında üretir. Dağıtım eklendiğinde kayıt defteri, sunucu ve veri tabanı sırları platformun gizli deposunda, `production` ortamına bağlı tutulur ve sunucuda Docker secrets (`/run/secrets`) olarak verilir. Sır depoya, iş akışına veya loga yazılmaz.

SQL Server EULA: test ve CI konteynerleri için ürün sahibi onayı 17.12.2026. Canlı ortamı kapsamaz.

## 5. Platform ayarları (uzak depo açılınca, elle)

- `main` korumalı: doğrudan gönderim kapalı, PR ve en az bir inceleme zorunlu, `Derleme ve test` ile `Sır taraması` zorunlu denetim.
- `v*` etiketlerini yalnız yetkili kişiler oluşturabilir.
- `production` ortamı: zorunlu onaylayıcı, başlatan kişi kendi dağıtımını onaylayamaz, yalnız `v*` etiketleri. Özel depoda zorunlu onaylayıcı GitHub planına bağlıdır (**doğrulanmadı**). Plan desteklemiyorsa dağıtım iş akışı kurulmaz; dağıtım yetkili kişi tarafından elle yapılır.
- Eylemler (`actions/*`) şu an ana sürüm etiketiyle çağrılıyor; uzak depo açılınca commit SHA'sına, gitleaks imajı özet (digest) değerine sabitlenir.

## 6. Sürümleme

- Anlamsal sürüm `ANA.KÜÇÜK.YAMA`, git etiketi `vX.Y.Z`. MVP yayınına kadar `0.y.z`.
- ANA: geriye uyumsuz API veya veri değişikliği; KÜÇÜK: yeni özellik; YAMA: hata düzeltmesi.
- Etiket yalnız `main` üzerindeki, CI'ı yeşil commit'e konur. Etiket taşınmaz; düzeltme yeni sürümdür.
- İmaj sürüm etiketiyle yayınlanır, dağıtımda özet (digest) ile çağrılır. `latest` kullanılmaz.

## 7. Yayın notu

Her sürüm için etiket açıklamasına (ve platformun yayın sayfasına) yazılır:

```text
Sürüm vX.Y.Z (tarih)
Yenilikler:
Düzeltmeler:
Güvenlik ve bağımlılık güncellemeleri:
Migration: yok | modül, migration adı, veri kaybı riski, inceleyen
Yapılandırma ve sır değişiklikleri (yalnız adlar):
Geri alınacak sürüm ve imaj özeti:
Bilinen sorunlar:
```

Yayın notuna kişisel veri ve sır değeri yazılmaz.

## 8. Dağıtım ve geri alma

Otomatik canlı dağıtım yoktur; bugün hiçbir dağıtım iş akışı yoktur. Her canlı dağıtım insan onayıyla başlar.

Dağıtım sırası (ADR-010, mimari Bölüm 14):

1. Yayın notunu ve geri alınacak sürümü onayla (1. insan onayı).
2. Yedek al ve doğrulandığını kontrol et.
3. Migration varsa ayrı adım olarak uygula (Bölüm 9; 2. insan onayı).
4. `app` imajını güncelle.
5. `/health/ready` ve duman testini denetle; başarısızsa geri al.

Geri alma:

1. Geri alma kararını ve nedenini kaydet.
2. `app` hizmetini yayın notundaki önceki imaj özetiyle yeniden başlat.
3. Şema geri alınmaz; migration'lar önceki uygulama sürümüyle uyumlu yazılır.
4. `/health/ready` ve duman testini yinele.
5. Veri bozulduysa yedekten dönüş ayrı bir karardır: yedekten sonraki veriler kaybolur, ürün sahibi onayı gerekir. Dönüşten sonra anonimleştirme işi yeniden çalışmalıdır (mimari Bölüm 9).

## 9. Migration adımı (ilk migration ile eklenecek)

Henüz migration yoktur; hatta adım eklenmedi. Eklendiğinde:

- CI: modül başına idempotent SQL betiği üretilir, veri tabanı mühendisi inceler; modül başına `efbundle` üretilir.
- Dağıtım: uygulamadan ayrı, ayrıca onaylanan adım; `migrator` `app_migrator` hesabıyla çalışır. Uygulama açılışta migration çalıştırmaz.
- Geri dönüş planı her migration için yayın notunda yazılır: önce yedek, genişlet/daralt yaklaşımı, veri kaybettiren adım ayrı sürümde.
- Yarıda kalırsa `app` güncellenmez; hangi modüllerin uygulandığı `{schema}.__EFMigrationsHistory` tablolarından belirlenir.

## 10. Eklenecekler

| Konu | Koşul |
|---|---|
| Arayüz: lisans dökümü | Henüz betik yok |
| Uçtan uca: kritik yolculuklar (giriş ve TOTP, içe aktarma, deneme, optik, yayın, karne) | İlgili modüller (A4) |
| İmaj derleme ve yayınlama | `app` ve `migrator` Dockerfile'ları, kayıt defteri |
| İmaj taraması (M-16) | Aracın seçilmesi (ADR-011; platform mühendisi) |
| Migration betiği ve paketi | İlk migration |
| Kabul ölçütü-test izlenebilirlik denetimi | Test stratejisi Bölüm 1 |
| Aylık bağımlılık güncellemesi | Uzak depo |
| Dağıtım iş akışı (elle tetiklenen, onaylı) | İmaj, canlı ortam ve platform onayı |
