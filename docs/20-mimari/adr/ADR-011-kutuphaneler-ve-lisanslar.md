# ADR-011: Kütüphaneler ve lisanslar

Durum: Önerildi (K2) · 16.12.2026

## Bağlam

CLAUDE.md: yeni NuGet paketinin lisansı denetlenir; bazı yaygın paketler ticari lisansa geçti. Kurulu olmayan kütüphane gerekçeyle istenir. Bu liste A3'te paketler eklenirken nuget.org/npm üzerinden lisans ve sürüm yeniden doğrulanmalıdır; bu görevde çevrimiçi doğrulama yapılmadı, durumlar mimarın bilgisine dayanır.

## Karar

### Kullanılacak (izinli liste)

| Paket | Amaç | Lisans |
|---|---|---|
| ASP.NET Core, EF Core (`Microsoft.EntityFrameworkCore.SqlServer`, `.Design`), `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Microsoft.AspNetCore.OpenApi`, `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`, `Microsoft.Extensions.Configuration.KeyPerFile` | Platform | MIT |
| `Microsoft.CodeAnalysis.BannedApiAnalyzers` | Yasaklı API denetimi (MT-12) | MIT |
| ClosedXML (+ DocumentFormat.OpenXml) | Excel okuma/yazma | MIT |
| CsvHelper | CSV okuma/yazma | MS-PL veya Apache-2.0 |
| PDFsharp-MigraDoc | PDF karne ve raporlar | MIT |
| Noto Sans yazı tipi | PDF'ye gömülü | SIL OFL 1.1 |
| xunit.v3 | Test çatısı | Apache-2.0 |
| Testcontainers.MsSql | Gerçek SQL Server ile test | MIT |
| `Microsoft.AspNetCore.Mvc.Testing` | WebApplicationFactory | MIT |
| Playwright (`@playwright/test`) | Uçtan uca test | Apache-2.0 |
| OpenTelemetry .NET paketleri | Metrik/iz (platform kurunca) | Apache-2.0 |
| React, Vite / TypeScript | Arayüz | MIT / Apache-2.0 |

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
| Swashbuckle, Asp.Versioning, FluentValidation, Serilog, Hangfire, Quartz.NET | Lisans sorunu yok; yerleşik karşılıkları yeterli |
| Moq | 2023 SponsorLink olayı; gerekirse NSubstitute |

### Kural

- Listede olmayan paket için geliştirici raporunda gerekçe ve lisans ile ister; mimar bu ADR'yi günceller. Kopyalayıcı (GPL/AGPL), ticari olmayan kullanım ve gelir sınırlı lisanslar kabul edilmez.
- Frontend paketleri (yönlendirme, i18n, grafik, kare kod, OpenAPI istemci üretimi) aynı kuralla frontend liderince seçilir ve bu listeye eklenir.
- SQL Server Standard ücretli lisanstır; Developer sürümü yalnız geliştirme ve testte kullanılır.

## Sonuçlar

- Bağımlılık sayısı düşük; lisans riski yok.
- PDF için MigraDoc QuestPDF'e göre daha alt düzeydir; karne düzeni için daha fazla kod gerekir.
