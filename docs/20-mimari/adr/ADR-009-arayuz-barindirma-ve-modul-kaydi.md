# ADR-009: Arayüz barındırma ve modül kaydı

Durum: Önerildi (K2) · 16.12.2026

## Bağlam

React + TypeScript. Yeni modül uygulama kabuğu değiştirilmeden eklenmeli; kapalı modülün menüsü görünmemeli (REQ-GNL-01, ekran akışları Bölüm 1). Oturum çerezle yürüyor (ADR-005).

## Seçenekler

1. SPA ayrı kökten (ayrı konteyner/alan adı): CORS ve çapraz site çerez ayarı gerekir.
2. SPA Host'tan aynı kökten.
3. Mikro-ön yüz (module federation): bu ölçekte gereksiz.

## Karar

- Seçenek 2. Vite derleme çıktısı imaj oluşturulurken Host `wwwroot`'una kopyalanır; Host statik dosyaları ve `index.html` geri dönüşünü sunar.
- Modül kaydı: `src/frontend/src/modules/<name>/index.ts` bir `manifest` dışa aktarır (rotalar, menü öğeleri, sıra, gereken izin, Türkçe metin anahtarları). Kabuk `import.meta.glob` ile manifestleri bulur.
- Kabuk `GET /api/v1/identity/me` yanıtındaki izinler ve açık modül listesiyle menü ve rotaları süzer.
- Modüller birbirini içe aktarmaz (ESLint `no-restricted-imports`).
- API istemcisi OpenAPI belgesinden üretilir; araç frontend liderinin seçimidir (ADR-011 lisans kuralı).

## Sonuçlar

- Tek imaj, tek kök; CORS yok.
- Yeni modül backend'de Host kataloğuna bir satır, arayüzde yalnız kendi klasörünü ekler.
- Menü süzme yalnız kolaylıktır; yetki sunucuda denetlenir.
