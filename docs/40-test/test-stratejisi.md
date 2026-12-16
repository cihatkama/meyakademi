# Test stratejisi

A2-04 · 16.12.2026 · Durum: K2 onayı bekliyor. Henüz hiçbir test yazılmadı veya çalıştırılmadı.

İzlenebilirlik: `izlenebilirlik.md`. Kaynaklar: `docs/10-analiz`, `docs/20-mimari`.

## 1. İlkeler

- Testi olmayan kabul ölçütü karşılanmamış sayılır. Ölçüt kimliği `HK-xxx-nn#no` biçimindedir.
- Her davranış değişikliği testiyle gelir.
- Gerçek SQL Server kullanılır (Testcontainers); bellek içi veri tabanı yoktur. Zaman `TimeProvider` ile sabitlenir.
- Testler sıradan bağımsızdır, veriyi sıfırlamaya dayanmaz. Sabit süreli bekleme kullanılmaz; outbox sonucu zaman aşımlı yoklamayla beklenir.
- Her test gereksinim ve ölçüt kimliğini taşır. xUnit: `[Trait("Req","REQ-SNV-09")]`, `[Trait("AC","HK-SNV-03#1")]`. Playwright: `tag: ['@REQ-SNV-09','@HK-SNV-03#1']`.
- Testi olmayan ölçütü listeleyen bir denetim A3'te eklenir (ek paket yok). O zamana kadar tablo elle tutulur.

## 2. Katmanlar

| Kod | Katman | Kapsam | Araç | Yer | Yazan | Ne zaman |
|---|---|---|---|---|---|---|
| B | Birim | Domain kuralları, net ve istatistik hesapları, durum geçişleri | xunit.v3 | `<Modul>.Tests` | Geliştirici | Her commit |
| E | Entegrasyon | Uç nokta, DB, kapsam, denetim, olay, Türkçe harmanlama; modüller arası akışlar | xunit.v3, Testcontainers.MsSql, `Mvc.Testing` | `<Modul>.Tests`, `tests/integration` | Geliştirici, test mühendisi | Her PR |
| M | Mimari | MT-01..MT-14 (`modul-sozlesmesi.md` Bölüm 5), arayüzde içe aktarma yasağı | Yansıma, csproj, EF meta verisi, ESLint | `tests/architecture` | Backend lideri | Her commit |
| S | Sözleşme | API, olay ve arayüz istemcisi uyumu | xunit.v3, derleme | `tests/integration` | Test mühendisi | Her PR |
| U | Uçtan uca | Kritik yolculuklar, telefon genişliği, yazdırma, erişilebilirlik | Playwright | `tests/e2e` | Otomasyon test mühendisi | Her PR (duman), ana dalda tümü |
| Y | Yük | Bölüm 5 | Bölüm 3 | `tests/load` | Performans-güvenlik testçisi | A5, sürüm öncesi |
| G | Güvenlik | Yetki, oturum, dosya, sızıntı, taşıma, bağımlılık | Aşağıda | `tests/security` | Performans-güvenlik testçisi | Her PR (otomatik), A5 (tam) |
| İ | İnceleme ve tatbikat | Yedek, geri dönüş, sertifika, veri kaynağı | Kanıtlı kontrol listesi | `docs/40-test` | Platform mühendisi; QA onaylar | A5, A6, üç ayda bir |

### Zorunlu içerik

- **E:** her uç noktada başarılı yol, 400, her rol için izin (2xx) ve ret (403), anonim 401, kapsam dışı 404, varsa 409, denetim kaydı, hata gövdesinde kişisel veri yokluğu.
- **E (olay ve KVKK):** aynı olayın iki kez teslimi tek etki yapar; anonimleştirme sonrası hiçbir şemada ad, numara veya serbest metin kalmaz (7 gün içinde silinecek outbox satırları ayrıca denetlenir).
- **B (istatistik):** `docs/10-analiz/ornek-veri` dosyaları doğrudan girdi ve beklenen değerdir; kopyalanıp elle değiştirilmez. İstatistik tanımı Bölüm 16.2'deki politika farkları ve yarım değer yuvarlaması da sınanır.
- **S:**
  - Üretilen OpenAPI belgesi depodaki onaylı kopyayla karşılaştırılır; onaysız fark testi düşürür.
  - Onaylı kopya `docs/20-mimari/api` sözleşmesiyle uyumlu olmalıdır.
  - Her olay sürümü için örnek JSON saklanır ve yeni kodla okunur.
  - Üretilen TypeScript istemcisi derlenir.
- **U:** en az şu yolculuklar: giriş ve TOTP; içe aktarma; deneme, anahtar, optik, yayın; öğrenci karnesi (360 px ve A4); düzeltme; rapor dışa aktarma; kapalı modül.

### Güvenlik testleri

| Konu | Yöntem |
|---|---|
| IDOR ve kapsam (T-01), yayın öncesi erişim (T-10) | E testleri; rol x uç nokta matrisi |
| Oturum, CSRF, TOTP, hız sınırı, kademeli gecikme | E testleri |
| Dosya saldırıları: XXE, zip bombası, makro, boyut ve satır sınırı, formül (B-11, B-16) | Sentetik zararlı dosyalarla E testleri |
| Küçük grup çıkarımı (T-02) | API, PDF ve Excel içeriği denetlenir |
| Log ve URL'de kişisel veri (GNL-07) | Testte log yakalanır, sentetik ad ve numaralar aranır |
| TLS, HSTS, SQL şifreleme (GNL-08) | Compose ortamında sınama |
| Bilinen açık ve sır taraması | `dotnet list package --vulnerable --include-transitive`, `npm audit`, gitleaks |
| Dinamik tarama | OWASP ZAP (yalnız test ortamında) |

## 3. Araçlar ve onay bekleyenler

`ADR-011` listesindekiler (xunit.v3, Testcontainers.MsSql, `Mvc.Testing`, Playwright) doğrudan kullanılır. Test koşucusu olarak Microsoft.Testing.Platform önerilir; VSTest seçilirse gereken ek paketler ADR-011'e eklenmelidir.

Aşağıdakiler listede yoktur; mimar onayı ve lisans doğrulaması gerekir. Lisanslar çevrimiçi doğrulanmadı.

| Araç | Gerekçe | Lisans (bilinen) | Gerekli olduğu an |
|---|---|---|---|
| Apache JMeter (Java ister) | Yük testi. k6 AGPL olduğu için ADR-011 kuralına takılır | Apache-2.0 | A5 |
| `@axe-core/playwright` | Otomatik WCAG denetimi (GNL-05) | MPL-2.0 | A3 |
| Arayüz birim test aracı (ör. Vitest) | Arayüz bileşen testleri | MIT | A3, frontend lideri ister |
| OWASP ZAP, gitleaks | Güvenlik taraması | Apache-2.0, MIT | A3 (gitleaks), A5 (ZAP) |

Kod kapsama yüzdesi için eşik ve paket yoktur; ölçü, kabul ölçütlerinin testle karşılanmasıdır.

## 4. Sentetik veri

- Gerçek öğrenci veya personel verisi depoya, teste ve ajan bağlamına alınmaz. Canlı veriden kopya veya maskeleme de yapılmaz.
- Üretici `tests/seed` altındadır, sabit tohumla aynı veriyi üretir, paket gerektirmez. Modül testleri `BuildingBlocks.Testing` sentetik kullanıcılarını kullanır.
- Adlar uydurma listeden gelir ve İ, ı, Ş, Ğ içerir. T.C. kimlik no gerekmez; yok sayılan sütun testlerinde açıkça sahte değer (`00000000000`) kullanılır.
- Test parolaları ve TOTP anahtarları çalışma anında üretilir; depoya yazılmaz.
- Yük veri seti: 1.000 öğrenci, 80 personel, tüm roller ve alanlar; bir yıllık 30 TYT ve 15 AYT/YDT yayınlanmış deneme (varsayım), denetim kayıtları dahil.
- Sınır verisi: 9 ve 10 kişilik gruplar, fark 8, eşit netler, girmeyen, geç katılan, iptal soru, mezun (ayar açık).

## 5. Performans hedefleri

| Hedef | Değer | Kaynak |
|---|---|---|
| Eşzamanlı kullanıcı | 500 (1.000 öğrenci, 80 personel) | REQ-GNL-03 |
| Liste ekranı uç noktaları | p95 < 500 ms | REQ-GNL-03 |
| İstatistik ve karne uç noktaları | p95 < 2 sn | REQ-GNL-03 |
| Hata oranı (5xx ve zaman aşımı) | < %0,1 | Varsayım |

- Senaryolar: sonuç günü karne yığılması; personel karışık kullanımı; yük altında yayın ve düzeltme; toplu giriş.
- Koşu: 5 dk ısınma, 30 dk sabit yük, düşünme süresi 5-15 sn (varsayım). p95 sunucu yanıtıdır ve her uç nokta için ayrı raporlanır.
- Giriş, PDF/Excel dışa aktarma ve optik aktarım için hedef tanımlı değildir; ölçülür ve raporlanır.
- Ortam canlıya eşdeğer compose kurulumu ve Standard sürüm sınırlarıyla SQL Server olmalıdır. Donanım rapora yazılır.
- Tek IP'den yük, hız sınırına takılır. Sınır yalnız yük ortamında ayarla yükseltilir; sınırın kendisi G testinde doğrulanır.
- A4.4 sonunda ön ölçüm alınır (kapı değil); bağlayıcı ölçüm A5'tedir.

## 6. Ortam ve ön koşullar (A3)

| Ön koşul | 16.12.2026 durumu |
|---|---|
| Node.js (güncel LTS) ve npm kurulumu; ardından Playwright tarayıcıları | **Eksik.** Kurulmadan arayüz ve U testleri çalışamaz; A3 ön koşuludur |
| Docker Desktop çalışır durumda (Testcontainers) | Kurulu; denetim sırasında daemon kapalıydı |
| SQL Server 2025 konteyner imajı | Yerel imaj görülmedi; A3'te indirilmeli |
| .NET SDK 10.0.403 | Kurulu |

CI'da Docker'lı bir çalıştırıcı gerekir.

## 7. Atlanan ve kararsız testler

- Atlanan (`Skip`, `test.skip`, `fixme`), filtrelenen veya devre dışı her test teslim raporunda ad, neden, sorumlu ve bitiş koşuluyla listelenir.
- Aynı kodda bir geçip bir kalan test kararsızdır. Yeniden denemeyle geçmesi GEÇTİ sayılmaz; Playwright'ta `retries: 0`, `forbidOnly: true`.
- Atlanan veya kararsız testin kapsadığı ölçüt karşılanmamış sayılır.

## 8. Modül teslim ölçütü

Karar **GEÇTİ** veya **KALDI** olur; koşullu geçiş yoktur. Testleri QA lideri kendisi çalıştırır. GEÇTİ için tümü gerekir:

1. `dotnet build` uyarısız; arayüz derlemesi ve lint hatasız.
2. Modülün, önceki modüllerin ve mimari testlerin tümü geçer (B, E, M, S, U).
3. `izlenebilirlik.md`'de o aşamaya atanan her ölçütün en az bir geçen testi vardır.
4. Her uç nokta için rol bazlı izin ve ret testi vardır.
5. `modul-sozlesmesi.md` Bölüm 7 listesi tamamdır (migration incelemesi, modül kapalı sınaması dahil).
6. Açık kritik veya yüksek hata ve güvenlik bulgusu yoktur.
7. Komutlar, çıktı özeti, geçen/kalan/atlanan/kararsız sayıları rapordadır.

Sonraki aşamaya atanmış ölçütler raporda "henüz karşılanmadı" olarak listelenir.

**K3 (iskelet):** giriş ekranından veri tabanına bir U testi, mimari testler, her katman için en az bir örnek test ve CI'da yeşil koşu.

**K5 (yayın):** tablodaki tüm ölçütler karşılanmış; Y, G ve İ sonuçları raporlanmış olmalıdır.
