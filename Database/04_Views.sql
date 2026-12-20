/* ============================================================
   Restoran Otomasyonu - View'lar
   Select sorgulari ayrica view olarak hazirlanmistir.
   Rapor stored procedure'leri bu view'lar uzerinden calisir.
   ============================================================ */

USE RestoranDB;
GO

/* 1) Siparis ozeti: musteri, kalem sayisi, toplam adet, tutar --- */
CREATE OR ALTER VIEW dbo.vw_SiparisOzet
AS
SELECT s.SiparisID,
       s.MusteriID,
       m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
       s.MasaNo,
       s.SiparisTarihi,
       s.Durum,
       s.ToplamTutar,
       ISNULL(x.KalemSayisi, 0) AS KalemSayisi,
       ISNULL(x.ToplamAdet, 0)  AS ToplamAdet
FROM dbo.Siparisler s
JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
OUTER APPLY (
    SELECT COUNT(*) AS KalemSayisi, SUM(sa.Adet) AS ToplamAdet
    FROM dbo.Satislar sa
    WHERE sa.SiparisID = s.SiparisID
) x;
GO

/* 2) Satis satirlari ozeti: urun, kategori, tedarikci ----------- */
CREATE OR ALTER VIEW dbo.vw_SatisOzet
AS
SELECT sa.SatisID,
       sa.SiparisID,
       sa.UrunID,
       u.UrunAdi,
       k.KategoriAdi,
       t.FirmaAdi AS TedarikciFirma,
       sa.Adet,
       sa.BirimFiyat,
       CAST(sa.Adet * sa.BirimFiyat AS DECIMAL(12,2)) AS SatirTutari,
       s.SiparisTarihi,
       s.Durum,
       s.MusteriID
FROM dbo.Satislar sa
JOIN dbo.Urunler u      ON u.UrunID = sa.UrunID
JOIN dbo.Kategoriler k  ON k.KategoriID = u.KategoriID
JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
JOIN dbo.Siparisler s   ON s.SiparisID = sa.SiparisID;
GO

/* 3) En pahali urunler listesi (fiyata gore siralama SP'de) ----- */
CREATE OR ALTER VIEW dbo.vw_EnPahaliUrunler
AS
SELECT u.UrunID,
       u.UrunAdi,
       k.KategoriAdi,
       t.FirmaAdi AS TedarikciFirma,
       u.Fiyat,
       u.Stok,
       u.Aktif
FROM dbo.Urunler u
JOIN dbo.Kategoriler k  ON k.KategoriID = u.KategoriID
JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID;
GO

/* 4) Musteri bazli siparis ozeti (harcama ve urun adedi) -------- */
CREATE OR ALTER VIEW dbo.vw_MusteriSiparisOzeti
AS
SELECT m.MusteriID,
       m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
       m.Telefon,
       m.Eposta,
       ISNULL(x.SiparisSayisi, 0) AS SiparisSayisi,
       CAST(ISNULL(x.ToplamHarcama, 0) AS DECIMAL(12,2)) AS ToplamHarcama,
       ISNULL(x.ToplamUrunAdedi, 0) AS ToplamUrunAdedi
FROM dbo.Musteriler m
OUTER APPLY (
    SELECT SUM(CASE WHEN s.Durum <> N'İptal' THEN 1 ELSE 0 END) AS SiparisSayisi,
           SUM(CASE WHEN s.Durum <> N'İptal' THEN s.ToplamTutar ELSE 0 END) AS ToplamHarcama,
           SUM(CASE WHEN s.Durum <> N'İptal' THEN ISNULL(d.ToplamAdet, 0) ELSE 0 END) AS ToplamUrunAdedi
    FROM dbo.Siparisler s
    OUTER APPLY (
        SELECT SUM(sa.Adet) AS ToplamAdet
        FROM dbo.Satislar sa
        WHERE sa.SiparisID = s.SiparisID
    ) d
    WHERE s.MusteriID = m.MusteriID
) x;
GO

/* 5) Urun bazli satis raporu (adet ve ciro) --------------------- */
CREATE OR ALTER VIEW dbo.vw_UrunSatisRaporu
AS
SELECT u.UrunID,
       u.UrunAdi,
       k.KategoriAdi,
       u.Fiyat,
       ISNULL(SUM(CASE WHEN s.Durum <> N'İptal' THEN sa.Adet ELSE 0 END), 0) AS SatilanAdet,
       CAST(ISNULL(SUM(CASE WHEN s.Durum <> N'İptal' THEN sa.Adet * sa.BirimFiyat ELSE 0 END), 0) AS DECIMAL(12,2)) AS ToplamCiro
FROM dbo.Urunler u
JOIN dbo.Kategoriler k     ON k.KategoriID = u.KategoriID
LEFT JOIN dbo.Satislar sa  ON sa.UrunID = u.UrunID
LEFT JOIN dbo.Siparisler s ON s.SiparisID = sa.SiparisID
GROUP BY u.UrunID, u.UrunAdi, k.KategoriAdi, u.Fiyat;
GO

/* 6) Kategori bazli satis raporu -------------------------------- */
CREATE OR ALTER VIEW dbo.vw_KategoriSatisRaporu
AS
SELECT k.KategoriID,
       k.KategoriAdi,
       COUNT(DISTINCT u.UrunID) AS UrunCesidi,
       ISNULL(SUM(CASE WHEN s.Durum <> N'İptal' THEN sa.Adet ELSE 0 END), 0) AS SatilanAdet,
       CAST(ISNULL(SUM(CASE WHEN s.Durum <> N'İptal' THEN sa.Adet * sa.BirimFiyat ELSE 0 END), 0) AS DECIMAL(12,2)) AS ToplamCiro
FROM dbo.Kategoriler k
LEFT JOIN dbo.Urunler u    ON u.KategoriID = k.KategoriID
LEFT JOIN dbo.Satislar sa  ON sa.UrunID = u.UrunID
LEFT JOIN dbo.Siparisler s ON s.SiparisID = sa.SiparisID
GROUP BY k.KategoriID, k.KategoriAdi;
GO

/* 7) Aylik ciro raporu ------------------------------------------ */
CREATE OR ALTER VIEW dbo.vw_AylikCiro
AS
SELECT YEAR(s.SiparisTarihi)  AS Yil,
       MONTH(s.SiparisTarihi) AS Ay,
       COUNT(*)               AS SiparisSayisi,
       CAST(SUM(s.ToplamTutar) AS DECIMAL(12,2)) AS Ciro
FROM dbo.Siparisler s
WHERE s.Durum <> N'İptal'
GROUP BY YEAR(s.SiparisTarihi), MONTH(s.SiparisTarihi);
GO

/* 8) Hic siparis vermeyen musteriler ---------------------------- */
CREATE OR ALTER VIEW dbo.vw_SiparisVermeyenMusteriler
AS
SELECT m.MusteriID,
       m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
       m.Telefon,
       m.Eposta,
       m.KayitTarihi
FROM dbo.Musteriler m
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Siparisler s WHERE s.MusteriID = m.MusteriID
);
GO

/* 9) Tedarikci bazli urun ve stok ozeti ------------------------- */
CREATE OR ALTER VIEW dbo.vw_TedarikciUrunOzeti
AS
SELECT t.TedarikciID,
       t.FirmaAdi,
       t.Sehir,
       COUNT(u.UrunID) AS UrunCesidi,
       ISNULL(SUM(u.Stok), 0) AS ToplamStok,
       CAST(ISNULL(SUM(u.Fiyat * u.Stok), 0) AS DECIMAL(14,2)) AS StokDegeri
FROM dbo.Tedarikciler t
LEFT JOIN dbo.Urunler u ON u.TedarikciID = t.TedarikciID
GROUP BY t.TedarikciID, t.FirmaAdi, t.Sehir;
GO
