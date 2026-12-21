using System.Data;
using Microsoft.Data.SqlClient;

namespace RestoranApp.UI;

/// <summary>Ortak renk, font, kontrol ve hata gosterim yardimcilari.</summary>
internal static class Ui
{
    // ---- Renk paleti -------------------------------------------------------
    public static readonly Color Sidebar = Color.FromArgb(24, 32, 44);
    public static readonly Color SidebarHover = Color.FromArgb(38, 50, 68);
    public static readonly Color Accent = Color.FromArgb(217, 119, 6);
    public static readonly Color AccentSoft = Color.FromArgb(254, 243, 199);
    public static readonly Color Background = Color.FromArgb(243, 244, 246);
    public static readonly Color Card = Color.White;
    public static readonly Color Text = Color.FromArgb(17, 24, 39);
    public static readonly Color Muted = Color.FromArgb(107, 114, 128);
    public static readonly Color Slate = Color.FromArgb(71, 85, 105);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Success = Color.FromArgb(5, 150, 105);
    public static readonly Color InfoColor = Color.FromArgb(37, 99, 235);
    public static readonly Color Purple = Color.FromArgb(124, 58, 237);
    public static readonly Color Pink = Color.FromArgb(190, 18, 60);
    public static readonly Color Cyan = Color.FromArgb(8, 145, 178);
    public static readonly Color InputBack = Color.FromArgb(249, 250, 251);
    public static readonly Color RowAlt = Color.FromArgb(249, 250, 251);

    // Punto cinsinden yazı tipi: WinForms DPI ölçeklemesiyle (150% ekranda 1,5×) uyumludur.
    public static Font F(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);

    // ---- Butonlar ----------------------------------------------------------
    public static Button MakeButton(string text, Color backColor, EventHandler? onClick = null, int height = 38, float fontSize = 9.5f)
    {
        var button = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = F(fontSize, FontStyle.Bold),
            Height = height,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(backColor, 0.06f);
        button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.14f);
        if (onClick != null) button.Click += onClick;
        return button;
    }

    public static Button MakeGhostButton(string text, EventHandler? onClick = null, int height = 38, Color? foreColor = null, float fontSize = 9.5f)
    {
        var color = foreColor ?? Text;
        var button = new Button
        {
            Text = text,
            BackColor = Color.White,
            ForeColor = color,
            FlatStyle = FlatStyle.Flat,
            Font = F(fontSize, FontStyle.Bold),
            Height = height,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        if (onClick != null) button.Click += onClick;
        return button;
    }

    public static Label MakeLabel(string text, float size = 10f, FontStyle style = FontStyle.Regular, Color? color = null)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = F(size, style),
            ForeColor = color ?? Text,
            BackColor = Color.Transparent
        };
    }

    // ---- Grid --------------------------------------------------------------
    public static DataGridView MakeGrid(float cellFont = 9.5f, float headerFont = 9f, int rowHeight = 38, int headerHeight = 42)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(241, 245, 249),
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = headerHeight,
            EnableHeadersVisualStyles = false,
            AutoGenerateColumns = false
        };
        grid.RowTemplate.Height = rowHeight;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Slate,
            Font = F(headerFont, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(6, 0, 6, 0),
            WrapMode = DataGridViewTriState.False
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Text,
            Font = F(cellFont),
            SelectionBackColor = AccentSoft,
            SelectionForeColor = Text,
            Padding = new Padding(6, 0, 6, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = RowAlt,
            ForeColor = Text,
            SelectionBackColor = AccentSoft,
            SelectionForeColor = Text
        };
        return grid;
    }

    /// <summary>Manuel tanimlanan sutun (CRUD ve siparis gridleri icin).</summary>
    public static DataGridViewTextBoxColumn Col(string property, string header, float weight = 100f, string? format = null,
        DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = property,
            DataPropertyName = property,
            HeaderText = header,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            ReadOnly = true
        };
        if (format != null) col.DefaultCellStyle.Format = format;
        if (align != DataGridViewContentAlignment.MiddleLeft) col.DefaultCellStyle.Alignment = align;
        return col;
    }

    /// <summary>
    /// Rapor / dashboard gibi dinamik sonuc kumelerini grid'e baglar.
    /// Sutunlar sonuc kumesine gore olusturulur; ondalik ve tarih formatlanir.
    /// </summary>
    public static void BindAutoGrid(DataGridView grid, DataTable table, string dateFormat = "dd.MM.yyyy HH:mm")
    {
        grid.AutoGenerateColumns = false;
        grid.DataSource = null;
        grid.Columns.Clear();

        foreach (DataColumn dc in table.Columns)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = dc.ColumnName,
                DataPropertyName = dc.ColumnName,
                HeaderText = dc.ColumnName,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic,
                FillWeight = 100f,
                MinimumWidth = 70
            };
            if (dc.DataType == typeof(decimal) || dc.DataType == typeof(double) || dc.DataType == typeof(float))
            {
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else if (dc.DataType == typeof(DateTime))
            {
                col.DefaultCellStyle.Format = dateFormat;
            }
            grid.Columns.Add(col);
        }

        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.DataSource = table;
        grid.ClearSelection();
    }

    // ---- Mesajlar ----------------------------------------------------------
    public static void ShowError(IWin32Window? owner, Exception ex)
    {
        var message = ex switch
        {
            SqlException sql when sql.Number is 2627 or 2601 =>
                "Bu kayıt zaten mevcut. Lütfen farklı bir ad girin.",
            SqlException sql when sql.Number == 547 && sql.Message.Contains("REFERENCE") =>
                "İlişkili kayıtlar bulunduğu için bu işlem yapılamıyor.",
            SqlException sql when sql.Number >= 50001 && sql.Number < 51000 => sql.Message,
            SqlException sql =>
                "Veritabanı hatası oluştu. SQL Server servisinin çalıştığını ve RestoranDB'nin kurulu olduğunu kontrol edin.\n\nDetay: " + sql.Message,
            _ => ex.Message
        };
        MessageBox.Show(owner ?? (IWin32Window?)Form.ActiveForm, message, "İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Warn(IWin32Window? owner, string message, string title = "Eksik Bilgi")
    {
        MessageBox.Show(owner ?? (IWin32Window?)Form.ActiveForm, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Info(IWin32Window? owner, string message, string title = "Bilgi")
    {
        MessageBox.Show(owner ?? (IWin32Window?)Form.ActiveForm, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static bool Confirm(IWin32Window? owner, string message, string title = "Silme Onayı")
    {
        return MessageBox.Show(owner ?? (IWin32Window?)Form.ActiveForm, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
