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
| 3 | Hatalı giriş sınırı N | N kez yanlış parola girilirse | sonraki doğru parola da ayarlanan süre boyunca reddedilir |
| 4 | Parola kuralı tanımlı | kurala uymayan parola belirlenirse | kaydedilmez, uyulmayan kural gösterilir |
| 5 | Açık oturum | çıkış yapılır veya hareketsizlik süresi dolarsa | aynı oturumla yapılan sonraki istek reddedilir |

### HK-KIM-02 Hesap ve rol yönetimi
SY olarak hesapları ve rolleri yönetmek istiyorum.
Gereksinim: REQ-KIM-02, REQ-KIM-05, REQ-KIM-08

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Altı rol tanımlı | SY bir kullanıcıya ÖĞT ve REH rolü atarsa | kullanıcı iki rolün izinlerinin birleşimine sahip olur |
| 2 | Açık oturumu olan kullanıcı | SY hesabı pasifleştirirse | sonraki isteği reddedilir, hesap ve geçmişi silinmez |
| 3 | Hesabı olmayan içe aktarılmış öğrenciler | SY toplu hesap açarsa | her öğrenciye tek hesap ve geçici parola üretilir |
| 4 | Geçici parolalı hesap | ilk giriş yapılırsa | parola değiştirilmeden başka hiçbir işlem yapılamaz |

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

### HK-DEN-02 Kaydın korunması
Kurum olarak denetim kaydının bozulmamasını istiyorum.
Gereksinim: REQ-DEN-04, REQ-DEN-06

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Herhangi bir rol | denetim kaydını değiştirme veya silme denenirse | bunu yapan bir uç nokta yoktur, kayıt aynı kalır |
| 2 | Saklama süresi X olarak ayarlı | süresi dolmamış kayıt sorgulanırsa | kayıt eksiksiz döner |

Süre dolunca imha biçimi D-09 kapanınca ayrıca tanımlanır.

## Akademik Yapı

### HK-AKD-01 Yıl yapısı
KY olarak yılın yapısını tanımlamak istiyorum.
Gereksinim: REQ-AKD-01, REQ-AKD-02, REQ-AKD-03, REQ-AKD-04

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Etkin bir akademik yıl | yeni yıl etkinleştirilirse | tek etkin yıl kalır, önceki yılın kayıtları okunabilir |
| 2 | Etkin yılda 12-A şubesi | aynı yıla ikinci 12-A eklenirse | reddedilir; başka yıla eklenebilir |
| 3 | Dört alan tanımlı | KY ders ve şube tanımlarsa | alan listeden seçilir, ders soru eşlemesinde kullanılabilir |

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

### HK-OGR-02 Hareketler
KY olarak alan, şube ve kayıt değişikliklerini geçmişi bozmadan işlemek istiyorum.
Gereksinim: REQ-OGR-06, REQ-OGR-07

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | 12-A öğrencisi, 1 Kasım denemesi yayınlanmış | 15 Kasım tarihli 12-B değişikliği yapılırsa | 1 Kasım sonucu 12-A'da kalır, sonraki denemeler 12-B'ye yazılır |
| 2 | 1 Aralık'ta kaydolan öğrenci | 1 Kasım denemesine bakılırsa | öğrenci ne katılan ne de girmeyen sayısındadır |
| 3 | Sonuçları olan öğrenci | ayrılış tarihi girilirse | kayıt ve sonuçlar silinmez, hesabı kapanır, yeni deneme listelerinde yer almaz |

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
| 5 | Yayınlanmamış deneme | ÖĞT, REH veya ÖĞR anahtarı isterse | reddedilir |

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

### HK-SNV-03 Net hesabı ve katılım
ÖDS olarak netlerin tanımlı kurala göre hesaplanmasını istiyorum.
Gereksinim: REQ-SNV-09, REQ-SNV-10, REQ-SNV-11

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Kural "doğru - yanlış/4" [D-02], 40 soruda 30 doğru, 6 yanlış, 4 boş | hesaplanırsa | net 28,50 olur |
| 2 | Deneme yayınlanmış, öğrencinin optik kaydı yok | karne ve ortalama istenirse | "girmedi" görünür; ortalama ve sıralamaya katılmaz |
| 3 | Sınava girip hepsini boş bırakan öğrenci | hesaplanırsa | net 0'dır ve katılmış sayılır |
| 4 | Geç katılan öğrenci | ÖDS "geç" işaretlerse | sonuç hesaplanır, işaret karnede görünür |

Geç katılımın sıralamaya etkisi S-01 yanıtına göre eklenir.

### HK-SNV-04 Yayınlama ve düzeltme
ÖDS olarak sonucu kontrollü yayınlamak ve gerektiğinde düzeltmek istiyorum.
Gereksinim: REQ-SNV-12, REQ-SNV-13, REQ-SNV-16

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Durum "yüklendi" veya "kontrol edildi" | ÖĞR sonuçlarını isterse | o denemeye ait veri dönmez |
| 2 | Durum "yüklendi" | kontrol atlanarak yayınlama denenirse | reddedilir |
| 3 | Yayınlanmış sonuç | gerekçeyle değiştirilirse | durum "düzeltildi" olur; kullanıcı, gerekçe, eski ve yeni değer saklanır; ÖĞR güncel sonucu görür |
| 4 | İki ÖDS aynı sonucu açmış | ilki kaydettikten sonra ikincisi kaydederse | ikinci kayıt reddedilir ve güncel değer gösterilir |
| 5 | Yayınlanmış denemede formu geç bulunan öğrenci | ÖDS gerekçeyle eklerse | sonuç yayınlanır, grup istatistikleri yeniden hesaplanır |

### HK-SNV-05 İptal soru ve anahtar düzeltmesi
ÖDS olarak hatalı soru sonrası sonuçların yeniden hesaplanmasını istiyorum.
Gereksinim: REQ-SNV-14

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | Yayınlanmış deneme | bir sorunun doğru cevabı gerekçeyle değiştirilirse | tüm kitapçıklarda o soruyu yanıtlayanların neti, sıralama ve istatistikler güncellenir |
| 2 | Yayınlanmış deneme | bir soru gerekçeyle iptal edilirse | D-03 ile doğrulanan kural tüm kitapçıklarda uygulanır |
| 3 | Yeniden hesaplama sonrası | değişen sonuç incelenirse | eski ve yeni net ile gerekçe görünür |

2 numaralı ölçüt D-03 kapanmadan sınanamaz.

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
| 2 | Katsayı girilmemiş | karne açılırsa | puan yerine "hesaplanamadı" görünür, sıfır gösterilmez |
| 3 | Hedef ve hedef verisi girilmiş | karne açılırsa | fark, verinin yılı ve kaynağıyla gösterilir |
| 4 | Hedef veya hedef verisi yok | karne açılırsa | uzaklık alanında neden belirtilir |

### HK-ANL-03 Ortalama ve sıralama
ÖĞR olarak grup içindeki yerimi başkalarını görmeden bilmek istiyorum.
Gereksinim: REQ-ANL-04, REQ-ANL-05

| No | Verilen | Eğer | O zaman |
|---|---|---|---|
| 1 | 25 katılımlı şube | ÖĞR karnesini açarsa | kendi sırası, katılan sayısı ve ortalama görünür; başka ad veya sonuç dönmez |
| 2 | 9 katılımlı şube, eşik 10 | ÖĞR karnesini açarsa | şube ortalaması ve sırası gizlenir, API yanıtında da bulunmaz |
| 3 | 10 katılımlı şube | ÖĞR karnesini açarsa | grup istatistiği görünür |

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
