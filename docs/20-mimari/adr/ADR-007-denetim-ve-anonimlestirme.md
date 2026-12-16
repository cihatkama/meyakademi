# ADR-007: Denetim kaydı ve anonimleştirme (K2-3 önerisi)

Durum: Önerildi (K2); anonimleştirme kısmı hukukçu onayı bekliyor · 16.12.2026 · A2-06'da yalnız "Yazma" bölümü güncellendi (M-14, M-15 birinci kısım); K2-3'e bağlı kısımlar değişmedi

## Bağlam

- Değişiklikler kim, ne zaman, hangi kayıt, eski/yeni değerle kaydedilmeli (DEN-01, SNV-13); görüntüleme, dışa aktarma, anahtar erişimi ve güvenlik olayları da (DEN-02, 03, 07).
- Denetim kaydı uygulama üzerinden değiştirilemez ve silinemez (DEN-04), DB düzeyinde de (B-12).
- Saklama süresi dolan öğrencinin kişisel alanları anonimleştirilmeli, kurum istatistiği korunmalı (DEN-08).
- K2-3: değiştirilemez kayıttaki eski/yeni değerler kişisel veri içerebilir (ad, soyad, numara, serbest metin gerekçe). Anonimleştirme ile değiştirilemezlik çelişiyor.

## Seçenekler

1. Eski/yeni değerler ana kayıtta açık metin; anonimleştirme denetim kaydına dokunmaz. Kişisel veri denetim süresi boyunca kalır.
2. Kişisel alanların değeri hiç yazılmaz, yalnız "değişti" yazılır. En basit; DEN-01'i kişisel alanlar için karşılamaz.
3. Kişi başına anahtarla şifreleme, anonimleştirmede anahtarı silme (kripto-silme). Etkili; anahtar yönetimi karmaşık.
4. Ana kayıt kişisel değer içermez; kişisel alan değerleri ve serbest metin gerekçeler ayrı tabloda, öğrenci kimliğiyle bağlı tutulur; anonimleştirmede yalnız o satırlar silinir.

## Karar

Seçenek 4 önerilir.

Yazma:

- Değişiklik: `IAuditedEntity` varlıklarında BuildingBlocks'taki SaveChanges kesicisi alan bazında eski/yeni değeri, UserId'yi, iz kimliğini, gerekçeyi (`db.SetChangeReason`) ve ilgili öğrenci kimliğini (`SubjectStudentId`) yakalar; mesajı modül outbox'ına aynı işlemde yazar. `[PersonalData]` işaretli özellikler ve gerekçe kişisel değer olarak işaretlenir.
- Görüntüleme, dışa aktarma, anahtar erişimi, güvenlik olayı: `IAuditLog.RecordAsync` senkron yazar; yazılamazsa istek başarısız olur.
- `IAuditLog`'u Audit modülü uygular ve yalnız kendi bağlantısıyla (`ConnectionStrings:audit`, `app_audit`) yazar. Diğer modül hesaplarına `audit` şemasında hiçbir hak verilmez; MT-13 bunu da denetler (M-15).
- Erişim kaydının unutulmaması (M-14): Uç nokta `.AuditsAccess()` veya `.NoAccessAudit()` ile işaretlenir; işaretsiz uç nokta MT-17'de hata verir. `.AuditsAccess()` taşıyan uç noktada BuildingBlocks'taki uç nokta filtresi, istek içinde `IAuditLog.RecordAsync` çağrılmadan 2xx dönülmesini engeller: yanıt 500 olur ve hata loglanır. Hangi öğrencilerin görüldüğünü yalnız işleyici bildiği için kaydı işleyici yazar; filtre yalnız kaydın yazıldığını denetler.

Saklama (`audit` şeması):

- `AuditEntries`: zaman, UserId, işlem türü, varlık türü ve kimliği, SubjectStudentId, kişisel olmayan alan değişiklikleri (eski/yeni), iz kimliği. Ad ve numara yok.
- `PersonalValues`: AuditEntryId, SubjectStudentId, alan adı, eski/yeni değer veya gerekçe metni.
- `app_audit` kullanıcısı: `AuditEntries` üzerinde yalnız INSERT/SELECT; `PersonalValues` üzerinde INSERT/SELECT/DELETE. DELETE yalnız anonimleştirme işleyicisinde kullanılır. Süresi dolan kayıtları SQL Server Agent işi, migration ile gelen saklı yordamla siler.

Anonimleştirme:

1. Öğrenci modülündeki günlük iş, saklama süresi ayarlıysa ve dolmuşsa öğrencinin ad, soyad, numarasını anonim değerle günceller, imha tutanağı yazar, `students.student-anonymized` yayımlar. Süre ayarlı değilse veri değiştirmez.
2. Denetim modülü o öğrencinin `PersonalValues` satırlarını siler; ekranda "anonimleştirildi" görünür. Kimlik modülü kullanıcı adını, Sınav modülü optik satırdaki okunan numarayı anonimleştirir.
3. Ana denetim satırları kalır: kim, ne zaman, hangi kayda, hangi kişisel olmayan değeri (net, durum) değiştirdi. Öğrenci kimliği artık hiçbir ada bağlanamaz.
4. Yedeklerde veri yedek döngüsü (30 gün, E-16) boyunca kalır. İş ölçüte dayalı olduğundan yedekten dönüşten sonra aynı öğrencileri yeniden anonimleştirir.

## Sonuçlar

- DEN-01 kişisel olmayan alanlar için tam karşılanır; kişisel alanların eski/yeni değeri saklama süresi sonuna kadar karşılanır.
- Ana kayıt değiştirilemez kalır; değişebilen tek kısım açıkça sınırlı ve DB izniyle ayrılmış kişisel değer tablosudur.
- Outbox satırları kişisel değer içerebilir; 7 günde silinir.
- Personel anonimleştirmesi (E-01) aynı desenle Kimlik modülünde yapılır; MVP sonrasına bırakılabilir.
- Kesintisizlik kanıtı (karma zinciri) eklenmedi; tehdit modeli isterse ayrı ADR.

## Açık

- K2-3: hukukçu, Seçenek 4'ün "anonimleştirme" olarak kabul edilip edilmediğine ve denetim kaydının ilgili veriden bağımsız süreyle saklanmasına (E-10) karar vermeli. Reddedilirse yedek seçenek 2'dir (veri modeli değişmez, yalnız kesici kişisel değeri yazmaz).
- Saklama süreleri D-09 ile belirlenir; iş süre ayarlanana kadar veri değiştirmez.
