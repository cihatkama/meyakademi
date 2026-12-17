# K3 mimari uygunluk incelemesi (yürüyen iskelet)

Yazılım mimarı · 17.12.2026 · Dal `chore/proje-kurulumu`, son commit `b837529`

**Karar: Koşullu geçti.** Mimari açıdan engelleyici bulgu yok. Bulgular Bölüm 6'da, koşullar Bölüm 7'de.

Yöntem: kaynak ve belgeler okunarak statik inceleme. Bu incelemede hiçbir derleme, test veya komut çalıştırılmadı; test sonuçlarına ilişkin her ifade test kodunun okunmasına dayanır.

## 1. Kapsam

| # | Konu | Sonuç |
|---|---|---|
| 1 | Önceki incelemenin düzeltmeleri (commit `a5d364f`: doğrulama kaydı, MT-04, MT-18) | Uygun |
| 2 | Host'tan SPA sunumu: varsayılan ret korunuyor mu, `mimari.md` Bölüm 6 sırasından sapma kabul edilebilir mi | Korunuyor; sapma kabul edildi, belgelere işlendi |
| 3 | Arayüz iskeletinin modül sözleşmesine uyumu, manifest'e eklenen `messages` alanı | Uygun; sözleşme Adım 11 kesinleştirildi |
| 4 | `lightningcss` (MPL-2.0) ve ADR-011 kuralı | Uygun; kural derleme araçlarını kapsayacak şekilde netleştirildi |

İskeletin K3 çıkış ölçütü (süreç tanımı, A3): "Giriş ekranından veri tabanına uçtan uca çalışan boş sistem, CI". Giriş ekranı Host kökünden açılıyor, `/health/ready` üzerinden SQL Server'a gerçek sorgu atıyor (`SqlServerHealthCheck.cs:32-50`) ve Playwright bunu taklit olmadan sınıyor (`tests/e2e/specs/giris.spec.ts:5-30`). Modül olmadığı için başka bir uç nokta yolu yok; bu A3 için yeterlidir.

## 2. Önceki incelemenin düzeltmeleri

| Düzeltme | Kanıt | Sonuç |
|---|---|---|
| Doğrulama kaydı: her modül kendi `AddValidation()` çağrısını yapar, Host çağırmaz | ADR-008:32-46; sözleşme Adım 5 (`services.AddValidation()`); sahte modül `TestHost.cs:37`; 400 alan hatası testi `PipelineTests.cs:81-91` | Uygun |
| MT-04 gevşetildi: modül sınıfı + `Features.` altında üst düzey `sealed record`/`enum` | Sözleşme Z-03, MT-04; ADR-001:21; `mimari.md` Bölüm 4 proje içi düzen; test `ModuleRuleTests.cs:7-29`, örnekler `ModuleRuleFixtures.cs` | Uygun. Katalog boş olduğu için üretim denetimi şimdilik boş geçer; kuralın kendisi altı örnekle sınanıyor |
| MT-18 eklendi: doğrulanan tipler etkin public, derleme `AddValidation` çağırır | Sözleşme MT-18; test `ValidationTests.cs:12-99` (gizli tip, iç içe gizli tip, skaler parametre, kayıt yokluğu) | Uygun. Test parametre düzeyindeki özniteliği de sayıyor; sözleşme ifadesi buna göre düzeltildi (B-08) |

ADR-008:46'daki varsayım (birden çok derlemenin çözümleyicileri birleşir) hâlâ açık; ilk iki modülün 400 testleriyle doğrulanacak.

## 3. SPA sunumu

İncelenen: `src/backend/Host/MeyAkademi.Host/Program.cs:39-68`, `SpaExtensions.cs:1-46`, `src/backend/BuildingBlocks/MeyAkademi.BuildingBlocks.Tests/SpaTests.cs`, `tests/e2e/specs/anonim-api.spec.ts`.

### 3.1 Varsayılan ret korunuyor mu

Evet.

- Uç nokta eklenmiyor; MT-08 anonim listesi değişmedi (`EndpointTests.cs:14`: yalnız sağlık ve OpenAPI).
- Yol çevirme yalnız uç nokta bulunamayan, uzantısız GET/HEAD isteklerinde ve `/api`, `/health`, `/openapi` dışındaki yollarda yapılıyor (`SpaExtensions.cs:22-28`). Çevrilen yol yalnız `wwwroot/index.html` olabilir.
- Statik dosya ara katmanı yalnız `wwwroot`'taki dosyayı sunuyor; bulamazsa istek yetkilendirmeye düşüyor. Uç nokta olmayan isteğe de yedek politika (tam oturum) uygulandığı için anonim 401 dönüyor. `ServeUnknownFileTypes` kapalı (varsayılan).
- Testler: kabuk ve varlıklar anonim 200; `/api`, büyük harfli `/API/...`, `/health`, `/openapi/...`, var olmayan varlık, `/appsettings.json`, POST ile kök ve istemci yolu anonim 401 ProblemDetails; kabuk derlenmemişse `/` 401 (`SpaTests.cs:24-95`). Uçtan uca: anonim `/api` istekleri 401, `no-store`, çerez yok (`anonim-api.spec.ts`).
- Güvenlik başlıkları `OnStarting` ile statik yanıtlara da ekleniyor (`Program.cs:41-56`); e2e CSP ihlali olmadığını ve tek kök kullanıldığını sınıyor (`giris.spec.ts:27-29`). `vite.config.ts:10` `data:` gömmeyi kapatıyor; kaynakta satır içi stil, `innerHTML` veya tarayıcı deposu kullanımı yok.

### 3.2 Bölüm 6 sırasından sapma

Belgedeki sıra: "... uç noktalar → SPA geri dönüşü". Uygulamada geri dönüş, statik dosyalardan önce bir yol çevirme ara katmanı.

Kabul edildi. Gerekçe:

1. `WebApplication` yönlendirmeyi hattın başına örtük olarak eklediği için `context.GetEndpoint()` bu noktada dolu. "Uç nokta yoksa kabuk" anlamı, "uç noktalardan sonra geri dönüş" ile aynı.
2. Alternatif `MapFallbackToFile(...).AllowAnonymous()` anonim bir uç nokta ekler; MT-08 ve MT-16 istisna listelerine girer ve bilinmeyen `/api` yollarını yakalamasın diye ek kısıt ister. Seçilen yol daha az istisna ve daha az kodla aynı sonucu veriyor.
3. Ek katman, paket veya soyutlama yok.

Belgeler güncellendi: `mimari.md` Bölüm 6 (gerçek sıra ve geri dönüş kuralı), ADR-009 "SPA geri dönüşünün uygulanması".

## 4. Arayüz iskeleti ve modül sözleşmesi

İncelenen: `src/frontend/src/shell/module-manifest.ts`, `registry.ts`, `modules.ts`, `App.tsx`, `eslint.config.js`, `registry.test.ts`.

- `import.meta.glob('../modules/*/index.ts')` ile keşif (`modules.ts:5-7`): yeni modül kabuğu değiştirmiyor (REQ-GNL-01, ADR-009).
- Menü ve rota süzme `/me`'deki açık modül listesine ve izinlere göre (`registry.ts:35-72`); kapalı modülün rotası "bulunamadı" (`registry.test.ts:36-40`). Oturum yokken uydurma kullanıcı üretilmiyor (`App.tsx:12-13`).
- Modül sınırı: `mey/module-boundaries` kuralı modüller arası, ayrıca kabuk ve `shared`'den modüllere içe aktarmayı yasaklıyor (`eslint.config.js:12-35`). Sözleşmedeki `no-restricted-imports`'tan daha sıkı; sözleşme metni güncellendi.
- **`messages` alanı** (`module-manifest.ts:22-23`): Kabuk menü başlığını modülü içe aktarmadan çözebilsin diye gerekli; ADR-009'daki "Türkçe metin anahtarları"nın tamamlayıcısı. Açılışta anahtar-metin eşleşmesi denetleniyor (`registry.ts:27-29`). Uygun. Kurallar sözleşme Adım 11'e yazıldı: değerler modülün `texts.tr.ts` dosyasından gelir, yalnız kabuğun modülü yüklemeden göstereceği metinler (menü) konur, sayfa metinleri sayfayla tembel yüklenir.
- Sözleşmedeki `src/modules/<name>/i18n/` yolu uygulamadaki kalıba (`texts.tr.ts`, bkz. `shell/texts.tr.ts`) çekildi.

## 5. `lightningcss` ve ADR-011

- `package-lock.json:2241-2248`: `vite` 8.4.4 `lightningcss`'e doğrudan bağımlı. `package-lock.json:1475-1503`: `lightningcss` 1.33.0, `"dev": true`, `"license": "MPL-2.0"`; platform ikili paketleri de MPL-2.0.
- ADR-011 kuralı: MPL-2.0 yalnız ürüne girmeyen ve değiştirilmeden kullanılan geliştirme/test araçlarında kabul edilir. `lightningcss` derleme sırasında çalışır, kodu ürüne girmez; ürettiği küçültülmüş CSS lisansa tabi kod değildir. Yama yok. **Uygun.**
- ADR-011 "Kural" bölümüne derleme araçları için üç koşul yazıldı: npm'de `dev`, çalışma zamanı imajına `node_modules` girmez, yama yok. İkinci koşul Dockerfile yazılınca doğrulanmalı (B-12).
- Diğer npm lisansları (kilit dosyası üst verisi): MPL-2.0 dışında MIT, ISC, Apache-2.0, BSD-2/3, BlueOak-1.0.0 (`minimatch`, `@isaacs/nonrecursive-glob-match`, ikisi de `dev`, izin verici). Üründe yalnız `react`, `react-dom`, `scheduler` var, üçü de MIT.

## 6. Bulgular

Engelleyici bulgu yok.

| No | Önem | Yer | Bulgu | Öneri | Sahip |
|---|---|---|---|---|---|
| B-01 | Engelleyici değil (belge, düzeltildi) | `mimari.md` Bölüm 6; `Program.cs:58-59` | Gerçek sıra belgeden farklıydı (SPA yol çevirme, `UseStatusCodePages`) | Belge güncellendi; ADR-009'a karar eklendi | Mimar (yapıldı) |
| B-02 | Engelleyici değil | `Program.cs:39-61` | ForwardedHeaders, hız sınırı ve antiforgery yok. Caddy arkasında istemci IP'si ve şema bunlara bağlı | İlk giriş uç noktasıyla (A4.1) Bölüm 6 sırasıyla eklenir; IP başına sınır ForwardedHeaders olmadan doğru çalışmaz | Backend takım lideri |
| B-03 | Engelleyici değil | `SpaExtensions.cs:24` | Noktalı istemci yolu (ör. `/rapor/2026.1`) dosya sayılır; derin bağlantıda anonim 401 | Kural sözleşme Adım 11'e ve ADR-009'a yazıldı. `collectManifests` (`registry.ts:23-26`) noktalı rotayı reddedebilir | Frontend takım lideri |
| B-04 | Engelleyici değil | `SpaExtensions.cs:34-42`; `vite.config.ts` | `wwwroot` anonim okunur; içerik denetimi derleme kuralına dayanır | ADR-009'a yazıldı: yalnız `vite build` çıktısı, canlıda source map yok. `build.sourcemap` açılırsa yalnız geliştirme modunda | Frontend lideri, platform mühendisi |
| B-05 | Engelleyici değil (A4.1 giriş koşulu) | `tests/architecture/` | MT-05, MT-06, MT-11 (b), MT-13..17 ve MT-09/MT-10'un bir kısmı yok. Modül olmadığı için şimdilik beklenen durum, ama ilk modül bunlar olmadan birleşirse sınırlar denetimsiz kalır | Sözleşme Bölüm 5'e "Uygulama durumu" tablosu eklendi: ilk modül PR'ı, "ilk modülle" yazan denetimlerle birlikte birleşir | Backend takım lideri |
| B-06 | Engelleyici değil | `registry.ts:15-32` | Manifest izin kodlarının `{name}.` ile başlaması ve menü yolunun modülün rotalarından biri olması denetlenmiyor | Açılış denetimine eklenebilir (iki satır). Yapılmazsa inceleme kuralı olarak kalır (sözleşme Adım 11) | Frontend takım lideri |
| B-07 | Engelleyici değil | `module-manifest.ts:4` | Parametreli rota yok; A4'te öğrenci ayrıntısı gibi ekranlar için gerekecek | İlk gereken ekranda eklenir; parametre yalnız GUID (sözleşme Adım 11) | Frontend takım lideri |
| B-08 | Engelleyici değil (belge, düzeltildi) | Sözleşme MT-18; `ValidationTests.cs:89` | Test parametre düzeyindeki `ValidationAttribute`'ü de sayıyordu, sözleşme yalnız tipleri anıyordu | Sözleşme ifadesi teste uyduruldu | Mimar (yapıldı) |
| B-09 | Engelleyici değil | `docs/40-test/test-stratejisi.md:22` | "MT-01..MT-14" yazıyor; sözleşmede MT-18'e kadar var | "MT-01..MT-18" olarak düzeltilmeli (yazma alanım dışında) | QA takım lideri |
| B-10 | Engelleyici değil | ADR-011:34-35 | Vitest ve ESLint kurulu ama "Doğrulandı: Hayır". Kilit dosyası üst verisi: `vitest` 5.1.2 MIT, `eslint` 10.17.0 MIT, `typescript` 6.0.3 Apache-2.0, `vite` 8.4.4 MIT. NuGet tarafında xunit.v3, Microsoft.Testing.Platform, Testcontainers.MsSql, `Microsoft.AspNetCore.Mvc.Testing` da "Hayır" | Satırlar paketi ekleyen lider tarafından doğrulanıp işlenmeli (ADR-011 "Bağlam") | Frontend ve backend takım liderleri |
| B-11 | Engelleyici değil | `deploy/pipeline/ci.ps1:44` | ADR-011 npm lisans dökümü ister; CI'da otomatik lisans denetimi yok, yalnız `npm audit` var | Yeni paket gerekmeden: `package-lock.json`'daki `license` alanlarını izinli listeyle karşılaştıran betik; MPL-2.0 yalnız `"dev": true` ise geçer | DevOps |
| B-12 | Engelleyici değil | ADR-011 Kural; Dockerfile yok | Derleme aracı koşulu (2): imaja `node_modules` girmemeli | Dockerfile çok aşamalı yazılır; son aşamaya yalnız `dotnet publish` çıktısı ve `vite build` çıktısı kopyalanır | Platform mühendisi |
| B-13 | Engelleyici değil (belge, düzeltildi) | ADR-011 SqlClient notu; Host `bin/.../runtimes/linux-x64/native/libmsalruntime.so` | ADR "Linux'ta yerel ikili kullanılmaz" diyordu; MSAL yerel ikilisi Linux için de çıktıya kopyalanıyor (broker etkin değilse yüklenmez) | ADR-011 düzeltildi; platform mühendisinin lisans doğrulaması bu dosyayı da kapsar | Mimar (yapıldı), platform mühendisi |

## 7. K3 koşulları

1. **CI'da yeşil koşu kanıtı.** K3 çıkış ölçütü CI'yı içeriyor. `durum.md`'ye göre hat yerelde çalıştı, hiçbir CI sunucusunda çalışmadı (uzak depo yok). Bu incelemede de test çalıştırılmadı. Koşu kaydı (backend testleri, mimari testler, arayüz lint/typecheck/test/build, Playwright `@K3`) K3 kaydına eklenmeli. Sorumlu: proje yöneticisi ve QA lideri.
2. **A4.1 giriş koşulu (K3'ü durdurmaz):** B-05. İlk modül PR'ı, sözleşme Bölüm 5 "Uygulama durumu" tablosunda "ilk modülle" yazan mimari testlerle birlikte birleşir.

Koşul 1 karşılanınca karar "geçti" olur. Yazılım mimarının ayrıca onayı gerekmez; QA liderinin K3 kararı ayrıdır.

## 8. Bu incelemede belgelerde yapılan değişiklikler

- `mimari.md`: Bölüm 6 istek hattı sırası ve SPA geri dönüşü kuralı; Bölüm 13 manifest `messages`.
- `adr/ADR-009-arayuz-barindirma-ve-modul-kaydi.md`: "SPA geri dönüşünün uygulanması" kararı; manifest `messages`.
- `adr/ADR-011-kutuphaneler-ve-lisanslar.md`: derleme araçları ve MPL-2.0 koşulları, `lightningcss` satırı, MSAL yerel ikili düzeltmesi.
- `modul-sozlesmesi.md`: Adım 11 manifest örneği ve alan kuralları, arayüz sınır kuralının adı, MT-18 ifadesi, Bölüm 5 "Uygulama durumu".
