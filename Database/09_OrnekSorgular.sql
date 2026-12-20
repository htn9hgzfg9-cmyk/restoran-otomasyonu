/* ============================================================
   Restoran Otomasyonu - Ozel Sorgu Ornekleri
   Raporlar view'lar uzerinden calisir; calistirip inceleyebilirsiniz.
   ============================================================ */

USE RestoranDB;
GO

/* 1) En pahali 5 urun ------------------------------------------ */
SELECT TOP (5) UrunAdi AS [Ürün], KategoriAdi AS [Kategori], Fiyat AS [Fiyat], Stok
FROM dbo.vw_EnPahaliUrunler
ORDER BY Fiyat DESC;
GO

/* 2) En pahali tek urun ---------------------------------------- */
SELECT TOP (1) UrunAdi AS [Ürün], KategoriAdi AS [Kategori], Fiyat AS [Fiyat]
FROM dbo.vw_EnPahaliUrunler
ORDER BY Fiyat DESC;
GO

/* 3) En cok urun satin alan (adet bazinda) ilk 5 musteri -------- */
SELECT TOP (5) MusteriAdSoyad AS [Müşteri], SiparisSayisi AS [Sipariş],
       ToplamUrunAdedi AS [Ürün Adedi], ToplamHarcama AS [Harcama]
FROM dbo.vw_MusteriSiparisOzeti
WHERE SiparisSayisi > 0
ORDER BY ToplamUrunAdedi DESC, ToplamHarcama DESC;
GO

/* 4) En cok harcayan ilk 5 musteri ----------------------------- */
SELECT TOP (5) MusteriAdSoyad AS [Müşteri], SiparisSayisi AS [Sipariş],
       ToplamHarcama AS [Harcama]
FROM dbo.vw_MusteriSiparisOzeti
WHERE SiparisSayisi > 0
ORDER BY ToplamHarcama DESC;
GO

/* 5) En cok satan ilk 5 urun (adet bazinda) -------------------- */
SELECT TOP (5) UrunAdi AS [Ürün], KategoriAdi AS [Kategori],
       SatilanAdet AS [Satılan Adet], ToplamCiro AS [Ciro]
FROM dbo.vw_UrunSatisRaporu
WHERE SatilanAdet > 0
ORDER BY SatilanAdet DESC, ToplamCiro DESC;
GO

/* 6) Kategori bazli ciro --------------------------------------- */
SELECT KategoriAdi AS [Kategori], UrunCesidi AS [Ürün Çeşidi],
       SatilanAdet AS [Satılan Adet], ToplamCiro AS [Ciro]
FROM dbo.vw_KategoriSatisRaporu
ORDER BY ToplamCiro DESC;
GO

/* 7) Aylik ciro ------------------------------------------------ */
SELECT Yil AS [Yıl], Ay AS [Ay], SiparisSayisi AS [Sipariş Sayısı], Ciro
FROM dbo.vw_AylikCiro
ORDER BY Yil DESC, Ay DESC;
GO

/* 8) Hic siparis vermeyen musteriler --------------------------- */
SELECT MusteriAdSoyad AS [Müşteri], Telefon, Eposta, KayitTarihi
FROM dbo.vw_SiparisVermeyenMusteriler
ORDER BY MusteriAdSoyad;
GO

/* 9) Tedarikci bazli stok degeri ------------------------------- */
SELECT FirmaAdi AS [Tedarikçi], Sehir, UrunCesidi AS [Ürün Çeşidi],
       ToplamStok, StokDegeri AS [Stok Değeri]
FROM dbo.vw_TedarikciUrunOzeti
ORDER BY StokDegeri DESC;
GO

/* 10) Hic satilmamis urunler ----------------------------------- */
SELECT UrunAdi AS [Ürün], KategoriAdi AS [Kategori], Fiyat
FROM dbo.vw_UrunSatisRaporu
WHERE SatilanAdet = 0
ORDER BY UrunAdi;
GO

/* 11) Ortalama siparis tutari (iptaller haric) ----------------- */
SELECT CAST(AVG(ToplamTutar) AS DECIMAL(12,2)) AS [Ortalama Sipariş Tutarı]
FROM dbo.Siparisler
WHERE Durum <> N'İptal';
GO

/* 12) Son 7 gunun siparisleri ---------------------------------- */
SELECT SiparisID AS [Sipariş No], MusteriAdSoyad AS [Müşteri], MasaNo AS [Masa],
       SiparisTarihi AS [Tarih], Durum, ToplamTutar AS [Tutar]
FROM dbo.vw_SiparisOzet
WHERE SiparisTarihi >= DATEADD(day, -7, SYSDATETIME())
ORDER BY SiparisTarihi DESC;
GO

/* 13) En cok siparis veren (sadik) ilk 5 musteri --------------- */
SELECT TOP (5) MusteriAdSoyad AS [Müşteri], SiparisSayisi AS [Sipariş],
       ToplamHarcama AS [Harcama]
FROM dbo.vw_MusteriSiparisOzeti
WHERE SiparisSayisi > 0
ORDER BY SiparisSayisi DESC, ToplamHarcama DESC;
GO

/* 14) Stokta az kalan urunler (Stok <= 50) --------------------- */
SELECT u.UrunAdi AS [Ürün], k.KategoriAdi AS [Kategori], u.Stok, u.Fiyat
FROM dbo.Urunler u
JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
WHERE u.Stok <= 50
ORDER BY u.Stok ASC;
GO
