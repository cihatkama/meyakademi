# Durum

Son güncelleme: 16.12.2026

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

## Devam notu (16.12.2026)
K2 onaylandı. 5 saatlik kullanım limiti %86 olduğu için işlemler duraklatıldı.
Ürün sahibi talimatı: limit yenilenince onay beklemeden devam et; limit dolmaya
yaklaşınca yine duraklat. K4 ve K5 onay kapıları geçerlidir.
Sıradaki adımlar:
1. K2 kararlarını belgelere işlet (is-analisti, sistem-analisti, yazilim-mimari, ux-tasarimcisi, guvenlik-kvkk-uzmani, qa-takim-lideri) ve commit et.
2. A3 iskeleti: backend ve deploy; arayüz ve uçtan uca test için Node.js gerekli.

Ortam (16.12.2026 22:1x): Docker 29.9.2 çalışıyor. mcr.microsoft.com/mssql/server:2025-latest
indirildi. Ürün sahibi, imaj indirmeyi ve geliştirme ortamı için SQL Server EULA
kabulünü (ACCEPT_EULA=Y, Developer sürümü) onayladı. Canlı ortam için geçerli değil.
Node.js hâlâ yok.
