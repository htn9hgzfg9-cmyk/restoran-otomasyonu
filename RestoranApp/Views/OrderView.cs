using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>
/// Siparişler ekranı: sipariş başlığı (CRUD) + seçili siparişin satış kalemleri
/// (Satislar tablosu: ekle / adet güncelle / sil). Tüm işlemler stored procedure
/// çağrılarıyla yapılır; stok ve toplam tutar trigger'lar tarafından güncellenir.
/// </summary>
internal sealed class OrderView : CrudViewBase
{
    private static readonly string[] Durumlar = { "Hazırlanıyor", "Teslim Edildi", "İptal" };

    private readonly ComboBox _cbMusteri;
    private readonly NumericUpDown _numMasa;
    private readonly ComboBox _cbDurum;
    private readonly TextBox _txtTarih;

    // ---- Sipariş kalemleri (Satislar) paneli ----
    private readonly Panel _detailPanel = new() { Dock = DockStyle.Bottom, Height = 192, BackColor = Ui.Card, Padding = new Padding(14, 2, 14, 10) };
    private readonly DataGridView _lineGrid = Ui.MakeGrid(cellFont: 9f, headerFont: 8.5f, rowHeight: 30, headerHeight: 34);
    private readonly ComboBox _cbUrun = new();
    private readonly NumericUpDown _numAdet = new();
    private readonly Label _lblDetailTitle = Ui.MakeLabel("Sipariş Kalemleri", 10.5f, FontStyle.Bold);
    private readonly Label _lblDetailInfo = Ui.MakeLabel("Kalem eklemek için önce soldan bir sipariş seçin.", 9f, FontStyle.Regular, Ui.Muted);
    private readonly Panel _toolbar = new() { Dock = DockStyle.Top, Height = 42, BackColor = Ui.Card };

    private DataTable _lines = new();
    private int? _selectedLineId;
    private string _selectedOrderDurum = "";
    private bool _loadingLines;

    public OrderView()
        : base("Siparişler", "sipariş", "SiparisID", hasSearch: true,
               searchPlaceholder: "Müşteri veya durum ara...", formWidth: 350)
    {
        SetFormTitle("Sipariş Bilgileri");
        BuildColumns();

        _cbMusteri = AddComboField("Müşteri *");
        _numMasa = AddNumericField("Masa No (0 = paket / masa yok)", 0m, 999m, 0);
        _cbDurum = AddComboField("Durum *");
        _cbDurum.Items.AddRange(Durumlar);
        _txtTarih = AddTextField("Sipariş Tarihi");
        _txtTarih.ReadOnly = true;
        _txtTarih.BackColor = Ui.InputBack;
        _txtTarih.TabStop = false;

        BuildDetailPanel();

        ClearForm();
    }

    // ------------------------------------------------------------------ grid
    protected override void BuildColumns()
    {
        Grid.Columns.Add(Ui.Col("SiparisID", "No", 9f, null, DataGridViewContentAlignment.MiddleCenter));
        Grid.Columns.Add(Ui.Col("MusteriAdSoyad", "Müşteri", 27f));
        Grid.Columns.Add(Ui.Col("MasaNo", "Masa", 9f, null, DataGridViewContentAlignment.MiddleCenter));
        Grid.Columns.Add(Ui.Col("SiparisTarihi", "Tarih", 21f, "dd.MM.yyyy HH:mm"));
        Grid.Columns.Add(Ui.Col("Durum", "Durum", 15f, null, DataGridViewContentAlignment.MiddleCenter));
        Grid.Columns.Add(Ui.Col("ToplamTutar", "Tutar (₺)", 15f, "N2", DataGridViewContentAlignment.MiddleRight));

        Grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (Grid.Columns[e.ColumnIndex].Name == "Durum" && e.Value is string durum)
            {
                e.CellStyle.ForeColor = durum switch
                {
                    "Teslim Edildi" => Ui.Success,
                    "İptal" => Ui.Danger,
                    _ => Ui.Accent
                };
                e.CellStyle.Font = Ui.F(8.5f, FontStyle.Bold);
            }
        };
    }

    protected override DataTable LoadTable()
    {
        return DbHelper.CallTable("sp_SiparisListele", NullText("@Arama", SearchText));
    }

    // ------------------------------------------------------------------ form
    protected override void FillForm(DataRow row)
    {
        _txtTarih.Text = row["SiparisTarihi"] == DBNull.Value
            ? ""
            : Convert.ToDateTime(row["SiparisTarihi"]).ToString("dd.MM.yyyy HH:mm");

        if (_cbMusteri.DataSource is DataTable musteriler)
        {
            _cbMusteri.SelectedValue = row["MusteriID"];
            if (_cbMusteri.SelectedIndex < 0 && musteriler.Rows.Count > 0) _cbMusteri.SelectedIndex = 0;
        }
        int masa = row["MasaNo"] == DBNull.Value ? 0 : Convert.ToInt32(row["MasaNo"]);
        _numMasa.Value = Math.Min(Math.Max(masa, 0), (int)_numMasa.Maximum);

        string durum = row["Durum"]?.ToString() ?? "Hazırlanıyor";
        _cbDurum.SelectedItem = Durumlar.Contains(durum) ? durum : "Hazırlanıyor";

        LoadLines(Convert.ToInt32(row["SiparisID"]), durum);
    }

    protected override void ClearForm()
    {
        _txtTarih.Text = "";
        _cbMusteri.SelectedIndex = _cbMusteri.Items.Count > 0 ? 0 : -1;
        _numMasa.Value = 0m;
        _cbDurum.SelectedItem = "Hazırlanıyor";
        ClearLines();
    }

    private bool Validate(out int musteriId, out int? masaNo, out string durum)
    {
        musteriId = 0;
        masaNo = null;
        durum = _cbDurum.SelectedItem?.ToString() ?? "Hazırlanıyor";

        if (_cbMusteri.SelectedValue == null)
        {
            Ui.Warn(this, "Müşteri seçmelisiniz.");
            return false;
        }
        musteriId = Convert.ToInt32(_cbMusteri.SelectedValue);
        int masa = (int)_numMasa.Value;
        masaNo = masa > 0 ? masa : null;
        return true;
    }

    protected override bool InsertRecord()
    {
        if (!Validate(out int musteriId, out int? masaNo, out string durum)) return false;

        object? yeniId = DbHelper.CallScalar("sp_SiparisEkle",
            new SqlParameter("@MusteriID", musteriId),
            DbHelper.NullInt("@MasaNo", masaNo),
            new SqlParameter("@Durum", durum));
        PendingSelectId = Convert.ToInt32(yeniId);
        return true;
    }

    protected override bool UpdateRecord()
    {
        if (!SelectedId.HasValue) return false;
        if (!Validate(out int musteriId, out int? masaNo, out string durum)) return false;

        DbHelper.CallNonQuery("sp_SiparisGuncelle",
            new SqlParameter("@SiparisID", SelectedId.Value),
            new SqlParameter("@MusteriID", musteriId),
            DbHelper.NullInt("@MasaNo", masaNo),
            new SqlParameter("@Durum", durum));
        return true;
    }

    protected override bool DeleteRecord()
    {
        if (!SelectedId.HasValue) return false;
        // sp_SiparisSil önce satış kalemlerini (trigger stokları geri yükler), sonra siparişi siler.
        DbHelper.CallNonQuery("sp_SiparisSil", new SqlParameter("@SiparisID", SelectedId.Value));
        return true;
    }

    public override void RefreshData()
    {
        RunSafe(() =>
        {
            LoadCustomers();
            LoadProducts();
            Reload(SelectedId);
        });
    }

    private void LoadCustomers()
    {
        object? onceki = _cbMusteri.SelectedValue;
        var musteriler = DbHelper.CallTable("sp_MusteriListele");
        if (!musteriler.Columns.Contains("AdSoyad"))
        {
            var adSoyad = musteriler.Columns.Add("AdSoyad", typeof(string));
            adSoyad.Expression = "Ad + ' ' + Soyad";
        }

        _cbMusteri.DisplayMember = "AdSoyad";
        _cbMusteri.ValueMember = "MusteriID";
        _cbMusteri.DataSource = musteriler;
        if (onceki != null) _cbMusteri.SelectedValue = onceki;
    }

    private void LoadProducts()
    {
        var urunler = DbHelper.CallTable("sp_UrunListele", NullText("@Arama", null));
        var view = new DataView(urunler) { RowFilter = "Aktif = true" };

        // Görünen ad: "Ürün Adı — 123,45 ₺"
        var gosterim = new DataTable();
        gosterim.Columns.Add("UrunID", typeof(int));
        gosterim.Columns.Add("Gosterim", typeof(string));
        foreach (DataRowView row in view)
        {
            gosterim.Rows.Add(
                Convert.ToInt32(row["UrunID"]),
                $"{row["UrunAdi"]} — {Convert.ToDecimal(row["Fiyat"]):N2} ₺");
        }

        object? onceki = _cbUrun.SelectedValue;
        _cbUrun.DisplayMember = "Gosterim";
        _cbUrun.ValueMember = "UrunID";
        _cbUrun.DataSource = gosterim;
        if (onceki != null) _cbUrun.SelectedValue = onceki;
        if (_cbUrun.SelectedIndex < 0 && gosterim.Rows.Count > 0) _cbUrun.SelectedIndex = 0;
    }

    // ------------------------------------------------------------------ kalem paneli
    private void BuildDetailPanel()
    {
        _lblDetailTitle.Location = new Point(0, 4);
        _lblDetailInfo.Location = new Point(_lblDetailTitle.Right + 12, 7);

        var header = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Ui.Card };
        header.Controls.Add(_lblDetailTitle);
        header.Controls.Add(_lblDetailInfo);

        // Araç çubuğu (ürün seç + adet + ekle / güncelle / sil)
        _cbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbUrun.FlatStyle = FlatStyle.Standard;
        _cbUrun.Font = Ui.F(9.5f);
        _cbUrun.Width = 190;
        _cbUrun.Margin = new Padding(0, 4, 6, 0);

        _numAdet.Font = Ui.F(9.5f);
        _numAdet.Minimum = 1m;
        _numAdet.Maximum = 9999m;
        _numAdet.Value = 1m;
        _numAdet.Width = 54;
        _numAdet.Margin = new Padding(0, 4, 6, 0);

        var btnEkle = Ui.MakeButton("＋ Kaleme Ekle", Ui.Accent, null, 30, 8.5f);
        btnEkle.Width = 118;
        btnEkle.Margin = new Padding(0, 3, 6, 0);

        var btnGuncelle = Ui.MakeButton("Adedi Güncelle", Ui.InfoColor, null, 30, 8.5f);
        btnGuncelle.Width = 118;
        btnGuncelle.Margin = new Padding(0, 3, 6, 0);

        var btnSil = Ui.MakeButton("Kalemi Sil", Ui.Danger, null, 30, 8.5f);
        btnSil.Width = 88;
        btnSil.Margin = new Padding(0, 3, 0, 0);

        var toolbarFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Ui.Card,
            Margin = new Padding(0)
        };
        toolbarFlow.Controls.AddRange(new Control[] { _cbUrun, _numAdet, btnEkle, btnGuncelle, btnSil });
        _toolbar.Controls.Add(toolbarFlow);

        // Kalem grid'i
        _lineGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _lineGrid.Columns.Add(Ui.Col("UrunAdi", "Ürün", 34f));
        _lineGrid.Columns.Add(Ui.Col("KategoriAdi", "Kategori", 20f));
        _lineGrid.Columns.Add(Ui.Col("Adet", "Adet", 10f, null, DataGridViewContentAlignment.MiddleCenter));
        _lineGrid.Columns.Add(Ui.Col("BirimFiyat", "Birim Fiyat (₺)", 18f, "N2", DataGridViewContentAlignment.MiddleRight));
        _lineGrid.Columns.Add(Ui.Col("SatirTutari", "Satır Tutarı (₺)", 18f, "N2", DataGridViewContentAlignment.MiddleRight));

        _lineGrid.SelectionChanged += (_, _) =>
        {
            if (_loadingLines) return;
            SelectedLineChanged();
        };

        _detailPanel.Controls.Add(_lineGrid);    // Fill
        _detailPanel.Controls.Add(_toolbar);     // Top
        _detailPanel.Controls.Add(header);       // Top (en üstte)

        // CrudViewBase içindeki grid kartına alt panel olarak ekle
        GridCard.Controls.Add(_detailPanel);

        btnEkle.Click += (_, _) => RunSafe(() =>
        {
            if (!SelectedId.HasValue) { Ui.Warn(this, "Önce listeden sipariş seçin."); return; }
            if (_cbUrun.SelectedValue == null) { Ui.Warn(this, "Eklenecek ürünü seçin."); return; }

            DbHelper.CallScalar("sp_SatisEkle",
                new SqlParameter("@SiparisID", SelectedId.Value),
                new SqlParameter("@UrunID", Convert.ToInt32(_cbUrun.SelectedValue)),
                new SqlParameter("@Adet", (int)_numAdet.Value));
            _numAdet.Value = 1m;
            Reload(SelectedId);      // sipariş toplamı + kalemler yenilenir
            LoadProducts();          // stok bilgisi güncellenir
        });

        btnGuncelle.Click += (_, _) => RunSafe(() =>
        {
            if (!SelectedId.HasValue || !_selectedLineId.HasValue)
            {
                Ui.Warn(this, "Önce listeden adedi değiştirilecek kalemi seçin.");
                return;
            }
            DbHelper.CallNonQuery("sp_SatisGuncelle",
                new SqlParameter("@SatisID", _selectedLineId.Value),
                new SqlParameter("@Adet", (int)_numAdet.Value));
            Reload(SelectedId);
            LoadProducts();
        });

        btnSil.Click += (_, _) => RunSafe(() =>
        {
            if (!SelectedId.HasValue || !_selectedLineId.HasValue)
            {
                Ui.Warn(this, "Önce listeden silinecek kalemi seçin.");
                return;
            }
            if (!Ui.Confirm(this, "Seçili sipariş kalemi silinsin mi? (Stok geri yüklenir)")) return;
            DbHelper.CallNonQuery("sp_SatisSil", new SqlParameter("@SatisID", _selectedLineId.Value));
            Reload(SelectedId);
            LoadProducts();
        });
    }

    private void LoadLines(int siparisId, string durum)
    {
        _loadingLines = true;
        try
        {
            _lines = DbHelper.CallTable("sp_SatisListele", new SqlParameter("@SiparisID", siparisId));
            _lineGrid.DataSource = _lines;
            _lineGrid.ClearSelection();
            if (_lineGrid.Rows.Count > 0)
                _lineGrid.CurrentCell = _lineGrid.Rows[0].Cells[0]; // SelectionChanged tetiklenir
        }
        finally
        {
            _loadingLines = false;
        }

        _selectedOrderDurum = durum;
        SelectedLineChanged();
    }

    private void SelectedLineChanged()
    {
        if (_lineGrid.CurrentRow?.DataBoundItem is DataRowView drv)
        {
            _selectedLineId = Convert.ToInt32(drv.Row["SatisID"]);
            int adet = Convert.ToInt32(drv.Row["Adet"]);
            _numAdet.Value = Math.Min(Math.Max(adet, (int)_numAdet.Minimum), (int)_numAdet.Maximum);
            decimal tutar = Convert.ToDecimal(drv.Row["SatirTutari"]);
            _lblDetailInfo.Text = $"Sipariş #{SelectedId}  •  Seçili kalem: {drv.Row["UrunAdi"]} — {adet} adet = {tutar:N2} ₺";
        }
        else
        {
            _selectedLineId = null;
            if (!SelectedId.HasValue)
                _lblDetailInfo.Text = "Kalem eklemek için önce soldan bir sipariş seçin.";
            else if (_selectedOrderDurum == "İptal")
                _lblDetailInfo.Text = $"Sipariş #{SelectedId} iptal edilmiş — yeni kalem eklenemez.";
            else
                _lblDetailInfo.Text = $"Sipariş #{SelectedId} — bu siparişte henüz kalem yok. Yukarıdan ürün seçip ekleyin.";
        }
    }

    private void ClearLines()
    {
        _loadingLines = true;
        try
        {
            _lines = new DataTable();
            _lineGrid.DataSource = _lines;
            _selectedLineId = null;
            _selectedOrderDurum = "";
        }
        finally
        {
            _loadingLines = false;
        }
        _lblDetailInfo.Text = "Kalem eklemek için önce soldan bir sipariş seçin.";
    }
}
