# ADR-001: Modüler monolit ve çözüm yapısı

Durum: Önerildi (K2) · 16.12.2026

## Bağlam

Kurum tek sunucuda Docker Compose ile barındıracak; ölçek 1.000 öğrenci, 500 eşzamanlı kullanıcı. Birinci kalite ölçütü genişletilebilirlik (REQ-GNL-01): yeni modül mevcut modüllerin içi değişmeden eklenmeli. Paralel çalışan geliştiricilerin yazma alanları modül klasörleriyle ayrılıyor.

## Seçenekler

1. Mikroservisler: bağımsız dağıtım; bu ölçekte işletim yükü ve dağıtık tutarlılık maliyeti gereksiz.
2. Katmanlı tek proje: basit; modül sınırı derleyiciyle korunmaz.
3. Modüler monolit, modül başına `Contracts` + uygulama projesi.
4. Modüler monolit, modül başına Domain/Application/Infrastructure/Api katman projeleri.

## Karar

Seçenek 3. Tek Host süreci; her modülde iki üretim projesi:

- `MeyAkademi.<Modul>.Contracts`: public sorgu arayüzleri, DTO, olaylar, izin kodları. Yalnız `BuildingBlocks.Contracts`'a referans verir.
- `MeyAkademi.<Modul>`: tüm uygulama kodu `internal`; tek public sınıf `IModule` uygulayan modül sınıfı; ayrıca `Features` altındaki istek/yanıt tipleri public'tir (yerleşik doğrulama için, ADR-008, A3-03).

Modül içinde katman projesi yoktur; kod özellik klasörlerinde durur. Host modülleri açık bir katalogla kaydeder (yeni modül: proje referansı + bir satır). Modül `Modules:<Name>:Enabled` ayarıyla kapatılabilir; kapalı modülün uç noktaları, işleyicileri ve işleri kaydedilmez. Bağımlı olduğu modül kapalıyken açık bırakılan modül Host'un başlamasını engeller. Çekirdek modüller (identity, audit, academics, students) kapatılamaz.

Çözüm dosyası `.slnx`; ortak ayarlar `Directory.Build.props`, merkezi paket sürümleri `Directory.Packages.props`.

## Sonuçlar

- Sınır derleyici (`internal`, proje referansı) ve mimari testlerle korunur.
- Katman projesi olmadığı için modül içi düzen kod incelemesiyle korunur; ihtiyaç kanıtlanırsa modül bazında bölünebilir.
- Modül ileride ayrı servise taşınacaksa Contracts arayüzleri ağ istemcisiyle uygulanabilir; bu bugün hedef değildir.
- Host'taki katalog satırı backend takım liderinin dosyasıdır.
