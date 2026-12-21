# 🍽️ Restoran Otomasyonu — VTYS Final Projesi

MSSQL (SQL Server) + C# WinForms ile geliştirilmiş **restoran sipariş, satış, stok ve ciro otomasyonu**.
Tüm veritabanı işlemleri **stored procedure** üzerinden yapılır; uygulama içinde gömülü SQL sorgusu yoktur.

> **Proje Planı Takibi:** Aşağıdaki liste, her adım tamamlandıkça anlık olarak güncellenir.

---

## 📋 Proje Planı (Adım Adım İlerleme)

- [x] **1. README.md oluşturuldu** ve tüm plan adım adım bu dosyaya yazıldı
- [x] **2. MSSQL'de `RestoranDB` veritabanı oluşturuldu** (Türkçe collation: `Turkish_CI_AS`)
- [x] **3. 6 tablo 3N normalizasyona uygun oluşturuldu:** `Kategoriler`, `Tedarikciler`, `Urunler`, `Musteriler`, `Siparisler`, `Satislar`
- [x] **4. İlişkiler (PK/FK) kuruldu ve ER diyagramı hazırlandı** (tüm tablolar birbiriyle ilişkili)
- [x] **5. PK dışı index'ler oluşturuldu** (arama için: `Urunler.UrunAdi`, `Musteriler.Telefon`, `Siparisler.SiparisTarihi` + FK index'leri)
- [x] **6. Her tablo için 4 CRUD stored procedure yazıldı** (6 tablo × 4 = 24 SP)
- [x] **7. Rapor / özel sorgu stored procedure'leri yazıldı** (en pahalı ürün, en çok alışveriş yapan müşteri vb.)
- [x] **8. SELECT sorguları view olarak hazırlandı** (9 view)
- [x] **9. Trigger'lar yazıldı:** `Satislar` AFTER INSERT/UPDATE/DELETE (stok + toplam tutar) ve `Urunler` INSTEAD OF DELETE (satışı olan ürünü silmek yerine pasife alma)
- [x] **10. Örnek veriler (seed) yüklendi**
- [x] **11. Tüm script'ler MSSQL'de çalıştırıldı ve doğrulandı**
- [x] **12. C# WinForms otomasyon arayüzü geliştirildi** (tüm çağrılar `CommandType.StoredProcedure`, sorgu metni yok)
- [x] **13. Uygulama çalıştırıldı, test edildi ve ekran görüntüleri alındı**
- [x] **14. README diyagram ve görsellerle güncellendi**
- [x] **15. Git deposu başlatıldı — 1. commit (bugün)**
- [x] **16. 2. commit (yarın)**
- [ ] **17. 3. commit (Salı) ve GitHub'a yüklendi**

---

## 🛠️ Teknolojiler

| Katman | Teknoloji |
|---|---|
| Veritabanı | Microsoft SQL Server 2025 (MSSQL) |
| Arayüz | C# WinForms (.NET 10) |
| Veri erişimi | `Microsoft.Data.SqlClient` — yalnızca `CommandType.StoredProcedure` |
| Yönetim aracı | SQL Server Management Studio (SSMS) |
| Sürüm kontrol | Git / GitHub |

---

## 🗄️ Veritabanı Tasarımı

### ER Diyagramı

![RestoranDB ER Diyagramı](Diagrams/restoran-er-diagram.png)

*(Vektör hali: [`Diagrams/restoran-er-diagram.svg`](Diagrams/restoran-er-diagram.svg) — SSMS'te de `Veritabanı Diyagramları` klasöründen aynı şema çizilebilir.)*

### Tablolar ve İlişkiler (3N Normalizasyon)

| Tablo | Açıklama | İlişkiler |
|---|---|---|
| `Kategoriler` | Menü kategorileri | 1 → N `Urunler` |
| `Tedarikciler` | Ürün tedarikçileri | 1 → N `Urunler` |
| `Urunler` | Menüdeki ürünler (fiyat, stok, aktiflik) | N → 1 `Kategoriler`, N → 1 `Tedarikciler`; 1 → N `Satislar` |
| `Musteriler` | Restoran müşterileri | 1 → N `Siparisler` |
| `Siparisler` | Sipariş başlıkları (musteri, masa, tarih, durum, toplam tutar) | N → 1 `Musteriler`; 1 → N `Satislar` |
| `Satislar` | Sipariş satırları (satılan ürün, adet, birim fiyat) | N → 1 `Siparisler`, N → 1 `Urunler` |

**3N Normalizasyon özeti:**
- Her tabloda tek anlamlı birincil anahtar (ID) vardır; tekrar eden veri grupları yoktur (1N).
- Kategori adı, tedarikçi firma bilgileri, müşteri bilgileri ve ürün fiyatı yalnızca kendi tablolarında tutulur; diğer tablolar yalnızca ID ile referans verir (2N).
- Ürün adı → kategori/tedarikçi gibi geçişli bağımlılıklar ayrı tablolara ayrılmıştır (3N).
- `Satislar.BirimFiyat`, satış anındaki fiyatı saklar (fiyat değişse bile geçmiş satış bozulmaz).

### View'lar (Select Sorguları)

| View | Açıklama |
|---|---|
| `vw_SiparisOzet` | Sipariş + müşteri adı + kalem sayısı + toplam adet + tutar |
| `vw_SatisOzet` | Satış satırı + ürün + kategori + tedarikçi + satır tutarı |
| `vw_EnPahaliUrunler` | Ürün + kategori + tedarikçi + fiyat + stok |
| `vw_MusteriSiparisOzeti` | Müşteri bazlı sipariş sayısı, toplam harcama, alınan ürün adedi |
| `vw_UrunSatisRaporu` | Ürün bazlı satılan adet ve toplam ciro (iptaller hariç) |
| `vw_KategoriSatisRaporu` | Kategori bazlı ürün çeşidi, satılan adet ve ciro |
| `vw_AylikCiro` | Yıl/ay bazlı sipariş sayısı ve ciro |
| `vw_SiparisVermeyenMusteriler` | Hiç sipariş vermemiş müşteriler |
| `vw_TedarikciUrunOzeti` | Tedarikçi bazlı ürün çeşidi, toplam stok ve stok değeri |

### Stored Procedure'ler

#### CRUD Stored Procedure'leri (6 tablo × 4 = 24 SP)

| Tablo | Ekle | Listele | Güncelle | Sil |
|---|---|---|---|---|
| `Kategoriler` | `sp_KategoriEkle` | `sp_KategoriListele` | `sp_KategoriGuncelle` | `sp_KategoriSil` |
| `Tedarikciler` | `sp_TedarikciEkle` | `sp_TedarikciListele` | `sp_TedarikciGuncelle` | `sp_TedarikciSil` |
| `Urunler` | `sp_UrunEkle` | `sp_UrunListele` | `sp_UrunGuncelle` | `sp_UrunSil` *(INSTEAD OF DELETE)* |
| `Musteriler` | `sp_MusteriEkle` | `sp_MusteriListele` | `sp_MusteriGuncelle` | `sp_MusteriSil` |
| `Siparisler` | `sp_SiparisEkle` | `sp_SiparisListele` | `sp_SiparisGuncelle` | `sp_SiparisSil` |
| `Satislar` | `sp_SatisEkle` | `sp_SatisListele` | `sp_SatisGuncelle` | `sp_SatisSil` |

- `sp_UrunListele`, `sp_MusteriListele`, `sp_SiparisListele` opsiyonel `@Arama` parametresiyle arama yapar (index'lenen kolonlar).
- `sp_UrunListele` ayrıca `Durum` kolonunu (`Aktif` / `Pasif`) döndürür; arayüzde yeşil/kırmızı renkle gösterilir.
- Silme SP'leri ilişkili kayıt varsa anlamlı Türkçe hata mesajı döndürür (`THROW`).
- `sp_SatisEkle` birim fiyatı üründen otomatik alır; stok düşümü ve toplam tutar trigger'larla hesaplanır.

#### Rapor / Özel Sorgu Stored Procedure'leri (11 SP)

| Stored Procedure | Açıklama |
|---|---|
| `sp_Rapor_EnPahaliUrunler` | En pahalı ürünler (varsayılan ilk 5) |
| `sp_Rapor_EnCokHarcayanMusteriler` | En çok harcayan müşteriler |
| `sp_Rapor_EnCokUrunAlanMusteriler` | En çok ürün satın alan müşteriler (adet bazında) |
| `sp_Rapor_EnCokSatanUrunler` | En çok satan ürünler |
| `sp_Rapor_UrunSatisRaporu` | Tüm ürünlerin satış raporu |
| `sp_Rapor_KategoriSatisRaporu` | Kategori bazlı satış raporu |
| `sp_Rapor_AylikCiro` | Aylık ciro raporu |
| `sp_Rapor_SiparisVermeyenMusteriler` | Sipariş vermeyen müşteriler |
| `sp_Rapor_TedarikciOzeti` | Tedarikçi bazlı stok değeri |
| `sp_Rapor_SiparisOzet` | Son N siparişin özeti |
| `sp_DashboardOzet` | Dashboard özet kartları (sipariş, ciro, müşteri, ürün sayıları) |

### Trigger'lar

| Trigger | Tablo / Olay | Görevi |
|---|---|---|
| `trg_Satislar_AfterInsert` | `Satislar` — AFTER INSERT | Stoğu düşer (yetersizse `THROW` ile engeller), siparişin `ToplamTutar`'ını hesaplar |
| `trg_Satislar_AfterUpdate` | `Satislar` — AFTER UPDATE | Adet farkına göre stoğu günceller, sipariş toplamını yeniden hesaplar |
| `trg_Satislar_AfterDelete` | `Satislar` — AFTER DELETE | Silinen adet kadar stoğu geri yükler, sipariş toplamını yeniden hesaplar |
| `trg_Urunler_InsteadOfDelete` | `Urunler` — INSTEAD OF DELETE | Satış kaydı olan ürünü silmez, `Aktif = 0` yapar; satışı olmayanı fiziksel olarak siler |

### Index'ler (11 PK dışı index + 2 UNIQUE kısıt = 13)

| Index | Tablo / Kolon |
|---|---|
| `IX_Urunler_UrunAdi` | `Urunler(UrunAdi)` — arama |
| `IX_Musteriler_Telefon` | `Musteriler(Telefon)` — arama |
| `IX_Musteriler_AdSoyad` | `Musteriler(Ad, Soyad)` — arama |
| `IX_Siparisler_SiparisTarihi` | `Siparisler(SiparisTarihi)` — tarih aralığı |
| `IX_Siparisler_Durum` | `Siparisler(Durum)` — durum filtresi |
| `IX_Urunler_KategoriID` | `Urunler(KategoriID)` — FK |
| `IX_Urunler_TedarikciID` | `Urunler(TedarikciID)` — FK |
| `IX_Siparisler_MusteriID` | `Siparisler(MusteriID)` — FK |
| `IX_Satislar_SiparisID` | `Satislar(SiparisID)` — FK |
| `IX_Satislar_UrunID` | `Satislar(UrunID)` — FK |
| `IX_Tedarikciler_Sehir` | `Tedarikciler(Sehir)` — arama |
| `UQ_Kategoriler_Ad` | `Kategoriler(KategoriAdi)` — UNIQUE kısıt |
| `UQ_Tedarikciler_Firma` | `Tedarikciler(FirmaAdi)` — UNIQUE kısıt |

### Örnek Veriler (Seed)

- **5** kategori, **6** tedarikçi, **29** ürün, **12** müşteri, **18** sipariş, **62** satış satırı
- Siparişler: 15 "Teslim Edildi", 2 "Hazırlanıyor", 1 "İptal"
- Sipariş vermeyen 2 müşteri: Mert Aksoy, Gizem Polat
- Hiç satılmamış ürünler: Günün Çorbası, Su
- Tarihler kurulum gününden geriye doğru (~2 ay) dağıtılmıştır; aylık ciro raporu 3 ayı kapsar.

---

## 🚀 Kurulum

### 1) Veritabanı

`Database` klasöründeki script'ler sırayla çalıştırılır (veya tek komutla `Setup.sql`):

```powershell
cd Database
sqlcmd -S localhost -E -C -f 65001 -i Setup.sql
```

`Setup.sql` sırasıyla şunları çalıştırır: `01_CreateDatabase` → `02_Tables` → `03_Indexes` → `04_Views` → `05_CRUD_StoredProcedures` → `06_Report_StoredProcedures` → `07_Triggers` → `08_SeedData`.

> `Setup.sql`, `RestoranDB`'yi **silip yeniden oluşturur** (temiz kurulum). Mevcut verileri siler.

### 2) Uygulama

**Gereksinimler:** Windows, .NET 10 SDK ve çalışan SQL Server (`localhost`, Windows kimlik doğrulaması).

```powershell
# Proje kök klasöründe:
dotnet run --project RestoranApp
```

veya derlenmiş exe doğrudan çalıştırılır:

```powershell
.\RestoranApp\bin\Debug\net10.0-windows\RestoranApp.exe
```

- Bağlantı dizesi `RestoranApp/Data/DbHelper.cs` içindedir: `Server=localhost;Database=RestoranDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;`
- Uygulamadaki **tüm** veri işlemleri (listeleme, ekleme, güncelleme, silme, raporlar, dashboard) yalnızca **stored procedure** çağrılarıyla (`CommandType.StoredProcedure`) yapılır; kod içinde gömülü SQL cümlesi yoktur.
- Sol menüden ekranlar: **Dashboard**, **Siparişler** (sipariş + satış kalemleri), **Ürünler**, **Kategoriler**, **Müşteriler**, **Tedarikçiler**, **Raporlar** (10 özel rapor + `@Adet` parametresi).

---

## 📸 Ekran Görüntüleri

> Tüm ekran görüntüleri `Setup.sql` ile temiz kurulum yapıldıktan sonra uygulamadan alınmıştır.

### Dashboard
Özet kartlar (`sp_DashboardOzet`), en çok satan ürünler, aylık ciro ve son siparişler.

![Dashboard](Docs/screenshots/01_dashboard.png)

### Siparişler ve Satış Kalemleri
Sipariş CRUD işlemleri + seçili siparişin satış kalemleri (ekle / adet güncelle / sil). Stok ve toplam tutar trigger'larla otomatik güncellenir.

![Siparişler](Docs/screenshots/02_siparisler.png)

### Ürünler
Ürün listeleme (arama), ekleme, güncelleme ve silme. Satışı olan ürün silinmek istendiğinde `INSTEAD OF DELETE` trigger'ı pasife alır.

![Ürünler](Docs/screenshots/03_urunler.png)

### Kategoriler
Kategori listeleme, ekleme, güncelleme ve silme.

![Kategoriler](Docs/screenshots/04_kategoriler.png)

### Müşteriler
Müşteri listeleme (ad, soyad, telefon araması), ekleme, güncelleme ve silme.

![Müşteriler](Docs/screenshots/05_musteriler.png)

### Tedarikçiler
Tedarikçi listeleme, ekleme, güncelleme ve silme.

![Tedarikçiler](Docs/screenshots/06_tedarikciler.png)

### Raporlar
Özel sorgu stored procedure'leri (en pahalı ürünler, en çok harcayan müşteriler, aylık ciro, sipariş vermeyen müşteriler...). `@Adet` parametresi ile kayıt sayısı değiştirilebilir.

![Raporlar](Docs/screenshots/07_raporlar.png)

### INSTEAD OF DELETE Trigger — Ürün Silme
Ayran'ın satış kaydı bulunduğu için silinmez, `Aktif = 0` yapılarak pasif duruma alınır:

![INSTEAD OF DELETE](Docs/screenshots/08_instead_of_delete.png)

---

## ✅ Test Edilen Senaryolar

| Modül | Doğrulanan senaryo | Sonuç |
|---|---|---|
| Kategoriler | Ekle → Güncelle → Temizle → Sil (onaylı) | ✅ Kayıt sayısı 5 → 6 → 5 |
| Ürünler | Arama (`UrunAdi` index), ekle/güncelle, **satışı olmayan** ürünü silme | ✅ Fiziksel silme (`Su`) |
| Ürünler | **Satışı olan** ürünü silme (`Ayran`) | ✅ `INSTEAD OF DELETE` → pasif (`Durum = Pasif`) |
| Siparişler | Yeni sipariş ekleme, masa/durum güncelleme, silme | ✅ Sipariş #19 oluşturuldu, güncellendi, silindi |
| Satış Kalemleri | Kalem ekleme (`Kola × 2`), adet güncelleme (`× 3`), kalem silme | ✅ Toplam 520 → 640 → 700 → 520 ₺; stok geri yüklendi |
| Stok kontrolü | Yetersiz stokla satış ekleme denemesi (`Kola × 9999`) | ✅ `THROW` mesajı: "Yetersiz stok! ..." |
| Raporlar | En Pahalı Ürünler, Aylık Ciro, Sipariş Vermeyen Müşteriler, En Çok Satan Ürünler | ✅ 5 / 3 / 2 satır; `@Adet = 3` → 3 satır |

---

## 📁 Proje Yapısı

```
├── README.md
├── .gitignore
├── Database/                  # MSSQL script'leri
│   ├── 01_CreateDatabase.sql
│   ├── 02_Tables.sql
│   ├── 03_Indexes.sql
│   ├── 04_Views.sql
│   ├── 05_CRUD_StoredProcedures.sql
│   ├── 06_Report_StoredProcedures.sql
│   ├── 07_Triggers.sql
│   ├── 08_SeedData.sql
│   ├── 09_OrnekSorgular.sql
│   └── Setup.sql
├── Diagrams/                  # ER diyagramı (SVG + PNG)
├── Docs/
│   └── screenshots/           # 8 ekran görüntüsü (README'de kullanılır)
└── RestoranApp/               # C# WinForms otomasyonu
    ├── Program.cs             # tr-TR kültür ayarı + MainForm başlangıcı
    ├── MainForm.cs            # koyu sidebar, üst başlık, ekran yönlendirme
    ├── Data/
    │   └── DbHelper.cs        # yalnızca CommandType.StoredProcedure çağrıları
    ├── UI/
    │   └── Ui.cs              # renk paleti, font/buton/grid/mesaj yardımcıları
    └── Views/                 # Dashboard, Siparişler, Ürünler, Kategoriler,
                               # Müşteriler, Tedarikçiler, Raporlar + CrudViewBase
```

---

## 👥 Ekip / Katkı
Bu proje VTYS dersi final projesi kapsamında hazırlanmıştır.
