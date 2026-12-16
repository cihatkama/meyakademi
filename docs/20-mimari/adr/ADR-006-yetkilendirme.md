# ADR-006: İzin tabanlı yetkilendirme ve kayıt düzeyi kapsam

Durum: Önerildi (K2) · 16.12.2026

## Bağlam

Her işlem sunucuda yetki kontrolünden geçmeli, varsayılan ret (KIM-03). ÖĞT, REH, ÖĞR erişimi kayıt düzeyinde sınırlı (KIM-04); en önemli tehdit başkasının sonucunu görmek (T-01). Bir kullanıcı birden çok role sahip olabilir (V-01). Yeni modül kendi izinlerini getirmeli. Rol-izin eşlemesinin ekrandan değiştirilmesi gereksinimde yok.

## Seçenekler

1. Uç noktada rol adı denetimi (`[Authorize(Roles=...)]`): rol eklemek tüm uç noktaları değiştirir.
2. İzin tabanlı politika; eşleme veri tabanında ve ekrandan yönetilir.
3. İzin tabanlı politika; eşleme modül kodunda.

## Karar

Seçenek 3.

- İzin kodu `{module}.{kaynak}.{işlem}`; modül Contracts'ında sabit. Modül sınıfı `PermissionDefinition(kod, roller)` listesini verir; izinin Türkçe adı modülün kaynak dosyasında, anahtarı izin kodunun kendisidir. Roller `SystemRoles` sabitleridir.
- Uç nokta `.RequirePermission(kod)`; politika adı izin kodudur, dinamik politika sağlayıcı izin iddiasını arar. Yedek politika kimliği doğrulanmış kullanıcı ister. İzinsiz uç nokta mimari testte (MT-08) yakalanır; anonim istisnalar sabit listededir.
- Kayıt düzeyi kapsam sahibi modülün sorgusunda uygulanır. ÖĞR'nin öğrenci kimliği oturumdan gelir, istekten alınmaz. ÖĞT kapsamı Akademik Yapı'dan, REH kapsamı Öğrenci modülünden alınır. Yayın durumu filtresi aynı sorgudadır.
- Kapsam dışı ve olmayan kayıt aynı 404 yanıtını alır; 403 ve kapsam dışı 404 denetime yazılır.
- SY rolü öğrenci verisi gören rollerle birleştirilemez (B-15).

## Sonuçlar

- Rol-izin değişikliği kod değişikliği ve dağıtımdır; ekrandan yönetim istenirse eşleme `iam` şemasına taşınır (yeni ADR).
- Her uç nokta için her rolle izin/ret entegrasyon testi zorunludur (modul-sozlesmesi.md).
- Kapsam mantığı modül sorgu arayüzlerinde tek yerde kalır; Raporlama kendi kapsam kuralını yazmaz.
