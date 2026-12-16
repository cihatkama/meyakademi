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
- Eksik: Node.js (React arayüzü için A3'ten önce gerekli).

## Devam notu (16.12.2026, gece)
Limit kuralı: 5 saatlik limit dolmaya yaklaşınca duraklat, yenilenince onaysız devam et.
K4 ve K5 onay kapıları geçerlidir.

A3 tamamlanan: geliştirme ortamı (SQL Server konteyneri), backend iskeleti, mimar incelemesi
ve düzeltmeleri (düzeltmelerin ikinci incelemesi yapılmadı).
CI tanımı yazıldı (.github/workflows/ci.yml, deploy/pipeline, docs/60-isletim/ci.md); yerelde sır
taraması dışındaki adımlar geçti, 52/52 test. Hiçbir CI sunucusunda çalışmadı (uzak depo yok).
A3 kalan: arayüz iskeleti ve uçtan uca test (Node.js gerekli), örnek uçtan uca akış, CI'da yeşil
koşu, K3.
Açık: depo barındırma ve CI platformu; gitleaks imajının indirilmesi; Dockerfile'lar ve imaj
taraması aracı; SQL Server imajının sürüme sabitlenmesi.
Onay (17.12.2026, ürün sahibi): SQL Server EULA'sı geliştirme, test ve CI konteynerleri için
kabul edildi. Canlı ortam kapsam dışı.
