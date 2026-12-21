using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>Kategoriler ekrani: listeleme + ekle / guncelle / sil.</summary>
internal sealed class CategoryView : CrudViewBase
{
    private readonly TextBox _txtAd;
    private readonly TextBox _txtAciklama;

    public CategoryView()
        : base("Kategoriler", "kategori", "KategoriID", formWidth: 360)
    {
        SetFormTitle("Kategori Bilgileri");
        BuildColumns();

        _txtAd = AddTextField("Kategori Adı *", "örn. Tatlılar");
        _txtAciklama = AddTextField("Açıklama", "Kısa açıklama (isteğe bağlı)", multiline: true, height: 72);

        ClearForm();
    }

    protected override DataTable LoadTable() => DbHelper.CallTable("sp_KategoriListele");

    protected override void BuildColumns()
    {
        Grid.Columns.Add(Ui.Col("KategoriAdi", "Kategori Adı", 40f));
        Grid.Columns.Add(Ui.Col("Aciklama", "Açıklama", 60f));
    }

    protected override void FillForm(DataRow row)
    {
        _txtAd.Text = row["KategoriAdi"]?.ToString() ?? "";
        _txtAciklama.Text = row["Aciklama"] == DBNull.Value ? "" : row["Aciklama"].ToString();
    }

    protected override void ClearForm()
    {
        _txtAd.Text = "";
        _txtAciklama.Text = "";
    }

    protected override bool InsertRecord()
    {
        if (string.IsNullOrWhiteSpace(_txtAd.Text))
        {
            Ui.Warn(this, "Kategori adı boş olamaz.");
            _txtAd.Focus();
            return false;
        }
        if (_txtAd.Text.Trim().Length > 50)
        {
            Ui.Warn(this, "Kategori adı en fazla 50 karakter olabilir.");
            _txtAd.Focus();
            return false;
        }

        object? yeniId = DbHelper.CallScalar("sp_KategoriEkle",
            new SqlParameter("@KategoriAdi", _txtAd.Text.Trim()),
            NullText("@Aciklama", _txtAciklama.Text));
        PendingSelectId = Convert.ToInt32(yeniId);
        return true;
    }

    protected override bool UpdateRecord()
    {
        if (!SelectedId.HasValue) return false;
        if (string.IsNullOrWhiteSpace(_txtAd.Text))
        {
            Ui.Warn(this, "Kategori adı boş olamaz.");
            _txtAd.Focus();
            return false;
        }

        DbHelper.CallNonQuery("sp_KategoriGuncelle",
            new SqlParameter("@KategoriID", SelectedId.Value),
            new SqlParameter("@KategoriAdi", _txtAd.Text.Trim()),
            NullText("@Aciklama", _txtAciklama.Text));
        return true;
    }

    protected override bool DeleteRecord()
    {
        if (!SelectedId.HasValue) return false;
        DbHelper.CallNonQuery("sp_KategoriSil", new SqlParameter("@KategoriID", SelectedId.Value));
        return true;
    }
}
