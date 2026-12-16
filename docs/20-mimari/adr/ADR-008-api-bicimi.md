# ADR-008: API biçimi

Durum: Önerildi (K2) · 16.12.2026 · A2-06'da güncellendi (sayfasız yanıt istisnası, M-06)

## Bağlam

Sürümlü API sözleşmesi gerekli (süreç 8.1). Arayüz istemcisi sözleşmeden üretilecek. URL'ye kişisel veri yazılmayacak (GNL-07, B-13; ekran akışlarında arama metni de URL'de yok). Hata mesajları Türkçe ve kişisel veri içermeyecek.

## Seçenekler

- Uç nokta: MVC denetleyicileri veya Minimal API.
- OpenAPI: Swashbuckle, NSwag veya yerleşik `Microsoft.AspNetCore.OpenApi`.
- Doğrulama: FluentValidation veya .NET 10 yerleşik Minimal API doğrulaması.
- Sürümleme: `Asp.Versioning` paketi veya sabit yol öneki.

## Karar

- Minimal API, modül başına uç nokta grubu `/api/v1/{module}`. Sürüm yol önekidir; `v2` gerekirse yeni grup açılır, paket eklenmez.
- Yerleşik OpenAPI belgesi; geliştirme/test ortamında yayınlanır, canlıda kapalı.
- Yerleşik doğrulama (DataAnnotations) + işleyicide kural denetimi.
- URL'de yalnız GUID ve sabit değerler; ad/numara/arama metni içeren aramalar `POST .../search`.
- ProblemDetails: `code` (`{module}.{hata}`), kaynak dosyasından Türkçe `title`, `traceId`, doğrulamada alan hataları. 403 izin yok; 404 yok veya kapsam dışı; 409 eşzamanlı değişiklik (`version` = rowversion).
- Sayfalama `page`/`pageSize` (en çok 100), yanıt `{ items, totalCount }`.
- **Sayfasız yanıt istisnası** (sözleşmede `x-unpaged: true`) yalnız iki durumda kullanılır:
  1. Kurum yapısıyla sınırlı referans listeleri: akademik yıl, alan, şube, ders, sınav yapısı, optik biçim, hesap açılacak şubeler.
  2. Tek bir kaynağın yapısal olarak sınırlı parçaları: bir dersin kazanım ağacı, bir denemenin cevap anahtarı ve madde analizi, bir öğrencinin kayıtlı olduğu dönemdeki deneme gelişimi ve kazanımları, bir yazılı sınavın notları.

  Koşullar: Öğe sayısının üst sınırı kurum yapısından veya tek kaynaktan gelir ve öngörülen değeri 1.000'i geçmez. Analist her `x-unpaged` işlemin açıklamasına sınırın kaynağını yazar. Öğrenci, kullanıcı, deneme veya denetim kaydı sayısıyla ya da zamanla sınırsız büyüyen listeler her zaman sayfalanır. Sayfasız uçta sunucu sonucu sessizce kesmez. Sınırın tutması A5 yük testi veri setiyle doğrulanır. A2-02'deki `x-unpaged` işlemler türüne göre bu iki duruma girer. Öğrenci kazanımlarında (`/me/outcomes`) kazanım sayısı müfredata bağlıdır ve doğrulanmadı; analist sınırı yazamazsa bu uç sayfalanır.
- Tüm API yanıtları `Cache-Control: no-store`.
- **Veri tabanı kısıt hataları (M-06)**: BuildingBlocks `DbUpdateException` içindeki SQL hata numaralarını eşler: 2601/2627 (tekil anahtar) → 409 `{module}.duplicate`, 547 (FK/CHECK) → 400 `{module}.constraint`. Modül daha özel bir kod vermek isterse işleyicide yakalar. SqlException iletisi anahtar değerini (ör. öğrenci numarası) içerdiği için ne loglanır ne yanıta yazılır; istisna işleyici yalnız hata numarasını ve iz kimliğini loglar.

## Sonuçlar

- Ek paket yok. Ayrıntılı sözleşmeyi sistem analisti `api/` altında yazar; uygulama ile belge arasındaki uyumu sözleşme testi (QA) denetler.
- Arama uç noktalarının POST olması HTTP önbelleğini kullanmayı engeller; kişisel veri için zaten istenmez.
