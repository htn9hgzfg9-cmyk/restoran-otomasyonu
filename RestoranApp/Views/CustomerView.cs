using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>Musteriler ekrani: listeleme (arama) + ekle / guncelle / sil.</summary>
internal sealed class CustomerView : CrudViewBase
{
    private readonly TextBox _txtAd;
    private readonly TextBox _txtSoyad;
    private readonly TextBox _txtTelefon;
    private readonly TextBox _txtEposta;
    private readonly TextBox _txtKayit;

    public CustomerView()
        : base("Müşteriler", "müşteri", "MusteriID", hasSearch: true,
               searchPlaceholder: "Ad, soyad veya telefon ara...", formWidth: 370)
    {
        SetFormTitle("Müşteri Bilgileri");
        BuildColumns();

        _txtAd = AddTextField("Ad *", "örn. Ayşe");
        _txtSoyad = AddTextField("Soyad *", "örn. Yılmaz");
        _txtTelefon = AddTextField("Telefon", "0___ ___ __ __");
        _txtEposta = AddTextField("E-posta", "ornek@eposta.com");
        _txtKayit = AddTextField("Kayıt Tarihi");
        _txtKayit.ReadOnly = true;
        _txtKayit.BackColor = Ui.InputBack;
        _txtKayit.TabStop = false;

        ClearForm();
    }

    protected override DataTable LoadTable()
    {
        return DbHelper.CallTable("sp_MusteriListele", NullText("@Arama", SearchText));
    }

    protected override void BuildColumns()
    {
        Grid.Columns.Add(Ui.Col("Ad", "Ad", 15f));
        Grid.Columns.Add(Ui.Col("Soyad", "Soyad", 15f));
        Grid.Columns.Add(Ui.Col("Telefon", "Telefon", 18f));
        Grid.Columns.Add(Ui.Col("Eposta", "E-posta", 26f));
        Grid.Columns.Add(Ui.Col("KayitTarihi", "Kayıt Tarihi", 21f, "dd.MM.yyyy HH:mm"));
    }

    protected override void FillForm(DataRow row)
    {
        _txtAd.Text = row["Ad"]?.ToString() ?? "";
        _txtSoyad.Text = row["Soyad"]?.ToString() ?? "";
        _txtTelefon.Text = row["Telefon"] == DBNull.Value ? "" : row["Telefon"].ToString();
        _txtEposta.Text = row["Eposta"] == DBNull.Value ? "" : row["Eposta"].ToString();
        _txtKayit.Text = row["KayitTarihi"] == DBNull.Value
            ? ""
            : Convert.ToDateTime(row["KayitTarihi"]).ToString("dd.MM.yyyy HH:mm");
    }

    protected override void ClearForm()
    {
        _txtAd.Text = "";
        _txtSoyad.Text = "";
        _txtTelefon.Text = "";
        _txtEposta.Text = "";
        _txtKayit.Text = "";
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(_txtAd.Text))
        {
            Ui.Warn(this, "Müşteri adı boş olamaz.");
            _txtAd.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(_txtSoyad.Text))
        {
            Ui.Warn(this, "Müşteri soyadı boş olamaz.");
            _txtSoyad.Focus();
            return false;
        }
        return true;
    }

    protected override bool InsertRecord()
    {
        if (!ValidateForm()) return false;

        object? yeniId = DbHelper.CallScalar("sp_MusteriEkle",
            new SqlParameter("@Ad", _txtAd.Text.Trim()),
            new SqlParameter("@Soyad", _txtSoyad.Text.Trim()),
            NullText("@Telefon", _txtTelefon.Text),
            NullText("@Eposta", _txtEposta.Text));
        PendingSelectId = Convert.ToInt32(yeniId);
        return true;
    }

    protected override bool UpdateRecord()
    {
        if (!SelectedId.HasValue) return false;
        if (!ValidateForm()) return false;

        DbHelper.CallNonQuery("sp_MusteriGuncelle",
            new SqlParameter("@MusteriID", SelectedId.Value),
            new SqlParameter("@Ad", _txtAd.Text.Trim()),
            new SqlParameter("@Soyad", _txtSoyad.Text.Trim()),
            NullText("@Telefon", _txtTelefon.Text),
            NullText("@Eposta", _txtEposta.Text));
        return true;
    }

    protected override bool DeleteRecord()
    {
        if (!SelectedId.HasValue) return false;
        DbHelper.CallNonQuery("sp_MusteriSil", new SqlParameter("@MusteriID", SelectedId.Value));
        return true;
    }
}
