-- ADR-004 veri tabani ayarlari. Tekrar calistirilabilir; veri silmez.
-- Semalar ve tablolar migration ile olusturulur, burada degil.
SET NOCOUNT ON;

IF DB_ID(N'$(DbName)') IS NULL
    CREATE DATABASE [$(DbName)] COLLATE Latin1_General_100_CI_AS_SC;
GO
-- Var olan veri tabaninin harmanlamasi otomatik degistirilmez.
IF CONVERT(sysname, DATABASEPROPERTYEX(N'$(DbName)', 'Collation')) <> N'Latin1_General_100_CI_AS_SC'
    THROW 50001, 'Veri tabani harmanlamasi ADR-004 ile uyusmuyor.', 1;
GO
IF (SELECT compatibility_level FROM sys.databases WHERE name = N'$(DbName)') <> 170
    ALTER DATABASE [$(DbName)] SET COMPATIBILITY_LEVEL = 170;
GO
-- Acik baglanti varsa islemleri geri almak yerine hata verir.
IF (SELECT is_read_committed_snapshot_on FROM sys.databases WHERE name = N'$(DbName)') = 0
    ALTER DATABASE [$(DbName)] SET READ_COMMITTED_SNAPSHOT ON WITH NO_WAIT;
GO
