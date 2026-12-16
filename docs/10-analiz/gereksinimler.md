# MVP gereksinimleri

A1-01, A1-05 · 16.12.2026 · Durum: K1 (K1-1..K1-10) ve K2 (K2-1..K2-8, K2-10) kararları işlendi; D maddeleri açık

Kaynaklar: `docs/surec-tanimi.md` (Bölüm 1 ve 5), `docs/00-yonetim/acik-sorular.md` (onaylı yanıtlar ve K1 kararları), `docs/50-guvenlik/veri-envanteri-ve-ilk-analiz.md` (B-01..B-06).
Hikâye ve kabul ölçütleri: `kullanici-hikayeleri.md`. Terimler: `sozluk.md`. Formüller: `istatistik-tanimlari.md`.

İşaretler: **[D-nn]** doğrulanacak madde (Bölüm 5). **[V-nn]** analist varsayımı, K1'de onaylanmalı (Bölüm 6).

## 1. Roller

| Kısaltma | Rol | Sorumluluk |
|---|---|---|
| SY | Sistem yöneticisi | Personel hesapları ve rolleri, teknik ayarlar |
| KY | Kurum yöneticisi | Akademik yapı, atamalar, öğrenci kayıtları ve hesapları, iki kişi onayı, kurum raporları |
| ÖDS | Ölçme-değerlendirme sorumlusu | Deneme, cevap anahtarı, aktarım, yayın, düzeltme, katsayılar |
| REH | Rehber öğretmen | Sorumlu olduğu öğrencilerin takibi ve hedefleri |
| ÖĞT | Öğretmen | Atandığı ders ve şubelerin sonuçları, yazılı notları |
| ÖĞR | Öğrenci | Kendi yayınlanmış sonuçları |

Veli erişimi MVP dışıdır. Bir kullanıcı birden fazla role sahip olabilir [V-01].

## 2. Rol-yetki matrisi

Y: oluşturur ve değiştirir (okuma dahil). O: yalnızca okur. -: erişim yok.
Kapsam: (ş) atandığı ders ve şube, (s) sorumlu olduğu öğrenci, (k) kendisi ve yayınlanmış veri.
Süreç tanımında belirtilmeyen hücreler öneridir [V-02].

| İşlem | SY | KY | ÖDS | REH | ÖĞT | ÖĞR |
|---|---|---|---|---|---|---|
| Personel hesabı, rol, parola sıfırlama (K2-8; onay: REQ-KIM-11) | Y | Onaylar | - | - | - | - |
| Öğrenci hesabı açma, parola sıfırlama, pasifleştirme (K2-8) | - | Y | - | - | - | - |
| Denetim: oturum ve yetki olayları | O | O | - | - | - | - |
| Denetim: veri görüntüleme ve değişiklik | - | O | - | - | - | - |
| İkinci etken sıfırlama ve yedek kod verme (onay: REQ-KIM-11) | Y | Onaylar | - | - | - | - |
| Saklama süresi ayarı ve imha tutanağı [V-12] | - | Y | - | - | - | - |
| İlgili kişi başvurusu için öğrenci veri dökümü | - | Y | - | - | - | - |
| Akademik yıl, alan, şube, ders, atamalar | - | Y | O | O | O (ş) | - |
| Konu ve kazanım ağacı | - | O | Y | O | O | - |
| Öğrenci kaydı ve içe aktarma | - | Y | - | - | - | - |
| Öğrenci bilgisi görüntüleme | - | Y | O | O (s) | O (ş) | O (k) |
| Hedef bölüm | - | Y | - | Y (s) | - | O (k) |
| Deneme tanımı | - | O | Y | O (yayından sonra) | O (yayından sonra) | O (k) |
| Cevap anahtarı, yayından önce | - | - | Y | - | - | - |
| Cevap anahtarı, yayından sonra | - | O | Y | O | O | O (k, ÖDS'nin açtığı tarihten sonra) |
| Optik aktarım, kontrol, yayınlama, düzeltme | - | O | Y | - | - | - |
| Deneme sonucu görüntüleme | - | O | O | O (s) | O (ş) | O (k) |
| Ders yazılı notu | - | O | - | O (s) | Y (ş) | O (k) |
| Puan katsayıları ve hedef verisi | - | O | Y | O | - | - |
| Madde, çeldirici analizi, KR-20 | - | O | O | - | O (ş) | - |
| Öğrenci karnesi | - | O | O | O (s) | O (ş) | O (k) |
| Şube raporu ve dışa aktarma | - | O | O | O (s) | O (ş) | - |
| Kurum raporu ve dışa aktarma | - | O | O | - | - | - |

ÖĞT, deneme sonucunda ve karnede yalnızca atandığı derse eşlenen soruların sonuçlarını görür [V-03].
ÖĞT ve REH, deneme sonucunu, karneyi, madde analizini ve şube raporunu yalnızca yayından sonra görür (K1-7).

## 3. İş süreçleri

1. **Yıl hazırlığı:** KY akademik yıl, şube ve atamaları tanımlar; öğrencileri içe aktarır. ÖDS kazanım ağacını, sınav yapısını ve katsayıları günceller.
2. **Deneme:** ÖDS denemeyi tanımlar, yayınevinden gelen anahtarı ve kazanım eşlemesini yükler (öneri: sınavdan sonra), sınavdan sonra optik dosyayı aktarır.
3. **Sonuç:** Yüklendi → (kontrol listesi temizlenir) → Kontrol edildi → Yayınlandı → Düzeltildi. Düzeltme gerekçeyle yapılır, sonraki düzeltmeler de aynı durumda kalır.
4. **Yazılı notu:** ÖĞT taslak olarak girer, yayınlar. Yayından sonraki değişiklik gerekçelidir.
5. **İzleme:** ÖĞR karnesine bakar; REH ve ÖĞT kapsamındaki gelişimi izler; KY kurum raporunu alır.

### İstisnalar

| Durum | MVP davranışı | İlgili |
|---|---|---|
| Sınava geç katılım | Katılım "geç" olarak işaretlenir; sonuç hesaplanır, ortalama ve sıralamaya girer, karnede "geç katıldı" notu görünür | REQ-SNV-11, K1-2 |
| Optik dosyada kayıtsız kişi | Satır gerekçeyle hariç tutulur | REQ-SNV-06 |
| Sınava girmeme | Sonuç üretilmez; ortalama ve sıralamaya girmez | REQ-SNV-10 |
| Yanlış veya boş kitapçık kodlama | ÖDS gerekçeyle düzeltir, sonuç yeniden hesaplanır | REQ-SNV-08 |
| İptal soru, anahtar düzeltmesi | Etkilenen tüm sonuçlar yeniden hesaplanır; iptal soru hesaptan çıkar, tahmini puanda net ölçeklenir [D-03] | REQ-SNV-14, REQ-ANL-03 |
| İtiraz | Sistem dışında alınır; ÖDS sonucu düzeltirken gerekçeye yazar [V-04] | REQ-SNV-13 |
| Geç gelen optik form | Düzeltme akışıyla eklenir | REQ-SNV-16 |
| Alan veya şube değişikliği | Geçerlilik tarihiyle tutulur; geçmiş sonuç sınav tarihindeki alan ve şubede kalır | REQ-OGR-06 |
| Yıl içinde kayıt | Kayıt öncesi denemeler "girmedi" sayılmaz | REQ-OGR-07 |
| Yıl içinde ayrılma | Kayıt silinmez, hesap hemen kapanır; geçmiş kurum istatistiklerinde kalır; saklama süresi sonunda anonimleştirilir [D-09] | REQ-OGR-07, REQ-DEN-08 |
| Mezun öğrenci | Ayrı öğrenci türü; yazılı notu yoktur [V-05] [D-01] | REQ-OGR-02 |

## 4. Gereksinimler

### Kimlik ve Yetki (KIM)

| ID | Gereksinim |
|---|---|
| REQ-KIM-01 | Kullanıcı, kullanıcı adı ve parolayla giriş yapar. Kurum hesabıyla tek oturum MVP'de yoktur. |
| REQ-KIM-02 | Altı rol ve rollere bağlı izinler tanımlıdır (Bölüm 2). |
| REQ-KIM-03 | Her işlem sunucuda yetki kontrolünden geçer; izin verilmeyen her şey reddedilir. |
| REQ-KIM-04 | ÖĞT, REH ve ÖĞR erişimi kayıt düzeyinde kapsamla sınırlıdır. |
| REQ-KIM-05 | SY yalnız personel hesaplarını açar, rol atar, pasifleştirir. Öğrenci hesaplarını KY açar ve pasifleştirir; içe aktarılan öğrenciler için toplu hesap açabilir (K2-8) [V-06]. Hesap silinmez. |
| REQ-KIM-06 | Parola kuralı uygulanır. Hatalı girişte hesap başına kademeli gecikme ve IP başına hız sınırı uygulanır; sabit süreli hesap kilidi yoktur. Değerler ayarlanabilir (B-02). |
| REQ-KIM-07 | Oturum kapatılabilir, hareketsizlikte sona erer; pasifleştirilen hesabın oturumu geçersiz olur. |
| REQ-KIM-08 | Geçici parola ilk girişte değiştirilir. Personel parolasını SY, öğrenci parolasını KY sıfırlar (K2-8) [V-06]. |
| REQ-KIM-09 | Personel girişinde TOTP ile ikinci etken istenir. SY, KY, ÖDS, REH, ÖĞT için zorunludur ve kapatılamaz (K2-1). Yedek kodları ve sıfırlamayı SY verir (B-01, K1-7); REQ-KIM-11 kapsamındaki hesaplarda KY onayı gerekir. |
| REQ-KIM-10 | Parolalar yalnızca PBKDF2 veya Argon2id özetiyle saklanır; sızmış parola listesinde bulunan parola kabul edilmez (B-02). |
| REQ-KIM-11 | Öğrenci verisi gören personel rolünün (KY, ÖDS, REH, ÖĞT) atanması ve bu rolü taşıyan hesabın parola veya ikinci etken sıfırlaması (yedek kod verme dahil) iki kişi onayı ister: SY ister, KY onaylar. Onaylanmadan hiçbir değişiklik uygulanmaz, geçici parola veya kod üretilmez. KY kendisiyle ilgili isteği onaylayamaz. İstek, onay ve ret denetime yazılır (K2-10, M-01). |

### Denetim (DEN)

| ID | Gereksinim |
|---|---|
| REQ-DEN-01 | Veri değişiklikleri kim, ne zaman, hangi kayıt, eski ve yeni değerle kaydedilir. |
| REQ-DEN-02 | Öğrenci kişisel verisinin ve sonucunun görüntülenmesi ve dışa aktarılması kaydedilir. |
| REQ-DEN-03 | Giriş, başarısız giriş, rol değişikliği ve reddedilen erişim kaydedilir. |
| REQ-DEN-04 | Denetim kaydı uygulama üzerinden değiştirilemez ve silinemez. |
| REQ-DEN-05 | Yetkili rol kayıtları kullanıcı, tarih, işlem ve öğrenciye göre süzer. |
| REQ-DEN-06 | Saklama süresi ayarlanabilir [D-09]. |
| REQ-DEN-07 | Cevap anahtarının her görüntülenmesi, indirilmesi ve değiştirilmesi kaydedilir (B-04). |
| REQ-DEN-08 | Zamanlanmış iş, saklama süresi dolan öğrencinin kişisel alanlarını anonimleştirir, kurum istatistiğini korur ve imha tutanağı oluşturur. Süre tanımlanmamışsa iş veri değiştirmez (B-06) [D-09]. Denetim kaydındaki kişisel değerler ayrı tutulur ve anonimleştirmede silinir (K2-3, ADR-007); hukukçu onayı bekliyor [D-09]. |
| REQ-DEN-09 | KY, ilgili kişi başvurusu için bir öğrenciye ait verilerin dökümünü alır (B-06) [D-12]. |

### Akademik Yapı (AKD)

| ID | Gereksinim |
|---|---|
| REQ-AKD-01 | Akademik yıl ve dönem tanımlanır; bir yıl etkindir, geçmiş yıllar korunur. |
| REQ-AKD-02 | Alanlar (sayısal, eşit ağırlık, sözel, dil) veri olarak tanımlıdır. |
| REQ-AKD-03 | Şubeler akademik yıla bağlıdır. |
| REQ-AKD-04 | Dersler tanımlanır ve deneme testlerindeki sorularla eşlenebilir. |
| REQ-AKD-05 | Ders bazında konu ve kazanım ağacı tutulur; geçmiş denemelerin eşlemesi değişikliklerden etkilenmez [D-07]. |
| REQ-AKD-06 | Öğretmen ders ve şubeye tarih aralığıyla atanır. |
| REQ-AKD-07 | Rehber öğretmen öğrencilere tarih aralığıyla atanır (tekil veya şube bazında toplu). |

### Öğrenci (OGR)

| ID | Gereksinim |
|---|---|
| REQ-OGR-01 | Öğrenci kaydı en az kurum içi öğrenci numarası, ad, soyad, tür, alan, şube ve durum içerir; ek alanlar amaç gösterilmeden eklenmez. İlk sürümde T.C. kimlik no, doğum tarihi ve iletişim bilgisi işlenmez; içe aktarılan dosyadaki bu sütunlar okunmaz ve saklanmaz (K1-6) [D-09] [D-10]. |
| REQ-OGR-02 | Öğrenci türü "son sınıf" veya "mezun" olur [D-01]. |
| REQ-OGR-03 | Öğrenciye bir veya daha çok hedef bölüm ve puan türü atanır. Hedefin puan türü öğrencinin alanından farklı olabilir; bu türde puan ve sıra üretilmez (K2-5). |
| REQ-OGR-04 | Excel/CSV içe aktarma, kaydetmeden önce önizleme ve satır bazında hata raporu verir. |
| REQ-OGR-05 | Aynı dosyanın yeniden yüklenmesi çift kayıt oluşturmaz; eşleştirme anahtarı öğrenci numarasıdır [V-07]. Yeniden içe aktarma kayıtlı öğrencinin bilgisini güncellemez; farklı satır "Farklı" olarak gösterilir (K1-9). |
| REQ-OGR-06 | Alan ve şube değişikliği geçerlilik tarihiyle, geçmiş korunarak yapılır. |
| REQ-OGR-07 | Kayıt ve ayrılış tarihi tutulur; öğrenci silinmez, durumu değişir. Ayrılış girildiğinde hesap hemen kapanır (K1-3). Saklama süresi sonunda REQ-DEN-08 uygulanır. |
| REQ-OGR-08 | Arama ve sıralama Türkçe karakterlerde (İ/ı) doğru çalışır. |
| REQ-OGR-09 | Öğrenci, deneme ve raporlar bir kurum birimine (veri sorumlusu) bağlıdır. MVP'de tek birim tanımlıdır (K1-1) [D-01]. |
| REQ-OGR-10 | D-01 teyit edilene kadar canlı ortama gerçek mezun verisi alınmaz: "mezun" türünde kayıt ve içe aktarma ayarla kapatılır, canlıda varsayılan kapalıdır (K1-1) [V-11] [D-01]. |

### Sınav ve Not (SNV)

| ID | Gereksinim |
|---|---|
| REQ-SNV-01 | TYT, AYT, YDT yapısı (test, soru sayısı, net kuralı) veridir; her deneme kendi yapısıyla saklanır [D-02] [D-04] [D-05]. |
| REQ-SNV-02 | Deneme; ad, tür, tarih, yayınevi, testler ve kitapçık türleriyle tanımlanır. |
| REQ-SNV-03 | Cevap anahtarı ve kazanım eşlemesi Excel ile yüklenir, hatalar satır bazında gösterilir. |
| REQ-SNV-04 | Kitapçık türleri soru sırasına göre eşlenir. |
| REQ-SNV-05 | Optik çıktı, ayarlanabilir biçim tanımıyla sabit genişlikli TXT ve CSV'den aktarılır. |
| REQ-SNV-06 | Eşleşmeyen öğrenci, eksik kitapçık türü ve mükerrer kayıt listelenir; çözülmeden yayınlanamaz. Sistemde kaydı olmayan kişinin satırı gerekçeyle hariç tutularak çözülür (K1-9). |
| REQ-SNV-07 | Yeniden yükleme çift sonuç oluşturmaz. |
| REQ-SNV-08 | ÖDS öğrenci eşleşmesini ve kitapçık türünü gerekçeyle düzeltir; sonuç yeniden hesaplanır. |
| REQ-SNV-09 | Test ve ders bazında doğru, yanlış, boş, net hesaplanır; çift işaretleme yanlış sayılır (K1-4) [D-02]. |
| REQ-SNV-10 | Sınava girmeyen öğrenci sıfır net sayılmaz. |
| REQ-SNV-11 | Geç katılım işaretlenebilir; geç katılan ortalama ve sıralamaya girer, karnede "geç katıldı" notu görünür (K1-2). |
| REQ-SNV-12 | Sonuç akışı: yüklendi, kontrol edildi, yayınlandı, düzeltildi. ÖĞR, ÖĞT ve REH yayından önce hiçbir sonucu görmez (K1-7). Yayınlanan sonuç geri çekilmez, yalnızca düzeltilir (K1-3). |
| REQ-SNV-13 | Yayınlanan sonucun her değişikliği gerekçe, kullanıcı ve eski/yeni değerle saklanır; eşzamanlı düzenleme sessizce üzerine yazmaz. |
| REQ-SNV-14 | Soru iptali veya anahtar düzeltmesinde etkilenen sonuçlar ve istatistikler yeniden hesaplanır. İptal soru hesaptan çıkar (K1-4) [D-03]. |
| REQ-SNV-15 | Ders yazılı notu basit giriş olarak tutulur; dönem ortalaması veya geçme hesabı yapılmaz [D-08]. |
| REQ-SNV-16 | Yayından sonra eksik öğrenci sonucu düzeltme akışıyla eklenebilir. Öğrencinin anahtarı görmüş olma riski kabul edilir; sonradan eklenen kayıt karnede işaretlenir (K2-4). |
| REQ-SNV-17 | Yayından önce cevap anahtarına yalnızca ÖDS erişir; KY erişmez (B-04, K1-7). ÖĞR anahtara ÖDS'nin açtığı tarihten sonra erişebilir [V-13]; ilk sürümde yalnız anahtarı gösteren ayrı öğrenci ekranı yoktur (K2-2). Yüklenen anahtar dosyası saklanmaz. |
| REQ-SNV-18 | Denemeye beklenen öğrenciler: TYT için sınav tarihinde kayıtlı herkes; AYT ve YDT için sınav tarihinde kayıtlı ve alanı denemenin kapsamında olanlar. "Girmedi" bu listeye göre belirlenir (K1-9). |

### Analitik (ANL)

| ID | Gereksinim |
|---|---|
| REQ-ANL-01 | Ders ve test bazında doğru, yanlış, boş, net gösterilir. |
| REQ-ANL-02 | Net gelişimi aynı sınav türündeki denemeler arasında zaman sırasıyla gösterilir. |
| REQ-ANL-03 | Tahmini puan, ÖDS'nin yıl ve kaynak belirterek girdiği katsayılarla hesaplanır ve her yerde "tahmini" ibaresiyle gösterilir [D-06]. Puan yalnız TYT ve öğrencinin alanının puan türünde verilir; farklı türdeki hedef için uzaklık hesaplanmaz, nedeni gösterilir (K2-5). İptal soru varsa net, `istatistik-tanimlari.md` Bölüm 8'e göre ölçeklenir (K1-4). Katsayı seti yoksa "katsayı tanımlı değil" gösterilir. |
| REQ-ANL-04 | Şube ve kurum ortalaması ve sıralaması verilir; öğrenciye başkasının adı ve sonucu gösterilmez. Mezun ve son sınıf birlikte sıralanır, türe göre süzülebilir [V-09]. TYT sıralaması genel, AYT sıralaması puan türüne göredir (K1-2). Öğrenci yalnız TYT ve alanının puan türünde sıra alır (K2-5); dil alanı öğrencisi AYT'ye girse de AYT'de sıralanmaz (K2-6); türe göre süzme sırayı yeniden numaralamaz (K2-7). |
| REQ-ANL-05 | Grup 10 kişiden küçükse öğrenciye grup istatistiği ve grup içi sırası gösterilmez; eşik ayarlanabilir. Kurum ile şube katılımcı farkı 1 ile eşik−1 arasındaysa şube istatistiği de gizlenir (K1-4). |
| REQ-ANL-06 | Hedefe uzaklık, ÖDS'nin yıl ve kaynakla girdiği hedef bölüm verisine göre gösterilir [V-08] [D-11]. |
| REQ-ANL-07 | Konu ve kazanım başarısı gösterilir. |
| REQ-ANL-08 | Madde güçlüğü ve ayırt ediciliği hesaplanır. |
| REQ-ANL-09 | Çeldirici analizi verilir. |
| REQ-ANL-10 | Güvenirlik (KR-20) hesaplanır. |
| REQ-ANL-11 | İstatistikler yayın ve düzeltmede güncellenir; sıfırdan yeniden hesaplanabilir. |

### Raporlama (RPR)

| ID | Gereksinim |
|---|---|
| REQ-RPR-01 | Öğrenci deneme karnesi telefonda okunur ve yazdırılır: netler, gelişim, konu/kazanım, tahmini puan, sıralama, hedefe uzaklık. |
| REQ-RPR-02 | Şube raporu ve kurum raporu üretilir. |
| REQ-RPR-03 | Karne ve raporlar PDF ve Excel olarak dışa aktarılır. |
| REQ-RPR-04 | Kayıt düzeyi yetki ve küçük grup gizleme ekrandaki gibi dışa aktarmada da uygulanır. |
| REQ-RPR-05 | Excel dosyasında hücre içeriği formül olarak çalışmaz. |

### Genel (GNL)

| ID | Gereksinim |
|---|---|
| REQ-GNL-01 | Yeni modül, mevcut modüllerin içi ve uygulama kabuğu değiştirilmeden eklenir; modül açılıp kapatılabilir. Birinci öncelikli kalite ölçütüdür. |
| REQ-GNL-02 | Arayüz Türkçedir; metinler kaynak dosyasındadır. |
| REQ-GNL-03 | 1.000 öğrenci, 80 personel, 500 eşzamanlı kullanıcıda liste ekranları p95 < 500 ms, istatistik ve karne ekranları p95 < 2 sn. |
| REQ-GNL-04 | Günlük yedek; en fazla 24 saat veri kaybı, 4 saat içinde geri dönüş. Geri dönüş üç ayda bir sınanır (B-05). |
| REQ-GNL-05 | WCAG 2.1 AA hedeflenir; öğrenci ekranları telefonda kullanılır. |
| REQ-GNL-06 | Geliştirme ve testte yalnızca sentetik veri kullanılır. |
| REQ-GNL-07 | Kişisel veri log, hata mesajı ve URL'ye yazılmaz. |
| REQ-GNL-08 | Tüm istemci trafiği TLS 1.2 veya üstüdür ve HSTS uygulanır. SQL Server bağlantısı `Encrypt=True`, `TrustServerCertificate=False` ve geçerli sertifika kullanır (B-03). |
| REQ-GNL-09 | Yedekler şifrelenir (sertifika, AES-256); sertifika ve özel anahtar yedekten ayrı ve kurum dışında saklanır; yedeğin bir kopyası kurum dışında tutulur. Sürüm ve lisans elveriyorsa TDE açılır (B-05, K1-8). |
| REQ-GNL-10 | Sistem internetten erişilebilir; REQ-KIM-06, REQ-KIM-09 ve REQ-GNL-08 bu koşula göre zorunludur (K1-7). |

### Sonraki sürüm (MVP dışı)

- Öğrencinin soru bazında kendi cevaplarını görmesi (K1-10).

## 5. Doğrulanacak mevzuat ve ÖSYM maddeleri

Hiçbiri doğrulanmadı. "Gerekli olduğu an" sütunu, maddenin en geç ne zaman kapanması gerektiğini gösterir.

| No | Madde | Kimden | Gerekli olduğu an | Etki |
|---|---|---|---|---|
| D-01 | Örgün okul (onaylı yanıt 1) mezun öğrenci (yanıt 2) kaydedebilir mi; mezunlar ayrı bir kurum (kurs) çatısı mı gerektirir? Açık; teyide kadar REQ-OGR-10 (K1-1). Ayrı veri sorumlusu çıkarsa birlikte sıralama (K1-2) yeniden değerlendirilmeli | Kurum, hukukçu (MEB mevzuatı) | Gerçek mezun verisi alınmadan önce | OGR, AKD, ANL |
| D-02 | TYT, AYT, YDT test ve soru sayıları, seçmeli/alternatif soru blokları (ör. din kültürü yerine ek felsefe), YDT dilleri, net kuralı | ÖSYM kılavuzu | K2 | SNV veri modeli |
| D-03 | İptal edilen sorunun puanlamaya etkisi; kurum denemesinde hangi kural uygulanacak | ÖSYM kılavuzu, ÖDS | Sınav modülü | SNV, ANL |
| D-04 | AYT'de alana göre yanıtlanan testler ve puan türüne giren testler | ÖSYM kılavuzu | K2 | SNV, ANL |
| D-05 | Test bölümlerinin derslere dağılımı (ör. Sosyal Bilimler içinde tarih, coğrafya) | ÖSYM kılavuzu, ÖDS | K2 | SNV, ANL |
| D-06 | Puan katsayıları, OBP katkısı ve önceki yıl yerleşen adaylarda kesinti, baraj kuralları | ÖSYM kılavuzu | Analitik modülü | ANL |
| D-07 | Kazanım ağacının dayanacağı öğretim programı ve sürümü | MEB, ÖDS | Akademik modül | AKD |
| D-08 | Yazılı notu ölçeği, sınav sayısı, e-Okul ile ilişki | MEB yönetmeliği, kurum | Sınav modülü | SNV |
| D-09 | Saklama ve imha süreleri, aydınlatma ve açık rıza, 18 yaş altı için veli onayı | Hukukçu, veri sorumlusu (KVKK) | Canlıya çıkıştan önce; süreler K2 | DEN, OGR |
| D-10 | T.C. kimlik numarası, doğum tarihi, iletişim bilgisi işlenmeli mi? İlk sürüm kararı: işlenmez (K1-6). Sonraki sürümler ve yaş bilgisi gereği açık | Hukukçu, kurum | K2 | OGR, SNV eşleştirme |
| D-11 | Hedef bölüm taban puanı ve başarı sırası verisinin kaynağı ve kullanım koşulu | ÖSYM/YÖK yayınları | Analitik modülü | ANL |
| D-12 | İlgili kişi başvurusunun (KVKK md. 11) usulü, süresi ve döküm içeriği; kurum dışı yedeğin aktarım koşulları | Hukukçu, veri sorumlusu (KVKK) | Canlıya çıkıştan önce | DEN, GNL |

Hukukçuya iletilecek H-01..H-11 maddeleri güvenlik analizinde açıktır.

## 6. Varsayımlar (onay bekliyor)

| No | Varsayım |
|---|---|
| V-01 | Bir kullanıcı birden fazla role sahip olabilir; yetkiler birleşir. |
| V-02 | Matristeki dağılım geçerlidir. Özellikle: SY öğrenci verisi ve sonucu görmez (öğrenci hesapları KY'dedir, K2-8; dolaylı erişim REQ-KIM-11 ile sınırlanır, K2-10); yayınlama ve düzeltmeyi ÖDS yapar, ikinci onaylayan yoktur. |
| V-03 | Öğretmen yalnızca kendi dersine eşlenen sonuçları görür; toplam net ve sıralamayı görmez. |
| V-04 | Uygulama içi itiraz ekranı MVP'de yoktur. |
| V-05 | Mezun öğrenci bir şubeye bağlıdır. |
| V-06 | Öğrenci kullanıcı adı öğrenci numarasından türetilir; e-posta zorunlu değildir; geçici parolayı KY dağıtır (K2-8). |
| V-07 | Öğrenci numarası kurum içinde benzersizdir, yeniden kullanılmaz ve optik formda kodlanır. |
| V-08 | Hedefe uzaklık, tahmini puan ile hedef bölümün girilen taban puanı arasındaki farktır (formül istatistik tanımında). |
| V-09 | Türe göre süzme yalnızca personel ekranlarındadır; öğrenciye süzme seçeneği açılmaz. |
| V-10 | K2-1 ile karara bağlandı: TOTP REH ve ÖĞT dahil tüm personel için zorunludur, kapatılamaz. |
| V-11 | Mezun kaydı yasağı (K1-1) bir sistem ayarıyla uygulanır; sentetik veri ortamlarında açılabilir. |
| V-12 | Saklama süresi ayarını ve imha tutanağını KY yönetir. |
| V-13 | Anahtarın öğrenciye açılış tarihi yayından önce olamaz; tarih girilmemişse öğrenci anahtarı görmez. |

## 7. Karara bağlanan sorular (K1, 16.12.2026)

| No | Soru | Karar | Karar no |
|---|---|---|---|
| S-01 | Geç katılan öğrenci sıralama ve ortalamaya girsin mi? | Girer, karnede "geç katıldı" notu olur | K1-2 |
| S-02 | Mezun ve son sınıf aynı kurum sıralamasında mı? | Birlikte sıralama, türe göre süzme | K1-2 |
| S-03 | Sıralama ve ortalama alan bazında ayrılsın mı? | TYT genel; AYT puan türüne göre | K1-2 |
| S-04 | Yayınlanan sonuç geri çekilebilmeli mi? | Hayır, yalnızca düzeltme | K1-3 |
| S-05 | Ayrılan öğrencinin hesabı hemen mi kapansın? | Hemen | K1-3 |
| S-G1 | İnternetten erişim olacak mı? | Evet | K1-7 |
| S-G2 | KY sınav öncesi anahtarı görsün mü? | Hayır | K1-7 |
| S-G3 | ÖĞT ve REH yayından önce sonuç görsün mü? | Hayır | K1-7 |
| S-G4 | Yedek nerede tutulacak? | Şifreli, bir kopyası kurum dışında | K1-8 |
| S-G5 | Personel ikinci etkeni | TOTP | K1-7 |
| AS-01 | Optik dosyada kayıtsız satır | Gerekçeyle hariç tutulur | K1-9 |
| AS-02 | Yeniden içe aktarma bilgiyi günceller mi? | Hayır | K1-9 |
| AS-03 | Denemeye kim beklenir? | TYT herkes; AYT/YDT alanı uyan | K1-9 |
| AS-04 | Soru bazında "cevaplarım" ekranı | Sonraki sürüm | K1-10 |

Diğer kararlar: hesap kuralları (K1-4), güvenlik bulguları B-01..B-06 (K1-5), kimlik ve iletişim verisi (K1-6), mezun kaydı (K1-1).

Takipte: optik okuyucu markası ve gerçek dosya biçimi (Sınav modülünden önce gerekli).
