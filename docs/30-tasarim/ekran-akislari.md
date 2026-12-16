# Ekran akışları

A1-03, A1-06 · 16.12.2026 · Durum: K1 kararları işlendi

Tüm adlar ve sayılar kurgusaldır. **[TV-nn]** tasarım varsayımı (Bölüm 9), **[K1-n]** onaylı karar, **[AS-nn]** açık soru (Bölüm 10). Sistem internetten erişilir [K1-7].

Çizilen akışlar: menü, giriş ve personel doğrulaması, deneme tanımı, cevap anahtarı, optik aktarım kontrolü, yayınlama ve düzeltme, öğrenci karnesi, öğrenci içe aktarma. Menüdeki diğer ekranlar bu taslakta çizilmemiştir.

## 1. Rol bazlı menü

İlgili: REQ-KIM-02..04, REQ-GNL-01, REQ-GNL-02

| Menü | SY | KY | ÖDS | REH | ÖĞT | ÖĞR |
|---|---|---|---|---|---|---|
| Hesaplar ve roller | Yönet | - | - | - | - | - |
| Denetim kayıtları | Oturum/yetki | Tümü | - | - | - | - |
| Akademik yapı | - | Yönet | Gör | Gör | Kendi atamaları | - |
| Konu ve kazanımlar | - | Gör | Yönet | Gör | Gör | - |
| Öğrenciler (içe aktarma yalnız KY) | - | Yönet | Gör | Sorumlu olduklarım | Şubelerim | - |
| Denemeler | - | Gör | Yönet | Yayınlananlar | Yayınlananlar | - |
| Katsayılar ve hedef verisi | - | Gör | Yönet | Gör | - | - |
| Yazılı notları | - | Gör | - | Gör | Gir | Notlarım |
| Raporlar | - | Kurum, şube | Kurum, şube | Şube (kapsamı) | Şube (dersi) | - |
| Madde analizi | - | Gör | Gör | - | Dersi | - |
| Karnem / Gelişimim / Konularım | - | - | - | - | - | Gör |

- Birden fazla rolü olan kullanıcı menülerin birleşimini görür [V-01].
- Kapatılan modülün menüsü görünmez.
- Hedef bölümü KY ve REH öğrenci kaydından girer; ÖĞR karnesinde görür.
- ÖĞT, sonuç ve karnede yalnız kendi dersini görür; toplam net ve sıra yoktur [V-03].
- ÖĞT ve REH yayından önce sonuç görmez; rapor, karne ve madde analizinde veri dönmez [K1-7].
- Personelde menü solda, telefonda açılır menüdedir. Öğrencide alt çubuk: Karnem · Gelişim · Konular · Notlar.

## 2. Ortak durum kuralları

Her ekran tablosu aşağıdakilere ektir.

| Durum | Davranış |
|---|---|
| Yükleniyor | İskelet görünüm. İşlem düğmesi kilitlenir, ikinci gönderim olmaz. |
| Hata | Sade Türkçe mesaj, hata kodu, "Yeniden dene". Girilen veri silinmez. Mesajda kişisel veri yoktur (REQ-GNL-07). |
| Yetkisiz | "Bu sayfaya erişim yetkiniz yok." Kaydın var olup olmadığı söylenmez. Veri çizilmez, deneme denetime yazılır (REQ-KIM-03, REQ-DEN-03). |
| Oturum sona erdi | Girişe yönlenir; yeniden girişte sunucudaki taslağa dönülür (REQ-KIM-07). |
| Kaydedilmemiş değişiklik | Sayfadan çıkarken uyarı. |

Taslaklar sunucuda tutulur, tarayıcıda tutulmaz (ortak bilgisayarda anahtar ve öğrenci verisi kalmasın) [TV-01]. URL'de ad, numara veya arama metni bulunmaz.

### 2.1 Giriş ve personel doğrulaması (TOTP)

İlgili: REQ-KIM-01, 06, 08; B-01, B-02 [K1-5, K1-7]

Akış: kullanıcı adı ve parola → (personel) 6 haneli doğrulama kodu → ana sayfa. Öğrenciden kod istenmez. TOTP tüm personel rolleri için zorunludur [AS-05].

```
Giriş                               Doğrulama (personel)
Kullanıcı adı [________]            Telefonundaki doğrulama uygulamasındaki
Parola        [________]            6 haneli kod  [______]
                    [Giriş]         [Yedek kod kullan]        [Doğrula]

İlk kurulum (personel, bir kez)
1 Doğrulama uygulamasıyla kare kodu okut     [ KARE KOD ]
  Okutamıyorsan anahtarı elle gir: XXXX XXXX XXXX XXXX
2 Uygulamadaki kodu gir [______]                [Kurulumu tamamla]
```

- Kurulum tamamlanmadan personel hiçbir ekrana ve veriye erişemez.
- Telefon veya uygulama kaybında SY'den alınan yedek kod kullanılır.
- Art arda hatalı parola veya kodda bekleme süresi kademeli artar, IP başına hız sınırı uygulanır; hesap kalıcı kilitlenmez (B-02). "Çok fazla deneme. N saniye sonra yeniden dene."
- Yeni parola sızmış parola listesindeyse reddedilir ve nedeni yazılır (B-02).

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Giriş | Boş alan uyarısı alanın altında | Düğme kilitli | "Kullanıcı adı veya parola hatalı" (hesabın varlığı söylenmez); bekleme süresi | Pasif hesap aynı genel mesajı alır |
| Doğrulama | Kod girilmeden "Doğrula" kapalı | Düğme kilitli | "Kod geçersiz veya süresi dolmuş"; kullanılan yedek kod yeniden geçmez | Parola adımı tamamlanmadan açılmaz |
| İlk kurulum | Kare kod ve anahtar | Kare kod iskeleti | Kod yanlışsa kurulum tamamlanmaz; yeniden dene | Yalnız kurulumu olmayan, parolasını doğrulamış personel |

## 3. Deneme tanımı (ÖDS)

İlgili: REQ-SNV-01, 02, 04, 05, 17; HK-SNV-01

Akış: Denemeler → Yeni deneme → Anahtar (4) → Optik aktarım (5) → Yayın (6). Deneme sayfasının üstünde bu adımlar ve durum görünür.

```
Denemeler                                   [+ Yeni deneme]
Tür [Tümü v]  Yıl [2026-2027 v]  Ara [________]
Ad              Tür  Tarih       Anahtar    Sonuç durumu
Deneme 3        TYT  12.12.2026  Eksik      -
Deneme 2        TYT  14.11.2026  Tamam      Yayınlandı

Yeni deneme
Ad [________]  Tür [TYT v]  Tarih [__.__.____]  Yayınevi [______]
Kitapçık türleri [A] [B] [+]
Testler (sınav yapısından, salt okunur)
  Türkçe 40 · Sosyal 20 · Matematik 40 · Fen 20
                               [Taslak kaydet] [Anahtara geç]
```

Eksik alanlar alanın altında gösterilir. Taslak, eksik alanla da kaydedilir [TV-01]. Sonucu olan denemede tür ve kitapçık listesi kilitlidir [TV-02].

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Deneme listesi | "Henüz deneme yok"; ÖDS'ye "Yeni deneme" | Tablo iskeleti | Liste alınamadı, yeniden dene | ÖĞR, SY. ÖĞT ve REH yalnız yayınlananları görür |
| Deneme tanımı | Yeni form; seçili türün yapısı yoksa "Sınav yapısı tanımlı değil", ilerlenmez | Yapı gelirken testler iskelet | Form korunur | ÖDS dışında düzenleme yok; KY salt okunur |

## 4. Cevap anahtarı ve kazanım eşlemesi (ÖDS)

İlgili: REQ-SNV-03, 04, 17; REQ-AKD-04, 05; HK-SNV-01; B-04 [K1-5, K1-7]

1. Şablonu indir → Excel'i yükle.
2. Satırlar tabloya gelir; her hata kendi satırında yazar.
3. Hata ekranda düzeltilir veya dosya yeniden yüklenir [TV-03].
4. Hata sıfır olunca "Anahtarı kaydet" açılır. Hatalı haldeyken yalnız taslak durur; anahtar kaydedilmiş sayılmaz.

```
Cevap anahtarı · Deneme 3 (TYT)          Taslak kaydedildi 14:32
120 soru · 117 hazır · 3 hatalı   [x] Yalnız hatalılar
[Dosya yükle] [Şablon]                    [Anahtarı kaydet - kapalı]

Satır Test       A  B  Cevap  Ders       Kazanım      Durum
  14  Türkçe     13 27 [ _ ]  Türkçe     TR.2.1       ! Cevap boş
  58  Sosyal     18 4  [ F ]  Tarih      TA.1.3       ! Cevap A-E olmalı
  91  Matematik  31 8  [ C ]  Matematik  [MX.9.9  v]  ! Kazanım tanımlı değil
```

- Sütun A ve B, sorunun o kitapçıktaki sırasıdır. Eksik veya yinelenen sıra numarası satır hatasıdır [TV-04].
- Satıra bağlanamayan hata (yanlış dosya, eksik sütun) tablonun üstünde yazar; mevcut taslak değişmez.
- Taslağın üzerine yeni dosya yüklemek onay ister.
- Seçenek sayısı sınav yapısından gelir.
- Yayından sonra anahtar buradan değiştirilmez; düzeltme akışı kullanılır (6).
- Yayından önce anahtarı yalnız ÖDS görür; KY dahil diğer rollere veri dönmez. KY deneme listesinde yalnız "Eksik / Tamam" durumunu görür.
- Anahtarın her görüntülenmesi, indirilmesi ve değiştirilmesi denetime yazılır.
- Yüklenen Excel dosyası saklanmaz; satırlar taslak olarak tutulur.
- Öğrenciye anahtar, ÖDS'nin belirlediği tarihten sonra ve yayınlanmış denemede açılır. Tarih boşsa açılmaz.
- Ekranda ipucu: "Mümkünse anahtarı sınavdan sonra yükleyin."
- Ekran üstünde: "Öğrenciye açılış tarihi [__.__.____] (isteğe bağlı)". Yayından sonra da ayarlanabilir [AS-06].

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Anahtar | "Anahtar yüklenmedi"; şablon ve yükle | "Dosya okunuyor"; eski taslak yerinde kalır | Satırda veya tablo üstünde; taslak korunur; eşzamanlı kayıtta güncel sürüm gösterilir | ÖDS yönetir. KY yalnız yayından sonra görür. Yayından önce ÖDS dışında kimseye (KY, ÖĞT, REH, ÖĞR) veri dönmez |

## 5. Optik aktarım ve kontrol (ÖDS)

İlgili: REQ-SNV-05..11; HK-SNV-02, HK-SNV-03

1. Biçim tanımı seç (veya tanımla) → TXT/CSV yükle.
2. İlk satırların alanlara ayrılmış önizlemesi → "Aktar".
3. Kontrol listesi çözülür → "Kontrolü tamamla" → durum "Kontrol edildi".

```
Optik aktarım · Deneme 3                     Durum: Yüklendi
Okunan 412 · Sorunsuz 408 · Çözülecek 3 · Uyarı 1
[Tümü] [Eşleşmeyen 1] [Kitapçık 1] [Mükerrer 1] [Uyarı 1]

Satır  Okunan no  Öğrenci        Kit.  Sorun               İşlem
  27   10O45      -              A     Numara eşleşmiyor   [Öğrenci seç] [Hariç tut]
  63   10112      Öğrenci K-112  _     Kitapçık boş        [A v]
  88   10207      Öğrenci K-207  B     Satır 140 ile aynı  [Karşılaştır]
 201   10300      Öğrenci K-300  A     Tüm cevaplar boş    (uyarı)

Gerekçe (zorunlu) [______________]        [Satırı kaydet]
                                     [Kontrolü tamamla - kapalı]
```

- Her çözüm satır satır ve gerekçeyle kaydedilir; yarıda bırakılırsa çözülenler korunur (REQ-SNV-08, 13).
- Yeniden yükleme çift sonuç üretmez. Önce "eklenecek / değişecek / aynı kalacak" sayıları gösterilir. Elle yapılmış düzeltmeler, ÖDS açıkça onaylamadan ezilmez [TV-05].
- Biçime uymayan satır numarasıyla listelenir.
- "Katılım" sekmesinde girdi / geç / girmedi listesi vardır; "geç" burada işaretlenir. Girmeyene net yazılmaz (REQ-SNV-10, 11). TYT'ye herkes, AYT/YDT'ye alanı uyan öğrenciler beklenir [K1-9].
- Kontrol edildikten sonra yapılan yükleme durumu "Yüklendi"ye döndürür [TV-06].
- Sistemde kaydı olmayan kişinin satırı "Hariç tut" ile kapatılır [K1-9]. Gerekçe zorunludur; boşsa kaydedilmez. Satır silinmez, sonuç üretmez ve katılım, ortalama, sıralamaya girmez.
- "Hariç tutulan" süzgecinde satır, gerekçe, kullanıcı ve zaman görünür; yayından önce "Geri al" ile satır yeniden çözülecekler listesine döner. İşlem denetime yazılır.
- Hariç tutulan satır "Kontrolü tamamla"yı engellemez; aynı dosya yeniden yüklenince hariç kalır [TV-05].

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Yükleme | Anahtar yoksa "Önce cevap anahtarını kaydedin"; biçim yoksa "Biçim tanımlayın" | İlerleme; sayfadan çıkılsa da sonuç listede görünür | Dosya türü/biçimi uymuyor; kayıt oluşmaz | ÖDS yönetir, KY görür, diğerleri erişemez |
| Kontrol listesi | "Çözülecek satır yok"; "Kontrolü tamamla" açık | Satır bazında kaydediliyor göstergesi | Hata satırda kalır, seçim korunur; başkası değiştirdiyse güncel değer gösterilir | Aynı |
| Biçim tanımı | "Tanım yok"; yeni tanım | Önizleme iskeleti | Çakışan veya eksik alan aralığı alanında gösterilir | Aynı |

## 6. Yayınlama ve düzeltme (ÖDS)

İlgili: REQ-SNV-12..14, 16; REQ-ANL-11; HK-SNV-04, 05

```
Yayın özeti · Deneme 3                  Durum: Kontrol edildi
Katılan 409 · Geç 4 · Girmedi 11 · Tümü boş 1 · Hariç tutulan satır 0
Kazanımsız soru 0 · İptal soru 0
[Madde analizi (önizleme)]
Yayınlanınca öğrenciler sonucu görür. Geri çekilemez;
yalnız düzeltilebilir.                  [Vazgeç] [Yayınla]
```

Geri çekme yoktur [K1-3]. Önizlemedeki "anahtarı kontrol edin" uyarıları yayını engellemez.

Yayından sonra "Düzeltme" üç işlem sunar:

| İşlem | Adımlar |
|---|---|
| Öğrenci sonucu (eşleşme, kitapçık, geç) | Satırı seç → yeni değer → gerekçe → eski/yeni net → onayla |
| Anahtar düzelt veya soru iptal et | Soru seç → yeni cevap / iptal → gerekçe → etkilenen öğrenci sayısı [TV-07] → onayla |
| Geç gelen form ekle | Dosya veya tek satır → kontrol → gerekçe → onayla |

Geçmiş sekmesi: kullanıcı, zaman, gerekçe, eski ve yeni değer. Durum "Düzeltildi" olur.

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Yayın özeti | Sonuç yoksa "Aktarım yapılmadı" | "Yayınlanıyor, hesaplanıyor"; düğme kilitli | Yayın tamamlanmazsa durum değişmez, neden gösterilir | Yalnız ÖDS yayınlar |
| Düzeltme | Geçmiş için "Düzeltme yapılmadı" | "Yeniden hesaplanıyor" | Gerekçe boşsa reddedilir; çakışmada güncel değer gösterilir, giriş korunur | Yalnız ÖDS; KY geçmişi görür |

## 7. Öğrenci karnesi (telefon ve baskı)

İlgili: REQ-RPR-01, 03, 04; REQ-ANL-01..07; HK-RPR-01, HK-ANL-01..03

Akış: Karnem → deneme listesi (yeniden eskiye) → karne. Sıra: kendi sonucu, değişim, çalışılacak konular, ayrıntı, en sonda grup.

```
< Deneme 3 · TYT · 12.12.2026
-----------------------------------
Netin  68,50
Önceki TYT denemene göre +4,25
Denemelerin zorlukları farklı olabilir.
-----------------------------------
ÇALIŞACAĞIN KONULAR
1 Problemler        %25 (2/8 doğru)
2 Hücre             %33 (1/3)
3 Paragraf          %50 (6/12)
[Tüm konular]
-----------------------------------
TESTLER            D   Y   B    Net
Türkçe            30   8   2  28,00
Sosyal            12   4   4  11,00
Matematik         20   6  14  18,50
Fen               12   4   4  11,00
[Ders ayrıntısı]
-----------------------------------
GELİŞİMİN   [Grafik | Tablo]
(TYT net çizgisi)
-----------------------------------
TAHMİNİ PUAN  312,450
Katsayı: 2026, "kaynak adı"
ÖSYM puanı değildir.
HEDEF: (bölüm adı), 340,000 (yıl, kaynak)
Son 3 deneme ort.: 305,200
Hedefe kalan tahmini puan: 34,800
-----------------------------------
GRUPTAKİ YERİN            [Göster]
Şube   7 / 28    ort. 61,20
Kurum 84 / 409   ort. 58,75
-----------------------------------
[PDF] [Excel] [Yazdır]
```

Kurallar:

- Konu listesi: en az 3 sorulu düğümler, başarı yüzdesi düşükten yükseğe, ilk 5 [TV-08]. Azı "yetersiz veri" olarak tüm listede görünür. Not: "Henüz işlenmemiş konular da burada görünebilir."
- Grup bölümü ekranda kapalı gelir, baskıda açıktır [TV-09]. Başka öğrencinin adı veya sonucu yoktur.
- n < 10 ise ilgili değer sunucudan gelmez. Kurum ile şube farkı 1-9 ise çıkarımı önlemek için şube istatistiği de gelmez [K1-4]. "Grup küçük olduğu için gösterilmiyor" yazar (REQ-ANL-05, istatistik Bölüm 14).
- Sıra ve ortalamaya geç katılanlar dahildir; mezun ve son sınıf birliktedir. AYT'de sıra ve ortalama puan türüne göredir [K1-2].
- Çift işaret yanlış sayılır. İptal soru hesaptan çıkar; tahmini puanda net ölçeklenir ve karnede bu belirtilir [K1-4].
- Soru bazında "cevaplarım" ekranı MVP dışıdır (sonraki sürüm) [K1-10].
- Girmedi: "Bu denemeye girmedin". Sıfır net, konu ve sıra gösterilmez.
- Uyarılar: "Geç katıldı", "Sonuç güncellendi (tarih)", "Bu denemede N soru iptal edildi".
- Katsayı yoksa "Hesaplanamadı: katsayı tanımlı değil". Hedef veya hedef verisi yoksa neden yazılır. Hedef yılı ile katsayı yılı farklıysa uyarı gösterilir. Fark sıfır veya altıysa "Hedef düzeyinde veya üzerinde".

Grafikler (her birinde "Tablo" düğmesi; renk tek başına anlam taşımaz; değerler etiketlidir):

| Soru | Grafik | Tablo sütunları |
|---|---|---|
| Netim nasıl değişiyor? | Aynı türde tarih sıralı çizgi; girilmeyen deneme nokta veya sıfır olmaz, "arada girilmeyen deneme var" notu | Deneme, tarih, D, Y, B, net, fark |
| Bu denemede derslerim nasıl? | Ders başına yatay yığılmış çubuk (D/Y/B, desenli) | Ders, D, Y, B, net |
| Neye çalışmalıyım? | Sıralı yatay çubuk (%), yanında soru sayısı | Konu/kazanım, D, Y, B, soru, % |
| Hedefime ne kadar kaldı? | Hedef çizgili tek çubuk | Hedef, güncel, fark, yıl, kaynak |

Telefon: 360 px genişlikte tek sütun, yatay kaydırma yok; dar tablolarda ders adı kısalmaz, alt satıra geçer.

Baskı (A4 dikey): menü ve düğmeler gizlenir; başlıkta ad, numara, şube, deneme, tarih; tüm konular ve tablolar açık; bölüm ortadan bölünmez, tablo başlığı sayfada yinelenir; siyah beyaz okunur. PDF aynı düzeni, Excel aynı değerleri verir. Gizleme ve yetki aynen uygulanır; görüntüleme ve dışa aktarma denetime yazılır (REQ-DEN-02).

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Karne listesi | "Yayınlanmış sonucun yok" | Kart iskeleti | Yeniden dene | Yalnız kendi listesi |
| Karne | Bölüm bazında: tek denemede "Gelişim için en az iki deneme gerekir"; kazanım yoksa "Konu analizi yok" | Özet önce, bölümler iskelet | Bölüm hatası diğer bölümleri gizlemez; dışa aktarma hatasında karne kalır | Başkasının veya yayınlanmamış karne: veri dönmez |

Personel aynı karneyi öğrenci kaydından açar; kapsam 1. bölümdeki gibidir (REH sorumlu olduğu öğrenci, ÖĞT kendi dersi).

## 8. Öğrenci içe aktarma (KY)

İlgili: REQ-OGR-01, 02, 04..08; REQ-KIM-05; HK-OGR-01

Akış: Öğrenciler → İçe aktar → şablon / dosya seç → önizleme → onay → sonuç raporu. Hesapları sonra SY açar.

```
İçe aktarma önizlemesi                   Henüz kayıt oluşmadı
100 satır · Yeni 97 · Zaten kayıtlı 0 · Hatalı 3
[x] Yalnız hatalılar

Satır  No      Ad Soyad      Tür      Şube   Durum
  12   -       Öğrenci K-12  Son sınıf 12-A  ! Numara eksik
  47   10047   Öğrenci K-47  Son sınıf 12-Z  ! Şube tanımlı değil
  81   10081   Öğrenci K-81  Misafir   12-B  ! Tür geçersiz

[Hata raporunu indir] [Dosyayı yeniden yükle]  [97 kaydı aktar]
```

- Hatalı satır atlanır, geçerliler onayla kaydedilir. Aynı numara dosyada iki kezse iki satır da hatalıdır.
- Önizleme taslak olarak korunur; sayfa yenilense de kaybolmaz.
- Kayıtlı numaranın bilgisi dosyada farklıysa satır "Farklı" olarak gösterilir, güncellenmez [K1-9]. Değişiklik öğrenci ekranından yapılır.
- Sonuç raporu: eklenen, değişmeyen, atlanan satırlar ve nedenleri.

| Ekran | Boş | Yükleniyor | Hata | Yetkisiz |
|---|---|---|---|---|
| Dosya seçimi | Şablon ve yükleme alanı; şube tanımlı değilse "Önce şube tanımlayın" | "Dosya okunuyor" | Okunamayan dosya, eksik sütun, boş dosya | KY dışında yok |
| Önizleme | Geçerli satır yoksa "Aktar" kapalı | "Aktarılıyor"; düğme kilitli | Aktarım başarısızsa önizleme kalır; yeniden deneme çift kayıt üretmez | Aynı |
| Sonuç raporu | Yeni kayıt yoksa "Değişiklik yapılmadı" | İskelet | Rapor alınamazsa yeniden dene | Aynı |

## 9. Tasarım varsayımları

| No | Varsayım |
|---|---|
| TV-01 | Deneme tanımı, anahtar ve içe aktarma önizlemesi sunucuda taslak olarak saklanır. Saklama süresi mimaride belirlenir. |
| TV-02 | Sonucu olan denemede tür ve kitapçık listesi değiştirilemez. |
| TV-03 | Anahtar satırları Excel yüklemesinden sonra ekranda düzeltilebilir. REQ-SNV-03 yalnız yüklemeyi söyler. |
| TV-04 | Kitapçık sıraları anahtar dosyasında ayrı sütunlardır. |
| TV-05 | Yeniden yükleme, elle düzeltmeyi onaysız ezmez. |
| TV-06 | Kontrol sonrası yükleme durumu "Yüklendi"ye döndürür. |
| TV-07 | Düzeltme onayından önce etki özeti gösterilir. |
| TV-08 | Karnede öncelikli konu sayısı 5'tir. |
| TV-09 | Grup bölümü ekranda kapalı başlar. |

## 10. Kararlar ve açık sorular

Önceki AS-01..AS-04 K1 ile kapandı:

| No | Karar |
|---|---|
| AS-01 | Kayıtsız satır gerekçeyle hariç tutulur [K1-9]. |
| AS-02 | Yeniden içe aktarma öğrenci bilgisini güncellemez [K1-9]. |
| AS-03 | TYT'ye herkes, AYT/YDT'ye alanı uyan beklenir [K1-9]. |
| AS-04 | Soru bazında "cevaplarım" ekranı MVP dışı, sonraki sürüm [K1-10]. |

Açık sorular:

| No | Soru | Öneri (taslakta uygulanan) |
|---|---|---|
| AS-05 | B-01, TOTP'yi SY, KY, ÖDS için zorunlu, REH/ÖĞT için ayarlanabilir önerir; K1-7 "personel için TOTP" der. REH/ÖĞT için de zorunlu mu? | Tüm personele zorunlu |
| AS-06 | B-04 öğrenciye anahtarın ÖDS'nin açtığı tarihten sonra gösterileceğini söyler. "Cevaplarım" MVP dışıyken öğrencinin yalnız anahtarı göreceği bir ekran MVP'de olacak mı? | Tarih alanı tutulur; öğrenci ekranı çizilmedi |
