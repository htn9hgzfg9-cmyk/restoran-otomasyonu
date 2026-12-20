/* ============================================================
   Restoran Otomasyonu - Tek Tusla Kurulum
   Kullanim (Database klasoru icinden):
     sqlcmd -S localhost -E -C -f 65001 -i Setup.sql
   ============================================================ */

:on error exit

PRINT '>>> 01 - RestoranDB veritabani olusturuluyor...';
:r .\01_CreateDatabase.sql

PRINT '>>> 02 - Tablolar olusturuluyor...';
:r .\02_Tables.sql

PRINT '>>> 03 - Index''ler olusturuluyor...';
:r .\03_Indexes.sql

PRINT '>>> 04 - View''lar olusturuluyor...';
:r .\04_Views.sql

PRINT '>>> 05 - CRUD stored procedure''leri olusturuluyor...';
:r .\05_CRUD_StoredProcedures.sql

PRINT '>>> 06 - Rapor stored procedure''leri olusturuluyor...';
:r .\06_Report_StoredProcedures.sql

PRINT '>>> 07 - Trigger''lar olusturuluyor...';
:r .\07_Triggers.sql

PRINT '>>> 08 - Ornek veriler yukleniyor...';
:r .\08_SeedData.sql

PRINT '>>> KURULUM TAMAMLANDI.';
GO
