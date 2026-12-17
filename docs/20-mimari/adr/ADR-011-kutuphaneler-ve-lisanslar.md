# ADR-011: Kütüphaneler ve lisanslar

Durum: Önerildi (K2) · 16.12.2026 · A2-06'da güncellendi (test araçları, M-16) · A3-03'te güncellendi (SqlClient geçişli paketleri) · K3 incelemesinde güncellendi (derleme araçları ve MPL-2.0, `lightningcss`)

## Bağlam

CLAUDE.md: yeni NuGet paketinin lisansı denetlenir; bazı yaygın paketler ticari lisansa geçti. Kurulu olmayan kütüphane gerekçeyle istenir. **Bu belgedeki hiçbir lisans çevrimiçi doğrulanmadı**; durumlar mimarın bilgisine dayanır. Her paket A3'te eklenirken lisansı ve sürümü nuget.org, npm veya projenin kendi deposundan yeniden doğrulanır ve sonuç bu belgeye işlenir.

## Karar

### Kullanılacak (izinli liste, ürüne girer)

| Paket | Amaç | Lisans (bilinen) |
|---|---|---|
| ASP.NET Core, EF Core (`Microsoft.EntityFrameworkCore.SqlServer`, `.Design`), `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.AspNetCore.OpenApi`, `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`, `Microsoft.Extensions.Configuration.KeyPerFile` | Platform | MIT |
| `Microsoft.CodeAnalysis.BannedApiAnalyzers` | Yasaklı API denetimi (MT-12) | MIT |
| ClosedXML (+ DocumentFormat.OpenXml) | Excel okuma/yazma | MIT. Geçişli bağımlılık notu aşağıda |
| CsvHelper | CSV okuma/yazma | MS-PL veya Apache-2.0 |
| PDFsharp-MigraDoc | PDF karne ve raporlar | MIT |
| Noto Sans yazı tipi | PDF'ye gömülü | SIL OFL 1.1 |
| OpenTelemetry .NET paketleri | Metrik/iz (platform kurunca) | Apache-2.0 |
| React, Vite / TypeScript | Arayüz | MIT / Apache-2.0 |

### Kullanılacak (geliştirme ve test araçları, ürüne girmez)

| Araç | Amaç | Lisans (bilinen) | Doğrulandı mı | Ne zaman, kim |
|---|---|---|---|---|
| xunit.v3 | Test çatısı | Apache-2.0 | Hayır | A3 |
| Microsoft.Testing.Platform | Test koşucusu (xunit.v3 ile) | MIT | Hayır | A3. VSTest seçilirse gereken paketler bu listeye eklenir |
| Testcontainers.MsSql | Gerçek SQL Server ile test | MIT | Hayır | A3 |
| `Microsoft.AspNetCore.Mvc.Testing` | WebApplicationFactory | MIT | Hayır | A3 |
| Playwright (`@playwright/test`) | Uçtan uca test | Apache-2.0 | Evet (paket üst verisi, 17.12.2026) | A3 |
| `@axe-core/playwright` | Otomatik WCAG denetimi (REQ-GNL-05) | MPL-2.0 | Evet (paket üst verisi, 17.12.2026) | A3, otomasyon test mühendisi |
| Vitest | Arayüz birim ve bileşen testleri | MIT | Hayır | A3, frontend lideri. Başka araç seçilirse aynı kuralla bu satır değişir. Yardımcı paketler (ör. DOM ortamı, test kütüphanesi) ayrıca listelenir |
| ESLint | Arayüz lint, modüller arası içe aktarma yasağı, `dangerouslySetInnerHTML` yasağı | MIT | Hayır | A3, frontend lideri |
| `typescript-eslint` 8.x | ESLint'in TypeScript okuyabilmesi | MIT | Evet (paket üst verisi, 17.12.2026) | A3. Ürün sahibi onayı 17.12.2026 |
| `@types/react`, `@types/react-dom` 19.x | React tip tanımları | MIT | Evet (paket üst verisi, 17.12.2026) | A3. Ürün sahibi onayı 17.12.2026 |
| `lightningcss` 1.33.x (+ platforma özgü `lightningcss-*` ikili paketleri) | Vite 8'in doğrudan bağımlılığı (CSS küçültme), ürüne girmez | MPL-2.0 | Evet (paket üst verisi, 17.12.2026) | A3. K3 incelemesinde "Kural" bölümündeki derleme aracı koşullarıyla kabul edildi |
| Apache JMeter | Yük testi (`tests/load`) | Apache-2.0 | Hayır | A5, performans-güvenlik testçisi. Java çalışma zamanı ister; yalnız yük ortamına ve CI çalıştırıcısına kurulur |
| OWASP ZAP | Dinamik güvenlik taraması, yalnız test ortamında | Apache-2.0 | Hayır | A5 |
| gitleaks | Sır taraması (CI ve commit öncesi) | MIT | Hayır | A3. CLI veya konteyner imajı kullanılır. Hazır CI eyleminin kuruluş hesaplarında lisans anahtarı istediği bilgisi doğrulanmadı; bu yüzden eylem kullanılmaz |

Mimari testler için ayrı kütüphane (NetArchTest, ArchUnitNET) eklenmez; denetimler yansıma, proje dosyası okuma ve EF model meta verisiyle yazılır. Mock kütüphanesi eklenmez; ihtiyaç kanıtlanırsa NSubstitute (BSD-3-Clause) istenir.

### Kullanılmayacak

| Paket | Neden |
|---|---|
| MediatR, AutoMapper | Ticari lisansa geçti (topluluk sürümü gelir sınırlı); ihtiyaç da yok |
| MassTransit v9+ | Ticari; mesaj aracısı kullanılmıyor (ADR-002) |
| FluentAssertions v8+ | Ticari; xUnit `Assert` yeterli |
| Duende IdentityServer | Ticari; gerek yok (ADR-005) |
| QuestPDF | Topluluk lisansı yıllık gelir sınırına bağlı; kurumun durumu bilinmiyor |
| EPPlus v5+ | Ticari / ticari olmayan kullanım lisansı |
| iText | AGPL veya ticari |
| k6 | AGPL; yük testi için JMeter seçildi |
| Swashbuckle, Asp.Versioning, FluentValidation, Serilog, Hangfire, Quartz.NET | Lisans sorunu yok; yerleşik karşılıkları yeterli |
| Moq | 2023 SponsorLink olayı; gerekirse NSubstitute |

### Kural

- Listede olmayan paket için geliştirici raporunda gerekçe ve lisans ile ister; mimar bu ADR'yi günceller. Kopyalayıcı (GPL/AGPL), ticari olmayan kullanım ve gelir sınırlı lisanslar kabul edilmez.
- Dosya düzeyinde zayıf kopyalayıcı lisanslar (MPL-2.0) yalnız ürüne girmeyen ve değiştirilmeden kullanılan geliştirme/test araçlarında kabul edilir. Ürün paketlerinde kabul edilmez.
  - Derleme araçları (ör. Vite'ın CSS dönüştürücüsü `lightningcss`) da bu kapsamdadır (K3 incelemesi). Aracın ürettiği çıktı (küçültülmüş CSS) ürüne girer, aracın kendi kodu girmez; çıktı lisansa tabi kod sayılmaz. Koşullar: (1) paket npm'de `dev` olarak çözülür (`package-lock.json`'da `"dev": true`), (2) çalışma zamanı imajına `node_modules` kopyalanmaz; imaja yalnız `vite build` çıktısı girer (Dockerfile yazılınca platform mühendisi doğrular), (3) paket yamalanmaz (`patch-package` vb. yok).
- Geçişli bağımlılıkların lisansı da aynı kurala tabidir. A3'te `dotnet list package --include-transitive` ve npm lisans dökümüyle denetlenir.
  - ClosedXML notu (M-16): ClosedXML, sürümüne göre SixLabors.Fonts paketini çekebilir. SixLabors.Fonts'un 2.x sürümleri Six Labors Split License'a (gelir sınırlı) tabidir. Hangi sürümün çekildiği **doğrulanmadı**. 2.x çekiliyorsa ClosedXML sürümü buna göre seçilir ya da mimara bildirilir.
  - SqlClient geçişli Microsoft paketleri notu (A3-03): `Microsoft.EntityFrameworkCore.SqlServer` → `Microsoft.Data.SqlClient` zinciri, MIT olmayan iki Microsoft paketi çeker: `Microsoft.Data.SqlClient.SNI.runtime` (Windows yerel ağ katmanı) ve `Microsoft.Identity.Client.NativeInterop` (MSAL'in Windows kimlik aracısı birlikte çalışması). Bilinen lisansları Microsoft'un kendi yazılım lisans koşullarıdır (kapalı kaynak, yeniden dağıtıma izinli); kopyalayıcı, ticari olmayan kullanım veya gelir sınırı içermediği bilinmektedir. Lisans metinleri **çevrimiçi doğrulanmadı**. Karar: Platformun zorunlu parçası oldukları ve alternatifleri olmadığı için **istisna olarak kabul edilir**; Linux konteyner imajında yerel ikilileri kullanılmaz (SNI yalnız Windows'ta yüklenir, Linux'ta yönetilen SNI çalışır). Düzeltme (K3 incelemesi): `Microsoft.Identity.Client.NativeInterop` Linux için de yerel ikili getirir ve derleme çıktısına kopyalanır (`runtimes/linux-x64/native/libmsalruntime.so`, Host `bin` klasöründe görüldü); yalnız MSAL kimlik aracısı (broker) etkinleştirilirse yüklenir, uygulama bunu etkinleştirmez. İkili imajda bulunacağı için lisans doğrulaması bu dosyayı da kapsar. Doğrulama sorumlusu: platform mühendisi, ilk imaj yapımında `dotnet list package --include-transitive` dökümü ve paketlerin `LICENSE` dosyasıyla; sonuç bu satıra işlenir. Lisans metni beklenenden farklıysa (ör. dağıtım kısıtı) mimara bildirilir. Bu istisna yalnız bu iki paket içindir; başka MIT dışı Microsoft paketi aynı kuralla ayrıca istenir.
- Frontend paketleri (yönlendirme, i18n, grafik, kare kod, OpenAPI istemci üretimi) aynı kuralla frontend liderince seçilir ve bu listeye eklenir.
- Kapsayıcı imaj tarama aracı henüz seçilmedi. Platform mühendisi aynı kuralla ister.
- SQL Server Standard ücretli lisanstır; Developer sürümü yalnız geliştirme ve testte kullanılır.

### Açık bağımlılık denetimi (M-16)

- `Directory.Build.props`: `NuGetAudit=true`, `NuGetAuditMode=all` (geçişliler dahil), `NuGetAuditLevel=low`. Uyarılar hata sayıldığı için bilinen açıklı paket derlemeyi kırar. Düzeltmesi olmayan bir açık için istisna, mimar onayıyla ve bitiş tarihiyle yalnız ilgili `NU190x` kodu ve paket için tanımlanır.
- CI: `npm audit --audit-level=high`, gitleaks ve imaj taraması. Bağımlılıklar ayda bir güncellenir.

## Sonuçlar

- Bağımlılık sayısı düşük. Bilinen lisanslara göre risk düşüktür, ama hiçbir lisans doğrulanmış değildir; doğrulama A3'te yapılır.
- PDF için MigraDoc QuestPDF'e göre daha alt düzeydir; karne düzeni için daha fazla kod gerekir.
- JMeter Java ister; bu yalnız yük testi ortamını etkiler, ürün imajını etkilemez.
