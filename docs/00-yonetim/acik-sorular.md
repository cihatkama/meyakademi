# Açık sorular

A0 soruları 16.12.2026 tarihinde yanıtlandı. "Öneri", yanıt "öneriler uygun" olursa esas alınacak varsayımdır.

| # | Soru | Öneri | Yanıt |
|---|---|---|---|
| 1 | Kurum örgün okul mu, kurs merkezi mi? Ders yazılı notları gerekiyor mu? | Örgün okul; yazılı notları MVP'de basit giriş olarak | Öneri onaylandı (16.12.2026) |
| 2 | Mezun öğrenci kayıt oluyor mu? | Evet, öğrenci türü olarak ayrılır | Öneri onaylandı (16.12.2026) |
| 3 | Optik okuyucunun markası ve çıktı biçimi nedir? Sentetik içerikli örnek dosya verilebilir mi? | Ayarlanabilir sabit genişlikli TXT ve CSV | Öneri onaylandı (16.12.2026) |
| 4 | Denemeler kurumda mı hazırlanıyor, yayınevinden mi alınıyor? Cevap anahtarı ve kazanım eşlemesi hangi biçimde geliyor? | Yayınevinden; anahtar Excel ile yüklenir | Öneri onaylandı (16.12.2026) |
| 5 | SQL Server lisansı var mı, hangi sürüm? Sunucu Linux mu, Windows mu? | Standard, Docker Compose (Linux konteyner) | Öneri onaylandı (16.12.2026) |
| 6 | Öğrenci, personel ve eşzamanlı kullanıcı sayısı nedir? | 1.000 öğrenci, 80 personel, 500 eşzamanlı | Öneri onaylandı (16.12.2026) |
| 7 | Arayüz React + TypeScript mi, Blazor mu? | React + TypeScript | Öneri onaylandı (16.12.2026) |
| 8 | Tahmini puan ve hedefe uzaklık ilk sürümde gerekli mi? Katsayıları kim girecek? | Gerekli; ölçme-değerlendirme sorumlusu girer | Öneri onaylandı (16.12.2026) |
| 9 | Mevcut sistemlerden veri aktarımı gerekiyor mu? | Yalnızca Excel ile öğrenci listesi | Öneri onaylandı (16.12.2026) |
| 10 | Kurum hesabıyla tek oturum (Microsoft veya Google) istenecek mi? | MVP'de hayır; sonradan eklenebilir | Öneri onaylandı (16.12.2026) |

Takipte: optik okuyucu markası ve gerçek dosya biçimi henüz bilinmiyor. Deneme modülünden önce gerekli.

## K1 kararları (A1 sonu)

Ayrıntı: docs/10-analiz, docs/30-tasarim, docs/50-guvenlik. Onaylanınca analist belgelere işler.

| # | Karar | Öneri | Yanıt |
|---|---|---|---|
| K1-1 | Örgün okul mezun öğrenci kaydedebilir mi? (D-01) | Kurum veya hukukçuyla teyit; teyide kadar gerçek mezun verisi alınmaz, modele kurum birimi boyutu eklenir | Onaylandı (16.12.2026) |
| K1-2 | Sıralama kuralları (S-01, S-02, S-03) | Geç katılan dahil; mezun ve son sınıf birlikte, türe göre süzme; AYT puan türüne göre | Onaylandı (16.12.2026) |
| K1-3 | Yayınlanan sonuç ve ayrılan öğrenci (S-04, S-05) | Sonuç geri çekilmez, düzeltilir; ayrılanın hesabı hemen kapanır | Onaylandı (16.12.2026) |
| K1-4 | Hesap kuralları | Çift işaret yanlış; iptal soru hesaptan çıkar, tahmini puanda net ölçeklenir; çıkarımı önlemek için şube istatistiği de gizlenir | Onaylandı (16.12.2026) |
| K1-5 | Yüksek güvenlik bulguları (B-01, B-03, B-04, B-05, B-06) ve toplu hesap kilitlenmesi (B-02) gereksinimlere işlensin mi? | Evet | Onaylandı (16.12.2026) |
| K1-6 | T.C. kimlik no, doğum tarihi, iletişim bilgisi (D-10) | İlk sürümde işlenmez | Onaylandı (16.12.2026) |
| K1-7 | Erişim (S-G1, S-G2, S-G3, S-G5) | İnternetten erişim; kurum yöneticisi sınav öncesi anahtarı görmez; öğretmen ve rehber yayından önce sonuç görmez; personel için TOTP | Onaylandı (16.12.2026) |
| K1-8 | Yedek yeri (S-G4) | Şifreli, bir kopyası kurum dışında | Onaylandı (16.12.2026) |
| K1-9 | Optik ve içe aktarma (AS-01, AS-02, AS-03) | Kayıtsız satır gerekçeyle hariç tutulur; yeniden içe aktarma öğrenci bilgisini güncellemez; TYT'ye herkes, AYT/YDT'ye alanı uyan beklenir | Onaylandı (16.12.2026) |
| K1-10 | Öğrencinin soru bazında cevaplarını görmesi (AS-04) | Sonraki sürüm | Onaylandı (16.12.2026) |

Hukukçuya iletilecek: H-01..H-11 (docs/50-guvenlik). Doğrulanacak mevzuat ve ÖSYM maddeleri: D-01..D-11 (docs/10-analiz/gereksinimler.md).

## K2'de karara bağlanacaklar

| # | Konu | Geçici varsayım | Yanıt |
|---|---|---|---|
| K2-1 | Öğretmen ve rehber için TOTP kapatılabilir mi? (AS-05, V-10) | Zorunlu, kapatılamaz (güvenlik önerisi; V-10 güncellenir) | Onaylandı (16.12.2026) |
| K2-2 | Öğrenciye yalnız cevap anahtarını gösteren ekran ilk sürümde olacak mı? (AS-06) | Ayrı ekran ilk sürümde yok | Onaylandı (16.12.2026) |
| K2-3 | Anonimleştirmede değiştirilemez denetim kaydındaki eski/yeni değerler ne olacak? | Kişisel değerler ayrı tabloda tutulup anonimleştirmede silinir (ADR-007); hukukçu onaylayacak | Onaylandı (16.12.2026) |
| K2-4 | Yayından sonra eklenen öğrencinin anahtarı görmüş olma riski | Risk kabul edilir, kayıt karnede işaretlenir | Onaylandı (16.12.2026) |
| K2-5 | Öğrenci kendi alanı dışındaki puan türünde de puan ve sıra alsın mı? (A-1, REQ-OGR-03 ile ilişkili) | Hayır: yalnız TYT ve alanının puan türü | Onaylandı (16.12.2026) |
| K2-6 | Dil alanı öğrencisi AYT'ye girerse sıralanır mı? (A-2) | Hayır | Onaylandı (16.12.2026) |
| K2-7 | Personel türe göre süzünce sıra yeniden numaralanır mı? (A-3) | Hayır | Onaylandı (16.12.2026) |
| K2-8 | Geçici parola listesini sistem yöneticisi dağıtırsa öğrenci adı ve numarasını görür (V-02 ile V-06/B-09 çelişkisi) | Öğrenci hesabı açma ve parola sıfırlama kurum yöneticisine geçer; sistem yöneticisi yalnız personel hesaplarını yönetir | Onaylandı (16.12.2026) |
| K2-9 | Kurumun alan adı ve sertifika kaynağı; kurum dışı yedeğin hedefi (H-06) | Bilgi bekleniyor, A3'ü engellemez | Bilgi bekleniyor |
| K2-10 | Sistem yöneticisi rol atayarak veya parola sıfırlayarak öğrenci verisine dolaylı erişebiliyor (M-01, yüksek) | Öğrenci verisi gören rollerin atanması ve sıfırlamaları iki kişi onayıyla (sistem yöneticisi ister, kurum yöneticisi onaylar) | Onaylandı (16.12.2026) |

## A4.1 (Kimlik) öncesi kapanacaklar

- REQ-KIM-11: onaylanan personel sıfırlamasında geçici parolayı kim görür? (Öneri: yalnız onaylayan kurum yöneticisi; sistem yöneticisi görmez.)
- Tek kurum yöneticisi varken kendi sıfırlaması ve ilk atama nasıl onaylanır?
- Pasif hesabın yeniden açılması iki kişi onayına tabi mi?
- K2-4 işareti öğrenciye de gösterilsin mi? (Taslak: yalnız personel.)
- API, mimari ve ekran akışları REQ-KIM-11 ve K2-8'e göre güncellenecek (students.yaml'da "K2-8 açık" notu duruyor).
