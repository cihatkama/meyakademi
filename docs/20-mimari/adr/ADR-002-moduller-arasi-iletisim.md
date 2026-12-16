# ADR-002: Modüller arası iletişim: sorgu arayüzleri ve outbox'lı olaylar

Durum: Önerildi (K2) · 16.12.2026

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

- **Sorgu arayüzü**: okuma içindir, toplu çalışır, DTO döner. Kullanıcıya gidecek veriyi dönen metot kapsam ve gizleme kurallarını sahibi modülde uygular. Kapsamsız metotlar `...SystemQueries` arayüzündedir, yalnız işleyici ve arka plan işleri kullanır.
- **Olay**: Contracts'ta `sealed record`, `[IntegrationEvent("{module}.{olay}.v{n}")]`. Yayımlayan iş değişikliğiyle aynı işlemde outbox'a yazar. BuildingBlocks'taki dağıtıcı ~1 sn'de bir okur; abone işleyici işini ve inbox kaydını kendi şemasında tek işlemde yazar. En az bir kez teslim, sıra garantisi yok, 10 denemeden sonra başarısız işaretlenir ve sağlık denetimi uyarır.
- Olay yükü yalnız kimlik, tarih, sayı taşır. Kırıcı değişiklikte yeni sürüm (`v2`) yayımlanır, eskisi geçiş süresince sürer.
- Senkron bağımlılık grafiği döngüsüzdür (mimari.md Bölüm 3.1). Olay aboneliği ters yönde olabilir.

## Sonuçlar

- Yeni altyapı ve lisanslı paket yok; tutarlılık saniyeler içinde sağlanır.
- Arayüzler "hazırlanıyor" durumunu göstermeli (karne yayından hemen sonra).
- İşleyiciler sıradan bağımsız ve yinelenebilir yazılmalı; Analitik deneme bazında baştan hesaplar.
- Dağıtıcı ve inbox kodunu backend lideri BuildingBlocks'ta yazar; mimar inceler.
- Modül ayrı servise taşınırsa outbox bir mesaj aracısına bağlanabilir.
