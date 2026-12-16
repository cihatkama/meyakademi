# Akademik Yapı (`academics`)

REQ-AKD-01..06, REQ-OGR-09. Ortak kurallar: [README](README.md). Rehber ataması (REQ-AKD-07) [students.md](students.md) içindedir.

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `InstitutionUnits` | `Code` kod, `Name` | MVP'de tek satır (migration verisi). Öğrenci ve deneme bu kimliğe bağlanır. |
| `AcademicYears` v | `Name`, `StartDate`, `EndDate`, `IsActive` | `Name` benzersiz; `IsActive=1` en çok bir satır (filtreli benzersiz indeks). |
| `Terms` | `AcademicYearId` FK, `Name`, `StartDate`, `EndDate` | Yıl içinde kalır, çakışmaz. |
| `Tracks` | `Code` kod (`Science`, `EqualWeight`, `Verbal`, `Language`), `Name` | Migration verisi. |
| `ClassSections` v | `AcademicYearId` FK, `InstitutionUnitId` FK, `Name`, `IsActive` | (`AcademicYearId`, `Name`) benzersiz. |
| `Courses` v | `Code` kod, `Name`, `IsActive` | `Code` benzersiz. |
| `CurriculumNodes` v | `CourseId` FK, `ParentId?` FK, `Kind` (`Topic`, `Outcome`), `Code` kod, `Name`, `SortOrder`, `IsActive` | (`CourseId`, `Code`) benzersiz. `Outcome` yapraktır; döngü yok. Kaldırma = `IsActive=0`. |
| `TeachingAssignments` v | `TeacherUserId →iam`, `CourseId` FK, `SectionId` FK, `ValidFrom`, `ValidTo?` | Aynı öğretmen, ders, şube için aralıklar çakışmaz. Silinmez, bitirilir. |

**Öğretmen kapsamı:** isteğin yapıldığı gün etkin atamaların (şube, ders) çiftleri. Atama bitince geçmiş sonuçlar da görünmez (HK-AKD-03 #2). Filtre, sonucun sınav anı şube kopyasına ve sorunun dersine uygulanır.
