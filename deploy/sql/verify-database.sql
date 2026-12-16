-- Salt okunur dogrulama; yalniz tempdb'de gecici tablo kullanir.
SET NOCOUNT ON;
SELECT CONVERT(varchar(40), SERVERPROPERTY('Edition')) AS edition,
       CONVERT(varchar(20), SERVERPROPERTY('ProductVersion')) AS version,
       CONVERT(varchar(40), SERVERPROPERTY('Collation')) AS server_collation;
SELECT CONVERT(varchar(20), name) AS db, CONVERT(varchar(40), collation_name) AS collation,
       compatibility_level AS compat, is_read_committed_snapshot_on AS rcsi
FROM sys.databases WHERE name = N'$(DbName)';

-- Turkce sutunda i=İ ve ı=I eslesmeli, i=I eslesmemeli; kod sutunu (BIN2) harf duyarli olmali.
CREATE TABLE #t (tr nvarchar(5) COLLATE Turkish_100_CI_AS, code nvarchar(5) COLLATE Latin1_General_100_BIN2);
INSERT #t VALUES (N'i', N'a');
DECLARE @dotted int = (SELECT COUNT(*) FROM #t WHERE tr = NCHAR(304)),
        @plain  int = (SELECT COUNT(*) FROM #t WHERE tr = N'I'),
        @code   int = (SELECT COUNT(*) FROM #t WHERE code = N'A');
UPDATE #t SET tr = NCHAR(305);
DECLARE @dotless int = (SELECT COUNT(*) FROM #t WHERE tr = N'I');
SELECT @dotted AS i_eq_dotted_I, @dotless AS dotless_i_eq_I, @plain AS i_eq_I, @code AS bin2_a_eq_A;
IF NOT (@dotted = 1 AND @dotless = 1 AND @plain = 0 AND @code = 0)
    THROW 50002, 'Harmanlama davranisi beklenenden farkli.', 1;
