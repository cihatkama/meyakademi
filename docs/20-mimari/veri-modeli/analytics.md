# Analitik (`analytics`)

REQ-ANL-01..11, REQ-OGR-03. Formül, yuvarlama ve parametreler: `docs/10-analiz/istatistik-tanimlari.md`. Ortak kurallar: [README](README.md).

## Girilen veri

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `CoefficientSets` | `ScoreType`, `Year`, `Source`, `BaseScore`, `MinScore?`, `MaxScore?`, `CreatedByUserId`, `CreatedAt`, `IsCurrent` | Değişmez; güncelleme yeni set açar. `ScoreType` başına tek `IsCurrent`. |
| `Coefficients` | `SetId` FK, `ExamType`, `SectionCode`, `CourseId?`, `Value decimal(9,4)` | |
| `TargetPrograms` v | `Name`, `University`, `ScoreType`, `IsActive` | |
| `TargetProgramYears` v | `TargetProgramId` FK, `Year`, `Source`, `TargetScore decimal(9,3)`, `SectionTargets?` (JSON) | (`TargetProgramId`, `Year`) benzersiz. En yeni yıl kullanılır. |
| `StudentTargets` | `StudentId →students`, `TargetProgramId` FK, `CreatedByUserId →iam`, `CreatedAt`, `RemovedAt?` | Etkin satırda (`StudentId`, `TargetProgramId`) benzersiz (filtreli indeks). |

`StudentTargets` (ADR-012): ad ve puan türü kopyalanmaz, katalogdan okunur. Kaldırma `RemovedAt` yazar; satır geçmişte kalır. `IsActive=0` hedef bölüm yeni seçimde reddedilir, mevcut seçimde kalır. Ayrılmış veya anonimleştirilmiş öğrenciye eklenmez. Varlık `IAuditedEntity`'dir (`SubjectStudentId` = `StudentId`). `students.student-anonymized` gelince öğrencinin tüm satırları (kaldırılanlar dahil) silinir. Veri dökümünde (`IPersonalDataExporter`) seçimler döner.

## Okuma modeli (yeniden üretilebilir; deneme bazında silinip baştan yazılır)

| Tablo | İçerik |
|---|---|
| `ExamComputations` | `ExamId`, `State` (`Pending`, `Ready`, `Failed`), `ComputedAt?`, deneme adı, türü, tarihi, `CancelledCount` |
| `StudentSummaries` | `ExamId`, `StudentId`, `SectionId`, `TrackId`, `StudentType`, `Attendance`, `ScoreType`, toplam D/Y/B/net, `EstimatedScore?`, `CoefficientSetId?`, `ScoreMissingReason?`, kurum ve şube sırası ile n, `IsCorrected`, `CorrectedAt?`, `AddedAfterPublish` |
| `StudentScores` | test-ders kırılımında D/Y/B/net |
| `StudentOutcomes` | `ExamId`, `StudentId`, kazanım ve konu yolu kopyası, `CorrectCount`, `WrongCount`, `BlankCount`, `QuestionCount` |
| `GroupStats` | `ExamId`, `ScoreType`, `SectionId?` (null: kurum), ölçü (toplam, test, ders, puan), `N`, ortalama, ortanca, σ |
| `ItemStats` | `ExamId`, `QuestionId`, test, ders, `QuestionNo`, `N`, p, r, DI, seçenek dağılımı (tümü/üst/alt), uyarılar |
| `TestReliabilities` | `ExamId`, `SectionCode`, `QuestionCount`, `N`, `Kr20?`, uyarı |

- Sıralama grubu: TYT'de herkes; AYT/YDT'de puan türü grubu. Öğrenci yalnız TYT ve alanının puan türünde puan ve sıra alır (K2-5); dil alanı AYT'de sıralanmaz (K2-6); süzme sırayı yeniden numaralamaz (K2-7).
- Küçük grup gizleme **saklamada değil okumada** uygulanır (`MinGroupSize`, ayar).
- Puan, hesaplandığı katsayı setini korur. Yeni set, ancak yeniden hesaplama isteğiyle uygulanır.
- Sonuç olayı gelince `Pending` yapılır, `IResultSystemQueries`'ten okunup tek işlemde yazılır. İşlem sıradan bağımsız ve yinelenebilirdir.
- AYT/YDT yayınlanınca veya eşli TYT düzeltilince eşli denemenin puanı da hesaplanır.
- Ad ve numara tutulmaz. Anonimleştirmede okuma modelinde işlem gerekmez (hedef seçimleri silinir, yukarıda).
