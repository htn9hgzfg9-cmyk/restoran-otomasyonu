using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>Dashboard: özet kartları + en çok satan ürünler, aylık ciro ve son siparişler.</summary>
internal sealed class DashboardView : UserControl, IRefreshableView
{
    private readonly Label _lblToplamSiparis = new();
    private readonly Label _lblToplamCiro = new();
    private readonly Label _lblMusteri = new();
    private readonly Label _lblUrun = new();
    private readonly Label _lblTedarikci = new();
    private readonly Label _lblBugun = new();

    private readonly DataGridView _gridEnCokSatan = Ui.MakeGrid(cellFont: 9f, headerFont: 8.5f, rowHeight: 31, headerHeight: 36);
    private readonly DataGridView _gridAylikCiro = Ui.MakeGrid(cellFont: 9f, headerFont: 8.5f, rowHeight: 31, headerHeight: 36);
    private readonly DataGridView _gridSonSiparisler = Ui.MakeGrid(cellFont: 9f, headerFont: 8.5f, rowHeight: 31, headerHeight: 36);

    public DashboardView()
    {
        Dock = DockStyle.Fill;
        BackColor = Ui.Background;
        Padding = new Padding(16, 12, 16, 16);
        Font = Ui.F(9.5f);

        // ---------------- Özet kartları ----------------
        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 104,
            ColumnCount = 6,
            RowCount = 1,
            BackColor = Ui.Background,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        for (int i = 0; i < 6; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));

        cards.Controls.Add(MakeStatCard("Toplam Sipariş", _lblToplamSiparis, Ui.InfoColor, "tüm zamanlar"), 0, 0);
        cards.Controls.Add(MakeStatCard("Toplam Ciro", _lblToplamCiro, Ui.Success, "iptal siparişler hariç"), 1, 0);
        cards.Controls.Add(MakeStatCard("Bugünkü Sipariş", _lblBugun, Ui.Accent, "bugün açılan"), 2, 0);
        cards.Controls.Add(MakeStatCard("Müşteri", _lblMusteri, Ui.Purple, "kayıtlı müşteri"), 3, 0);
        cards.Controls.Add(MakeStatCard("Ürün", _lblUrun, Ui.Pink, "menüdeki ürün"), 4, 0);
        cards.Controls.Add(MakeStatCard("Tedarikçi", _lblTedarikci, Ui.Cyan, "kayıtlı firma"), 5, 0);

        // ---------------- Orta satır: En çok satanlar + Aylık ciro ----------------
        var middle = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 232,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Ui.Background,
            Padding = new Padding(0, 8, 0, 0)
        };
        middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
        middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        middle.Controls.Add(MakeCard("En Çok Satan Ürünler", "sp_Rapor_EnCokSatanUrunler — satılan adet bazında ilk 5", _gridEnCokSatan), 0, 0);
        middle.Controls.Add(MakeCard("Aylık Ciro", "sp_Rapor_AylikCiro — ay bazında sipariş ve ciro", _gridAylikCiro), 1, 0);

        // ---------------- Alt: Son siparişler ----------------
        var bottom = MakeCard("Son Siparişler", "sp_Rapor_SiparisOzet — en güncel 8 sipariş", _gridSonSiparisler);
        bottom.Dock = DockStyle.Fill;
        bottom.Margin = new Padding(0, 8, 0, 0);

        // Yerleşim: Dock=Fill olan en son eklenir; ardından Top olanlar üstten sıralanır.
        Controls.Add(bottom);       // Fill
        Controls.Add(middle);       // Top (üstte)
        Controls.Add(cards);        // Top (en üstte)
    }

    // ---- Yardımcılar -------------------------------------------------------
    private static Panel MakeStatCard(string baslik, Label valueLabel, Color accent, string altNot)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Card, Margin = new Padding(0, 0, 10, 0) };

        var strip = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
        var title = Ui.MakeLabel(baslik.ToUpperInvariant(), 8f, FontStyle.Bold, Ui.Muted);
        title.Location = new Point(16, 13);

        valueLabel.AutoSize = true;
        valueLabel.Font = Ui.F(17f, FontStyle.Bold);
        valueLabel.ForeColor = Ui.Text;
        valueLabel.BackColor = Color.Transparent;
        valueLabel.Location = new Point(14, 34);
        valueLabel.Text = "—";

        var note = Ui.MakeLabel(altNot, 8f, FontStyle.Regular, Ui.Muted);
        note.Location = new Point(16, 73);

        card.Controls.Add(note);
        card.Controls.Add(valueLabel);
        card.Controls.Add(title);
        card.Controls.Add(strip);
        return card;
    }

    private static Panel MakeCard(string baslik, string altBaslik, DataGridView grid)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Card, Padding = new Padding(14, 8, 14, 10), Margin = new Padding(0, 0, 10, 0) };

        var header = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Ui.Card };
        var title = Ui.MakeLabel(baslik, 11.5f, FontStyle.Bold);
        title.Location = new Point(0, 2);
        var sub = Ui.MakeLabel(altBaslik, 8.5f, FontStyle.Regular, Ui.Muted);
        sub.Location = new Point(0, 23);
        header.Controls.Add(title);
        header.Controls.Add(sub);

        card.Controls.Add(grid);     // Fill
        card.Controls.Add(header);   // Top
        return card;
    }

    private static string FormatMoney(decimal value) => value.ToString("N2") + " ₺";

    // ---- Veri yükleme ------------------------------------------------------
    public void RefreshData()
    {
        try
        {
            DataTable ozet = DbHelper.CallTable("sp_DashboardOzet");
            if (ozet.Rows.Count > 0)
            {
                DataRow r = ozet.Rows[0];
                _lblToplamSiparis.Text = Convert.ToInt32(r["ToplamSiparis"]).ToString("N0");
                _lblToplamCiro.Text = FormatMoney(Convert.ToDecimal(r["ToplamCiro"]));
                _lblMusteri.Text = Convert.ToInt32(r["MusteriSayisi"]).ToString("N0");
                _lblUrun.Text = Convert.ToInt32(r["UrunSayisi"]).ToString("N0");
                _lblTedarikci.Text = Convert.ToInt32(r["TedarikciSayisi"]).ToString("N0");
                _lblBugun.Text = Convert.ToInt32(r["BugunkuSiparis"]).ToString("N0");
            }

            Ui.BindAutoGrid(_gridEnCokSatan, DbHelper.CallTable("sp_Rapor_EnCokSatanUrunler", new SqlParameter("@Adet", 5)));
            Ui.BindAutoGrid(_gridAylikCiro, DbHelper.CallTable("sp_Rapor_AylikCiro"));
            Ui.BindAutoGrid(_gridSonSiparisler, DbHelper.CallTable("sp_Rapor_SiparisOzet", new SqlParameter("@Adet", 8)));
        }
        catch (Exception ex)
        {
            Ui.ShowError(this, ex);
        }
    }
}
