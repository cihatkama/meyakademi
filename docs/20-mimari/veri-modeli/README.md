# Veri modeli

A2-02 · Durum: K2 onayı bekliyor · Kapsam: yalnız MVP

| Modül | Şema | Belge |
|---|---|---|
| Kimlik ve Yetki | `iam` | [identity.md](identity.md) |
| Denetim | `audit` | [audit.md](audit.md) |
| Akademik Yapı | `academics` | [academics.md](academics.md) |
| Öğrenci | `students` | [students.md](students.md) |
| Sınav ve Not | `assessment` | [assessment.md](assessment.md) |
| Analitik | `analytics` | [analytics.md](analytics.md) |
| Raporlama | yok | Tablo tutmaz (E-13) |

## Ortak kurallar (belgelerde tekrarlanmaz)

- Anahtar `Id uniqueidentifier` (sıralı GUID). Zaman `datetime2` UTC (`...At`), takvim günü `date` (`...Date`, `ValidFrom`, `ValidTo`).
- Metin `nvarchar`; **kod** işaretli sütunlar `.IsCode()` (BIN2). Enum'lar kod metni olarak saklanır.
- **v** işaretli tabloda `Version rowversion` vardır; API'de base64 `version` alanıdır.
- Her şemada ayrıca `OutboxMessages`, `InboxMessages`, `__EFMigrationsHistory` bulunur (ADR-002, ADR-003).
- Şema içinde FK zorunlu. `→modül` işaretli sütun başka modülün kimliğidir; FK yoktur.
- İş verisi silinmez; durum veya bitiş tarihiyle kapatılır. Geçici veriler (taslak, önizleme) istisnadır.
- Tarih aralıkları **iki uçta dahildir**; `ValidTo = NULL` açık uçtur. "D tarihinde geçerli": `ValidFrom <= D AND (ValidTo IS NULL OR D <= ValidTo)`.
- "Bugün" ve sınav günü `Europe/Istanbul` takvimine göredir.

## Geçmiş nasıl korunur

| Değişen | Yöntem |
|---|---|
| Öğrencinin şubesi, alanı | Tarih aralıklı geçmiş tabloları (`students`) |
| Öğretmen ve rehber ataması | Tarih aralıklı satır; kapatılır, silinmez |
| Sonucun ait olduğu şube, alan, tür | `assessment.Participations` üzerinde anlık kopya; yayında donar |
| Sınav yapısı | Kullanılan yapı değişmez; yeni sürüm açılır |
| Kazanım ağacı | Soru eşlemesi kod, ad ve konu yolunun kopyasını taşır |
| Katsayı seti | Değişmez; her puan kullandığı seti gösterir |
| Yayınlanmış sonuç | `Corrections` + denetim kaydı |

## İlişki özeti (modüller arası kimlikler)

```mermaid
flowchart LR
  iam[iam.Users] -. StudentId .-> st[students.Students]
  ac[academics: Section, Course, Track, Node] -. kimlik .-> st
  ac -. kimlik .-> as[assessment]
  st -. StudentId .-> as
  st -. StudentId .-> an
  as -. ExamId, StudentId .-> an[analytics]
```
