# Proje kuralları

## Ürün
Lise son sınıf üniversite hazırlık kurumu bilgi sistemi. Modüler monolit.
Süreç docs/surec-tanimi.md dosyasında.

## Teknoloji
- .NET 10 LTS, ASP.NET Core Web API, Entity Framework Core, Microsoft SQL Server 2025.
- Arayüz React + TypeScript. Testler xUnit, Testcontainers (SQL Server), Playwright.
- Modül başına bir proje grubu, bir DbContext ve bir SQL Server şeması.
- Nullable açık, uyarılar hata sayılır. G/Ç işlemleri async ve CancellationToken ile.
- Yeni NuGet paketinin lisansını kontrol et; bazı yaygın paketler ticari lisansa geçti.
- Kültüre bağlı dönüşümlerde kültürü açıkça belirt: kod değerleri için invariant,
  kullanıcı metinleri için tr-TR.

## Çalışma kuralları
- Görev tanımındaki YAZMA ALANI dışına yazma.
- Başlamadan önce GİRDİLER dosyalarını ve ilgili ADR'leri oku.
- Gereksinim uydurma. Belirsizliği AÇIK SORULAR'da bildir; küçük konularda
  varsayımını yaz ve devam et.
- Çalıştırmadığın komutu veya testi başarılı gösterme.
- git komutlarıyla commit, push veya branch işlemi yapma (proje yöneticisi hariç).
- Kurulu olmayan yeni bir kütüphane gerekiyorsa gerekçesiyle iste.
- Teslimde DURUM, ÇIKTILAR, DOĞRULAMA, VARSAYIMLAR, AÇIK SORULAR raporunu ver.

## Mimari kuralları
- Her modülün kendi veri tabanı şeması vardır. Başka modülün tablosuna erişme.
- Modüller arası iletişim yalnızca yayımlanmış arayüzler ve olaylar üzerinden olur.
- Her uç noktada yetki kontrolü sunucu tarafında yapılır. Varsayılan erişim yok.
- Kayıt düzeyi yetki (hangi öğretmen, hangi şube) sorguda uygulanır.
- Kişisel veri log, hata mesajı ve URL'ye yazılmaz.
- Sırlar depoya yazılmaz.

## Kod kuralları
- Kod adları İngilizce, kullanıcıya görünen metinler Türkçe ve kaynak dosyasında.
- Her davranış değişikliği testiyle birlikte gelir.
- Veri tabanı değişikliği yalnızca migration ile yapılır.

## Veri koruma
- Gerçek öğrenci verisini depoya, teste veya ajan bağlamına alma. Sentetik veri kullan.
