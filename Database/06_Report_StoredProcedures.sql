/* ============================================================
   Restoran Otomasyonu - Rapor / Ozel Sorgu Stored Procedure'leri
   Select sorgulari view'lar uzerinden calisir.
   ============================================================ */

USE RestoranDB;
GO

/* 1) En pahali urunler ------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnPahaliUrunler
    @Adet INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Adet)
           UrunAdi        AS [Ürün],
           KategoriAdi    AS [Kategori],
           TedarikciFirma AS [Tedarikçi],
           Fiyat          AS [Fiyat (₺)],
           Stok           AS [Stok]
    FROM dbo.vw_EnPahaliUrunler
    ORDER BY Fiyat DESC, UrunAdi;
END;
GO

/* 2) En cok harcayan musteriler --------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokHarcayanMusteriler
    @Adet INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Adet)
           MusteriAdSoyad  AS [Müşteri],
           Telefon         AS [Telefon],
           SiparisSayisi   AS [Sipariş Sayısı],
           ToplamHarcama   AS [Toplam Harcama (₺)],
           ToplamUrunAdedi AS [Alınan Ürün Adedi]
    FROM dbo.vw_MusteriSiparisOzeti
    WHERE SiparisSayisi > 0
    ORDER BY ToplamHarcama DESC, MusteriAdSoyad;
END;
GO

/* 3) En cok urun satin alan musteriler (adet bazinda) ----------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokUrunAlanMusteriler
    @Adet INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Adet)
           MusteriAdSoyad  AS [Müşteri],
           Telefon         AS [Telefon],
           ToplamUrunAdedi AS [Alınan Ürün Adedi],
           SiparisSayisi   AS [Sipariş Sayısı],
           ToplamHarcama   AS [Toplam Harcama (₺)]
    FROM dbo.vw_MusteriSiparisOzeti
    WHERE SiparisSayisi > 0
    ORDER BY ToplamUrunAdedi DESC, ToplamHarcama DESC;
END;
GO

/* 4) En cok satan urunler --------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokSatanUrunler
    @Adet INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Adet)
           UrunAdi     AS [Ürün],
           KategoriAdi AS [Kategori],
           SatilanAdet AS [Satılan Adet],
           ToplamCiro  AS [Toplam Ciro (₺)]
    FROM dbo.vw_UrunSatisRaporu
    WHERE SatilanAdet > 0
    ORDER BY SatilanAdet DESC, ToplamCiro DESC;
END;
GO

/* 5) Urun bazli satis raporu (tum urunler) ---------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_UrunSatisRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UrunAdi     AS [Ürün],
           KategoriAdi AS [Kategori],
           Fiyat       AS [Birim Fiyat (₺)],
           SatilanAdet AS [Satılan Adet],
           ToplamCiro  AS [Toplam Ciro (₺)]
    FROM dbo.vw_UrunSatisRaporu
    ORDER BY ToplamCiro DESC, UrunAdi;
END;
GO

/* 6) Kategori bazli satis raporu -------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KategoriSatisRaporu
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriAdi AS [Kategori],
           UrunCesidi  AS [Ürün Çeşidi],
           SatilanAdet AS [Satılan Adet],
           ToplamCiro  AS [Toplam Ciro (₺)]
    FROM dbo.vw_KategoriSatisRaporu
    ORDER BY ToplamCiro DESC, KategoriAdi;
END;
GO

/* 7) Aylik ciro raporu ------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_AylikCiro
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Yil          AS [Yıl],
           Ay           AS [Ay],
           SiparisSayisi AS [Sipariş Sayısı],
           Ciro         AS [Ciro (₺)]
    FROM dbo.vw_AylikCiro
    ORDER BY Yil DESC, Ay DESC;
END;
GO

/* 8) Hic siparis vermeyen musteriler ---------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_SiparisVermeyenMusteriler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriAdSoyad AS [Müşteri],
           Telefon        AS [Telefon],
           Eposta         AS [E-posta],
           KayitTarihi    AS [Kayıt Tarihi]
    FROM dbo.vw_SiparisVermeyenMusteriler
    ORDER BY MusteriAdSoyad;
END;
GO

/* 9) Tedarikci bazli urun ve stok ozeti ------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TedarikciOzeti
AS
BEGIN
    SET NOCOUNT ON;
    SELECT FirmaAdi    AS [Tedarikçi],
           Sehir       AS [Şehir],
           UrunCesidi  AS [Ürün Çeşidi],
           ToplamStok  AS [Toplam Stok],
           StokDegeri  AS [Stok Değeri (₺)]
    FROM dbo.vw_TedarikciUrunOzeti
    ORDER BY StokDegeri DESC, FirmaAdi;
END;
GO

/* 10) Siparis ozeti (son N siparis) ----------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Rapor_SiparisOzet
    @Adet INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Adet)
           SiparisID     AS [Sipariş No],
           MusteriAdSoyad AS [Müşteri],
           MasaNo        AS [Masa],
           SiparisTarihi AS [Tarih],
           Durum         AS [Durum],
           KalemSayisi   AS [Kalem],
           ToplamAdet    AS [Ürün Adedi],
           ToplamTutar   AS [Toplam Tutar (₺)]
    FROM dbo.vw_SiparisOzet
    ORDER BY SiparisTarihi DESC, SiparisID DESC;
END;
GO

/* 11) Dashboard ozet kartlari ----------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*) FROM dbo.Siparisler) AS ToplamSiparis,
        (SELECT CAST(ISNULL(SUM(ToplamTutar), 0) AS DECIMAL(12,2))
           FROM dbo.Siparisler WHERE Durum <> N'İptal') AS ToplamCiro,
        (SELECT COUNT(*) FROM dbo.Musteriler) AS MusteriSayisi,
        (SELECT COUNT(*) FROM dbo.Urunler) AS UrunSayisi,
        (SELECT COUNT(*) FROM dbo.Tedarikciler) AS TedarikciSayisi,
        (SELECT COUNT(*) FROM dbo.Siparisler
           WHERE CAST(SiparisTarihi AS DATE) = CAST(SYSDATETIME() AS DATE)) AS BugunkuSiparis;
END;
GO
