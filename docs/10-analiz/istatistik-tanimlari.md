# İstatistik tanımları

Sürüm 1.1 · 16.12.2026 · Görev A1-02, A1-07 · Durum: K1 kararları (K1-2, K1-4) işlendi; `[D]` maddeleri ve Bölüm 17'deki açık sorular bekliyor

Bu belge Analitik modülünün hesap kurallarını tanımlar. Örnek veri ve beklenen sonuçlar `docs/10-analiz/ornek-veri/` altındadır (Bölüm 16).

`[P]` işaretli değerler ayarlanabilir parametredir; koda gömülmez. `[D]` işaretli maddeler güncel ÖSYM kılavuzu veya kurum kararıyla doğrulanmalıdır.

## 1. Parametreler

| Parametre | Varsayılan | Açıklama |
|---|---|---|
| `WrongPenaltyDivisor` | 4 | Net = D − Y / bölen. Sınav yapısıyla birlikte saklanır. |
| `MultipleMarkPolicy` | `Wrong` | `Wrong` veya `Blank`. Varsayılan onaylı (K1-4); ÖSYM uygulamasıyla uyumu [D-02] |
| `CancelledQuestionPolicy` | `Exclude` | `Exclude` veya `CreditAll`. Varsayılan onaylı (K1-4); ÖSYM uygulamasıyla uyumu [D-03] |
| `ScaleForCancelledInScore` | açık | Yalnızca tahmini puanda iptal ölçeklemesi (Bölüm 8); onaylı (K1-4) |
| `MinGroupSize` | 10 | Öğrenciye gösterilen grup istatistiği için alt sınır |
| `MinItemAnalysisN` | 10 | Ayırt edicilik ve KR-20 için alt sınır |
| `LowDataWarningN` | 30 | Altında "az veri" uyarısı |
| `MinOutcomeQuestions` | 3 | Konu/kazanım yorumu için en az soru sayısı |
| `TargetWindow` | 3 | Hedefe uzaklıkta kullanılan son deneme sayısı |
| `UpperLowerRatio` | 0,27 | Üst/alt grup oranı |

Sınav yapısı (test, ders, soru sayısı, net kuralı, alan–puan türü eşlemesi, puan türünün kapsadığı testler, puan katsayıları) sınavla birlikte veri olarak saklanır. Geçmiş sınav kendi yapısı ve parametreleriyle hesaplanır.

## 2. Temel kavramlar ve dahil edilen kayıtlar

### 2.1 Soru sonucu

| Sonuç | Tanım |
|---|---|
| Doğru (D) | Tek işaret ve anahtarla aynı |
| Yanlış (Y) | Tek işaret ve anahtardan farklı. `MultipleMarkPolicy = Wrong` ise çift işaret de buraya girer. |
| Boş (B) | İşaret yok. `MultipleMarkPolicy = Blank` ise çift işaret de buraya girer. |

Kitapçıklar soru sırasına göre asıl soru numarasına eşlenir. Tüm hesaplar asıl soru numarasıyla yapılır. Seçenek sırasının kitapçıklar arasında değişmediği varsayılır.

### 2.2 Katılım

| Durum | Hesaba etkisi |
|---|---|
| Katıldı | Kapsamındaki testler hesaba girer. |
| Girmedi | Net, puan ve sıra **yoktur** (null; sıfır değildir). Hiçbir ortalama, sıralama, madde analizi veya gelişim hesabına girmez. Listelerde "Girmedi" yazar. |
| Geç katıldı | Katıldı gibi hesaplanır; ortalama, sıralama, madde analizi ve gelişime girer. Karnede "geç katıldı" notu gösterilir (K1-2, S-01; REQ-SNV-11). |
| Katıldı, her şey boş | Katılmış sayılır; net 0,00. Yayın öncesi kontrol listesinde gösterilir. |

Bir öğrencinin bir teste ilişkin sonucu şu durumda hesaba girer: öğrenci oturuma katılmıştır **ve** (test alanının kapsamındadır **veya** testte en az bir işaret vardır). AYT'de "alanın kapsamı", alanın puan türüne ait testlerdir (Bölüm 7.1). Böylece AYT'de sayısal öğrencisinin çözmediği sözel testler sıfır net olarak ortalamayı düşürmez.

Denemeye beklenen öğrenciler (REQ-SNV-18, K1-9): TYT için sınav tarihinde kayıtlı herkes; AYT ve YDT için sınav tarihinde kayıtlı ve alanı denemenin kapsamında olanlar. "Girmedi" bu listeye göre belirlenir. Kayıt tarihinden önceki denemeler "girmedi" sayılmaz.

### 2.3 Sonuç durumu

| Kullanım | Dahil edilen sonuçlar |
|---|---|
| Öğrenci, öğretmen, rehber ekranları ve raporlar | Yayınlandı, Düzeltildi (güncel değer) |
| Ölçme sorumlusunun yayın öncesi madde analizi | Kontrol edildi ("önizleme" etiketiyle) |

Eşleşmeyen öğrenci, eksik kitapçık türü ve çözülmemiş mükerrer kayıt hiçbir hesaba girmez. Bir öğrencinin bir denemede tek geçerli sonucu vardır.

Grup üyeliği **sınav tarihindeki** şubeye ve alana göre belirlenir. Sonradan şube değiştiren veya ayrılan öğrencinin eski sonuçları eski grubunda kalır. Mezun öğrenciler kurum grubuna dahildir.

### 2.4 Yeniden hesaplama

Anahtar düzeltmesi, soru iptali veya sonuç düzeltmesinde o denemenin tüm öğrenci, grup, sıralama, konu ve madde istatistikleri baştan hesaplanır. Bu denemeye dayanan gelişim ve hedefe uzaklık değerleri de güncellenir.

## 3. Yuvarlama

- Ara hesaplarda yuvarlama yapılmaz. Toplam, ortalama ve sapma yuvarlanmamış değerlerden hesaplanır.
- Yuvarlama yalnızca gösterimde (ve aşağıda belirtilen sıralama anahtarında) uygulanır.
- Kural: **yarım değerler sıfırdan uzağa** yuvarlanır (`MidpointRounding.AwayFromZero`). Örnek: 4,125 → 4,13; −0,125 → −0,13. .NET'in varsayılanı farklıdır (4,12 verir); açıkça belirtilmelidir.
- Net, D − Y/bölen için `decimal` kullanılır. Kaydedilirse en az 4 ondalık tutulur.

| Gösterge | Gösterim |
|---|---|
| D, Y, B, sıra, kişi sayısı | tam sayı |
| Net, ortalama, ortanca, standart sapma, net farkı | 2 ondalık |
| Tahmini puan, puan farkı | 3 ondalık |
| Başarı yüzdesi | 2 ondalık |
| p, r, D indisi, KR-20 | 2 ondalık |

Ekranda sayılar tr-TR biçimiyle (virgül) gösterilir. Örnek veri dosyaları nokta kullanır.

## 4. Net ve toplamlar

Ders için:

```
Net_ders = D_ders − Y_ders / WrongPenaltyDivisor
```

Test ve sınav toplamları:

```
D_test = Σ D_ders      Y_test = Σ Y_ders      B_test = Σ B_ders
Net_test  = Σ Net_ders
Net_sınav = Σ Net_test   (yalnızca Bölüm 2.2'ye göre hesaba giren testler)
```

- Her ders için `D + Y + B = geçerli soru sayısı` olmalıdır.
- Net negatif olabilir; sıfıra çekilmez.
- Boş soru neti etkilemez.
- Bölen 4'ten farklıysa gösterilen ders netlerinin toplamı gösterilen test netinden 0,01 sapabilir; esas olan yuvarlanmamış toplamdır.

**Yorum:** Net, o denemedeki başarıdır. Farklı soru sayılı veya iptalli denemelerde "net yüzdesi" (`Net / geçerli soru sayısı × 100`) yardımcı gösterge olarak verilebilir.

### 4.1 İptal soru

| Politika | Net ve D/Y/B | Madde, çeldirici, KR-20, konu/kazanım |
|---|---|---|
| `Exclude` (varsayılan) | Soru hiç sayılmaz; geçerli soru sayısı azalır. | Soru hariç |
| `CreditAll` | Katılan ve test kapsamındaki herkese doğru yazılır. | Soru hariç |

Raporlarda iptal edilen soru sayısı belirtilir.

## 5. Ortalama, ortanca, standart sapma

Grup: Bölüm 2'ye göre hesaba giren n öğrenci (şube veya kurum). AYT'de sınav toplamı, ders ve test netlerinin grup istatistikleri puan türü grubu içinde hesaplanır (Bölüm 7.1); farklı puan türlerinin netleri tek ortalamada birleştirilmez. Ders, test veya sınav neti ile tahmini puan için ayrı ayrı hesaplanır.

```
Ortalama  x̄ = Σ xᵢ / n
Ortanca     = sıralı listenin ortadaki değeri; n çiftse ortadaki iki değerin ortalaması
Std. sapma σ = √( Σ (xᵢ − x̄)² / n )
```

- **Evren standart sapması** (bölen n) kullanılır: hedef, denemeye giren grubun kendisini betimlemektir; örneklemden genelleme yapılmaz.
- n = 0 ise hiçbir değer üretilmez ("veri yok"). n = 1 ise ortalama ve ortanca verilir, σ "hesaplanamaz" olur.

**Yorum:** Ortanca uç değerlerden az etkilenir. σ büyüdükçe grup içi farklılık artar.

## 6. Net gelişimi

Kapsam: aynı öğrenci, **aynı sınav türü** (TYT, AYT, YDT ayrı), katıldığı ve yayınlanmış denemeler, sınav tarihine göre sıralı. AYT'de alan değişikliğinden önceki ve sonraki test toplamları karşılaştırılmaz; ortak testler ayrı ayrı izlenir.

```
Δ_k      = Net_k − Net_(önceki katıldığı deneme)
Δ_toplam = Net_son − Net_ilk
HO3_k    = son 3 katıldığı denemenin net ortalaması (3'ten az ise hesaplanmaz)
```

- Girmediği deneme atlanır, sıfır sayılmaz. Arada atlanan deneme varsa fark "arada girilmeyen deneme var" notuyla gösterilir.
- İlk denemede Δ yoktur. Tek deneme varsa Δ_toplam hesaplanmaz.

**Yorum:** Tek bir Δ, deneme zorluğundan etkilenir; eğilim için hareketli ortalama ve Bölüm 15'teki sınırlar birlikte okunmalıdır.

## 7. Sıralama ve eşitlik

- Kapsam: aynı denemede hesaba giren öğrenciler. **Kurum** ve **şube** sırası ayrı verilir.
- TYT: tek **genel** sıralama (alan ayrımı yok), toplam net (K1-2).
- AYT: **puan türüne göre** ayrı sıralama (K1-2); ayrıntı Bölüm 7.1. Puan türlerini birleştiren genel AYT sırası üretilmez.
- YDT: yalnızca DİL puan türüne girdiği için tek sıralama, toplam net.
- Test/ders bazında sıralama aynı kuralla (AYT'de puan türü grubu içinde) yapılabilir.
- Son sınıf ve mezun birlikte sıralanır (K1-2). Personel listede türe göre süzebilir; süzme sıra numarasını ve n'i değiştirmez, birlikte sıralamadaki değer gösterilir. Öğrenciye süzme açılmaz.
- Geç katılan sıralamaya girer (Bölüm 2.2).
- Tahmini puan sırası ayrı bir göstergedir; yalnızca aynı puan türü ve aynı katsayı seti içinde yapılır.
- Sıralama anahtarı: net için 4, puan için 3 ondalığa yuvarlanmış değer.

**Yöntem: standart yarışma sıralaması** (1, 2, 3, 3, 5):

```
sıra_i = 1 + (anahtarı i'ninkinden kesin büyük olan öğrenci sayısı)
```

- Eşit değerler aynı sırayı alır; ek eşitlik bozma ölçütü uygulanmaz.
- Personel listesinde eşitler kendi içinde ad soyada göre tr-TR sıralanır; bu sıra numarasını değiştirmez.
- Gösterim "sıra / n" biçimindedir. Girmeyenin sırası yoktur ve n'e dahil değildir.
- Öğrenci yalnızca kendi sırasını görür; n < `MinGroupSize` ise sırası da gizlenir (Bölüm 14).

**Yorum:** Kurum içi sıradır; Türkiye başarı sırasını göstermez.

### 7.1 Alan, puan türü ve AYT sıralaması

Alan öğrencinin kayıt bilgisidir (REQ-AKD-02); puan türü sınav sonucunun hangi testlerden hesaplandığını belirler. Gereksinimler ve K1 kararları aradaki eşlemeyi tanımlamaz. Aşağıdaki birebir eşleme **varsayımdır** (V-A1, Bölüm 17) ve veri olarak tutulur:

| Alan | Puan türü | Sıralamaya esas sınav | Puan türünün testleri [D-04] |
|---|---|---|---|
| Sayısal | SAY | AYT | Matematik, Fen Bilimleri |
| Eşit ağırlık | EA | AYT | Matematik, Türk Dili ve Edebiyatı–Sosyal Bilimler-1 |
| Sözel | SÖZ | AYT | Türk Dili ve Edebiyatı–Sosyal Bilimler-1, Sosyal Bilimler-2 |
| Dil | DİL | YDT | Yabancı Dil |

TYT puan türü her alandaki öğrenci için geçerlidir ve genel sıralamaya karşılık gelir. Test bileşimi ÖSYM kılavuzuyla doğrulanmadı [D-04]; koda gömülmez.

```
AYT_Net(i, PT) = Σ Net_test(i, t)      (t, PT puan türünün testleri)
Grup(PT)       = denemeye katılan ve sınav tarihindeki alanı PT'ye eşlenen öğrenciler
sıra(i, PT)    = 1 + (Grup(PT) içinde AYT_Net'i i'ninkinden kesin büyük olan sayısı)
```

- Kurum sırası `Grup(PT)` içinde, şube sırası aynı şubedeki `Grup(PT)` üyeleri arasında verilir; her biri kendi n'iyle gösterilir.
- Puan türünün testlerinden biri öğrenci tarafından boş bırakılmışsa o test 0 net sayılır. Puan türü dışındaki testlerdeki işaretler öğrencinin test sonucunda görünür (Bölüm 2.2) ama `AYT_Net`'e girmez ve öğrenciyi başka puan türünde sıralamaya sokmaz.
- Deneme bir puan türünün testlerinin tümünü içermiyorsa o puan türü için AYT sırası ve toplamı üretilmez; test bazında sonuçlar yine verilir.
- Hedef bölümün puan türü (REQ-OGR-03) alandan farklı olsa da sıralama grubunu değiştirmez.
- Tahmini puan sırası da aynı grupta yapılır (TYT puanında tüm katılanlar).

## 8. Tahmini puan

> Tahmini puan ÖSYM puanı değildir ve ÖSYM sonucu gibi sunulmaz. Her ekran, rapor ve dışa aktarmada "Tahmini" ibaresi, katsayı setinin **yılı** ve **kaynağı** gösterilir.

Bu belge gerçek katsayı **içermez**. Katsayıları ölçme-değerlendirme sorumlusu girer (açık sorular no. 8).

Katsayı seti: puan türü (TYT, SAY, EA, SÖZ, DİL; alanla ilişkisi Bölüm 7.1), yıl, kaynak (zorunlu metin), taban puan B, bileşen katsayıları cₜ (bileşen test veya ders olabilir), isteğe bağlı alt ve üst sınır, giren kullanıcı ve tarih.

```
net'ₜ = Netₜ × (Nₜ / N_geçerli,ₜ)      (ScaleForCancelledInScore açıksa; değilse net'ₜ = Netₜ)
TahminiPuan = B + Σ cₜ × net'ₜ
```

- Nₜ: bileşenin yapıdaki soru sayısı. Ölçekleme iptal soru yüzünden ulaşılabilir en yüksek puanın düşmesini önler. Yalnızca `Exclude` politikasında anlamlıdır.
- Alt/üst sınır tanımlıysa sonuç bu aralığa çekilir.
- SAY, EA, SÖZ ve DİL hem TYT hem AYT/YDT netlerini gerektirir. Hangi TYT denemesinin hangi AYT/YDT denemesiyle eşleştiği açıkça tanımlanır. Eşi yoksa veya öğrenci birine girmediyse puan **hesaplanmaz**; başka denemeden ya da sıfırdan doldurulmaz.
- Katsayı seti yoksa "katsayı tanımlı değil" gösterilir.
- Ortaöğretim başarı puanı ve yerleştirme puanı kapsam dışıdır.
- Puanın hesaplanması için en az net koşulu gibi resmî şartlar varsayılmamıştır [D].
- Katsayı seti değişirse eski puanlar yalnızca açık bir yeniden hesaplama işlemiyle değişir; her puan kullandığı set ile birlikte saklanır.

**Yorum ve sınır:** Sabit katsayılı toplam yaklaşık bir göstergedir. Resmî puanlar o yılın aday dağılımına göre standartlaştırılarak hesaplanır [D]; kurum denemesinden bu dağılım bilinemez.

## 9. Hedefe uzaklık

Hedef kaydı: puan türü, hedef puan, hedefin yılı ve kaynağı; isteğe bağlı test bazında hedef netler. Hedef bölümün taban puanı veriden gelir, koda gömülmez.

```
Güncel = aynı puan türünde puanı hesaplanabilen son TargetWindow (3) denemenin tahmini puan ortalaması
Uzaklık = HedefPuan − Güncel
```

- Uzaklık > 0: kalan puan. Uzaklık ≤ 0: "hedef düzeyinde veya üzerinde".
- 3'ten az deneme varsa mevcut olanlar kullanılır ve sayı gösterilir. Hiç yoksa hesaplanmaz.
- Farklı katsayı setiyle hesaplanmış puanlar aynı ortalamaya katılmaz; güncel setle hesaplananlar kullanılır.
- Hedef yılı ile katsayı yılı farklıysa uyarı gösterilir. Puan türü uyuşmuyorsa hesaplanmaz.
- Test hedef neti varsa `NetUzaklığı = HedefNet − son 3 denemenin ortalama neti`.
- Başarı sırası hedefi hesaplanmaz; kurum sırasından tahmin edilmez.

**Yorum:** "Hedefe kalan tahmini puan"dır; yerleşme olasılığı değildir.

## 10. Konu ve kazanım başarısı

Her soru bir veya daha çok kazanıma, her kazanım ağaçta bir konuya bağlıdır.

```
Öğrenci: Başarı(k) = D_k / S_k × 100
Grup:    Başarı(k) = Σ D_k / Σ S_k × 100
S_k = düğüm k altındaki geçerli (iptal olmayan) soruların sayısı; boş ve çift işaret dahil
```

- Net değil doğru oranı kullanılır; Y ve B sayıları ayrıca gösterilir.
- Üst düğümde alt yüzdeler ortalanmaz; altındaki **tekil** sorular sayılır. Aynı konuda iki kazanıma bağlı soru konuda bir kez sayılır.
- Birden çok deneme seçilirse D ve S toplanır, yüzdeler ortalanmaz.
- Girmeyen öğrencinin soruları D ve S'ye eklenmez.
- Toplam geçerli soru sayısı (öğrenci sayısıyla çarpılmadan) `MinOutcomeQuestions` altındaysa "yetersiz veri" gösterilir; bu düğüm güçlü/zayıf sıralamasına alınmaz.
- Kazanıma bağlanmamış soru nete girer, konu analizine girmez ve ölçme sorumlusuna uyarı olarak listelenir.

**Yorum:** Az soruya dayanan yüzde kesin yargı değildir; soru sayısı her zaman yanında gösterilir.

## 11. Madde güçlüğü ve ayırt edicilik

Ortak tanımlar: n = o testte hesaba giren öğrenci sayısı; xᵢⱼ = 1 (doğru), 0 (yanlış, boş, çift); Xᵢ = öğrencinin **testteki** doğru sayısı (net değil), yalnızca geçerli sorular. Analiz asıl soru numarasıyla, tüm kitapçıklar birleştirilerek yapılır.

### 11.1 Güçlük

```
pⱼ = (j sorusunu doğru yanıtlayan sayısı) / n
```

| p | Etiket |
|---|---|
| p < 0,20 | Çok zor |
| 0,20 ≤ p < 0,40 | Zor |
| 0,40 ≤ p < 0,60 | Orta |
| 0,60 ≤ p < 0,80 | Kolay |
| p ≥ 0,80 | Çok kolay |

Şans başarısı düzeltmesi uygulanmaz. p büyüdükçe soru **kolaylaşır**.

### 11.2 Ayırt edicilik

**Birincil ölçüt: düzeltilmiş nokta çift serili korelasyon** (madde ile kalan test puanı; tüm öğrencileri kullanır).

```
Rᵢⱼ = Xᵢ − xᵢⱼ
rⱼ  = Pearson(x.ⱼ , R.ⱼ)      (kovaryans ve varyanslarda bölen n)
```

**İkincil ölçüt: üst-alt grup indisi.**

```
g    = yuvarla(UpperLowerRatio × n)          (yarım sıfırdan uzağa)
Üst  = Xᵢ ≥ (büyükten g'inci puan) olan herkes
Alt  = Xᵢ ≤ (küçükten g'inci puan) olan herkes
DIⱼ  = Üst grupta doğru oranı − Alt grupta doğru oranı
```

Sınırdaki eşitlerin tümü gruba alınır; böylece sonuç kayıt sırasına bağlı olmaz. Grup büyüklükleri farklı olabileceği için oran kullanılır. İki grup aynı öğrenciyi içeriyorsa DI hesaplanmaz.

Hesaplanamayan durumlar: n < `MinItemAnalysisN`; x.ⱼ veya R.ⱼ varyansı 0 (r için). "Hesaplanamaz" gösterilir, 0 yazılmaz. n < `LowDataWarningN` ise "az veri" uyarısı eklenir.

| r (veya DI) | Etiket (kılavuz niteliğinde) |
|---|---|
| ≥ 0,40 | Çok iyi |
| 0,30 – < 0,40 | İyi |
| 0,20 – < 0,30 | Geliştirilmeli |
| 0 – < 0,20 | Zayıf |
| < 0 | Ters ayırt ediyor; anahtarı ve soruyu inceleyin |

Etiketler yuvarlanmamış değere göre verilir ve r'ye göre atanır.

## 12. Çeldirici analizi

Her geçerli soru için A–E seçenekleri, **boş** ve **çift işaret** ayrı satırda raporlanır (çift işaret, politika ne olursa olsun burada ayrı sayılır):

- İşaretleyen sayısı ve oranı (sayı / n)
- Üst grupta ve alt grupta oranı (Bölüm 11.2 grupları)
- Anahtar seçeneği ayrıca işaretlenir.

| Uyarı | Koşul (yalnızca anahtar dışı A–E) |
|---|---|
| İşlevsiz çeldirici | oran < 0,05 |
| Anahtarı kontrol edin | çeldiriciyi işaretleyen sayısı > anahtarı işaretleyen sayısı |
| Üst grubu çekiyor | üst grup oranı > alt grup oranı |

n < `MinItemAnalysisN` ise yalnızca sayılar verilir, uyarı üretilmez. Seçenek sayısı sınav yapısından gelir. Uyarılar otomatik düzeltme yapmaz; karar ölçme sorumlusunundur. Bu analiz öğrenciye gösterilmez.

## 13. Güvenirlik (KR-20)

Test bazında; puanlama 1/0 (boş, yanlış, çift = 0). Netle hesaplanmaz.

```
KR-20 = k / (k − 1) × ( 1 − Σ pⱼ qⱼ / σ²_X )
qⱼ = 1 − pⱼ
σ²_X = Σ (Xᵢ − X̄)² / n        (pⱼqⱼ ile tutarlı olması için bölen n)
```

k = testteki geçerli soru sayısı.

- k < 2, n < `MinItemAnalysisN` veya σ²_X = 0 ise hesaplanamaz.
- Negatif değer olduğu gibi raporlanır ve uyarı verilir (olası anahtar hatası).
- n < `LowDataWarningN` ise "az veri" uyarısı.

**Yorum:** Yaklaşık 0,70 ve üzeri grup düzeyinde kullanım için kabul edilebilir sayılır. Az sorulu testlerde düşük, süre baskısı olan ve sonu boş kalan testlerde yapay olarak yüksek çıkabilir. Ders düzeyinde (test içindeki parça) ayrıca raporlanmaz.

## 14. Küçük gruplar

Öğrenciye gösterilen grup istatistikleri (ortalama, ortanca, σ, başarı yüzdesi, sıra):

1. Hesaba giren kişi sayısı n < `MinGroupSize` (10) ise gizlenir. n, o gösterge için hesaba girenlerdir (girmeyenler sayılmaz).
2. **Fark yoluyla çıkarım (K1-4):** `n_kurum − n_şube` 1 ile `MinGroupSize − 1` (9) arasındaysa şube istatistiği de gizlenir; kurum istatistiği gösterilir. AYT'de her iki n de aynı puan türü grubundan alınır.
3. Gizlenen değer sunucudan hiç gönderilmez (ekran, PDF, Excel). "Grup küçük olduğu için gösterilmiyor" yazılır.
4. Öğrencinin kendi D/Y/B, net, puan ve konu başarısı her zaman gösterilir.

Personel görünümlerinde gizleme yoktur (yetki kuralları geçerlidir); n < 10 ise "küçük grup" uyarısı gösterilir. Öğrenciye en yüksek/en düşük değer gösterilmesi bu belgede tanımlanmamıştır.

## 15. Farklı zorluktaki denemeleri karşılaştırmanın sınırları

- İki denemedeki aynı net aynı başarı düzeyi demek değildir. Zorluk, yayınevi, konu dağılımı ve soru sayısı farklıdır.
- Net artışı kolay bir denemeden, düşüşü zor bir denemeden kaynaklanabilir.
- İlk sürümde test eşitleme (ortak maddeli eşitleme, madde tepki kuramı) **yapılmaz**. Hiçbir ekran netleri "eşitlenmiş" olarak sunmaz.
- Yardımcı bağlam olarak kurum ortalamasından fark `x − x̄` gösterilebilir; n ≥ 30 ise `z = (x − x̄)/σ` da verilebilir (σ = 0 ise hesaplanmaz). Bunlar da katılan grubun bileşimine bağlıdır; grup değiştiyse öğrencinin değişimi olarak yorumlanamaz.
- Konu henüz işlenmeden uygulanan denemedeki düşük başarı öğrenme eksikliği sayılmamalıdır.
- Gelişim grafiğinin yanında sabit bir not bulunur: "Denemelerin zorlukları farklı olabilir."

## 16. Örnek veri ve beklenen sonuçlar

Tümü sentetiktir. Katsayılar, hedefler ve puanlar **kurgusaldır**; ÖSYM ile ilgisi yoktur. Biçim: UTF-8, virgül ayraç, ondalık nokta. Cevap dizgisinde `-` boş, `*` çift işarettir.

| Girdi | İçerik |
|---|---|
| `sorular.csv` | 11 soru (2 ders), anahtar, iptal (soru 11), A/B kitapçık sırası, konu, kazanım |
| `cevaplar.csv` | 12 öğrenci (10 katıldı, 2 girmedi), şube, kitapçık, **kitapçık sırasıyla** cevaplar |
| `katsayilar.csv` | Kurgusal katsayı seti |
| `gelisim.csv` | Gelişim serisi (ana sınavdan bağımsız; netler ve puanlar girdi olarak verilmiştir) |
| `hedefler.csv` | Kurgusal hedefler |
| `ayt-siralama.csv` | AYT sıralama durumları (ana sınavdan bağımsız; test netleri girdi olarak verilmiştir; boş hücre: kapsam dışı ve işaretsiz) |

| Beklenen | İçerik |
|---|---|
| `beklenen-ogrenci.csv` | D/Y/B/net, toplamlar, puan, sıralar |
| `beklenen-grup.csv` | n, ortalama, ortanca, σ |
| `beklenen-madde.csv` | p, r, DI, etiketler |
| `beklenen-celdirici.csv` | Seçenek sayıları (tümü, üst, alt) ve uyarılar |
| `beklenen-test.csv` | KR-20 ve ara değerleri |
| `beklenen-kazanim.csv` | Kurum ve örnek öğrenci başarıları |
| `beklenen-gelisim.csv`, `beklenen-hedef.csv` | Gelişim ve hedefe uzaklık |
| `beklenen-gizleme.csv` | Küçük grup gizleme durumları |
| `beklenen-ayt-siralama.csv` | Puan türüne göre AYT neti, kurum ve şube sırası, n, ortalama (girdi: `ayt-siralama.csv`) |

Varsayılan parametreler geçerlidir. Sayılar Bölüm 3'e göre yuvarlanmıştır; `r` ve KR-20 testlerde hassaslık için 4 ondalıkla verilmiştir.

### 16.1 Elle hesap özeti

- Doğru sayıları (S01–S10): 9, 8, 7, 7, 6, 5, 4, 3, 2, 1. Toplam 52, X̄ = 5,2, σ²_X = 334/10 − 5,2² = 6,36.
- Soru doğru sayıları (1–10): 9, 8, 8, 7, 6, 5, 4, 3, 1, 1. Σpq = 1,74.
- KR-20 = 10/9 × (1 − 1,74/6,36) = 0,8071.
- Netler: 8,75; 7,75; 6,50; 6,50; 5,25; 4,00; 3,00; 2,00; 1,00; −1,00. Toplam 43,75; ortalama 4,375 → 4,38; ortanca 4,625 → 4,63; σ = √8,828125 = 2,97.
- Matematik neti: kareler toplamı 233,25; σ = √(23,325 − 4,15²) = √6,1025 = 2,47.
- Geometri neti: kareler toplamı 5,5625; σ = √(0,55625 − 0,225²) = √0,505625 = 0,71.
- Tahmini puan: ortalama 113,050; kare sapmalar toplamı 762,781; σ = √76,278 = 8,734.
- Girmeyen iki öğrenci yanlışlıkla sıfır sayılsaydı ortalama 3,65 çıkardı.
- S03 ve S04 eşittir: ikisi de 3. sıra, S05 5. sıra.
- Puan örneği (S01): 100 + 3 × 7 + 2 × (1,75 × 4/3) = 125,667.
- r örneği (soru 1): kov(x, X) = 51/10 − 0,9 × 5,2 = 0,42; kov(x, R) = 0,42 − 0,09 = 0,33; var(R) = 6,36 + 0,09 − 0,84 = 5,61; r = 0,33 / √(0,09 × 5,61) = 0,4644.
- Üst-alt grup: g = 3; 7 puanda eşitlik nedeniyle üst grup 4 (S01–S04), alt grup 3 kişidir (S08–S10).

AYT sıralama örneği (A01–A09, personel görünümü; öğrenci görünümünde n < 10 olduğu için sıra gizlenir):

- SAY: A03 (geç katıldı) 42,00 ile 1.; A01 ve A02 (mezun) 35,50 ile 2.; A04 18,25 ile 4. (n = 4, ortalama 131,25 / 4 = 32,81). A04'ün puan türü dışındaki 9,00 neti toplama girmez. A05 girmedi.
- EA: A06 38,00 ile 1., A07 26,00 ile 2. (ortalama 32,00). SÖZ: A08 41,75 ile 1.
- A09 (dil alanı) AYT'de işaretleme yapmış olsa da AYT sırası almaz.
- Mezunlar süzülse A02'nin sırası 2 / 4 olarak kalır.

### 16.2 Politika değişince beklenen fark

| Durum | Beklenen |
|---|---|
| `MultipleMarkPolicy = Blank` | S06: D 5, Y 3, B 2, net 4,25 |
| `CancelledQuestionPolicy = CreditAll` | S01: Geometri D 3, Y 1, B 0, net 2,75; toplam net 9,75. Madde analizi ve KR-20 değişmez. |

## 17. Açık konular

### Kapananlar

| Eski no | Konu | Sonuç |
|---|---|---|
| 1 | Çift işaretleme ve iptal soru varsayılanları | **Kapandı** (K1-4): çift işaret yanlış, iptal soru hesaptan çıkar. ÖSYM uygulamasıyla uyum doğrulaması açık: [D-02], [D-03] |
| 2 | İptal sorunun tahmini puanda ölçeklenmesi | **Kapandı** (K1-4): net ölçeklenir (Bölüm 8) |
| 5 | Kurum sıralamasında mezunlar | **Kapandı** (K1-2): birlikte sıralanır, personel türe göre süzer. [D-01] sonucu ayrı veri sorumlusu gerektirirse yeniden değerlendirilir |
| S-01 | Geç katılan sıralama ve ortalamaya girer mi | **Kapandı** (K1-2): girer |

### Açık olanlar

| No | Soru | Geçici varsayım |
|---|---|---|
| 3 | Katsayı seti ile hedef puanların değerleri, kaynağı ve yılı (girişi ÖDS yapar) | Yoksa "katsayı tanımlı değil" gösterilir |
| 4 | AYT/YDT denemesi hangi TYT denemesiyle eşleşecek? | Eşleşme deneme bazında elle tanımlanır (Bölüm 8) |
| A-1 | Alan ile puan türü birebir mi? Öğrenci alanı dışındaki bir puan türünde de (ör. hedefi farklı olan) AYT sırasına ve tahmini puana girmeli mi? | V-A1: birebir eşleme; sıralama ve tahmini puan yalnızca TYT ve alanın puan türünde. Bu durumda hedef puan türü farklıysa hedefe uzaklık hesaplanmaz |
| A-2 | Dil alanı öğrencisi AYT'ye de girerse sıralanacak mı? | Sıralanmaz; test sonuçları gösterilir |
| A-3 | Personel türe göre süzdüğünde sıra, süzülen grup içinde yeniden mi numaralanmalı? | Yeniden numaralanmaz |
