/* ============================================================
   Restoran Otomasyonu - Ornek Veriler (Seed)
   Yeni olusturulmus (bos) RestoranDB uzerinde calistirilir.
   Satirlar sp_SatisEkle ile eklenir; boylece trigger'lar
   stok ve siparis toplamlarini otomatik hesaplar.
   ============================================================ */

USE RestoranDB;
GO

/* ---- Kategoriler (ID: 1-5) ------------------------------------ */
INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Çorbalar & Başlangıçlar', N'Sıcak çorbalar, mezeler ve salatalar'),   -- 1
(N'Ana Yemekler',            N'Izgara, kebap ve fırın yemekleri'),        -- 2
(N'Fast Food',               N'Burger, pizza ve atıştırmalıklar'),        -- 3
(N'Tatlılar',                N'Sütlü ve şerbetli tatlılar'),              -- 4
(N'İçecekler',               N'Sıcak ve soğuk içecekler');                -- 5
GO

/* ---- Tedarikciler (ID: 1-6) ----------------------------------- */
INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, Sehir) VALUES
(N'Anadolu Gıda Toptan',          N'Kemal Aydın',   N'0312 555 10 01', N'siparis@anadolugida.example',      N'Ankara'),   -- 1
(N'Ege Et ve Süt Ürünleri',       N'Selin Acar',    N'0232 555 20 02', N'satis@egetedarik.example',         N'İzmir'),    -- 2
(N'Marmara İçecek Dağıtım',       N'Burak Erdem',   N'0216 555 30 03', N'siparis@marmaraicecek.example',    N'İstanbul'), -- 3
(N'Akdeniz Taze Sebze Meyve',     N'Zeynep Ünal',   N'0242 555 40 04', N'info@akdeniztaze.example',         N'Antalya'),  -- 4
(N'Karadeniz Fırın & Tatlı',      N'Murat Çetin',   N'0462 555 50 05', N'siparis@karadenizfirin.example',   N'Trabzon'),  -- 5
(N'Başkent Baharat & Şarküteri',  N'Hakan Yılmaz',  N'0312 555 60 06', N'satis@baskentbaharat.example',     N'Ankara');   -- 6
GO

/* ---- Urunler (ID: 1-29) --------------------------------------- */
INSERT INTO dbo.Urunler (UrunAdi, KategoriID, TedarikciID, Fiyat, Stok, Aktif) VALUES
(N'Mercimek Çorbası',     1, 4,  85.00, 120, 1),   -- 1
(N'Günün Çorbası',        1, 4,  90.00,  90, 1),   -- 2
(N'Sigara Böreği (4 Adet)', 1, 5, 110.00, 70, 1),  -- 3
(N'Humus',                1, 1, 120.00,  60, 1),   -- 4
(N'Mevsim Salata',        1, 4,  95.00,  80, 1),   -- 5
(N'Izgara Köfte',         2, 2, 280.00,  85, 1),   -- 6
(N'Adana Kebap',          2, 2, 320.00,  80, 1),   -- 7
(N'İskender Kebap',       2, 2, 340.00,  65, 1),   -- 8
(N'Kuzu Tandır',          2, 2, 420.00,  45, 1),   -- 9
(N'Mantı',                2, 1, 190.00,  70, 1),   -- 10
(N'Karışık Izgara',       2, 2, 550.00,  40, 1),   -- 11
(N'Tavuk Şiş',            2, 2, 260.00,  90, 1),   -- 12
(N'Hamburger',            3, 2, 220.00, 100, 1),   -- 13
(N'Cheeseburger',         3, 2, 250.00,  95, 1),   -- 14
(N'Tavuk Burger',         3, 2, 210.00, 110, 1),   -- 15
(N'Patates Kızartması',   3, 4,  90.00, 150, 1),   -- 16
(N'Pizza Margarita',      3, 1, 260.00,  60, 1),   -- 17
(N'Pizza Karışık',        3, 1, 310.00,  55, 1),   -- 18
(N'Künefe',               4, 5, 160.00,  70, 1),   -- 19
(N'Baklava (6 Dilim)',    4, 5, 140.00,  80, 1),   -- 20
(N'Sütlaç',               4, 5,  95.00,  75, 1),   -- 21
(N'Cheesecake',           4, 5, 150.00,  50, 1),   -- 22
(N'Profiterol',           4, 5, 130.00,  60, 1),   -- 23
(N'Ayran',                5, 3,  40.00, 200, 1),   -- 24
(N'Kola',                 5, 3,  60.00, 180, 1),   -- 25
(N'Limonata',             5, 3,  75.00, 140, 1),   -- 26
(N'Türk Kahvesi',         5, 3,  70.00, 150, 1),   -- 27
(N'Çay',                  5, 3,  25.00, 300, 1),   -- 28
(N'Su',                   5, 3,  20.00, 400, 1);   -- 29 (hic satilmamis urun ornegi)
GO

/* ---- Musteriler (ID: 1-12) ------------------------------------ */
INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Eposta, KayitTarihi) VALUES
(N'Ayşe',   N'Yılmaz',  N'0532 111 22 33', N'ayse.yilmaz@example.com',   DATEADD(day, -120, SYSDATETIME())), -- 1
(N'Mehmet', N'Demir',   N'0533 222 33 44', N'mehmet.demir@example.com',  DATEADD(day, -100, SYSDATETIME())), -- 2
(N'Zeynep', N'Kaya',    N'0534 333 44 55', N'zeynep.kaya@example.com',   DATEADD(day,  -95, SYSDATETIME())), -- 3
(N'Emre',   N'Çelik',   N'0535 444 55 66', N'emre.celik@example.com',    DATEADD(day,  -80, SYSDATETIME())), -- 4
(N'Elif',   N'Şahin',   N'0536 555 66 77', N'elif.sahin@example.com',    DATEADD(day,  -70, SYSDATETIME())), -- 5
(N'Burak',  N'Aydın',   N'0537 666 77 88', N'burak.aydin@example.com',   DATEADD(day,  -60, SYSDATETIME())), -- 6
(N'Selin',  N'Koç',     N'0538 777 88 99', N'selin.koc@example.com',     DATEADD(day,  -45, SYSDATETIME())), -- 7
(N'Can',    N'Arslan',  N'0539 888 99 00', N'can.arslan@example.com',    DATEADD(day,  -30, SYSDATETIME())), -- 8
(N'Deniz',  N'Yıldız',  N'0541 999 00 11', N'deniz.yildiz@example.com',  DATEADD(day,  -20, SYSDATETIME())), -- 9
(N'Ece',    N'Öztürk',  N'0542 101 11 22', N'ece.ozturk@example.com',    DATEADD(day,  -10, SYSDATETIME())), -- 10
(N'Mert',   N'Aksoy',   N'0543 202 22 33', N'mert.aksoy@example.com',    DATEADD(day,   -5, SYSDATETIME())), -- 11 (siparis vermedi)
(N'Gizem',  N'Polat',   N'0544 303 33 44', N'gizem.polat@example.com',   DATEADD(day,   -2, SYSDATETIME())); -- 12 (siparis vermedi)
GO

/* ---- Siparisler ve Satislar ----------------------------------- */
DECLARE @S01 INT, @S02 INT, @S03 INT, @S04 INT, @S05 INT, @S06 INT,
        @S07 INT, @S08 INT, @S09 INT, @S10 INT, @S11 INT, @S12 INT,
        @S13 INT, @S14 INT, @S15 INT, @S16 INT, @S17 INT, @S18 INT;

/* S01 - Ayse Yilmaz - 60 gun once - Teslim Edildi */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (1, 1, DATEADD(day, -60, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S01 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S01, @UrunID = 1,  @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S01, @UrunID = 6,  @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S01, @UrunID = 24, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S01, @UrunID = 21, @Adet = 1;

/* S02 - Mehmet Demir - 52 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (2, 4, DATEADD(day, -52, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S02 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S02, @UrunID = 7,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S02, @UrunID = 19, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S02, @UrunID = 25, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S02, @UrunID = 5,  @Adet = 1;

/* S03 - Zeynep Kaya - 44 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (3, 2, DATEADD(day, -44, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S03 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S03, @UrunID = 11, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S03, @UrunID = 26, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S03, @UrunID = 20, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S03, @UrunID = 1,  @Adet = 1;

/* S04 - Ayse Yilmaz - 36 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (1, 5, DATEADD(day, -36, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S04 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S04, @UrunID = 8,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S04, @UrunID = 24, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S04, @UrunID = 21, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S04, @UrunID = 4,  @Adet = 1;

/* S05 - Emre Celik - 29 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (4, 3, DATEADD(day, -29, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S05 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S05, @UrunID = 14, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S05, @UrunID = 16, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S05, @UrunID = 25, @Adet = 2;

/* S06 - Elif Sahin - 23 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (5, 6, DATEADD(day, -23, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S06 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S06, @UrunID = 9,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S06, @UrunID = 1,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S06, @UrunID = 22, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S06, @UrunID = 28, @Adet = 2;

/* S07 - Burak Aydin - 18 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (6, 1, DATEADD(day, -18, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S07 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S07, @UrunID = 18, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S07, @UrunID = 26, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S07, @UrunID = 23, @Adet = 1;

/* S08 - Mehmet Demir - 14 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (2, 7, DATEADD(day, -14, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S08 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S08, @UrunID = 12, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S08, @UrunID = 5,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S08, @UrunID = 24, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S08, @UrunID = 19, @Adet = 1;

/* S09 - Selin Koc - 11 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (7, 3, DATEADD(day, -11, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S09 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S09, @UrunID = 7,  @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S09, @UrunID = 25, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S09, @UrunID = 20, @Adet = 1;

/* S10 - Can Arslan - 8 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (8, 2, DATEADD(day, -8, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S10 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S10, @UrunID = 10, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S10, @UrunID = 28, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S10, @UrunID = 21, @Adet = 1;

/* S11 - Deniz Yildiz - 6 gun once (buyuk siparis) */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (9, 8, DATEADD(day, -6, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S11 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S11, @UrunID = 11, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S11, @UrunID = 6,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S11, @UrunID = 24, @Adet = 3;
EXEC dbo.sp_SatisEkle @SiparisID = @S11, @UrunID = 19, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S11, @UrunID = 20, @Adet = 1;

/* S12 - Ece Ozturk - 4 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (10, 4, DATEADD(day, -4, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S12 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S12, @UrunID = 17, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S12, @UrunID = 15, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S12, @UrunID = 16, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S12, @UrunID = 25, @Adet = 2;

/* S13 - Ayse Yilmaz - 3 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (1, 2, DATEADD(day, -3, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S13 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S13, @UrunID = 6,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S13, @UrunID = 1,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S13, @UrunID = 26, @Adet = 1;

/* S14 - Zeynep Kaya - 2 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (3, 5, DATEADD(day, -2, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S14 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S14, @UrunID = 9,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S14, @UrunID = 20, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S14, @UrunID = 27, @Adet = 1;

/* S15 - Emre Celik - 1 gun once */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (4, 1, DATEADD(day, -1, SYSDATETIME()), N'Teslim Edildi', 0);
SET @S15 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S15, @UrunID = 13, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S15, @UrunID = 14, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S15, @UrunID = 16, @Adet = 2;
EXEC dbo.sp_SatisEkle @SiparisID = @S15, @UrunID = 24, @Adet = 2;

/* S16 - Elif Sahin - 10 gun once - IPTAL edilmis siparis ornegi */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (5, 6, DATEADD(day, -10, SYSDATETIME()), N'Hazırlanıyor', 0);
SET @S16 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S16, @UrunID = 12, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S16, @UrunID = 25, @Adet = 1;
UPDATE dbo.Siparisler SET Durum = N'İptal' WHERE SiparisID = @S16;

/* S17 - Burak Aydin - 3 saat once - Hazirlaniyor */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (6, 3, DATEADD(hour, -3, SYSDATETIME()), N'Hazırlanıyor', 0);
SET @S17 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S17, @UrunID = 7,  @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S17, @UrunID = 24, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S17, @UrunID = 19, @Adet = 1;

/* S18 - Selin Koc - 1 saat once - Hazirlaniyor */
INSERT INTO dbo.Siparisler (MusteriID, MasaNo, SiparisTarihi, Durum, ToplamTutar)
VALUES (7, 2, DATEADD(hour, -1, SYSDATETIME()), N'Hazırlanıyor', 0);
SET @S18 = SCOPE_IDENTITY();
EXEC dbo.sp_SatisEkle @SiparisID = @S18, @UrunID = 14, @Adet = 1;
EXEC dbo.sp_SatisEkle @SiparisID = @S18, @UrunID = 25, @Adet = 1;
GO
