# Alan sözlüğü

Kod adları İngilizcedir; arayüzde Türkçe terim kullanılır.

## Roller

| Türkçe | Kod adı |
|---|---|
| Sistem yöneticisi | `SystemAdministrator` |
| Kurum yöneticisi | `InstitutionAdministrator` |
| Ölçme-değerlendirme sorumlusu | `AssessmentOfficer` |
| Rehber öğretmen | `GuidanceCounselor` |
| Öğretmen | `Teacher` |
| Öğrenci | `Student` |

## Kimlik ve Denetim

| Türkçe | Kod adı | Açıklama |
|---|---|---|
| Kullanıcı hesabı | `UserAccount` | |
| Rol | `Role` | |
| İzin | `Permission` | |
| Oturum | `Session` | |
| Denetim kaydı | `AuditEntry` | Kim, neyi, ne zaman gördü veya değiştirdi |
| İkinci etken (TOTP) | `TotpAuthenticator` | Personel girişinde zamana bağlı tek kullanımlık kod |
| Yedek kod | `RecoveryCode` | İkinci etken kullanılamadığında, tek kullanımlık |
| Kademeli gecikme | `ProgressiveDelay` | Hatalı giriş sayısıyla uzayan bekleme |
| Anonimleştirme | `Anonymization` | Saklama süresi sonunda kişisel alanların geri döndürülemez biçimde kaldırılması |
| İmha tutanağı | `DisposalRecord` | |
| Veri dökümü | `PersonalDataExport` | İlgili kişi başvurusu için |

## Akademik Yapı ve Öğrenci

| Türkçe | Kod adı | Açıklama |
|---|---|---|
| Akademik yıl | `AcademicYear` | |
| Dönem | `Term` | |
| Alan | `Track` | `Science` sayısal, `EqualWeight` eşit ağırlık, `Verbal` sözel, `Language` dil |
| Şube | `ClassSection` | |
| Ders | `Course` | |
| Konu | `Topic` | |
| Kazanım | `LearningOutcome` | |
| Ders ataması | `TeachingAssignment` | Öğretmen, ders, şube, tarih aralığı |
| Rehber ataması | `CounselorAssignment` | |
| Öğrenci numarası | `StudentNumber` | Kurum içi benzersiz |
| Öğrenci türü | `StudentType` | `Senior` son sınıf, `Graduate` mezun |
| Öğrenci durumu | `StudentStatus` | `Active` kayıtlı, `Withdrawn` ayrılmış |
| Şube/alan geçmişi | `EnrollmentHistory` | Geçerlilik tarihli |
| Hedef bölüm | `TargetProgram` | |
| İçe aktarma | `Import` | |
| Kurum birimi | `InstitutionUnit` | Veri sorumlusu; öğrenci, deneme ve rapor buna bağlıdır |

## Sınav ve Not

| Türkçe | Kod adı | Açıklama |
|---|---|---|
| Deneme sınavı | `MockExam` | |
| Sınav türü | `ExamType` | `TYT`, `AYT`, `YDT` (özel ad, çevrilmez) |
| Sınav yapısı | `ExamBlueprint` | Testler, soru sayıları, net kuralı |
| Test | `ExamSection` | Ör. Temel Matematik; yazılım testiyle karışmaması için `Test` kullanılmaz |
| Soru | `Question` | |
| Kitapçık türü | `BookletType` | |
| Cevap anahtarı | `AnswerKey` | |
| Anahtar açılış tarihi | `AnswerKeyReleaseDate` | Öğrencinin anahtarı görebileceği tarih |
| Hariç tutulan satır | `ExcludedScanRow` | Kayıtsız kişiye ait optik satır, gerekçeli |
| Beklenen katılımcı | `ExpectedParticipant` | "Girmedi" bu listeye göre belirlenir |
| Optik biçim tanımı | `ScanFormat` | |
| Optik aktarım | `ScanImport` | |
| Kontrol listesi | `ImportIssue` | Eşleşmeyen, eksik kitapçık, mükerrer |
| Katılım durumu | `AttendanceStatus` | `Attended` girdi, `Late` geç katıldı, `Absent` girmedi |
| Doğru / Yanlış / Boş | `CorrectCount` / `WrongCount` / `BlankCount` | |
| Çift işaretleme | `MultipleMark` | |
| Net | `NetScore` | |
| Sonuç | `ExamResult` | |
| Sonuç durumu | `ResultStatus` | `Uploaded` yüklendi, `Verified` kontrol edildi, `Published` yayınlandı, `Corrected` düzeltildi |
| İptal soru | `CancelledQuestion` | |
| İtiraz | `Appeal` | MVP'de sistem dışı |
| Düzeltme | `ResultCorrection` | Gerekçe, kullanıcı, eski/yeni değer |
| Ders yazılı notu | `WrittenExamGrade` | |

## Analitik ve Raporlama

| Türkçe | Kod adı | Açıklama |
|---|---|---|
| Net gelişimi | `NetScoreTrend` | |
| Tahmini puan | `EstimatedScore` | ÖSYM puanı değildir |
| Puan türü | `ScoreType` | |
| Puan katsayısı | `ScoreCoefficient` | Yıl ve kaynakla |
| Ortalama ve sıralama | `GroupAverage`, `Ranking` | |
| Hedefe uzaklık | `TargetGap` | |
| Kazanım başarısı | `OutcomeAchievement` | |
| Madde analizi | `ItemAnalysis` | |
| Madde güçlüğü | `ItemDifficulty` | |
| Ayırt edicilik | `ItemDiscrimination` | |
| Çeldirici analizi | `DistractorAnalysis` | |
| Güvenirlik (KR-20) | `Kr20Reliability` | |
| Asgari grup büyüklüğü | `MinimumGroupSize` | Varsayılan 10 |
| Deneme karnesi | `ExamReportCard` | |
| Dışa aktarma | `Export` | |
