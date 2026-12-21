using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>Urunler ekrani: listeleme (arama) + ekle / guncelle / sil.
/// Silme islemi INSTEAD OF DELETE trigger'i tarafindan yonetilir:
/// satisi olan urun silinmez, pasife alinir.</summary>
internal sealed class ProductView : CrudViewBase
{
    private readonly TextBox _txtAd;
    private readonly ComboBox _cbKategori;
    private readonly ComboBox _cbTedarikci;
    private readonly NumericUpDown _numFiyat;
    private readonly NumericUpDown _numStok;
    private readonly CheckBox _chkAktif;

    public ProductView()
        : base("Ürünler", "ürün", "UrunID", hasSearch: true,
               searchPlaceholder: "Ürün veya kategori ara...", formWidth: 380)
    {
        SetFormTitle("Ürün Bilgileri");
        BuildColumns();

        _txtAd = AddTextField("Ürün Adı *", "örn. Izgara Köfte");
        _cbKategori = AddComboField("Kategori *");
        _cbTedarikci = AddComboField("Tedarikçi *");
        _numFiyat = AddNumericField("Fiyat (₺) *", 0m, 999999m, 2, 10m);
        _numStok = AddNumericField("Stok", 0m, 1000000m, 0, 1m);
        _chkAktif = AddCheckField("Durum", "Satışta (Aktif)");

        Grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (Grid.Columns[e.ColumnIndex].Name == "Durum" && e.Value is string durum)
            {
                e.CellStyle.ForeColor = durum == "Aktif" ? Ui.Success : Ui.Danger;
                e.CellStyle.Font = Ui.F(9f, FontStyle.Bold);
            }
        };

        ClearForm();
    }

    public override void RefreshData()
    {
        RunSafe(() =>
        {
            LoadCombos();
            Reload(SelectedId);
        });
    }

    private void LoadCombos()
    {
        var kategoriler = DbHelper.CallTable("sp_KategoriListele");
        _cbKategori.DisplayMember = "KategoriAdi";
        _cbKategori.ValueMember = "KategoriID";
        _cbKategori.DataSource = kategoriler;

        var tedarikciler = DbHelper.CallTable("sp_TedarikciListele");
        _cbTedarikci.DisplayMember = "FirmaAdi";
        _cbTedarikci.ValueMember = "TedarikciID";
        _cbTedarikci.DataSource = tedarikciler;
    }

    protected override DataTable LoadTable()
    {
        return DbHelper.CallTable("sp_UrunListele", NullText("@Arama", SearchText));
    }

    protected override void BuildColumns()
    {
        Grid.Columns.Add(Ui.Col("UrunAdi", "Ürün", 25f));
        Grid.Columns.Add(Ui.Col("KategoriAdi", "Kategori", 16f));
        Grid.Columns.Add(Ui.Col("TedarikciFirma", "Tedarikçi", 20f));
        Grid.Columns.Add(Ui.Col("Fiyat", "Fiyat (₺)", 12f, "N2", DataGridViewContentAlignment.MiddleRight));
        Grid.Columns.Add(Ui.Col("Stok", "Stok", 10f, null, DataGridViewContentAlignment.MiddleRight));
        Grid.Columns.Add(Ui.Col("Durum", "Durum", 11f, null, DataGridViewContentAlignment.MiddleCenter));
    }

    protected override void FillForm(DataRow row)
    {
        _txtAd.Text = row["UrunAdi"]?.ToString() ?? "";
        _cbKategori.SelectedValue = row["KategoriID"];
        _cbTedarikci.SelectedValue = row["TedarikciID"];

        decimal fiyat = Convert.ToDecimal(row["Fiyat"]);
        _numFiyat.Value = Math.Min(Math.Max(fiyat, _numFiyat.Minimum), _numFiyat.Maximum);
        _numStok.Value = Math.Min(Math.Max(Convert.ToInt32(row["Stok"]), (int)_numStok.Minimum), (int)_numStok.Maximum);
        _chkAktif.Checked = Convert.ToBoolean(row["Aktif"]);
    }

    protected override void ClearForm()
    {
        _txtAd.Text = "";
        if (_cbKategori.Items.Count > 0) _cbKategori.SelectedIndex = 0; else _cbKategori.SelectedIndex = -1;
        if (_cbTedarikci.Items.Count > 0) _cbTedarikci.SelectedIndex = 0; else _cbTedarikci.SelectedIndex = -1;
        _numFiyat.Value = 0m;
        _numStok.Value = 0m;
        _chkAktif.Checked = true;
    }

    private bool Validate(out int kategoriId, out int tedarikciId)
    {
        kategoriId = 0;
        tedarikciId = 0;

        if (string.IsNullOrWhiteSpace(_txtAd.Text))
        {
            Ui.Warn(this, "Ürün adı boş olamaz.");
            _txtAd.Focus();
            return false;
        }
        if (_cbKategori.SelectedValue == null)
        {
            Ui.Warn(this, "Kategori seçmelisiniz.");
            return false;
        }
        if (_cbTedarikci.SelectedValue == null)
        {
            Ui.Warn(this, "Tedarikçi seçmelisiniz.");
            return false;
        }
        if (_numFiyat.Value <= 0m)
        {
            Ui.Warn(this, "Fiyat sıfırdan büyük olmalıdır.");
            _numFiyat.Focus();
            return false;
        }

        kategoriId = Convert.ToInt32(_cbKategori.SelectedValue);
        tedarikciId = Convert.ToInt32(_cbTedarikci.SelectedValue);
        return true;
    }

    protected override bool InsertRecord()
    {
        if (!Validate(out int kategoriId, out int tedarikciId)) return false;

        object? yeniId = DbHelper.CallScalar("sp_UrunEkle",
            new SqlParameter("@UrunAdi", _txtAd.Text.Trim()),
            new SqlParameter("@KategoriID", kategoriId),
            new SqlParameter("@TedarikciID", tedarikciId),
            DbHelper.Money("@Fiyat", _numFiyat.Value),
            new SqlParameter("@Stok", (int)_numStok.Value),
            new SqlParameter("@Aktif", _chkAktif.Checked));
        PendingSelectId = Convert.ToInt32(yeniId);
        return true;
    }

    protected override bool UpdateRecord()
    {
        if (!SelectedId.HasValue) return false;
        if (!Validate(out int kategoriId, out int tedarikciId)) return false;

        DbHelper.CallNonQuery("sp_UrunGuncelle",
            new SqlParameter("@UrunID", SelectedId.Value),
            new SqlParameter("@UrunAdi", _txtAd.Text.Trim()),
            new SqlParameter("@KategoriID", kategoriId),
            new SqlParameter("@TedarikciID", tedarikciId),
            DbHelper.Money("@Fiyat", _numFiyat.Value),
            new SqlParameter("@Stok", (int)_numStok.Value),
            new SqlParameter("@Aktif", _chkAktif.Checked));
        return true;
    }

    protected override bool DeleteRecord()
    {
        if (!SelectedId.HasValue) return false;

        // sp_UrunSil -> DELETE -> INSTEAD OF DELETE trigger'i devreye girer.
        // Donen ilk deger: 1 = fiziksel silindi, 0 = satisi oldugu icin pasife alindi.
        object? sonuc = DbHelper.CallScalar("sp_UrunSil", new SqlParameter("@UrunID", SelectedId.Value));
        bool fizikselSilindi = sonuc != null && Convert.ToBoolean(sonuc);

        Ui.Info(this, fizikselSilindi
            ? "Ürün kalıcı olarak silindi."
            : "Ürünün satış kaydı bulunduğu için silinmedi; pasif duruma alındı.\n(INSTEAD OF DELETE trigger)", "Silme Sonucu");
        return true;
    }
}
