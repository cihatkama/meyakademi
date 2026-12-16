# Kullanıcı hikâyeleri ve kabul ölçütleri

Rol kısaltmaları, gereksinimler ve [D]/[V] işaretleri: `gereksinimler.md`.
Biçim: **Verilen** (ön koşul), **Eğer** (eylem), **O zaman** (beklenen sonuç).
Tüm veriler sentetiktir.

## Kimlik ve Yetki

### HK-KIM-01 Giriş ve oturum
Kullanıcı olarak güvenle giriş yapıp çıkmak istiyorum.
Gereksinim: REQ-KIM-01, REQ-KIM-06, REQ-KIM-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Etkin bir hesap | doğru bilgilerle giriş yapılırsa | oturum açılır ve yalnızca role ait menüler görünür |
| 2 | Etkin bir hesap | yanlış parola girilirse | hangi bilginin yanlış olduğunu söylemeyen bir hata görünür |
| 3 | Kademeli gecikme basamakları ayarlı | art arda yanlış parola girilirse | bekleme süresi basamağa göre uzar, süre dolmadan deneme reddedilir, süre dolunca doğru parola kabul edilir |
| 4 | Parola kuralı tanımlı | kurala uymayan parola belirlenirse | kaydedilmez, uyulmayan kural gösterilir |
| 5 | Açık oturum | çıkış yapılır veya hareketsizlik süresi dolarsa | aynı oturumla yapılan sonraki istek reddedilir |
| 6 | IP başına hız sınırı ayarlı | bir IP'den farklı hesaplara sınırı aşan deneme yapılırsa | o IP'nin sonraki denemeleri reddedilir, başka IP'den aynı hesaplara giriş yapılabilir |

### HK-KIM-04 İkinci etken ve parola güvenliği
Kurum olarak personel hesaplarının yalnız parolayla ele geçirilememesini istiyorum.
Gereksinim: REQ-KIM-09, REQ-KIM-10

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | SY, KY, ÖDS, REH veya ÖĞT hesabı, TOTP kaydı yok | doğru parolayla giriş yapılırsa | TOTP kaydı tamamlanmadan hiçbir veri uç noktası açılmaz |
| 2 | TOTP kayıtlı personel | parola doğru, kod yanlış veya boşsa | oturum açılmaz |
| 3 | TOTP kayıtlı REH ve ÖĞT (K2-1) | TOTP'yi kapatma ayar veya API ile denenirse | kapatılamaz; sonraki girişte TOTP yine istenir |
| 4 | SY'nin verdiği yedek kod | kod ikinci kez kullanılırsa | reddedilir |
| 5 | Sızmış parola listesindeki bir parola | yeni parola olarak belirlenirse | reddedilir |
| 6 | Kayıtlı hesaplar | saklanan parola alanı incelenirse | düz metin yoktur, PBKDF2 veya Argon2id özeti vardır |

### HK-KIM-02 Hesap ve rol yönetimi
SY olarak personel hesaplarını, KY olarak öğrenci hesaplarını yönetmek istiyorum (K2-8).
Gereksinim: REQ-KIM-02, REQ-KIM-05, REQ-KIM-08

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Altı rol tanımlı | SY bir personele ÖĞT ve REH rolü ister ve KY onaylarsa | kullanıcı iki rolün izinlerinin birleşimine sahip olur |
| 2 | Açık oturumu olan personel | SY hesabı pasifleştirirse | sonraki isteği reddedilir, hesap ve geçmişi silinmez |
| 3 | Hesabı olmayan içe aktarılmış öğrenciler | KY toplu hesap açarsa | her öğrenciye tek hesap ve geçici parola üretilir |
| 4 | Geçici parolalı hesap | ilk giriş yapılırsa | parola değiştirilmeden başka hiçbir işlem yapılamaz |
| 5 | Parolasını belirlemiş etkin bir hesap | parola sıfırlama yetkisi olan kullanıcı parolayı sıfırlarsa | yeni geçici parola üretilir, eski parolayla giriş reddedilir, geçici parolayla ilk girişte 4 numaralı ölçüt uygulanır |
| 6 | Parola sıfırlama yetkisi olmayan bir kullanıcı | başka bir hesabın parolasını doğrudan API'den sıfırlamayı denerse | reddedilir, geçici parola dönmez, hesabın mevcut parolası geçerli kalır |
| 7 | SY oturumu | öğrenci hesabı açmayı, parolasını sıfırlamayı veya pasifleştirmeyi denerse | reddedilir; öğrenci adı, numarası veya geçici parola dönmez |
| 8 | KY oturumu | bir öğrencinin parolasını sıfırlarsa | geçici parola yalnız KY'ye döner, 4 numaralı ölçüt uygulanır |
| 9 | KY oturumu | personel hesabı açmayı veya parolasını doğrudan sıfırlamayı denerse | reddedilir |

### HK-KIM-05 İki kişi onayı
Kurum olarak sistem yöneticisinin tek başına öğrenci verisine erişim yolu açamamasını istiyorum (K2-10).
Gereksinim: REQ-KIM-11

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | SY, bir personele KY, ÖDS, REH veya ÖĞT rolü atanmasını istemiş | KY henüz onaylamamışsa | rol uygulanmaz, kullanıcı o rolün uç noktalarına erişemez |
| 2 | Bekleyen rol isteği | KY onaylarsa | rol uygulanır; isteyen, onaylayan ve zaman denetime yazılır |
| 3 | Bu rollerden birini taşıyan hesap | SY parola veya ikinci etken sıfırlaması ya da yedek kod isterse | onaya kadar geçici parola veya kod dönmez, mevcut parola ve ikinci etken geçerli kalır |
| 4 | Bekleyen istek | KY reddederse | hiçbir değişiklik olmaz, ret denetime yazılır |
| 5 | Bekleyen istek | KY dışındaki bir kullanıcı (isteyen SY dahil) onaylamayı denerse | reddedilir |
| 6 | İsteyen SY aynı zamanda KY rolü taşıyor | kendi isteğini onaylamayı denerse | reddedilir |
| 7 | İstek onaylayacak KY'nin kendi hesabı veya rolüyle ilgili | o KY onaylamayı denerse | reddedilir |

### HK-KIM-03 Yetki sınırları
Kurum olarak herkesin yalnızca yetkili olduğu kayda erişmesini istiyorum.
Gereksinim: REQ-KIM-03, REQ-KIM-04

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Oturum açılmamış | korumalı bir uç nokta çağrılırsa | istek reddedilir, veri dönmez |
| 2 | ÖĞR A oturumu | kayıt kimliği değiştirilerek B'nin karnesi istenirse | veri dönmez, deneme denetime yazılır |
| 3 | ÖĞT yalnızca 12-A matematiğe atanmış | 12-B sonucu veya 12-A'nın başka ders sonucu istenirse | veri dönmez |
| 4 | REH'in sorumlu olduğu öğrenci listesi | öğrenci listesi veya rapor istenirse | yalnızca sorumlu olduğu öğrenciler yer alır |
| 5 | Matriste "-" olan bir rol ve işlem | işlem doğrudan API'den denenirse | reddedilir |

## Denetim

### HK-DEN-01 İz sürme
KY olarak kimin neyi ne zaman gördüğünü veya değiştirdiğini bilmek istiyorum.
Gereksinim: REQ-DEN-01, REQ-DEN-02, REQ-DEN-03, REQ-DEN-05

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Bir öğrenci kaydı | şubesi değiştirilirse | kullanıcı, zaman, eski ve yeni değer kayda geçer |
| 2 | Yayınlanmış karne | bir REH görüntüler veya dışa aktarırsa | görüntüleme ve dışa aktarma ayrı ayrı kayda geçer |
| 3 | Herhangi bir kullanıcı | başarısız giriş, rol değişikliği veya reddedilen erişim olursa | olay kayda geçer |
| 4 | Kayıtlar mevcut | KY öğrenci ve tarih aralığıyla süzerse | yalnızca eşleşen kayıtlar listelenir |
| 5 | SY oturumu | veri görüntüleme veya değişiklik kayıtları istenirse | reddedilir; yalnızca oturum ve yetki olayları görülür |
| 6 | İki farklı kullanıcının işlem kayıtları | KY bir kullanıcıya göre süzerse | yalnızca o kullanıcının yaptığı işlemler listelenir |
| 7 | Aynı kullanıcının görüntüleme ve değişiklik kayıtları | KY işlem türü olarak görüntülemeyi seçerse | yalnızca görüntüleme kayıtları listelenir; kullanıcı süzgeci de seçiliyse iki koşula birden uyanlar listelenir |

### HK-DEN-02 Kaydın korunması
Kurum olarak denetim kaydının bozulmamasını istiyorum.
Gereksinim: REQ-DEN-04, REQ-DEN-06

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Herhangi bir rol | denetim kaydını değiştirme veya silme denenirse | bunu yapan bir uç nokta yoktur, kayıt aynı kalır |
| 2 | Saklama süresi X olarak ayarlı | süresi dolmamış kayıt sorgulanırsa | kayıt eksiksiz döner |

Süre dolunca öğrenci verisi HK-DEN-03'e göre anonimleştirilir; süre değerleri D-09 ile belirlenir.

### HK-DEN-03 Anonimleştirme ve başvuru dökümü
KY olarak süresi dolan verinin anonimleştirilmesini ve başvuran öğrencinin verisini dökebilmeyi istiyorum.
Gereksinim: REQ-DEN-08, REQ-DEN-09

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Sentetik ayrılmış öğrenci, saklama süresi dolmuş | zamanlanmış iş çalışırsa | ad, soyad ve öğrenci numarası okunamaz, kurum ortalaması ve katılımcı sayısı değişmez, imha tutanağı oluşur |
| 2 | Süresi dolmamış öğrenci | iş çalışırsa | kayıt değişmez |
| 3 | Saklama süresi tanımlanmamış | iş çalışırsa | hiçbir kayıt değişmez |
| 4 | Bir öğrenci | KY veri dökümü alırsa | dökümde yalnız o öğrencinin verisi vardır ve işlem denetime yazılır |
| 5 | KY dışındaki bir rol | döküm istenirse | reddedilir |
| 6 | Süresi dolan öğrencinin denetim kayıtlarında eski ve yeni kişisel değerler var (K2-3) | zamanlanmış iş çalışırsa | kişisel değerler silinir, denetim satırları kalır |

## Akademik Yapı

### HK-AKD-01 Yıl yapısı
KY olarak yılın yapısını tanımlamak istiyorum.
Gereksinim: REQ-AKD-01, REQ-AKD-02, REQ-AKD-03, REQ-AKD-04

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Etkin bir akademik yıl | yeni yıl etkinleştirilirse | tek etkin yıl kalır, önceki yılın kayıtları okunabilir |
| 2 | Etkin yılda 12-A şubesi | aynı yıla ikinci 12-A eklenirse | reddedilir; başka yıla eklenebilir |
| 3 | Dört alan tanımlı | KY ders ve şube tanımlarsa | alan listeden seçilir, ders soru eşlemesinde kullanılabilir |
| 4 | Bir akademik yıl | KY ad, başlangıç ve bitiş tarihiyle iki dönem tanımlarsa | iki dönem o yılın altında girilen değerlerle listelenir |
| 5 | Dönemi tanımlı bir akademik yıl | yılın tarih aralığı dışına taşan, başka dönemle çakışan veya bitişi başlangıcından önce olan dönem kaydedilmek istenirse | reddedilir, mevcut dönemler değişmez |

### HK-AKD-02 Kazanım ağacı
ÖDS olarak konu ve kazanım ağacını yönetmek istiyorum.
Gereksinim: REQ-AKD-05

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Bir ders | konu ve altına kazanım eklenirse | kazanım soru eşlemesinde seçilebilir |
| 2 | Yayınlanmış denemede kullanılan kazanım | kazanım adı değiştirilir veya kaldırılırsa | geçmiş denemenin analizi aynı kalır |

### HK-AKD-03 Atamalar
KY olarak öğretmen ve rehber atamalarını yapmak istiyorum.
Gereksinim: REQ-AKD-06, REQ-AKD-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | ÖĞT atamasız | ders ve şubeye atanırsa | yalnızca o ders ve şubeyi görür |
| 2 | Bitiş tarihli atama | tarih geçerse | ÖĞT o şubeye erişemez, atama geçmişte görünür |
| 3 | 30 öğrencili şube | REH şube bazında toplu atanırsa | 30 öğrenci sorumluluk listesine girer |

## Öğrenci

### HK-OGR-01 Toplu içe aktarma
KY olarak öğrenci listesini Excel veya CSV ile yüklemek istiyorum.
Gereksinim: REQ-OGR-01, REQ-OGR-02, REQ-OGR-04, REQ-OGR-05

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | 100 satır, 3'ü hatalı (eksik numara, tanımsız şube, geçersiz tür) | dosya yüklenirse | önizlemede 3 satır numarası ve nedeni görünür, henüz kayıt oluşmaz |
| 2 | Aynı önizleme | KY onaylarsa | 97 kayıt oluşur, atlanan 3 satır raporlanır |
| 3 | Daha önce yüklenmiş dosya | yeniden yüklenirse | öğrenci sayısı değişmez |
| 4 | Aynı numara dosyada iki kez | dosya yüklenirse | iki satır da hata olarak gösterilir |
| 5 | Kayıtlı öğrencinin adı veya şubesi dosyada farklı | yeniden yüklenip onaylanırsa | satır "Farklı" görünür, kayıt değişmez |
| 6 | Dosyada T.C. kimlik no, doğum tarihi, telefon sütunları (sentetik) | yüklenip onaylanırsa | bu değerler önizlemede, veri tabanında ve logda yoktur |

### HK-OGR-02 Hareketler
KY olarak alan, şube ve kayıt değişikliklerini geçmişi bozmadan işlemek istiyorum.
Gereksinim: REQ-OGR-06, REQ-OGR-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | 12-A öğrencisi, 1 Kasım denemesi yayınlanmış | 15 Kasım tarihli 12-B değişikliği yapılırsa | 1 Kasım sonucu 12-A'da kalır, sonraki denemeler 12-B'ye yazılır |
| 2 | 1 Aralık'ta kaydolan öğrenci | 1 Kasım denemesine bakılırsa | öğrenci ne katılan ne de girmeyen sayısındadır |
| 3 | Sonuçları olan, açık oturumlu öğrenci | ayrılış tarihi girilirse | kayıt ve sonuçlar silinmez, hesabı hemen kapanır ve sonraki isteği reddedilir, yeni deneme listelerinde yer almaz |

### HK-OGR-03 Hedef bölüm
REH olarak sorumlu olduğum öğrencinin hedefini girmek istiyorum.
Gereksinim: REQ-OGR-03

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Sorumlu olunan öğrenci | bölüm ve puan türü eklenirse | öğrenci kendi hedefini görür |
| 2 | Sorumlu olunmayan öğrenci | hedef eklenmeye çalışılırsa | reddedilir |

### HK-OGR-04 Arama
Personel olarak öğrenciyi Türkçe adıyla bulmak istiyorum.
Gereksinim: REQ-OGR-08

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | "İlker" ve "Işıl" kayıtlı | "ilker" veya "ışıl" aranırsa | ilgili kayıt bulunur |
| 2 | "Irmak" ve "İpek" kayıtlı | ada göre artan sıralanırsa | "Irmak", "İpek"ten önce gelir |

### HK-OGR-05 Kurum birimi ve mezun kaydı
Kurum olarak mezun kaydının hukuki teyide kadar kapalı olmasını ve verinin birime bağlı olmasını istiyorum.
Gereksinim: REQ-OGR-09, REQ-OGR-10

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Mezun kaydı ayarı kapalı | elle veya içe aktarmayla "mezun" kaydı denenirse | reddedilir ve nedeni gösterilir |
| 2 | Sentetik veri ortamında ayar açık | "mezun" kaydı girilirse | kaydedilir |
| 3 | Tek kurum birimi tanımlı | öğrenci veya deneme oluşturulursa | kayıt o birime bağlanır; birimsiz kayıt oluşturulamaz |

## Sınav ve Not

### HK-SNV-01 Deneme tanımı
ÖDS olarak denemeyi ve anahtarını tanımlamak istiyorum.
Gereksinim: REQ-SNV-01, REQ-SNV-02, REQ-SNV-03, REQ-SNV-04, REQ-SNV-17

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Sınav yapısı tanımlı | yeni deneme oluşturulursa | testler ve soru sayıları yapıdan gelir |
| 2 | Yapıyla oluşturulmuş eski deneme | yapıda soru sayısı değiştirilirse | eski deneme ve sonuçları değişmez |
| 3 | Eksik cevaplı ve tanımsız kazanımlı satır içeren Excel | yüklenirse | satır bazında hata görünür, anahtar kaydedilmez |
| 4 | A anahtarı ve B soru sırası eşlemesi | aynı cevapları veren A ve B öğrencisi puanlanırsa | netleri eşittir |
| 5 | Yayınlanmamış deneme | SY, KY, ÖĞT, REH veya ÖĞR anahtarı isterse | reddedilir |

### HK-SNV-07 Cevap anahtarının korunması
Kurum olarak cevap anahtarının erken sızmamasını ve her erişimin izlenmesini istiyorum.
Gereksinim: REQ-SNV-17, REQ-DEN-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Anahtarı olan deneme | ÖDS anahtarı görüntüler, indirir veya değiştirirse | her işlem kullanıcı ve zamanla denetime yazılır |
| 2 | Excel ile anahtar yüklenmiş | sunucu depolaması incelenirse | yüklenen dosya bulunmaz |
| 3 | Yayınlanmış deneme, açılış tarihi girilmemiş veya gelecekte | ÖĞR anahtarı isterse | reddedilir |
| 4 | Yayınlanmış deneme, açılış tarihi geçmiş, öğrenci katılmış | ÖĞR anahtarı isterse | o denemenin anahtarı görünür |
| 5 | Bir deneme | yayın tarihinden önceye açılış tarihi girilirse | reddedilir |
| 6 | İlk sürüm (K2-2) | ÖĞR menüleri ve ekranları gezilirse | yalnız cevap anahtarını gösteren ayrı bir ekran yoktur |

### HK-SNV-02 Optik aktarım ve kontrol
ÖDS olarak optik dosyayı aktarıp hataları yayından önce gidermek istiyorum.
Gereksinim: REQ-SNV-05, REQ-SNV-06, REQ-SNV-07, REQ-SNV-08

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Biçim tanımı ve aynı veriyi içeren TXT ve CSV | her biri aktarılırsa | aynı sonuçlar oluşur |
| 2 | Dosyada eşleşmeyen numara, boş kitapçık türü, mükerrer öğrenci | aktarılırsa | üçü satır numarasıyla listelenir |
| 3 | Çözülmemiş kontrol satırı var | yayınlama denenirse | reddedilir |
| 4 | Aktarılmış dosya | yeniden yüklenirse | öğrenci başına tek sonuç kalır |
| 5 | Yanlış kitapçık kodlamış öğrenci | ÖDS türü gerekçeyle düzeltirse | net yeniden hesaplanır, eski ve yeni değer saklanır |
| 6 | Gerekçe boş | düzeltme kaydedilirse | reddedilir |
| 7 | Sistemde kaydı olmayan numaralı satır | ÖDS gerekçeyle hariç tutarsa | satır sonuç üretmez, gerekçesiyle kayıtlı kalır ve yayını engellemez |
| 8 | Aynı satır | gerekçesiz hariç tutulmak istenirse | reddedilir |

### HK-SNV-03 Net hesabı ve katılım
ÖDS olarak netlerin tanımlı kurala göre hesaplanmasını istiyorum.
Gereksinim: REQ-SNV-09, REQ-SNV-10, REQ-SNV-11, REQ-SNV-18

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Kural "doğru - yanlış/4" [D-02], 40 soruda 30 doğru, 6 yanlış, 4 boş | hesaplanırsa | net 28,50 olur |
| 2 | Deneme yayınlanmış, öğrencinin optik kaydı yok | karne ve ortalama istenirse | "girmedi" görünür; ortalama ve sıralamaya katılmaz |
| 3 | Sınava girip hepsini boş bırakan öğrenci | hesaplanırsa | net 0'dır ve katılmış sayılır |
| 4 | Geç katılan öğrenci | ÖDS "geç" işaretlerse | sonuç hesaplanır, ortalama ve sıralamaya girer, karnede "geç katıldı" notu görünür |
| 5 | Soruda iki seçenek işaretli [D-02] | hesaplanırsa | soru yanlış sayılır |
| 6 | TYT denemesi, sınav tarihinde kayıtlı bir öğrencinin optik kaydı yok | katılım listesi açılırsa | alanı ne olursa olsun "girmedi" görünür |
| 7 | AYT veya YDT denemesi | katılım listesi açılırsa | alanı kapsam dışında olan ve optik kaydı olmayan öğrenci "girmedi" sayılmaz |

### HK-SNV-04 Yayınlama ve düzeltme
ÖDS olarak sonucu kontrollü yayınlamak ve gerektiğinde düzeltmek istiyorum.
Gereksinim: REQ-SNV-12, REQ-SNV-13, REQ-SNV-16

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Durum "yüklendi" veya "kontrol edildi" | ÖĞR sonuçlarını isterse | o denemeye ait veri dönmez |
| 2 | Durum "yüklendi" | kontrol atlanarak yayınlama denenirse | reddedilir |
| 3 | Yayınlanmış sonuç | gerekçeyle değiştirilirse | durum "düzeltildi" olur; kullanıcı, gerekçe, eski ve yeni değer saklanır; ÖĞR güncel sonucu görür |
| 4 | İki ÖDS aynı sonucu açmış | ilki kaydettikten sonra ikincisi kaydederse | ikinci kayıt reddedilir ve güncel değer gösterilir |
| 5 | Yayınlanmış denemede formu geç bulunan öğrenci | ÖDS gerekçeyle eklerse | sonuç yayınlanır, grup istatistikleri yeniden hesaplanır, karnede sonradan eklendiği işareti görünür (K2-4) |
| 6 | Yayınlanmış veya düzeltilmiş deneme | yayını geri çekme denenirse | bunu yapan bir uç nokta yoktur, sonuç görünür kalır |
| 7 | Yayınlanmamış deneme | ÖĞT veya REH sonuç, karne, analiz veya rapor isterse | o denemeye ait veri dönmez |

### HK-SNV-05 İptal soru ve anahtar düzeltmesi
ÖDS olarak hatalı soru sonrası sonuçların yeniden hesaplanmasını istiyorum.
Gereksinim: REQ-SNV-14

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yayınlanmış deneme | bir sorunun doğru cevabı gerekçeyle değiştirilirse | tüm kitapçıklarda o soruyu yanıtlayanların neti, sıralama ve istatistikler güncellenir |
| 2 | Yayınlanmış deneme | bir soru gerekçeyle iptal edilirse | soru tüm kitapçıklarda doğru, yanlış, boş ve net hesabından çıkar |
| 3 | Yeniden hesaplama sonrası | değişen sonuç incelenirse | eski ve yeni net ile gerekçe görünür |

2 numaralı ölçüt K1-4 kararına dayanır; ÖSYM uygulamasıyla uyumu D-03 ile doğrulanacaktır.

### HK-SNV-06 Yazılı notu
ÖĞT olarak dersimin yazılı notlarını girmek istiyorum.
Gereksinim: REQ-SNV-15

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Atandığı ders ve şube | not girilip yayınlanırsa | ÖĞR yalnızca kendi notunu görür |
| 2 | Yayınlanmamış not | ÖĞR notlarını isterse | o not dönmez |
| 3 | Yayınlanmış not | gerekçesiz değiştirilirse | reddedilir |
| 4 | Atanmadığı şube | not girilmek istenirse | reddedilir |

Geçerli not aralığı D-08 ile belirlenir.

## Analitik

### HK-ANL-01 Gelişim ve konu başarısı
ÖĞR olarak gelişimimi ve çalışmam gereken konuları görmek istiyorum.
Gereksinim: REQ-ANL-01, REQ-ANL-02, REQ-ANL-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yayınlanmış 3 TYT ve 1 AYT | TYT gelişimi açılırsa | yalnızca 3 TYT tarih sırasıyla, test ve ders bazında D, Y, B, net ile görünür |
| 2 | Girilmeyen bir deneme | gelişim açılırsa | o tarih sıfır net olarak çizilmez |
| 3 | Kazanım eşlemeli deneme | konu başarısı açılırsa | değerler `istatistik-tanimlari.md` örnek sonuçlarıyla aynıdır |

### HK-ANL-02 Tahmini puan ve hedef
ÖĞR olarak tahmini puanımı ve hedefime uzaklığımı görmek istiyorum.
Gereksinim: REQ-ANL-03, REQ-ANL-06

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yıl ve kaynakla girilmiş katsayılar | karne açılırsa | puan "tahmini" ibaresi ve katsayı yılıyla görünür |
| 2 | Katsayı girilmemiş | karne açılırsa | puan yerine "katsayı tanımlı değil" görünür, sıfır gösterilmez |
| 3 | Hedef ve hedef verisi girilmiş | karne açılırsa | fark, verinin yılı ve kaynağıyla gösterilir |
| 4 | Hedef veya hedef verisi yok | karne açılırsa | uzaklık alanında neden belirtilir |
| 5 | İptal sorulu deneme, ölçekleme açık | tahmini puan hesaplanırsa | bileşen neti "yapıdaki soru sayısı / geçerli soru sayısı" ile ölçeklenir; gösterilen net ölçeklenmez |
| 6 | Hedefin puan türü öğrencinin alanından farklı (K2-5) | karne açılırsa | yalnız TYT ve alanın puan türünde puan döner; o hedef için uzaklık yerine neden görünür |

### HK-ANL-03 Ortalama ve sıralama
ÖĞR olarak grup içindeki yerimi başkalarını görmeden bilmek istiyorum.
Gereksinim: REQ-ANL-04, REQ-ANL-05

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | 25 katılımlı şube | ÖĞR karnesini açarsa | kendi sırası, katılan sayısı ve ortalama görünür; başka ad veya sonuç dönmez |
| 2 | 9 katılımlı şube, eşik 10 | ÖĞR karnesini açarsa | şube ortalaması ve sırası gizlenir, API yanıtında da bulunmaz |
| 3 | 10 katılımlı şube, kurumdaki diğer katılımcı 0 veya en az 10 | ÖĞR karnesini açarsa | grup istatistiği görünür |
| 4 | Kurumda 30, şubede 22 katılımlı (fark 8), eşik 10 | ÖĞR karnesini açarsa | kurum istatistiği görünür; şube istatistiği ve sırası gizlenir, API yanıtında da bulunmaz |
| 5 | TYT denemesinde mezun ve son sınıf katılımcılar | kurum sırası hesaplanırsa | tek listede birlikte sıralanır |
| 6 | Aynı liste | personel türe göre süzerse | yalnız seçilen tür listelenir, sıra numaraları süzme öncesiyle aynı kalır (K2-7) |
| 7 | AYT denemesi | kurum sırası ve ortalaması istenirse | her puan türü ayrı hesaplanır |
| 8 | Şubede ve kurumda aynı 12 katılımcı, eşik 10 ve grup istatistiği görünür | eşik ayarı 15 yapılıp ÖĞR karnesi yeniden açılırsa | grup istatistiği ve sırası gizlenir, API yanıtında da bulunmaz |
| 9 | Kurumda 30, şubede 22 katılımlı (fark 8), eşik 10 ve şube istatistiği gizli | eşik ayarı 8 yapılıp ÖĞR karnesi yeniden açılırsa | fark yeni eşik−1 değerini (7) aştığı için şube istatistiği ve sırası görünür |
| 10 | Dil alanı öğrencisi AYT denemesine katılmış (K2-6) | karne açılırsa | test sonuçları görünür; AYT sırası yoktur, API yanıtında da bulunmaz |
| 11 | AYT denemesi, öğrencinin alanı dışındaki puan türleri (K2-5) | karne açılırsa | o türlerde puan ve sıra dönmez |

### HK-ANL-04 Madde analizi
ÖDS olarak soruların niteliğini incelemek istiyorum.
Gereksinim: REQ-ANL-08, REQ-ANL-09, REQ-ANL-10

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | İstatistik tanımındaki örnek veri | analiz açılırsa | güçlük, ayırt edicilik, seçenek dağılımı ve KR-20 beklenen değerlerle aynıdır |
| 2 | İki kitapçıklı deneme | analiz açılırsa | aynı soru iki kitapçıktan birleştirilerek tek satırda görünür |

### HK-ANL-05 Güncellik
ÖDS olarak istatistiklerin sonuçlarla tutarlı olmasını istiyorum.
Gereksinim: REQ-ANL-11

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yayınlanmış deneme | bir sonuç düzeltilirse | ortalama, sıralama ve madde analizi yeni değeri yansıtır |
| 2 | Hesaplanmış istatistikler | sıfırdan yeniden hesaplama çalıştırılırsa | değerler aynı kalır |

## Raporlama

### HK-RPR-01 Öğrenci karnesi
ÖĞR olarak karnemi telefonda okumak ve yazdırmak istiyorum.
Gereksinim: REQ-RPR-01

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yayınlanmış deneme | 360 px genişlikte açılırsa | REQ-RPR-01 bölümleri yatay kaydırma olmadan okunur |
| 2 | Aynı karne | A4 yazdırma önizlemesi alınırsa | hiçbir bölüm veya tablo sütunu kesilmez |

### HK-RPR-02 Raporlar ve dışa aktarma
Personel olarak yetkimdeki raporu alıp dışa aktarmak istiyorum.
Gereksinim: REQ-RPR-02, REQ-RPR-03, REQ-RPR-04, REQ-RPR-05

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yayınlanmış deneme | KY kurum raporunu PDF ve Excel alırsa | iki dosyadaki değerler ekranla aynıdır |
| 2 | REH 5 öğrenciden sorumlu | şube raporunu dışa aktarırsa | dosyada yalnızca o 5 öğrenci bulunur |
| 3 | 10'dan küçük grup | ÖĞR karnesini dışa aktarırsa | grup istatistiği dosyada da yoktur |
| 4 | Adı "=1+1" olan sentetik kayıt | Excel'e aktarılırsa | hücre metin olarak görünür, formül çalışmaz |

## Genel

### HK-GNL-01 Genişletilebilirlik
Ürün sahibi olarak sonradan modül eklemek istiyorum.
Gereksinim: REQ-GNL-01

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Boş bir örnek modül | sisteme eklenirse | modül kayıt noktası dışında mevcut modüllerde ve uygulama kabuğunda kod değişmez |
| 2 | Bir modül kapatılmış | menü açılır veya uç noktası çağrılırsa | menüde görünmez, istek reddedilir |

### HK-GNL-02 İşletim ve kalite
Kurum olarak sistemin hızlı, erişilebilir ve kurtarılabilir olmasını istiyorum.
Gereksinim: REQ-GNL-02, REQ-GNL-03, REQ-GNL-04, REQ-GNL-05, REQ-GNL-06, REQ-GNL-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Arayüz | ekran metinleri denetlenirse | metinler Türkçedir ve kaynak dosyasından gelir |
| 2 | 1.000 sentetik öğrenci | 500 eşzamanlı kullanıcıyla yük testi yapılırsa | liste p95 < 500 ms, istatistik ve karne p95 < 2 sn |
| 3 | Günlük yedek | geri yükleme tatbikatı yapılırsa | 4 saat içinde döner, kayıp en fazla 24 saattir |
| 4 | Öğrenci ekranları | otomatik erişilebilirlik ve klavye denetimi yapılırsa | WCAG 2.1 AA ihlali yoktur |
| 5 | Depo ve test verisi | veri kaynağı incelenirse | tümü üretilmiş sentetik veridir |
| 6 | Hata üreten bir öğrenci işlemi | log, hata yanıtı ve URL incelenirse | ad, numara veya sonuç bulunmaz |

### HK-GNL-03 Güvenli erişim ve yedek
Kurum olarak internetten erişilen sistemde iletişimin ve yedeklerin şifreli olmasını istiyorum.
Gereksinim: REQ-GNL-04, REQ-GNL-08, REQ-GNL-09, REQ-GNL-10

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Canlı yapılandırma | HTTP veya TLS 1.1 ile istek yapılırsa | veri dönmez (HTTPS'e yönlendirilir veya bağlantı reddedilir); HTTPS yanıtında HSTS başlığı vardır |
| 2 | SQL Server'ın sertifikası geçersiz | uygulama bağlanırsa | bağlantı kurulmaz |
| 3 | Alınmış bir yedek | sertifikası olmayan sunucuda geri yüklenmek istenirse | geri yüklenemez |
| 4 | Yedekleme düzeni | yedek yerleri denetlenirse | kurum dışında bir şifreli kopya vardır; sertifika ve özel anahtar yedekten ayrı ve kurum dışındadır |
| 5 | Son üç ay | tatbikat kayıtları incelenirse | en az bir başarılı geri dönüş kaydı vardır |
| 6 | Kurum ağı dışındaki bir telefon | öğrenci giriş yaparsa | karnesine HTTPS üzerinden erişir |
