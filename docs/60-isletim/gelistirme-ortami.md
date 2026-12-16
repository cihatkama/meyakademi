# Geliştirme ortamı kurulumu (SQL Server)

Yalnız geliştirme içindir. Uygulama imajı ve canlı kurulum bu belgede yoktur.

## Gerekenler

Docker Desktop (Linux konteyner), Docker Compose, Windows PowerShell ve `mcr.microsoft.com/mssql/server:2025-latest` imajı. Compose imajı kendiliğinden indirmez (`pull_policy: never`); yoksa lisans koşullarını inceleyip `docker pull` ile indirin.

## Kurulum

Komutlar depo kökünden, PowerShell'de çalıştırılır.

```powershell
# 1. deploy/.env üretir (rastgele parola). -AcceptEula, SQL Server EULA'sını kabul ettiğiniz anlamına gelir.
powershell -NoProfile -ExecutionPolicy Bypass -File deploy/scripts/New-DevEnv.ps1 -AcceptEula

# 2. SQL Server'ı başlatır ve sağlıklı olmasını bekler.
docker compose -f deploy/compose.dev.yml up -d --wait

# 3. MeyAkademi veri tabanını oluşturur (tekrar çalıştırılabilir).
docker compose -f deploy/compose.dev.yml exec -T mssql sh -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -I -f 65001 -v DbName=MeyAkademi -i /opt/mey/sql/init-database.sql'

# 4. Sürüm, harmanlama, uyumluluk düzeyi, RCSI ve İ/ı davranışını doğrular.
docker compose -f deploy/compose.dev.yml exec -T mssql sh -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -I -f 65001 -W -v DbName=MeyAkademi -i /opt/mey/sql/verify-database.sql'
```

Bağlantı: `127.0.0.1,1433`, veri tabanı `MeyAkademi`, `Encrypt=True;TrustServerCertificate=True`. `TrustServerCertificate` yalnız geliştirmede kullanılır (kendinden imzalı sertifika). Parola `deploy/.env` dosyasındadır; dosya git'e girmez.

## Günlük kullanım

- Durdurma: `docker compose -f deploy/compose.dev.yml stop`. Veriler `mey-akademi-dev_mssql-data` biriminde kalır.
- `docker compose ... down -v` ve `docker volume rm` veri tabanını siler; onaysız çalıştırmayın.
- `MSSQL_SA_PASSWORD` yalnız birim ilk oluşturulurken uygulanır. `.env` kaybolur veya parolası değişirse var olan birimdeki `sa` parolası değişmez.
- 1433 doluysa `.env` içinde `MSSQL_PORT` değerini değiştirin.

## Sürüm ve lisans

- Konteyner **Standard Developer** sürümüyle çalışır (`MSSQL_PID=DeveloperStandard`). Canlıdaki Standard ile aynı özellik sınırlarını hedefler.
- Developer sürümü ücretsizdir, **canlı ortamda veya gerçek veriyle iş amaçlı kullanılamaz**. Yalnız sentetik veri kullanın.
- Canlı ortam için Standard lisansı ve ayrı EULA onayı gerekir; geliştirme onayı canlıyı kapsamaz.

## Henüz yok

`sa` yalnız geliştirme yöneticisi hesabıdır; uygulama ve modül hesapları migration/veri tabanı çalışmasıyla eklenecektir. TLS vekili, Docker secrets, log ve ölçüm toplama, alarm, yedek planı ve canlı kurulum kılavuzu sonraki görevlerdedir.
