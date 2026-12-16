# ADR-012: Öğrencinin hedef bölüm seçiminin sahipliği

Durum: Önerildi (K2) · 16.12.2026 · A2-06

## Bağlam

- REQ-OGR-03: öğrenciye bir veya daha çok hedef bölüm ve puan türü atanır. Ekran akışlarına göre KY ve REH öğrenci kaydından girer, ÖĞR karnesinde görür. REQ-ANL-06: hedefe uzaklık, ÖDS'nin girdiği hedef bölüm verisine göre hesaplanır.
- A2-01'de seçim Öğrenci modülüne, hedef bölüm kataloğu ve yıllık taban verisi Analitik'e verildi. A2-02 veri modelinde `students.TargetPrograms` satırı `TargetProgramId →analytics` ile birlikte istemciden gelen `ProgramName` ve `ScoreType` kopyasını tutuyor.
- `mimari.md` Bölüm 3.1'e göre Students, Analytics'i senkron çağıramaz (Analytics → Students yönü var; ters yön döngü olur). Bu yüzden Öğrenci modülü eklenen hedef bölümün var ve etkin olduğunu, ad ve puan türünün doğru olduğunu doğrulayamıyor; istemcinin gönderdiği değere güvenmek zorunda kalıyor.

## Seçenekler

1. Students → Analytics senkron bağımlılığı: senkron grafikte döngü; ADR-002 yasaklar.
2. Doğrulamasız saklama, uyuşmazlığı okumada gösterme: geçersiz kimlik ve yanlış ad/puan türü kaydedilir, istemci verisine güvenilir, ad kopyası bayatlar.
3. Analytics katalog değişikliğini olayla yayımlar, Students yerel kopya tutar: tek bir doğrulama için yeni olay, tablo ve işleyici.
4. Katalog Akademik Yapı'ya taşınır, yıllık taban puanları Analytics'te kalır: tek kavram iki modüle bölünür, ÖDS kataloğu iki ayrı yerden yönetir.
5. Öğrencinin hedef seçimi Analitik'e taşınır; katalog ve seçim aynı şemada olur.

## Karar

Seçenek 5.

- Seçim `analytics` şemasında tutulur (tablo adı analistin; öneri `StudentTargets`: `StudentId →students`, `TargetProgramId` FK, `CreatedByUserId`, `CreatedAt`, `RemovedAt?`). Ad ve puan türü kopyalanmaz, katalogdan okunur. Doğrulama şema içi FK ve katalogdaki `IsActive` denetimidir. Pasif hedef bölüm yeni seçimde reddedilir, mevcut seçimde kalır.
- Uç noktalar `/api/v1/analytics/students/{studentId}/targets` altındadır. İzin kodları `analytics.` önekiyle yeniden adlandırılır (MT-09), ör. `analytics.student-targets.manage`. Rol eşlemesi bugünkü `students.targets.manage` ile aynıdır (KY, REH). Okuma izni ve rolleri analist belirler: öğrenci detayındaki hedef görünürlüğü ve karnedeki "ÖĞT'de boş" kuralı korunur.
- Kapsam Analytics'te uygulanır. KY için `all`. REH için `counseled`; liste `IStudentQueries.GetCounseledStudentIdsAsync` ile alınır, bu yön izinlidir. Öğrencinin var ve kayıtlı olduğu `IStudentQueries.GetAsync` ile denetlenir. Ayrılmış veya anonimleştirilmiş öğrenciye hedef eklenmez.
- Seçim varlığı `IAuditedEntity`'dir (`SubjectStudentId` öğrencinin kimliğidir); değişiklik denetimi normal yoldan yazılır.
- Anonimleştirme: Analytics `students.student-anonymized` olayını işler ve öğrencinin seçim satırlarını siler. Veri dökümünde Analytics'in `IPersonalDataExporter` uygulaması seçimleri döner.
- Students'tan kalkanlar: `TargetPrograms` tablosu, `/{id}/targets` uç noktaları, `students.targets.manage`, `IStudentQueries.GetTargetsAsync`, `StudentDetail.targets` alanı. Öğrenci kaydı ekranı hedefleri Analytics uç noktasından alır. Arayüz iki yanıtı birleştirir; ekran akışı değişmez.
- Gereksinim numarası (REQ-OGR-03) değişmez. Rehber atamasında da aynı yol izlenmişti.

## Sonuçlar

- Döngü oluşmaz. Yeni olay veya altyapı eklenmez. Doğrulama şema içi FK ile yapılır.
- Analytics öğrenci verisi tutan modül olur ve `modul-sozlesmesi.md` Z-10 yükümlülükleri ona da uygulanır. `mimari.md` Bölüm 3, 3.1 ve 9 buna göre güncellendi.
- Analytics kapalıyken hedef seçimi yapılamaz. Hedef yalnız hedefe uzaklık hesabında kullanıldığı için bu kabul edilir.
- Etkilenen belgeler ve sahipleri:
  - Sistem analisti: `veri-modeli/students.md`, `veri-modeli/analytics.md`, `api/students.yaml`, `api/analytics.yaml`, `api/moduller-arasi.md`, `api/README.md` izin tablosu.
  - Güvenlik uzmanı: veri envanterinde hedef bölüm seçiminin hangi modülde tutulduğu.
