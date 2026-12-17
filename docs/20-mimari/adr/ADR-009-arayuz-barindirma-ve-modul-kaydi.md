# ADR-009: Arayüz barındırma ve modül kaydı

Durum: Önerildi (K2) · 16.12.2026 · A2-06'da güncellendi (M-04) · K3 incelemesinde güncellendi (SPA geri dönüşünün uygulanması, manifest `messages` alanı)

## Bağlam

React + TypeScript. Yeni modül uygulama kabuğu değiştirilmeden eklenmeli; kapalı modülün menüsü görünmemeli (REQ-GNL-01, ekran akışları Bölüm 1). Oturum çerezle yürüyor (ADR-005).

## Seçenekler

1. SPA ayrı kökten (ayrı konteyner/alan adı): CORS ve çapraz site çerez ayarı gerekir.
2. SPA Host'tan aynı kökten.
3. Mikro-ön yüz (module federation): bu ölçekte gereksiz.

## Karar

- Seçenek 2. Vite derleme çıktısı imaj oluşturulurken Host `wwwroot`'una kopyalanır; Host statik dosyaları ve `index.html` geri dönüşünü sunar.
- Modül kaydı: `src/frontend/src/modules/<name>/index.ts` bir `manifest` dışa aktarır (rotalar, menü öğeleri, sıra, gereken izin, Türkçe metin anahtarları ve bu anahtarların metinleri `messages`). Kabuk menü metnini modülü içe aktarmadan `messages`'tan çözer; alanlar `modul-sozlesmesi.md` Adım 11'dedir. Kabuk `import.meta.glob` ile manifestleri bulur.
- Kabuk `GET /api/v1/identity/me` yanıtındaki izinler ve açık modül listesiyle menü ve rotaları süzer.
- Modüller birbirini içe aktarmaz (ESLint `no-restricted-imports`).
- API istemcisi OpenAPI belgesinden üretilir; araç frontend liderinin seçimidir (ADR-011 lisans kuralı).
- **Güvenlik başlıkları (M-04)**: Host, API ve SPA dahil tüm yanıtlara şu başlıkları ekler: `Content-Security-Policy: default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'`, `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer`. Başlıklar Caddy'de değil Host'ta eklenir; böylece entegrasyon testleri de görür. HSTS Caddy'de kalır. Satır içi betik ve stil kullanılmaz; Vite çıktısı buna uygundur. Grafik kütüphanesi satır içi stil isterse CSP'deki `style-src` gevşetmesi mimar onayıyla yapılır. `dangerouslySetInnerHTML` ESLint kuralıyla yasaktır.

### SPA geri dönüşünün uygulanması (A3, K3 incelemesi)

Bağlam: Derin bağlantı (ör. `/denemeler`) anonim kullanıcıya da kabuğu döndürmeli; kabuk giriş ekranını kendisi gösterir. Yedek yetkilendirme politikası tam oturum ister (ADR-006).

Seçenekler:
1. `MapFallbackToFile("index.html").AllowAnonymous()`: anonim bir uç nokta ekler. MT-08 anonim listesine ve MT-16'ya istisna girer; geri dönüş uç noktası bilinmeyen `/api` yollarını da yakalamasın diye ayrıca kısıt ister.
2. Uç nokta eklemeden, statik dosya ara katmanından önce yol çevirme.

Karar: **Seçenek 2** (`src/backend/Host/MeyAkademi.Host/SpaExtensions.cs`).
- Yol yalnız şu koşulların hepsi tutarsa `/index.html`'e çevrilir: yönlendirme uç nokta bulmadı, yöntem GET/HEAD, yolda dosya uzantısı yok, yol `/api`, `/health`, `/openapi` ile başlamıyor.
- `wwwroot` anonim okunur. Bu yüzden `wwwroot` yalnız `vite build` çıktısını içerir (`--emptyOutDir`); kaynak eşlem dosyası (source map) canlı derlemede üretilmez; depoya yazılmaz (`.gitignore`). İçeriğe sunucu yapılandırması, sır veya veri dosyası konmaz.
- `wwwroot`'ta bulunmayan her yol yetkilendirmeye düşer: anonim 401, ProblemDetails.
- `index.html` `Cache-Control: no-cache` ile sunulur (eski kabuk silinmiş varlık adlarını istemesin); güvenlik başlıkları statik yanıtlara da eklenir.
- İstemci rota yolunda nokta (`.`) bulunmaz; noktalı yol dosya sayılır ve kabuğa dönmez. Host'un modül dışı uç noktaları `/health` veya `/openapi` altında kalır.
- Doğrulama: `MeyAkademi.BuildingBlocks.Tests/SpaTests.cs` (kabuk ve varlıklar anonim, diğer her şey 401) ve Playwright `tests/e2e/specs/giris.spec.ts`, `anonim-api.spec.ts`.

## Sonuçlar

- Tek imaj, tek kök; CORS yok.
- Yeni modül backend'de Host kataloğuna bir satır, arayüzde yalnız kendi klasörünü ekler.
- Menü süzme yalnız kolaylıktır; yetki sunucuda denetlenir.
