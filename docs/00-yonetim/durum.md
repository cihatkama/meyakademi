# Durum

Son güncelleme: 17.12.2026

## Tamamlanan
- A0: git deposu (dal: chore/proje-kurulumu), CLAUDE.md, 23 ajan dosyası, klasör yapısı.

## Sıradaki adım
- K1 onaylandı. A2 (tasarım) belgeleri yazıldı ve commit edildi; K2 onayı bekleniyor (acik-sorular.md, K2-1..K2-10).
- Onaydan sonra: K2 kararlarının belgelere işlenmesi, izlenebilirlik ve veri envanteri güncellemesi.
- A3 öncesi: Node.js kurulumu, Docker Desktop çalışır durumda; A3 başında OpenAPI doğrulaması ve lisans kontrolü.
- İstatistik örnekleri doğrulandı (670 kontrol, 0 hata); doğrulama betiği kalıcı değil, testler A4.3-A4.4'te yazılacak.

## Ortam
- Var: .NET SDK 10.0.403, Docker 29.9.2, Docker Compose 5.6.1, sqlcmd.
- Node.js 26.15.0, npm 11.21.3 (17.12.2026).

## Devam notu (17.12.2026)
Limit kuralı: 5 saatlik limit dolmaya yaklaşınca duraklat, yenilenince onaysız devam et.
K4 ve K5 onay kapıları geçerlidir.

A3: geliştirme ortamı, backend ve arayüz iskeleti, CI tanımı, uçtan uca test yazıldı ve commit edildi.
Onaylar (ürün sahibi, 17.12.2026): SQL Server EULA geliştirme, test ve CI için; Node.js kurulumu;
typescript-eslint, @types/react, @types/react-dom.

K3 (17.12.2026): GEÇMEDİ. QA takım lideri: kaldı. Yazılım mimarı: koşullu geçti (koşul: CI'da yeşil koşu).
Eksikler: CI'da yeşil koşu (depo barındırma kararı gerekli). Sözleşme (S) testi ve MT-05, 09, 10,
11(b), 15, 16 sonradan yazıldı (mimar incelemesi bekliyor, K3 yeniden değerlendirilecek).
MT-06, 13, 14, 17 modül veya altyapı gerektiriyor (A4.1).
Mimar şartı: MT-05, 06, 11(b), 13-17 ilk modül PR'ı ile birleşmeli (A4.1 giriş koşulu).
Açık: gitleaks imajının indirilmesi; Dockerfile'lar; SQL Server imajının sürüme sabitlenmesi.
