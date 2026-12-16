# Sınav ve Not (`assessment`)

REQ-SNV-01..18. Hesap formülleri: `docs/10-analiz/istatistik-tanimlari.md`. Ortak kurallar: [README](README.md).

```mermaid
erDiagram
  Blueprints ||--|{ BlueprintSections : has
  Blueprints ||--|{ BlueprintScoreTypes : has
  Blueprints ||--o{ Exams : used_by
  Exams ||--|{ Booklets : has
  Exams ||--o{ Questions : has
  Questions ||--|{ BookletPositions : mapped
  Questions ||--o{ QuestionOutcomes : measures
  Exams ||--o{ ScanImports : has
  ScanImports ||--|{ ScanRows : has
  Exams ||--o{ Participations : has
  Participations ||--o{ Scores : has
  Exams ||--o{ Corrections : has
  WrittenExams ||--o{ WrittenGrades : has
```

## Sınav yapısı (veri)

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `Blueprints` v | `ExamType` (`TYT`, `AYT`, `YDT`), `Name`, `Year`, `OptionCount`, `WrongPenaltyDivisor decimal(5,2)`, `MultipleMarkPolicy` (`Wrong`, `Blank`), `CancelledQuestionPolicy` (`Exclude`, `CreditAll`), `IsActive` | Bir deneme kullandıktan sonra (`IsActive` dışında) değişmez. |
| `BlueprintSections` | `BlueprintId` FK, `Code` kod, `Name`, `QuestionCount`, `SortOrder` | "Test". (`BlueprintId`, `Code`) benzersiz. |
| `BlueprintScoreTypes` | `BlueprintId` FK, `ScoreType` (`TYT`, `SAY`, `EA`, `SOZ`, `DIL`), `TrackId →academics`, `SectionCodes` (JSON) | Alan–puan türü–test eşlemesi (V-A1). TYT: her alan. |

Başlangıç verisi (süreç tanımı Bölüm 5) seed/migration ile gelir; [D-02, D-04, D-05] doğrulanmadı. Ders, sorunun üzerindedir (yayınevi anahtarından gelir).

## Deneme, anahtar, kazanım

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `Exams` v | `InstitutionUnitId`, `AcademicYearId →academics`, `BlueprintId` FK, `Name`, `ExamDate?`, `Publisher?`, `PairedTytExamId?` FK, `AnswerKeySavedAt?`, `AnswerKeyReleaseDate?`, `ResultStatus?`, `PublishedAt?` | Taslak eksik alanla kaydedilir. `PairedTytExamId` yalnız AYT/YDT (puan eşleşmesi). Sonuç varsa tür ve kitapçıklar kilitli (TV-02). |
| `Booklets` | `ExamId` FK, `Code` kod | (`ExamId`, `Code`) benzersiz. |
| `AnswerKeyDrafts` v | `ExamId`, `Rows` (JSON), `UpdatedAt` | 30 gün işlemsiz kalırsa silinir. Kaydedilince silinir. |
| `Questions` v | `ExamId` FK, `SectionCode`, `QuestionNo` (asıl sıra), `CourseId →academics`, `CorrectOption char(1)`, `IsCancelled` | (`ExamId`, `SectionCode`, `QuestionNo`) benzersiz. `QuestionNo` ilk kitapçıktaki sıradır. |
| `BookletPositions` | `QuestionId` FK, `BookletCode`, `Position` | Test içinde (`BookletCode`, `Position`) benzersiz ve eksiksiz. |
| `QuestionOutcomes` | `QuestionId` FK, `OutcomeId →academics`, `OutcomeCode`, `OutcomeName`, `TopicPath` (JSON: kimlik, kod, ad) | Kopya, anahtar kaydında alınır (REQ-AKD-05). 0..n. |

## Aktarım

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `ScanFormats` v | `Name`, `FileType` (`Txt`, `Csv`), `Encoding`, `Delimiter?`, `Fields` (JSON: alan, başlangıç/uzunluk veya sütun no) | Alanlar: numara, kitapçık, test başına cevaplar. |
| `ScanImports` | `ExamId` FK, `FormatId`, `UploadedByUserId`, `UploadedAt`, `Status` (`Preview`, `Applied`) | Dosya saklanmaz. Uygulanmayan önizleme 7 günde silinir. |
| `ScanRows` v | `ImportId` FK, `ExamId`, `RowNumber`, `ReadStudentNumber?`, `BookletCode?`, `Answers` (JSON: test başına dizgi; `-` boş, `*` çift), `StudentId? →students`, `State` (`Ready`, `Issue`, `Excluded`), `Issues`, `HasWarning`, `IsManuallyEdited`, `ExclusionReason?`, `ExcludedByUserId?`, `ExcludedAt?` | `Issues`: `Unmatched`, `BookletMissing`, `Duplicate`, `InvalidFormat`. Uyarı: tüm cevaplar boş. |

Yeniden yükleme (REQ-SNV-07): satır kimliği eşleşen öğrenci, yoksa okunan numaradır; mevcut satır güncellenir. Elle düzeltilmiş satır `overwriteManual` olmadan ezilmez; hariç tutulan satır hariç kalır. Dosyada bulunmayan eski satır silinmez.

## Sonuç

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `Participations` v | `ExamId` FK, `StudentId →students`, `Attendance` (`Attended`, `Late`, `Absent`), `BookletCode?`, `ScanRowId?` FK, `AddedAfterPublish` (geç form; K2-4), `SectionId`, `TrackId`, `StudentType` | (`ExamId`, `StudentId`) benzersiz. Son üç sütun sınav tarihindeki kopyadır; aktarımda alınır, yayında yenilenir, sonra donar. |
| `Scores` | `ParticipationId` FK, `SectionCode`, `CourseId`, `CorrectCount`, `WrongCount`, `BlankCount`, `NetScore decimal(9,4)` | Test-ders kırılımı; test ve sınav toplamı sorguda toplanır. `Absent` için satır yoktur. |
| `Corrections` | `ExamId` FK, `Type` (`StudentResult`, `AnswerKey`, `Cancellation`, `LateForm`), `Reason nvarchar(500)`, `UserId`, `CreatedAt`, `QuestionId?`, `AffectedCount` | Değişmez. |
| `CorrectionItems` | `CorrectionId` FK, `StudentId`, `OldValue`, `NewValue` (JSON: katılım, kitapçık, netler) | Geçmiş ekranı. |

Beklenen katılımcılar (REQ-SNV-18): `ExamDate`'te kayıtlı olanlar; AYT/YDT'de alanı yapının `BlueprintScoreTypes` alanlarında olanlar. Kayıtlı satırı olmayan beklenen öğrenci `Absent` olarak kontrol tamamlanırken yazılır. Alanı kapsam dışı olup formu olan öğrenci `Attended`'dır.

## Durum geçişleri (`Exams.ResultStatus`)

```mermaid
stateDiagram-v2
  [*] --> Uploaded: aktarım uygulandı
  Uploaded --> Verified: kontrol tamamlandı
  Verified --> Uploaded: yeni aktarım, satır/katılım/anahtar değişikliği
  Verified --> Published: yayınla
  Published --> Corrected: düzeltme
  Corrected --> Corrected: düzeltme
```

| Geçiş | Koşul | Yan etki |
|---|---|---|
| → `Uploaded` | Anahtar kayıtlı | Puanlar hesaplanır |
| → `Verified` | `State=Issue` satır yok; `ExamDate` dolu | `Absent` satırları yazılır |
| → `Published` | Yalnız `Verified`'dan | Kopyalar dondurulur; `assessment.results-published` |
| → `Corrected` | Gerekçe dolu | Etkilenenler yeniden hesaplanır; `assessment.results-corrected` |

Geri çekme geçişi yoktur. Tüm geçişler `Exams.Version` ile korunur.

## Yazılı notu

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `WrittenExams` v | `SectionId`, `CourseId`, `TermId →academics`, `Name`, `ExamDate`, `Status` (`Draft`, `Published`) | (`SectionId`, `CourseId`, `TermId`, `Name`) benzersiz. `Draft → Published`; geri dönüş yok. |
| `WrittenGrades` v | `WrittenExamId` FK, `StudentId`, `Score decimal(5,2)`, `LastChangeReason?` | (`WrittenExamId`, `StudentId`) benzersiz. Yayından sonra değişiklik gerekçeli. Mezunlara not girilmez (V-05). Aralık ayardır, varsayılan 0..100 [D-08]. |

## Anonimleştirme

`ScanRows.ReadStudentNumber` temizlenir; o öğrenciye ait `ExclusionReason`, `LastChangeReason` ve yalnız o öğrenciyi etkileyen `Corrections.Reason` "anonimleştirildi" olur. Kayıtsız (hariç tutulan) satırların okunan numarası, denemenin saklama süresi öğrenciyle aynı ölçüte bağlanamadığından açık sorudur.
