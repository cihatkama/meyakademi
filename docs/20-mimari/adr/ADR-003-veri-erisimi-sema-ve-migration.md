# ADR-003: Veri erişimi, şema, DB hesapları ve migration

Durum: Önerildi (K2) · 16.12.2026

## Bağlam

Kural: modül başına bir DbContext ve bir şema; veri tabanı değişikliği yalnız migration ile. B-12: modül başına yalnız kendi şemasında DML hakkı olan DB kullanıcısı, migration ayrı hesapla, denetim tablosunda yalnız INSERT/SELECT. Migration dağıtımın ayrı ve geri dönüş planlı adımı olmalı.

## Seçenekler

- Veri erişimi: (a) DbContext doğrudan, (b) generic repository + unit of work, (c) Dapper/ham SQL.
- DB hesabı: (a) tek uygulama hesabı, (b) modül başına hesap.
- Migration uygulama: (a) uygulama başlarken `Database.Migrate()`, (b) idempotent SQL betiği, (c) `efbundle` ayrı adımda.

## Karar

- **DbContext doğrudan** işleyicide kullanılır; repository yok. Ortak kurulum için BuildingBlocks'ta soyut `ModuleDbContext` vardır: varsayılan şema, outbox/inbox tabloları, harmanlama ve decimal kuralları, denetim kesicisi, şemadaki migration geçmiş tablosu. Ham SQL yalnız `FromSql`/`ExecuteSql` (parametreli) ile; EF analizörü uyarıları hata sayılır.
- **Modül başına DB kullanıcısı** ve bağlantı dizesi. Şemalar arası FK ve sorgu yok. Kimse iki DbContext'i tek işlemde kullanmaz (`TransactionScope` yasak; Linux'ta dağıtık işlem desteği de yok).
- **Migration**: modül projesinde, `Data/Migrations` altında. CI idempotent SQL betiği üretir, veri tabanı mühendisi inceler; dağıtımda `migrator` servisi modül başına `efbundle`'ı `app_migrator` hesabıyla çalıştırır. Uygulama migration çalıştırmaz. Migration geriye uyumlu yazılır (genişlet/daralt); geri alma uygulama imajını geri almaktır.
- Tasarım zamanı için her modülde `internal` `IDesignTimeDbContextFactory` bulunur (sırsız sahte bağlantı dizesiyle); komutlarda başlangıç projesi Host'tur (modul-sozlesmesi.md Adım 4). A3'te doğrulanacak.

## Sonuçlar

- Modül sınırı veri tabanı izinleriyle de korunur; hatalı çapraz sorgu çalışma anında reddedilir.
- Altı bağlantı havuzu oluşur; bu ölçekte sorun değildir.
- Hesap ve yetki betikleri (`deploy/database`) veri tabanı mühendisinindir; parolalar sır deposundan gelir.
- Entegrasyon testlerinden en az bir grup, modül kullanıcılarıyla çalışıp başka şemaya erişimin reddedildiğini doğrular (MT-13).
