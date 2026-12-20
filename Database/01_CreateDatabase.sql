/* ============================================================
   Restoran Otomasyonu - Veritabani Olusturma
   VTYS Final Projesi
   ============================================================ */

IF DB_ID(N'RestoranDB') IS NOT NULL
BEGIN
    ALTER DATABASE RestoranDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RestoranDB;
END
GO

CREATE DATABASE RestoranDB COLLATE Turkish_CI_AS;
GO

USE RestoranDB;
GO
