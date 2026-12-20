/* ============================================================
   Restoran Otomasyonu - Trigger'lar
   1-3) Satislar: AFTER INSERT / UPDATE / DELETE
        -> stok dusumu/geri yuklenmesi ve siparis toplaminin
           otomatik guncellenmesi
   4)   Urunler: INSTEAD OF DELETE
        -> satis kaydi olan urun silinmez, pasife alinir;
           satis kaydi olmayan urun fiziksel olarak silinir
   ============================================================ */

USE RestoranDB;
GO

/* 1) Satis satiri eklenince: stok dus, siparis toplamini hesapla */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_AfterInsert
ON dbo.Satislar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    /* Yetersiz stok kontrolu (coklu satir icin toplam adet bazinda) */
    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        JOIN (SELECT UrunID, SUM(Adet) AS ToplamAdet FROM inserted GROUP BY UrunID) x
          ON x.UrunID = u.UrunID
        WHERE u.Stok < x.ToplamAdet
    )
        THROW 50050, N'Yetersiz stok! Satış için seçilen ürünlerden birinin stoğu yeterli değil.', 1;

    /* Stoktan dus */
    UPDATE u
    SET u.Stok = u.Stok - x.ToplamAdet
    FROM dbo.Urunler u
    JOIN (SELECT UrunID, SUM(Adet) AS ToplamAdet FROM inserted GROUP BY UrunID) x
      ON x.UrunID = u.UrunID;

    /* Etkilenen siparislerin toplam tutarini yeniden hesapla */
    UPDATE s
    SET s.ToplamTutar = ISNULL(t.Toplam, 0)
    FROM dbo.Siparisler s
    JOIN (SELECT DISTINCT SiparisID FROM inserted) i ON i.SiparisID = s.SiparisID
    OUTER APPLY (
        SELECT SUM(sa.Adet * sa.BirimFiyat) AS Toplam
        FROM dbo.Satislar sa
        WHERE sa.SiparisID = s.SiparisID
    ) t;
END;
GO

/* 2) Satis satiri guncellenince: stok farkini uygula, toplami guncelle */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_AfterUpdate
ON dbo.Satislar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* Adet artisi varsa stok yeterli mi? */
    IF EXISTS (
        SELECT 1
        FROM dbo.Urunler u
        JOIN (
            SELECT i.UrunID, SUM(i.Adet - d.Adet) AS Fark
            FROM inserted i
            JOIN deleted d ON d.SatisID = i.SatisID
            GROUP BY i.UrunID
        ) x ON x.UrunID = u.UrunID
        WHERE x.Fark > 0 AND u.Stok < x.Fark
    )
        THROW 50051, N'Yetersiz stok! Yeni adet, stokta bulunan miktardan fazla olamaz.', 1;

    /* Stok farki: (yeni adet - eski adet) kadar stoktan dus */
    UPDATE u
    SET u.Stok = u.Stok - x.Fark
    FROM dbo.Urunler u
    JOIN (
        SELECT i.UrunID, SUM(i.Adet - d.Adet) AS Fark
        FROM inserted i
        JOIN deleted d ON d.SatisID = i.SatisID
        GROUP BY i.UrunID
    ) x ON x.UrunID = u.UrunID;

    /* Etkilenen siparislerin toplam tutarini yeniden hesapla */
    UPDATE s
    SET s.ToplamTutar = ISNULL(t.Toplam, 0)
    FROM dbo.Siparisler s
    JOIN (SELECT SiparisID FROM inserted UNION SELECT SiparisID FROM deleted) i
      ON i.SiparisID = s.SiparisID
    OUTER APPLY (
        SELECT SUM(sa.Adet * sa.BirimFiyat) AS Toplam
        FROM dbo.Satislar sa
        WHERE sa.SiparisID = s.SiparisID
    ) t;
END;
GO

/* 3) Satis satiri silinince: stogu geri yukle, toplami guncelle */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_AfterDelete
ON dbo.Satislar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    /* Silinen adetler kadar stogu geri yukle */
    UPDATE u
    SET u.Stok = u.Stok + x.ToplamAdet
    FROM dbo.Urunler u
    JOIN (SELECT UrunID, SUM(Adet) AS ToplamAdet FROM deleted GROUP BY UrunID) x
      ON x.UrunID = u.UrunID;

    /* Etkilenen siparislerin toplam tutarini yeniden hesapla */
    UPDATE s
    SET s.ToplamTutar = ISNULL(t.Toplam, 0)
    FROM dbo.Siparisler s
    JOIN (SELECT DISTINCT SiparisID FROM deleted) i ON i.SiparisID = s.SiparisID
    OUTER APPLY (
        SELECT SUM(sa.Adet * sa.BirimFiyat) AS Toplam
        FROM dbo.Satislar sa
        WHERE sa.SiparisID = s.SiparisID
    ) t;
END;
GO

/* 4) Urunler: INSTEAD OF DELETE
      Satisi olan urun silinmek yerine pasife alinir (Aktif = 0),
      satisi olmayan urun fiziksel olarak silinir. */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfDelete
ON dbo.Urunler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    /* Satis kaydi bulunan urunler: silme yerine pasife al */
    UPDATE u
    SET u.Aktif = 0
    FROM dbo.Urunler u
    JOIN deleted d ON d.UrunID = u.UrunID
    WHERE EXISTS (SELECT 1 FROM dbo.Satislar sa WHERE sa.UrunID = u.UrunID);

    /* Satis kaydi bulunmayan urunler: fiziksel olarak sil */
    DELETE u
    FROM dbo.Urunler u
    JOIN deleted d ON d.UrunID = u.UrunID
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Satislar sa WHERE sa.UrunID = u.UrunID);
END;
GO
