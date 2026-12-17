# Modül sözleşmesi

A2-01 · 16.12.2026 · Durum: K2 onayı bekliyor · A2-06'da güncellendi (rol adları, MT-01/MT-11 netleştirmesi, MT-15..17, güvenlik bulguları) · A3-03'te güncellendi (public istek tipleri ve `AddValidation`, MT-04 gevşetildi, MT-18) · K3 incelemesinde güncellendi (Adım 11 manifest alanları, MT-18 ifadesi, mimari test uygulama durumu)

Bir modülün sisteme alınmak için sunması gerekenler, iskeletin adım adım kurulumu ve sınırları denetleyen mimari testler. Gerekçeler: `mimari.md` ve `adr/`. Örneklerde sonraki modül adaylarından **Devamsızlık** (`attendance`) kullanılmıştır; adlar örnektir.

## 1. Zorunlu öğeler

| # | Öğe | Nerede | Yazan | Denetleyen |
|---|---|---|---|---|
| Z-01 | Modül adı (`IModule.Name`), şema adı | Modül sınıfı | Mimar karar verir | MT-06, MT-07 |
| Z-02 | Contracts projesi: izin kodları, sorgu arayüzleri, olaylar | `MeyAkademi.<Modul>.Contracts` | Modül geliştiricisi | MT-02, MT-05 |
| Z-03 | Uygulama projesi; public tipler yalnız modül sınıfı ve `Features` altındaki istek/yanıt tipleri (ADR-008) | `MeyAkademi.<Modul>` | Modül geliştiricisi | MT-04, MT-18 |
| Z-04 | Kendi şeması, tek DbContext, migration'lar | `Data/` | Modül geliştiricisi | MT-06, veri tabanı mühendisi |
| Z-05 | Sürümlü API (`/api/v1/{name}`), her uç noktada izin ve erişim denetimi işareti | `Features/` | Modül geliştiricisi; sözleşme sistem analisti | MT-07, MT-08, MT-16, MT-17 |
| Z-06 | İzin listesi ve rol eşlemesi, Türkçe adları | Modül sınıfı, `Resources/Messages.resx` | Modül geliştiricisi | MT-09 |
| Z-07 | Yayımlanan ve dinlenen olaylar | Contracts, `Integration/` | Modül geliştiricisi; tasarım sistem analisti | MT-05, MT-14 |
| Z-08 | Senkron bağımlılıkların ve dinlenen olayların `mimari.md` Bölüm 3.1 tablosuna (iki sütun) eklenmesi | `mimari.md` | Mimar | MT-01, MT-11 |
| Z-09 | Denetim entegrasyonu (değişiklik ve erişim) | Varlıklar, uç noktalar | Modül geliştiricisi | Entegrasyon testi |
| Z-10 | Öğrenci verisi tutuyorsa `students.student-anonymized` işleyicisi ve `IPersonalDataExporter` | `Integration/` | Modül geliştiricisi | Entegrasyon testi |
| Z-11 | Açma/kapama ayarı ve bağımlılık bildirimi | Modül sınıfı, `appsettings.json` | Modül geliştiricisi | MT-10 |
| Z-12 | DB kullanıcısı ve yetki betiği | `deploy/database` | Veri tabanı mühendisi | MT-13 |
| Z-13 | Host kataloğu satırı, çözüm dosyası, proje referansı | Host, `MeyAkademi.slnx` | Backend takım lideri | Derleme |
| Z-14 | Arayüz manifesti (menü ve rotalar) | `src/frontend/src/modules/<name>/index.ts` | Frontend geliştiricisi | Frontend lideri |
| Z-15 | Testler: birim, entegrasyon (izin/ret dahil), uçtan uca | Bölüm 4 | Geliştirici, test ajanları | QA lideri |
| Z-16 | Veri envanteri güncellemesi (KVKK) | `docs/50-guvenlik` | Güvenlik uzmanı | K4 |
| Z-17 | Kullanıcı kılavuzu bölümü | `docs/70-kilavuz` | Teknik yazar | K4 |

## 2. BuildingBlocks'un sağladığı arayüz

A3'te backend takım lideri yazar. Modüller yalnız bunları kullanır; adlar bu belgeyle bağlayıcıdır, değişikliği bu belgede güncellenir.

| Tip | Proje | Görev |
|---|---|---|
| `IIntegrationEvent`, `IntegrationEventAttribute(string name)`, `PagedResult<T>` | BuildingBlocks.Contracts | Olay işareti ve adı, sayfalı sonuç |
| `IModule` | BuildingBlocks | Modül kaydı (aşağıda) |
| `PermissionDefinition(string Code, IReadOnlyList<string> Roles)`, `SystemRoles` | BuildingBlocks | İzin ve sabit roller. `SystemRoles` sabitleri sözlükteki kod adlarıdır: `SystemAdministrator`, `InstitutionAdministrator`, `AssessmentOfficer`, `GuidanceCounselor`, `Teacher`, `Student` |
| `RequirePermission(this RouteHandlerBuilder, string code)` | BuildingBlocks | Uç noktaya izin politikası ve meta veri. Kısıtlı oturum (izin iddiası yok) her zaman reddedilir |
| `RequireAuthenticatedSession()`, `RequireRestrictedSession()` | BuildingBlocks | "Oturum yeterli" uçlar (`session=full` ister) ve kısıtlı oturuma açık uçlar. İkincisini yalnız Identity kullanır. İkisi de MT-08 sabit istisna listesindedir |
| `AuditsAccess()`, `NoAccessAudit()` | BuildingBlocks | Erişim denetimi işareti (MT-17). `AuditsAccess` filtresi, istek içinde `IAuditLog.RecordAsync` çağrılmadıysa 2xx yerine 500 döndürür |
| `ICurrentUser` (`UserId`, `Roles`, `StudentId`, `HasPermission`) | BuildingBlocks | Oturumdaki kullanıcı |
| `ModuleDbContext`, `AddModuleDbContext<T>(configuration, moduleName)`, `ModuleDbContext.DesignTimeOptions<T>(schema)` | BuildingBlocks | Şema, harmanlama kuralları, outbox/inbox, denetim kesicisi, bağlantı dizesi `ConnectionStrings:{name}` |
| `PropertyBuilder<string>.IsCode()` | BuildingBlocks | Kod sütununa `Latin1_General_100_BIN2` |
| `db.Publish(IIntegrationEvent)` | BuildingBlocks | Olayı outbox'a ekler (SaveChanges ile yazılır) |
| `IIntegrationEventHandler<T>`, `AddIntegrationEventHandler<TEvent, THandler, TDbContext>()` | BuildingBlocks | Olay işleyici; inbox `TDbContext` şemasında |
| `IAuditedEntity` (`Guid? SubjectStudentId`), `[PersonalData]`, `db.SetChangeReason(string)` | BuildingBlocks | Değişiklik denetimi |
| `IAuditLog.RecordAsync(AuditEvent, CancellationToken)` | BuildingBlocks (uygulaması Audit'te, yalnız `app_audit` bağlantısıyla yazar) | Görüntüleme, dışa aktarma, güvenlik olayı |
| `IPersonalDataExporter` | BuildingBlocks | Öğrenci veri dökümüne modül katkısı |
| `Problems` (`NotFound`, `Conflict`, `Validation`, `Forbidden`) | BuildingBlocks | ProblemDetails yanıtları, `code` ile. İstisna işleyici `DbUpdateException` içindeki SQL 2601/2627 hatasını 409 `{name}.duplicate`, 547 hatasını 400 `{name}.constraint` yanıtına çevirir. SqlException iletisini loglamaz, yalnız hata numarasını loglar (M-06) |
| `SafeFileReader` | BuildingBlocks | Güvenli XLSX/CSV/TXT okuma, izinli sütun listesi |
| `SqlServerFixture`, `TestApp` (rolle oturum açmış HTTP istemcisi), sentetik kullanıcılar | BuildingBlocks.Testing | Testler |

```csharp
public interface IModule
{
    string Name { get; }              // küçük harf, route öneki ve ayar anahtarı: "attendance"
    string? Schema { get; }           // tablosu yoksa null
    bool CanBeDisabled { get; }
    IReadOnlyList<string> DependsOn { get; }        // senkron çağrılan modüllerin Name'leri
    IReadOnlyList<PermissionDefinition> Permissions { get; }
    void AddServices(IServiceCollection services, IConfiguration configuration);
    void MapEndpoints(IEndpointRouteBuilder group);  // grup zaten /api/v1/{Name}
}
```

## 3. İskelet kurulumu (adım adım)

Yer tutucular: `<Modul>` PascalCase (`Attendance`), `<name>` küçük harf (`attendance`).

### Adım 1: Mimar onayı

Etki analizinde (süreç 8.2) mimar şunları yazar: `Name`, şema adı (T-SQL ayrılmış sözcüğü olamaz), kapatılabilirlik, senkron bağımlılıklar ve dinlenen olaylar. Mimar `mimari.md` Bölüm 3 ve 3.1 tablolarını günceller. Senkron grafik döngüsüz kalmalıdır.

### Adım 2: Projeler

```text
src/backend/Modules/Attendance/
  MeyAkademi.Attendance.Contracts/MeyAkademi.Attendance.Contracts.csproj
  MeyAkademi.Attendance/MeyAkademi.Attendance.csproj
  MeyAkademi.Attendance.Tests/MeyAkademi.Attendance.Tests.csproj
```

Contracts projesi (yalnız bu referans):

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\..\..\BuildingBlocks\MeyAkademi.BuildingBlocks.Contracts\MeyAkademi.BuildingBlocks.Contracts.csproj" />
  </ItemGroup>
</Project>
```

Uygulama projesi (diğer modüllerden yalnız izinli Contracts):

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\MeyAkademi.Attendance.Contracts\MeyAkademi.Attendance.Contracts.csproj" />
    <ProjectReference Include="..\..\..\BuildingBlocks\MeyAkademi.BuildingBlocks\MeyAkademi.BuildingBlocks.csproj" />
    <ProjectReference Include="..\..\Academics\MeyAkademi.Academics.Contracts\MeyAkademi.Academics.Contracts.csproj" />
    <ProjectReference Include="..\..\Students\MeyAkademi.Students.Contracts\MeyAkademi.Students.Contracts.csproj" />
  </ItemGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" PrivateAssets="all" />
  </ItemGroup>
  <ItemGroup>
    <InternalsVisibleTo Include="MeyAkademi.Attendance.Tests" />
    <EmbeddedResource Update="Resources\Messages.resx" />
  </ItemGroup>
</Project>
```

Sürümler `Directory.Packages.props`'tadır; csproj'da `Version` yazılmaz. Ortak ayarlar `Directory.Build.props`'tan gelir, tekrarlanmaz. Çözüme ekleme ve Host referansı Adım 10'dadır.

### Adım 3: Contracts

```csharp
namespace MeyAkademi.Attendance.Contracts;

public static class AttendancePermissions
{
    public const string RecordsRead = "attendance.records.read";
    public const string RecordsManage = "attendance.records.manage";
}

// Başka modüllerin okuyacağı veri (yalnız gerekiyorsa). Toplu, async, DTO döner.
public interface IAttendanceQueries
{
    Task<IReadOnlyList<AbsenceSummary>> GetSummariesAsync(
        IReadOnlyCollection<Guid> studentIds, DateOnly from, DateOnly to, CancellationToken ct);
}

public sealed record AbsenceSummary(Guid StudentId, int AbsentDays);

// Olay: yalnız kimlik, tarih, sayı. Ad biçimi {module}.{olay}.v{n}
[IntegrationEvent("attendance.absence-recorded.v1")]
public sealed record AbsenceRecorded(Guid StudentId, DateOnly Date) : IIntegrationEvent;
```

Kurallar (arayüz türleri: `mimari.md` Bölüm 5.1, ADR-002):

- `I<Ad>Queries`: kullanıcıya dönecek veriyi verir. Kapsamı, durum filtresini ve gizlemeyi `ICurrentUser` ile kendisi uygular. Kapsam dışı kayıt dönmez.
- `I<Ad>CatalogQueries`: kapsamsızdır. Yalnız kişisel olmayan yapı verisi (kimlik, kod, ad) döner.
- `I<Ad>SystemQueries`: kapsamsızdır. Yalnız `Integration/` ve `Jobs/` içinde kullanılır (MT-15).
- Contracts'ta EF, ASP.NET Core veya iş mantığı yoktur.

### Adım 4: Veri ve migration

```csharp
namespace MeyAkademi.Attendance.Data;

internal sealed class AttendanceDbContext(DbContextOptions<AttendanceDbContext> options)
    : ModuleDbContext(options)
{
    protected override string Schema => "attendance";

    public DbSet<AttendanceRecord> Records => Set<AttendanceRecord>();

    protected override void OnModuleModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AttendanceDbContext).Assembly);
}

internal sealed class AttendanceDesignTimeFactory : IDesignTimeDbContextFactory<AttendanceDbContext>
{
    public AttendanceDbContext CreateDbContext(string[] args) =>
        new(ModuleDbContext.DesignTimeOptions<AttendanceDbContext>("attendance"));
}
```

```csharp
namespace MeyAkademi.Attendance.Domain;

internal sealed class AttendanceRecord : IAuditedEntity
{
    public Guid Id { get; private set; }
    public Guid StudentId { get; private set; }      // başka modülün kimliği: yalnız değer, FK yok
    public Guid SectionId { get; private set; }
    public DateOnly Date { get; private set; }
    public AttendanceStatus Status { get; private set; }
    [PersonalData] public string? Note { get; private set; }
    public byte[] Version { get; private set; } = [];  // rowversion

    Guid? IAuditedEntity.SubjectStudentId => StudentId;
}
```

Yapılandırmada: `Version` için `.IsRowVersion()`, kod sütunlarında `.IsCode()`, metinlerde uzunluk, ondalıkta hassasiyet. Kullanıcı metni sütunları otomatik `Turkish_100_CI_AS` olur.

Migration komutları (depo kökünden):

```text
dotnet ef migrations add Initial --project src/backend/Modules/Attendance/MeyAkademi.Attendance --startup-project src/backend/Host/MeyAkademi.Host --context AttendanceDbContext --output-dir Data/Migrations
dotnet ef migrations script --idempotent --project src/backend/Modules/Attendance/MeyAkademi.Attendance --startup-project src/backend/Host/MeyAkademi.Host --context AttendanceDbContext
```

Üretilen SQL'i veri tabanı mühendisi inceler. Migration elle düzenlenebilir ama başka şemaya dokunamaz. Komutların A3'te Host başlangıç projesiyle çalıştığı doğrulanacak.

### Adım 5: Modül sınıfı

```csharp
namespace MeyAkademi.Attendance;

public sealed class AttendanceModule : IModule
{
    public string Name => "attendance";
    public string? Schema => "attendance";
    public bool CanBeDisabled => true;
    public IReadOnlyList<string> DependsOn => ["academics", "students"];

    public IReadOnlyList<PermissionDefinition> Permissions =>
    [
        new(AttendancePermissions.RecordsRead,
            [SystemRoles.InstitutionAdministrator, SystemRoles.GuidanceCounselor, SystemRoles.Teacher]),
        new(AttendancePermissions.RecordsManage, [SystemRoles.Teacher]),
    ];

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidation();   // üreteç bu derlemenin uç noktaları için çözümleyici üretir (ADR-008)
        services.AddModuleDbContext<AttendanceDbContext>(configuration, Name);
        services.AddScoped<IAttendanceQueries, AttendanceQueries>();
        services.AddScoped<IPersonalDataExporter, AttendancePersonalDataExporter>();
        services.AddIntegrationEventHandler<StudentAnonymized, StudentAnonymizedHandler, AttendanceDbContext>();
    }

    public void MapEndpoints(IEndpointRouteBuilder group)
    {
        RecordAttendance.Map(group);
        GetSectionAttendance.Map(group);
    }
}
```

`DependsOn`, `mimari.md` Bölüm 3.1'deki senkron sütunuyla aynı olmalıdır (MT-11). Örnekte `students` hem senkron (gösterimde ad için `IStudentQueries`) hem olay (`StudentAnonymized`) için kullanılır; bu yüzden iki sütunda da yer alır. Yalnız olay için referans verilen modül `DependsOn`'a yazılmaz.

### Adım 6: Uç nokta

Bir özellik = bir klasör, uç nokta + işleyici + istek/yanıt tipleri.

İstek/yanıt tipleri ve kullandıkları iç içe tipler ile enum'lar **üst düzey `public`** olur; aksi halde yerleşik doğrulama onları sessizce atlar (ADR-008, MT-18). İşleyici sınıfı `internal` kalır. Tip adı özellik adıyla başlar (OpenAPI şema adı çakışmasın).

```csharp
namespace MeyAkademi.Attendance.Features.RecordAttendance;

public enum RecordAttendanceStatus { Present, Absent, Late }
public sealed record RecordAttendanceItem(Guid StudentId, RecordAttendanceStatus Status, [property: MaxLength(200)] string? Note);
public sealed record RecordAttendanceRequest(Guid SectionId, DateOnly Date, [property: Required] IReadOnlyList<RecordAttendanceItem> Items);

internal static class RecordAttendance
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/records", HandleAsync)
             .RequirePermission(AttendancePermissions.RecordsManage)
             .NoAccessAudit();   // veri dönmez; değişiklik denetimi SaveChanges'te otomatik

    private static async Task<IResult> HandleAsync(
        RecordAttendanceRequest request, AttendanceDbContext db, ICurrentUser user,
        ITeachingScopeQueries teachingScope, CancellationToken ct)
    {
        // Kayıt düzeyi kapsam sunucuda; istemciden gelen kimliğe güvenilmez.
        var sections = await teachingScope.GetSectionIdsAsync(user.UserId, request.Date, ct);
        if (!sections.Contains(request.SectionId))
            return Problems.NotFound("attendance.section-not-found");   // yok ve kapsam dışı aynı yanıt

        // ... varlıkları oluştur/güncelle; gerekirse db.Publish(new AbsenceRecorded(...));
        await db.SaveChangesAsync(ct);   // değişiklik denetimi ve outbox aynı işlemde
        return Results.NoContent();
    }
}
```

Okuma uç noktası öğrenci kişisel verisi veya sonucu dönüyorsa `.AuditsAccess()` ile işaretlenir ve işleyici yanıttan önce kaydı yazar. Kayıt yazılmadan 2xx dönülürse filtre 500 döndürür:

```csharp
group.MapGet("/sections/{sectionId:guid}", HandleAsync)
     .RequirePermission(AttendancePermissions.RecordsRead)
     .AuditsAccess();

// HandleAsync içinde, kapsam uygulanıp veri okunduktan sonra:
await audit.RecordAsync(AuditEvent.View("attendance.records", studentIds), ct);
```

Öğrenci verisi dönmeyen uç noktalar (yazma, referans listesi) `.NoAccessAudit()` ile işaretlenir.

Uç nokta kuralları: async ve `CancellationToken`; okumada `AsNoTracking`; listede sayfalama (sayfasız yalnız ADR-008'deki `x-unpaged` ölçütüyle); uç noktada `*SystemQueries` kullanılmaz; URL'de yalnız GUID, metin aramada `POST .../search`; ÖĞR için öğrenci kimliği `user.StudentId`'den; hata metni kaynak dosyasından, kişisel veri yok; yayınlanmış sonuç değişikliğinde `db.SetChangeReason(gerekçe)`.

### Adım 7: Olay işleyicileri

```csharp
namespace MeyAkademi.Attendance.Integration;

internal sealed class StudentAnonymizedHandler(AttendanceDbContext db)
    : IIntegrationEventHandler<StudentAnonymized>
{
    public Task HandleAsync(StudentAnonymized e, CancellationToken ct) =>
        db.Records.Where(r => r.StudentId == e.StudentId)
                  .ExecuteUpdateAsync(s => s.SetProperty(r => r.Note, (string?)null), ct);
}
```

Dağıtıcı işleyiciyi abone DbContext'inde bir işlem içinde çalıştırır ve inbox kaydını aynı işlemde yazar. İşleyici yinelenebilir ve sıradan bağımsız olmalıdır. `ExecuteUpdate`/`ExecuteDelete` değişiklik denetimini atlar; `IAuditedEntity` tablolarında yalnız anonimleştirme işleyicisinde kullanılır.

### Adım 8: Kaynak dosyası

`Resources/Messages.resx`: Türkçe metinler; derlemede `[assembly: NeutralResourcesLanguage("tr-TR")]`. Anahtarlar: her izin kodu (izinin Türkçe adı), her hata kodu (`attendance.section-not-found`). Kodda kullanıcıya görünen Türkçe metin yazılmaz.

### Adım 9: Ayarlar

```json
{
  "Modules": { "attendance": { "Enabled": true } },
  "ConnectionStrings": { "attendance": "" }
}
```

Bağlantı dizesinin değeri depoya yazılmaz; ortamda Docker secret'tan gelir. Modüle özgü ayarlar `Modules:attendance:*` altında, seçenek sınıfıyla (`IOptions<T>`) ve başlangıçta doğrulanarak okunur.

### Adım 10: Ortak dosyalar (geliştirici ister, sahibi yapar)

- Backend takım lideri: projeleri `MeyAkademi.slnx`'e ekler, Host'a proje referansı ve `ModuleCatalog`'a `new AttendanceModule()` satırını ekler, yeni paket gerekiyorsa `Directory.Packages.props`'u günceller (ADR-011 listesinde olmalı).
- Veri tabanı mühendisi: `app_attendance` kullanıcısını ve yalnız `attendance` şemasında DML yetkisini `deploy/database` betiğine ekler.
- DevOps: migrator'a modülün `efbundle` adımını ekler.

### Adım 11: Arayüz

```ts
// src/frontend/src/modules/attendance/texts.tr.ts
export const attendanceTexts = {
  menu: { title: 'Devamsızlık' },
  // sayfa metinleri...
} as const;

// src/frontend/src/modules/attendance/index.ts
import type { ModuleManifest } from '@/shell/module-manifest';
import { attendanceTexts } from './texts.tr';

export const manifest: ModuleManifest = {
  name: 'attendance',
  routes: [
    { path: '/attendance', permission: 'attendance.records.read', load: () => import('./pages/AttendancePage') },
  ],
  menu: [
    { labelKey: 'attendance.menu.title', path: '/attendance', permission: 'attendance.records.read', order: 700 },
  ],
  messages: { 'attendance.menu.title': attendanceTexts.menu.title },
};
```

`ModuleManifest` tipi `src/frontend/src/shell/module-manifest.ts`'tedir (A3'te kesinleşti). Kurallar:

| Alan | Kural | Denetim |
|---|---|---|
| `name` | Klasör adı ve backend `IModule.Name` ile aynı. Farklıysa modül hiç görünmez (kabuk `/me`'deki açık modül listesine göre süzer) | Açılışta `collectManifests` (klasör adı) |
| `routes[].path` | Sabit yol, tüm sistemde benzersiz, **nokta içermez** (noktalı yol Host'ta dosya sayılır ve kabuğa dönmez; ADR-009). Parametreli yol kabukta henüz yoktur; ilk gereken ekranda frontend lideri ekler ve parametre yalnız GUID olur (URL kuralı, `mimari.md` Bölüm 6) | Açılışta `collectManifests` (benzersizlik) |
| `routes[].permission`, `menu[].permission` | Modülün kendi izin kodu (`{name}.` ile başlar, Contracts'taki sabitle aynı metin). Süzme yalnız kolaylıktır; yetki sunucudadır | İnceleme |
| `menu[].labelKey` | `messages` içinde bulunmalı | Açılışta `collectManifests` |
| `menu[].order` | Modüller arası sıra; modül başına yüzlük aralık (`attendance` 700..799), çakışmayı frontend lideri çözer | İnceleme |
| `messages` | Yalnız kabuğun modülü yüklemeden göstermesi gereken metinler (menü başlıkları). Değerler modülün `texts.tr.ts` dosyasından alınır; manifest'e metin elle yazılmaz. Manifest her açılışta yüklenir; sayfa metinleri `messages`'a konmaz, sayfa ile birlikte tembel yüklenir | İnceleme |

Modül yalnız `@/shared` ve `@/shell`'in dışa açtığı API'yi içe aktarır (ESLint `mey/module-boundaries`). Kullanıcıya görünen tüm metinler `src/modules/attendance/texts.tr.ts`'te Türkçe; bileşende metin yazılmaz.

## 4. Testler

Modül test projesi `MeyAkademi.<Modul>.Tests`: xunit.v3, gerçek SQL Server (Testcontainers; test derlemesi başına bir konteyner ve bir veri tabanı, tüm migration'lar uygulanmış). Bellek içi veri tabanı kullanılmaz. Her test kendi sentetik verisini benzersiz kimliklerle kurar, veriyi sıfırlamaya dayanmaz. Zaman `TimeProvider` ile sabitlenir.

| Tür | Zorunlu kapsam |
|---|---|
| Birim | Domain kuralları, hesaplar, durum geçişleri; her REQ kabul ölçütüne en az bir test |
| Entegrasyon (modül) | Her uç nokta: başarılı yol; doğrulama hatası (400); **her rol için izin/ret** (izinli roller 2xx, diğerleri 403, anonim 401); kapsam dışı kayıt 404; eşzamanlı güncelleme 409 (varsa); değişiklik ve görüntüleme sonrası denetim kaydı; yanıt ve hata gövdesinde kişisel veri yok |
| Entegrasyon (olay) | Yayımlanan olay outbox'ta; dinlenen olay işlenince beklenen değişiklik; aynı olay iki kez gelince tek etki |
| KVKK | `student-anonymized` sonrası modülde ad/numara/serbest metin kalmaz; `IPersonalDataExporter` öğrencinin verisini döner |
| Türkçe | Kullanıcı metninde arama/sıralama varsa İ/ı testi |
| Uçtan uca | Kritik yolculuk (otomasyon test mühendisi, `tests/e2e`) |

## 5. Mimari testler

`tests/architecture/MeyAkademi.ArchitectureTests` (backend takım lideri yazar). Ek kütüphane yok: proje dosyası okuma, `Assembly.GetReferencedAssemblies()`, yansıma, EF model meta verisi ve Host'un `EndpointDataSource`'u kullanılır. Modül listesi Host'taki `ModuleCatalog`'dan alınır; yeni modül test değiştirilmeden denetlenir.

**Test verisi.** `mimari.md` Bölüm 3.1 tablosu testte modül başına iki küme olarak aynen tutulur. Tablo değişirse test verisi aynı değişiklikte güncellenir.

- `Sync[m]`: senkron sütunu.
- `Events[m]`: olay sütunundaki olayların yayımlayan modülleri.

Bu bölümde "Bölüm 3.1" her zaman `mimari.md` Bölüm 3.1'dir.

| No | Denetim | Yöntem |
|---|---|---|
| MT-01 | Modül projesinin proje referansları yalnız şunlardır: kendi Contracts'ı, BuildingBlocks ve `Sync[m] ∪ Events[m]` kümesindeki modüllerin Contracts'ı. Başka modülün uygulama projesine asla referans verilmez | csproj `ProjectReference` + `Assembly.GetReferencedAssemblies()` |
| MT-02 | Contracts projesi yalnız `BuildingBlocks.Contracts` ve BCL'e bağlıdır; EF Core ve ASP.NET Core derlemesi yok | Derleme referansları |
| MT-03 | BuildingBlocks hiçbir modüle referans vermez; modül uygulama projelerine yalnız Host ve modülün kendi test projesi referans verir | csproj |
| MT-04 | Modül uygulama derlemesinin public tipleri: `IModule` uygulayan tek sınıf ve ad alanı `MeyAkademi.<Modul>.Features.` ile başlayan üst düzey `sealed record` veya `enum` tipleri (ADR-008). Başka public tip (sınıf, arayüz, DbContext, varlık) yoktur | Yansıma (`GetExportedTypes`) |
| MT-05 | Contracts'taki public tipler arayüz, `sealed record`, enum veya sabit sınıfıdır. Olaylar `IIntegrationEvent` uygular, `[IntegrationEvent]` adı `{module}.` ile başlar, `.v{n}` ile biter ve tüm sistemde benzersizdir | Yansıma |
| MT-06 | Modülün en çok bir DbContext'i vardır, `ModuleDbContext`'ten türer; tüm tablolar `IModule.Schema`'dadır; migration geçmiş tablosu şemadadır; başka derlemeden varlık tipi yoktur; `Schema` null ise DbContext yoktur | EF `Model.GetEntityTypes()` (bağlantısız) |
| MT-07 | Modülün tüm uç noktaları `/api/v1/{Name}/` altındadır | `EndpointDataSource` + modül meta verisi |
| MT-08 | Her uç noktada `RequirePermission` meta verisi vardır ve kod kayıtlı bir izindir; istisnalar testteki sabit listelerdedir: anonim, `RequireAuthenticatedSession`, `RequireRestrictedSession` | `EndpointDataSource` |
| MT-09 | İzin kodları benzersizdir, `{Name}.` ile başlar, her birinin Türkçe kaynak girdisi vardır, rolleri `SystemRoles`'tadır | Yansıma + kaynak |
| MT-10 | Her kapatılabilir modül kapalıyken Host başlar ve uç noktaları 404 döner; kapalı modüle bağımlı modül açıksa Host başlamaz; çekirdek modül kapatılamaz | WebApplicationFactory, ayar geçersiz kılma |
| MT-11 | (a) `IModule.DependsOn` = `Sync[m]`, ve `DependsOn` grafiği döngüsüzdür. (b) Modül derlemesindeki tüm tiplerin (iç içe ve derleyici üretimi dahil) yapıcı parametreleri, alanları ve metot parametreleri taranır. Minimal API işleyici parametreleri de bu taramaya girer. Başka modülün Contracts'ındaki bir arayüz bulunursa o modül `Sync[m]`'de olmalıdır. Bulunan tip `IIntegrationEvent` ise yayımlayanı `Events[m]`'de olmalıdır | Yansıma |
| MT-12 | Yasaklı API'ler: `EnableSensitiveDataLogging`, `Database.Migrate`/`EnsureCreated` (üretim kodu), `FromSqlRaw`/`ExecuteSqlRaw`, `TransactionScope`, `DateTime.Now`/`DateTime.UtcNow` (`TimeProvider` kullanılır), kültürsüz `ToUpper`/`ToLower` | `BannedSymbols.txt` + BannedApiAnalyzers (derleme hatası) |
| MT-13 | Her modül DB kullanıcısı başka modülün şemasına (`audit` dahil) SELECT ve INSERT yapamaz; `app_audit` ana denetim tablosunda UPDATE/DELETE yapamaz | Testcontainers, `deploy/database` betiğiyle oluşturulan kullanıcılar |
| MT-14 | Her olay tipi JSON'a yazılıp okununca eşittir | Yansıma + System.Text.Json |
| MT-15 | Adı `SystemQueries` ile biten arayüze bağımlılık (yapıcı, alan, metot parametresi) yalnız ad alanı `MeyAkademi.<Modul>.Integration` veya `MeyAkademi.<Modul>.Jobs` ile başlayan tiplerde bulunur (M-05) | Yansıma, MT-11 (b) ile aynı tarama |
| MT-16 | Kısıtlı oturumla (`password-change-required` ve `mfa-setup-required` ayrı ayrı) `EndpointDataSource`'taki her uç noktaya istek atılır. Sabit `RequireRestrictedSession` listesi ve anonim liste dışındaki tüm uçlar 403 döner (M-03) | WebApplicationFactory, `TestApp` kısıtlı oturum |
| MT-17 | Her uç noktada `AuditsAccess` veya `NoAccessAudit` meta verilerinden tam biri vardır (M-14) | `EndpointDataSource` |
| MT-18 | Her uç noktanın DI servisi olmayan işleyici parametrelerinden, kendisinde veya iç içe özellik/koleksiyon öğe tiplerinde `ValidationAttribute` bulunan her tip `Type.IsVisible` (etkin public) olmalıdır; böyle tip veya doğrudan `ValidationAttribute` taşıyan parametre (ör. `[Range] int pageSize`) içeren modül derlemesi `AddValidation()` çağırmalıdır (çağrının etkisini her uç noktanın 400 entegrasyon testi kanıtlar) (ADR-008) | `EndpointDataSource` + `MethodInfo` meta verisi, yansıma |

Arayüz tarafı: `src/modules/<a>` içinden `src/modules/<b>` içe aktarımı lint hatasıdır (frontend lideri). A3'te `no-restricted-imports` yerine aynı işi yapan yerel kural `mey/module-boundaries` yazıldı (`src/frontend/eslint.config.js`); kabuk ve `shared` de modülleri doğrudan içe aktaramaz.

### Uygulama durumu (K3, 17.12.2026)

A3 iskeletinde modül yoktur; bazı denetimler denetleyecek bir şey olmadan yazılamaz veya boş geçer. **Bir modülün ilk PR'ı, aşağıda "ilk modülle" yazan denetimler aynı PR'da veya önce birleşmeden birleşmez** (A4.1 giriş koşulu). Sorumlu: backend takım lideri.

| No | Durum | Yer |
|---|---|---|
| MT-01, MT-02, MT-03 | Var | `ReferenceTests.cs` |
| MT-04 | Var (kural kendi örnekleriyle sınanıyor; katalog boş) | `ModuleRuleTests.cs` |
| MT-05 | İlk modülle (ilk Contracts projesiyle) | — |
| MT-06 | İlk modülle (ilk DbContext ve `ModuleDbContext` ile) | — |
| MT-07, MT-08 | Var (istisna listeleri: sağlık, OpenAPI) | `EndpointTests.cs` |
| MT-09 | Kısmen: benzersizlik ve önek var; Türkçe kaynak girdisi ve `SystemRoles` denetimi ilk modülle | `ModuleRuleTests.cs` |
| MT-10 | Kısmen: kayıt kuralları birim testte; "kapalı modülün uçları 404" ilk kapatılabilir modülle | `ModuleRegistryTests.cs` |
| MT-11 (a) | Var | `ModuleRuleTests.cs` |
| MT-11 (b), MT-15 | İlk modülle (aynı tarama) | — |
| MT-12 | Var (derleme) | `BannedSymbols.txt` |
| MT-13 | `deploy/database` betikleri ve ilk modül hesabıyla | — |
| MT-14 | İlk olayla | — |
| MT-16 | İlk modülle; Identity'nin kısıtlı oturum uçlarından önce | — |
| MT-17 | İlk modülle (`AuditsAccess`/`NoAccessAudit` BuildingBlocks'a eklenince) | — |
| MT-18 | Var (kural kendi örnekleriyle sınanıyor) | `ValidationTests.cs` |

## 6. Yapılmaz

- Başka modülün tablosuna, şemasına veya `internal` tipine erişmek; şemalar arası FK; iki DbContext'i tek işlemde kullanmak.
- Contracts'a EF varlığı, iş mantığı veya ASP.NET Core tipi koymak.
- Öğrenci adı/numarasını kendi tablosunda kopyalamak (gösterimde `IStudentQueries`).
- Olay yükünde kişisel veri taşımak; log, hata mesajı veya URL'ye kişisel veri yazmak.
- İzinsiz uç nokta; kapsamı arayüzde uygulamak; ÖĞR'nin öğrenci kimliğini istekten almak; uç nokta işleyicisinde `*SystemQueries` kullanmak.
- Başka modülün Contracts'ını yalnız olay için referans alıp oradaki sorgu arayüzünü kullanmak (MT-11).
- Migration dışında şema değişikliği; uygulama başlarken migration.
- ADR-011 listesinde olmayan paket eklemek; repository, aracı (mediator), nesne eşleyici katmanı eklemek.
- Host veya kabuk dosyalarını modül geliştiricisinin değiştirmesi (Adım 10).

## 7. Modül kabul kontrol listesi (K4 öncesi)

- [ ] Z-01..Z-17 tamam.
- [ ] `dotnet build` uyarısız, modül ve mimari testler geçiyor (komut çıktısıyla).
- [ ] Her uç nokta için rol bazlı izin/ret testi var; öğrenci verisi dönen uçlar `.AuditsAccess()` ile işaretli.
- [ ] Migration SQL'i veri tabanı mühendisince incelendi.
- [ ] Modül kapalıyken sistem çalışıyor, menüsü görünmüyor.
- [ ] Güvenlik incelemesinde kritik/yüksek bulgu yok.
