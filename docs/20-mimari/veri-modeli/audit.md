# Denetim (`audit`)

REQ-DEN-01..07; ADR-007. Ortak kurallar: [README](README.md).

| Tablo | Sütunlar | Kısıt ve not |
|---|---|---|
| `AuditEntries` | `OccurredAt`, `UserId?`, `Category` (`Data`, `Security`), `Action` kod, `EntityType` kod, `EntityId?`, `SubjectStudentId?`, `Changes` (JSON: kişisel olmayan alanların eski/yeni değeri), `TraceId` | Yalnız INSERT/SELECT. Ad ve numara yok. İndeks: `OccurredAt`; `UserId`; `SubjectStudentId`. |
| `PersonalValues` | `AuditEntryId` FK, `SubjectStudentId?`, `Field` kod, `OldValue?`, `NewValue?` | Kişisel alan ve serbest metin gerekçe. DELETE yalnız anonimleştirmede. |
| `RetentionSettings` v | tek satır: `RetentionDays?` | `NULL` ise silme işi hiçbir şey yapmaz (REQ-DEN-06). |

- `Action`: `Created`, `Updated`, `Viewed`, `Exported` (Data); `LoginSucceeded`, `LoginFailed`, `RoleChanged`, `AccessDenied`, `PasswordReset`, `TotpReset` (Security).
- Toplu görüntülemede öğrenci başına bir satır yazılır; böylece öğrenciye göre süzme çalışır (REQ-DEN-05).
- Başarısız girişte bilinmeyen kullanıcı adı `PersonalValues`'a yazılır, uygulama loguna yazılmaz (B-13).
- `students.student-anonymized`: o `SubjectStudentId`'nin `PersonalValues` satırları silinir.
