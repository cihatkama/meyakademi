# ADR-010: Dağıtım ve arka plan işleri

Durum: Önerildi (K2) · 16.12.2026 · A2-06'da güncellendi (M-09 sır dosyaları)

## Bağlam

Kurum sunucusu, Docker Compose, Linux konteyner, SQL Server 2025 Standard (A0 yanıt 5). İnternetten erişim, TLS 1.2+, HSTS (GNL-08, 10). Günlük şifreli yedek, kurum dışı kopya, 4 saatte dönüş (GNL-04, 09). Zamanlanmış işler: outbox, anonimleştirme, temizlik. Canlıya otomatik dağıtım yok.

## Seçenekler

- TLS: Kestrel doğrudan veya ters vekil.
- İş zamanlayıcı: Hangfire, Quartz.NET veya `BackgroundService`.
- Örnek sayısı: tek veya çok örnek.

## Karar

- Compose servisleri: `proxy` (Caddy; TLS, HSTS, otomatik sertifika), `app` (tek imaj: backend + SPA; ICU içeren `aspnet:10.0` tabanı), `migrator` (tek seferlik `efbundle`), `mssql` (`2025-latest`, Standard, Agent açık, TLS sertifikalı).
- Tek `app` örneği. Arka plan işleri Host içinde `BackgroundService` + `PeriodicTimer`; dağıtık kilit yok. İkinci örnek gerekirse önce işlerin tek örnekte çalışmasını sağlayan bir kilit (ör. `sp_getapplock`) eklenir.
- Süresi dolan denetim kayıtlarını silme işi SQL Server Agent'ta (uygulama hesabına silme hakkı verilmez).
- Yapılandırma: `appsettings.json` → ortam değişkenleri → Docker secrets (key-per-file). Sır depoda yok. Sır dosyalarını yalnız konteynerdeki uygulama kullanıcısı okuyabilir (0400). Her servise yalnız kendi sırları bağlanır: `migrator` modül parolalarını, `app` migration parolasını görmez (M-09).
- Sürüm sırası: imaj → migration SQL incelemesi → yedek → `migrator` → `app` → sağlık denetimi. Geri alma önceki `app` imajıyla.
- Log stdout'a JSON; sağlık uçları `/health/live`, `/health/ready`. OpenTelemetry metrikleri platform mühendisi toplayıcıyı kurunca açılır.

## Sonuçlar

- Az bileşen, kolay işletim. Tek örnek bakım sırasında kısa kesinti demektir; MVP için kabul edilir.
- Yedek ayrıntıları (tam/fark/günlük, kurum dışı aktarım) platform mühendisinin kılavuzundadır.
- Let's Encrypt için kurumun herkese açık alan adı ve 80/443 erişimi gerekir; yoksa kurum sertifikası vekile verilir.

## Açık

- Alan adı ve sertifika kaynağı (kurum).
- Kurum dışı yedek hedefi (H-06, hukukçu).
