# Veri envanteri ve ilk güvenlik/KVKK analizi

A1-04 · 16.12.2026 · Durum: K1 incelemesi bekliyor

Girdiler: `docs/10-analiz/gereksinimler.md`, `kullanici-hikayeleri.md`, `istatistik-tanimlari.md` (Bölüm 14), `docs/00-yonetim/acik-sorular.md`, `docs/surec-tanimi.md` Bölüm 5.
Kod yok; bu belge gereksinim düzeyinde bir incelemedir. Hukuki uygunluk onayı değildir (Bölüm 5).

Önem: **Kritik** = kişisel verinin toplu sızması veya sonucun fark edilmeden değiştirilmesi doğrudan mümkün. **Yüksek** = K2'den (mimari) önce gereksinime girmeli, sonradan eklemek veri modelini veya altyapıyı değiştirir. **Orta** = ilgili modül tasarımında kapanmalı. **Düşük** = iyileştirme.
Kritik ve yüksek maddeler kapanmadan ilgili kapı geçilmemelidir.

## 1. Veri envanteri

Saklama süreleri **öneridir**; kesin süreler D-09 ile hukukçu ve veri sorumlusu tarafından belirlenir. "Yıl sonu" = öğrencinin son akademik yılının bitişi veya ayrılış tarihi.

| # | Veri | Kişisel veri mi | Amaç | Erişen rol | Saklama önerisi |
|---|---|---|---|---|---|
| E-01 | Personel: ad, soyad, kullanıcı adı, rol, ders/şube/rehberlik atamaları | Evet | Hesap, yetki, kayıt düzeyi kapsam | SY (hesap, rol), KY (atama), diğer personel O (yalnız ad) | Hesap pasifleşince denetim süresi kadar (E-10), sonra anonimleştirme |
| E-02 | Kimlik doğrulama: parola özeti, kilit sayacı, oturum/yenileme belirteci | Evet | Giriş güvenliği | Hiçbir rol okuyamaz; SY yalnız sıfırlar | Özet hesap süresince; oturum kaydı süresi dolunca silinir |
| E-03 | Geçici parola | Evet (gizli) | İlk giriş | SY bir kez görür/dağıtır | İlk girişte veya en geç 7 günde geçersiz; düz metin saklanmaz |
| E-04 | Öğrenci kimliği: öğrenci no, ad, soyad, tür (son sınıf/mezun), durum, kayıt ve ayrılış tarihi | Evet | Öğrenciyi tanımlama, optik eşleştirme | KY Y; ÖDS O; REH O (s); ÖĞT O (ş); ÖĞR O (k) | Yıl sonu + 2 yıl, sonra anonimleştirme (istatistikte anonim kimlik kalır) |
| E-05 | Öğrenim bilgisi: alan, şube geçmişi, rehber ataması | Evet | Kapsam, raporlama | E-04 ile aynı | E-04 ile aynı |
| E-06 | Hedef bölüm ve puan türü | Evet | Hedefe uzaklık | KY, REH (s) Y; ÖĞR O (k) | E-04 ile aynı |
| E-07 | Optik ham cevaplar, kitapçık türü, katılım (geç/girmedi) | Evet | Sonuç hesabı, yeniden hesaplama | ÖDS Y; KY O | Yıl sonu + 2 yıl; madde analizi için anonim biçimde tutulabilir |
| E-08 | Hesaplanan sonuç: D/Y/B, net, tahmini puan, sıra, konu/kazanım başarısı | Evet | Karne, izleme | Matris (gereksinimler Bölüm 2) | E-07 ile aynı |
| E-09 | Ders yazılı notu ve değişiklik gerekçesi | Evet | Ders takibi | ÖĞT Y (ş); KY, REH (s), ÖĞR (k) O | E-04 ile aynı (resmî kayıt e-Okul'dadır; bu kopya ikincildir) |
| E-10 | Denetim kaydı: kim, ne zaman, hangi kayıt, eski/yeni değer, görüntüleme, dışa aktarma | Evet (personel ve öğrenci) | Hesap verebilirlik, ihlal incelemesi | KY (veri olayları), SY ve KY (oturum/yetki olayları) | 2 yıl; ilgili veri anonimleşse de denetim kaydı süresini doldurur |
| E-11 | Uygulama ve güvenlik logu: zaman, olay türü, iç kimlik, IP adresi | IP kişisel veridir; başka kişisel veri yazılmaz | İşletim, saldırı tespiti | SY / işletim | Uygulama logu 90 gün; güvenlik olayları 1 yıl |
| E-12 | Yüklenen dosyalar: öğrenci listesi, optik dosya, anahtar Excel; içe aktarma önizlemesi | Evet (anahtar hariç) | Aktarım | Yükleyen rol | İşlem onaylanınca veya en geç 7 günde silinir |
| E-13 | Dışa aktarılan PDF/Excel | Evet | Rapor | Matris | Sunucuda saklanmaz; anlık üretilir |
| E-14 | Cevap anahtarı ve kazanım eşlemesi | Hayır; **gizli** ve yayınevi telifli | Puanlama | Yayın öncesi ÖDS (bkz. B-04); sonra matris | Deneme verisiyle birlikte |
| E-15 | Puan katsayıları, hedef bölüm taban puanları | Hayır | Tahmini puan | ÖDS Y; matris | Süresiz (yıl ve kaynakla) |
| E-16 | Veri tabanı yedekleri | Evet (E-01..E-15 tümü) | Geri dönüş (REQ-GNL-04) | Yalnız işletim (SY), şifreli | 30 gün döngü; imha edilen veri yedekten döngüyle düşer |

İşlenmeyecek veriler (MVP): T.C. kimlik no, doğum tarihi, adres, telefon, e-posta (öğrenci), veli bilgisi, fotoğraf, sağlık ve diğer özel nitelikli veriler. Bkz. Bölüm 4.

## 2. Tehdit listesi

| # | Tehdit | Aktör | İstismar senaryosu | Ana önlem | İlgili |
|---|---|---|---|---|---|
| T-01 | Başkasının sonucunu görme (IDOR) | ÖĞR, ÖĞT, REH | Karne isteğinde öğrenci kimliğini değiştirir | Kapsam filtresi sorguda; kimlik istemciden alınmaz, ÖĞR için oturumdan türetilir; her uç nokta için yetki testi | REQ-KIM-03/04, HK-KIM-03 |
| T-02 | Küçük grup çıkarımı | ÖĞR | Farklı gruplama veya farklı denemeler arası farkla tek kişinin sonucunu hesaplar | Gizleme kuralının genişletilmesi (B-07) | REQ-ANL-05 |
| T-03 | Yetkisiz sonuç/not değiştirme | ÖDS, ÖĞT (içeriden), ele geçirilmiş hesap | Tek kişinin gerekçe yazarak sonucu değiştirmesi; doğrudan DB güncellemesi | Denetim, düzeltme bildirimi, DB'de yazma hakkı yalnız uygulama hesabında (B-08, B-12) | REQ-SNV-13, V-02 |
| T-04 | Sınav öncesi cevap anahtarı sızması | KY, ÖDS, SY/DBA, yedek erişimi | Anahtar sınavdan günler önce yüklenir; DB, yedek veya yüklenen Excel üzerinden okunur | Erişimi daraltma, görüntülemeyi denetleme, geç yükleme seçeneği (B-04) | REQ-SNV-17 |
| T-05 | Toplu veri sızdırma | KY, ÖDS, ele geçirilmiş personel hesabı | Kurum raporunu Excel olarak indirir; geçici parola listesi veya yedek dosyası sızar | MFA, dışa aktarma denetimi ve sınırı, yedek şifreleme (B-01, B-05, B-09, B-10) | REQ-RPR-03, REQ-GNL-04 |
| T-06 | İçe aktarma dosyasıyla saldırı | KY, ÖDS (bilmeden zararlı dosya) | XLSX içinde XXE, zip bombası, makro; CSV'de formül; TXT'de aşırı büyük satır | Tür/boyut/satır sınırı, güvenli ayrıştırıcı, makrolu dosya reddi (B-11) | REQ-OGR-04, REQ-SNV-03/05 |
| T-07 | Hesap ele geçirme ve toplu kilitleme | Dış saldırgan, öğrenci | Kullanıcı adı öğrenci numarası olduğu için tahmin edilir; parola deneme veya sonuç günü herkesi kilitleme | Kademeli gecikme + IP sınırı, MFA personelde (B-01, B-02) | REQ-KIM-06, V-06 |
| T-08 | Log ve URL sızıntısı | İşletim personeli, üçüncü taraf | Başarısız girişte kullanıcı adı (öğrenci no) loga, öğrenci no URL'ye yazılır | B-13 | REQ-GNL-07, REQ-DEN-03 |
| T-09 | Ağda dinleme | Aynı ağdaki saldırgan | HTTP veya şifresiz SQL bağlantısı | TLS zorunlu (B-03) | — |
| T-10 | Yayın öncesi sonucun öğrenciye ulaşması | ÖĞR | Taslak sonucu API'den ister | Durum filtresi sorguda | REQ-SNV-12 |

## 3. Gereksinimlerdeki güvenlik boşlukları

| # | Önem | REQ | Boşluk | Öneri (gereksinime eklenecek) |
|---|---|---|---|---|
| B-01 | Yüksek | REQ-KIM-01 | Tüm öğrenci verisine erişen SY, KY, ÖDS için çok etkenli doğrulama yok. | SY, KY, ÖDS için TOTP tabanlı MFA zorunlu; REH/ÖĞT için ayarlanabilir. |
| B-02 | Orta | REQ-KIM-06, V-06 | Kullanıcı adı tahmin edilebilir; sabit kilitleme sonuç günü toplu kilitleme saldırısına açık. Parola özeti algoritması belirtilmemiş. | Hesap başına kademeli gecikme + IP başına hız sınırı; parola özetinde PBKDF2/Argon2id; sızmış parola listesi denetimi. |
| B-03 | Yüksek | REQ-GNL-* | HTTPS ve SQL Server bağlantı şifrelemesi gereksinimde yok. Sistemin internetten erişilip erişilmeyeceği belirsiz (öğrenci telefonda kullanıyor). | Tüm trafik TLS 1.2+, HSTS; SQL bağlantısı `Encrypt=True`, `TrustServerCertificate=False`, geçerli sertifika. İnternete açılma kararı açık soru. |
| B-04 | Yüksek | REQ-SNV-17, Bölüm 2 matrisi | KY'nin sınav öncesi anahtara erişimi iş gereği değil. Anahtar görüntüleme ve indirme denetim kapsamında değil (REQ-DEN-02 yalnız öğrenci verisi). Yayından sonra düzeltmeyle eklenen öğrenci (REQ-SNV-16) anahtarı görmüş olabilir. | Yayın öncesi yalnız ÖDS; anahtarın her görüntüleme/indirme/değişikliği denetime yazılır; yüklenen Excel saklanmaz; ÖĞR'ye anahtar ÖDS'nin açtığı tarihten sonra gösterilir; süreçte anahtarın sınav sonrası yüklenmesi önerilir. |
| B-05 | Yüksek | REQ-GNL-04 | Yedek şifrelemesi, anahtar yönetimi ve yedeğin nerede tutulduğu tanımlı değil. | SQL Server yedek şifrelemesi (sertifika/AES-256), sertifika ve özel anahtar ayrı ve kurum dışında saklanır; mümkünse TDE; geri dönüş testi üç ayda bir. Kurum dışı/bulut kopya varsa hukukçuya (H-06). |
| B-06 | Yüksek | REQ-OGR-07, REQ-DEN-06 | "Öğrenci silinmez" süresizdir; saklama süresi sonunda imha/anonimleştirme mekanizması ve ilgili kişi başvurusu (KVKK md. 11) gereksinimde yok. Veri modelini etkiler. | Süre dolunca kişisel alanları anonimleştiren, kurum istatistiğini koruyan zamanlanmış iş; imha tutanağı; başvuru için KY'ye öğrenci verisi dökümü. Süreler D-09 ile. |
| B-07 | Orta | REQ-ANL-05 | Fark kuralı yalnız kurum−şube için. Alan veya puan türüne göre sıralama (S-03), tür süzmesi (S-02), test/ders bazında farklı n ve ardışık denemeler arası farkla çıkarım mümkün. | Öğrenciye gösterilen her grup ikilisi için `|n1−n2|` 1..9 ise küçük olan gizlenir; süzme seçenekleri öğrenciye açılmaz; en yüksek/en düşük değer öğrenciye gösterilmez. |
| B-08 | Orta | REQ-SNV-13, V-02 | Yayınlanmış sonucu tek ÖDS değiştirir; ikinci göz yok. | Her düzeltme KY'ye bildirim/özet raporla görünür; toplu düzeltmede (ör. >N öğrenci) KY onayı seçeneği. |
| B-09 | Orta | REQ-KIM-05, REQ-KIM-08 | Toplu hesap açmada geçici parola listesi tek dosyada çıkar; dağıtım kanalı ve geçerlilik süresi yok. | Şube bazında tek seferlik çıktı, sunucuda saklanmaz, indirme denetime yazılır, parola 7 günde geçersiz. |
| B-10 | Orta | REQ-RPR-03 | Kurum raporu tüm öğrenci listesini dışa aktarır; sınır ve izlenebilirlik yok. | Dışa aktarma denetimi (var: REQ-DEN-02) + dosyada kullanıcı ve tarih ibaresi + `Cache-Control: no-store` + yalnız gerekli sütunlar; olağandışı sayıda dışa aktarmada KY'ye uyarı. |
| B-11 | Orta | REQ-OGR-04, REQ-SNV-03, REQ-SNV-05 | Dosya türü, boyut, satır sınırı ve güvenli ayrıştırma tanımlı değil. Okul sistemlerinden gelen listelerde T.C. kimlik no gibi fazladan sütunlar bulunabilir. | Yalnız .xlsx/.csv/.txt, makrolu biçim ret; boyut ve satır üst sınırı; XXE kapalı ayrıştırıcı; **izinli sütun listesi**, diğer sütunlar okunmaz, saklanmaz, önizlemede ve loglarda görünmez. |
| B-12 | Orta | REQ-DEN-04, CLAUDE.md mimari | "Uygulama üzerinden" değiştirilemez ifadesi DB düzeyini kapsamıyor. En az yetkili DB hesabı tanımlı değil. | Modül başına yalnız kendi şemasında DML hakkı olan DB kullanıcısı; migration ayrı hesapla; denetim tablosunda uygulama hesabına yalnız INSERT/SELECT; `sa` kullanılmaz; sırlar Docker secrets ile. |
| B-13 | Orta | REQ-GNL-07, REQ-DEN-03, V-06 | Kullanıcı adı = öğrenci numarası; başarısız giriş olayı uygulama loguna yazılırsa kişisel veri loga girer. URL'de öğrenci no kullanılması yasak değil. | Denetim kaydı (DB, yetkili erişim) ile uygulama logu ayrılır; uygulama loguna yalnız iç kimlik; URL'de yalnız tahmin edilemez iç kimlik (GUID). |
| B-14 | Orta | REQ-KIM-07 | Hareketsizlik süresi, oturum türü ve rol değişikliğinde oturumun yenilenmesi tanımlı değil. | Sunucu taraflı oturum veya kısa ömürlü belirteç + iptal listesi; personel 30 dk, öğrenci 15 dk önerisi; rol değişince ve pasifleştirmede oturum düşer; çerez `HttpOnly`, `Secure`, `SameSite`. |
| B-15 | Orta | V-01 | Rollerin birleşmesi SY'nin öğrenci verisi görmemesi ilkesini (V-02) delebilir. | SY rolü öğrenci verisi gören rollerle aynı hesapta birleştirilemez. |
| B-16 | Düşük | REQ-RPR-05 | Formül enjeksiyonu yalnız Excel için yazılmış. | CSV çıktısında da `= + - @` ve sekme/CR ile başlayan hücreler kaçışlanır. |
| B-17 | Düşük | REQ-SNV-13, REQ-SNV-15 | Serbest metin gerekçe alanlarına özel nitelikli veri (sağlık, aile durumu) yazılabilir. | Alan uzunluğu sınırı ve ekranda "kişisel bilgi yazmayın" uyarısı. |
| B-18 | Düşük | Bölüm 2 matrisi | Personelin yayınlanmamış sonucu görüp görmeyeceği belirtilmemiş. | ÖĞT ve REH yayından önce sonuç görmesin (açık soru S-G3). |

## 4. D-01 ve D-10 için öneriler

**D-10 (T.C. kimlik no, doğum tarihi, iletişim):** MVP'de **işlenmesin**. Eşleştirme anahtarı kurum içi öğrenci numarasıdır (V-07); TCKN'yi gerektiren bir MVP işlevi yok. İçe aktarmada izinli sütun listesi uygulanır (B-11). İleride gerekirse (ör. e-Okul entegrasyonu): ayrı tablo, sütun şifreleme (Always Encrypted), yalnız KY, maskelenmiş gösterim; içe aktarma anahtarı, URL, log ve dışa aktarmada asla kullanılmaz. Doğum tarihi yalnız veli onayı gerekliliği (H-02) için gerekebilir; o durumda tam tarih yerine "18 yaş altı" işareti tercih edilir. İletişim bilgisi bildirim modülüne kadar gerekmez.

**D-01 (örgün okulda mezun kaydı):** Güvenlik açısından öneri, hukuki karar beklenirken:
1. Veri modeline şimdiden **veri sorumlusu/kurum birimi** boyutu eklensin (öğrenci, deneme, rapor bu boyuta bağlı). Mezunlar ayrı bir kurs çatısında işlenmek zorunda kalırsa ayrım sorgu filtresiyle yapılır; sonradan eklemek pahalıdır.
2. Ayrı veri sorumlusu çıkarsa, mezun ve son sınıfın birlikte sıralanması (S-02) iki sorumlu arasında veri paylaşımı olur; S-02 kararı D-01'e bağlanmalı.
3. Okulun eski öğrencisi olan mezunun önceki öğrenim kaydı bu sisteme otomatik bağlanmasın (amaç sınırlaması); mezun yeni kayıt olarak alınsın.
4. D-01 kapanana kadar canlıya gerçek mezun verisi alınmasın.

## 5. Hukukçu kararı gereken maddeler

Bu maddeler için güvenlik uzmanı karar veremez; yalnız teknik etkisi belirtilmiştir.

| # | Madde | Teknik etki | İlgili |
|---|---|---|---|
| H-01 | İşlemenin hukuki sebebi (sözleşme, kanuni yükümlülük, meşru menfaat, açık rıza) her veri grubu için; özellikle sıralama, tahmini puan ve hedef bölüm | Rıza gerekirse rıza kaydı ve geri alma akışı gerekir | E-04..E-09 |
| H-02 | 18 yaş altı öğrenci için veli onayı/bilgilendirmesi gerekli mi; kim, nasıl alır | Yaş bilgisi ve onay kaydı gerekebilir (D-10 ile bağlantılı) | D-09 |
| H-03 | Aydınlatma metni içeriği, sunulma zamanı ve yeri (ilk giriş ekranı önerilir) | İlk girişte gösterim ve okundu kaydı | REQ-KIM-08 |
| H-04 | Saklama ve imha süreleri, imha yöntemi (silme/anonimleştirme), imha politikası | B-06 zamanlanmış işin parametreleri | D-09, REQ-DEN-06 |
| H-05 | Örgün okulun mezun öğrenci verisini işleyip işleyemeyeceği; ayrı veri sorumlusu gerekip gerekmediği | Bölüm 4, D-01 önerileri | D-01 |
| H-06 | Kurum dışı yedek, bulut veya yurt dışı hizmet kullanılırsa aktarım koşulları | Yedek yeri ve şifreleme | B-05 |
| H-07 | VERBİS kaydı ve veri sorumlusu temsilcisi | Yok (idari) | — |
| H-08 | İlgili kişi başvurularının (erişim, düzeltme, silme) usulü ve süresi; ayrılan öğrencinin kendi verisine erişimi (S-05 hesabı hemen kapatır) | Döküm çıktısı ve başvuru kaydı | B-06, S-05 |
| H-09 | Veri ihlali bildirim süreci (Kurul ve ilgili kişi) | Tespit için güvenlik logu ve denetim kaydı saklama süresi | E-10, E-11 |
| H-10 | Yayınevi cevap anahtarı ve hedef bölüm verisinin (D-11) kullanım koşulları | Erişim ve saklama kısıtı | E-14, E-15 |
| H-11 | Personelin denetim kaydıyla izlenmesi için personele aydınlatma | Yok (idari) | REQ-DEN-02 |

## 6. Açık sorular

| # | Soru | Öneri |
|---|---|---|
| S-G1 | Sistem internetten erişilecek mi, yalnız kurum ağından mı? | Öğrenci telefonda kullanacağı için internet varsayılır; TLS, MFA, hız sınırı buna göre zorunlu. |
| S-G2 | KY'nin sınav öncesi anahtar erişimi gerçekten gerekli mi? | Hayır (B-04). |
| S-G3 | ÖĞT ve REH yayından önce sonuç görsün mü? | Hayır (B-18). |
| S-G4 | Yedekler nerede tutulacak; kurum dışı kopya var mı? | Şifreli, kurum dışında ikinci kopya (H-06). |
| S-G5 | Personel MFA için telefon uygulaması kullanılabilir mi? | TOTP uygulaması; yedek kodlar SY'den. |
