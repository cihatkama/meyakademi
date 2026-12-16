# Kimlik ve Yetki (`iam`)

REQ-KIM-01..10. Ortak kurallar: [README](README.md).

ASP.NET Core Identity tabloları (`Users`, `Roles`, `UserRoles`, `UserTokens` ve diğerleri) standart haliyle kullanılır; aşağıda yalnız eklenenler vardır.

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `Users` v (ek sütunlar) | `FirstName?`, `LastName?` (yalnız personel), `StudentId? →students`, `IsActive`, `MustChangePassword`, `TemporaryPasswordExpiresAt?`, `LastTotpStep?`, `FailedAttemptCount`, `NextAttemptAllowedAt?` | `UserName` kod, benzersiz. `StudentId` benzersiz (null hariç). Öğrenci adı burada tutulmaz. Hesap silinmez. |
| `Sessions` | `Id`, `UserId` FK, `TicketData`, `CreatedAt`, `LastActivityAt`, `IdleTimeoutMinutes` | Silinebilir (ADR-005). |

- Roller sabit altı koddur: `SystemAdministrator`, `InstitutionAdministrator`, `AssessmentOfficer`, `GuidanceCounselor`, `Teacher`, `Student`.
- Rol-izin eşlemesi koddadır; tablo yoktur.
- `Student` rolü yalnız `IAccountProvisioning` ile verilir ve başka rolle birleşmez. `SystemAdministrator`, öğrenci verisi gören rollerle birleşmez (B-15).

## Hesap durumu

```mermaid
stateDiagram-v2
  [*] --> TemporaryPassword: hesap açma / parola sıfırlama
  TemporaryPassword --> TotpSetup: parola değişti (TOTP zorunlu, kurulu değil)
  TemporaryPassword --> Active: parola değişti
  TotpSetup --> Active: kod doğrulandı
  Active --> TotpSetup: TOTP sıfırlama
  Active --> Disabled: pasifleştirme / students.student-left
  Disabled --> Active: SY yeniden etkinleştirir
```

`TemporaryPassword` 7 gün sonra geçersizdir (E-03); yeni sıfırlama gerekir. `Disabled`, pasifleştirme anında tüm oturumları siler. Ayrılan öğrencinin hesabı yeniden etkinleştirilemez.

## Olaylar

- `students.student-left`: `StudentId` hesabı pasifleşir, oturumları silinir.
- `students.student-anonymized`: `UserName` rastgele anonim değerle değiştirilir, hesap pasif kalır.
