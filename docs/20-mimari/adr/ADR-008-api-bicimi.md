# ADR-008: API biçimi

Durum: Önerildi (K2) · 16.12.2026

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
- Tüm API yanıtları `Cache-Control: no-store`.

## Sonuçlar

- Ek paket yok. Ayrıntılı sözleşmeyi sistem analisti `api/` altında yazar; uygulama ile belge arasındaki uyumu sözleşme testi (QA) denetler.
- Arama uç noktalarının POST olması HTTP önbelleğini kullanmayı engeller; kişisel veri için zaten istenmez.
