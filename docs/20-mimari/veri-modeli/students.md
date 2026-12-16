# Öğrenci (`students`)

REQ-OGR-01..10, REQ-AKD-07, REQ-DEN-08..09, REQ-KIM-05. Ortak kurallar: [README](README.md).

```mermaid
erDiagram
  Students ||--|{ SectionMemberships : has
  Students ||--|{ TrackMemberships : has
  Students ||--o{ TargetPrograms : has
  Students ||--o{ CounselorAssignments : has
  ImportBatches ||--o{ ImportRows : has
```

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `Students` v | `InstitutionUnitId →academics`, `StudentNumber` kod, `FirstName`, `LastName`, `Type` (`Senior`, `Graduate`), `Status` (`Active`, `Withdrawn`), `EnrollmentDate`, `WithdrawalDate?`, `AccountUserId? →iam`, `AnonymizedAt?` | `StudentNumber` benzersiz, büyük harfe (invariant) çevrilir, yeniden kullanılmaz. Arama/sıralama `Turkish_100_CI_AS`. |
| `SectionMemberships` v | `StudentId` FK, `SectionId →academics`, `ValidFrom`, `ValidTo?` | Öğrenci başına aralıklar çakışmaz; kayıtlıyken boşluk yok; tek açık satır. |
| `TrackMemberships` v | `StudentId` FK, `TrackId →academics`, `ValidFrom`, `ValidTo?` | Aynı. |
| `TargetPrograms` | `StudentId` FK, `TargetProgramId →analytics`, `ProgramName`, `ScoreType`, `CreatedAt`, `RemovedAt?` | Etkin satırda (`StudentId`, `TargetProgramId`) benzersiz. |
| `CounselorAssignments` v | `CounselorUserId →iam`, `StudentId` FK, `ValidFrom`, `ValidTo?` | Aynı danışman-öğrenci için çakışmaz. Şube bazında toplu atama, o anki üyelere satır açar; sonradan gelenlere otomatik uygulanmaz. |
| `ImportBatches` | `CreatedByUserId`, `CreatedAt`, `Status` (`Preview`, `Applied`) | 7 günde silinir (E-12). |
| `ImportRows` | `BatchId` FK, `RowNumber`, izinli sütunlar, `Result` (`New`, `Unchanged`, `Different`, `Invalid`), `Errors` | Dosya saklanmaz; izinli sütunlar: numara, ad, soyad, tür, alan, şube (K1-6, B-11). |
| `RetentionSettings` v | tek satır: `RetentionDays?` | `NULL` ise anonimleştirme yapılmaz. |
| `DisposalRecords` | `ExecutedAt`, `RetentionDays`, `StudentCount`, `StudentIds` (JSON) | İmha tutanağı; ad ve numara içermez. |

## Şube ve alan değişikliği

Yeni değer `effectiveDate` ile girilir: açık satırın `ValidTo`'su `effectiveDate - 1` olur, yeni satır açılır. `effectiveDate` açık satırın `ValidFrom`'undan küçük olamaz; eşitse açık satır düzeltilir (denetlenir). Yayınlanmış sonuçların anlık kopyası değişmez.

## Öğrenci durumu

```mermaid
stateDiagram-v2
  [*] --> Active: kayıt / içe aktarma
  Active --> Withdrawn: ayrılış tarihi
  Withdrawn --> Anonymized: saklama süresi doldu
  Active --> Anonymized: son akademik yıl bitti + süre doldu
```

- Ayrılışta açık üyelik ve rehber satırları ayrılış tarihiyle kapanır, `students.student-left` yayımlanır. Geri dönüş (yeniden kayıt) MVP'de yoktur.
- `Anonymized` ayrı durum sütunu değildir (`AnonymizedAt`). Ad, soyad, numara anonim değerle değişir; hedef satırları silinir; kimlik ve üyelik geçmişi istatistik için kalır. `students.student-anonymized` yayımlanır.
- Saklama başlangıcı: ayrılış tarihi, yoksa son şube üyeliğinin akademik yılının bitişi (envanter "yıl sonu").
- `Graduate` kaydı `Modules:students:GraduateEnrollmentEnabled` kapalıyken reddedilir (varsayılan kapalı).
