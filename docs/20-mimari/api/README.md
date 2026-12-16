# API sözleşmesi

A2-02 · Durum: K2 onayı bekliyor · ADR-006, ADR-008

| Dosya | Taban yol |
|---|---|
| [identity.yaml](identity.yaml) | `/api/v1/identity` |
| [audit.yaml](audit.yaml) | `/api/v1/audit` |
| [academics.yaml](academics.yaml) | `/api/v1/academics` |
| [students.yaml](students.yaml) | `/api/v1/students` |
| [assessment.yaml](assessment.yaml) | `/api/v1/assessment` |
| [analytics.yaml](analytics.yaml) | `/api/v1/analytics` |
| [reporting.yaml](reporting.yaml) | `/api/v1/reporting` |
| [common.yaml](common.yaml) | ortak bileşenler |
| [moduller-arasi.md](moduller-arasi.md) | olaylar ve modül arayüzleri |

## Okuma kuralı

Her işlemde: `x-permission` (izin; `anonymous` veya `authenticated` olabilir), `x-scope` (sunucuda sorguda uygulanan kayıt düzeyi kural), `x-req`, `x-errors` (işleme özgü hatalar).

`x-errors` dışında her işlem için geçerli, tekrar yazılmayan hatalar:

| Durum | Ne zaman | `code` |
|---|---|---|
| 400 | Alan doğrulaması (`errors` sözlüğü) | `{module}.validation` |
| 401 | Oturum yok veya bitmiş (anonim hariç) | `identity.unauthenticated` |
| 403 | İzin yok, kısıtlı oturum, antiforgery eksik | `identity.forbidden`, `identity.password-change-required`, `identity.mfa-setup-required`, `identity.antiforgery` |
| 404 | Kayıt yok **veya kapsam dışı** (aynı yanıt); modül kapalı | `{module}.not-found` |
| 409 | `version` eski | `{module}.concurrency` (`current` alanında güncel kayıt) |

## Ortak davranış

- Oturum çerezle. `GET /identity/auth/antiforgery` belirteci verir; değiştiren her istekte `X-XSRF-TOKEN` başlığı zorunlu. Girişten sonra belirteç yeniden alınır.
- Liste: `page` (1'den), `pageSize` (varsayılan 25, en çok 100); yanıt `{ items, totalCount }`. `x-unpaged: true` yalnız küçük ve sınırlı listelerdedir (mimari.md Bölüm 6'daki "sayfasız liste dönmez" kuralına istisnadır; onay bekler).
- Ad veya numara ile arama yalnız `POST .../search` gövdesinde.
- Tarih `YYYY-MM-DD`, zaman ISO 8601 UTC. Net ve puan JSON sayısıdır, yuvarlanmamıştır (en çok 4 ondalık); gösterim yuvarlaması arayüzde, yarım sıfırdan uzağa. Sıralama sunucudan gelir, arayüz hesaplamaz.
- `null` = değer yok; sıfır ile karıştırılmaz.
- Dosya yükleme `multipart/form-data`; yalnız `.xlsx`, `.csv`, `.txt`, en çok 5 MB ve 10.000 satır.
- Görüntüleme ve dışa aktarma denetimi (REQ-DEN-02, 07) sunucudadır: öğrenci verisi veya anahtar dönen her işlem, yanıttan önce kayıt yazar; yazılamazsa istek başarısız olur.

## İzinler ve roller

SY SystemAdministrator · KY InstitutionAdministrator · ÖDS AssessmentOfficer · REH GuidanceCounselor · ÖĞT Teacher · ÖĞR Student

| İzin | SY | KY | ÖDS | REH | ÖĞT | ÖĞR |
|---|:-:|:-:|:-:|:-:|:-:|:-:|
| identity.users.manage | x | | | | | |
| identity.staff.read | | x | x | | | |
| audit.security-events.read | x | x | | | | |
| audit.data-events.read | | x | | | | |
| audit.retention.manage | | x | | | | |
| academics.structure.read | | x | x | x | x | |
| academics.structure.manage | | x | | | | |
| academics.curriculum.read | | x | x | x | x | |
| academics.curriculum.manage | | | x | | | |
| students.records.read | | x | x | x | x | |
| students.records.read-own | | | | | | x |
| students.records.manage | | x | | | | |
| students.accounts.provision | x | | | | | |
| students.retention.manage | | x | | | | |
| students.personal-data.export | | x | | | | |
| assessment.blueprints.read | | x | x | | | |
| assessment.blueprints.manage | | | x | | | |
| assessment.exams.read | | x | x | x | x | x |
| assessment.exams.manage | | | x | | | |
| assessment.answer-keys.read | | x | x | x | x | x |
| assessment.answer-keys.manage | | | x | | | |
| assessment.imports.read | | x | x | | | |
| assessment.imports.manage | | | x | | | |
| assessment.results.publish | | | x | | | |
| assessment.results.correct | | | x | | | |
| assessment.results.read | | x | x | x | x | x |
| assessment.written-grades.read | | x | | x | x | x |
| assessment.written-grades.manage | | | | | x | |
| analytics.report-cards.read | | x | x | x | x | |
| analytics.report-cards.read-own | | | | | | x |
| analytics.section-reports.read | | x | x | x | x | |
| analytics.institution-reports.read | | x | x | | | |
| analytics.item-analysis.read | | x | x | | x | |
| analytics.reference.read | | x | x | x | | |
| analytics.reference.manage | | | x | | | |
| analytics.computations.run | | | x | | | |
| analytics.student-targets.read | | x | | x | | |
| analytics.student-targets.read-own | | | | | | x |
| analytics.student-targets.manage | | x | | x | | |
| reporting.report-cards.export | | x | x | x | x | |
| reporting.report-cards.export-own | | | | | | x |
| reporting.section-reports.export | | x | x | x | x | |
| reporting.institution-reports.export | | x | x | | | |

Arayüz izinleri `GET /identity/me` yanıtından alır; bu tablo yalnız sunucu eşlemesi içindir.

## Kapsam kısaltmaları (`x-scope`)

- `all`: kayıt düzeyi kısıt yok.
- `own`: oturumdaki `StudentId`; istekten alınmaz.
- `counseled`: REH'in bugün etkin rehber atamasındaki öğrenciler.
- `taught`: ÖĞT'nin bugün etkin (şube, ders) atamaları; sonuçta sınav anı şubesi ve sorunun dersiyle süzülür, toplam net, puan ve sıra `null` (V-03).
- `published`: yalnız `Published`/`Corrected` deneme (REH, ÖĞT, ÖĞR için her zaman).

Birden çok rolü olan kullanıcıda kapsamların birleşimi uygulanır; alan bazında en geniş hak geçerlidir.
