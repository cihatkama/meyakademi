# İzlenebilirlik tablosu

A2-04 · 16.12.2026 · Strateji: `test-stratejisi.md`. Ölçütler: `docs/10-analiz/kullanici-hikayeleri.md`.

- **Tür:** B birim, E entegrasyon, M mimari, S sözleşme, U uçtan uca, Y yük, G güvenlik, İ inceleme veya tatbikat. Tür, planlanan testtir.
- **Aşama:** ölçütlerin tümünün sınanabileceği en erken aşama. Daha erken sınanabilen ölçüt o aşamada test edilir.
- **Durum:** `Yok` (test yazılmadı), `Kısmi`, `Geçti`, `Kaldı`. `Yok` ve `Kısmi` karşılanmamış sayılır.
- Ölçüt sütununda `KIM-01#1-2`, `HK-KIM-01` hikâyesinin 1 ve 2 numaralı ölçütleridir.
- API'si olan her gereksinim ayrıca ortak S testine girer (OpenAPI karşılaştırması).

## Kimlik ve Yetki

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-KIM-01 | KIM-01#1-2 | E, U | A3 | Yok |
| REQ-KIM-02 | KIM-02#1 | B, E | A4.1 | Yok |
| REQ-KIM-03 | KIM-03#1, #5 | E, M, G | A4.4 | Yok |
| REQ-KIM-04 | KIM-03#2-4 | E, G | A4.4 | Yok |
| REQ-KIM-05 | KIM-02#2-3 | E | A4.2 | Yok |
| REQ-KIM-06 | KIM-01#3-4, #6 | B, E, G | A4.1 | Yok |
| REQ-KIM-07 | KIM-01#5; KIM-02#2 | E, U, G | A4.1 | Yok |
| REQ-KIM-08 | KIM-02#4 | E, U | A4.1 | Yok |
| REQ-KIM-09 | KIM-04#1-4 | E, U, G | A4.1 | Yok |
| REQ-KIM-10 | KIM-04#5-6 | B, E, G | A4.1 | Yok |

## Denetim

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-DEN-01 | DEN-01#1 | E, S | A4.2 | Yok |
| REQ-DEN-02 | DEN-01#2 | E | A4.4 | Yok |
| REQ-DEN-03 | DEN-01#3 | E, G | A4.1 | Yok |
| REQ-DEN-04 | DEN-02#1 | E, M (MT-13), G | A4.1 | Yok |
| REQ-DEN-05 | DEN-01#4-5 | E | A4.2 | Yok |
| REQ-DEN-06 | DEN-02#2 | E | A4.1 | Yok |
| REQ-DEN-07 | SNV-07#1 | E | A4.3 | Yok |
| REQ-DEN-08 | DEN-03#1-3 | B, E, S | A4.4 | Yok |
| REQ-DEN-09 | DEN-03#4-5 | E, G | A4.4 | Yok |

## Akademik Yapı

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-AKD-01 | AKD-01#1 | B, E | A4.2 | Yok |
| REQ-AKD-02 | AKD-01#3 | E | A4.2 | Yok |
| REQ-AKD-03 | AKD-01#2 | E | A4.2 | Yok |
| REQ-AKD-04 | AKD-01#3 | E | A4.3 | Yok |
| REQ-AKD-05 | AKD-02#1-2 | E | A4.4 | Yok |
| REQ-AKD-06 | AKD-03#1-2 | B, E | A4.3 | Yok |
| REQ-AKD-07 | AKD-03#3 | E | A4.2 | Yok |

## Öğrenci

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-OGR-01 | OGR-01#1, #6 | E, G | A4.2 | Yok |
| REQ-OGR-02 | OGR-01#1 | B, E | A4.2 | Yok |
| REQ-OGR-03 | OGR-03#1-2 | E | A4.2 | Yok |
| REQ-OGR-04 | OGR-01#1-2, #6 | B, E, U, G | A4.2 | Yok |
| REQ-OGR-05 | OGR-01#3-5 | E | A4.2 | Yok |
| REQ-OGR-06 | OGR-02#1 | E | A4.3 | Yok |
| REQ-OGR-07 | OGR-02#2-3 | E, S | A4.3 | Yok |
| REQ-OGR-08 | OGR-04#1-2 | E | A4.2 | Yok |
| REQ-OGR-09 | OGR-05#3 | E | A4.3 | Yok |
| REQ-OGR-10 | OGR-05#1-2 | E | A4.2 | Yok |

## Sınav ve Not

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-SNV-01 | SNV-01#1-2 | B, E | A4.3 | Yok |
| REQ-SNV-02 | SNV-01#1 | E, U | A4.3 | Yok |
| REQ-SNV-03 | SNV-01#3 | E, G | A4.3 | Yok |
| REQ-SNV-04 | SNV-01#4 | B | A4.3 | Yok |
| REQ-SNV-05 | SNV-02#1 | B, E, G | A4.3 | Yok |
| REQ-SNV-06 | SNV-02#2-3, #7-8 | E, U | A4.3 | Yok |
| REQ-SNV-07 | SNV-02#4 | E | A4.3 | Yok |
| REQ-SNV-08 | SNV-02#5-6 | E | A4.3 | Yok |
| REQ-SNV-09 | SNV-03#1, #3, #5 | B | A4.3 | Yok |
| REQ-SNV-10 | SNV-03#2 | B, E | A4.4 | Yok |
| REQ-SNV-11 | SNV-03#4 | B, E | A4.4 | Yok |
| REQ-SNV-12 | SNV-04#1-2, #6-7 | B, E, U, G | A4.4 | Yok |
| REQ-SNV-13 | SNV-04#3-4 | E, S | A4.3 | Yok |
| REQ-SNV-14 | SNV-05#1-3 | B, E, S | A4.4 | Yok |
| REQ-SNV-15 | SNV-06#1-4 | E | A4.3 | Yok |
| REQ-SNV-16 | SNV-04#5 | E | A4.4 | Yok |
| REQ-SNV-17 | SNV-01#5; SNV-07#2-5 | E, G | A4.3 | Yok |
| REQ-SNV-18 | SNV-03#6-7 | B, E | A4.3 | Yok |

## Analitik

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-ANL-01 | ANL-01#1 | B, E | A4.4 | Yok |
| REQ-ANL-02 | ANL-01#1-2 | B, E, U | A4.4 | Yok |
| REQ-ANL-03 | ANL-02#1-2, #5 | B, E, U | A4.4 | Yok |
| REQ-ANL-04 | ANL-03#1, #5-7 | B, E, G | A4.4 | Yok |
| REQ-ANL-05 | ANL-03#2-4 | B, E, G | A4.4 | Yok |
| REQ-ANL-06 | ANL-02#3-4 | B, E | A4.4 | Yok |
| REQ-ANL-07 | ANL-01#3 | B, E | A4.4 | Yok |
| REQ-ANL-08 | ANL-04#1-2 | B, E | A4.4 | Yok |
| REQ-ANL-09 | ANL-04#1 | B, E | A4.4 | Yok |
| REQ-ANL-10 | ANL-04#1 | B | A4.4 | Yok |
| REQ-ANL-11 | ANL-05#1-2 | E, S | A4.4 | Yok |

## Raporlama

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-RPR-01 | RPR-01#1-2 | U | A4.4 | Yok |
| REQ-RPR-02 | RPR-02#1 | E, U | A4.4 | Yok |
| REQ-RPR-03 | RPR-02#1 | E | A4.4 | Yok |
| REQ-RPR-04 | RPR-02#2-3 | E, G | A4.4 | Yok |
| REQ-RPR-05 | RPR-02#4 | B, E, G | A4.4 | Yok |

## Genel

| REQ | Ölçüt | Tür | Aşama | Durum |
|---|---|---|---|---|
| REQ-GNL-01 | GNL-01#1-2 | M, E, U, İ | A4.1 | Yok |
| REQ-GNL-02 | GNL-02#1 | M (MT-09), U, İ | A4.4 | Yok |
| REQ-GNL-03 | GNL-02#2 | Y | A5 | Yok |
| REQ-GNL-04 | GNL-02#3; GNL-03#5 | İ | A5 | Yok |
| REQ-GNL-05 | GNL-02#4 | U, İ | A4.4 | Yok |
| REQ-GNL-06 | GNL-02#5 | İ | A5 | Yok |
| REQ-GNL-07 | GNL-02#6 | E, G | A4.4 | Yok |
| REQ-GNL-08 | GNL-03#1-2 | G | A5 | Yok |
| REQ-GNL-09 | GNL-03#3-4 | İ | A5 | Yok |
| REQ-GNL-10 | GNL-03#6 | G, İ | A6 | Yok |

## Ölçütü eksik kalan gereksinim parçaları

Sistem analistinin ölçüt eklemesi gerekir. Eklenene kadar bu parçalar karşılanmamış sayılır; satır `Geçti` olamaz.

| REQ | Ölçütü olmayan parça |
|---|---|
| REQ-AKD-01 | Dönem tanımlama |
| REQ-KIM-08 | SY'nin parola sıfırlaması |
| REQ-DEN-05 | Kullanıcı ve işlem türüne göre süzme |
| REQ-ANL-05 | Eşiğin ayarlanabilmesi |

## Atlanan, devre dışı veya kararsız testler

Henüz test yoktur.
