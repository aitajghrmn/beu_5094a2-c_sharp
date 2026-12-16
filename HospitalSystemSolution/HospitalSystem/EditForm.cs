using System.Data;

namespace HospitalSystem;

public abstract class EditForm : Form
{
    private readonly TableLayoutPanel layout = new();
    private int nextRow;

    protected EditForm(string title)
    {
        Text = title;
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(500, 400);

        layout.Dock = DockStyle.Top;
        layout.AutoSize = true;
        layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layout.ColumnCount = 2;
        layout.Padding = new Padding(15, 15, 15, 5);
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10)
        };

        var cancelButton = new Button
        {
            Text = "Ləğv et",
            Width = 120,
            Height = 34,
            DialogResult = DialogResult.Cancel
        };

        var saveButton = new Button
        {
            Text = "Yadda saxla",
            Width = 140,
            Height = 34
        };
        saveButton.Click += (_, _) =>
        {
            if (TrySave())
            {
                DialogResult = DialogResult.OK;
            }
        };

        buttonPanel.Controls.Add(cancelButton);
        buttonPanel.Controls.Add(saveButton);
        CancelButton = cancelButton;

        Controls.Add(layout);
        Controls.Add(buttonPanel);
    }

    protected abstract bool TrySave();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        var height = layout.GetPreferredSize(new Size(500, 0)).Height;
        ClientSize = new Size(500, height + 58);
    }

    protected T AddRow<T>(string label, T control) where T : Control
    {
        layout.RowCount = nextRow + 1;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var labelControl = new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 8, 12, 8)
        };

        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(3, 5, 3, 5);

        layout.Controls.Add(labelControl, 0, nextRow);
        layout.Controls.Add(control, 1, nextRow);
        nextRow++;
        return control;
    }

    protected static void FillCombo(ComboBox box, DataTable table, string displayMember)
    {
        box.DropDownStyle = ComboBoxStyle.DropDownList;
        box.DisplayMember = displayMember;
        box.ValueMember = "Id";
        box.DataSource = table;
    }

    protected static TextBox MultilineBox()
    {
        return new TextBox
        {
            Multiline = true,
            Height = 60,
            ScrollBars = ScrollBars.Vertical
        };
    }

    protected static void ShowError(string message)
    {
        MessageBox.Show(message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
