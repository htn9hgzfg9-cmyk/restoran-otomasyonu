/* ============================================================
   Restoran Otomasyonu - Tablolar (3N Normalizasyon)
   Kategoriler, Tedarikciler, Urunler, Musteriler, Siparisler, Satislar
   Tum tablolar PK/FK iliskileriyle birbirine baglidir.
   ============================================================ */

USE RestoranDB;
GO

/* 1) Kategoriler - Menu kategorileri ------------------------------ */
CREATE TABLE dbo.Kategoriler (
    KategoriID   INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Kategoriler PRIMARY KEY,
    KategoriAdi  NVARCHAR(50)  NOT NULL
        CONSTRAINT UQ_Kategoriler_Ad UNIQUE,
    Aciklama     NVARCHAR(200) NULL
);
GO

/* 2) Tedarikciler - Urun tedarik eden firmalar -------------------- */
CREATE TABLE dbo.Tedarikciler (
    TedarikciID  INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Tedarikciler PRIMARY KEY,
    FirmaAdi     NVARCHAR(100) NOT NULL
        CONSTRAINT UQ_Tedarikciler_Firma UNIQUE,
    YetkiliKisi  NVARCHAR(80)  NULL,
    Telefon      NVARCHAR(15)  NULL,
    Eposta       NVARCHAR(100) NULL,
    Sehir        NVARCHAR(40)  NULL
);
GO

/* 3) Urunler - Menu urunleri -------------------------------------- */
CREATE TABLE dbo.Urunler (
    UrunID       INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Urunler PRIMARY KEY,
    UrunAdi      NVARCHAR(100) NOT NULL,
    KategoriID   INT NOT NULL
        CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY REFERENCES dbo.Kategoriler(KategoriID),
    TedarikciID  INT NOT NULL
        CONSTRAINT FK_Urunler_Tedarikciler FOREIGN KEY REFERENCES dbo.Tedarikciler(TedarikciID),
    Fiyat        DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Urunler_Fiyat CHECK (Fiyat > 0),
    Stok         INT NOT NULL
        CONSTRAINT DF_Urunler_Stok DEFAULT (0)
        CONSTRAINT CK_Urunler_Stok CHECK (Stok >= 0),
    Aktif        BIT NOT NULL
        CONSTRAINT DF_Urunler_Aktif DEFAULT (1)
);
GO

/* 4) Musteriler - Restoran musterileri ---------------------------- */
CREATE TABLE dbo.Musteriler (
    MusteriID    INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Musteriler PRIMARY KEY,
    Ad           NVARCHAR(50) NOT NULL,
    Soyad        NVARCHAR(50) NOT NULL,
    Telefon      NVARCHAR(15) NULL,
    Eposta       NVARCHAR(100) NULL,
    KayitTarihi  DATETIME2(0) NOT NULL
        CONSTRAINT DF_Musteriler_KayitTarihi DEFAULT (SYSDATETIME())
);
GO

/* 5) Siparisler - Siparis basliklari ------------------------------ */
CREATE TABLE dbo.Siparisler (
    SiparisID      INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Siparisler PRIMARY KEY,
    MusteriID      INT NOT NULL
        CONSTRAINT FK_Siparisler_Musteriler FOREIGN KEY REFERENCES dbo.Musteriler(MusteriID),
    MasaNo         INT NULL
        CONSTRAINT CK_Siparisler_MasaNo CHECK (MasaNo IS NULL OR MasaNo > 0),
    SiparisTarihi  DATETIME2(0) NOT NULL
        CONSTRAINT DF_Siparisler_Tarih DEFAULT (SYSDATETIME()),
    Durum          NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Siparisler_Durum DEFAULT (N'Hazırlanıyor')
        CONSTRAINT CK_Siparisler_Durum CHECK (Durum IN (N'Hazırlanıyor', N'Teslim Edildi', N'İptal')),
    ToplamTutar    DECIMAL(12,2) NOT NULL
        CONSTRAINT DF_Siparisler_Toplam DEFAULT (0)
        CONSTRAINT CK_Siparisler_Toplam CHECK (ToplamTutar >= 0)
);
GO

/* 6) Satislar - Siparise ait satis satirlari (satilan urunler) ---- */
CREATE TABLE dbo.Satislar (
    SatisID     INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Satislar PRIMARY KEY,
    SiparisID   INT NOT NULL
        CONSTRAINT FK_Satislar_Siparisler FOREIGN KEY REFERENCES dbo.Siparisler(SiparisID),
    UrunID      INT NOT NULL
        CONSTRAINT FK_Satislar_Urunler FOREIGN KEY REFERENCES dbo.Urunler(UrunID),
    Adet        INT NOT NULL
        CONSTRAINT CK_Satislar_Adet CHECK (Adet > 0),
    BirimFiyat  DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_Satislar_BirimFiyat CHECK (BirimFiyat > 0)
);
GO
