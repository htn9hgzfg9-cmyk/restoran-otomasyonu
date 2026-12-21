using System.Data;
using RestoranApp.Data;
using RestoranApp.UI;

namespace RestoranApp.Views;

/// <summary>
/// Listeleme + form + Ekle/Guncelle/Sil/Temizle ekranlari icin ortak iskelet.
/// Veri islemleri yalnizca stored procedure cagrilariyla yapilir.
/// </summary>
internal abstract class CrudViewBase : UserControl, IRefreshableView
{
    protected readonly DataGridView Grid = Ui.MakeGrid();
    protected readonly Panel GridCard = new();
    protected readonly Panel FormHost = new();
    protected readonly TextBox TxtSearch = new();

    private readonly string _entitySingular;
    private readonly string _idColumn;
    private readonly int _formWidth;
    private readonly Label _lblCount;
    private readonly Label _lblFormTitle;
    private readonly Label _lblSelected;
    private readonly Button _btnInsert;
    private readonly Button _btnUpdate;
    private readonly Button _btnDelete;
    private readonly Button _btnClear;

    protected DataTable Table = new();
    protected int? SelectedId;
    protected int? PendingSelectId;
    protected bool IsLoading;
    protected int FieldY;
    protected int FieldWidth => _formWidth - 44;

    protected string SearchText => TxtSearch.Text.Trim();

    protected CrudViewBase(string title, string singular, string idColumn,
        bool hasSearch = false, string searchPlaceholder = "Ara...", int formWidth = 370)
    {
        _entitySingular = singular;
        _idColumn = idColumn;
        _formWidth = formWidth;

        Dock = DockStyle.Fill;
        BackColor = Ui.Background;
        Padding = new Padding(16);
        Font = Ui.F(9.5f);

        // ---------- Grid karti (sol) ----------
        GridCard.Dock = DockStyle.Fill;
        GridCard.BackColor = Ui.Card;
        GridCard.Padding = new Padding(14, 8, 14, 12);
        var gridHeader = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Ui.Card };

        var titleLabel = Ui.MakeLabel(title, 12.5f, FontStyle.Bold);
        titleLabel.Location = new Point(2, 8);
        int titleWidth = TextRenderer.MeasureText(title, titleLabel.Font).Width;
        _lblCount = Ui.MakeLabel("0 kayıt", 9f, FontStyle.Regular, Ui.Muted);
        _lblCount.Location = new Point(2 + titleWidth + 12, 15);

        gridHeader.Controls.Add(titleLabel);
        gridHeader.Controls.Add(_lblCount);

        if (hasSearch)
        {
            var searchHost = new Panel { Dock = DockStyle.Right, Width = 240, BackColor = Ui.Card, Padding = new Padding(0, 7, 0, 7) };
            TxtSearch.Dock = DockStyle.Fill;
            TxtSearch.Font = Ui.F(10f);
            TxtSearch.BorderStyle = BorderStyle.FixedSingle;
            TxtSearch.BackColor = Ui.InputBack;
            TxtSearch.PlaceholderText = searchPlaceholder;
            TxtSearch.TextChanged += (_, _) => { if (!IsLoading) Reload(SelectedId); };
            searchHost.Controls.Add(TxtSearch);
            gridHeader.Controls.Add(searchHost);
        }

        GridCard.Controls.Add(Grid);
        GridCard.Controls.Add(gridHeader);

        // ---------- Form karti (sag) ----------
        var formCard = new Panel { Dock = DockStyle.Right, Width = _formWidth, BackColor = Ui.Card, Padding = new Padding(16, 12, 16, 14) };

        _lblFormTitle = Ui.MakeLabel("Kayıt Bilgileri", 12.5f, FontStyle.Bold);
        _lblFormTitle.Dock = DockStyle.Top;
        _lblFormTitle.Height = 34;
        _lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;

        _lblSelected = Ui.MakeLabel("Yeni kayıt", 9f, FontStyle.Regular, Ui.Muted);
        _lblSelected.Dock = DockStyle.Top;
        _lblSelected.Height = 24;

        FormHost.Dock = DockStyle.Fill;
        FormHost.AutoScroll = true;
        FormHost.BackColor = Ui.Card;
        FieldY = 4;

        var buttons = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 92,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Ui.Card,
            Padding = new Padding(0, 8, 0, 0)
        };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        _btnInsert = Ui.MakeButton("＋  Ekle", Ui.Accent);
        _btnUpdate = Ui.MakeButton("Güncelle", Ui.InfoColor);
        _btnDelete = Ui.MakeButton("Sil", Ui.Danger);
        _btnClear = Ui.MakeGhostButton("Temizle");
        foreach (var button in new[] { _btnInsert, _btnUpdate, _btnDelete, _btnClear })
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(3);
        }
        buttons.Controls.Add(_btnInsert, 0, 0);
        buttons.Controls.Add(_btnUpdate, 1, 0);
        buttons.Controls.Add(_btnDelete, 0, 1);
        buttons.Controls.Add(_btnClear, 1, 1);

        formCard.Controls.Add(FormHost);      // Fill
        formCard.Controls.Add(buttons);       // Bottom
        formCard.Controls.Add(_lblSelected);  // Top (ikinci sirada)
        formCard.Controls.Add(_lblFormTitle); // Top (en ustte)

        Controls.Add(GridCard);
        Controls.Add(formCard);

        // ---------- Olaylar ----------
        _btnInsert.Click += (_, _) => RunSafe(() =>
        {
            if (InsertRecord())
            {
                int? newId = PendingSelectId;
                PendingSelectId = null;
                Reload(newId);
            }
        });

        _btnUpdate.Click += (_, _) => RunSafe(() =>
        {
            if (!SelectedId.HasValue)
            {
                Ui.Warn(this, "Önce listeden güncellenecek kaydı seçin.");
                return;
            }
            if (UpdateRecord()) Reload(SelectedId);
        });

        _btnDelete.Click += (_, _) => RunSafe(() =>
        {
            if (!SelectedId.HasValue)
            {
                Ui.Warn(this, "Önce listeden silinecek kaydı seçin.");
                return;
            }
            if (Ui.Confirm(this, $"Seçili {_entitySingular} kaydı silinsin mi?"))
            {
                if (DeleteRecord())
                {
                    SelectedId = null;
                    Reload(null);
                }
            }
        });

        _btnClear.Click += (_, _) => ResetForNew();
        Grid.SelectionChanged += Grid_SelectionChanged;

        UpdateButtons();
    }

    // ---------- Turetilen siniflarin dolduracagi metotlar ----------
    protected abstract DataTable LoadTable();
    protected abstract void BuildColumns();
    protected abstract void FillForm(DataRow row);
    protected abstract void ClearForm();

    /// <summary>Kayit ekler; basariliysa true doner ve PendingSelectId'yi ayarlar.</summary>
    protected abstract bool InsertRecord();

    /// <summary>Secili kaydi gunceller; basariliysa true doner.</summary>
    protected abstract bool UpdateRecord();

    /// <summary>Secili kaydi siler; basariliysa true doner.</summary>
    protected abstract bool DeleteRecord();

    // ---------- Ortak akis ----------
    public virtual void RefreshData()
    {
        RunSafe(() => Reload(SelectedId));
    }

    protected void RunSafe(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Ui.ShowError(this, ex);
        }
    }

    protected void SetFormTitle(string title) => _lblFormTitle.Text = title;

    protected void Reload(int? selectId = null)
    {
        IsLoading = true;
        try
        {
            Table = LoadTable();
            Grid.DataSource = Table;
            Grid.ClearSelection();

            if (Grid.Rows.Count > 0)
            {
                int target = 0;
                if (selectId.HasValue)
                {
                    for (int i = 0; i < Grid.Rows.Count; i++)
                    {
                        if (Grid.Rows[i].DataBoundItem is DataRowView drv &&
                            Convert.ToInt32(drv.Row[_idColumn]) == selectId.Value)
                        {
                            target = i;
                            break;
                        }
                    }
                }
                Grid.CurrentCell = Grid.Rows[target].Cells[0];
                Grid.Rows[target].Selected = true;
            }
            _lblCount.Text = $"{Table.Rows.Count} kayıt";
        }
        finally
        {
            IsLoading = false;
        }
        SyncFromCurrentRow();
    }

    protected void ResetForNew()
    {
        IsLoading = true;
        try
        {
            SelectedId = null;
            Grid.ClearSelection();
            Grid.CurrentCell = null;
            ClearForm();
            _lblSelected.Text = "Yeni kayıt";
        }
        finally
        {
            IsLoading = false;
        }
        UpdateButtons();
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (IsLoading) return;

        if (Grid.CurrentRow?.DataBoundItem is DataRowView drv)
        {
            SelectedId = Convert.ToInt32(drv.Row[_idColumn]);
            FillForm(drv.Row);
            _lblSelected.Text = $"Seçili kayıt: #{SelectedId}";
        }
        else
        {
            SelectedId = null;
            _lblSelected.Text = "Yeni kayıt";
        }
        UpdateButtons();
    }

    private void SyncFromCurrentRow()
    {
        if (Grid.CurrentRow?.DataBoundItem is DataRowView drv)
        {
            SelectedId = Convert.ToInt32(drv.Row[_idColumn]);
            FillForm(drv.Row);
            _lblSelected.Text = $"Seçili kayıt: #{SelectedId}";
        }
        else
        {
            SelectedId = null;
            ClearForm();
            _lblSelected.Text = "Yeni kayıt";
        }
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        _btnUpdate.Enabled = SelectedId.HasValue;
        _btnDelete.Enabled = SelectedId.HasValue;
    }

    // ---------- Form alani yardimcilari ----------
    protected Label AddFieldLabel(string text)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            Font = Ui.F(9f, FontStyle.Bold),
            ForeColor = Ui.Slate,
            Location = new Point(2, FieldY)
        };
        FormHost.Controls.Add(label);
        return label;
    }

    protected void AddField(string label, Control input, int inputHeight = 32)
    {
        AddFieldLabel(label);
        input.Location = new Point(2, FieldY + 25);
        input.Width = FieldWidth;
        input.Height = inputHeight;
        input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        FormHost.Controls.Add(input);
        FieldY += 25 + inputHeight + 9;
    }

    protected TextBox AddTextField(string label, string placeholder = "", bool multiline = false, int height = 32)
    {
        var textBox = new TextBox
        {
            Font = Ui.F(10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            PlaceholderText = placeholder,
            Multiline = multiline,
            ScrollBars = ScrollBars.None
        };
        if (multiline) textBox.Height = height;
        AddField(label, textBox, multiline ? height : 32);
        return textBox;
    }

    protected ComboBox AddComboField(string label)
    {
        var combo = new ComboBox
        {
            Font = Ui.F(10.5f),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Standard,
            BackColor = Color.White
        };
        AddField(label, combo, 32);
        return combo;
    }

    protected NumericUpDown AddNumericField(string label, decimal min, decimal max, int decimals, decimal increment = 1m)
    {
        var numeric = new NumericUpDown
        {
            Font = Ui.F(10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Minimum = min,
            Maximum = max,
            DecimalPlaces = decimals,
            Increment = increment,
            TextAlign = HorizontalAlignment.Right,
            ThousandsSeparator = true
        };
        numeric.AutoSize = false;
        AddField(label, numeric, 32);
        return numeric;
    }

    protected CheckBox AddCheckField(string label, string text)
    {
        AddFieldLabel(label);
        var check = new CheckBox
        {
            Text = text,
            Font = Ui.F(10f, FontStyle.Bold),
            ForeColor = Ui.Text,
            AutoSize = true,
            Location = new Point(2, FieldY + 26)
        };
        FormHost.Controls.Add(check);
        FieldY += 26 + 28 + 9;
        return check;
    }

    // Parametre uretimi icin kisayol
    protected static Microsoft.Data.SqlClient.SqlParameter NullText(string name, string? value) => DbHelper.NullText(name, value);
}
