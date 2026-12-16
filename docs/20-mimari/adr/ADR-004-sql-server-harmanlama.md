# ADR-004: SQL Server harmanlama ve veri tabanı ayarları

Durum: Önerildi (K2) · 16.12.2026

## Bağlam

REQ-OGR-08: Türkçe karakterlerde (İ/ı) arama ve sıralama doğru çalışmalı. Türkçe harmanlamada büyük/küçük harf duyarsız karşılaştırmada `i` ile `I` eşleşmez; veri tabanı varsayılanı Türkçe olursa nesne adlarında ve kod değerlerinde beklenmedik uyumsuzluk çıkar. Sonuç açıklandığında 500 kullanıcı aynı anda okurken yayın ve yeniden hesaplama yazıyor olabilir.

## Seçenekler

1. Sunucu ve veri tabanı varsayılanı `Turkish_100_CI_AS`.
2. Varsayılan Latin1; kullanıcı metni sütunlarında `Turkish_100_CI_AS`; kod sütunlarında ikili harmanlama.
3. UTF-8 harmanlama ve `varchar`.

## Karar

Seçenek 2.

- Sunucu (`MSSQL_COLLATION`) ve veri tabanı: `Latin1_General_100_CI_AS_SC`. tempdb ile aynı olduğundan geçici tablo uyumsuzluğu çıkmaz.
- `ModuleDbContext` kuralı: tüm `string` özelliklerin varsayılanı `nvarchar` + `Turkish_100_CI_AS`.
- Kod ve tanımlayıcı sütunları `.IsCode()` ile `Latin1_General_100_BIN2` (öğrenci no, kazanım kodu, kullanıcı adı ve normalleştirilmiş adlar, enum metni, izin ve olay kodu). Bu değerler girişte `ToUpperInvariant` ile normalleştirilir.
- `READ_COMMITTED_SNAPSHOT ON`. Uyumluluk düzeyi 170.
- Uygulamada kültür: kod değerleri `CultureInfo.InvariantCulture`, kullanıcı metni `tr-TR`; CA1304/1305/1307/1309/1310/1311 hata. Konteyner ICU içerir, `InvariantGlobalization=false`.

## Sonuçlar

- Farklı harmanlamalı iki sütunun karşılaştırılması hata verir; Türkçe sütunlar birbirleriyle, kod sütunları birbirleriyle karşılaştırılır. Veri tabanı mühendisi migration incelemesinde denetler.
- İ/ı arama ve sıralama testi Testcontainers üzerinde gerçek SQL Server'la yapılır.
- RCSI tempdb kullanımını artırır; A5 yük testinde izlenir.
