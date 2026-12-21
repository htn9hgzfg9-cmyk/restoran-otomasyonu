using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>Tedarikciler ekrani: listeleme + ekle / guncelle / sil.</summary>
internal sealed class SupplierView : CrudViewBase
{
    private readonly TextBox _txtFirma;
    private readonly TextBox _txtYetkili;
    private readonly TextBox _txtTelefon;
    private readonly TextBox _txtEposta;
    private readonly TextBox _txtSehir;

    public SupplierView()
        : base("Tedarikçiler", "tedarikçi", "TedarikciID", formWidth: 370)
    {
        SetFormTitle("Tedarikçi Bilgileri");
        BuildColumns();

        _txtFirma = AddTextField("Firma Adı *", "örn. Ege Et ve Süt Ürünleri");
        _txtYetkili = AddTextField("Yetkili Kişi", "Ad Soyad");
        _txtTelefon = AddTextField("Telefon", "0___ ___ __ __");
        _txtEposta = AddTextField("E-posta", "ornek@firma.com");
        _txtSehir = AddTextField("Şehir", "örn. İzmir");

        ClearForm();
    }

    protected override DataTable LoadTable() => DbHelper.CallTable("sp_TedarikciListele");

    protected override void BuildColumns()
    {
        Grid.Columns.Add(Ui.Col("FirmaAdi", "Firma Adı", 30f));
        Grid.Columns.Add(Ui.Col("YetkiliKisi", "Yetkili Kişi", 19f));
        Grid.Columns.Add(Ui.Col("Telefon", "Telefon", 18f));
        Grid.Columns.Add(Ui.Col("Sehir", "Şehir", 13f));
        Grid.Columns.Add(Ui.Col("Eposta", "E-posta", 20f));
    }

    protected override void FillForm(DataRow row)
    {
        _txtFirma.Text = row["FirmaAdi"]?.ToString() ?? "";
        _txtYetkili.Text = row["YetkiliKisi"] == DBNull.Value ? "" : row["YetkiliKisi"].ToString();
        _txtTelefon.Text = row["Telefon"] == DBNull.Value ? "" : row["Telefon"].ToString();
        _txtEposta.Text = row["Eposta"] == DBNull.Value ? "" : row["Eposta"].ToString();
        _txtSehir.Text = row["Sehir"] == DBNull.Value ? "" : row["Sehir"].ToString();
    }

    protected override void ClearForm()
    {
        _txtFirma.Text = "";
        _txtYetkili.Text = "";
        _txtTelefon.Text = "";
        _txtEposta.Text = "";
        _txtSehir.Text = "";
    }

    private bool Validate(out string firma)
    {
        firma = _txtFirma.Text.Trim();
        if (firma.Length == 0)
        {
            Ui.Warn(this, "Firma adı boş olamaz.");
            _txtFirma.Focus();
            return false;
        }
        return true;
    }

    protected override bool InsertRecord()
    {
        if (!Validate(out string firma)) return false;

        object? yeniId = DbHelper.CallScalar("sp_TedarikciEkle",
            new SqlParameter("@FirmaAdi", firma),
            NullText("@YetkiliKisi", _txtYetkili.Text),
            NullText("@Telefon", _txtTelefon.Text),
            NullText("@Eposta", _txtEposta.Text),
            NullText("@Sehir", _txtSehir.Text));
        PendingSelectId = Convert.ToInt32(yeniId);
        return true;
    }

    protected override bool UpdateRecord()
    {
        if (!SelectedId.HasValue) return false;
        if (!Validate(out string firma)) return false;

        DbHelper.CallNonQuery("sp_TedarikciGuncelle",
            new SqlParameter("@TedarikciID", SelectedId.Value),
            new SqlParameter("@FirmaAdi", firma),
            NullText("@YetkiliKisi", _txtYetkili.Text),
            NullText("@Telefon", _txtTelefon.Text),
            NullText("@Eposta", _txtEposta.Text),
            NullText("@Sehir", _txtSehir.Text));
        return true;
    }

    protected override bool DeleteRecord()
    {
        if (!SelectedId.HasValue) return false;
        DbHelper.CallNonQuery("sp_TedarikciSil", new SqlParameter("@TedarikciID", SelectedId.Value));
        return true;
    }
}
