# ADR-002: Modüller arası iletişim: sorgu arayüzleri ve outbox'lı olaylar

Durum: Önerildi (K2) · 16.12.2026 · A2-06'da güncellendi (arayüz türleri, M-05, M-07, M-13)

## Bağlam

Modül başka modülün tablosuna erişemez. Analitik, sonuç yayınlanınca ve düzeltilince güncellenmeli (REQ-ANL-11); ayrılan öğrencinin hesabı hemen kapanmalı (REQ-OGR-07); anonimleştirme tüm modüllere ulaşmalı (REQ-DEN-08). Bu tepkiler kaybolmamalı. Raporlama ve Analitik başka modüllerin verisini okumalı.

## Seçenekler

1. Paylaşılan tablolar veya şemalar arası görünüm: hızlı, sınırı yok eder.
2. Senkron arayüz çağrısıyla tepki (yayımlayan aboneleri çağırır): bağlılık artar, iki DbContext arasında atomiklik yok.
3. Mesaj aracısı (RabbitMQ vb.) + MassTransit: güvenilir; yeni altyapı, MassTransit v9 ticari lisans.
4. Süreç içi olay yayını (MediatR bildirimleri vb.): işlem sonrası kaybolabilir; MediatR ticari lisansa geçti.
5. Okuma için Contracts'ta sorgu arayüzü; tepki için yayımlayanın şemasında outbox, abonede inbox, süreç içi dağıtıcı.

## Karar

Seçenek 5.

- **Sorgu arayüzü**: okuma içindir, toplu çalışır, DTO döner. Dört tür vardır:

| Tür | Ad | Kapsam | Kim kullanır | MVP örnekleri |
|---|---|---|---|---|
| Kullanıcı sorgusu | `I<Ad>Queries` | Sahibi modül `ICurrentUser` ile kapsamı, durum filtresini ve gizlemeyi kendisi uygular. Kapsam dışı kayıt dönmez (tekil metotta `null`) | Uç nokta işleyicileri | `IStudentQueries`, `ITeachingScopeQueries`, `IReportQueries`, `IExamPreviewQueries` |
| Referans sorgusu | `I<Ad>CatalogQueries` | Kayıt düzeyi kapsam yok. Yalnız kişisel olmayan yapı verisini döner (kimlik, kod, ad, tarih) | Uç nokta işleyicileri ve işleyiciler; gösterim ve doğrulama için. Kullanıcının ne göreceğine karar vermek için kullanılmaz | `IAcademicCatalogQueries` |
| Sistem sorgusu | `I<Ad>SystemQueries` | Kapsamsız | Yalnız `Integration/` ve `Jobs/` (MT-15) | `IResultSystemQueries` |
| Komut | Açık ad | İşlemi sahibi modül doğrular | `mimari.md` Bölüm 3.1'de izinli yönde | `IAccountProvisioning` |

- Yeni arayüzlere ilişkin kurallar:
  - **`IReportQueries`** (Analytics → Reporting) bir kullanıcı sorgusudur. Küçük grup gizleme ve öğretmen kapsamı Analytics'te bir kez uygulanır. Kapsam dışı ya da hazır olmayan karne `null` döner; Reporting buna 404 veya "hazırlanıyor" yanıtı verir. Dışa aktarma denetim kaydını Reporting uç noktası yazar. `IReportQueries` ayrıca görüntüleme kaydı yazmaz, böylece aynı erişim iki kez kaydedilmez.
  - **`IExamPreviewQueries`** (Assessment → Analytics) bir kullanıcı sorgusudur, sistem sorgusu değildir. Assessment iki koşulu kendisi denetler: deneme `Verified` durumunda olmalı ve kullanıcıda `assessment.answer-keys.manage` izni bulunmalı. Koşullar sağlanmazsa veri dönmez. Dönüş tipi "yok" ile "Verified değil" durumunu ayırt edebilmelidir; Analytics bu ayrımla 404 veya `409 analytics.not-verified` döner. İmzayı analist kesinleştirir. Önizleme sonucu saklanmaz, okuma modeline yazılmaz ve olay yayımlamaz (T-10). Anahtar erişimi denetim kaydını Analytics uç noktası yazar.
  - **`IAcademicCatalogQueries`** bir referans sorgusudur. ÖĞT'nin şube kapsamı bu arayüzden değil, `ITeachingScopeQueries`'ten alınır.
- **Olay**: Contracts'ta `sealed record`, `[IntegrationEvent("{module}.{olay}.v{n}")]`. Yayımlayan iş değişikliğiyle aynı işlemde outbox'a yazar. BuildingBlocks'taki dağıtıcı ~1 sn'de bir okur; abone işleyici işini ve inbox kaydını kendi şemasında tek işlemde yazar. En az bir kez teslim, sıra garantisi yok, 10 denemeden sonra başarısız işaretlenir ve sağlık denetimi uyarır. **Denetim mesajları istisnadır (M-07)**: deneme sınırı yoktur. Bekleme artarak en çok 1 saate çıkar, sağlık denetimi ilk başarısız denemeden itibaren "degraded" döner. Teslim edilmemiş denetim mesajı temizlikte silinmez. Başarısız işaretli olay için elle yeniden oynatma komutu BuildingBlocks'tadır.
- **Kritik tepki senkron yapılır, olay yedek kalır (M-13)**: Ayrılışta Students, aynı istekte `IAccountProvisioning.DeactivateAsync` çağırır (Students → Identity yönü izinli). `students.student-left` olayı yine yayımlanır ve Identity'nin işleyicisi yinelenebilir kalır. İki DbContext tek işlemde olmadığı için sıra şöyledir: önce Students kaydı, sonra Identity çağrısı. Identity çağrısı başarısız olursa olay teslimi hesabı kapatır.
- Olay yükü yalnız kimlik, tarih, sayı taşır. Kırıcı değişiklikte yeni sürüm (`v2`) yayımlanır, eskisi geçiş süresince sürer.
- Senkron bağımlılık grafiği döngüsüzdür (mimari.md Bölüm 3.1). Olay aboneliği ters yönde olabilir. Abone, olay tipine erişmek için yayımlayanın Contracts projesine referans verir. Bu referansla yalnız olay tipleri kullanılabilir; aynı projedeki sorgu arayüzleri kullanılamaz (MT-01, MT-11).

## Sonuçlar

- Yeni altyapı ve lisanslı paket yok; tutarlılık saniyeler içinde sağlanır.
- Arayüzler "hazırlanıyor" durumunu göstermeli (karne yayından hemen sonra).
- İşleyiciler sıradan bağımsız ve yinelenebilir yazılmalı; Analitik deneme bazında baştan hesaplar.
- Dağıtıcı ve inbox kodunu backend lideri BuildingBlocks'ta yazar; mimar inceler.
- Arayüz türü adın sonekinden anlaşılır. Kapsamsız arayüzün uç noktada kullanılması mimari testle engellenir (MT-15, M-05). Arayüz listesinin bağlayıcı hali sistem analistinin `api/moduller-arasi.md` belgesidir.
- Modül ayrı servise taşınırsa outbox bir mesaj aracısına bağlanabilir.
