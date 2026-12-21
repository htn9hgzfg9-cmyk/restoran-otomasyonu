using System.Data;
using Microsoft.Data.SqlClient;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>Raporlar ekranı: özel sorgu stored procedure'lerini liste halinde sunar.</summary>
internal sealed class ReportsView : UserControl, IRefreshableView
{
    private sealed record ReportDef(string Baslik, string Aciklama, string StoredProcedure, bool TopN, int VarsayilanAdet = 0, string TarihFormati = "dd.MM.yyyy HH:mm");

    private static readonly ReportDef[] Reports =
    {
        new("En Pahalı Ürünler", "Menüdeki en yüksek fiyatlı ürünler (vw_EnPahaliUrunler üzerinden).", "sp_Rapor_EnPahaliUrunler", true, 5),
        new("En Çok Harcayan Müşteriler", "Toplam harcamaya göre en değerli müşteriler (vw_MusteriSiparisOzeti).", "sp_Rapor_EnCokHarcayanMusteriler", true, 5),
        new("En Çok Ürün Alan Müşteriler", "Satın aldığı toplam adet bazında en çok ürün alan müşteriler.", "sp_Rapor_EnCokUrunAlanMusteriler", true, 5),
        new("En Çok Satan Ürünler", "Satılan adet bazında en çok tercih edilen ürünler (vw_UrunSatisRaporu).", "sp_Rapor_EnCokSatanUrunler", true, 5),
        new("Ürün Bazlı Satış Raporu", "Tüm ürünlerin satılan adet ve toplam ciro dökümü.", "sp_Rapor_UrunSatisRaporu", false),
        new("Kategori Bazlı Satış Raporu", "Kategorilerin ürün çeşidi, satılan adet ve ciro özeti.", "sp_Rapor_KategoriSatisRaporu", false),
        new("Aylık Ciro", "Yıl ve ay bazında sipariş sayısı ile ciro (vw_AylikCiro).", "sp_Rapor_AylikCiro", false),
        new("Sipariş Vermeyen Müşteriler", "Hiç siparişi bulunmayan kayıtlı müşteriler (vw_SiparisVermeyenMusteriler).", "sp_Rapor_SiparisVermeyenMusteriler", false, 0, "dd.MM.yyyy"),
        new("Tedarikçi Stok Özeti", "Tedarikçi bazında ürün çeşidi, toplam stok ve stok değeri.", "sp_Rapor_TedarikciOzeti", false),
        new("Son Siparişler Özeti", "En güncel siparişlerin müşteri, masa, durum ve tutar özeti.", "sp_Rapor_SiparisOzet", true, 10),
    };

    private readonly List<Button> _navButtons = new();
    private readonly Label _lblTitle = Ui.MakeLabel("", 13f, FontStyle.Bold);
    private readonly Label _lblDesc = Ui.MakeLabel("", 9f, FontStyle.Regular, Ui.Muted);
    private readonly Label _lblSp = Ui.MakeLabel("", 8.5f, FontStyle.Bold, Ui.Accent);
    private readonly Label _lblCount = Ui.MakeLabel("", 9f, FontStyle.Bold, Ui.Slate);
    private readonly Label _lblAdet = Ui.MakeLabel("Listelenecek kayıt sayısı:", 9f, FontStyle.Bold, Ui.Slate);
    private readonly NumericUpDown _numAdet = new();
    private readonly Button _btnGetir = Ui.MakeButton("Raporu Getir", Ui.Accent, null, 34, 9f);
    private readonly DataGridView _grid = Ui.MakeGrid(cellFont: 9.5f, headerFont: 9f, rowHeight: 33, headerHeight: 40);

    private int _selected;

    public ReportsView()
    {
        Dock = DockStyle.Fill;
        BackColor = Ui.Background;
        Padding = new Padding(16);
        Font = Ui.F(9.5f);

        // ---------------- Sol: rapor listesi ----------------
        var left = new Panel { Dock = DockStyle.Left, Width = 268, BackColor = Ui.Card, Padding = new Padding(12, 12, 12, 12) };
        var leftTitle = Ui.MakeLabel("RAPORLAR", 9f, FontStyle.Bold, Ui.Muted);
        leftTitle.Dock = DockStyle.Top;
        leftTitle.Height = 28;
        leftTitle.TextAlign = ContentAlignment.MiddleLeft;

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Ui.Card
        };
        for (int i = 0; i < Reports.Length; i++)
        {
            int index = i;
            var btn = new Button
            {
                Text = Reports[i].Baslik,
                Width = 236,
                Height = 40,
                Margin = new Padding(0, 0, 0, 6),
                FlatStyle = FlatStyle.Flat,
                Font = Ui.F(9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) => SelectReport(index);
            _navButtons.Add(btn);
            list.Controls.Add(btn);
        }
        left.Controls.Add(list);
        left.Controls.Add(leftTitle);

        // ---------------- Sağ: rapor içeriği ----------------
        var rightCard = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Card, Padding = new Padding(16, 12, 16, 14) };

        var header = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Ui.Card };
        _lblTitle.Location = new Point(0, 2);
        _lblDesc.Location = new Point(0, 27);
        _lblSp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _lblSp.AutoSize = true;
        _lblSp.TextAlign = ContentAlignment.MiddleRight;
        _lblSp.Location = new Point(header.Width - 10, 8);
        header.Resize += (_, _) => _lblSp.Left = Math.Max(0, header.Width - _lblSp.Width);
        header.Controls.Add(_lblTitle);
        header.Controls.Add(_lblDesc);
        header.Controls.Add(_lblSp);

        var toolbar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Ui.Card };
        _lblAdet.Location = new Point(0, 11);
        _numAdet.Location = new Point(168, 7);
        _numAdet.Width = 70;
        _numAdet.Minimum = 1m;
        _numAdet.Maximum = 100m;
        _numAdet.Font = Ui.F(10f);
        _numAdet.BorderStyle = BorderStyle.FixedSingle;
        _numAdet.TextAlign = HorizontalAlignment.Center;
        _btnGetir.Location = new Point(250, 6);
        _btnGetir.Width = 130;
        _lblCount.AutoSize = true;
        _lblCount.Location = new Point(395, 12);

        toolbar.Controls.Add(_btnGetir);
        toolbar.Controls.Add(_lblAdet);
        toolbar.Controls.Add(_numAdet);
        toolbar.Controls.Add(_lblCount);

        _btnGetir.Click += (_, _) => LoadSelectedReport();

        rightCard.Controls.Add(_grid);        // Fill
        rightCard.Controls.Add(toolbar);      // Top
        rightCard.Controls.Add(header);       // Top (en üstte)

        Controls.Add(rightCard);   // Fill
        Controls.Add(left);        // Left

        SelectReport(0, load: false);
    }

    private void SelectReport(int index, bool load = true)
    {
        _selected = index;
        for (int i = 0; i < _navButtons.Count; i++)
        {
            bool secili = i == index;
            var btn = _navButtons[i];
            btn.BackColor = secili ? Ui.AccentSoft : Color.White;
            btn.ForeColor = secili ? Color.FromArgb(146, 64, 14) : Ui.Text;
            btn.FlatAppearance.MouseOverBackColor = secili ? Ui.AccentSoft : Color.FromArgb(241, 245, 249);
        }

        var report = Reports[index];
        _lblTitle.Text = report.Baslik;
        _lblDesc.Text = report.Aciklama;
        _lblSp.Text = "Stored Procedure: " + report.StoredProcedure;
        _lblSp.Left = Math.Max(0, _lblSp.Parent!.Width - _lblSp.Width);

        _lblAdet.Visible = report.TopN;
        _numAdet.Visible = report.TopN;
        if (report.TopN) _numAdet.Value = Math.Clamp(report.VarsayilanAdet, 1, 100);

        if (load) LoadSelectedReport();
    }

    private void LoadSelectedReport()
    {
        var report = Reports[_selected];
        try
        {
            DataTable table = report.TopN
                ? DbHelper.CallTable(report.StoredProcedure, new SqlParameter("@Adet", (int)_numAdet.Value))
                : DbHelper.CallTable(report.StoredProcedure);

            Ui.BindAutoGrid(_grid, table, report.TarihFormati);
            _lblCount.Text = $"{table.Rows.Count} satır";
            _grid.ClearSelection();
        }
        catch (Exception ex)
        {
            Ui.ShowError(this, ex);
        }
    }

    public void RefreshData() => LoadSelectedReport();
}
