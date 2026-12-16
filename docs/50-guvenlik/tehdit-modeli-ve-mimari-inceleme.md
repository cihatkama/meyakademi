# Tehdit modeli ve mimari güvenlik incelemesi

A2-03 · 16.12.2026 · Durum: K2 incelemesi bekliyor

Girdiler: `docs/20-mimari/mimari.md`, `docs/20-mimari/adr/ADR-001..011`, `docs/20-mimari/modul-sozlesmesi.md` (MT listesi), `docs/10-analiz/gereksinimler.md`, `docs/50-guvenlik/veri-envanteri-ve-ilk-analiz.md`, `docs/00-yonetim/acik-sorular.md`.
Kod yok; inceleme mimari belge düzeyindedir. Veri envanteri (E-01..E-16) ve ilk tehdit listesi (T-01..T-10) A1-04 belgesindedir, burada tekrarlanmaz. Hukuki uygunluk onayı değildir (Bölüm 7).

Önem ölçeği A1-04 ile aynıdır. **Kritik ve yüksek bulgu kapanmadan K2 kapısı geçilmemelidir.**

## 1. Güven sınırları

| # | Sınır | Mimarideki koruma |
|---|---|---|
| GS-1 | İnternet → Caddy | TLS 1.2+, HSTS, tek dış giriş (443/80) |
| GS-2 | Caddy → `app` | İç ağ; ForwardedHeaders yalnız tanımlı vekil |
| GS-3 | Kullanıcı → API (rol/kapsam) | Çerez + sunucu oturumu, izin politikası, sorguda kapsam |
| GS-4 | Modül → modül | Contracts arayüzü, olay; DB'de modül başına kullanıcı |
| GS-5 | `app` → SQL Server | `Encrypt=True`, modül hesapları, `sa` yok |
| GS-6 | Ayrıcalıklı insanlar (SY, DBA, sunucu yöneticisi) → DB, yedek, sırlar | TDE, şifreli yedek, Docker secrets |
| GS-7 | Yüklenen dosya → ayrıştırıcı | Güvenli okuyucu, sınırlar, izinli sütun |

## 2. Tehdit modeli (mimariye göre)

| Tehdit | Mimarideki önlem | Kalan risk → bulgu |
|---|---|---|
| T-01 Başkasının sonucunu görme | ÖĞR kimliği oturumdan; kapsam sahibi modülün sorgusunda; 404 = kapsam dışı; rol bazlı izin/ret testi | Kapsamsız `SystemQueries` uç noktada kullanılabilir (M-05); kısıtlı oturumun yeni uç noktalarda unutulması (M-03) |
| T-02 Küçük grup çıkarımı | Gizleme Analitik'te tek yerde (ADR-006) | Mimari düzeyde ek bulgu yok; A1 B-07 testleri |
| T-03 Yetkisiz sonuç değiştirme | rowversion, düzeltme geçmişi, outbox'lı denetim, `app_audit` yalnız INSERT | SY rol/kimlik bilgisi sıfırlamayla ÖDS olabilir (M-01); DBA/modül hesabıyla doğrudan UPDATE iz bırakmaz (M-09); başarısız denetim mesajı kaybolabilir (M-07) |
| T-04 Sınav öncesi anahtar sızması | Yayın öncesi yalnız ÖDS, erişim denetimi, dosya saklanmaz, TDE | SY'nin ÖDS hesabını devralması (M-01); DBA/`app_assessment` sırrıyla okuma iz bırakmaz (M-09). Süreçte anahtarın sınav sonrası yüklenmesi en etkili önlem olarak kalır |
| T-05 Toplu veri sızdırma | TOTP, dışa aktarma denetimi, ibare, no-store, şifreli yedek | Geçici parola listesi SY'de (M-02/K2-8); XSS ile oturum içinden toplu çekme (M-04); olağandışı dışa aktarma uyarısı mimaride yok (M-17); TOTP gizli anahtarları DB'de açık (M-10) |
| T-06 İçe aktarma dosyasıyla saldırı | Bellekte ayrıştırma, uzantı/içerik, boyut, satır, zip sınırları, `.xlsm` ret, izinli sütun | İstek boyutu sınırı uç noktada tanımlı değil; formül hücresi (M-18) |
| T-07 Hesap ele geçirme / toplu kilit | Kilit yok, kademeli gecikme, IP sınırı, personelde TOTP | TOTP adımında deneme sınırı yok (M-08); okul NAT'ı arkasında IP sınırı kendi kendine kesinti (M-12); kullanıcı adı numaralandırma (M-19) |
| T-08 Log/URL sızıntısı | URL'de GUID, arama POST, ProblemDetails, `EnableSensitiveDataLogging` yasak | SqlException iletisi tekil anahtar değerini (öğrenci no) loga taşır (M-06) |
| T-09 Ağda dinleme | TLS, `Encrypt=True;TrustServerCertificate=False` | Sunucu tarafı zorlama ve `Strict` yok (M-11) |
| T-10 Yayın öncesi sonucun öğrenciye ulaşması | Durum filtresi sorguda; Analitik okuma modeli yalnız yayın olayıyla oluşur | Ek bulgu yok |
| T-11 Ayrılan öğrencinin erişimi sürer | `students.student-left` → oturum silme | Olay teslimi başarısızsa hesap açık kalır (M-13) |
| T-12 Ayrıcalıklı iç kullanıcı (SY/DBA) | B-15, modül hesapları, Agent ile silme | M-01, M-09, M-10 |

## 3. Bulgular

Kritik bulgu yok. **Yüksek: M-01.**

| # | Önem | Bileşen | İstismar senaryosu | Çözüm |
|---|---|---|---|---|
| M-01 | **Yüksek** | Kimlik (ADR-005, B-15), V-02 | SY yeni bir hesap açıp ona KY veya ÖDS rolü verir; ya da mevcut KY/ÖDS hesabının parolasını sıfırlar, geçici parolayla girer, kendi telefonuna TOTP kurar. B-15 yalnız SY'nin **kendi** hesabını kısıtladığı için SY tüm öğrenci verisine ve sınav öncesi anahtara erişir; denetimde işlem "meşru" görünür. Aynı yol öğrenci hesabı için de geçerlidir (tek öğrenci). | (1) Öğrenci verisi gören role (KY, ÖDS, REH, ÖĞT) atama ve bu rollerdeki hesapta parola/TOTP sıfırlama **dört göz** ile etkinleşir: SY ister, KY onaylar (KY hesabı için ikinci bir tanımlı yetkili). (2) Sıfırlama ve rol atamasında hesap sahibine sonraki girişte, KY'ye denetim ekranında uyarı. (3) Güvenlik olayı olarak denetime yazılır. Gereksinim değişikliği ister (REQ-KIM-05, 08, 09); K2 kararı. Dört göz kabul edilmezse (2)+(3) ve riskin yazılı kabulü. |
| M-02 | Orta | Kimlik/Öğrenci, K2-8 | SY toplu hesap açınca ad, numara, geçici parola listesini görür ve dağıtır; liste sızarsa 7 gün içinde toplu hesap devralma. V-02 ile çelişir. | Bölüm 4, K2-8 önerisi. |
| M-03 | Orta | Kısıtlı oturum (ADR-005) | Geçici parola veya TOTP kurulumu bekleyen oturum, kontrolü unutan yeni bir uç noktaya erişir. | Kısıtlı oturum biletine **hiç izin iddiası yazılmaz**; böylece `RequirePermission` her yerde reddeder. Yalnız sabit listedeki kurulum/parola uçları ayrı politikayla açılır. MT-08'e eklenecek test: kısıtlı oturumla tüm izinli uçlar 403. |
| M-04 | Orta | Host, SPA (Bölüm 6, 13) | Arayüzde bir XSS, `HttpOnly` çereze rağmen aynı kökten API çağırıp (antiforgery belirtecini de okuyarak) kurum raporunu çeker. Mimaride CSP ve güvenlik başlıkları yok. | Host veya Caddy'de: `Content-Security-Policy: default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'`, `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer`. Satır içi betik yok (Vite uyumlu). `dangerouslySetInnerHTML` ESLint ile yasak. |
| M-05 | Orta | Contracts (ADR-002 §5.1) | `*SystemQueries` arayüzleri public; bir geliştirici uç nokta işleyicisinde kapsamsız metodu çağırır, ÖĞT tüm kurumu görür. Yalnız adlandırma kuralıyla korunuyor. | Mimari test (yeni MT): `*SystemQueries` tipine bağımlılık yalnız `Integration/` ve `Jobs/` ad alanlarında. |
| M-06 | Orta | Log (Bölüm 6, 14) | Öğrenci numarası tekil indeksli; mükerrer kayıtta SqlException iletisi "duplicate key value is (12345)" içerir, istisna işleyici bunu stdout'a yazar. | BuildingBlocks'ta `DbUpdateException` 2601/2627/547 hataları 409/400'e eşlenir, iletisi loglanmaz; istisna işleyicide SqlException için yalnız hata numarası loglanır. Testi: mükerrer içe aktarmada log çıktısında numara yok. |
| M-07 | Orta | Outbox, denetim (§5.2, §9) | Denetim mesajı 10 denemeden sonra "başarısız" kalır; değişiklik yapılmış ama denetim kaydı yok. Saldırgan bunu bilerek tetikleyemese de iz kaybı olur. | Başarısız denetim mesajları temizlikte silinmez, `/health/ready` "degraded" ve işletim uyarısı; elle yeniden oynatma komutu. Denetim mesajları için deneme sınırı yerine sınırsız artan bekleme önerilir. |
| M-08 | Orta | TOTP (ADR-005) | Parolayı ele geçiren saldırgan TOTP adımında sınırsız deneme yapar (10^6 kod, her 30 sn'de yeni pencere). | TOTP ve yedek kod hataları parola hatalarıyla aynı hesap başı kademeli gecikmeye girer; oturum başına en çok 5 deneme, sonra yeniden parola. |
| M-09 | Orta | SQL Server (ADR-003, §10) | DBA ya da sunucuya erişip `/run/secrets` içinden `app_assessment` parolasını okuyan kişi sonucu veya anahtarı doğrudan değiştirir/okur; uygulama denetimi bunu görmez. | SQL Server Audit (Standard'da veri tabanı düzeyi denetim mevcut): `assessment` ve `iam` şemalarında `app_*` dışı her DML/SELECT ile tüm sysadmin oturumları dosyaya; dosya sunucu dışına aktarılır. Sır dosyaları yalnız `app` kullanıcısı okuyabilir (0400). |
| M-10 | Orta | Kimlik (ADR-005 Sonuçlar) | Identity TOTP gizli anahtarını açık metin saklar. DB'yi okuyan (DBA, SQL enjeksiyonu, çalınan yedek + sertifika) parola özetini kırmadan bile ikinci etkeni atlar. | Özel `UserStore` ile kimlik doğrulayıcı anahtarı ve kurtarma kodu özetleri Data Protection ile şifrelenir; anahtar halkası DB'den ayrı birimde (mevcut karar). Ek paket gerekmez. |
| M-11 | Düşük | SQL bağlantısı (REQ-GNL-08) | İstemci yapılandırması bozulursa (ör. sertifika sorunu "çözmek" için `TrustServerCertificate=True`) bağlantı şifresiz/doğrulamasız kalabilir. | Sunucuda `network.forceencryption = 1`; istemcide `Encrypt=Strict` (TDS 8.0, SQL Server 2022+ ve Microsoft.Data.SqlClient 5+; A3'te doğrulanmalı) ve `HostNameInCertificate`; kurum içi CA `app` imajına eklenir. `mssql` portu ana makineye yayımlanmaz. CI'da bağlantı dizesinde `TrustServerCertificate=True` arayan denetim (test ortamı hariç). |
| M-12 | Orta | Hız sınırı (ADR-005) | Sonuç günü okuldaki yüzlerce öğrenci aynı NAT IP'sinden girer; IP sınırı herkesi engeller (kendi kendine hizmet dışı). | Birincil koruma hesap başı gecikme; IP sınırı yalnız başarısız denemeleri sayar ve kurum IP aralığı için ayrı (yüksek) sınır ayarı. A5 yük testinde tek IP'den 300 giriş senaryosu. |
| M-13 | Orta | Ayrılış (OGR-07, K1-3) | `students.student-left` teslimi başarısız olursa ayrılan öğrencinin hesabı açık kalır ("hemen kapanır" kararı bozulur). | Students zaten Identity Contracts'ını çağırabiliyor: ayrılışta `IAccountProvisioning.DeactivateAsync` senkron çağrılır, olay yedek olarak kalır. Bilet doğrulamasında hesap etkinliği de kontrol edilir. |
| M-14 | Orta | Denetim (§9) | Görüntüleme kaydı her uç noktada elle `IAuditLog.RecordAsync` ile yazılıyor; unutulan uç nokta kayıtsız erişim demektir (REQ-DEN-02). | Uç nokta meta verisi (ör. `.AuditsAccess(kind)`) + uç nokta filtresi; öğrenci verisi dönen izinli uçlar için mimari test. |
| M-15 | Orta | Denetim DB hesabı (§9, ADR-007) | `IAuditLog` "doğrudan audit şemasına" yazıyor; hangi hesabın yazdığı belirsiz. Modül hesaplarına `audit` INSERT verilirse MT-13 ve en az yetki ilkesi delinir. `app_audit`'in `PersonalValues` üzerindeki tablo düzeyi DELETE hakkı, Audit modülündeki bir hatayla toplu silmeye açık. | `IAuditLog` yalnız `ConnectionStrings:Audit` (`app_audit`) ile yazar. `PersonalValues` DELETE hakkı yerine `audit.DeletePersonalValuesForStudent(@StudentId)` saklı yordamına yalnız EXECUTE. |
| M-16 | Orta | Bağımlılıklar (ADR-011) | Bilinen açıklı bir paket (doğrudan veya geçişli) fark edilmeden canlıya çıkar. | `NuGetAudit` + `NuGetAuditMode=all` (uyarılar hata olduğundan derleme kırılır), `npm audit --audit-level=high`, imaj taraması CI adımı; aylık güncelleme. Lisans notu: ClosedXML'in geçişli bağımlılığı SixLabors.Fonts'un 2.x sürümleri Six Labors Split License'a tabidir; ClosedXML'in hangi sürümü çektiği A3'te doğrulanmalı (**doğrulanmadı**). |
| M-17 | Düşük | Dışa aktarma (B-10, B-08) | KY/ÖDS hesabıyla kısa sürede çok sayıda dışa aktarma; düzeltmeler KY'ye görünmez. A1'de önerilen uyarı ve düzeltme özeti mimaride yok. | Raporlama dışa aktarma sayacı (kullanıcı başına günlük eşik) ve KY'ye denetim ekranında uyarı; düzeltme özeti raporu. Analistin gereksinime işleyip işlemediği teyit edilmeli. |
| M-18 | Düşük | İçe aktarma (§11) | 5 MB sınırı okuyucuda; istek gövdesi daha önce Kestrel varsayılanına (yaklaşık 30 MB) kadar belleğe alınır. Formül hücresi okunurken hesaplanabilir. | Yükleme uçlarında `RequestSizeLimit` ve form sınırları; formül içeren hücre değeri reddedilir veya önbellekteki değer okunur. |
| M-19 | Düşük | Giriş | Kullanıcı adı = öğrenci no; farklı yanıt/süre ile hangi numaraların hesap olduğu anlaşılır. Var olmayan kullanıcı adıyla başarısız giriş denetime yazılırken ad metni kaydedilebilir. | Var olan/olmayan kullanıcıda aynı yanıt ve sahte özet hesabıyla benzer süre. Var olmayan kullanıcı için denetimde kullanıcı adı yerine anahtarlı özet (HMAC) veya hiçbir şey. |
| M-20 | Düşük | Oturum (ADR-005) | DB okunursa `iam.Sessions` içindeki anahtarlarla oturum çalınır; girişte ve yetki yükselişinde (TOTP sonrası, parola değişimi) anahtar değişmezse sabitleme riski. | Oturum anahtarı 256 bit rastgele, DB'de SHA-256 özeti tutulur; TOTP adımı ve parola değişiminde yeni oturum anahtarı. |
| M-21 | Düşük | Ham SQL (ADR-003, MT-12) | `FromSqlRaw`/`ExecuteSqlRaw` yasak ama `ExecuteSqlRawAsync`, `SqlQueryRaw`, `SqlCommand` ile birleştirme yasak listede değil; Agent saklı yordamında dinamik SQL. Sıralama alanı istemciden gelirse dinamik sütun adı. | `BannedSymbols.txt`'e `ExecuteSqlRawAsync`, `SqlQueryRaw`, `SqlCommand.CommandText` setter eklenir; sıralama yalnız izinli liste; saklı yordamlarda yalnız `sp_executesql` parametreli. |
| M-22 | Düşük | Sağlık uçları | `/health/ready` anonim ve internete açıksa DB/outbox durumunu dışarı verir. | Caddy `/health/*` yolunu dışa yönlendirmez veya yalnız durum kodu döner. |

Olumlu bulgular (değiştirilmemeli): sunucu taraflı oturum ve anında iptal, `SameSite=Strict` + antiforgery, URL'de yalnız GUID ve POST arama, olayda kişisel veri yok, modül başına DB hesabı ve MT-13 testi, ad/numaranın tek modülde tutulması, canlıda OpenAPI kapalı, yüklenen dosyanın diske yazılmaması, formül kaçışı.

## 4. K2 önerileri

**K2-1 (ÖĞT/REH için TOTP): Zorunlu olsun, kapatılamasın.** Sistem internete açık; parola tek etken olunca oltalamayla ele geçen bir ÖĞT hesabı birkaç şubenin (yüzlerce öğrenci) sonuçlarını ve şube dışa aktarmasını, REH hesabı hedef bölüm dahil tüm sorumlu öğrenci verisini verir. Ek maliyet giriş başına bir koddur; telefon kaybında SY yedek kod verir. `Identity:Totp:RequiredForRoles` ayarı kalabilir ama canlıda değiştirilmesi denetime yazılmalı. Not: REQ-KIM-09/V-10 "ayarlanabilir", ekran akışları AS-05 "tüm personele zorunlu" diyor; analist bu karara göre birleştirmeli.

**K2-3 (anonimleştirme ve değiştirilemez denetim): ADR-007 Seçenek 4 güvenlik açısından uygundur**, şu koşullarla:
1. Silme M-15'teki saklı yordamla, yalnız `SubjectStudentId` ile yapılır; imha tutanağına silinen satır sayısı yazılır.
2. Outbox'taki kişisel değerli denetim mesajları (başarısız olanlar dahil, M-07) anonimleştirmede de temizlenir veya en geç 7 günde düşer.
3. Kesici `[PersonalData]` işaretini unutan alanı yakalamak için mimari test: öğrenci varlığındaki her `string` özellik ya `[PersonalData]` ya açıkça "kişisel değil" işaretli olmalı.
4. Kalan risk (hukukçuya): ana kayıtta kalan `SubjectStudentId`, sınav anı şube kopyası, tarih ve net birlikte, eski bir karneye sahip kişi tarafından yeniden tanımlamaya izin verebilir; yedeklerde 30 gün açık veri kalır. Bu durumun "anonim" mi "takma adlı" mı sayılacağına hukukçu karar verir (H-12).
Hukukçu reddederse Seçenek 2 (kişisel alan değeri yazılmaz) güvenlik açısından da kabul edilebilir.

**K2-8 (geçici parola listesi): Öğrenci hesabı açma ve öğrenci parola sıfırlama KY'ye (Öğrenci modülü) geçsin; SY yalnız personel hesaplarını yönetsin.**
- Mimari zaten uygun: Öğrenci modülü `IAccountProvisioning` ile hesap açar. KY içe aktarma sonrasında şube bazında hesap açar; çıktı şube başına bir kez üretilir, sunucuda saklanmaz, indirme denetime yazılır, parola 7 günde veya ilk girişte geçersiz olur (B-09). Dağıtım sınıfta REH veya KY tarafından, öğrenciye tek tek kâğıt fişle.
- SY'nin kullanıcı listesinde öğrenci hesapları görünmez (yalnız sayı); öğrenci hesabının pasifleştirilmesi ayrılış akışıyla (M-13) olur.
- Gereksinim etkisi (analist): REQ-KIM-05, REQ-KIM-08, V-06 ve rol matrisinin "Kullanıcı, rol, parola sıfırlama" satırı öğrenci hesapları için KY'ye taşınır. Bu çözüm M-01'in öğrenci hesabı kolunu da kapatır.

## 5. Sızmış parola listesi kaynağı

**Öneri: Have I Been Pwned "Pwned Passwords" SHA-1 karma listesi, sıklık eşiğiyle süzülmüş alt küme + kuruma özgü küçük liste.**
- Liste resmi indirme aracıyla (PwnedPasswordsDownloader, MIT) alınır, görülme sayısı eşiğin (ör. ≥ 10) üstündeki karmalar sıralı ikili dosyaya veya Bloom filtresine dönüştürülür; dosya dağıtımda birimden okunur, depoya konmaz (boyut). Uygulama parolanın SHA-1'ini yalnız bellekte hesaplar, dış servise istek yok (ADR-005 ile uyumlu).
- Lisans: Pwned Passwords verisinin CC BY 4.0 ile sunulduğu bilgisi bendedir; **çevrimiçi doğrulanmadı.** A3'te haveibeenpwned.com sayfasından lisans ve atıf koşulu teyit edilmeli; atıf "Hakkında" ekranına veya `THIRD-PARTY-NOTICES` dosyasına yazılır.
- Kuruma özgü liste (kendimiz yazarız, lisans sorunu yok): kurum adı türevleri, "sifre", "parola", "123456" türevleri, yıl/mevsim kalıpları, yaygın Türkçe takım ve isim kalıpları, kullanıcı adının (öğrenci no) kendisi.
- Kaçınılacak: kaynağı sızıntı dökümü olan açık metin listeler (ör. rockyou türevleri). SecLists deposu MIT lisanslıdır ama içerik kaynağı belirsiz; birincil kaynak yapılmamalı.

## 6. SQL Server, en az yetki ve yedek denetimi (mimari düzey)

| Konu | Mimarideki karar | Durum |
|---|---|---|
| Bağlantı şifrelemesi | `Encrypt=True;TrustServerCertificate=False` | Yeterli; M-11 sertleştirmesi önerilir |
| En az yetkili hesap | Modül başına yalnız kendi şemasında DML, `app_migrator` ayrı, `sa` yok, MT-13 testi | Yeterli; M-15 (denetim yazımı, DELETE) netleşmeli. `app_migrator` sysadmin olmamalı, yalnız `db_ddladmin` + şema yetkileri; betikler (`deploy/database`) A3'te incelenecek |
| Yedek şifrelemesi | AES-256 sertifikalı yedek, TDE, kurum dışı kopya | Karar doğru; sertifika ve özel anahtarın yedeği sunucudan ve yedek hedefinden ayrı yerde, geri dönüş denemesiyle doğrulanmalı. Hedef K2-9'da açık |
| Ayrıcalıklı erişim izi | Yok | M-09 |

## 7. Hukukçu kararı gereken maddeler

Güvenlik uzmanı karar veremez. A1-04'teki H-01..H-11 geçerlidir (özellikle H-02 veli onayı, H-03 aydınlatma, H-04 saklama süreleri, H-06 kurum dışı yedek, H-11 personelin izlenmesi). Bu incelemede eklenenler:

| # | Madde | Teknik etki |
|---|---|---|
| H-12 | ADR-007 Seçenek 4 sonrası kalan veri (öğrenci kimliği + sınav anı şube + net) anonim mi, takma adlı mı; denetim kaydının ilgili veriden bağımsız süreyle saklanması (K2-3) | Ret: Seçenek 2'ye geçiş; ana kayıttan `SubjectStudentId`'nin de silinmesi gerekebilir |
| H-13 | Personel hesap sıfırlamalarında dört göz ve hesap sahibine bildirim (M-01), personel izlemesi kapsamında aydınlatma gerektirir mi | Bildirim metni ve denetim ekranı |
| H-14 | Yedeklerde anonimleştirilmiş verinin 30 gün kalması kabul edilebilir mi | Yedek döngüsü süresi |

## 8. Varsayımlar ve açık sorular

| # | Varsayım / soru |
|---|---|
| VS-1 | Kurumda en az iki yetkili (SY dışında KY ve bir yedek) vardır; yoksa M-01 dört göz yerine yalnız tespit önlemleriyle kalır. |
| VS-2 | SQL Server Audit, Linux konteynerinde Standard sürümde veri tabanı düzeyi denetim belirtimiyle kullanılabilir; platform mühendisi A3'te doğrulamalı. |
| VS-3 | `Encrypt=Strict` desteği ve ClosedXML geçişli bağımlılık lisansı çevrimiçi doğrulanmadı. |
| S-1 | M-01 için dört göz mü, yalnız tespit ve risk kabulü mü? (K2) |
| S-2 | K2-8 önerisine göre öğrenci parola sıfırlamayı KY mi, kendi öğrencileri için REH mi yapsın? Öneri: KY. |
