/* ============================================================
   Restoran Otomasyonu - Index'ler
   Primary Key disindaki sutunlarda arama/sorgu performansi icin
   nonclustered index'ler tanimlanmistir.
   Secilen 3 tablo (arama icin): Urunler, Musteriler, Siparisler
   ============================================================ */

USE RestoranDB;
GO

/* --- Arama kolonlari (PK disi) ------------------------------- */
CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi
    ON dbo.Urunler(UrunAdi);
GO
CREATE NONCLUSTERED INDEX IX_Musteriler_Telefon
    ON dbo.Musteriler(Telefon);
GO
CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad
    ON dbo.Musteriler(Ad, Soyad);
GO
CREATE NONCLUSTERED INDEX IX_Siparisler_SiparisTarihi
    ON dbo.Siparisler(SiparisTarihi);
GO
CREATE NONCLUSTERED INDEX IX_Siparisler_Durum
    ON dbo.Siparisler(Durum);
GO

/* --- Yabanci anahtar (FK) kolonlari --------------------------- */
CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID
    ON dbo.Urunler(KategoriID);
GO
CREATE NONCLUSTERED INDEX IX_Urunler_TedarikciID
    ON dbo.Urunler(TedarikciID);
GO
CREATE NONCLUSTERED INDEX IX_Siparisler_MusteriID
    ON dbo.Siparisler(MusteriID);
GO
CREATE NONCLUSTERED INDEX IX_Satislar_SiparisID
    ON dbo.Satislar(SiparisID);
GO
CREATE NONCLUSTERED INDEX IX_Satislar_UrunID
    ON dbo.Satislar(UrunID);
GO
CREATE NONCLUSTERED INDEX IX_Tedarikciler_Sehir
    ON dbo.Tedarikciler(Sehir);
GO
