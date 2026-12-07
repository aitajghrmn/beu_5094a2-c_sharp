using System.Text.Json;

namespace Fiqurlar;

public class MainForm : Form
{
    private readonly CanvasPanel canvas = new() { Dock = DockStyle.Fill };
    private readonly ToolStrip toolStrip = new();
    private readonly FlowLayoutPanel palette = new();
    private readonly Dictionary<ToolType, ToolStripButton> toolButtons = new();

    private ToolStripButton btnFilled = null!;
    private NumericUpDown numWidth = null!;
    private Panel pnlColor1 = null!;
    private Panel pnlColor2 = null!;

    private string? currentFile;
    private bool dirty;
    private bool updatingUi;

    private static readonly Color[] PaletteColors =
    {
        Color.Black, Color.Gray, Color.Maroon, Color.Red,
        Color.Orange, Color.Yellow, Color.Green, Color.DeepSkyBlue,
        Color.Blue, Color.Purple, Color.White, Color.Silver,
        Color.SaddleBrown, Color.HotPink, Color.Gold, Color.LimeGreen,
        Color.LightBlue, Color.SteelBlue, Color.Lavender, Color.Khaki
    };

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public MainForm()
    {
        Text = "Fiqurlar";
        Width = 1000;
        Height = 650;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        BuildToolStrip();
        BuildPalette();

        // Sıra vacibdir: əvvəl Fill, sonra Bottom və Top
        Controls.Add(canvas);
        Controls.Add(palette);
        Controls.Add(toolStrip);

        canvas.SelectionChanged += Canvas_SelectionChanged;
        canvas.ToolFinished += (s, e) => SelectTool(ToolType.Select);
        canvas.Changed += (s, e) => SetDirty(true);

        KeyDown += MainForm_KeyDown;
        FormClosing += MainForm_FormClosing;

        SelectTool(ToolType.Select);
        SetOutline(Color.Red);
        SetFill(Color.White);
        UpdateTitle();
    }

    // ---------- İnterfeys ----------

    private void BuildToolStrip()
    {
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.Padding = new Padding(4);

        AddToolButton("Seç", ToolType.Select);
        AddToolButton("Düzbucaq", ToolType.Rectangle);
        AddToolButton("Ellips", ToolType.Ellipse);
        AddToolButton("Üçbucaq", ToolType.Triangle);
        AddToolButton("Xətt", ToolType.Line);

        toolStrip.Items.Add(new ToolStripSeparator());

        var btnOutline = new ToolStripButton("Kontur rəngi") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnOutline.Click += (s, e) =>
        {
            using var dlg = new ColorDialog { Color = canvas.DefaultOutline, FullOpen = true };
            if (dlg.ShowDialog() == DialogResult.OK) SetOutline(dlg.Color);
        };
        toolStrip.Items.Add(btnOutline);

        var btnFillColor = new ToolStripButton("Doldurma rəngi") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnFillColor.Click += (s, e) =>
        {
            using var dlg = new ColorDialog { Color = canvas.DefaultFill, FullOpen = true };
            if (dlg.ShowDialog() == DialogResult.OK) SetFill(dlg.Color);
        };
        toolStrip.Items.Add(btnFillColor);

        btnFilled = new ToolStripButton("Doldur") { CheckOnClick = true, DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnFilled.CheckedChanged += (s, e) =>
        {
            if (!updatingUi) canvas.ApplyFilled(btnFilled.Checked);
        };
        toolStrip.Items.Add(btnFilled);

        toolStrip.Items.Add(new ToolStripLabel("Qalınlıq:"));
        numWidth = new NumericUpDown { Minimum = 1, Maximum = 30, Value = 3, Width = 50 };
        numWidth.ValueChanged += (s, e) =>
        {
            if (!updatingUi) canvas.ApplyWidth((int)numWidth.Value);
        };
        toolStrip.Items.Add(new ToolStripControlHost(numWidth));

        toolStrip.Items.Add(new ToolStripSeparator());

        var btnOpen = new ToolStripButton("Aç") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnOpen.Click += (s, e) => OpenFile();
        toolStrip.Items.Add(btnOpen);

        var btnSave = new ToolStripButton("Yadda saxla") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnSave.Click += (s, e) => SaveFile(false);
        toolStrip.Items.Add(btnSave);

        var btnSaveAs = new ToolStripButton("Fərqli saxla") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnSaveAs.Click += (s, e) => SaveFile(true);
        toolStrip.Items.Add(btnSaveAs);

        var btnPng = new ToolStripButton("PNG kimi saxla") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnPng.Click += (s, e) => ExportPng();
        toolStrip.Items.Add(btnPng);

        toolStrip.Items.Add(new ToolStripSeparator());

        var btnDelete = new ToolStripButton("Sil") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnDelete.Click += (s, e) => canvas.DeleteSelected();
        toolStrip.Items.Add(btnDelete);

        var btnClear = new ToolStripButton("Təmizlə") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnClear.Click += (s, e) =>
        {
            if (!ConfirmDiscard()) return;
            canvas.ClearAll();
            currentFile = null;
            SetDirty(false);
        };
        toolStrip.Items.Add(btnClear);
    }

    private void AddToolButton(string text, ToolType type)
    {
        var btn = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btn.Click += (s, e) => SelectTool(type);
        toolButtons[type] = btn;
        toolStrip.Items.Add(btn);
    }

    private void BuildPalette()
    {
        palette.Dock = DockStyle.Bottom;
        palette.Height = 64;
        palette.Padding = new Padding(8, 6, 8, 6);
        palette.BackColor = Color.WhiteSmoke;

        var lbl1 = new Label { Text = "Rəng 1", AutoSize = true, Margin = new Padding(0, 14, 2, 0) };
        pnlColor1 = new Panel { Size = new Size(36, 36), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 6, 12, 0) };
        var lbl2 = new Label { Text = "Rəng 2", AutoSize = true, Margin = new Padding(0, 14, 2, 0) };
        pnlColor2 = new Panel { Size = new Size(36, 36), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 6, 16, 0) };

        palette.Controls.Add(lbl1);
        palette.Controls.Add(pnlColor1);
        palette.Controls.Add(lbl2);
        palette.Controls.Add(pnlColor2);

        foreach (var color in PaletteColors)
        {
            var btn = new Button
            {
                Size = new Size(26, 26),
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(2, 8, 2, 0),
                Tag = color
            };
            btn.FlatAppearance.BorderColor = Color.DimGray;
            // Sol klik = Rəng 1 (kontur), sağ klik = Rəng 2 (doldurma)
            btn.MouseUp += (s, e) =>
            {
                var c = (Color)((Button)s!).Tag!;
                if (e.Button == MouseButtons.Left) SetOutline(c);
                else if (e.Button == MouseButtons.Right) SetFill(c);
            };
            palette.Controls.Add(btn);
        }

        var hint = new Label
        {
            Text = "Sol klik: kontur rəngi  |  Sağ klik: doldurma rəngi",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Margin = new Padding(16, 14, 0, 0)
        };
        palette.Controls.Add(hint);
    }

    // ---------- Alətlər və rənglər ----------

    private void SelectTool(ToolType type)
    {
        canvas.Tool = type;
        foreach (var kv in toolButtons)
            kv.Value.Checked = kv.Key == type;
        canvas.Cursor = type == ToolType.Select ? Cursors.Default : Cursors.Cross;
    }

    private void SetOutline(Color c)
    {
        pnlColor1.BackColor = c;
        canvas.ApplyOutline(c);
    }

    private void SetFill(Color c)
    {
        pnlColor2.BackColor = c;
        canvas.ApplyFill(c);
    }

    private void Canvas_SelectionChanged(object? sender, EventArgs e)
    {
        var s = canvas.Selected;
        if (s == null) return;

        // Seçilmiş fiqurun xassələrini interfeysdə göstər
        updatingUi = true;
        pnlColor1.BackColor = s.OutlineColor;
        pnlColor2.BackColor = s.FillColor;
        btnFilled.Checked = s.Filled;
        numWidth.Value = Math.Max(numWidth.Minimum, Math.Min(numWidth.Maximum, s.LineWidth));
        canvas.DefaultOutline = s.OutlineColor;
        canvas.DefaultFill = s.FillColor;
        canvas.DefaultFilled = s.Filled;
        canvas.DefaultWidth = s.LineWidth;
        updatingUi = false;
    }

    // ---------- Fayl əməliyyatları ----------

    private void SaveFile(bool saveAs)
    {
        if (saveAs || currentFile == null)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "Fiqur faylı (*.fgr)|*.fgr|JSON (*.json)|*.json",
                DefaultExt = "fgr",
                FileName = "fiqurlar"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            currentFile = dlg.FileName;
        }

        try
        {
            string json = JsonSerializer.Serialize(canvas.Shapes, JsonOptions);
            File.WriteAllText(currentFile!, json);
            SetDirty(false);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Fayl saxlanmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenFile()
    {
        if (!ConfirmDiscard()) return;

        using var dlg = new OpenFileDialog
        {
            Filter = "Fiqur faylı (*.fgr;*.json)|*.fgr;*.json|Bütün fayllar (*.*)|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            string json = File.ReadAllText(dlg.FileName);
            var shapes = JsonSerializer.Deserialize<List<ShapeItem>>(json) ?? new List<ShapeItem>();
            canvas.LoadShapes(shapes);
            currentFile = dlg.FileName;
            SetDirty(false);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Fayl açılmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportPng()
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "PNG şəkil (*.png)|*.png",
            DefaultExt = "png",
            FileName = "fiqurlar"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            canvas.ExportPng(dlg.FileName);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Şəkil saxlanmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------- Digər ----------

    private void SetDirty(bool value)
    {
        dirty = value;
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        string name = currentFile == null ? "Yeni fayl" : Path.GetFileName(currentFile);
        Text = $"Fiqurlar - {name}{(dirty ? " *" : "")}";
    }

    private bool ConfirmDiscard()
    {
        if (!dirty) return true;
        var res = MessageBox.Show(
            "Dəyişikliklər saxlanmayıb. Davam etmək istəyirsiniz?",
            "Diqqət", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        return res == DialogResult.Yes;
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && !numWidth.ContainsFocus)
        {
            canvas.DeleteSelected();
            e.Handled = true;
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmDiscard()) e.Cancel = true;
    }
}
