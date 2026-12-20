/* ============================================================
   Restoran Otomasyonu - CRUD Stored Procedure'leri
   Her tablo icin 4 stored procedure: Ekle / Listele / Guncelle / Sil
   6 tablo x 4 = 24 SP
   ============================================================ */

USE RestoranDB;
GO

/* ============================================================
   1) KATEGORILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_KategoriEkle
    @KategoriAdi NVARCHAR(50),
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama)
    VALUES (@KategoriAdi, @Aciklama);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriID, KategoriAdi, Aciklama
    FROM dbo.Kategoriler
    ORDER BY KategoriAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriGuncelle
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(50),
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Kategoriler
    SET KategoriAdi = @KategoriAdi, Aciklama = @Aciklama
    WHERE KategoriID = @KategoriID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriSil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE KategoriID = @KategoriID)
        THROW 50001, N'Bu kategoriye ait ürünler var. Önce ürünleri silin veya başka kategoriye taşıyın.', 1;
    DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
END;
GO

/* ============================================================
   2) TEDARIKCILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_TedarikciEkle
    @FirmaAdi    NVARCHAR(100),
    @YetkiliKisi NVARCHAR(80)  = NULL,
    @Telefon     NVARCHAR(15)  = NULL,
    @Eposta      NVARCHAR(100) = NULL,
    @Sehir       NVARCHAR(40)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, Sehir)
    VALUES (@FirmaAdi, @YetkiliKisi, @Telefon, @Eposta, @Sehir);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Eposta, Sehir
    FROM dbo.Tedarikciler
    ORDER BY FirmaAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciGuncelle
    @TedarikciID INT,
    @FirmaAdi    NVARCHAR(100),
    @YetkiliKisi NVARCHAR(80)  = NULL,
    @Telefon     NVARCHAR(15)  = NULL,
    @Eposta      NVARCHAR(100) = NULL,
    @Sehir       NVARCHAR(40)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Tedarikciler
    SET FirmaAdi = @FirmaAdi, YetkiliKisi = @YetkiliKisi, Telefon = @Telefon,
        Eposta = @Eposta, Sehir = @Sehir
    WHERE TedarikciID = @TedarikciID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciSil
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE TedarikciID = @TedarikciID)
        THROW 50002, N'Bu tedarikçiye ait ürünler var. Önce ürünlerin tedarikçisini değiştirin.', 1;
    DELETE FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;
END;
GO

/* ============================================================
   3) URUNLER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_UrunEkle
    @UrunAdi     NVARCHAR(100),
    @KategoriID  INT,
    @TedarikciID INT,
    @Fiyat       DECIMAL(10,2),
    @Stok        INT = 0,
    @Aktif       BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Urunler (UrunAdi, KategoriID, TedarikciID, Fiyat, Stok, Aktif)
    VALUES (@UrunAdi, @KategoriID, @TedarikciID, @Fiyat, @Stok, @Aktif);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunListele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunID, u.UrunAdi, u.KategoriID, k.KategoriAdi,
           u.TedarikciID, t.FirmaAdi AS TedarikciFirma,
           u.Fiyat, u.Stok, u.Aktif,
           CASE WHEN u.Aktif = 1 THEN N'Aktif' ELSE N'Pasif' END AS Durum
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k  ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE (@Arama IS NULL OR @Arama = N''
           OR u.UrunAdi LIKE N'%' + @Arama + N'%'
           OR k.KategoriAdi LIKE N'%' + @Arama + N'%')
    ORDER BY u.UrunAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunGuncelle
    @UrunID      INT,
    @UrunAdi     NVARCHAR(100),
    @KategoriID  INT,
    @TedarikciID INT,
    @Fiyat       DECIMAL(10,2),
    @Stok        INT,
    @Aktif       BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Urunler
    SET UrunAdi = @UrunAdi, KategoriID = @KategoriID, TedarikciID = @TedarikciID,
        Fiyat = @Fiyat, Stok = @Stok, Aktif = @Aktif
    WHERE UrunID = @UrunID;
END;
GO

/* Silme islemini Urunler tablosundaki INSTEAD OF DELETE trigger'i karsilar:
   - Satis kaydi olan urun silinmez, Aktif = 0 yapilir (soft delete)
   - Satis kaydi olmayan urun fiziksel olarak silinir */
CREATE OR ALTER PROCEDURE dbo.sp_UrunSil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;

    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
        SELECT CAST(0 AS BIT) AS FizikselSilindi,
               N'Ürünün satış kaydı bulunduğu için silinmedi; pasif duruma alındı.' AS Mesaj;
    ELSE
        SELECT CAST(1 AS BIT) AS FizikselSilindi,
               N'Ürün kalıcı olarak silindi.' AS Mesaj;
END;
GO

/* ============================================================
   4) MUSTERILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_MusteriEkle
    @Ad      NVARCHAR(50),
    @Soyad   NVARCHAR(50),
    @Telefon NVARCHAR(15)  = NULL,
    @Eposta  NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Eposta)
    VALUES (@Ad, @Soyad, @Telefon, @Eposta);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriListele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, Ad, Soyad, Ad + N' ' + Soyad AS AdSoyad,
           Telefon, Eposta, KayitTarihi
    FROM dbo.Musteriler
    WHERE (@Arama IS NULL OR @Arama = N''
           OR Ad LIKE N'%' + @Arama + N'%'
           OR Soyad LIKE N'%' + @Arama + N'%'
           OR (Ad + N' ' + Soyad) LIKE N'%' + @Arama + N'%'
           OR Telefon LIKE N'%' + @Arama + N'%')
    ORDER BY Ad, Soyad;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriGuncelle
    @MusteriID INT,
    @Ad        NVARCHAR(50),
    @Soyad     NVARCHAR(50),
    @Telefon   NVARCHAR(15)  = NULL,
    @Eposta    NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Musteriler
    SET Ad = @Ad, Soyad = @Soyad, Telefon = @Telefon, Eposta = @Eposta
    WHERE MusteriID = @MusteriID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriSil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Siparisler WHERE MusteriID = @MusteriID)
        THROW 50003, N'Siparişi bulunan müşteri silinemez.', 1;
    DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
END;
GO

/* ============================================================
   5) SIPARISLER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisEkle
    @MusteriID      INT,
    @MasaNo         INT = NULL,
    @Durum          NVARCHAR(20) = N'Hazırlanıyor',
    @SiparisTarihi  DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @SiparisTarihi = ISNULL(@SiparisTarihi, SYSDATETIME());
    INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
    VALUES (@MusteriID, @MasaNo, @SiparisTarihi, @Durum, 0);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisListele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SiparisID, MusteriID, MusteriAdSoyad, MasaNo, SiparisTarihi,
           Durum, ToplamTutar, KalemSayisi, ToplamAdet
    FROM dbo.vw_SiparisOzet
    WHERE (@Arama IS NULL OR @Arama = N''
           OR MusteriAdSoyad LIKE N'%' + @Arama + N'%'
           OR Durum LIKE N'%' + @Arama + N'%')
    ORDER BY SiparisTarihi DESC, SiparisID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisGuncelle
    @SiparisID INT,
    @MusteriID INT,
    @MasaNo    INT = NULL,
    @Durum     NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Siparisler
    SET MusteriID = @MusteriID, MasaNo = @MasaNo, Durum = @Durum
    WHERE SiparisID = @SiparisID;
END;
GO

/* Siparisi siler: once satis satirlari silinir (trigger stogu geri yukler),
   sonra siparis basligi silinir. */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisSil
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Satislar WHERE SiparisID = @SiparisID;
    DELETE FROM dbo.Siparisler WHERE SiparisID = @SiparisID;
END;
GO

/* ============================================================
   6) SATISLAR (siparis satirlari)
   ============================================================ */
/* Birim fiyat urunden otomatik alinir; stok dusumu ve siparis toplami
   Satislar tablosundaki trigger'lar tarafindan otomatik hesaplanir. */
CREATE OR ALTER PROCEDURE dbo.sp_SatisEkle
    @SiparisID INT,
    @UrunID    INT,
    @Adet      INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Adet <= 0
        THROW 50010, N'Adet sıfırdan büyük olmalıdır.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
        THROW 50011, N'Sipariş bulunamadı.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID AND Durum = N'İptal')
        THROW 50012, N'İptal edilmiş siparişe ürün eklenemez.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID AND Aktif = 1)
        THROW 50013, N'Ürün bulunamadı veya pasif durumda.', 1;

    DECLARE @Fiyat DECIMAL(10,2) =
        (SELECT Fiyat FROM dbo.Urunler WHERE UrunID = @UrunID);

    INSERT INTO dbo.Satislar (SiparisID, UrunID, Adet, BirimFiyat)
    VALUES (@SiparisID, @UrunID, @Adet, @Fiyat);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisListele
    @SiparisID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SatisID, SiparisID, UrunID, UrunAdi, KategoriAdi, TedarikciFirma,
           Adet, BirimFiyat, SatirTutari, SiparisTarihi, Durum
    FROM dbo.vw_SatisOzet
    WHERE (@SiparisID IS NULL OR SiparisID = @SiparisID)
    ORDER BY SatisID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisGuncelle
    @SatisID INT,
    @Adet    INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Adet <= 0
        THROW 50014, N'Adet sıfırdan büyük olmalıdır.', 1;
    UPDATE dbo.Satislar SET Adet = @Adet WHERE SatisID = @SatisID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisSil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;
END;
GO
