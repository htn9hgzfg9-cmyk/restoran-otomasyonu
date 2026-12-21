using RestoranApp.UI;
using RestoranApp.Views;

namespace RestoranApp;

/// <summary>Ana pencere: sol menü + üst başlık + aktif ekran.</summary>
internal sealed class MainForm : Form
{
    private sealed record NavItem(string Key, string Text, string Title, string Subtitle, Func<UserControl> Factory);

    private readonly NavItem[] _items =
    {
        new("dashboard",    "Dashboard",    "Dashboard",    "Restoranın genel durumu: sipariş, ciro, stok ve müşteri özeti", () => new DashboardView()),
        new("siparisler",   "Siparişler",   "Siparişler",   "Sipariş oluşturma, durum güncelleme ve satış kalemleri yönetimi", () => new OrderView()),
        new("urunler",      "Ürünler",      "Ürünler",      "Menü ürünleri: fiyat, stok, kategori ve tedarikçi bilgileri", () => new ProductView()),
        new("kategoriler",  "Kategoriler",  "Kategoriler",  "Menü kategorileri", () => new CategoryView()),
        new("musteriler",   "Müşteriler",   "Müşteriler",   "Kayıtlı müşteriler ve iletişim bilgileri", () => new CustomerView()),
        new("tedarikciler", "Tedarikçiler", "Tedarikçiler", "Ürün tedarik eden firmalar", () => new SupplierView()),
        new("raporlar",     "Raporlar",     "Raporlar",     "Özel sorgu stored procedure'leri ile hazırlanan raporlar", () => new ReportsView()),
    };

    private readonly Dictionary<string, UserControl> _views = new();
    private readonly Dictionary<string, Button> _navButtons = new();

    private readonly Panel _content = new() { Dock = DockStyle.Fill, BackColor = Ui.Background };
    private readonly Label _lblTitle = Ui.MakeLabel("", 14.5f, FontStyle.Bold);
    private readonly Label _lblSubtitle = Ui.MakeLabel("", 9f, FontStyle.Regular, Ui.Muted);
    private readonly Label _lblDate = Ui.MakeLabel("", 9f, FontStyle.Bold, Ui.Slate);

    private readonly Color _navFore = Color.FromArgb(203, 213, 225);
    private readonly Color _navForeSelected = Color.FromArgb(251, 191, 36);

    public MainForm()
    {
        Text = "Restoran Otomasyonu — MSSQL + C# WinForms";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1024, 640);
        BackColor = Ui.Background;
        Font = Ui.F(9.5f);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        // ---------------- Sol menü ----------------
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Ui.Sidebar };

        var brand = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = Ui.Sidebar };
        var brandBar = new Panel { Location = new Point(18, 22), Size = new Size(4, 38), BackColor = Ui.Accent };
        var brandTitle = Ui.MakeLabel("Restoran Otomasyonu", 12.5f, FontStyle.Bold, Color.White);
        brandTitle.Location = new Point(32, 18);
        var brandSub = Ui.MakeLabel("MSSQL  •  C# WinForms", 8f, FontStyle.Regular, Color.FromArgb(148, 163, 184));
        brandSub.Location = new Point(33, 46);
        brand.Controls.Add(brandBar);
        brand.Controls.Add(brandTitle);
        brand.Controls.Add(brandSub);

        var section = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Ui.Sidebar };
        var sectionLabel = Ui.MakeLabel("YÖNETİM", 7.5f, FontStyle.Bold, Color.FromArgb(100, 116, 139));
        sectionLabel.Location = new Point(22, 10);
        section.Controls.Add(sectionLabel);

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Ui.Sidebar,
            Padding = new Padding(12, 2, 12, 8)
        };
        foreach (var item in _items)
        {
            var key = item.Key;
            var btn = new Button
            {
                Text = item.Text,
                Width = 196,
                Height = 42,
                Margin = new Padding(0, 0, 0, 4),
                FlatStyle = FlatStyle.Flat,
                Font = Ui.F(9.5f, FontStyle.Bold),
                ForeColor = _navFore,
                BackColor = Ui.Sidebar,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Ui.SidebarHover;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btn.Click += (_, _) => Navigate(key);
            _navButtons[key] = btn;
            nav.Controls.Add(btn);
        }

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 58, BackColor = Ui.Sidebar };
        var footerLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(51, 65, 85) };
        var footerDb = Ui.MakeLabel("RestoranDB  •  localhost", 8f, FontStyle.Bold, Color.FromArgb(148, 163, 184));
        footerDb.Location = new Point(22, 13);
        var footerNote = Ui.MakeLabel("Tüm işlemler Stored Procedure ile", 7.5f, FontStyle.Regular, Color.FromArgb(100, 116, 139));
        footerNote.Location = new Point(22, 31);
        footer.Controls.Add(footerNote);
        footer.Controls.Add(footerDb);
        footer.Controls.Add(footerLine);

        sidebar.Controls.Add(nav);        // Fill
        sidebar.Controls.Add(section);    // Top
        sidebar.Controls.Add(brand);      // Top (en üstte)
        sidebar.Controls.Add(footer);     // Bottom

        // ---------------- Üst başlık ----------------
        var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Ui.Card };
        _lblTitle.Location = new Point(22, 9);
        _lblSubtitle.Location = new Point(23, 37);
        _lblDate.AutoSize = true;
        _lblDate.TextAlign = ContentAlignment.MiddleRight;
        header.Controls.Add(_lblTitle);
        header.Controls.Add(_lblSubtitle);
        header.Controls.Add(_lblDate);
        header.Resize += (_, _) => PositionDate();

        var headerLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Ui.Border };

        // ---------------- Yerleşim ----------------
        // Dock sırası (sondan başa): sidebar (sol), header (üst), çizgi, içerik (kalan alan).
        Controls.Add(_content);
        Controls.Add(headerLine);
        Controls.Add(header);
        Controls.Add(sidebar);

        // Tüm ekranları önceden oluştur: böylece DPI ölçeklemesi (PerformAutoScale) onların
        // iç yerleşimlerini de kapsar. Görünürlük Navigate içinde yönetilir.
        foreach (var item in _items)
        {
            var view = item.Factory();
            view.Dock = DockStyle.Fill;
            view.Visible = false;
            _views[item.Key] = view;
            _content.Controls.Add(view);
        }

        Load += (_, _) => WindowState = FormWindowState.Maximized;
        Shown += (_, _) =>
        {
            // WinForms, kod ile oluşturulan formda AutoScaleDimensions'ı çalışma zamanında
            // güncel DPI ile eşitler; 96 DPI tasarım tabanını geri yükleyip 1,5× ölçekliyoruz.
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            PerformAutoScale();
            WindowState = FormWindowState.Maximized;
            Navigate("dashboard");
        };
    }

    private void PositionDate()
    {
        var header = _lblDate.Parent;
        if (header == null) return;
        _lblDate.Location = new Point(
            Math.Max(0, header.Width - _lblDate.Width - 24),
            Math.Max(0, (header.Height - _lblDate.Height) / 2 - 2));
    }

    private void Navigate(string key)
    {
        var item = _items.First(i => i.Key == key);
        UserControl view = _views[key];

        foreach (var pair in _views) pair.Value.Visible = pair.Key == key;

        _lblTitle.Text = item.Title;
        _lblSubtitle.Text = item.Subtitle;
        _lblDate.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
        PositionDate();

        foreach (var pair in _navButtons)
        {
            bool selected = pair.Key == key;
            pair.Value.BackColor = selected ? Ui.SidebarHover : Ui.Sidebar;
            pair.Value.ForeColor = selected ? _navForeSelected : _navFore;
        }

        if (view is IRefreshableView refreshable)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                refreshable.RefreshData();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
