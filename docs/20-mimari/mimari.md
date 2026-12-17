# Mimari

A2-01 · 16.12.2026 · Durum: K2 onayı bekliyor · A2-06'da tutarlılık düzeltmeleri ve güvenlik bulguları (M-03..M-16, K2'ye bağlı olanlar hariç) işlendi · K3 incelemesinde (17.12.2026) Bölüm 6 istek hattı ve Bölüm 13 manifest güncellendi

Girdiler: `docs/surec-tanimi.md`, `docs/10-analiz/gereksinimler.md`, `docs/30-tasarim/ekran-akislari.md`, `docs/50-guvenlik/veri-envanteri-ve-ilk-analiz.md`, `docs/00-yonetim/acik-sorular.md`.
Kararların gerekçesi `adr/` altındadır (Bölüm 16). Yeni modülün sunması gerekenler `modul-sozlesmesi.md`'dedir. Veri modeli ve API ayrıntısı sistem analistinindir (`veri-modeli/`, `api/`).

## 1. İlkeler

1. Modüler monolit: tek dağıtım birimi, tek veri tabanı, modül başına bir şema ve bir DbContext (ADR-001, ADR-003).
2. Modülün içini yalnız modül bilir. Dışarıya yalnız `Contracts` projesi açılır: sorgu arayüzleri, olaylar, izin kodları.
3. Varsayılan ret: her uç nokta bir izin ister; kayıt düzeyi kapsam sorguda uygulanır (ADR-006).
4. Platformun hazır bileşeni varsa paket eklenmez. Kullanılabilecek paketler ADR-011'dedir; listede olmayan paket ADR değişikliği ister.
5. Ölçüm göstermeden önbellek, mesaj kuyruğu, ayrı servis veya ek katman eklenmez. Repository, MediatR benzeri aracı ve nesne eşleyici kullanılmaz.

## 2. Bileşenler

```mermaid
flowchart LR
    B[Tarayıcı / telefon] -->|HTTPS| P[Ters vekil<br/>TLS, HSTS]
    P -->|iç ağ| H[Uygulama konteyneri<br/>ASP.NET Core Host<br/>modüller + arka plan işleri<br/>SPA statik dosyaları]
    H -->|TLS, modül başına DB kullanıcısı| S[(SQL Server 2025 Standard<br/>tek veri tabanı, modül şemaları)]
    M[Migrator<br/>tek seferlik] -->|migration hesabı| S
    S -->|şifreli yedek| Y[Yedek birimi<br/>+ kurum dışı kopya]
```

| Bileşen | Görev |
|---|---|
| Ters vekil | TLS sonlandırma, HSTS, sertifika yenileme. Yalnız 443 (ve sertifika için 80) dışa açık. |
| Host | Tek ASP.NET Core süreci. Modülleri kaydeder, uç noktaları eşler, SPA dosyalarını sunar, arka plan işlerini çalıştırır. İş kuralı içermez. |
| Modüller | Bölüm 3. Her biri kendi uç noktaları, DbContext'i, olay işleyicileri ve işleriyle. |
| BuildingBlocks | Modüllerin ortak altyapısı: modül kaydı, izin politikası, ProblemDetails, sayfalama, outbox/inbox, denetim yakalama, güvenli dosya okuma, `ICurrentUser`. İş kuralı içermez. |
| SQL Server | Tek veri tabanı. Şema, harmanlama ve hesaplar Bölüm 10. |
| Migrator | Dağıtımda, uygulamadan önce, modül başına EF Core migration paketini migration hesabıyla çalıştırır. |

## 3. Modüller

| Modül | `IModule.Name` | Şema | Sahip olduğu veri ve işlev | Kapatılabilir |
|---|---|---|---|---|
| Kimlik ve Yetki | `identity` | `iam` | Kullanıcı, rol, oturum, TOTP, yedek kod, parola, hesap açma/kapama, `/me` | Hayır |
| Denetim | `audit` | `audit` | Denetim kayıtları, süzme ekranı | Hayır |
| Akademik Yapı | `academics` | `academics` | Akademik yıl, dönem, alan, şube, ders, konu ve kazanım ağacı, öğretmen ders/şube ataması | Hayır |
| Öğrenci | `students` | `students` | Öğrenci, tür, durum, alan ve şube geçmişi, rehber ataması, içe aktarma, saklama süresi ve anonimleştirme işi, veri dökümü | Hayır |
| Sınav ve Not | `assessment` | `assessment` | Sınav yapısı, deneme, kitapçık, cevap anahtarı, kazanım eşlemesi, optik biçim ve aktarım, sonuç ve durum akışı, düzeltme geçmişi, yazılı notu | Evet |
| Analitik | `analytics` | `analytics` | Puan katsayıları, hedef bölüm kataloğu ve taban verisi, öğrencinin hedef bölüm seçimi (ADR-012), hesaplanmış sonuç özetleri, sıralama, konu/kazanım, madde, çeldirici, KR-20, karne okuma modeli | Evet |
| Raporlama | `reporting` | yok | Karne, şube ve kurum raporunun PDF/Excel çıktısı. Tablo tutmaz; çıktı anlık üretilir (E-13). | Evet |

`identity` şeması yerine `iam` seçildi: `IDENTITY` T-SQL ayrılmış sözcüğüdür.

Sahiplik kararları:

- **Rehber ataması (REQ-AKD-07) Öğrenci modülündedir.** Şube üyeliği Öğrenci'de tutulur; atamayı Akademik Yapı'ya koymak Akademik → Öğrenci bağımlılığı ve döngü yaratır. Gereksinim numarası değişmez.
- **Katsayı, hedef bölüm kataloğu ve taban verisi** (REQ-ANL-03, 06) ile **öğrencinin hedef bölüm seçimi** (REQ-OGR-03) Analitik'tedir (ADR-012). Seçim Öğrenci'de olsaydı, Öğrenci modülü hedef bölümü Analitik'e soramadığı için (Analitik → Öğrenci yönü var) seçimi doğrulayamazdı. Gereksinim numarası değişmez.
- **Öğrenci adı, soyadı ve numarası yalnız Öğrenci modülünde saklanır.** Diğer modüller `StudentId` tutar, adı gösterim anında `IStudentQueries` ile toplu alır. İki istisna vardır: Kimlik'teki öğrenci kullanıcı adı (V-06) ve Sınav'daki optik satırın okunan numarası. İkisi de `students.student-anonymized` olayını işler.
- **Sınav anındaki şube ve alan** sonuçla birlikte Sınav modülünde anlık kopya olarak saklanır. Geçmiş sonuç sonradan değişen şubeden etkilenmez (REQ-OGR-06) ve öğretmen kapsamı Sınav'ın kendi tablosunda uygulanır.

### 3.1 İzinli bağımlılıklar

Senkron çağrı (sorgu veya komut arayüzü) yalnız tablodaki yönde yapılır; senkron grafik döngüsüzdür. Olay aboneliği ters yönde olabilir; yayımlayan aboneyi bilmez. Değişiklik ADR ister.

Tablo, mimari testlerin (`modul-sozlesmesi.md` Bölüm 5) verisidir ve testte aynen tutulur:

- **Senkron sütunu**: `IModule.DependsOn` bu sütunla aynı olmalıdır. Modül, başka modülün Contracts'ındaki sorgu ve komut arayüzlerini yalnız bu sütundaki modüllerden kullanabilir (MT-11).
- **Olay sütunu**: Abone, olay tipine erişmek için yayımlayanın Contracts projesine referans verir. Bu referansla yalnız olay tipleri kullanılabilir (MT-11). Olay sütunu `DependsOn`'a girmez ve senkron grafiğe katılmaz.
- **İzinli proje referansları** iki sütundaki modüllerin birleşimidir (MT-01). Örnek: Identity, `students.student-left` olayını işlediği için `Students.Contracts`'a referans verir, ama `IStudentQueries`'i kullanamaz.

| Modül | Senkron çağırabildiği Contracts | Abone olduğu olaylar |
|---|---|---|
| Identity | — | `students.student-left`, `students.student-anonymized` |
| Academics | Identity | — |
| Students | Academics, Identity | — |
| Assessment | Academics, Students | `students.student-anonymized` |
| Analytics | Assessment, Students, Academics | `assessment.results-published`, `assessment.results-corrected`, `students.student-anonymized` |
| Reporting | Analytics, Assessment, Students, Academics | — |
| Audit | Identity, Students | denetim kaydı mesajı (tüm modüller), `students.student-anonymized` |

Kimse Audit'e senkron bağımlı değildir: modüller denetim kaydını BuildingBlocks üzerinden yazar (Bölüm 9). Denetim kaydı mesajı BuildingBlocks tipidir; modül Contracts referansı gerektirmez.

Arayüzlerin bağlayıcı listesi ve imzaları sistem analistinin `api/moduller-arasi.md` belgesindedir. Arayüz türleri ve yeni arayüzlerin kuralları Bölüm 5.1'de ve ADR-002'dedir.

### 3.2 Olaylar (MVP)

| Olay | Yayımlayan | Ne zaman | Yük |
|---|---|---|---|
| `students.student-left.v1` | Students | Ayrılış kaydedilince | StudentId, ayrılış tarihi |
| `students.student-anonymized.v1` | Students | Öğrenci kişisel alanları anonimleştirilince | StudentId |
| `assessment.results-published.v1` | Assessment | Deneme yayınlanınca | ExamId |
| `assessment.results-corrected.v1` | Assessment | Öğrenci düzeltmesi, anahtar düzeltmesi, soru iptali, geç form | ExamId, CorrectionId, etkilenen StudentId listesi (boşsa tümü) |

Olay yükünde kişisel veri (ad, numara, serbest metin) taşınmaz; yalnız kimlik, tarih ve sayı.

## 4. Çözüm ve proje yapısı

Kök ad alanı ve proje öneki `MeyAkademi`. Ad alanı proje adıyla aynıdır.

```text
MeyAkademi.slnx
global.json                         .NET 10 SDK sabitlenir (rollForward: latestFeature)
Directory.Build.props               ortak derleme ayarları
Directory.Packages.props            merkezi paket sürümleri
.editorconfig                       analizör önem düzeyleri
BannedSymbols.txt                   yasaklı API'ler (MT-12)
src/backend/
  Host/MeyAkademi.Host/             Program.cs, modül kataloğu, wwwroot (SPA çıktısı)
  BuildingBlocks/
    MeyAkademi.BuildingBlocks.Contracts/   yalnız BCL; IIntegrationEvent, olay adı özniteliği, PagedResult
    MeyAkademi.BuildingBlocks/             ASP.NET Core + EF Core ortak altyapı
    MeyAkademi.BuildingBlocks.Tests/       ortak altyapının testleri: modül kaydı, yetki hattı, ProblemDetails, SQL hata eşleme, sağlık uçları (sahte modülle, Host üzerinden)
    MeyAkademi.BuildingBlocks.Testing/     Testcontainers fikstürü, test istemcisi, sentetik kullanıcı (ilk modülle eklenir)
  Modules/<Modul>/
    MeyAkademi.<Modul>.Contracts/   public: sorgu arayüzleri, DTO, olaylar, izin kodları
    MeyAkademi.<Modul>/             internal: uç noktalar, iş kuralı, DbContext, migration, işleyiciler (istek/yanıt tipleri public, ADR-008)
    MeyAkademi.<Modul>.Tests/       birim ve modül entegrasyon testleri
src/frontend/                       Vite + React + TypeScript (Bölüm 13)
tests/
  architecture/MeyAkademi.ArchitectureTests/
  integration/MeyAkademi.IntegrationTests/   modüller arası API testleri (test mühendisi)
  e2e/  load/  security/  seed/
deploy/                             compose, database, pipeline
```

Referans kuralları (`modul-sozlesmesi.md` Bölüm 5, MT-01..03):

| Proje | Referans verebilir |
|---|---|
| `BuildingBlocks.Contracts` | Hiçbir proje |
| `BuildingBlocks` | `BuildingBlocks.Contracts` |
| `<Modul>.Contracts` | `BuildingBlocks.Contracts` |
| `<Modul>` | Kendi Contracts'ı, `BuildingBlocks`, bu belgenin Bölüm 3.1 tablosunda iki sütundan birinde adı geçen modüllerin Contracts'ı |
| `Host` | `BuildingBlocks`, tüm modül projeleri |
| `<Modul>.Tests` | Kendi modülü, `Host`, `BuildingBlocks.Testing` |
| `BuildingBlocks.Tests` | `BuildingBlocks`, `Host` (modül projesi yok; sahte `IModule` kullanır) |

Modül projesi içi düzen (katman projesi yok; özellik klasörleri):

```text
MeyAkademi.Assessment/
  AssessmentModule.cs        IModule; derlemedeki tek public sınıf
  Features/<Ozellik>/        uç nokta + işleyici (internal) + istek/yanıt tipleri (üst düzey public record/enum, MT-04, MT-18)
  Domain/                    davranışlı varlıklar, kurallar
  Data/                      DbContext, IEntityTypeConfiguration'lar, Migrations/
  Integration/               Contracts arayüz uygulamaları, olay işleyicileri
  Jobs/                      arka plan işleri (varsa)
  Resources/Messages.resx    Türkçe metinler
```

`Directory.Build.props` zorunlu ayarları: `TargetFramework=net10.0`, `Nullable=enable`, `TreatWarningsAsErrors=true`, `ImplicitUsings=enable`, `InvariantGlobalization=false`, `ManagePackageVersionsCentrally=true`, `NuGetAudit=true`, `NuGetAuditMode=all`, `NuGetAuditLevel=low` (açıklı paket derlemeyi kırar; ADR-011, M-16), `Microsoft.CodeAnalysis.BannedApiAnalyzers` tüm projelerde. `.editorconfig` kültür kurallarını hata yapar: CA1304, CA1305, CA1307, CA1309, CA1310, CA1311 (kod değerinde invariant, kullanıcı metninde `tr-TR`).

## 5. Modüller arası iletişim

Ayrıntı ve gerekçe: ADR-002.

### 5.1 Sorgu arayüzleri

- Contracts'ta `interface` ve `sealed record` DTO olarak tanımlanır; uygulaması modülde `internal`dır ve DI'ya kaydedilir.
- Yalnız okur. Async ve `CancellationToken` alır. Toplu çalışır (kimlik listesi alır), N+1 çağrı yaratmaz. Yalnız gereken alanları döner, EF varlığı dönmez.
- Dört tür vardır; tür adın sonekinden anlaşılır (ayrıntı ADR-002):

| Tür | Ad | Kural | MVP |
|---|---|---|---|
| Kullanıcı sorgusu | `I<Ad>Queries` | Sahibi modül `ICurrentUser` ile kapsam, durum ve gizleme kurallarını uygular; kapsam dışı kayıt dönmez | `IStudentQueries`, `ITeachingScopeQueries`, `IReportQueries`, `IExamPreviewQueries` |
| Referans sorgusu | `I<Ad>CatalogQueries` | Kapsamsız; yalnız kişisel olmayan yapı verisi (kimlik, kod, ad); kullanıcı kapsamını belirlemek için kullanılmaz | `IAcademicCatalogQueries` |
| Sistem sorgusu | `I<Ad>SystemQueries` | Kapsamsız; yalnız `Integration/` ve `Jobs/` kullanır (MT-15) | `IResultSystemQueries` |
| Komut | açık ad | İstisnadır; işlemi sahibi modül doğrular | `IAccountProvisioning` (hesap açma, `DeactivateAsync`) |

- **`IReportQueries`**: Raporlama karneyi ve grup raporlarını Analitik'ten alır. Küçük grup gizleme ve öğretmen kapsamı Analitik'te bir kez uygulanır (REQ-RPR-04). Kapsam dışı veya hazır olmayan rapor için `null` döner. Dışa aktarma denetim kaydını Raporlama yazar.
- **`IExamPreviewQueries`**: Analitik'in madde analizi önizlemesi içindir. Assessment, denemenin `Verified` durumda olmasını ve kullanıcıda `assessment.answer-keys.manage` iznini kendisi denetler. Önizleme sonucu saklanmaz, okuma modeline ve outbox'a yazılmaz (T-10). Anahtar erişimi denetimini Analitik uç noktası yazar.
- **`IAcademicCatalogQueries`**: Şube, alan, ders ve kazanım adları ile kodlarını gösterim ve içe aktarma doğrulaması için verir. ÖĞT kapsamı `ITeachingScopeQueries`'ten alınır.
- Ayrılışta Students, `IAccountProvisioning.DeactivateAsync`'i senkron çağırır; `students.student-left` olayı yedektir (M-13).

### 5.2 Olaylar (outbox/inbox, süreç içi)

1. Yayımlayan, iş değişikliğiyle aynı `SaveChanges` içinde olayı kendi şemasındaki outbox tablosuna yazar (`db.Publish(evt)`).
2. Host'taki dağıtıcı (BackgroundService) her modülün outbox'ını yaklaşık 1 saniyede bir okur ve olayı kayıtlı işleyicilere verir.
3. İşleyici, işini ve inbox kaydını (mesaj kimliği + işleyici adı) abone modülün şemasında tek işlemde yazar. Aynı mesaj ikinci kez işlenmez.
4. Hata alan teslim artan beklemeyle yeniden denenir; 10 denemeden sonra "başarısız" işaretlenir, hata loglanır ve sağlık denetimi "degraded" döner. Başarısız işaretli olay için elle yeniden oynatma komutu vardır. **Denetim mesajlarında deneme sınırı yoktur** (M-07): bekleme en çok 1 saate çıkar, sağlık denetimi ilk başarısız denemeden itibaren "degraded" döner.
5. Teslim en az bir kez, sıra garantisizdir. İşleyiciler sıradan bağımsız yazılır (ör. Analitik olay geldiğinde denemenin istatistiğini baştan hesaplar).
6. İşlenmiş outbox ve inbox satırları 7 gün sonra silinir. Teslim edilmemiş denetim mesajı silinmez.

### 5.3 Tutarlılık ve yasaklar

- Modüller arası tutarlılık sonradan sağlanır (saniyeler). Yayın uç noktası Sınav işlemi bitince döner; Analitik okuma modeli hazır değilse karne "hazırlanıyor" durumunu döner.
- Yasak: başka şemaya SQL, modüller arası ortak varlık, `TransactionScope` veya iki DbContext'i kapsayan işlem, sunucunun kendi HTTP API'sini çağırması, başka modülün `internal` tipine yansımayla erişim.

## 6. API ve istek hattı

Ayrıntı: ADR-008. Uç nokta listesi ve şemalar sistem analistinin `api/` belgesindedir.

- Minimal API. Yol `/api/v1/{module}/{kaynak}`; modül grubu Host tarafından açılır, modül yalnız göreli yolu eşler.
- URL'de yalnız GUID kimlik ve sabit değerler bulunur. Ad, numara veya arama metni içeren arama `POST .../search` gövdesiyle yapılır (B-13, ekran akışları Bölüm 2).
- Sayfalama `page`, `pageSize` (en çok 100); yanıt `{ items, totalCount }`. Liste uç noktaları sayfalıdır. Tek istisna sözleşmede `x-unpaged: true` ile işaretli listelerdir. Bunlar kurum yapısıyla sınırlı referans listeleri veya tek kaynağın sınırlı parçalarıdır (öngörülen en çok 1.000 öğe). Öğrenci, kullanıcı, deneme veya denetim kaydı listeleri her zaman sayfalanır (ADR-008).
- Hata yanıtı ProblemDetails'tir: `code` (`{module}.{hata}`), Türkçe `title`, `traceId`; kişisel veri içermez. 400 alan hataları, 403 izin yok, 404 kayıt yok veya kapsam dışı (ikisi aynı yanıt), 409 eşzamanlı değişiklik (rowversion; istemci `version` alanını geri gönderir).
- Veri tabanı kısıt hataları BuildingBlocks'ta eşlenir: tekil anahtar (2601/2627) → 409 `{module}.duplicate`, FK/CHECK (547) → 400 `{module}.constraint`. SqlException iletisi anahtar değerini içerdiği için loglanmaz; yalnız hata numarası ve iz kimliği loglanır (M-06).
- Güvenlik başlıkları Host'ta tüm yanıtlara eklenir: CSP (`default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'`), `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer` (ADR-009, M-04).
- Doğrulama: .NET 10 yerleşik Minimal API doğrulaması (DataAnnotations); kural doğrulaması işleyicide. Her modül kendi `AddServices`'inde `AddValidation()` çağırır, istek tipleri public'tir (ADR-008).
- Tüm API yanıtlarında `Cache-Control: no-store`.
- OpenAPI belgesi yerleşik `Microsoft.AspNetCore.OpenApi` ile üretilir; geliştirme ve test ortamında yayınlanır, canlıda kapalıdır. Arayüz istemcisi bu belgeden üretilir.
- İstek hattı sırası: (yönlendirme, `WebApplication` tarafından örtük olarak en başta) → ForwardedHeaders (yalnız tanımlı vekil) → istisna işleyici (ProblemDetails) → güvenlik başlıkları → durum kodu sayfaları (gövdesiz 401/403/404'e ProblemDetails) → SPA geri dönüşü ve statik dosyalar → hız sınırı → kimlik doğrulama → yetkilendirme → antiforgery denetimi (değiştiren yöntemler) → uç noktalar.
- **SPA geri dönüşü uç nokta değildir** (A3, K3 incelemesi). Yönlendirme uç nokta bulamadıysa, istek GET/HEAD ise, yolda dosya uzantısı yoksa ve yol `/api`, `/health`, `/openapi` ile başlamıyorsa yol `index.html`'e çevrilir ve statik dosya ara katmanı sunar (`SpaExtensions`). Sonuç, "uç noktalardan sonra geri dönüş" ile aynıdır; ama `MapFallbackToFile` gibi anonim bir uç nokta eklenmediği için MT-08 ve MT-16 istisna listeleri değişmez. `wwwroot` dışındaki her yol (var olmayan dosya dahil) yedek politikaya düşer: anonim 401. Gerekçe: ADR-009.
- A3 iskeletinde ForwardedHeaders, hız sınırı ve antiforgery yoktur; ilk giriş uç noktasıyla (A4.1, Kimlik modülü) bu sıraya göre eklenir.

## 7. Kimlik, oturum ve TOTP

Ayrıntı: ADR-005.

| Konu | Çözüm | REQ |
|---|---|---|
| Kullanıcı deposu | ASP.NET Core Identity, `iam` şeması, Kimlik modülünün DbContext'i | KIM-01, 05 |
| Parola özeti | Identity `PasswordHasher` (PBKDF2-HMAC-SHA512, 100.000 tekrar) | KIM-10 |
| Parola kuralı | Identity parola seçenekleri + çevrimdışı sızmış parola listesiyle özel `IPasswordValidator` (dış servis çağrısı yok) | KIM-06, 10 |
| Oturum | Çerez kimlik doğrulaması; çerezde yalnız oturum anahtarı. Bilet sunucuda `iam.Sessions` tablosunda (`ITicketStore`). Çerez `HttpOnly`, `Secure`, `SameSite=Strict`. | KIM-07, B-14 |
| Hareketsizlik | Oturum satırında son etkinlik ve rol bazlı süre: personel 30 dk, öğrenci 15 dk (ayarlanabilir). Süre aşılınca bilet reddedilir. | KIM-07 |
| Oturum iptali | Çıkış, pasifleştirme, ayrılış, rol değişikliği ve parola/TOTP sıfırlamada kullanıcının tüm oturum satırları silinir; bir sonraki istek reddedilir. Ayrılışta hesap `IAccountProvisioning.DeactivateAsync` ile senkron kapanır, `students.student-left` yedektir. Bilet doğrulaması hesabın etkin olduğunu da denetler (M-13). | KIM-07, OGR-07 |
| İzinler | Girişte rol → izin eşlemesinden hesaplanıp bilete eklenir. Rol değişince oturum düştüğü için bayat izin kalmaz. | KIM-02 |
| TOTP | Identity'nin yerleşik doğrulayıcı sağlayıcısı (RFC 6238, 6 hane, 30 sn). Aynı zaman adımındaki kodun yeniden kullanımı engellenir (son kullanılan adım saklanır). Kare kod arayüzde üretilir. | KIM-09 |
| TOTP zorunluluğu | SY, KY, ÖDS'de zorunlu. REH ve ÖĞT için ayar (`Identity:Totp:RequiredForRoles`); varsayılan zorunlu. K2-1 kararı yalnız ayarın varsayılanını belirler. | KIM-09, K2-1 |
| Kısıtlı oturum | Geçici parolayla girişte `password-change-required`, kurulumu olmayan personelde `mfa-setup-required` iddiası verilir. Kısıtlı bilete **hiç izin iddiası yazılmaz**; tam oturumlarda `session=full` iddiası vardır ve "oturum yeterli" politikası bunu ister. Kısıtlı oturum yalnız `RestrictedSession` politikalı uçlara (parola değiştirme, TOTP kurulumu, çıkış, antiforgery, `/me`) erişir, diğerleri 403 (M-03, MT-16). | KIM-08, 09 |
| Yedek kod | Identity kurtarma kodları; SY üretir, bir kez gösterilir, özet olarak saklanır (Identity varsayılanı açık metin olduğu için özel store ile; M-10), tek kullanımlıktır. | KIM-09 |
| Hatalı deneme | Identity kilidi kapalı. Hesap başına kademeli gecikme (deneme sayısına göre artan, üst sınırlı) Kimlik modülünde. TOTP ve yedek kod hataları da aynı sayacı artırır; kısmi oturumda en çok 5 hatalı kod, sonra parola yeniden istenir (M-08). IP başına sınır yerleşik `RateLimiter` ile, yalnız başarısız denemeleri sayar; okul ağı için `Identity:RateLimit:TrustedRanges` ile ayrı, yüksek sınır (M-12). | KIM-06, B-02 |
| Rol birleşimi | SY rolü öğrenci verisi gören rollerle aynı hesaba atanamaz (atamada reddedilir). | B-15 |
| CSRF | `SameSite=Strict` + yerleşik antiforgery belirteci (değiştiren isteklerde başlıkta). | — |
| Anahtar saklama | Data Protection anahtarları kalıcı birimde, sertifikayla korunur; konteyner yeniden başlasa da oturum geçerli kalır. | — |
| Tek oturum (SSO) | MVP'de yok. Sonradan Identity'ye harici sağlayıcı olarak eklenir; mimari değişmez. | KIM-01 |

TOTP gizli anahtarı Identity tablosunda Data Protection ile şifreli tutulur (özel `UserStore`; ek paket yok; M-10, ADR-005). Durağan veri ayrıca TDE ve şifreli yedekle korunur (REQ-GNL-09).

## 8. Yetkilendirme ve kayıt düzeyi kapsam

Ayrıntı: ADR-006.

- İzin kodu biçimi `{module}.{kaynak}.{işlem}` (ör. `assessment.results.publish`). Kodlar modülün Contracts'ında sabit olarak, rol eşlemesi modül sınıfında (`IModule.Permissions`) tanımlıdır. Rol-izin eşlemesi koddadır, ekrandan değiştirilmez (gereksinim yok).
- Altı rol sabittir (`SystemRoles`). Kullanıcının rolleri Identity'de tutulur; izinler birleşir (V-01).
- Uç nokta `.RequirePermission(kod)` ile işaretlenir. Yedek politika kimliği doğrulanmış kullanıcı ister; izin işareti olmayan uç nokta mimari testte (MT-08) hata verir. Anonim uç noktalar (giriş, TOTP adımı, antiforgery belirteci, sağlık) ve `RestrictedSession` uç noktaları sabit istisna listesindedir.
- Kayıt düzeyi kapsam sorguda uygulanır, istemciden gelen kimliğe güvenilmez:

| Rol | Kapsamın kaynağı | Uygulama |
|---|---|---|
| ÖĞR | Oturumdaki `StudentId` iddiası | `WHERE StudentId = @current`; istekteki öğrenci kimliği yok sayılır |
| ÖĞT | `Academics.Contracts.ITeachingScopeQueries` (tarih itibarıyla şube + ders) | Sınav anı şube kopyası ve soru-ders eşlemesi üzerinden filtre |
| REH | `Students` içindeki rehber ataması (tarih aralıklı) | Öğrenci kimliği listesiyle filtre |
| ÖĞT, REH, ÖĞR | Sonuç durumu | Yalnız yayınlanmış/düzeltilmiş sonuç (REQ-SNV-12) |

- 403 ve kapsam dışı 404'ler denetime "erişim reddedildi" olarak yazılır (REQ-DEN-03).
- Arayüzde gizlemek yetkilendirme değildir; her rol için izin/ret testi entegrasyon testlerinde zorunludur.

## 9. Denetim kaydı ve anonimleştirme

Ayrıntı ve K2-3 önerisi: ADR-007.

| Kayıt türü | Nasıl yazılır | Tutarlılık |
|---|---|---|
| Veri değişikliği (REQ-DEN-01, SNV-13) | `IAuditedEntity` varlıklarında BuildingBlocks'taki SaveChanges kesicisi alan bazında eski/yeni değeri, kullanıcıyı, gerekçeyi (`db.SetChangeReason`) yakalar ve denetim mesajını modülün outbox'ına aynı işlemde yazar. Audit modülü mesajı işler. | Değişiklik varsa denetim kaydı kesin oluşur (saniyeler içinde). |
| Görüntüleme, dışa aktarma, anahtar erişimi (DEN-02, 07) | Uç nokta veriyi dönmeden önce `IAuditLog.RecordAsync` çağırır. `IAuditLog`'u Audit modülü uygular ve yalnız `app_audit` bağlantısıyla `audit` şemasına yazar; diğer modül hesaplarının `audit` şemasında hakkı yoktur (M-15). Uç nokta `.AuditsAccess()` veya `.NoAccessAudit()` ile işaretlenir. `.AuditsAccess()` işaretli uçta kayıt yazılmadan 2xx dönülemez; filtre 500 döndürür (M-14, MT-17). | Yazılamazsa istek başarısız olur (kayıtsız erişim olmaz). |
| Güvenlik olayları (DEN-03) | Kimlik modülü (giriş, başarısız giriş, rol değişikliği) ve yetkilendirme sonuç işleyicisi (ret) `IAuditLog` ile yazar. | Aynı |

- Denetim kaydında kişi kimliği olarak yalnız iç kimlik (UserId, StudentId) bulunur; ad ve numara yazılmaz.
- **Kişisel alan değerleri ve serbest metin gerekçeler ayrı tabloda** (`audit.PersonalValues`) tutulur. Ana denetim satırı değişmez; anonimleştirmede yalnız ilgili öğrencinin kişisel değer satırları silinir. Bu K2-3 önerisidir; hukukçu onayı gerekir.
- Değiştirilemezlik veri tabanı düzeyinde: Audit DB kullanıcısının ana tabloda yalnız `INSERT`/`SELECT` hakkı vardır. Süresi dolan kayıtları SQL Server Agent işi, migration ile gelen saklı yordamla siler; uygulamanın silme hakkı yoktur (B-12).
- Anonimleştirme işi Öğrenci modülündedir (REQ-DEN-08): günlük, süre ayarı tanımlı değilse hiçbir şey yapmaz; süresi dolan öğrencinin kişisel alanlarını anonimleştirir, imha tutanağı yazar, `students.student-anonymized` yayımlar. Kimlik (kullanıcı adı), Sınav (okunan numara), Analitik (hedef bölüm seçimi, ADR-012) ve Denetim (kişisel değerler) olayı işler. İş ölçüte dayalı ve yinelenebilir olduğundan yedekten dönüşten sonra aynı öğrenciler yeniden anonimleştirilir.
- Veri dökümü (REQ-DEN-09): öğrenci verisi tutan her modül `IPersonalDataExporter` uygular; Öğrenci modülündeki döküm uç noktası hepsini toplar.

## 10. Veri tabanı

Ayrıntı: ADR-003, ADR-004.

| Konu | Karar |
|---|---|
| Veri tabanı | Tek veri tabanı `MeyAkademi`, uyumluluk düzeyi 170 (SQL Server 2025). Canlıda Standard; geliştirme ve testte Developer. |
| Şema | Modül başına bir şema (Bölüm 3). Migration geçmiş tablosu modül şemasında (`{schema}.__EFMigrationsHistory`). |
| Harmanlama | Sunucu ve veri tabanı varsayılanı `Latin1_General_100_CI_AS_SC`. Kullanıcı metni sütunları `Turkish_100_CI_AS` (ModuleDbContext kuralıyla tüm `string` özelliklerin varsayılanı). Kod/tanımlayıcı sütunları (öğrenci no, kazanım kodu, kullanıcı adı, normalleştirilmiş adlar, enum metni, izin kodu) `.IsCode()` ile `Latin1_General_100_BIN2`. |
| Okuma | `READ_COMMITTED_SNAPSHOT ON` (yayın sırasında karne okumaları engellenmesin). |
| Türler | Metin `nvarchar(n)`, ondalık `decimal(p,s)`, zaman `datetime2` UTC, takvim tarihi `date`, eşzamanlılık `rowversion`, anahtar `uniqueidentifier` (EF Core sıralı GUID üretimi). |
| İlişki | Şema içinde FK zorunlu; şemalar arası FK yok. Başka modülün kimliği yalnız değer olarak tutulur. |
| Silme | İş verisi silinmez, durumla yönetilir; anonimleştirme alan günceller. |
| Hesaplar | Modül başına DB kullanıcısı (`app_identity`, `app_audit`, `app_academics`, `app_students`, `app_assessment`, `app_analytics`), yalnız kendi şemasında DML, başka şemada hiçbir hak yok (`audit` dahil); Audit kısıtlı (Bölüm 9). Raporlama'nın kullanıcısı yoktur. Migration hesabı (`app_migrator`) yalnız Migrator'da. `sa` kullanılmaz. Giriş, kullanıcı ve yetki betikleri `deploy/database` altında (veri tabanı mühendisi), parolalar sır deposundan. |
| Bağlantı | Modül başına bağlantı dizesi `ConnectionStrings:{name}` (`IModule.Name`, ör. `ConnectionStrings:audit`). İstemcide `Encrypt=Strict` ve `HostNameInCertificate`, sunucuda `forceencryption`; `mssql` portu ana makineye yayımlanmaz; CI test dışı yapılandırmada `TrustServerCertificate=True` bulursa durur. `Encrypt=Strict` A3'te doğrulanamazsa `Encrypt=True;TrustServerCertificate=False` (REQ-GNL-08, M-11, ADR-003). |
| Ayrıcalıklı erişim izi | SQL Server Audit: `assessment` ve `iam` şemalarında ilgili modül hesabı dışındaki SELECT/DML ve tüm sysadmin oturumları dosyaya, dosya sunucu dışına (M-09, ADR-003). Linux/Standard'da çalıştığı A3'te doğrulanacak. |
| Migration | Modül başına EF Core migration. CI'da idempotent SQL betiği üretilip incelenir; dağıtımda `efbundle` ile ayrı adımda uygulanır. Uygulama başlarken migration çalıştırmaz. Migration'lar geriye uyumlu yazılır (önce ekle, sonra kaldır); geri alma uygulama sürümünü geri almaktır. Veri kaybettiren adım ayrı sürümde ve veri tabanı mühendisi onayıyla. |
| Şifreleme | TDE açık, yedekler sertifikayla AES-256 şifreli (REQ-GNL-09). Ayrıntı platform mühendisinde. |

## 11. Dosya içe ve dışa aktarma

- Yüklenen dosya diske yazılmaz, bellekte ayrıştırılır; çıkan satırlar modülün taslak/önizleme tablosuna yazılır (E-12, B-04: anahtar dosyası saklanmaz).
- Ortak güvenli okuyucu BuildingBlocks'tadır (iki modül kullanıyor): uzantı ve içerik denetimi (`.xlsx`, `.csv`, `.txt`; `.xlsm`/`.xls` ret), boyut sınırı (varsayılan 5 MB), satır sınırı (varsayılan 10.000), XLSX için açmadan önce zip girdi sayısı ve toplam açılmış boyut sınırı, **izinli sütun listesi** (diğer sütunlar okunmaz, önizlemeye ve loga girmez; B-11, K1-6). Metin dosyalarında UTF-8 ve Windows-1254 desteklenir (`CodePagesEncodingProvider`).
- Excel okuma/yazma ClosedXML, CSV CsvHelper, sabit genişlikli TXT modülün kendi kodu (biçim tanımı veridir).
- Dışa aktarma anlık üretilir, sunucuda saklanmaz, `Cache-Control: no-store`; dosyada kullanıcı ve tarih ibaresi bulunur (B-10). Hücreler formül olarak yazılmaz; `= + - @`, sekme ve CR ile başlayan metin Excel ve CSV'de kaçışlanır (REQ-RPR-05, B-16).
- PDF: PDFsharp-MigraDoc, gömülü Noto Sans (Türkçe karakterler). Karne düzeni ekran akışları Bölüm 7'deki baskı düzenidir.

## 12. Arka plan işleri

Tümü Host içinde `BackgroundService` + `PeriodicTimer`, zaman `TimeProvider` ile. Tek uygulama örneği varsayılır (ADR-010); dağıtık kilit yoktur.

| İş | Sahip | Sıklık |
|---|---|---|
| Outbox dağıtıcı | BuildingBlocks (modül başına) | ~1 sn |
| Outbox/inbox temizliği | BuildingBlocks | Günlük (7 gün) |
| Saklama süresi ve anonimleştirme | Students | Günlük |
| Taslak temizliği (deneme, anahtar taslağı: 30 gün işlem görmeyen) | Assessment | Günlük |
| İçe aktarma önizlemesi temizliği (7 gün, E-12) | Students, Assessment | Günlük |
| Süresi dolan oturum ve geçici parola (7 gün, E-03) | Identity | Saatlik |
| Analitik yeniden hesaplama (REQ-ANL-11) | Analytics | ÖDS isteğiyle; kendi outbox'ına yazdığı iç olayla eşzamansız |
| Süresi dolan denetim kaydı silme | SQL Server Agent işi | Günlük |

## 13. Arayüz

- Vite + React + TypeScript SPA. Derleme çıktısı Host'un `wwwroot`'una kopyalanır; aynı kökten sunulur (CORS yok, çerez basit).
- `src/shell`: düzen, yönlendirme, oturum, menü. `src/shared`: ortak bileşenler, üretilmiş API istemcisi, i18n. `src/modules/<name>/`: modül ekranları; `<name>` backend `IModule.Name` ile aynıdır.
- Her modül `src/modules/<name>/index.ts` içinde `manifest` dışa aktarır (rotalar, menü öğeleri, gereken izin, modülün Türkçe menü metinleri `messages`). Kabuk modülleri `import.meta.glob` ile bulur; yeni modül kabuğu değiştirmez (REQ-GNL-01). Manifest alanları ve kuralları `modul-sozlesmesi.md` Adım 11'dedir.
- Kabuk `GET /api/v1/identity/me` ile kullanıcının izinlerini ve açık modülleri alır; menü ve rotalar buna göre süzülür. Kapalı modülün menüsü görünmez.
- Modüller birbirini içe aktarmaz; yalnız `shared` ve `shell`'in dışa açtığı API'yi kullanır (ESLint `no-restricted-imports`). `dangerouslySetInnerHTML` ve satır içi betik yasaktır (CSP, M-04).
- Kişisel veri ve taslak tarayıcı deposunda (localStorage, sessionStorage, IndexedDB) tutulmaz (TV-01).
- Metinler modül başına Türkçe kaynak dosyasında. Kütüphane seçimleri frontend liderinindir; lisans kuralı ADR-011.

## 14. Dağıtım

Ayrıntı: ADR-010. Kurulum, yedek ve izleme kılavuzu platform mühendisinindir (`docs/60-isletim`).

| Servis (Docker Compose, Linux) | İmaj / içerik | Not |
|---|---|---|
| `proxy` | Caddy | TLS, HSTS, otomatik sertifika; tek dış giriş |
| `app` | `mcr.microsoft.com/dotnet/aspnet:10.0` tabanlı tek imaj (backend + SPA) | ICU içeren imaj (Türkçe kültür için; invariant veya ICU'suz chiseled imaj kullanılmaz). `TZ` gerekmez; zaman UTC saklanır, gösterim `Europe/Istanbul`. |
| `migrator` | Modül `efbundle` dosyaları | Tek seferlik; `app`'ten önce çalışır |
| `mssql` | `mcr.microsoft.com/mssql/server:2025-latest`, `MSSQL_PID=Standard`, `MSSQL_COLLATION=Latin1_General_100_CI_AS_SC` | TLS sertifikası, SQL Server Agent açık, veri ve yedek ayrı birimde |

- Ortamlar: geliştirme (compose, Developer sürümü, sentetik veri), test/CI (Testcontainers), canlı (compose, Standard). Canlıya dağıtım insan onaylıdır.
- Yapılandırma: `appsettings.json` → ortam değişkenleri → `/run/secrets` (Docker secrets, key-per-file). Sır depoya yazılmaz.
- Sürüm adımı: imaj oluştur → migration SQL'ini incele → yedek al → `migrator` → `app` güncelle → sağlık denetimi. Geri alma: önceki `app` imajı (migration'lar geriye uyumlu).
- Gözlem: JSON yapılandırılmış log stdout'a (yalnız iç kimlik; kişisel veri yok), `/health/live` ve `/health/ready` (DB ve outbox durumu). Metrik ve izleme OpenTelemetry ile, platform mühendisi toplayıcıyı kurduğunda.
- Ölçek: tek `app` örneği 500 eşzamanlı kullanıcı için yeterli kabul edilir; A5 yük testi bunu doğrular. Gerekirse ilk adım `app` kaynaklarını artırmaktır. İkinci örnek, arka plan işleri için tek-çalıştırıcı kilidi gerektirir (ADR-010).

## 15. Kalite ölçütleri nasıl sağlanır

| Ölçüt | Mimari önlem | Doğrulama |
|---|---|---|
| Genişletilebilirlik (REQ-GNL-01) | Modül sözleşmesi, Contracts sınırı, modül kataloğu, SPA manifestleri, modül aç/kapa ayarı | Mimari testler MT-01..17 (`modul-sozlesmesi.md` Bölüm 5); yeni modül yalnız Host'ta bir satır ve proje referansı ekler |
| Yetki (KIM-03, 04) | Varsayılan ret, izin politikası, izinsiz kısıtlı oturum, sorguda kapsam, oturumdan StudentId, kapsamsız arayüz yalnız işleyici ve işlerde | MT-08, MT-15, MT-16; her uç nokta için rol bazlı izin/ret entegrasyon testi |
| Denetim (DEN-01..07) | Outbox'lı değişiklik kaydı (denetim mesajında deneme sınırı yok), senkron erişim kaydı ve işaret filtresi, DB düzeyi yalnız ekleme, ayrıcalıklı erişim için SQL Server Audit | MT-17; entegrasyon testi: değişiklik/görüntüleme sonrası kayıt var; Audit kullanıcısıyla UPDATE/DELETE reddedilir |
| KVKK (GNL-07, DEN-08) | Ad/numara tek modülde, URL'de yalnız GUID, aramada POST, log'da iç kimlik, kişisel değerler ayrı tablo, anonimleştirme olayı | Anonimleştirme entegrasyon testi (tüm modüllerde iz kalmaz); güvenlik incelemesi |
| Performans (GNL-03) | Karne ve istatistik yayında önceden hesaplanır (okuma modeli), okumada `AsNoTracking`, zorunlu sayfalama, RCSI, indeksler (veri tabanı mühendisi) | A5 yük testi: liste p95 < 500 ms, karne p95 < 2 sn |
| Türkçe arama/sıralama (OGR-08) | `Turkish_100_CI_AS` kullanıcı metni sütunları, kod sütunları BIN2, CA13xx kuralları hata | Testcontainers üzerinde İ/ı arama ve sıralama testi |
| Veri bütünlüğü (SNV-13) | rowversion, 409, düzeltme geçmişi, decimal | Eşzamanlılık entegrasyon testi |
| Yedek/kurtarma (GNL-04, 09) | Standard + Agent, şifreli yedek, kurum dışı kopya, TDE | Platform mühendisinin geri dönüş denemesi (süre ölçülür) |
| İletim güvenliği (GNL-08) | Vekilde TLS/HSTS, SQL bağlantısında Encrypt | Güvenlik testi |
| Erişilebilirlik (GNL-05) | Ortak bileşenler, tablo karşılıklı grafikler | Playwright + `@axe-core/playwright` (ADR-011) |
| Bağımlılık güvenliği | NuGetAudit derlemede hata, `npm audit`, gitleaks, imaj taraması (ADR-011, M-16) | CI hattı |
| Test edilebilirlik | Gerçek SQL Server (Testcontainers), `TimeProvider`, bellek içi DB yok | CI hattı |

## 16. ADR listesi

| No | Başlık |
|---|---|
| [ADR-001](adr/ADR-001-moduler-monolit-ve-cozum-yapisi.md) | Modüler monolit ve çözüm yapısı |
| [ADR-002](adr/ADR-002-moduller-arasi-iletisim.md) | Modüller arası iletişim: sorgu arayüzleri ve outbox'lı olaylar |
| [ADR-003](adr/ADR-003-veri-erisimi-sema-ve-migration.md) | Veri erişimi, şema, DB hesapları ve migration |
| [ADR-004](adr/ADR-004-sql-server-harmanlama.md) | SQL Server harmanlama ve veri tabanı ayarları |
| [ADR-005](adr/ADR-005-kimlik-oturum-totp.md) | Kimlik doğrulama, oturum ve TOTP |
| [ADR-006](adr/ADR-006-yetkilendirme.md) | İzin tabanlı yetkilendirme ve kayıt düzeyi kapsam |
| [ADR-007](adr/ADR-007-denetim-ve-anonimlestirme.md) | Denetim kaydı ve anonimleştirme (K2-3 önerisi) |
| [ADR-008](adr/ADR-008-api-bicimi.md) | API biçimi |
| [ADR-009](adr/ADR-009-arayuz-barindirma-ve-modul-kaydi.md) | Arayüz barındırma ve modül kaydı |
| [ADR-010](adr/ADR-010-dagitim.md) | Dağıtım ve arka plan işleri |
| [ADR-011](adr/ADR-011-kutuphaneler-ve-lisanslar.md) | Kütüphaneler ve lisanslar |
| [ADR-012](adr/ADR-012-hedef-bolum-secimi-sahipligi.md) | Öğrencinin hedef bölüm seçiminin sahipliği |

## 17. Varsayımlar ve açık sorular

Varsayımlar:

| No | Varsayım |
|---|---|
| MV-01 | Tek uygulama örneği (ADR-010). |
| MV-02 | Deneme ve anahtar taslakları 30 gün işlem görmezse silinir; içe aktarma önizlemeleri 7 gün (TV-01, E-12). |
| MV-03 | Dosya sınırları: 5 MB, 10.000 satır (ayarlanabilir). |
| MV-04 | Proje öneki `MeyAkademi`, Kimlik şeması `iam`. |
| MV-05 | Rol-izin eşlemesi koddadır, ekrandan değiştirilmez. |
| MV-06 | Rehber ataması Öğrenci modülünde; katsayı, hedef bölüm verisi ve öğrencinin hedef seçimi Analitik'tedir (Bölüm 3, ADR-012). |

Açık sorular: teslim raporunda ve ilgili ADR'lerin "Açık" bölümlerinde.
