# Olaylar ve modül arayüzleri

ADR-002. İzinli yönler: mimari.md Bölüm 3.1. Tüm metotlar async ve `CancellationToken` alır (imzada yazılmadı), DTO'lar `sealed record`.

## Olaylar

| Olay | Yayımlayan | Yük | Aboneler ve etki |
|---|---|---|---|
| `students.student-left.v1` | Students | `Guid StudentId, DateOnly WithdrawalDate` | Identity: hesap pasif, oturumlar silinir |
| `students.student-anonymized.v1` | Students | `Guid StudentId` | Identity, Assessment, Audit: ilgili veri modeli belgeleri |
| `assessment.results-published.v1` | Assessment | `Guid ExamId` | Analytics: deneme (ve eşli deneme) hesaplanır |
| `assessment.results-corrected.v1` | Assessment | `Guid ExamId, Guid CorrectionId, IReadOnlyList<Guid> StudentIds` (boş: tümü) | Analytics: deneme baştan hesaplanır |

`analytics.recalculation-requested.v1` (`Guid ExamId`) Analytics'in kendi iç olayıdır; Contracts'a çıkmaz.

## Arayüzler

`I...Queries` kullanıcı kapsamını kendisi uygular; `I...SystemQueries` kapsamsızdır (olay işleyici ve iş).

```csharp
// Identity.Contracts
interface IUserDirectory {
    Task<IReadOnlyList<UserName>> GetNamesAsync(IReadOnlyCollection<Guid> userIds);   // UserName(Guid Id, string DisplayName)
    Task<bool> HasRoleAsync(Guid userId, string role);
}
interface IAccountProvisioning {
    Task<IReadOnlyList<ProvisionedAccount>> CreateStudentAccountsAsync(IReadOnlyList<StudentAccountRequest> requests);
    // StudentAccountRequest(Guid StudentId, string StudentNumber)
    // ProvisionedAccount(Guid StudentId, Guid UserId, string UserName, string TemporaryPassword); var olan hesap atlanır
}

// Academics.Contracts
interface IAcademicCatalogQueries {
    Task<InstitutionUnitRef> GetDefaultUnitAsync();
    Task<IReadOnlyList<SectionRef>> GetSectionsAsync(IReadOnlyCollection<Guid> ids);  // (Id, Name, AcademicYearId, EndDate)
    Task<IReadOnlyList<SectionRef>> GetSectionsByYearAsync(Guid academicYearId);
    Task<IReadOnlyList<TrackRef>> GetTracksAsync();                                   // (Id, Code, Name)
    Task<IReadOnlyList<CourseRef>> GetCoursesAsync();                                 // (Id, Code, Name)
    Task<IReadOnlyList<OutcomeRef>> GetOutcomesByCodeAsync(IReadOnlyCollection<(Guid CourseId, string Code)> keys);
    // OutcomeRef(Guid Id, string Code, string Name, IReadOnlyList<NodeRef> TopicPath)
}
interface ITeachingScopeQueries {
    Task<IReadOnlyList<TeachingScope>> GetAsync(Guid teacherUserId, DateOnly date);   // (SectionId, CourseId)
}

// Students.Contracts
interface IStudentQueries {
    Task<IReadOnlyList<StudentRef>> GetAsync(IReadOnlyCollection<Guid> ids);          // (Id, Number, FirstName, LastName, Type, IsAnonymized)
    Task<IReadOnlyList<StudentAtDate>> GetAtAsync(IReadOnlyCollection<Guid> ids, DateOnly date); // (StudentId, SectionId, TrackId, Type)
    Task<IReadOnlyList<StudentAtDate>> GetEnrolledAsync(DateOnly date, IReadOnlyCollection<Guid>? trackIds);
    Task<IReadOnlyList<StudentNumberMatch>> FindByNumbersAsync(IReadOnlyCollection<string> numbers); // (Number, StudentId)
    Task<IReadOnlyList<Guid>> GetCounseledStudentIdsAsync(Guid counselorUserId, DateOnly date);
    Task<IReadOnlyList<TargetRef>> GetTargetsAsync(Guid studentId);                   // (TargetProgramId, ProgramName, ScoreType)
}

// Assessment.Contracts
interface IResultSystemQueries {
    Task<ExamComputationInput> GetExamAsync(Guid examId);
    // Deneme (tür, tarih, yıl, eşli TYT), yapı parametreleri ve puan türü eşlemesi,
    // sorular (anahtar, iptal, kazanım kopyaları), katılımlar (kopya şube/alan/tür, cevaplar, puanlar),
    // düzeltme bilgisi. Yalnız yayınlanmış/düzeltilmiş.
}
interface IExamPreviewQueries {   // madde analizi önizlemesi; yalnız ÖDS, Verified
    Task<ExamComputationInput> GetVerifiedExamAsync(Guid examId);
}

// Analytics.Contracts (Reporting kullanır; kapsam ve gizleme Analytics'te)
interface IReportQueries {
    Task<ReportCardDto> GetReportCardAsync(Guid studentId, Guid examId);              // analytics.yaml ReportCard ile aynı
    Task<GroupReportDto> GetSectionReportAsync(Guid sectionId, Guid examId);
    Task<GroupReportDto> GetInstitutionReportAsync(Guid examId);
}
```

Ayrıca `IPersonalDataExporter` (BuildingBlocks): Students, Identity, Assessment, Analytics ve Audit uygular.
